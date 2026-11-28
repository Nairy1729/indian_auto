using AutoSim.Core.Input;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AutoSim.Input
{
    /// <summary>
    /// Touch / on-screen button driven input. UI HoldButtons call the Set* methods.
    /// Optional keyboard (Input System) for Editor play without a phone.
    /// Wheel / tilt schemes are lightweight overlays on the same buffer.
    /// </summary>
    public sealed class TouchVehicleInput : MonoBehaviour, IVehicleInputProvider
    {
        [SerializeField] bool _enableKeyboardDebug = true;
        [SerializeField] ControlScheme _scheme = ControlScheme.Buttons;
        [SerializeField] [Range(0.25f, 2f)] float _steeringSensitivity = 1f;
        [SerializeField] [Range(0f, 1f)] float _steeringAssist;
        [SerializeField] float _tiltDeadZone = 0.12f;
        [SerializeField] float _tiltSensitivity = 1.6f;
        [SerializeField] float _tiltCalibration;

        float _steerLeft;
        float _steerRight;
        float _throttle;
        float _brake;
        float _handbrake;
        float _wheelSteer;
        bool _horn;
        bool _recover;
        bool _cameraToggle;

        public ControlScheme Scheme => _scheme;
        public float SteeringSensitivity => _steeringSensitivity;

        public void ApplySettings(PlayerSettingsData settings)
        {
            if (settings == null)
                return;
            _scheme = (ControlScheme)Mathf.Clamp(settings.ControlScheme, 0, 2);
            _steeringSensitivity = Mathf.Clamp(settings.SteeringSensitivity, 0.25f, 2f);
            _steeringAssist = Mathf.Clamp01(settings.SteeringAssist);
            _tiltDeadZone = Mathf.Clamp(settings.TiltDeadZone < 0.01f ? 0.12f : settings.TiltDeadZone, 0.02f, 0.6f);
            _tiltSensitivity = settings.TiltSensitivity < 0.1f ? 1.6f : settings.TiltSensitivity;
            _tiltCalibration = settings.TiltCalibration;
        }

        public void SetSteeringAssist(float value) => _steeringAssist = Mathf.Clamp01(value);

        public void SetTiltDeadZone(float value) => _tiltDeadZone = Mathf.Clamp(value, 0.02f, 0.6f);

        public void CalibrateTilt()
        {
            _tiltCalibration = ReadTiltRaw();
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
            {
                save.Data.Settings.TiltCalibration = _tiltCalibration;
                save.Save();
            }
        }

        public void SetScheme(ControlScheme scheme) => _scheme = scheme;

        public void SetSteeringSensitivity(float value) =>
            _steeringSensitivity = Mathf.Clamp(value, 0.25f, 2f);

        public void SetWheelSteer(float value) => _wheelSteer = Mathf.Clamp(value, -1f, 1f);

        void Start()
        {
            if (GameServices.TryGetSave(out ISaveService save))
                ApplySettings(save.Data.Settings);
        }

        public VehicleInputState GetState()
        {
            float steer = ResolveSteer();
            float throttle = _throttle;
            float brake = _brake;
            float handbrake = _handbrake;
            bool horn = _horn;
            bool recover = _recover;
            bool cameraToggle = _cameraToggle;

            if (_enableKeyboardDebug)
                ApplyKeyboard(ref steer, ref throttle, ref brake, ref handbrake, ref horn, ref recover, ref cameraToggle);

            steer = ApplyAssist(Mathf.Clamp(steer * _steeringSensitivity, -1f, 1f));

            var state = new VehicleInputState
            {
                Steer = steer,
                Throttle = Mathf.Clamp01(throttle),
                Brake = Mathf.Clamp01(brake),
                Handbrake = Mathf.Clamp01(handbrake),
                HornPressed = horn,
                RecoverPressed = recover,
                CameraTogglePressed = cameraToggle
            };

            _horn = false;
            _recover = false;
            _cameraToggle = false;

            return state;
        }

        float ResolveSteer()
        {
            switch (_scheme)
            {
                case ControlScheme.Wheel:
                    return _wheelSteer;
                case ControlScheme.Tilt:
                    return ReadTiltSteer();
                default:
                    return Mathf.Clamp(_steerRight - _steerLeft, -1f, 1f);
            }
        }

        float ApplyAssist(float steer)
        {
            float speed01 = Mathf.Clamp01(SpeedSample.Kmh / 55f);
            float keep = Mathf.Lerp(1f, Mathf.Lerp(1f, 0.45f, speed01), _steeringAssist);
            return steer * keep;
        }

        float ReadTiltSteer()
        {
            float raw = ReadTiltRaw() - _tiltCalibration;
            float mag = Mathf.Abs(raw);
            if (mag < _tiltDeadZone)
                return 0f;
            float shaped = Mathf.Sign(raw) * (mag - _tiltDeadZone);
            return Mathf.Clamp(shaped * _tiltSensitivity, -1f, 1f);
        }

        static float ReadTiltRaw()
        {
            Accelerometer accelerometer = Accelerometer.current;
            if (accelerometer == null)
                return 0f;
            if (!accelerometer.enabled)
                InputSystem.EnableDevice(accelerometer);
            return accelerometer.acceleration.ReadValue().x;
        }

        public void SetSteerLeft(float value) => _steerLeft = Mathf.Clamp01(value);
        public void SetSteerRight(float value) => _steerRight = Mathf.Clamp01(value);
        public void SetThrottle(float value) => _throttle = Mathf.Clamp01(value);
        public void SetBrake(float value) => _brake = Mathf.Clamp01(value);
        public void SetHandbrake(float value) => _handbrake = Mathf.Clamp01(value);

        public void PulseHorn() => _horn = true;
        public void PulseRecover() => _recover = true;
        public void PulseCameraToggle() => _cameraToggle = true;

        public void SetSteerLeftPressed(bool pressed) => _steerLeft = pressed ? 1f : 0f;
        public void SetSteerRightPressed(bool pressed) => _steerRight = pressed ? 1f : 0f;
        public void SetThrottlePressed(bool pressed) => _throttle = pressed ? 1f : 0f;
        public void SetBrakePressed(bool pressed) => _brake = pressed ? 1f : 0f;
        public void SetHandbrakePressed(bool pressed) => _handbrake = pressed ? 1f : 0f;

        static void ApplyKeyboard(
            ref float steer,
            ref float throttle,
            ref float brake,
            ref float handbrake,
            ref bool horn,
            ref bool recover,
            ref bool cameraToggle)
        {
            Keyboard kb = Keyboard.current;
            if (kb == null)
                return;

            float kSteer = 0f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) kSteer -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) kSteer += 1f;
            if (Mathf.Abs(kSteer) > Mathf.Abs(steer))
                steer = kSteer;

            if (kb.wKey.isPressed || kb.upArrowKey.isPressed)
                throttle = 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed)
                brake = 1f;
            if (kb.spaceKey.isPressed)
                handbrake = 1f;
            if (kb.hKey.wasPressedThisFrame)
                horn = true;
            if (kb.rKey.wasPressedThisFrame)
                recover = true;
            if (kb.cKey.wasPressedThisFrame)
                cameraToggle = true;
        }
    }
}
