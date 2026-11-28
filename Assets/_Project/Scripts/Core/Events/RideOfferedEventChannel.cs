using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Ride Offered Event Channel", fileName = "EVT_Mission_RideOffered")]
    public sealed class RideOfferedEventChannel : ScriptableObject
    {
        public event Action<RideOfferInfo> Raised;

        public void Raise(RideOfferInfo info) => Raised?.Invoke(info);
    }
}
