using System.Collections.Generic;
using AutoSim.Core.Events;
using AutoSim.Traffic;
using AutoSim.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AutoSim.Editor
{
    public static class TrafficSetupMenus
    {
        private const string PrefsDrawGizmos = "AutoSim.Traffic.DrawGizmos";

        [MenuItem("Tools/AutoSim/Traffic/Create Default Vehicle Specs")]
        public static void CreateDefaultVehicleSpecs()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.DataTraffic);
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.PrefabTraffic);

            CreateSpec(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Hatchback.asset", TrafficVehicleType.Hatchback,
                length: 4.0f, width: 1.7f, height: 1.45f, maxKmh: 55f, accel: 3.8f,
                discipline: 0.8f, honk: 0.18f, filter: 0.25f, bus: false, impulse: 2.2f);

            CreateSpec(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Sedan.asset", TrafficVehicleType.Sedan,
                length: 4.5f, width: 1.8f, height: 1.5f, maxKmh: 60f, accel: 3.5f,
                discipline: 0.85f, honk: 0.12f, filter: 0.15f, bus: false, impulse: 2.5f);

            CreateSpec(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Bus.asset", TrafficVehicleType.Bus,
                length: 10f, width: 2.5f, height: 3.2f, maxKmh: 45f, accel: 1.8f,
                discipline: 0.95f, honk: 0.22f, filter: 0.05f, bus: true, impulse: 4f, dwell: 5f);

            CreateSpec(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Truck.asset", TrafficVehicleType.Truck,
                length: 8f, width: 2.4f, height: 3.0f, maxKmh: 40f, accel: 1.6f,
                discipline: 0.9f, honk: 0.2f, filter: 0.05f, bus: false, impulse: 5f);

            CreateSpec(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Motorcycle.asset", TrafficVehicleType.Motorcycle,
                length: 2.0f, width: 0.7f, height: 1.3f, maxKmh: 70f, accel: 6f,
                discipline: 0.25f, honk: 0.35f, filter: 0.85f, bus: false, impulse: 1.2f);

            CreateSpec(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Scooter.asset", TrafficVehicleType.Scooter,
                length: 1.8f, width: 0.65f, height: 1.2f, maxKmh: 45f, accel: 4f,
                discipline: 0.2f, honk: 0.4f, filter: 0.9f, bus: false, impulse: 1.0f);

            AutoSimEditorPaths.LoadOrCreateAsset<VoidEventChannel>(AutoSimEditorPaths.TrafficHornEventAsset);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AutoSim][UNVERIFIED] Created 6 TrafficVehicleSpec assets + EVT_Traffic_Horn.");
        }

        [MenuItem("Tools/AutoSim/Traffic/Bake Waypoints From Roads")]
        public static void BakeWaypointsFromRoads()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.DataTraffic);

            // Prefer existing Town01 network if present in open scene tooling.
            string assetPath = AutoSimEditorPaths.WaypointNetworkAsset;
            if (AssetDatabase.LoadAssetAtPath<WaypointNetwork>(AutoSimEditorPaths.Town01WaypointNetwork) != null &&
                Object.FindFirstObjectByType<RoadPath>() != null)
            {
                assetPath = AutoSimEditorPaths.Town01WaypointNetwork;
            }

            WaypointNetwork network = AutoSimEditorPaths.LoadOrCreateAsset<WaypointNetwork>(assetPath);
            network.ClearLanes();
            network.NetworkId = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            network.ClosedLoops = true;
            network.SignalIds = System.Array.Empty<string>();

            int bakedFromRoads = BakeFromRoadPaths(network);
            int bakedFromAuthoring = 0;
            if (bakedFromRoads == 0)
                bakedFromAuthoring = BakeFromRoadLaneAuthoring(network);

            if (bakedFromRoads + bakedFromAuthoring == 0)
            {
                bool create = EditorUtility.DisplayDialog(
                    "AutoSim Traffic",
                    "No RoadPath / RoadLaneAuthoring found in the open scene.\n\n" +
                    "Create a default dual-lane oval, bake it, and save the network?",
                    "Create Default Loop + Bake",
                    "Cancel");
                if (!create)
                    return;

                CreateDefaultAuthoringLoop();
                BakeFromRoadLaneAuthoring(network);
            }

            AddSoftCrossLaneBranches(network);
            network.EditorRelinkAll();
            EditorUtility.SetDirty(network);
            AssetDatabase.SaveAssets();

            WaypointNetworkGizmos gizmos = Object.FindFirstObjectByType<WaypointNetworkGizmos>();
            if (gizmos == null)
            {
                var go = new GameObject("WaypointNetworkGizmos");
                gizmos = go.AddComponent<WaypointNetworkGizmos>();
                Undo.RegisterCreatedObjectUndo(go, "Create WaypointNetworkGizmos");
            }

            gizmos.SetNetwork(network);
            EditorUtility.SetDirty(gizmos);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

            Selection.activeObject = network;
            Debug.Log(
                $"[AutoSim][UNVERIFIED] Baked WaypointNetwork '{network.NetworkId}': " +
                $"{network.LaneCount} lanes / {network.CountWaypoints()} nodes → {assetPath}\n" +
                $"Sources: RoadPath={bakedFromRoads}, RoadLaneAuthoring={bakedFromAuthoring}. " +
                "Toggle gizmos: Tools → AutoSim → Traffic → Toggle Debug Gizmos.");
        }

        [MenuItem("Tools/AutoSim/Debug/Toggle Traffic Gizmos")]
        public static void ToggleDebugGizmos()
        {
            bool next = !EditorPrefs.GetBool(PrefsDrawGizmos, true);
            EditorPrefs.SetBool(PrefsDrawGizmos, next);
            TrafficDebugSettings.DrawGizmos = next;
            SceneView.RepaintAll();
            Debug.Log($"[AutoSim] Traffic debug gizmos: {(next ? "ON" : "OFF")}");
        }

        [MenuItem("Tools/AutoSim/Debug/Toggle Traffic Gizmos", true)]
        public static bool ToggleDebugGizmosValidate()
        {
            Menu.SetChecked("Tools/AutoSim/Traffic/Toggle Debug Gizmos",
                EditorPrefs.GetBool(PrefsDrawGizmos, true));
            TrafficDebugSettings.DrawGizmos = EditorPrefs.GetBool(PrefsDrawGizmos, true);
            return true;
        }

        [MenuItem("Tools/AutoSim/Traffic/Create Traffic Prefab + Test Harness")]
        public static void CreateTrafficPrefabAndHarness()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.PrefabTraffic);
            CreateDefaultVehicleSpecs();

            GameObject agentRoot = BuildAgentPrefab();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(agentRoot, AutoSimEditorPaths.TrafficAgentPrefab);
            Object.DestroyImmediate(agentRoot);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "TrafficTest_Ground";
            ground.transform.position = new Vector3(0f, -0.15f, 0f);
            ground.transform.localScale = new Vector3(200f, 0.3f, 200f);
            ground.isStatic = true;

            CreateDefaultAuthoringLoop();
            WaypointNetwork network = AutoSimEditorPaths.LoadOrCreateAsset<WaypointNetwork>(
                AutoSimEditorPaths.WaypointNetworkAsset);
            network.ClearLanes();
            network.NetworkId = "TrafficTestLoop";
            network.ClosedLoops = true;
            BakeFromRoadLaneAuthoring(network);
            AddSoftCrossLaneBranches(network);
            network.EditorRelinkAll();
            EditorUtility.SetDirty(network);

            var systems = new GameObject("TrafficSystems");
            systems.AddComponent<TrafficBrainScheduler>();
            systems.AddComponent<TrafficSignalRegistry>();

            var signalGo = new GameObject("TrafficSignal_0");
            signalGo.transform.position = new Vector3(40f, 0f, 0f);
            TrafficSignal signal = signalGo.AddComponent<TrafficSignal>();
            signal.SignalId = "signal_0";
            CrossingSignalState crossing = AssetDatabase.LoadAssetAtPath<CrossingSignalState>(
                AutoSimEditorPaths.DataEvents + "/SO_Traffic_CrossingSignalState.asset");
            if (crossing != null)
                signal.SetPedestrianCrossingState(crossing);

            var gizmoGo = new GameObject("WaypointNetworkGizmos");
            gizmoGo.AddComponent<WaypointNetworkGizmos>().SetNetwork(network);

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "PlayerProxy";
            player.transform.position = new Vector3(0f, 1f, 0f);
            Rigidbody playerRb = player.AddComponent<Rigidbody>();
            playerRb.mass = 400f;
            playerRb.interpolation = RigidbodyInterpolation.Interpolate;

            GameObject spawnerGo = new GameObject("TrafficSpawner");
            TrafficSpawner spawner = spawnerGo.AddComponent<TrafficSpawner>();
            SerializedObject so = new SerializedObject(spawner);
            so.FindProperty("_network").objectReferenceValue = network;
            so.FindProperty("_player").objectReferenceValue = player.transform;
            GameObject agentPrefabGo =
                AssetDatabase.LoadAssetAtPath<GameObject>(AutoSimEditorPaths.TrafficAgentPrefab);
            so.FindProperty("_agentPrefab").objectReferenceValue =
                agentPrefabGo != null ? agentPrefabGo.GetComponent<TrafficAgent>() : null;
            so.FindProperty("_maxActive").intValue = 25;
            so.FindProperty("_spawnRadiusMetres").floatValue = 120f;
            so.FindProperty("_despawnRadiusMetres").floatValue = 160f;
            so.FindProperty("_hornEvent").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<VoidEventChannel>(AutoSimEditorPaths.TrafficHornEventAsset);

            TrafficVehicleSpec[] specs =
            {
                AssetDatabase.LoadAssetAtPath<TrafficVehicleSpec>(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Hatchback.asset"),
                AssetDatabase.LoadAssetAtPath<TrafficVehicleSpec>(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Sedan.asset"),
                AssetDatabase.LoadAssetAtPath<TrafficVehicleSpec>(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Bus.asset"),
                AssetDatabase.LoadAssetAtPath<TrafficVehicleSpec>(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Truck.asset"),
                AssetDatabase.LoadAssetAtPath<TrafficVehicleSpec>(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Motorcycle.asset"),
                AssetDatabase.LoadAssetAtPath<TrafficVehicleSpec>(AutoSimEditorPaths.DataTraffic + "/SO_Traffic_Scooter.asset"),
            };
            SerializedProperty specsProp = so.FindProperty("_vehicleSpecs");
            specsProp.arraySize = specs.Length;
            for (int i = 0; i < specs.Length; i++)
                specsProp.GetArrayElementAtIndex(i).objectReferenceValue = specs[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.SceneTest);
            string scenePath = AutoSimEditorPaths.SceneTest + "/TrafficTestLoop.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = prefab;
            Debug.Log(
                "[AutoSim][UNVERIFIED] Traffic agent prefab + TrafficTestLoop harness created.\n" +
                $"Prefab: {AutoSimEditorPaths.TrafficAgentPrefab}\nScene: {scenePath}");
        }

        private static int BakeFromRoadPaths(WaypointNetwork network)
        {
            RoadPath[] paths = Object.FindObjectsByType<RoadPath>(FindObjectsSortMode.None);
            if (paths == null || paths.Length == 0)
                return 0;

            int added = 0;
            for (int p = 0; p < paths.Length; p++)
            {
                RoadPath path = paths[p];
                if (path == null)
                    continue;

                var controls = new List<Vector3>();
                path.GetWorldControlPoints(controls);
                if (controls.Count < 2)
                    continue;

                // Reuse M3 sampling so bake matches Road Builder output.
                List<Vector3> samples = AutoSim.Editor.WorldTools.RoadMeshUtility.SamplePolyline(
                    controls, 2f, path.Closed);

                var settings = new AutoSim.Editor.WorldTools.RoadMeshUtility.RoadBuildSettings
                {
                    LaneCount = 2,
                    LaneWidth = 3.5f,
                    KerbWidth = 0.4f,
                    SampleSpacing = 2f,
                    RoadThickness = 0.2f,
                    DefaultSpeedLimitKmh = 40f,
                    Closed = path.Closed,
                    NetworkId = network.NetworkId
                };

                int before = network.LaneCount;
                AutoSim.Editor.WorldTools.RoadMeshUtility.BuildWaypointLanes(
                    samples, settings, network, path.name);
                added += network.LaneCount - before;
            }

            return added;
        }

        private static int BakeFromRoadLaneAuthoring(WaypointNetwork network)
        {
            RoadLaneAuthoring[] authored = Object.FindObjectsByType<RoadLaneAuthoring>(FindObjectsSortMode.None);
            if (authored == null || authored.Length == 0)
                return 0;

            int added = 0;
            for (int i = 0; i < authored.Length; i++)
            {
                RoadLaneAuthoring src = authored[i];
                Vector3[] pts = src.ResolvePoints();
                if (pts.Length < 2)
                    continue;

                var lane = new WaypointLane
                {
                    Id = string.IsNullOrEmpty(src.LaneId) ? $"lane_{i}" : src.LaneId,
                    IsOppositeDirection = src.OppositeDirection,
                    DefaultSpeedLimitKmh = src.DefaultSpeedLimitKmh
                };

                for (int n = 0; n < pts.Length; n++)
                {
                    Vector3 forward = EstimateForward(pts, n, src.ClosedLoop);
                    if (src.OppositeDirection)
                        forward = -forward;
                    var node = new WaypointNode(pts[n], Quaternion.LookRotation(forward, Vector3.up), src.DefaultSpeedLimitKmh)
                    {
                        Flags = WaypointFlags.SpawnAllowed
                    };

                    if (ContainsIndex(src.BusStopIndices, n))
                        node.Flags |= WaypointFlags.BusStop;

                    if (ContainsIndex(src.StopLineIndices, n))
                    {
                        node.Flags |= WaypointFlags.StopLine;
                        string sid = "signal_0";
                        int ord = IndexOf(src.StopLineIndices, n);
                        if (src.StopLineSignalIds != null && ord >= 0 && ord < src.StopLineSignalIds.Length &&
                            !string.IsNullOrEmpty(src.StopLineSignalIds[ord]))
                            sid = src.StopLineSignalIds[ord];
                        node.SignalIndex = network.EnsureSignalId(sid);
                    }

                    lane.Nodes.Add(node);
                }

                lane.Relink(src.ClosedLoop);
                network.AddLane(lane);
                added++;
            }

            return added;
        }

        private static void AddSoftCrossLaneBranches(WaypointNetwork network)
        {
            if (network.LaneCount < 2)
                return;

            for (int li = 0; li < network.LaneCount; li++)
            {
                WaypointLane lane = network.GetLane(li);
                if (lane == null || lane.Count == 0)
                    continue;

                int other = (li + 1) % network.LaneCount;
                WaypointLane otherLane = network.GetLane(other);
                if (otherLane == null || otherLane.Count == 0)
                    continue;

                for (int i = 0; i < lane.Count; i += 5)
                {
                    WaypointNode node = lane.Nodes[i];
                    int nearest = NearestIndex(otherLane, node.Position);
                    node.BranchLaneIndex = other;
                    node.BranchNodeIndex = nearest;
                    node.BranchProbability = 0.12f;
                    lane.Nodes[i] = node;
                }
            }
        }

        private static void CreateSpec(
            string path,
            TrafficVehicleType type,
            float length,
            float width,
            float height,
            float maxKmh,
            float accel,
            float discipline,
            float honk,
            float filter,
            bool bus,
            float impulse,
            float dwell = 4f)
        {
            TrafficVehicleSpec spec = AutoSimEditorPaths.LoadOrCreateAsset<TrafficVehicleSpec>(path);
            spec.VehicleType = type;
            spec.LengthMetres = length;
            spec.WidthMetres = width;
            spec.HeightMetres = height;
            spec.MaxSpeedKmh = maxKmh;
            spec.AccelerationMs2 = accel;
            spec.BrakeDecelerationMs2 = accel * 2.2f;
            spec.LaneDisciplineFactor = discipline;
            spec.HonkProbability = honk;
            spec.GapFilterAggressiveness = filter;
            spec.StopsAtBusStops = bus;
            spec.BusStopDwellSeconds = dwell;
            spec.PlayerCollisionImpulse = impulse;
            EditorUtility.SetDirty(spec);
        }

        private static GameObject BuildAgentPrefab()
        {
            var root = new GameObject("PFB_Traffic_Agent");
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            BoxCollider box = root.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 0.75f, 0f);
            box.size = new Vector3(1.7f, 1.5f, 4.2f);

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Visual";
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            visual.transform.localScale = new Vector3(1.6f, 1.4f, 4f);
            Object.DestroyImmediate(visual.GetComponent<BoxCollider>());

            root.AddComponent<TrafficAgent>();
            return root;
        }

        private static void CreateDefaultAuthoringLoop()
        {
            GameObject root = GameObject.Find("RoadLaneAuthoringRoot");
            if (root == null)
                root = new GameObject("RoadLaneAuthoringRoot");

            BuildOvalLane(root.transform, "lane_outer", 55f, 70f, 0.05f, 45f, opposite: false);
            BuildOvalLane(root.transform, "lane_inner", 48f, 63f, 0.05f, 40f, opposite: true);
        }

        private static void BuildOvalLane(
            Transform parent,
            string id,
            float radiusX,
            float radiusZ,
            float y,
            float speed,
            bool opposite)
        {
            Transform existing = parent.Find(id);
            GameObject go = existing != null ? existing.gameObject : new GameObject(id);
            go.transform.SetParent(parent, false);

            for (int i = go.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(go.transform.GetChild(i).gameObject);

            const int samples = 24;
            var points = new Vector3[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (i / (float)samples) * Mathf.PI * 2f;
                if (opposite)
                    t = -t;
                points[i] = new Vector3(Mathf.Cos(t) * radiusX, y, Mathf.Sin(t) * radiusZ);
                var wp = new GameObject($"WP_{i:00}");
                wp.transform.SetParent(go.transform, false);
                wp.transform.position = points[i];
            }

            RoadLaneAuthoring lane = go.GetComponent<RoadLaneAuthoring>() ?? go.AddComponent<RoadLaneAuthoring>();
            lane.LaneId = id;
            lane.DefaultSpeedLimitKmh = speed;
            lane.WidthMetres = 3.5f;
            lane.ClosedLoop = true;
            lane.OppositeDirection = opposite;
            lane.Points = points;
            lane.BusStopIndices = id.Contains("outer") ? new[] { 6 } : System.Array.Empty<int>();
            lane.StopLineIndices = new[] { 0 };
            lane.StopLineSignalIds = new[] { "signal_0" };
        }

        private static Vector3 EstimateForward(Vector3[] pts, int index, bool closed)
        {
            int n = pts.Length;
            Vector3 prev = closed ? pts[(index - 1 + n) % n] : pts[Mathf.Max(0, index - 1)];
            Vector3 next = closed ? pts[(index + 1) % n] : pts[Mathf.Min(n - 1, index + 1)];
            Vector3 f = next - prev;
            f.y = 0f;
            return f.sqrMagnitude < 1e-6f ? Vector3.forward : f.normalized;
        }

        private static bool ContainsIndex(int[] arr, int value)
        {
            if (arr == null)
                return false;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == value)
                    return true;
            }

            return false;
        }

        private static int IndexOf(int[] arr, int value)
        {
            if (arr == null)
                return -1;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == value)
                    return i;
            }

            return -1;
        }

        private static int NearestIndex(WaypointLane lane, Vector3 pos)
        {
            int best = 0;
            float bestSq = float.MaxValue;
            for (int i = 0; i < lane.Count; i++)
            {
                float sq = (lane.GetPosition(i) - pos).sqrMagnitude;
                if (sq < bestSq)
                {
                    bestSq = sq;
                    best = i;
                }
            }

            return best;
        }
    }
}
