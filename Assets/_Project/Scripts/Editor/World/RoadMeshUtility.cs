using System.Collections.Generic;
using AutoSim.Traffic;
using UnityEngine;

namespace AutoSim.Editor.WorldTools
{
    /// <summary>Shared Catmull-Rom road mesh + waypoint lane generation for Road Builder / Town01.</summary>
    internal static class RoadMeshUtility
    {
        public struct RoadBuildSettings
        {
            public int LaneCount;
            public float LaneWidth;
            public float KerbWidth;
            public float SampleSpacing;
            public float RoadThickness;
            public float DefaultSpeedLimitKmh;
            public bool Closed;
            public string NetworkId;
        }

        public static Mesh BuildRoadMesh(IList<Vector3> centerSamples, RoadBuildSettings settings)
        {
            float halfWidth = settings.LaneCount * settings.LaneWidth * 0.5f + settings.KerbWidth;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            float dist = 0f;
            for (int i = 0; i < centerSamples.Count; i++)
            {
                Vector3 forward = EstimateForward(centerSamples, i, settings.Closed);
                Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
                if (right.sqrMagnitude < 0.001f)
                    right = Vector3.right;

                Vector3 c = centerSamples[i];
                // Flatten Y slightly for driveable grey-box (keep sample Y).
                Vector3 leftEdge = c - right * halfWidth;
                Vector3 rightEdge = c + right * halfWidth;
                leftEdge.y = c.y;
                rightEdge.y = c.y;

                if (i > 0)
                    dist += Vector3.Distance(centerSamples[i - 1], centerSamples[i]);

                int baseIndex = vertices.Count;
                vertices.Add(leftEdge);
                vertices.Add(rightEdge);
                normals.Add(Vector3.up);
                normals.Add(Vector3.up);
                uvs.Add(new Vector2(0f, dist));
                uvs.Add(new Vector2(1f, dist));

                if (i > 0)
                {
                    int prev = baseIndex - 2;
                    tris.Add(prev);
                    tris.Add(baseIndex);
                    tris.Add(prev + 1);
                    tris.Add(prev + 1);
                    tris.Add(baseIndex);
                    tris.Add(baseIndex + 1);
                }
            }

            // Optional thin kerb walls as vertical quads at edges (simple grey-box).
            if (settings.KerbWidth > 0.01f && settings.RoadThickness > 0.01f)
            {
                int stripCount = centerSamples.Count;
                for (int i = 0; i < stripCount; i++)
                {
                    Vector3 forward = EstimateForward(centerSamples, i, settings.Closed);
                    Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
                    Vector3 c = centerSamples[i];
                    float hw = halfWidth;
                    Vector3 leftTop = c - right * hw;
                    Vector3 rightTop = c + right * hw;
                    leftTop.y = c.y;
                    rightTop.y = c.y;
                    Vector3 leftBot = leftTop;
                    leftBot.y -= settings.RoadThickness;
                    Vector3 rightBot = rightTop;
                    rightBot.y -= settings.RoadThickness;

                    // Store for reference; kerb mesh kept simple — top surface only for M3.
                    _ = leftBot;
                    _ = rightBot;
                }
            }

            var mesh = new Mesh { name = "RoadMesh" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        public static void BuildWaypointLanes(
            IList<Vector3> centerSamples,
            RoadBuildSettings settings,
            WaypointNetwork network,
            string lanePrefix)
        {
            if (network == null || centerSamples == null || centerSamples.Count < 2)
                return;

            network.NetworkId = string.IsNullOrEmpty(settings.NetworkId) ? network.NetworkId : settings.NetworkId;
            network.ClosedLoops = settings.Closed;

            float totalLaneWidth = settings.LaneCount * settings.LaneWidth;
            float firstOffset = -totalLaneWidth * 0.5f + settings.LaneWidth * 0.5f;

            for (int lane = 0; lane < settings.LaneCount; lane++)
            {
                float lateral = firstOffset + lane * settings.LaneWidth;
                bool opposite = lane >= (settings.LaneCount + 1) / 2 && settings.LaneCount > 1;
                // For even counts: half opposite. For odd: center forward, higher indices opposite.
                if (settings.LaneCount == 2)
                    opposite = lane == 1;
                else if (settings.LaneCount > 2)
                    opposite = lane >= Mathf.CeilToInt(settings.LaneCount * 0.5f);

                var wpLane = new WaypointLane
                {
                    Id = $"{lanePrefix}_L{lane}_{(opposite ? "Opp" : "Fwd")}",
                    IsOppositeDirection = opposite,
                    DefaultSpeedLimitKmh = settings.DefaultSpeedLimitKmh
                };

                int start = opposite ? centerSamples.Count - 1 : 0;
                int end = opposite ? -1 : centerSamples.Count;
                int step = opposite ? -1 : 1;

                for (int i = start; i != end; i += step)
                {
                    Vector3 forward = EstimateForward(centerSamples, i, settings.Closed);
                    if (opposite)
                        forward = -forward;
                    Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
                    if (right.sqrMagnitude < 0.001f)
                        right = Vector3.right;

                    Vector3 centerForward = EstimateForward(centerSamples, i, settings.Closed);
                    Vector3 centerRight = Vector3.Cross(Vector3.up, centerForward).normalized;
                    if (centerRight.sqrMagnitude < 0.001f)
                        centerRight = right;
                    Vector3 pos = centerSamples[i] + centerRight * lateral;
                    pos.y = centerSamples[i].y + 0.05f;

                    Quaternion rot = Quaternion.LookRotation(
                        opposite ? -centerForward : centerForward,
                        Vector3.up);
                    wpLane.Nodes.Add(new WaypointNode(pos, rot, settings.DefaultSpeedLimitKmh));
                }

                wpLane.Relink(settings.Closed);
                network.AddLane(wpLane);
            }
        }

        public static Vector3 EstimateForward(IList<Vector3> samples, int index, bool closed)
        {
            int n = samples.Count;
            if (n < 2)
                return Vector3.forward;

            Vector3 prev, next;
            if (closed)
            {
                prev = samples[(index - 1 + n) % n];
                next = samples[(index + 1) % n];
            }
            else
            {
                prev = samples[Mathf.Max(0, index - 1)];
                next = samples[Mathf.Min(n - 1, index + 1)];
                if (index == 0)
                    prev = samples[0];
                if (index == n - 1)
                    next = samples[n - 1];
            }

            Vector3 f = next - prev;
            f.y = 0f;
            if (f.sqrMagnitude < 1e-6f)
                f = Vector3.forward;
            return f.normalized;
        }

        public static List<Vector3> SamplePolyline(IList<Vector3> controls, float spacing, bool closed)
        {
            var result = new List<Vector3>();
            if (controls == null || controls.Count == 0)
                return result;
            if (controls.Count == 1)
            {
                result.Add(controls[0]);
                return result;
            }

            if (spacing < 0.1f)
                spacing = 0.1f;

            float len = AutoSim.World.RoadPath.EstimateLength(controls, closed);
            int samples = Mathf.Max(2, Mathf.CeilToInt(len / spacing));
            for (int i = 0; i <= samples; i++)
            {
                float t = i / (float)samples;
                result.Add(AutoSim.World.RoadPath.EvaluateCatmullRom(controls, t, closed));
            }
            return result;
        }
    }
}
