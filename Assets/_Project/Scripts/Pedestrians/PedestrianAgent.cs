using AutoSim.Core.Events;
using UnityEngine;
using UnityEngine.AI;

namespace AutoSim.Pedestrians
{
    /// <summary>
    /// NavMesh pedestrian with walk / idle / wait-at-crossing / cross-when-green / hail-auto.
    /// Crossing permission comes from <see cref="CrossingSignalState"/> (Core) — no Traffic asmdef ref.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class PedestrianAgent : MonoBehaviour
    {
        [Header("Tuning")]
        [SerializeField] float _walkSpeed = 1.15f;
        [SerializeField] float _crossSpeed = 1.4f;
        [SerializeField] float _idleSecondsMin = 1.5f;
        [SerializeField] float _idleSecondsMax = 4f;
        [SerializeField] float _hailIntervalSeconds = 2.5f;
        [SerializeField] float _destinationReachMeters = 0.75f;
        [SerializeField] float _wanderRadius = 8f;

        [Header("Channels")]
        [SerializeField] PassengerHailEventChannel _hailChannel;
        [SerializeField] CrossingSignalState _crossingSignal;
        [SerializeField] HornPulseEventChannel _playerHorn;

        [Header("Runtime (read-only)")]
        [SerializeField] PedestrianState _state = PedestrianState.Idle;

        NavMeshAgent _agent;
        Transform _player;
        Vector3 _home;
        Vector3 _crossTarget;
        bool _hasCrossTarget;
        float _stateTimer;
        float _hailTimer;
        bool _wantsToHail;
        int _instanceId;

        public PedestrianState State => _state;
        public int InstanceId => _instanceId;
        public bool IsActiveInWorld => isActiveAndEnabled && gameObject.activeInHierarchy;

        public bool IsHailing => _state == PedestrianState.HailAuto;
        public Vector3 WorldPosition => transform.position;

        public void Configure(
            PassengerHailEventChannel hailChannel,
            CrossingSignalState crossingSignal,
            Transform player)
        {
            _hailChannel = hailChannel;
            _crossingSignal = crossingSignal;
            _player = player;
        }

        public void SetPlayer(Transform player) => _player = player;

        void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _agent.speed = _walkSpeed;
            _agent.acceleration = 8f;
            _agent.angularSpeed = 360f;
            _agent.stoppingDistance = 0.35f;
            _agent.autoBraking = true;
            _instanceId = GetInstanceID();
        }

        void OnEnable()
        {
            _home = transform.position;
            _wantsToHail = false;
            _hasCrossTarget = false;
            EnterIdle();
            if (_playerHorn != null)
                _playerHorn.Raised += OnPlayerHorn;
        }

        void OnDisable()
        {
            if (_playerHorn != null)
                _playerHorn.Raised -= OnPlayerHorn;
        }

        public void BindHorn(HornPulseEventChannel channel)
        {
            if (_playerHorn == channel)
                return;
            if (isActiveAndEnabled && _playerHorn != null)
                _playerHorn.Raised -= OnPlayerHorn;
            _playerHorn = channel;
            if (isActiveAndEnabled && _playerHorn != null)
                _playerHorn.Raised += OnPlayerHorn;
        }

        void OnPlayerHorn(Vector3 position) => StepAside(position);

        /// <summary>Step away from a horn inside 6 m. Direct move when off the NavMesh (hawker cluster).</summary>
        public void StepAside(Vector3 hornWorld)
        {
            Vector3 away = transform.position - hornWorld;
            away.y = 0f;
            if (away.sqrMagnitude > 36f || away.sqrMagnitude < 0.01f)
                return;
            Vector3 dest = transform.position + away.normalized * 2.2f;
            if (_agent != null && _agent.isOnNavMesh)
                EnterWalk(dest);
            else
                transform.position = dest;
        }

        /// <summary>Called by PedestrianSpawner on a time-sliced cadence (not every frame for every agent).</summary>
        public void TickAi(float dt)
        {
            if (_agent == null || !_agent.isOnNavMesh)
                return;

            switch (_state)
            {
                case PedestrianState.Idle:
                    TickIdle(dt);
                    break;
                case PedestrianState.Walk:
                    TickWalk();
                    break;
                case PedestrianState.WaitAtCrossing:
                    TickWaitAtCrossing();
                    break;
                case PedestrianState.CrossWhenGreen:
                    TickCross();
                    break;
                case PedestrianState.HailAuto:
                    TickHail(dt);
                    break;
            }
        }

        /// <summary>Spawner / crossing trigger: queue a cross to world point when walk signal allows.</summary>
        public void RequestCross(Vector3 farSideWorld)
        {
            _crossTarget = farSideWorld;
            _hasCrossTarget = true;
            if (CrossingSignalState.AllowsWalk(_crossingSignal))
                EnterCross();
            else
                EnterWaitAtCrossing();
        }

