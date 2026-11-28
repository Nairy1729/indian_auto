using AutoSim.Core.Events;
using AutoSim.Core.Input;

namespace AutoSim.Core.Monetisation
{
    /// <summary>
    /// Hard rule: never show an ad while a ride is active or vehicle speed is above 1 km/h.
    /// Direct rewards (remove-ads) use the same gate so a placement cannot fire while driving.
    /// </summary>
    public static class AdGate
    {
        public const float MaxSpeedKmh = 1f;

        public static bool RideActive { get; private set; }

        public static void NoteRideState(RideMissionStateId state)
        {
            RideActive = state != RideMissionStateId.Completed
                && state != RideMissionStateId.Failed;
        }

        public static bool Allows(out string reason)
        {
            if (RideActive)
            {
                reason = "ride active";
                return false;
            }

            if (SpeedSample.Kmh > MaxSpeedKmh)
            {
                reason = "vehicle speed > 1 km/h";
                return false;
            }

            reason = null;
            return true;
        }
    }
}
