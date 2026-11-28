using System;
using System.Collections.Generic;
using UnityEngine;

namespace AutoSim.Traffic
{
    /// <summary>
    /// Ordered waypoint chain for one traffic lane (forward or opposite).
    /// </summary>
    [Serializable]
    public sealed class WaypointLane
    {
        public string Id = "Lane";
        public bool IsOppositeDirection;
        public float DefaultSpeedLimitKmh = 40f;
        public List<WaypointNode> Nodes = new List<WaypointNode>();

        public int Count => Nodes != null ? Nodes.Count : 0;

        public WaypointNode GetNode(int index)
        {
            return Nodes[index];
        }

        public Vector3 GetPosition(int index)
        {
            return Nodes[index].Position;
        }

        /// <summary>Rebuild sequential NextIndex links (last loops to 0 if closed).</summary>
        public void Relink(bool closedLoop)
        {
            if (Nodes == null || Nodes.Count == 0)
                return;

            for (int i = 0; i < Nodes.Count; i++)
            {
                WaypointNode n = Nodes[i];
                if (i < Nodes.Count - 1)
                    n.NextIndex = i + 1;
                else
                    n.NextIndex = closedLoop ? 0 : -1;
                Nodes[i] = n;
            }
        }
    }
}
