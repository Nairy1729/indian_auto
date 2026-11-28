using System.Collections.Generic;
using AutoSim.Traffic;
using AutoSim.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AutoSim.Editor.WorldTools
{
    public static class Town01GreyboxBuilder
    {
        const string RootName = "Town01_Greybox";

        [MenuItem("Tools/AutoSim/World/Build Town01 Greybox")]
        public static void BuildTown01Greybox()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.SceneGameplay);
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.DataTraffic);
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.ArtEnvRoads);

            Scene scene;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(AutoSimEditorPaths.Town01Scene) != null)
                scene = EditorSceneManager.OpenScene(AutoSimEditorPaths.Town01Scene, OpenSceneMode.Single);
            else
                scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Remove previous greybox root if regenerating.
            GameObject existingRoot = GameObject.Find(RootName);
            if (existingRoot != null)
                Object.DestroyImmediate(existingRoot);

            // Clear default ground-less camera leave Main Camera; we'll configure lighting separately.
            EnsureDirectionalSun();

            var root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, "Town01 Greybox");

            Material roadMat = WorldStaticUtility.GetOrCreateGreyMat("MAT_Greybox_Road", new Color(0.22f, 0.22f, 0.24f));
            Material kerbMat = WorldStaticUtility.GetOrCreateGreyMat("MAT_Greybox_Kerb", new Color(0.45f, 0.45f, 0.42f));
            Material bldgMat = WorldStaticUtility.GetOrCreateGreyMat("MAT_Greybox_Building", new Color(0.72f, 0.68f, 0.58f));
            Material zoneMat = WorldStaticUtility.GetOrCreateGreyMat("MAT_Greybox_Zone", new Color(0.3f, 0.55f, 0.75f, 0.5f));
            Material zebraMat = WorldStaticUtility.GetOrCreateGreyMat("MAT_Greybox_Zebra", new Color(0.92f, 0.92f, 0.9f));
            Material groundMat = WorldStaticUtility.GetOrCreateGreyMat("MAT_Greybox_Ground", new Color(0.35f, 0.42f, 0.28f));

            // Ground plane
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground_Town";
            ground.transform.SetParent(root.transform, false);
            ground.transform.position = new Vector3(20f, -0.05f, 0f);
            ground.transform.localScale = new Vector3(40f, 1f, 30f); // 400 x 300 m
            ground.GetComponent<MeshRenderer>().sharedMaterial = groundMat;
            WorldStaticUtility.MarkStaticBatching(ground);

            Transform roadsParent = CreateChild(root.transform, "Roads");
            Transform zonesParent = CreateChild(root.transform, "Zones");
            Transform buildingsParent = CreateChild(root.transform, "Buildings");
            Transform markersParent = CreateChild(root.transform, "Markers");

            WaypointNetwork network = AutoSimEditorPaths.LoadOrCreateAsset<WaypointNetwork>(AutoSimEditorPaths.Town01WaypointNetwork);
            network.ClearLanes();
            network.NetworkId = "Town01";
            network.ClosedLoops = true;

            BuildRoadFromControls(
                roadsParent, "Road_Ring", Town01LayoutData.RingRoadControls, true,
                Town01LayoutData.LaneCount, Town01LayoutData.LaneWidth, roadMat, network, "Ring");

            BuildRoadFromControls(
                roadsParent, "Road_Market", Town01LayoutData.MarketStreetControls, false,
                Town01LayoutData.LaneCount, Town01LayoutData.LaneWidth, roadMat, network, "Market");

            BuildRoadFromControls(
                roadsParent, "Road_Highway", Town01LayoutData.HighwayControls, false,
                2, 3.75f, roadMat, network, "Highway");

            BuildRoadFromControls(
                roadsParent, "Road_Residential", Town01LayoutData.ResidentialControls, false,
                1, 3.2f, roadMat, network, "Residential");

            network.EditorRelinkAll();
            EditorUtility.SetDirty(network);

            foreach (Town01LayoutData.ZoneSpec z in Town01LayoutData.Zones)
                CreateZone(zonesParent, markersParent, z, zoneMat, zebraMat, kerbMat);

            foreach (Town01LayoutData.BuildingFootprint b in Town01LayoutData.BuildingBlocks)
                CreateBuilding(buildingsParent, b, bldgMat);

            // Occlusion / batching note marker
            var notes = CreateChild(root.transform, "_LayoutNotes");
            var note = notes.gameObject.AddComponent<TownZoneMarker>();
            note.ZoneType = TownZoneType.Generic;
            note.Label = "See docs/TOWN01_LAYOUT.md — static batching on; one directional light; shadowDistance 50m";
            note.Radius = 1f;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, AutoSimEditorPaths.Town01Scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeGameObject = root;
            Debug.Log(
                "[AutoSim] Town01 greybox built (UNVERIFIED).\n" +
                $"Scene: {AutoSimEditorPaths.Town01Scene}\n" +
                $"Waypoints: {AutoSimEditorPaths.Town01WaypointNetwork} ({network.LaneCount} lanes)\n" +
                "Next: Tools → AutoSim → World → Apply Baked Lighting Settings\n" +
                "Drive-through after placing player vehicle; check Profiler draw calls.");
        }

        static void EnsureDirectionalSun()
        {
            Light[] lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            Light sun = null;
            foreach (Light l in lights)
            {
                if (l.type == LightType.Directional)
                {
                    sun = l;
                    break;
                }
            }

            if (sun == null)
            {
                var go = new GameObject("Directional Light");
                sun = go.AddComponent<Light>();
                sun.type = LightType.Directional;
            }

            sun.name = "Sun_Directional";
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.85f;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            sun.intensity = 1.1f;
            // Baked-only approach for additional lights; sun stays realtime (budget: 1 directional).
            sun.lightmapBakeType = LightmapBakeType.Mixed;
        }

        static Transform CreateChild(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        static void BuildRoadFromControls(
            Transform parent,
            string name,
            Vector3[] controls,
            bool closed,
            int laneCount,
            float laneWidth,
            Material mat,
            WaypointNetwork network,
            string lanePrefix)
        {
            var pathGo = new GameObject(name);
            pathGo.transform.SetParent(parent, false);
            var path = pathGo.AddComponent<RoadPath>();
            path.Closed = closed;
            path.LocalPoints = new List<Vector3>(controls);

            var settings = new RoadMeshUtility.RoadBuildSettings
            {
                LaneCount = laneCount,
                LaneWidth = laneWidth,
                KerbWidth = 0.35f,
                SampleSpacing = 2.5f,
                RoadThickness = 0.2f,
                DefaultSpeedLimitKmh = name.Contains("Highway") ? 60f : 40f,
                Closed = closed,
                NetworkId = "Town01"
            };

            List<Vector3> samples = RoadMeshUtility.SamplePolyline(controls, settings.SampleSpacing, closed);
            Mesh mesh = RoadMeshUtility.BuildRoadMesh(samples, settings);
            string meshPath = $"{AutoSimEditorPaths.ArtEnvRoads}/SM_{name}.asset";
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

            var meshGo = new GameObject("RoadMesh");
            meshGo.transform.SetParent(pathGo.transform, false);
            var mf = meshGo.AddComponent<MeshFilter>();
            var mr = meshGo.AddComponent<MeshRenderer>();
            var mc = meshGo.AddComponent<MeshCollider>();
            mf.sharedMesh = mesh;
            mc.sharedMesh = mesh;
            mr.sharedMaterial = mat;
            WorldStaticUtility.MarkStaticBatching(meshGo);

            RoadMeshUtility.BuildWaypointLanes(samples, settings, network, lanePrefix);
        }

        static void CreateZone(
            Transform zonesParent,
            Transform markersParent,
            Town01LayoutData.ZoneSpec z,
            Material zoneMat,
            Material zebraMat,
            Material kerbMat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"Zone_{z.Label}";
            go.transform.SetParent(zonesParent, false);
            go.transform.position = z.Position + Vector3.up * (z.MarkerScale.y * 0.5f);
            go.transform.localScale = z.MarkerScale;

            var col = go.GetComponent<Collider>();
            if (col != null)
                Object.DestroyImmediate(col);

            var mr = go.GetComponent<MeshRenderer>();
            if (z.Type == TownZoneType.ZebraCrossing)
                mr.sharedMaterial = zebraMat;
            else if (z.Type == TownZoneType.SignalledJunction)
                mr.sharedMaterial = kerbMat;
            else
                mr.sharedMaterial = zoneMat;

            WorldStaticUtility.MarkStaticBatching(go);

            var markerGo = new GameObject($"Marker_{z.Label}");
            markerGo.transform.SetParent(markersParent, false);
            markerGo.transform.position = z.Position + Vector3.up * 0.5f;
            var marker = markerGo.AddComponent<TownZoneMarker>();
            marker.ZoneType = z.Type;
            marker.Label = z.Label;
            marker.Radius = z.Radius;
        }

        static void CreateBuilding(Transform parent, Town01LayoutData.BuildingFootprint b, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = b.Name;
            go.transform.SetParent(parent, false);
            go.transform.position = b.Position;
            go.transform.localScale = b.Size;
            go.transform.rotation = Quaternion.Euler(0f, b.YawDeg, 0f);
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            var snap = go.AddComponent<ModularSnapTarget>();
            snap.GridSize = 1f;
            snap.SnapY = false;
            WorldStaticUtility.MarkStaticBatching(go);
        }
    }
}
