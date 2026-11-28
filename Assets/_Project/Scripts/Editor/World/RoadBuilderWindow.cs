using System.Collections.Generic;
using AutoSim.Traffic;
using AutoSim.World;
using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor.WorldTools
{
    public sealed class RoadBuilderWindow : EditorWindow
    {
        RoadPath _path;
        int _laneCount = 2;
        float _laneWidth = 3.5f;
        float _kerbWidth = 0.4f;
        float _sampleSpacing = 2f;
        float _roadThickness = 0.2f;
        float _speedLimit = 40f;
        bool _closed = true;
        string _networkAssetName = "SO_Traffic_Road_Generated";
        string _meshAssetName = "SM_Road_Generated";
        Material _roadMaterial;

        [MenuItem("Tools/AutoSim/World/Road Builder")]
        public static void Open()
        {
            var win = GetWindow<RoadBuilderWindow>("Road Builder");
            win.minSize = new Vector2(360f, 420f);
            win.Show();
        }

        [MenuItem("Tools/AutoSim/World/Create Road Path (Empty)")]
        public static void CreateEmptyRoadPath()
        {
            var go = new GameObject("RoadPath");
            var path = go.AddComponent<RoadPath>();
            path.Closed = true;
            path.LocalPoints = new List<Vector3>(); // drive from CP_* children (draggable)
            CreateCp(go.transform, "CP_0", new Vector3(0f, 0f, 0f));
            CreateCp(go.transform, "CP_1", new Vector3(20f, 0f, 0f));
            CreateCp(go.transform, "CP_2", new Vector3(20f, 0f, 20f));
            CreateCp(go.transform, "CP_3", new Vector3(0f, 0f, 20f));
            Undo.RegisterCreatedObjectUndo(go, "Create Road Path");
            Selection.activeGameObject = go;
            Debug.Log(
                "[AutoSim] Created RoadPath with CP_0..CP_3. Drag children, then open Road Builder.");
        }

        static void CreateCp(Transform parent, string name, Vector3 localPos)
        {
            var cp = new GameObject(name);
            cp.transform.SetParent(parent, false);
            cp.transform.localPosition = localPos;
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("Spline Road Mesh + Waypoints", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Assign a RoadPath (LocalPoints if ≥2, else CP_* children). Generates mesh + WaypointNetwork SO.",
                MessageType.Info);

            _path = (RoadPath)EditorGUILayout.ObjectField("Road Path", _path, typeof(RoadPath), true);
            if (_path == null && Selection.activeGameObject != null)
            {
                var sel = Selection.activeGameObject.GetComponent<RoadPath>();
                if (sel != null)
                    _path = sel;
            }

            _laneCount = EditorGUILayout.IntSlider("Lane Count", _laneCount, 1, 6);
            _laneWidth = EditorGUILayout.FloatField("Lane Width (m)", _laneWidth);
            _kerbWidth = EditorGUILayout.FloatField("Kerb Width (m)", _kerbWidth);
            _sampleSpacing = EditorGUILayout.FloatField("Sample Spacing (m)", _sampleSpacing);
            _roadThickness = EditorGUILayout.FloatField("Road Thickness (m)", _roadThickness);
            _speedLimit = EditorGUILayout.FloatField("Speed Limit (km/h)", _speedLimit);
            _closed = EditorGUILayout.Toggle("Closed Loop", _closed);
            _networkAssetName = EditorGUILayout.TextField("Waypoint SO Name", _networkAssetName);
            _meshAssetName = EditorGUILayout.TextField("Mesh Asset Name", _meshAssetName);
            _roadMaterial = (Material)EditorGUILayout.ObjectField("Road Material (optional)", _roadMaterial, typeof(Material), false);

            GUILayout.Space(8);
            using (new EditorGUI.DisabledScope(_path == null))
            {
                if (GUILayout.Button("Generate Road Mesh + WaypointNetwork", GUILayout.Height(32)))
                    Generate();
            }
        }

        void Generate()
        {
            if (_path == null)
            {
                EditorUtility.DisplayDialog("Road Builder", "Assign a RoadPath.", "OK");
                return;
            }

            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.ArtEnvRoads);
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.DataTraffic);

            var controls = new List<Vector3>();
            _path.Closed = _closed;
            _path.GetWorldControlPoints(controls);
            if (controls.Count < 2)
            {
                EditorUtility.DisplayDialog("Road Builder", "Need at least 2 control points.", "OK");
                return;
            }

            var settings = new RoadMeshUtility.RoadBuildSettings
            {
                LaneCount = _laneCount,
                LaneWidth = Mathf.Max(1f, _laneWidth),
                KerbWidth = Mathf.Max(0f, _kerbWidth),
                SampleSpacing = Mathf.Max(0.5f, _sampleSpacing),
                RoadThickness = Mathf.Max(0.05f, _roadThickness),
                DefaultSpeedLimitKmh = _speedLimit,
                Closed = _closed,
                NetworkId = _networkAssetName
            };

            List<Vector3> samples = RoadMeshUtility.SamplePolyline(controls, settings.SampleSpacing, settings.Closed);
            Mesh mesh = RoadMeshUtility.BuildRoadMesh(samples, settings);

            string meshPath = $"{AutoSimEditorPaths.ArtEnvRoads}/{_meshAssetName}.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (existing != null)
            {
                EditorUtility.CopySerialized(mesh, existing);
                Object.DestroyImmediate(mesh);
                mesh = existing;
            }
            else
            {
                AssetDatabase.CreateAsset(mesh, meshPath);
            }

            string netPath = $"{AutoSimEditorPaths.DataTraffic}/{_networkAssetName}.asset";
            WaypointNetwork network = AssetDatabase.LoadAssetAtPath<WaypointNetwork>(netPath);
            if (network == null)
            {
                network = ScriptableObject.CreateInstance<WaypointNetwork>();
                AssetDatabase.CreateAsset(network, netPath);
            }
            network.ClearLanes();
            RoadMeshUtility.BuildWaypointLanes(samples, settings, network, _path.name);
            network.EditorRelinkAll();
            EditorUtility.SetDirty(network);

            Transform parent = _path.transform;
            Transform meshTf = parent.Find("RoadMesh");
            GameObject meshGo;
            if (meshTf != null)
                meshGo = meshTf.gameObject;
            else
            {
                meshGo = new GameObject("RoadMesh");
                meshGo.transform.SetParent(parent, false);
                Undo.RegisterCreatedObjectUndo(meshGo, "Create Road Mesh");
            }

            var mf = meshGo.GetComponent<MeshFilter>() ?? meshGo.AddComponent<MeshFilter>();
            var mr = meshGo.GetComponent<MeshRenderer>() ?? meshGo.AddComponent<MeshRenderer>();
            var mc = meshGo.GetComponent<MeshCollider>() ?? meshGo.AddComponent<MeshCollider>();
            mf.sharedMesh = mesh;
            mc.sharedMesh = mesh;
            if (_roadMaterial != null)
                mr.sharedMaterial = _roadMaterial;
            else if (mr.sharedMaterial == null)
                mr.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Diffuse.mat");

            WorldStaticUtility.MarkStaticBatching(meshGo);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = network;
            Debug.Log(
                $"[AutoSim] Road generated.\nMesh: {meshPath}\nWaypoints: {netPath}\nLanes: {network.LaneCount}\nSamples: {samples.Count}");
        }
    }
}
