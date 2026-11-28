using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Ride Completed Event Channel", fileName = "EVT_Mission_RideCompleted")]
    public sealed class RideCompletedEventChannel : ScriptableObject
    {
        public event Action<RideCompletedInfo> Raised;

        public void Raise(RideCompletedInfo info) => Raised?.Invoke(info);
    }
}
