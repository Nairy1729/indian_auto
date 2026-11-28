using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    /// <summary>
    /// Payload when a pedestrian or spot hails the player auto.
    /// Pedestrians raise position + instance id; spots may also set dropoff.
    /// </summary>
    [Serializable]
    public struct PassengerHailPayload
    {
        public Vector3 WorldPosition;
        public int PedestrianInstanceId;
        public Vector3 DropoffPosition;
        public bool HasDropoff;
        public float DestinationWeight;
        public string Label;

        public PassengerHailPayload(Vector3 worldPosition, int pedestrianInstanceId)
        {
            WorldPosition = worldPosition;
            PedestrianInstanceId = pedestrianInstanceId;
            DropoffPosition = default;
            HasDropoff = false;
            DestinationWeight = 1f;
            Label = null;
        }

        public PassengerHailPayload(
            Vector3 worldPosition,
            int pedestrianInstanceId,
            Vector3 dropoffPosition,
            float destinationWeight,
            string label)
        {
            WorldPosition = worldPosition;
            PedestrianInstanceId = pedestrianInstanceId;
            DropoffPosition = dropoffPosition;
            HasDropoff = true;
            DestinationWeight = Mathf.Max(0.01f, destinationWeight);
            Label = label;
        }
    }
}
