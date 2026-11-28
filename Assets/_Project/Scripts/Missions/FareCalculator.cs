using AutoSim.Core.Events;
using UnityEngine;

namespace AutoSim.Missions
{
    public static class FareCalculator
    {
        public static FareBreakdown Calculate(FareTable table, in FareContext ctx)
        {
            if (table == null)
                return FareBreakdown.Zero(ctx.MissionId);

            float baseFare = table.BaseFare;
            float distanceCharge = Mathf.Max(0f, ctx.DistanceKm) * table.PerKm;
            float waitingCharge = (Mathf.Max(0f, ctx.WaitSeconds) / 60f) * table.WaitingChargePerMinute;
            float smooth = Mathf.Clamp01(ctx.SmoothDriving01) * table.SmoothDrivingBonusMax;
            float collision = Mathf.Min(
                table.MaxCollisionPenalty,
                Mathf.Max(0, ctx.CollisionCount) * table.CollisionPenaltyPerHit);

            float subtotal = baseFare + distanceCharge + waitingCharge + smooth - collision;
            float night = 0f;
            if (ctx.IsNight && table.NightSurchargeMultiplier > 1f)
            {
                float withNight = subtotal * table.NightSurchargeMultiplier;
                night = withNight - subtotal;
                subtotal = withNight;
            }

            float total = Mathf.Max(0f, subtotal);

            return new FareBreakdown
            {
                MissionId = ctx.MissionId,
                BaseFare = baseFare,
                DistanceCharge = distanceCharge,
                WaitingCharge = waitingCharge,
                SmoothDrivingBonus = smooth,
                CollisionPenalty = collision,
                NightSurcharge = night,
                Total = total,
                DistanceKm = ctx.DistanceKm,
                WaitSeconds = ctx.WaitSeconds,
                CollisionCount = ctx.CollisionCount,
                IsNight = ctx.IsNight
            };
        }

        public static void EstimateRange(
            FareTable table,
            float distanceKm,
            bool isNight,
            out float minFare,
            out float maxFare)
        {
            var midCtx = new FareContext
            {
                DistanceKm = distanceKm,
                WaitSeconds = 0f,
                CollisionCount = 0,
                SmoothDriving01 = 0.5f,
                IsNight = isNight
            };
            FareBreakdown mid = Calculate(table, midCtx);
            float slack = table != null ? table.EstimateSlackFraction : 0.15f;
            minFare = Mathf.Max(0f, mid.Total * (1f - slack));
            maxFare = mid.Total * (1f + slack);
        }
    }
}
