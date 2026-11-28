using System;

namespace AutoSim.Core.Events
{
    /// <summary>Payload for a finished ride. Raised by Missions (or test bridges); consumed by Economy/UI/Save.</summary>
    [Serializable]
    public struct RideCompletedInfo
    {
        public int FareEarned;
        public float DistanceKm;
        public float FuelSpentLitres;
        public float DamageAtEnd;
        public bool ReachedDailyTarget;

        public static RideCompletedInfo Create(
            int fareEarned,
            float distanceKm,
            float fuelSpentLitres,
            float damageAtEnd,
            bool reachedDailyTarget = false)
        {
            return new RideCompletedInfo
            {
                FareEarned = fareEarned,
                DistanceKm = distanceKm,
                FuelSpentLitres = fuelSpentLitres,
                DamageAtEnd = damageAtEnd,
                ReachedDailyTarget = reachedDailyTarget
            };
        }
    }
}
