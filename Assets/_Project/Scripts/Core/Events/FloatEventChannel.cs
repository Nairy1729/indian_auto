using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Float Event Channel", fileName = "EVT_Float")]
    public sealed class FloatEventChannel : ScriptableObject
    {
        public event Action<float> Raised;

        public void Raise(float value) => Raised?.Invoke(value);
    }
}
