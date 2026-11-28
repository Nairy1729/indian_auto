using System;

namespace AutoSim.Core.Events
{
    /// <summary>Fare result raised on ride complete so Economy (M7) can credit the wallet.</summary>
    [Serializable]
    public struct FareBreakdown
    {
        public int MissionId;
        public float BaseFare;
        public float DistanceCharge;
        public float WaitingCharge;
        public float SmoothDrivingBonus;
        public float CollisionPenalty;
        public float NightSurcharge;
        public float Total;
        public float DistanceKm;
        public float WaitSeconds;
        public int CollisionCount;
        public bool IsNight;

        public static FareBreakdown Zero(int missionId) => new FareBreakdown { MissionId = missionId };
    }
}
