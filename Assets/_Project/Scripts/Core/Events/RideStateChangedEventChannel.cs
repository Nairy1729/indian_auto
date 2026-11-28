using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Ride State Changed Event Channel", fileName = "EVT_Mission_RideStateChanged")]
    public sealed class RideStateChangedEventChannel : ScriptableObject
    {
        public event Action<RideStateChangedInfo> Raised;

        public void Raise(RideStateChangedInfo info) => Raised?.Invoke(info);
    }
}
