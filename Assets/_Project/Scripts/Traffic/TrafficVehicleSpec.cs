using UnityEngine;

namespace AutoSim.Traffic
{
    [CreateAssetMenu(menuName = "AutoSim/Traffic/Vehicle Spec", fileName = "SO_Traffic_Vehicle")]
    public sealed class TrafficVehicleSpec : ScriptableObject
    {
        public TrafficVehicleType VehicleType = TrafficVehicleType.Hatchback;

        [Header("Dimensions")]
        [Tooltip("Approximate vehicle length (m) — used for spacing and gap filtering.")]
        public float LengthMetres = 4.2f;
        [Tooltip("Approximate width (m).")]
        public float WidthMetres = 1.7f;
        [Tooltip("Approximate height (m) for visuals / collider.")]
        public float HeightMetres = 1.5f;

        [Header("Motion")]
        public float MaxSpeedKmh = 50f;
        [Tooltip("Acceleration (m/s²) when free.")]
        public float AccelerationMs2 = 3.5f;
        [Tooltip("Braking deceleration (m/s²).")]
        public float BrakeDecelerationMs2 = 8f;

        [Header("Behaviour")]
        [Range(0f, 1f)]
        [Tooltip("1 = strict lane centre; 0 = free to weave / filter gaps (two-wheelers).")]
        public float LaneDisciplineFactor = 0.85f;
        [Range(0f, 1f)]
        [Tooltip("Chance per think-tick to honk when blocked.")]
        public float HonkProbability = 0.15f;
        [Tooltip("How aggressively this type will squeeze past slower traffic when blocked.")]
        [Range(0f, 1f)]
        public float GapFilterAggressiveness = 0.2f;
        [Tooltip("If true, agent will dwell at BusStop waypoints.")]
        public bool StopsAtBusStops;
        [Tooltip("Seconds to wait at a bus stop.")]
        public float BusStopDwellSeconds = 4f;

        [Header("Player interaction")]
        [Tooltip("Impulse magnitude applied to the player Rigidbody on trigger contact.")]
        public float PlayerCollisionImpulse = 2.5f;

        public bool IsTwoWheeler =>
            VehicleType == TrafficVehicleType.Motorcycle ||
            VehicleType == TrafficVehicleType.Scooter;
    }
}
