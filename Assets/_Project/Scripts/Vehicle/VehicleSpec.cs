using UnityEngine;

namespace AutoSim.Vehicle
{
    [CreateAssetMenu(menuName = "AutoSim/Vehicle/Vehicle Spec", fileName = "SO_Vehicle_Default")]
    public sealed class VehicleSpec : ScriptableObject
    {
        [Header("Body")]
        public float MassKg = 400f;
        public Vector3 CenterOfMassOffset = new Vector3(0f, -0.25f, -0.15f);
        public float Drag = 0.05f;
        public float AngularDrag = 0.5f;

        [Header("Wheels")]
        public float WheelRadius = 0.2f;
        [Tooltip("Degrees.")]
        public float MaxSteerAngle = 38f;
        [Tooltip("Seconds to reach full lock from centre.")]
        public float SteerTimeToLock = 0.25f;
        [Tooltip("Seconds to return to centre from full lock.")]
        public float SteerTimeToCenter = 0.35f;

        [Header("Engine")]
        [Tooltip("Max motor torque (Nm) applied to EACH rear wheel, scaled by TorqueCurve.")]
        public float MaxMotorTorqueNm = 180f;
        [Tooltip("X = normalised speed (0..1 of forward top speed), Y = torque multiplier 0..1.")]
        public AnimationCurve TorqueCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0.35f);
        public float TopSpeedKmh = 55f;
        public float ReverseTopSpeedKmh = 15f;
        [Tooltip("Small drive torque when throttle released and rolling slowly forward.")]
        public float IdleCreepTorqueNm = 12f;

        [Header("Brakes")]
        public float FrontBrakeTorqueNm = 600f;
        public float RearBrakeTorqueNm = 400f;
        public float HandbrakeTorqueNm = 1200f;

        [Header("Suspension")]
        public float SuspensionDistance = 0.18f;
        public float SuspensionSpring = 12000f;
        public float SuspensionDamper = 1500f;
        [Range(0f, 1f)]
        public float SuspensionTargetPosition = 0.5f;

        [Header("Anti-roll (rear)")]
        [Tooltip("Soft default — hard turn at top speed should still allow tip.")]
        public float RearAntiRollStiffness = 2800f;

        [Header("Tip-over")]
        public float TipOverRollDegrees = 60f;
        public float TipOverHoldSeconds = 3f;

        [Header("Recover")]
        public float RecoverLiftMetres = 0.5f;

        [Header("Telemetry / feel")]
        public float MaxEngineRpm = 4500f;
        public float IdleEngineRpm = 900f;
        [Tooltip("Speed (m/s) below which brake input can engage reverse.")]
        public float ReverseEngageSpeedMs = 0.6f;

        [Header("Weather grip")]
        [Tooltip("Wheel friction stiffness scale at full wetness (1 = dry). Applied on RuntimeVehicleStats, never by editing this asset at runtime.")]
        [Range(0.2f, 1f)] public float WetStiffnessMultiplier = 0.62f;

        [Header("Horns")]
        public AudioClip HornVariantA;
        public AudioClip HornVariantB;
        public AudioClip HornVariantC;

        public AudioClip HornVariant(int index)
        {
            switch (index)
            {
                case 1: return HornVariantB != null ? HornVariantB : HornVariantA;
                case 2: return HornVariantC != null ? HornVariantC : HornVariantA;
                default: return HornVariantA;
            }
        }
    }
}
