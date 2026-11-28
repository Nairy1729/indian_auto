using UnityEngine;

namespace AutoSim.Missions
{
    [CreateAssetMenu(menuName = "AutoSim/Missions/Fare Table", fileName = "SO_Fare_Default")]
    public sealed class FareTable : ScriptableObject
    {
        [Header("Base")]
        [Min(0f)] public float BaseFare = 30f;
        [Min(0f)] public float PerKm = 12f;

        [Header("Waiting")]
        [Tooltip("Rupees charged per minute of waiting while passenger is aboard and vehicle is nearly stopped.")]
        [Min(0f)] public float WaitingChargePerMinute = 5f;
        [Min(0f)] public float WaitingSpeedThresholdKmh = 2f;

        [Header("Bonuses / Penalties")]
        [Min(0f)] public float SmoothDrivingBonusMax = 15f;
        [Min(0f)] public float CollisionPenaltyPerHit = 10f;
        [Min(0f)] public float MaxCollisionPenalty = 50f;

        [Header("Night surcharge")]
        [Range(0f, 23.99f)] public float NightStartHour = 22f;
        [Range(0f, 23.99f)] public float NightEndHour = 5f;
        [Min(0f)] public float NightSurchargeMultiplier = 1.25f;

        [Header("Estimates")]
        [Min(0f)] public float EstimateSlackFraction = 0.15f;

        public bool IsNightHour(float hourOfDay24)
        {
            hourOfDay24 = Mathf.Repeat(hourOfDay24, 24f);
            if (NightStartHour <= NightEndHour)
                return hourOfDay24 >= NightStartHour && hourOfDay24 < NightEndHour;
            return hourOfDay24 >= NightStartHour || hourOfDay24 < NightEndHour;
        }
    }
}
