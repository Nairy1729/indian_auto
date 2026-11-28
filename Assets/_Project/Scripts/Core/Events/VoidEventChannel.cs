using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Void Event Channel", fileName = "EVT_Void")]
    public sealed class VoidEventChannel : ScriptableObject
    {
        public event Action Raised;

        public void Raise()
        {
            Raised?.Invoke();
        }
    }
}
