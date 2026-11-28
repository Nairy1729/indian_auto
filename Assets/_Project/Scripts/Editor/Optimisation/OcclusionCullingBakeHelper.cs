using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AutoSim.Editor.Optimisation
{
    /// <summary>
    /// Prepares occlusion culling bake settings. Human must run Window → Rendering → Occlusion Culling → Bake.
    /// </summary>
    public static class OcclusionCullingBakeHelper
    {
        [MenuItem("Tools/AutoSim/Optimisation/Configure Occlusion Culling Bake Settings")]
        public static void ConfigureOcclusionBake()
        {
            // Mark selected static renderers as occluder/occludee when possible.
            int flagged = 0;
            GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
            foreach (GameObject root in roots)
            {
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                {
                    GameObject go = t.gameObject;
                    if (go.GetComponent<Renderer>() == null && go.GetComponent<MeshFilter>() == null)
                        continue;

                    // Skip vehicles / dynamic agents by name heuristics.
                    string n = go.name;
                    if (ContainsDynamicHint(n))
                        continue;

                    StaticEditorFlags flags = GameObjectUtility.GetStaticEditorFlags(go);
                    StaticEditorFlags desired = flags
                                                | StaticEditorFlags.OccluderStatic
                                                | StaticEditorFlags.OccludeeStatic
                                                | StaticEditorFlags.BatchingStatic;
                    if (flags != desired)
                    {
                        GameObjectUtility.SetStaticEditorFlags(go, desired);
                        flagged++;
                    }
                }
            }

            // OcclusionCullingVisualization / bake parameters live in OcclusionCullingWindow — set via reflection if present.
            TrySetOcclusionParameters();

            EditorSceneManagerMarkDirty();
            Debug.Log(
                $"[AutoSim][UNVERIFIED] Occlusion prep: flagged {flagged} GameObject(s) Occluder/Occludee/Batching static.\n" +
                "HUMAN MUST BAKE:\n" +
                "1) Window → Rendering → Occlusion Culling\n" +
                "2) Bake tab → Smallest Occluder ~5, Smallest Hole ~0.25, Backface Threshold ~100 (tune for town)\n" +
                "3) Click Bake. Save scene.\n" +
                "4) Play and verify camera occlusion in Stats / Frame Debugger.\n" +
                "Do not bake dynamic pedestrians/vehicles as OccluderStatic.");
        }

        [MenuItem("Tools/AutoSim/Optimisation/Mark Selection Occlusion Static")]
        public static void MarkSelection()
        {
            int count = 0;
            foreach (GameObject go in Selection.gameObjects)
            {
                StaticEditorFlags flags = GameObjectUtility.GetStaticEditorFlags(go);
                GameObjectUtility.SetStaticEditorFlags(
                    go,
                    flags | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic |
                    StaticEditorFlags.BatchingStatic);
                count++;
            }

            Debug.Log($"[AutoSim][UNVERIFIED] Marked {count} selected object(s) occlusion/batching static.");
        }

        static bool ContainsDynamicHint(string name)
        {
            string lower = name.ToLowerInvariant();
            return lower.Contains("player")
                   || lower.Contains("auto")
                   || lower.Contains("traffic")
                   || lower.Contains("pedestrian")
                   || lower.Contains("cow")
                   || lower.Contains("wheel")
                   || lower.Contains("camera")
                   || lower.Contains("cinemachine")
                   || lower.Contains("cm_");
        }

        static void TrySetOcclusionParameters()
        {
            // Unity stores last bake settings in Editor prefs / OcclusionCullingVisualization — best-effort only.
            EditorPrefs.SetFloat("OcclusionCullingWindow.SmallestOccluder", 5f);
            EditorPrefs.SetFloat("OcclusionCullingWindow.SmallestHole", 0.25f);
            EditorPrefs.SetFloat("OcclusionCullingWindow.BackfaceThreshold", 100f);
        }

        static void EditorSceneManagerMarkDirty()
        {
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        }
    }
}
