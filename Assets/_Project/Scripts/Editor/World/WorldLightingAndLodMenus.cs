using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace AutoSim.Editor.WorldTools
{
    public static class WorldLightingAndLodMenus
    {
        [MenuItem("Tools/AutoSim/World/Apply Baked Lighting Settings")]
        public static void ApplyBakedLightingSettings()
        {
            // Shadow distance per PERFORMANCE_BUDGET.md
            QualitySettings.shadowDistance = 50f;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowResolution = ShadowResolution.Medium;
            QualitySettings.realtimeReflectionProbes = false;

            // Prefer baked GI; realtime GI off for mobile.
            Lightmapping.lightingSettings = GetOrCreateLightingSettings();
            Lightmapping.lightingSettings.bakedGI = true;
            Lightmapping.lightingSettings.realtimeGI = false;
            Lightmapping.lightingSettings.mixedBakeMode = MixedLightingMode.Shadowmask;
            Lightmapping.lightingSettings.directionalityMode = LightmapsMode.NonDirectional;
            Lightmapping.lightingSettings.lightmapResolution = 20f;
            Lightmapping.lightingSettings.lightmapPadding = 2;
            EditorUtility.SetDirty(Lightmapping.lightingSettings);

            // Ensure single directional light configuration in open scene.
            Light sun = null;
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (l.type != LightType.Directional)
                {
                    // Force non-directional lights toward baked-only.
                    l.lightmapBakeType = LightmapBakeType.Baked;
                    continue;
                }

                if (sun == null)
                    sun = l;
                else
                {
                    Debug.LogWarning($"[AutoSim] Extra directional light '{l.name}' found — disable or remove to keep budget (1 realtime directional).");
                }
            }

            if (sun != null)
            {
                sun.shadows = LightShadows.Soft;
                sun.lightmapBakeType = LightmapBakeType.Mixed;
            }
            else
            {
                Debug.LogWarning("[AutoSim] No directional light in open scene. Run Build Town01 Greybox or add one Sun.");
            }

            if (EditorSceneManager.GetActiveScene().IsValid())
                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

            Debug.Log(
                "[AutoSim] Applied baked-oriented lighting settings (UNVERIFIED).\n" +
                "QualitySettings.shadowDistance = 50\n" +
                "Realtime GI off, Baked GI on, Mixed Shadowmask\n" +
                "Verify: Window → Rendering → Lighting, and Quality shadow distance.");
        }

        [MenuItem("Tools/AutoSim/World/Create LOD Group Template Prefab")]
        public static void CreateLodGroupTemplate()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.PrefabWorld);

            var root = new GameObject("PFB_World_LodTemplate");
            var lodGroup = root.AddComponent<LODGroup>();

            var lod0 = CreateLodChild(root.transform, "LOD0_High", PrimitiveType.Cube, new Color(0.8f, 0.8f, 0.75f), 1f);
            var lod1 = CreateLodChild(root.transform, "LOD1_Mid", PrimitiveType.Cube, new Color(0.65f, 0.65f, 0.6f), 0.7f);
            var lod2 = CreateLodChild(root.transform, "LOD2_Low", PrimitiveType.Cube, new Color(0.5f, 0.5f, 0.48f), 0.4f);

            lodGroup.SetLODs(new[]
            {
                new LOD(0.6f, new[] { lod0 }),
                new LOD(0.2f, new[] { lod1 }),
                new LOD(0.05f, new[] { lod2 })
            });
            lodGroup.RecalculateBounds();

            WorldStaticUtility.MarkStaticBatching(root);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, AutoSimEditorPaths.LodTemplatePrefab);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = prefab;
            Debug.Log(
                $"[AutoSim] LOD template prefab → {AutoSimEditorPaths.LodTemplatePrefab}\n" +
                "Duplicate for buildings/props; replace child meshes with kit LODs. Screen heights: 60% / 20% / 5%.");
        }

        [MenuItem("Tools/AutoSim/World/Mark Selection Static Batching")]
        public static void MarkSelectionStatic()
        {
            int n = 0;
            foreach (GameObject go in Selection.gameObjects)
            {
                WorldStaticUtility.MarkStaticBatching(go);
                n++;
            }
            Debug.Log($"[AutoSim] Marked {n} object(s) with BatchingStatic + GI/Occlusion flags.");
        }

        static Renderer CreateLodChild(Transform parent, string name, PrimitiveType type, Color color, float scale)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localScale = Vector3.one * scale;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            Material mat = WorldStaticUtility.GetOrCreateGreyMat($"MAT_LodTemplate_{name}", color);
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            return mr;
        }

        static LightingSettings GetOrCreateLightingSettings()
        {
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.Root + "/Settings");
            string path = AutoSimEditorPaths.Root + "/Settings/LightingSettings_Town01.asset";
            LightingSettings settings = AssetDatabase.LoadAssetAtPath<LightingSettings>(path);
            if (settings != null)
                return settings;

            settings = new LightingSettings { name = "LightingSettings_Town01" };
            AssetDatabase.CreateAsset(settings, path);
            return settings;
        }
    }
}
