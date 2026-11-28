using UnityEngine;

namespace AutoSim.Vehicle
{
    /// <summary>Read-only telemetry exposed for HUD / camera / audio. Updated by AutoRickshawController.</summary>
    public sealed class VehicleTelemetry : MonoBehaviour
    {
        public float SpeedKmh { get; private set; }
        public float RpmEstimate { get; private set; }
        public VehicleGear Gear { get; private set; }
        public float RollAngleDegrees { get; private set; }
        public float SteerAngleDegrees { get; private set; }
        public float BrakeAmount { get; private set; }
        public float ThrottleAmount { get; private set; }
        public float Damage { get; private set; }

        /// <summary>
        /// 0 = no drive (e.g. empty fuel). Economy/FuelSystem writes this; Vehicle never references Economy.
        /// </summary>
        public float DrivePowerMultiplier { get; private set; } = 1f;

        public void Set(
            float speedKmh,
            float rpmEstimate,
            VehicleGear gear,
            float rollAngleDegrees,
            float steerAngleDegrees,
            float brakeAmount,
            float throttleAmount)
        {
            SpeedKmh = speedKmh;
            RpmEstimate = rpmEstimate;
            Gear = gear;
            RollAngleDegrees = rollAngleDegrees;
            SteerAngleDegrees = steerAngleDegrees;
            BrakeAmount = brakeAmount;
            ThrottleAmount = throttleAmount;
        }

        public void SetDamage(float damage01To100) => Damage = Mathf.Clamp(damage01To100, 0f, 100f);

        public void SetDrivePowerMultiplier(float multiplier01) =>
            DrivePowerMultiplier = Mathf.Clamp01(multiplier01);
    }
}

