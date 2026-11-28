using System;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Bool Event Channel", fileName = "EVT_Bool")]
    public sealed class BoolEventChannel : ScriptableObject
    {
        public event Action<bool> Raised;

        public void Raise(bool value) => Raised?.Invoke(value);
    }
}
