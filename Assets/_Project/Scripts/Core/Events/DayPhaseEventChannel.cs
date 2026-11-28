using System;
using AutoSim.Core.World;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Day Phase Event Channel", fileName = "EVT_World_DayPhase")]
    public sealed class DayPhaseEventChannel : ScriptableObject
    {
        public event Action<DayPhase> Raised;

        public void Raise(DayPhase phase) => Raised?.Invoke(phase);
    }
}
