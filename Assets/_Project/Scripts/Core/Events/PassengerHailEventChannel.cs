using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(
        menuName = "AutoSim/Events/Passenger Hail Event Channel",
        fileName = "EVT_Pedestrian_PassengerHail")]
    public sealed class PassengerHailEventChannel : ScriptableObject
    {
        public event Action<PassengerHailPayload> Raised;

        public void Raise(PassengerHailPayload payload) => Raised?.Invoke(payload);

        public void Raise(Vector3 worldPosition, int pedestrianInstanceId) =>
            Raise(new PassengerHailPayload(worldPosition, pedestrianInstanceId));
    }
}
