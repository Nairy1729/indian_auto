using UnityEngine;
using UnityEngine.AI;

namespace AutoSim.Pedestrians
{
    /// <summary>
    /// Single cow: slow NavMesh wander, ignores traffic signals. Player must avoid (kinematic / NavMesh).
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class CowAgent : MonoBehaviour
    {
        [SerializeField] float _wanderSpeed = 0.55f;
        [SerializeField] float _wanderRadius = 12f;
        [SerializeField] float _idleSecondsMin = 2f;
        [SerializeField] float _idleSecondsMax = 6f;
        [SerializeField] float _reachMeters = 0.9f;
        [SerializeField] float _aiTickInterval = 0.2f;

        NavMeshAgent _agent;
        Vector3 _home;
        float _idleTimer;
        float _aiTimer;
        bool _isIdle = true;

        void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _agent.speed = _wanderSpeed;
            _agent.acceleration = 2.5f;
            _agent.angularSpeed = 90f;
            _agent.stoppingDistance = 0.4f;
            _agent.autoBraking = true;
            // Obstacle avoidance: prefer pushing agent aside rather than hard physics.
            _agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
        }

        void OnEnable()
        {
            _home = transform.position;
            _isIdle = true;
            _idleTimer = Random.Range(_idleSecondsMin, _idleSecondsMax);
        }

        void Update()
        {
            // Time-sliced AI for the single cow (cheap; keeps pattern consistent with pedestrians).
            _aiTimer -= Time.deltaTime;
            if (_aiTimer > 0f)
                return;
            _aiTimer = _aiTickInterval;

            if (_agent == null || !_agent.isOnNavMesh)
                return;

            // Ignores CrossingSignalState entirely — cows wander through junctions.
            if (_isIdle)
            {
                _idleTimer -= _aiTickInterval;
                if (_idleTimer <= 0f)
                    BeginWander();
                return;
            }

            if (!_agent.pathPending && _agent.remainingDistance <= _reachMeters)
            {
                _isIdle = true;
                _idleTimer = Random.Range(_idleSecondsMin, _idleSecondsMax);
                _agent.ResetPath();
            }
        }

        void BeginWander()
        {
            _isIdle = false;
            _agent.speed = _wanderSpeed;
            Vector3 dest = PickWanderPoint();
            if (NavMesh.SamplePosition(dest, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                _agent.SetDestination(hit.position);
            else
                _agent.SetDestination(_home);
        }

        Vector3 PickWanderPoint()
        {
            Vector2 disk = Random.insideUnitCircle * _wanderRadius;
            return _home + new Vector3(disk.x, 0f, disk.y);
        }

        public void WarpHome(Vector3 worldPos)
        {
            _home = worldPos;
            if (_agent != null && _agent.isOnNavMesh)
                _agent.Warp(worldPos);
            else
                transform.position = worldPos;
        }

#if UNITY_EDITOR
        void OnValidate()
        {
            _wanderSpeed = Mathf.Clamp(_wanderSpeed, 0.1f, 2f);
            _wanderRadius = Mathf.Max(1f, _wanderRadius);
        }
#endif
    }
}
