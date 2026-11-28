using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/String", fileName = "EVT_String")]
    public sealed class StringEventChannel : ScriptableObject
    {
        public event Action<string> Raised;

        public void Raise(string value) => Raised?.Invoke(value);
    }
}