        /// <summary>Enter hail pose / raise PassengerHailEventChannel periodically.</summary>
        public void BeginHail()
        {
            _wantsToHail = true;
            EnterHail();
        }

        public void StopHail()
        {
            _wantsToHail = false;
            if (_state == PedestrianState.HailAuto)
                EnterIdle();
        }

        public void ResetForPool(Vector3 worldPos, Quaternion rot)
        {
            transform.SetPositionAndRotation(worldPos, rot);
            _home = worldPos;
            _hasCrossTarget = false;
            _wantsToHail = false;
            if (_agent != null)
            {
                if (_agent.isOnNavMesh)
                    _agent.Warp(worldPos);
                else
                    _agent.enabled = true;
            }

            EnterIdle();
        }

        void TickIdle(float dt)
        {
            _stateTimer -= dt;
            if (_stateTimer > 0f)
                return;

            if (_wantsToHail)
            {
                EnterHail();
                return;
            }

            if (_hasCrossTarget)
            {
                if (CrossingSignalState.AllowsWalk(_crossingSignal))
                    EnterCross();
                else
                    EnterWaitAtCrossing();
                return;
            }

            EnterWalk(PickWanderPoint());
        }

        void TickWalk()
        {
            if (!_agent.pathPending && _agent.remainingDistance <= _destinationReachMeters)
                EnterIdle();
        }

        void TickWaitAtCrossing()
        {
            if (!_hasCrossTarget)
            {
                EnterIdle();
                return;
            }

            if (CrossingSignalState.AllowsWalk(_crossingSignal))
                EnterCross();
        }

        void TickCross()
        {
            if (!_hasCrossTarget)
            {
                EnterIdle();
                return;
            }

            // If signal flips mid-cross, keep finishing (already committed).
            if (!_agent.pathPending && _agent.remainingDistance <= _destinationReachMeters)
            {
                _hasCrossTarget = false;
                _home = transform.position;
                EnterIdle();
            }
        }

        void TickHail(float dt)
        {
            if (_agent.hasPath)
                _agent.ResetPath();

            FacePlayer();

            _hailTimer -= dt;
            if (_hailTimer > 0f)
                return;

            _hailTimer = _hailIntervalSeconds;
            if (_hailChannel != null)
                _hailChannel.Raise(transform.position, _instanceId);
        }

        void EnterIdle()
        {
            _state = PedestrianState.Idle;
            _stateTimer = Random.Range(_idleSecondsMin, _idleSecondsMax);
            _agent.speed = _walkSpeed;
            if (_agent.isOnNavMesh)
                _agent.ResetPath();
        }

        void EnterWalk(Vector3 destination)
        {
            _state = PedestrianState.Walk;
            _agent.speed = _walkSpeed;
            SetDestinationSafe(destination);
        }

        void EnterWaitAtCrossing()
        {
            _state = PedestrianState.WaitAtCrossing;
            _agent.speed = 0f;
            if (_agent.isOnNavMesh)
                _agent.ResetPath();
        }

        void EnterCross()
        {
            _state = PedestrianState.CrossWhenGreen;
            _agent.speed = _crossSpeed;
            SetDestinationSafe(_crossTarget);
        }

        void EnterHail()
        {
            _state = PedestrianState.HailAuto;
            _hailTimer = 0f;
            _agent.speed = 0f;
            if (_agent.isOnNavMesh)
                _agent.ResetPath();
        }

        Vector3 PickWanderPoint()
        {
            Vector3 origin = _home;
            for (int i = 0; i < 6; i++)
            {
                Vector2 disk = Random.insideUnitCircle * _wanderRadius;
                Vector3 candidate = origin + new Vector3(disk.x, 0f, disk.y);
                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                    return hit.position;
            }

            return origin;
        }

        void SetDestinationSafe(Vector3 world)
        {
            if (!_agent.isOnNavMesh)
                return;
            if (NavMesh.SamplePosition(world, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                _agent.SetDestination(hit.position);
            else
                _agent.SetDestination(world);
        }

        void FacePlayer()
        {
            if (_player == null)
                return;
            Vector3 flat = _player.position - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.001f)
                return;
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(flat.normalized, Vector3.up),
                8f * Time.deltaTime);
        }

#if UNITY_EDITOR
        void OnValidate()
        {
            _walkSpeed = Mathf.Max(0.1f, _walkSpeed);
            _crossSpeed = Mathf.Max(0.1f, _crossSpeed);
            _destinationReachMeters = Mathf.Max(0.1f, _destinationReachMeters);
        }
#endif
    }
}
