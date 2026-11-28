using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Damage Event Channel", fileName = "EVT_Vehicle_Damage")]
    public sealed class DamageEventChannel : ScriptableObject
    {
        public event Action<float> Raised;

        /// <param name="damage01To100">Current cumulative damage in range 0..100.</param>
        public void Raise(float damage01To100)
        {
            Raised?.Invoke(damage01To100);
        }
    }
}
