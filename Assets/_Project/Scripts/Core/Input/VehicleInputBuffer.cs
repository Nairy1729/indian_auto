using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Core.Input
{
    /// <summary>
    /// Scene bridge: Input writes, Vehicle reads. Lives in Core so neither domain references the other.
    /// </summary>
    public sealed class VehicleInputBuffer : MonoBehaviour
    {
        VehicleInputState _held;
        bool _horn;
        bool _recover;
        bool _cameraToggle;

        public VehicleInputState Current
        {
            get
            {
                if (GameServices.Pause != null && GameServices.Pause.InputBlocked)
                {
                    return default;
                }

                VehicleInputState s = _held;
                s.HornPressed = _horn;
                s.RecoverPressed = _recover;
                s.CameraTogglePressed = _cameraToggle;
                return s;
            }
        }

        public void Write(in VehicleInputState state)
        {
            if (GameServices.Pause != null && GameServices.Pause.InputBlocked)
            {
                _held = default;
                _horn = false;
                _recover = false;
                _cameraToggle = false;
                return;
            }

            _held.Steer = state.Steer;
            _held.Throttle = state.Throttle;
            _held.Brake = state.Brake;
            _held.Handbrake = state.Handbrake;

            if (state.HornPressed) _horn = true;
            if (state.RecoverPressed) _recover = true;
            if (state.CameraTogglePressed) _cameraToggle = true;
        }

        public void ClearVehiclePulses()
        {
            _horn = false;
            _recover = false;
        }

        public bool ConsumeCameraToggle()
        {
            if (!_cameraToggle)
                return false;
            _cameraToggle = false;
            return true;
        }
    }
}
