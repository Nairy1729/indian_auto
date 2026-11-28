using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor.Optimisation
{
    /// <summary>
    /// Adds LOD Groups to kit prefabs under selected folders or Environment/Prefabs defaults.
    /// Single-mesh kits get LOD0 + early cull (no duplicate LOD meshes required).
    /// </summary>
    public static class LodGroupSetupTool
    {
        const string EnvRoot = "Assets/_Project/Art/Environment";
        const string PrefabRoot = "Assets/_Project/Prefabs";

        [MenuItem("Tools/AutoSim/Optimisation/Add LOD Groups To Selected Folders")]
        public static void AddLodToSelection()
        {
            string[] folders = GetTargetFoldersFromSelection();
            if (folders.Length == 0)
            {
                Debug.LogWarning(
                    "[AutoSim] Select one or more folders in Project, or use Apply To Environment + Prefabs.");
                return;
            }

            int touched = ProcessFolders(folders);
            Debug.Log($"[AutoSim][UNVERIFIED] LOD Groups processed on {touched} prefab(s) in selection.");
        }

        [MenuItem("Tools/AutoSim/Optimisation/Add LOD Groups To Environment + Prefabs")]
        public static void AddLodToDefaults()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            var folders = new List<string>();
            if (AssetDatabase.IsValidFolder(EnvRoot))
                folders.Add(EnvRoot);
            if (AssetDatabase.IsValidFolder(PrefabRoot))
                folders.Add(PrefabRoot);

            int touched = ProcessFolders(folders.ToArray());
            Debug.Log(
                $"[AutoSim][UNVERIFIED] LOD Groups processed on {touched} prefab(s) under Environment + Prefabs.\n" +
                "Verify: open a kit prefab — LOD Group with LOD0 ~60%, LOD1 ~30%, Culled ~10%.");
        }

        static string[] GetTargetFoldersFromSelection()
        {
            var list = new List<string>();
            foreach (Object obj in Selection.objects)
            {
                string path = AssetDatabase.GetAssetPath(obj);
                if (string.IsNullOrEmpty(path))
                    continue;
                if (AssetDatabase.IsValidFolder(path))
                    list.Add(path);
                else
                {
                    string dir = Path.GetDirectoryName(path)?.Replace('\\', '/');
                    if (!string.IsNullOrEmpty(dir) && AssetDatabase.IsValidFolder(dir) && !list.Contains(dir))
                        list.Add(dir);
                }
            }

            return list.ToArray();
        }

        static int ProcessFolders(string[] folders)
        {
            string[] guids = AssetDatabase.FindAssets("t:Prefab", folders);
            int count = 0;
            try
            {
                for (int i = 0; i < guids.Length; i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                    EditorUtility.DisplayProgressBar(
                        "AutoSim LOD",
                        path,
                        guids.Length == 0 ? 1f : (float)i / guids.Length);
                    if (EnsureLodGroupOnPrefab(path))
                        count++;
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            AssetDatabase.SaveAssets();
            return count;
        }

        static bool EnsureLodGroupOnPrefab(string prefabPath)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
                if (renderers == null || renderers.Length == 0)
                    return false;

                // Skip UI / particles-only
                bool anyMesh = false;
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] is MeshRenderer or SkinnedMeshRenderer)
                    {
                        anyMesh = true;
                        break;
                    }
                }

                if (!anyMesh)
                    return false;

                LODGroup lod = root.GetComponent<LODGroup>();
                if (lod == null)
                    lod = root.AddComponent<LODGroup>();

                var meshRenderers = new List<Renderer>();
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] is MeshRenderer or SkinnedMeshRenderer)
                        meshRenderers.Add(renderers[i]);
                }

                // LOD0 full detail; LOD1 same renderers at lower screen % (until real LOD meshes exist); then cull.
                LOD[] lods =
                {
                    new LOD(0.6f, meshRenderers.ToArray()),
                    new LOD(0.3f, meshRenderers.ToArray()),
                    new LOD(0.1f, System.Array.Empty<Renderer>())
                };
                lod.SetLODs(lods);
                lod.RecalculateBounds();
                lod.fadeMode = LODFadeMode.CrossFade;
                lod.animateCrossFading = true;

                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                return true;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
