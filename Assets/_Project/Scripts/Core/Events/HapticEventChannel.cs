using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    /// <summary>Strength 0..1. Consumers (mobile vibration) arrive later; M8 only raises.</summary>
    [CreateAssetMenu(menuName = "AutoSim/Events/Haptic Event Channel", fileName = "EVT_World_Haptic")]
    public sealed class HapticEventChannel : ScriptableObject
    {
        public event Action<float> Raised;

        public void Raise(float strength01) => Raised?.Invoke(Mathf.Clamp01(strength01));
    }
}
