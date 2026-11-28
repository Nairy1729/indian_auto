using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Fare Paid Event Channel", fileName = "EVT_Economy_FarePaid")]
    public sealed class FarePaidEventChannel : ScriptableObject
    {
        public event Action<FareBreakdown> Raised;

        public void Raise(FareBreakdown breakdown) => Raised?.Invoke(breakdown);
    }
}
