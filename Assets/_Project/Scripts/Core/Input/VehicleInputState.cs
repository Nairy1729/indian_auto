namespace AutoSim.Core.Input
{
    /// <summary>
    /// Frame input snapshot shared across Input → Vehicle without cross-asmdef coupling.
    /// Steer: -1 left … +1 right. Throttle/Brake/Handbrake/Horn/Recover/CameraToggle: 0..1 or pulse.
    /// </summary>
    public struct VehicleInputState
    {
        public float Steer;
        public float Throttle;
        public float Brake;
        public float Handbrake;
        public bool HornPressed;
        public bool RecoverPressed;
        public bool CameraTogglePressed;

        public static VehicleInputState Zero => default;
    }
}
