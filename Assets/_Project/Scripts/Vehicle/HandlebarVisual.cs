using UnityEngine;

namespace AutoSim.Vehicle
{
    public sealed class HandlebarVisual : MonoBehaviour
    {
        [SerializeField] Transform _handlebar;
        [SerializeField] VehicleTelemetry _telemetry;
        [SerializeField] VehicleSpec _spec;
        [Tooltip("Local axis degrees at full lock (matches MaxSteerAngle mapping).")]
        [SerializeField] Vector3 _axisAtFullLock = new Vector3(0f, 0f, 1f);
        [SerializeField] float _visualSteerScale = 1f;

        Quaternion _restLocal;

        public void Configure(Transform handlebar, VehicleTelemetry telemetry, VehicleSpec spec)
        {
            _handlebar = handlebar;
            _telemetry = telemetry;
            _spec = spec;
            CacheRest();
        }

        void Awake() => CacheRest();

        void CacheRest()
        {
            if (_handlebar != null)
                _restLocal = _handlebar.localRotation;
        }

        void LateUpdate()
        {
            if (_handlebar == null || _telemetry == null || _spec == null)
                return;

            float max = Mathf.Max(1f, _spec.MaxSteerAngle);
            float t = Mathf.Clamp(_telemetry.SteerAngleDegrees / max, -1f, 1f) * _visualSteerScale;
            _handlebar.localRotation = _restLocal * Quaternion.Euler(_axisAtFullLock * (_spec.MaxSteerAngle * t));
        }
    }
}
