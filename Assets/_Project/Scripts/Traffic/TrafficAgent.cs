using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Traffic
{
    /// <summary>
    /// Kinematic traffic vehicle. No WheelColliders. Think is time-sliced by
    /// <see cref="TrafficBrainScheduler"/>; <see cref="TickMove"/> runs every frame.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TrafficAgent : MonoBehaviour
    {
        private const int RaycastBufferSize = 8;
        private static readonly RaycastHit[] RaycastHits = new RaycastHit[RaycastBufferSize];

        [SerializeField]
        private TrafficVehicleSpec _spec;

        [SerializeField]
        private VoidEventChannel _hornEvent;

        [SerializeField]
        private HornPulseEventChannel _playerHorn;

        [SerializeField]
        private float _obstacleProbeDistance = 12f;

        [SerializeField]
        private float _waypointArriveDistance = 2.5f;

        [SerializeField]
        private LayerMask _obstacleMask = ~0;

        private Rigidbody _body;
        private BoxCollider _trigger;
        private WaypointNetwork _network;
        private int _laneIndex;
        private int _nodeIndex;
        private float _speedMs;
        private float _targetSpeedMs;
        private float _lateralOffset;
        private float _targetLateralOffset;
        private float _busStopTimer;
        private bool _waitingAtBusStop;
        private bool _active;
        private float _honkCooldown;
        private float _blockedTimer;
        private bool _heldAtSignal;
        private float _greenHonkAt;
        private float _hornYieldUntil;
        private float _hornYieldSide;

        public TrafficVehicleSpec Spec => _spec;
        public bool IsActive => _active;
        public int LaneIndex => _laneIndex;
        public int NodeIndex => _nodeIndex;
        public float SpeedMs => _speedMs;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
            _body.useGravity = false;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
            _body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

            _trigger = GetComponent<BoxCollider>();
            if (_trigger == null)
                _trigger = gameObject.AddComponent<BoxCollider>();
            _trigger.isTrigger = true;

            WheelCollider[] wheels = GetComponentsInChildren<WheelCollider>(true);
            for (int i = 0; i < wheels.Length; i++)
            {
                Log.Warn("Traffic", $"Removing WheelCollider on traffic agent '{name}'.");
                Destroy(wheels[i]);
            }
        }

        private void OnEnable()
        {
            if (TrafficBrainScheduler.Instance != null && _active)
                TrafficBrainScheduler.Instance.Register(this);
            if (_playerHorn != null)
                _playerHorn.Raised += OnPlayerHorn;
        }

        private void OnDisable()
        {
            if (TrafficBrainScheduler.Instance != null)
                TrafficBrainScheduler.Instance.Unregister(this);
            if (_playerHorn != null)
                _playerHorn.Raised -= OnPlayerHorn;
        }

        void OnPlayerHorn(Vector3 position)
        {
            if (!_active || _spec == null)
                return;
            Vector3 toAgent = transform.position - position;
            if (toAgent.sqrMagnitude > 15f * 15f)
                return;
            if (Vector3.Dot(transform.forward, toAgent) < 0f)
                return;
            if (_speedMs > 4f)
                return;
            _hornYieldSide = Random.value < 0.5f ? -1.1f : 1.1f;
            _hornYieldUntil = Time.time + 2.5f;
            _targetSpeedMs = Mathf.Max(_targetSpeedMs, 2.5f);
        }

        public void Configure(TrafficVehicleSpec spec, VoidEventChannel hornEvent)
        {
            _spec = spec;
            _hornEvent = hornEvent;
            ApplyColliderFromSpec();
        }

        public void Activate(WaypointNetwork network, int laneIndex, int nodeIndex, Vector3 position, Quaternion rotation)
        {
            _network = network;
            _laneIndex = laneIndex;
            _nodeIndex = nodeIndex;
            _speedMs = 0f;
            _targetSpeedMs = 0f;
            _lateralOffset = 0f;
            _targetLateralOffset = 0f;
            _busStopTimer = 0f;
            _waitingAtBusStop = false;
            _honkCooldown = 0f;
            _active = true;

            transform.SetPositionAndRotation(position, rotation);
            _body.position = position;
            _body.rotation = rotation;

            gameObject.SetActive(true);
            if (TrafficBrainScheduler.Instance != null)
                TrafficBrainScheduler.Instance.Register(this);
        }

        public void Deactivate()
        {
            _active = false;
            if (TrafficBrainScheduler.Instance != null)
                TrafficBrainScheduler.Instance.Unregister(this);
            gameObject.SetActive(false);
        }

        public void Think(float dt)
        {
            if (!_active || _spec == null || _network == null)
                return;

            if (_honkCooldown > 0f)
                _honkCooldown -= dt;

            if (_waitingAtBusStop)
            {
                _busStopTimer -= dt;
                _targetSpeedMs = 0f;
                if (_busStopTimer <= 0f)
                {
                    _waitingAtBusStop = false;
                    AdvanceNode();
                }

                return;
            }

            if (!_network.TryGetNode(_laneIndex, _nodeIndex, out WaypointNode node))
            {
                _targetSpeedMs = 0f;
                return;
            }

            float limitKmh = _network.GetSpeedLimitKmh(_laneIndex, _nodeIndex);
            float limitMs = Mathf.Min(_spec.MaxSpeedKmh, limitKmh) / 3.6f;
            _targetSpeedMs = limitMs;
            _targetLateralOffset = 0f;

            bool stoppingForSignal = false;
            if ((node.Flags & WaypointFlags.StopLine) != 0 && node.SignalIndex >= 0)
            {
                if (TrafficSignalRegistry.Instance != null &&
                    TrafficSignalRegistry.Instance.TryGetByNetworkIndex(_network, node.SignalIndex, out TrafficSignal signal) &&
                    signal.MustStop)
                {
                    float distToStop = Vector3.Distance(transform.position, node.Position);
                    if (distToStop < _obstacleProbeDistance)
                    {
                        _targetSpeedMs = 0f;
                        stoppingForSignal = true;
                    }
                }
            }

            if (_heldAtSignal && !stoppingForSignal)
                _greenHonkAt = Time.time + 0.7f;

            if (_greenHonkAt > 0f && Time.time >= _greenHonkAt && _honkCooldown <= 0f)
            {
                Honk();
                _honkCooldown = 2.5f;
                _greenHonkAt = 0f;
            }

            _heldAtSignal = stoppingForSignal;

            bool blocked = ProbeForward(out float obstacleDistance, out bool gapOnSide);
            if (blocked)
            {
                float stopDist = Mathf.Max(2f, _spec.LengthMetres * 0.6f);
                if (obstacleDistance < stopDist)
                    _targetSpeedMs = 0f;
                else
                    _targetSpeedMs = Mathf.Min(_targetSpeedMs, Mathf.Max(0f, (obstacleDistance - stopDist) * 0.5f));

                float filterChance = _spec.GapFilterAggressiveness;
                if (_spec.IsTwoWheeler)
                    filterChance = Mathf.Max(filterChance, 0.65f);
                filterChance *= 1f - _spec.LaneDisciplineFactor;

                if (gapOnSide && filterChance > 0.05f && Random.value < filterChance)
                {
                    float side = Random.value < 0.5f ? -1f : 1f;
                    float maxWeave = Mathf.Lerp(0.4f, 1.6f, 1f - _spec.LaneDisciplineFactor);
                    if (_spec.IsTwoWheeler)
                        maxWeave = Mathf.Max(maxWeave, 1.4f);
                    _targetLateralOffset = side * maxWeave;
                    _targetSpeedMs = Mathf.Max(_targetSpeedMs, limitMs * 0.45f);

                    // Prefer authored branch when filtering.
                    if (node.BranchLaneIndex >= 0 && Random.value < Mathf.Max(node.BranchProbability, filterChance))
                    {
                        _laneIndex = node.BranchLaneIndex;
                        _nodeIndex = Mathf.Max(0, node.BranchNodeIndex);
                    }
                }

                if (_targetSpeedMs < 0.4f)
                    _blockedTimer += 0.2f;
                else
                    _blockedTimer = 0f;

                if (_blockedTimer > 2f && _honkCooldown <= 0f)
                {
                    Honk();
                    _honkCooldown = 2f;
                    _blockedTimer = 0f;
                }
                else if (!_spec.IsTwoWheeler && gapOnSide && obstacleDistance < 8f && _honkCooldown <= 0f)
                {
                    Honk();
                    _honkCooldown = 1.5f;
                }
                else if (_honkCooldown <= 0f && Random.value < _spec.HonkProbability)
                {
                    Honk();
                    _honkCooldown = 1.25f;
                }
            }
            else
            {
                _targetLateralOffset = Mathf.Lerp(_targetLateralOffset, 0f, _spec.LaneDisciplineFactor);
            }

            if (Time.time < _hornYieldUntil)
                TryHornYieldShift();

            if (_spec.StopsAtBusStops && (node.Flags & WaypointFlags.BusStop) != 0)
            {
                float dist = Vector3.Distance(transform.position, node.Position);
                if (dist < _waypointArriveDistance && _speedMs < 1.5f)
                {
                    _waitingAtBusStop = true;
                    _busStopTimer = Mathf.Max(1f, _spec.BusStopDwellSeconds);
                    _targetSpeedMs = 0f;
                }
            }
        }

        public void TickMove(float dt)
        {
            if (!_active || _spec == null || _network == null)
                return;

            if (!_network.TryGetNode(_laneIndex, _nodeIndex, out WaypointNode node))
                return;

            float accel = _speedMs < _targetSpeedMs ? _spec.AccelerationMs2 : _spec.BrakeDecelerationMs2;
            _speedMs = Mathf.MoveTowards(_speedMs, _targetSpeedMs, accel * dt);

            Vector3 targetPos = node.Position + transform.right * _lateralOffset;
            Vector3 toTarget = targetPos - transform.position;
            toTarget.y = 0f;
            float dist = toTarget.magnitude;

            if (dist < _waypointArriveDistance && !_waitingAtBusStop)
            {
                AdvanceNode();
                if (!_network.TryGetNode(_laneIndex, _nodeIndex, out node))
                    return;
                targetPos = node.Position + transform.right * _lateralOffset;
                toTarget = targetPos - transform.position;
                toTarget.y = 0f;
                dist = toTarget.magnitude;
            }

            _lateralOffset = Mathf.MoveTowards(_lateralOffset, _targetLateralOffset, 2.5f * dt);

            Vector3 moveDir = dist > 0.001f ? toTarget / dist : (node.Rotation * Vector3.forward);
            Vector3 nextPos = transform.position + moveDir * (_speedMs * dt);
            nextPos.y = node.Position.y;

            Quaternion nextRot = transform.rotation;
            if (moveDir.sqrMagnitude > 0.0001f)
            {
                Quaternion look = Quaternion.LookRotation(moveDir, Vector3.up);
                nextRot = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-5f * dt));
            }

            _body.MovePosition(nextPos);
            _body.MoveRotation(nextRot);
        }

        private void AdvanceNode()
        {
            if (_network == null || !_network.TryGetNode(_laneIndex, _nodeIndex, out WaypointNode node))
                return;

            // Soft branch (lane fluid).
            if (node.BranchLaneIndex >= 0 && node.BranchProbability > 0f && Random.value < node.BranchProbability)
            {
                _laneIndex = Mathf.Clamp(node.BranchLaneIndex, 0, _network.LaneCount - 1);
                WaypointLane branchLane = _network.GetLane(_laneIndex);
                int count = branchLane != null ? branchLane.Count : 0;
                if (count <= 0)
                    return;
                _nodeIndex = Mathf.Clamp(node.BranchNodeIndex, 0, count - 1);
                return;
            }

            if (node.NextIndex < 0)
                return;

            WaypointLane lane = _network.GetLane(_laneIndex);
            if (lane == null || lane.Count == 0)
                return;
            _nodeIndex = Mathf.Clamp(node.NextIndex, 0, lane.Count - 1);
        }

        void TryHornYieldShift()
        {
            Vector3 origin = transform.position + Vector3.up * 0.6f;
            float sideProbe = 3f;
            bool leftClear = !Physics.Raycast(origin, -transform.right, sideProbe, _obstacleMask, QueryTriggerInteraction.Collide);
            bool rightClear = !Physics.Raycast(origin, transform.right, sideProbe, _obstacleMask, QueryTriggerInteraction.Collide);
            if (_hornYieldSide < 0f && leftClear)
                _targetLateralOffset = _hornYieldSide;
            else if (_hornYieldSide > 0f && rightClear)
                _targetLateralOffset = _hornYieldSide;
            else if (leftClear)
                _targetLateralOffset = -1.1f;
            else if (rightClear)
                _targetLateralOffset = 1.1f;
        }

        private bool ProbeForward(out float nearestDistance, out bool gapOnSide)
        {
            nearestDistance = float.MaxValue;
            gapOnSide = false;

            Vector3 origin = transform.position + Vector3.up * 0.6f;
            Vector3 forward = transform.forward;
            float probe = Mathf.Max(4f, _obstacleProbeDistance);

            int hitCount = Physics.RaycastNonAlloc(
                origin,
                forward,
                RaycastHits,
                probe,
                _obstacleMask,
                QueryTriggerInteraction.Collide);

            bool blocked = false;
            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = RaycastHits[i];
                if (hit.collider == null || hit.collider.transform == transform)
                    continue;
                if (hit.collider.transform.IsChildOf(transform))
                    continue;

                if (hit.distance < nearestDistance)
                    nearestDistance = hit.distance;
                blocked = true;
            }

            if (blocked && _spec != null && (_spec.IsTwoWheeler || _spec.LaneDisciplineFactor < 0.7f))
            {
                float sideProbe = Mathf.Max(3f, _spec.LengthMetres);
                bool leftClear = !Physics.Raycast(origin, -transform.right, sideProbe, _obstacleMask, QueryTriggerInteraction.Collide);
                bool rightClear = !Physics.Raycast(origin, transform.right, sideProbe, _obstacleMask, QueryTriggerInteraction.Collide);
                gapOnSide = leftClear || rightClear;
            }

            return blocked;
        }

        private void Honk()
        {
            if (_hornEvent != null)
                _hornEvent.Raise();
            else
                Log.Info("Traffic", $"{name} honked (blocked).");
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_active || _spec == null || other == null)
                return;

            Rigidbody otherBody = other.attachedRigidbody;
            if (otherBody == null || otherBody.isKinematic)
                return;

            Vector3 away = otherBody.worldCenterOfMass - _body.worldCenterOfMass;
            away.y = 0f;
            if (away.sqrMagnitude < 0.0001f)
                away = other.transform.forward;
            away.Normalize();

            float impulse = _spec.PlayerCollisionImpulse;
            otherBody.AddForce(away * impulse + Vector3.up * (impulse * 0.15f), ForceMode.Impulse);
        }

        private void ApplyColliderFromSpec()
        {
            if (_spec == null)
                return;
            if (_trigger == null)
                _trigger = GetComponent<BoxCollider>();
            if (_trigger == null)
                return;

            _trigger.isTrigger = true;
            _trigger.center = new Vector3(0f, _spec.HeightMetres * 0.5f, 0f);
            _trigger.size = new Vector3(
                Mathf.Max(0.4f, _spec.WidthMetres),
                Mathf.Max(0.4f, _spec.HeightMetres),
                Mathf.Max(0.4f, _spec.LengthMetres));
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!TrafficDebugSettings.DrawGizmos)
                return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(transform.position + Vector3.up * 0.6f, transform.forward * _obstacleProbeDistance);
        }
#endif
    }
}
