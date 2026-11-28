using System.IO;
using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor.Optimisation
{
    /// <summary>
    /// ASTC 6×6 Android import: max 1024 props, max 2048 buildings (M5 optimisation pass).
    /// Menu applies to folders; AssetPostprocessor enforces on new imports under Art/Environment.
    /// </summary>
    public static class TextureImportAstcTool
    {
        public const string PropsFolder = "Assets/_Project/Art/Environment/Props";
        public const string BuildingsFolder = "Assets/_Project/Art/Environment/Buildings";
        public const string EnvironmentFolder = "Assets/_Project/Art/Environment";

        public const int PropsMaxSize = 512;
        public const int BuildingsMaxSize = 1024;
        public const int HeroMaxSize = 1024;

        [MenuItem("Tools/AutoSim/Optimisation/Apply ASTC Texture Import Presets")]
        public static void ApplyAstcPresets()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            int props = ApplyToFolder(PropsFolder, PropsMaxSize);
            int buildings = ApplyToFolder(BuildingsFolder, BuildingsMaxSize);
            // Nature / Roads treated like props (1024) for mobile budget.
            int nature = ApplyToFolder(EnvironmentFolder + "/Nature", PropsMaxSize);
            int roads = ApplyToFolder(EnvironmentFolder + "/Roads", PropsMaxSize);

            AssetDatabase.Refresh();
            Debug.Log(
                $"[AutoSim][UNVERIFIED] ASTC 6×6 applied — Props:{props} Buildings:{buildings} Nature:{nature} Roads:{roads}.\n" +
                "Verify: Android override ASTC 6×6, mipmaps on, Read/Write off. Props 512, buildings/vehicles/UI 1024.");
        }

        [MenuItem("Tools/AutoSim/Optimisation/Apply ASTC To Selected Textures")]
        public static void ApplyToSelection()
        {
            int count = 0;
            foreach (Object obj in Selection.objects)
            {
                string path = AssetDatabase.GetAssetPath(obj);
                if (string.IsNullOrEmpty(path))
                    continue;
                if (AssetDatabase.IsValidFolder(path))
                {
                    int max = path.Replace('\\', '/').Contains("/Buildings") ? BuildingsMaxSize : PropsMaxSize;
                    count += ApplyToFolder(path, max);
                    continue;
                }

                if (ApplyToTexturePath(path, GuessMaxSize(path)))
                    count++;
            }

            AssetDatabase.Refresh();
            Debug.Log($"[AutoSim][UNVERIFIED] ASTC applied to {count} texture(s) from selection.");
        }

        public static int ApplyToFolder(string folder, int maxSize)
        {
            if (!AssetDatabase.IsValidFolder(folder))
                return 0;

            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
            int count = 0;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (ApplyToTexturePath(path, maxSize))
                    count++;
            }

            return count;
        }

        public static bool ApplyToTexturePath(string assetPath, int maxSize)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
                return false;

            bool dirty = false;
            if (!importer.mipmapEnabled)
            {
                importer.mipmapEnabled = true;
                dirty = true;
            }

            if (importer.isReadable)
            {
                importer.isReadable = false;
                dirty = true;
            }

            if (importer.maxTextureSize > maxSize)
            {
                importer.maxTextureSize = maxSize;
                dirty = true;
            }

            TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
            if (!android.overridden
                || android.format != TextureImporterFormat.ASTC_6x6
                || android.maxTextureSize > maxSize)
            {
                android.overridden = true;
                android.format = TextureImporterFormat.ASTC_6x6;
                android.maxTextureSize = Mathf.Min(android.maxTextureSize == 0 ? maxSize : android.maxTextureSize, maxSize);
                if (android.maxTextureSize == 0 || android.maxTextureSize > maxSize)
                    android.maxTextureSize = maxSize;
                importer.SetPlatformTextureSettings(android);
                dirty = true;
            }

            // Default / Standalone keep reasonable size for Editor.
            if (importer.maxTextureSize > maxSize)
            {
                importer.maxTextureSize = maxSize;
                dirty = true;
            }

            if (!dirty)
                return false;

            importer.SaveAndReimport();
            return true;
        }

        public static int GuessMaxSize(string assetPath)
        {
            string p = assetPath.Replace('\\', '/');
            if (p.Contains("/Buildings/") || p.Contains("/Vehicles/") || p.Contains("/UI/"))
                return BuildingsMaxSize;
            return PropsMaxSize;
        }
    }

    /// <summary>Enforces ASTC presets on import under Art/Environment.</summary>
    public sealed class EnvironmentTexturePostprocessor : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            string path = assetPath.Replace('\\', '/');
            if (!path.StartsWith(TextureImportAstcTool.EnvironmentFolder))
                return;

            var importer = (TextureImporter)assetImporter;
            int max = TextureImportAstcTool.GuessMaxSize(path);
            if (importer.maxTextureSize > max)
                importer.maxTextureSize = max;
            importer.mipmapEnabled = true;
            importer.isReadable = false;

            TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
            android.overridden = true;
            android.format = TextureImporterFormat.ASTC_6x6;
            android.maxTextureSize = max;
            importer.SetPlatformTextureSettings(android);
        }
    }
}
