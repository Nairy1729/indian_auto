using System.Collections.Generic;
using UnityEngine;

namespace AutoSim.World
{
    /// <summary>
    /// Polyline / Catmull-Rom control path for Road Builder and Prop Scatter.
    /// Place as parent; use child Transforms as control points (ordered by sibling index),
    /// or fill <see cref="LocalPoints"/> when no children exist.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RoadPath : MonoBehaviour
    {
        [Tooltip("Fallback control points in local space when there are no child transforms.")]
        public List<Vector3> LocalPoints = new List<Vector3>();

        [Tooltip("Closed loop for sampling.")]
        public bool Closed;

        [Min(0.25f)] public float GizmoRadius = 0.4f;

        public int ControlPointCount
        {
            get
            {
                // Prefer authored LocalPoints so generated RoadMesh children are ignored.
                if (LocalPoints != null && LocalPoints.Count >= 2)
                    return LocalPoints.Count;
                return CollectControlChildren(null);
            }
        }

        public Vector3 GetWorldControlPoint(int index)
        {
            if (LocalPoints != null && LocalPoints.Count >= 2)
                return transform.TransformPoint(LocalPoints[index]);

            var children = new List<Transform>(8);
            CollectControlChildren(children);
            return children[index].position;
        }

        public void GetWorldControlPoints(List<Vector3> buffer)
        {
            buffer.Clear();
            if (LocalPoints != null && LocalPoints.Count >= 2)
            {
                for (int i = 0; i < LocalPoints.Count; i++)
                    buffer.Add(transform.TransformPoint(LocalPoints[i]));
                return;
            }

            var children = new List<Transform>(8);
            CollectControlChildren(children);
            for (int i = 0; i < children.Count; i++)
                buffer.Add(children[i].position);
        }

        /// <summary>Sample world positions along a Catmull-Rom spline through control points.</summary>
        public void SampleWorldPoints(float spacing, List<Vector3> outPoints)
        {
            outPoints.Clear();
            var controls = new List<Vector3>(32);
            GetWorldControlPoints(controls);
            if (controls.Count < 2)
            {
                outPoints.AddRange(controls);
                return;
            }

            if (spacing < 0.1f)
                spacing = 0.1f;

            float totalLen = EstimateLength(controls, Closed);
            int samples = Mathf.Max(2, Mathf.CeilToInt(totalLen / spacing));
            for (int i = 0; i <= samples; i++)
            {
                float t = i / (float)samples;
                outPoints.Add(EvaluateCatmullRom(controls, t, Closed));
            }
        }

        /// <summary>
        /// Control-point children must be named CP_* (ignores RoadMesh / ScatteredProps / other helpers).
        /// </summary>
        int CollectControlChildren(List<Transform> into)
        {
            int count = 0;
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform c = transform.GetChild(i);
                if (!c.name.StartsWith("CP_", System.StringComparison.OrdinalIgnoreCase))
                    continue;
                into?.Add(c);
                count++;
            }
            return count;
        }

        public static float EstimateLength(IList<Vector3> pts, bool closed)
        {
            if (pts == null || pts.Count < 2)
                return 0f;
            float len = 0f;
            int count = closed ? pts.Count : pts.Count - 1;
            for (int i = 0; i < count; i++)
            {
                Vector3 a = pts[i];
                Vector3 b = pts[(i + 1) % pts.Count];
                len += Vector3.Distance(a, b);
            }
            return len;
        }

        public static Vector3 EvaluateCatmullRom(IList<Vector3> pts, float t01, bool closed)
        {
            int n = pts.Count;
            if (n == 0)
                return Vector3.zero;
            if (n == 1)
                return pts[0];
            if (n == 2)
                return Vector3.Lerp(pts[0], pts[1], t01);

            float u = t01;
            if (!closed)
                u = Mathf.Clamp01(u);

            float segments = closed ? n : n - 1;
            float ft = u * segments;
            int i = Mathf.FloorToInt(ft);
            float localT = ft - i;
            if (!closed && i >= n - 1)
            {
                i = n - 2;
                localT = 1f;
            }

            Vector3 p0 = pts[WrapIndex(i - 1, n, closed)];
            Vector3 p1 = pts[WrapIndex(i, n, closed)];
            Vector3 p2 = pts[WrapIndex(i + 1, n, closed)];
            Vector3 p3 = pts[WrapIndex(i + 2, n, closed)];
            return CatmullRom(p0, p1, p2, p3, localT);
        }

        static int WrapIndex(int i, int n, bool closed)
        {
            if (closed)
            {
                i %= n;
                if (i < 0)
                    i += n;
                return i;
            }
            return Mathf.Clamp(i, 0, n - 1);
        }

        static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return 0.5f * (
                (2f * p1) +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3
            );
        }

        void OnDrawGizmos()
        {
            var pts = new List<Vector3>(16);
            GetWorldControlPoints(pts);
            if (pts.Count == 0)
                return;

            Gizmos.color = new Color(0.15f, 0.75f, 1f, 1f);
            for (int i = 0; i < pts.Count; i++)
            {
                Gizmos.DrawSphere(pts[i], GizmoRadius);
                if (i < pts.Count - 1)
                    Gizmos.DrawLine(pts[i], pts[i + 1]);
            }
            if (Closed && pts.Count > 1)
                Gizmos.DrawLine(pts[pts.Count - 1], pts[0]);
        }
    }
}
