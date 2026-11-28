using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Horn Pulse", fileName = "EVT_Vehicle_HornPulse")]
    public sealed class HornPulseEventChannel : ScriptableObject
    {
        public event Action<Vector3> Raised;

        public void Raise(Vector3 worldPosition) => Raised?.Invoke(worldPosition);
    }
}
