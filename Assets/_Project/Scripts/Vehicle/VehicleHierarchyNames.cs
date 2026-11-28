namespace AutoSim.Vehicle
{
    /// <summary>Expected child names on SM_Auto01.fbx (and placeholder fallback).</summary>
    public static class VehicleHierarchyNames
    {
        public const string Body = "Body";
        public const string WheelF = "Wheel_F";
        public const string WheelRL = "Wheel_RL";
        public const string WheelRR = "Wheel_RR";
        public const string Handlebar = "Handlebar";
        public const string Canopy = "Canopy";
        public const string Follow = "Follow";
        public const string LookAt = "LookAt";
        public const string HoodAnchor = "HoodAnchor";
        /// <summary>Optional passenger seat anchor under Body (M6). Created by boarding if missing.</summary>
        public const string PassengerSeat = "PassengerSeat";
    }
}
