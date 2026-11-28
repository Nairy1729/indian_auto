using System;
using AutoSim.Core.Save;
using UnityEngine;

namespace AutoSim.Core.Events
{
    [CreateAssetMenu(menuName = "AutoSim/Events/Day Ended Event Channel", fileName = "EVT_Mission_DayEnded")]
    public sealed class DayEndedEventChannel : ScriptableObject
    {
        public event Action<EndOfDaySummary> Raised;

        public void Raise(EndOfDaySummary summary) => Raised?.Invoke(summary);
    }
}
