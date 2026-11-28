using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AutoSim.Editor.Optimisation
{
    /// <summary>
    /// Attempts to enable GPU Resident Drawer on URP assets / Graphics settings (Unity 6).
    /// Properties vary by URP version — script sets what SerializedObject exposes and documents the rest.
    /// </summary>
    public static class GpuResidentDrawerSetup
    {
        [MenuItem("Tools/AutoSim/Optimisation/Enable GPU Resident Drawer")]
        public static void EnableGpuResidentDrawer()
        {
            int urpTouched = 0;
            string[] urpGuids = AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset");
            foreach (string guid in urpGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Object asset = AssetDatabase.LoadAssetAtPath<Object>(path);
                if (asset == null)
                    continue;
                if (TrySetGpuResidentDrawerOnObject(asset))
                {
                    urpTouched++;
                    EditorUtility.SetDirty(asset);
                }
            }

            // Also scan Settings folder for any ScriptableObject pipeline assets by name.
            string settingsDir = "Assets/_Project/Settings";
            if (AssetDatabase.IsValidFolder(settingsDir))
            {
                string[] all = AssetDatabase.FindAssets(string.Empty, new[] { settingsDir });
                foreach (string guid in all)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (!path.EndsWith(".asset"))
                        continue;
                    Object asset = AssetDatabase.LoadAssetAtPath<Object>(path);
                    if (asset == null)
                        continue;
                    if (TrySetGpuResidentDrawerOnObject(asset))
                    {
                        urpTouched++;
                        EditorUtility.SetDirty(asset);
                    }
                }
            }

            bool graphicsOk = TryConfigureGraphicsSettings();

            AssetDatabase.SaveAssets();

            Debug.Log(
                "[AutoSim][UNVERIFIED] GPU Resident Drawer setup attempted.\n" +
                $"URP/settings assets touched: {urpTouched}. GraphicsSettings patched: {graphicsOk}.\n" +
                "HUMAN VERIFY (Unity 6):\n" +
                "1) Edit → Project Settings → Graphics → confirm GPU Resident Drawer / BatchRendererGroup mode if listed.\n" +
                "2) Select URP Asset → Inspector → Rendering / GPU Resident Drawer → Instantiated / Enabled.\n" +
                "3) Ensure SRP Batcher is ON; Mesh Renderers use compatible materials (no material property blocks on statics).\n" +
                "4) Player Settings → Other → BatchRendererGroup Variants as needed for device.\n" +
                "If SerializedProperty was missing for your URP version, set the Inspector toggle manually — script is best-effort.");
        }

        static bool TrySetGpuResidentDrawerOnObject(Object asset)
        {
            var so = new SerializedObject(asset);
            bool changed = false;

            // Common Unity 6 URP property names (best-effort).
            string[] modeProps =
            {
                "m_GPUResidentDrawerMode",
                "m_GpuResidentDrawerMode",
                "gpuResidentDrawerMode",
                "m_GPUResidentDrawerSettings.mode",
                "m_GPUResidentDrawerSettings.m_Mode"
            };

            foreach (string propName in modeProps)
            {
                SerializedProperty p = so.FindProperty(propName);
                if (p == null)
                    continue;

                // Enum: 0 Disabled, 1 InstantiatedGPUResidentDrawer / Enabled — set non-zero.
                if (p.propertyType == SerializedPropertyType.Enum)
                {
                    if (p.enumValueIndex == 0 && p.enumNames != null && p.enumNames.Length > 1)
                    {
                        p.enumValueIndex = 1;
                        changed = true;
                    }
                }
                else if (p.propertyType == SerializedPropertyType.Integer)
                {
                    if (p.intValue == 0)
                    {
                        p.intValue = 1;
                        changed = true;
                    }
                }

                break;
            }

            string[] boolProps =
            {
                "m_UseGPUResidentDrawer",
                "m_GPUResidentDrawerEnabled",
                "m_SupportsGPUResidentDrawer"
            };
            foreach (string propName in boolProps)
            {
                SerializedProperty p = so.FindProperty(propName);
                if (p != null && p.propertyType == SerializedPropertyType.Boolean && !p.boolValue)
                {
                    p.boolValue = true;
                    changed = true;
                }
            }

            // Keep SRP Batcher on when exposed.
            SerializedProperty srp = so.FindProperty("m_UseSRPBatcher") ?? so.FindProperty("m_SRPBatcher");
            if (srp != null && srp.propertyType == SerializedPropertyType.Boolean && !srp.boolValue)
            {
                srp.boolValue = true;
                changed = true;
            }

            if (changed)
                so.ApplyModifiedPropertiesWithoutUndo();
            return changed;
        }

        static bool TryConfigureGraphicsSettings()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (assets == null || assets.Length == 0)
            {
                // Project may not have ProjectSettings in repo yet.
                string abs = Path.Combine(Application.dataPath, "../ProjectSettings/GraphicsSettings.asset");
                if (!File.Exists(abs))
                {
                    Debug.LogWarning(
                        "[AutoSim] ProjectSettings/GraphicsSettings.asset not found — enable GPU RD in Editor Project Settings manually.");
                    return false;
                }
            }

            // GraphicsSettings is not always loadable as SO; try SerializedObject on GraphicsSettings.asset.
            Object gfx = AssetDatabase.LoadMainAssetAtPath("ProjectSettings/GraphicsSettings.asset");
            if (gfx == null)
                return false;

            return TrySetGpuResidentDrawerOnObject(gfx);
        }
    }
}
