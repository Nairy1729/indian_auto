using UnityEngine;

namespace AutoSim.Traffic
{
    /// <summary>
    /// Optional manual lane authoring. Prefer M3 <c>RoadPath</c> + Road Builder when available;
    /// Bake Waypoints From Roads also consumes these components.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RoadLaneAuthoring : MonoBehaviour
    {
        public string LaneId = "lane";
        public float DefaultSpeedLimitKmh = 40f;
        public float WidthMetres = 3.5f;
        public bool ClosedLoop = true;
        public bool OppositeDirection;

        [Tooltip("Ordered path samples in world space. If empty, child transforms are used.")]
        public Vector3[] Points = System.Array.Empty<Vector3>();

        public int[] BusStopIndices = System.Array.Empty<int>();
        public int[] StopLineIndices = System.Array.Empty<int>();
        public string[] StopLineSignalIds = System.Array.Empty<string>();

        public Vector3[] ResolvePoints()
        {
            if (Points != null && Points.Length >= 2)
                return Points;

            int childCount = transform.childCount;
            if (childCount < 2)
                return System.Array.Empty<Vector3>();

            var pts = new Vector3[childCount];
            for (int i = 0; i < childCount; i++)
                pts[i] = transform.GetChild(i).position;
            return pts;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!TrafficDebugSettings.DrawGizmos)
                return;

            Vector3[] pts = ResolvePoints();
            if (pts.Length < 2)
                return;

            Gizmos.color = new Color(0.2f, 0.75f, 1f, 0.9f);
            for (int i = 0; i < pts.Length - 1; i++)
                Gizmos.DrawLine(pts[i], pts[i + 1]);
            if (ClosedLoop)
                Gizmos.DrawLine(pts[pts.Length - 1], pts[0]);

            Gizmos.color = Color.yellow;
            for (int i = 0; i < pts.Length; i++)
                Gizmos.DrawSphere(pts[i], 0.35f);
        }
#endif
    }
}
