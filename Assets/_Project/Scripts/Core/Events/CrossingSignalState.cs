using UnityEngine;

namespace AutoSim.Core.Events
{
    /// <summary>
    /// Shared pedestrian-walk permission for zebra / signalled crossings.
    /// TrafficSignal (M4) writes; PedestrianAgent reads. Null / missing asset = treat as walk allowed (stub-friendly).
    /// </summary>
    [CreateAssetMenu(
        menuName = "AutoSim/Events/Crossing Signal State",
        fileName = "SO_Traffic_CrossingSignalState")]
    public sealed class CrossingSignalState : ScriptableObject
    {
        [Tooltip("True when pedestrians may enter the crossing (green / walk).")]
        [SerializeField] bool _isPedestrianWalk = true;

        public bool IsPedestrianWalk
        {
            get => _isPedestrianWalk;
            set => _isPedestrianWalk = value;
        }

        /// <summary>If state is null, crossings are considered open (M4 incomplete).</summary>
        public static bool AllowsWalk(CrossingSignalState state)
        {
            return state == null || state._isPedestrianWalk;
        }
    }
}
