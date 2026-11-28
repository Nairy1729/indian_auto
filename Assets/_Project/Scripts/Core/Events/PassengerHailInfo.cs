using UnityEngine;

namespace AutoSim.Core.Events
{
    /// <summary>Helper conversions between hail payload and mission request fields.</summary>
    public static class PassengerHailInfo
    {
        public static Vector3 ResolveDropoff(in PassengerHailPayload payload, float fallbackDistance = 80f)
        {
            if (payload.HasDropoff)
                return payload.DropoffPosition;
            return payload.WorldPosition + Vector3.forward * fallbackDistance;
        }

        public static float ResolveWeight(in PassengerHailPayload payload) =>
            payload.DestinationWeight > 0.01f ? payload.DestinationWeight : 1f;
    }
}
