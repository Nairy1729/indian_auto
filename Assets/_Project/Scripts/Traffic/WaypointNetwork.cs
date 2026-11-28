using System;
using System.Collections.Generic;
using UnityEngine;

namespace AutoSim.Traffic
{
    /// <summary>
    /// Baked traffic graph. M3 Road Builder / Town01 write lanes via <see cref="AddLane"/>;
    /// M4 agents consume them at runtime.
    /// </summary>
    [CreateAssetMenu(menuName = "AutoSim/Traffic/Waypoint Network", fileName = "SO_Traffic_WaypointNetwork")]
    public sealed class WaypointNetwork : ScriptableObject
    {
        public string NetworkId = "default";
        public bool ClosedLoops = true;

        [Tooltip("Stable ids matching TrafficSignal.SignalId in the scene.")]
        public string[] SignalIds = Array.Empty<string>();

        [SerializeField]
        private List<WaypointLane> _lanes = new List<WaypointLane>();

        public IReadOnlyList<WaypointLane> Lanes => _lanes;
        public int LaneCount => _lanes != null ? _lanes.Count : 0;

        public void ClearLanes()
        {
            if (_lanes == null)
                _lanes = new List<WaypointLane>();
            else
                _lanes.Clear();
        }

        public void AddLane(WaypointLane lane)
        {
            if (lane == null)
                return;
            if (_lanes == null)
                _lanes = new List<WaypointLane>();
            _lanes.Add(lane);
        }

        public WaypointLane GetLane(int index)
        {
            if (_lanes == null || index < 0 || index >= _lanes.Count)
                return null;
            return _lanes[index];
        }

        public bool TryGetNode(int laneIndex, int nodeIndex, out WaypointNode node)
        {
            node = default;
            WaypointLane lane = GetLane(laneIndex);
            if (lane == null || lane.Nodes == null || nodeIndex < 0 || nodeIndex >= lane.Nodes.Count)
                return false;
            node = lane.Nodes[nodeIndex];
            return true;
        }

        public float GetSpeedLimitKmh(int laneIndex, int nodeIndex)
        {
            if (!TryGetNode(laneIndex, nodeIndex, out WaypointNode node))
                return 40f;
            if (node.SpeedLimitKmh > 0.01f)
                return node.SpeedLimitKmh;
            WaypointLane lane = GetLane(laneIndex);
            return lane != null && lane.DefaultSpeedLimitKmh > 0.01f ? lane.DefaultSpeedLimitKmh : 40f;
        }

        public int CountWaypoints()
        {
            int total = 0;
            if (_lanes == null)
                return 0;
            for (int i = 0; i < _lanes.Count; i++)
            {
                if (_lanes[i]?.Nodes != null)
                    total += _lanes[i].Nodes.Count;
            }

            return total;
        }

        /// <summary>Editor/bake helper — re-link every lane from <see cref="ClosedLoops"/>.</summary>
        public void EditorRelinkAll()
        {
            if (_lanes == null)
                return;
            for (int i = 0; i < _lanes.Count; i++)
                _lanes[i]?.Relink(ClosedLoops);
        }

        public int EnsureSignalId(string signalId)
        {
            if (string.IsNullOrEmpty(signalId))
                return -1;
            if (SignalIds == null)
                SignalIds = Array.Empty<string>();
            for (int i = 0; i < SignalIds.Length; i++)
            {
                if (SignalIds[i] == signalId)
                    return i;
            }

            var next = new string[SignalIds.Length + 1];
            Array.Copy(SignalIds, next, SignalIds.Length);
            next[SignalIds.Length] = signalId;
            SignalIds = next;
            return SignalIds.Length - 1;
        }
    }
}
