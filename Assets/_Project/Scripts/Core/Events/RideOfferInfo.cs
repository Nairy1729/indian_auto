using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [Serializable]
    public struct RideOfferInfo
    {
        public int MissionId;
        public Vector3 PickupPosition;
        public Vector3 DropoffPosition;
        public float EstimatedFareMin;
        public float EstimatedFareMax;
        public string Label;

        public RideOfferInfo(
            int missionId,
            Vector3 pickupPosition,
            Vector3 dropoffPosition,
            float estimatedFareMin,
            float estimatedFareMax,
            string label = null)
        {
            MissionId = missionId;
            PickupPosition = pickupPosition;
            DropoffPosition = dropoffPosition;
            EstimatedFareMin = estimatedFareMin;
            EstimatedFareMax = estimatedFareMax;
            Label = label;
        }
    }
}
