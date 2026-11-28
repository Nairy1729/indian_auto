using System;
using AutoSim.Core.Events;
using UnityEngine;

namespace AutoSim.Passenger
{
    /// <summary>Immutable ride request generated from a hail or <see cref="PassengerSpot"/>.</summary>
    [Serializable]
    public sealed class PassengerRequest
    {
        public int RequestId { get; }
        public Vector3 PickupPosition { get; }
        public Vector3 DropoffPosition { get; }
        public float DestinationWeight { get; }
        public string Label { get; }
        public Transform PassengerVisual { get; private set; }
        public PassengerSpot SourceSpot { get; }

        public PassengerRequest(
            int requestId,
            Vector3 pickupPosition,
            Vector3 dropoffPosition,
            float destinationWeight,
            string label = null,
            Transform passengerVisual = null,
            PassengerSpot sourceSpot = null)
        {
            RequestId = requestId;
            PickupPosition = pickupPosition;
            DropoffPosition = dropoffPosition;
            DestinationWeight = Mathf.Max(0.01f, destinationWeight);
            Label = label ?? $"Request-{requestId}";
            PassengerVisual = passengerVisual;
            SourceSpot = sourceSpot;
        }

        public static PassengerRequest FromHail(in PassengerHailPayload hail, Transform passengerVisual = null)
        {
            return new PassengerRequest(
                hail.PedestrianInstanceId != 0 ? hail.PedestrianInstanceId : System.Environment.TickCount,
                hail.WorldPosition,
                PassengerHailInfo.ResolveDropoff(hail),
                PassengerHailInfo.ResolveWeight(hail),
                hail.Label,
                passengerVisual);
        }

        public void BindVisual(Transform visual) => PassengerVisual = visual;

        public PassengerHailPayload ToHailPayload() =>
            new PassengerHailPayload(
                PickupPosition,
                RequestId,
                DropoffPosition,
                DestinationWeight,
                Label);
    }
}
