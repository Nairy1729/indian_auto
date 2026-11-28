using UnityEngine;

namespace AutoSim.Traffic
{
    /// <summary>
    /// Draws a baked <see cref="WaypointNetwork"/> in the Scene view.
    /// Toggle via Tools/AutoSim/Traffic/Toggle Debug Gizmos.
    /// </summary>
    public sealed class WaypointNetworkGizmos : MonoBehaviour
    {
        [SerializeField]
        private WaypointNetwork _network;

        public void SetNetwork(WaypointNetwork network) => _network = network;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!TrafficDebugSettings.DrawGizmos || _network == null)
                return;

            for (int li = 0; li < _network.LaneCount; li++)
            {
                WaypointLane lane = _network.GetLane(li);
                if (lane == null || lane.Count == 0)
                    continue;

                Gizmos.color = Color.HSVToRGB((li * 0.17f) % 1f, 0.7f, 1f);
                for (int i = 0; i < lane.Count; i++)
                {
                    WaypointNode node = lane.GetNode(i);
                    Gizmos.DrawSphere(node.Position, 0.35f);

                    if (node.NextIndex >= 0 && node.NextIndex < lane.Count)
                        Gizmos.DrawLine(node.Position, lane.GetPosition(node.NextIndex));

                    if (node.BranchLaneIndex >= 0 &&
                        _network.TryGetNode(node.BranchLaneIndex, node.BranchNodeIndex, out WaypointNode branch))
                    {
                        Gizmos.color = Color.yellow;
                        Gizmos.DrawLine(node.Position, branch.Position);
                        Gizmos.color = Color.HSVToRGB((li * 0.17f) % 1f, 0.7f, 1f);
                    }

                    if ((node.Flags & WaypointFlags.BusStop) != 0)
                    {
                        Gizmos.color = Color.magenta;
                        Gizmos.DrawWireCube(node.Position + Vector3.up, Vector3.one * 0.8f);
                        Gizmos.color = Color.HSVToRGB((li * 0.17f) % 1f, 0.7f, 1f);
                    }

                    if ((node.Flags & WaypointFlags.StopLine) != 0)
                    {
                        Gizmos.color = Color.red;
                        Gizmos.DrawCube(node.Position + Vector3.up * 0.2f, new Vector3(3.5f, 0.1f, 0.3f));
                        Gizmos.color = Color.HSVToRGB((li * 0.17f) % 1f, 0.7f, 1f);
                    }
                }
            }
        }
#endif
    }
}
