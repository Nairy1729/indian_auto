using AutoSim.Core.Events;
using AutoSim.Core.Input;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using AutoSim.Vehicle;
using Unity.Cinemachine;
using UnityEngine;

namespace AutoSim.Camera
{
    /// <summary>Chase / Hood / Orbit Cinemachine 3 cameras. HUD or keyboard cycles modes.</summary>
    [DefaultExecutionOrder(100)]
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] CinemachineCamera _chaseCamera;
        [SerializeField] CinemachineCamera _hoodCamera;
        [SerializeField] CinemachineCamera _orbitCamera;
        [SerializeField] VehicleTelemetry _telemetry;
        [SerializeField] VehicleInputBuffer _inputBuffer;
        [SerializeField] float _baseFov = 50f;
        [SerializeField] float _maxFov = 62f;
        [SerializeField] float _fovSpeedKmh = 55f;
        [SerializeField] float _followDamping = 1.2f;
        [SerializeField] int _activePriority = 20;
        [SerializeField] int _inactivePriority = 0;
        [SerializeField] BoolEventChannel _hoodActiveChannel;

        CameraMode _mode = CameraMode.Chase;

        public CameraMode Mode => _mode;

        public void Configure(
            CinemachineCamera chaseCamera,
            CinemachineCamera hoodCamera,
            CinemachineCamera orbitCamera,
            VehicleTelemetry telemetry,
            VehicleInputBuffer inputBuffer,
            Transform followTarget,
            Transform lookAtTarget,
            Transform hoodAnchor)
        {
            _chaseCamera = chaseCamera;
            _hoodCamera = hoodCamera;
            _orbitCamera = orbitCamera;
            _telemetry = telemetry;
            _inputBuffer = inputBuffer;

            WireCamera(_chaseCamera, followTarget, lookAtTarget);
            WireCamera(_hoodCamera, hoodAnchor != null ? hoodAnchor : lookAtTarget, lookAtTarget);
            WireCamera(_orbitCamera, followTarget, lookAtTarget);

            if (_chaseCamera != null)
            {
                var follow = _chaseCamera.GetComponent<CinemachineFollow>();
                if (follow != null)
                {
                    var tracker = follow.TrackerSettings;
                    tracker.PositionDamping = new Vector3(_followDamping, _followDamping, _followDamping);
                    follow.TrackerSettings = tracker;
                }

                var lens = _chaseCamera.Lens;
                lens.FieldOfView = _baseFov;
                _chaseCamera.Lens = lens;
            }

            ApplyMode();
        }

        void Start()
        {
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
            {
                int mode = Mathf.Clamp(save.Data.Settings.CameraDefault, 0, 2);
                SetMode((CameraMode)mode);
            }
        }

        static void WireCamera(CinemachineCamera cam, Transform follow, Transform lookAt)
        {
            if (cam == null)
                return;
            cam.Follow = follow;
            cam.LookAt = lookAt;
        }

        void Update()
        {
            if (_inputBuffer != null && _inputBuffer.ConsumeCameraToggle())
                CycleMode();
        }

        void LateUpdate()
        {
            UpdateChaseFov();
        }

        public void CycleMode()
        {
            _mode = (CameraMode)(((int)_mode + 1) % 3);
            ApplyMode();
        }

        public void SetMode(CameraMode mode)
        {
            _mode = mode;
            ApplyMode();
        }

        void ApplyMode()
        {
            SetPriority(_chaseCamera, _mode == CameraMode.Chase);
            SetPriority(_hoodCamera, _mode == CameraMode.Hood);
            SetPriority(_orbitCamera, _mode == CameraMode.Orbit);
            _hoodActiveChannel?.Raise(_mode == CameraMode.Hood);
        }

        void SetPriority(CinemachineCamera cam, bool active)
        {
            if (cam == null)
                return;
            cam.Priority = active ? _activePriority : _inactivePriority;
        }

        void UpdateChaseFov()
        {
            if (_chaseCamera == null || _mode != CameraMode.Chase)
                return;

            float speed = _telemetry != null ? _telemetry.SpeedKmh : 0f;
            float t = _fovSpeedKmh > 0.01f ? Mathf.Clamp01(speed / _fovSpeedKmh) : 0f;
            var lens = _chaseCamera.Lens;
            lens.FieldOfView = Mathf.Lerp(_baseFov, _maxFov, t);
            _chaseCamera.Lens = lens;
        }
    }
}
