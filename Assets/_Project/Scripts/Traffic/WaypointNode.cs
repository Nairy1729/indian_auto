using System;
using UnityEngine;

namespace AutoSim.Traffic
{
    /// <summary>
    /// Single point on a traffic lane. Extended in M4 with flags / signal / soft branch.
    /// </summary>
    [Serializable]
    public struct WaypointNode
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public float SpeedLimitKmh;
        /// <summary>Next node index within the same lane; -1 = end.</summary>
        public int NextIndex;
        public WaypointFlags Flags;
        /// <summary>Index into <see cref="WaypointNetwork.SignalIds"/>; -1 = none.</summary>
        public int SignalIndex;
        /// <summary>Optional soft lane-change target lane; -1 = none.</summary>
        public int BranchLaneIndex;
        /// <summary>Node index within <see cref="BranchLaneIndex"/>.</summary>
        public int BranchNodeIndex;
        [Range(0f, 1f)]
        public float BranchProbability;

        public WaypointNode(Vector3 position, Quaternion rotation, float speedLimitKmh = 40f, int nextIndex = -1)
        {
            Position = position;
            Rotation = rotation;
            SpeedLimitKmh = speedLimitKmh;
            NextIndex = nextIndex;
            Flags = WaypointFlags.SpawnAllowed;
            SignalIndex = -1;
            BranchLaneIndex = -1;
            BranchNodeIndex = -1;
            BranchProbability = 0f;
        }
    }
}
