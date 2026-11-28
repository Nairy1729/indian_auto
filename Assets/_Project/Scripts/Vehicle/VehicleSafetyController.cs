using UnityEngine;

namespace AutoSim.Vehicle
{
    /// <summary>
    /// Tracks last grounded road point; respawns when out of bounds or fallen through world.
    /// Tip-over prompt is raised by <see cref="AutoRickshawController"/> via tip-over channel (≥3s).
    /// </summary>
    [RequireComponent(typeof(AutoRickshawController))]
    public sealed class VehicleSafetyController : MonoBehaviour
    {
        [SerializeField] AutoRickshawController _controller;
        [SerializeField] float _minWorldY = -5f;
        [SerializeField] float _boundsRadius = 0f;
        [SerializeField] Vector3 _boundsCenter = Vector3.zero;
        [SerializeField] bool _useRadialBounds;
        [SerializeField] float _respawnLift = 0.6f;

        Vector3 _lastRoadPoint;
        float _lastRoadYaw;
        bool _hasRoadPoint;

        public Vector3 LastRoadPoint => _lastRoadPoint;
        public bool HasRoadPoint => _hasRoadPoint;

        public void Configure(AutoRickshawController controller, float minWorldY = -5f, float boundsRadius = 0f)
        {
            _controller = controller;
            _minWorldY = minWorldY;
            _boundsRadius = boundsRadius;
            _useRadialBounds = boundsRadius > 1f;
        }

        void Awake()
        {
            if (_controller == null)
                _controller = GetComponent<AutoRickshawController>();
            CaptureRoadPoint(force: true);
        }

        void FixedUpdate()
        {
            if (_controller == null)
                return;

            if (_controller.AnyWheelGrounded())
                CaptureRoadPoint(force: false);

            if (IsOutOfBounds())
                RespawnToLastRoad();
        }

        public void RespawnToLastRoad()
        {
            if (_controller == null)
                return;

            Vector3 pos = _hasRoadPoint ? _lastRoadPoint : transform.position;
            pos.y += _respawnLift;
            Quaternion rot = Quaternion.Euler(0f, _lastRoadYaw, 0f);
            transform.SetPositionAndRotation(pos, rot);

            var body = GetComponent<Rigidbody>();
            if (body != null)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            _controller.Recover();
        }

        void CaptureRoadPoint(bool force)
        {
            Vector3 p = transform.position;
            if (!force && _hasRoadPoint && (p - _lastRoadPoint).sqrMagnitude < 0.25f)
                return;

            _lastRoadPoint = p;
            _lastRoadYaw = transform.eulerAngles.y;
            _hasRoadPoint = true;
        }

        bool IsOutOfBounds()
        {
            if (transform.position.y < _minWorldY)
                return true;

            if (_useRadialBounds && _boundsRadius > 1f)
            {
                Vector3 flat = transform.position - _boundsCenter;
                flat.y = 0f;
                if (flat.sqrMagnitude > _boundsRadius * _boundsRadius)
                    return true;
            }

            return false;
        }
    }
}
