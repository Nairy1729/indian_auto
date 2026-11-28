using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor.Optimisation
{
    public static class ImportAudits
    {
        [MenuItem("Tools/AutoSim/Optimisation/Texture Import Audit & Fix", priority = 41)]
        public static void TextureAudit()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            int changed = 0;
            changed += TextureImportAstcTool.ApplyToFolder(TextureImportAstcTool.PropsFolder, TextureImportAstcTool.PropsMaxSize);
            changed += TextureImportAstcTool.ApplyToFolder(TextureImportAstcTool.BuildingsFolder, TextureImportAstcTool.BuildingsMaxSize);
            changed += TextureImportAstcTool.ApplyToFolder(TextureImportAstcTool.EnvironmentFolder + "/Nature", TextureImportAstcTool.PropsMaxSize);
            changed += TextureImportAstcTool.ApplyToFolder(TextureImportAstcTool.EnvironmentFolder + "/Roads", TextureImportAstcTool.PropsMaxSize);
            changed += TextureImportAstcTool.ApplyToFolder("Assets/_Project/Art/Vehicles", TextureImportAstcTool.HeroMaxSize);
            changed += TextureImportAstcTool.ApplyToFolder("Assets/_Project/Art/UI", TextureImportAstcTool.HeroMaxSize);
            AssetDatabase.Refresh();
            Debug.Log("[AutoSim] Texture audit fixed " + changed + " importer(s). ASTC 6x6, mipmaps on, Read/Write off (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Optimisation/Mesh Import Audit", priority = 42)]
        public static void MeshAudit()
        {
            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { "Assets/_Project" });
            int changed = 0;
            var report = new StringBuilder();
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer == null)
                    continue;
                bool dirty = false;
                if (importer.isReadable)
                {
                    importer.isReadable = false;
                    dirty = true;
                }

                if (importer.meshOptimizationFlags != MeshOptimizationFlags.Everything)
                {
                    importer.meshOptimizationFlags = MeshOptimizationFlags.Everything;
                    dirty = true;
                }

                bool prop = path.Replace('\\', '/').Contains("/Props/") || path.Contains("/Environment/");
                if (prop && importer.importBlendShapes)
                {
                    importer.importBlendShapes = false;
                    dirty = true;
                }

                if (!dirty)
                    continue;
                importer.SaveAndReimport();
                changed++;
                report.AppendLine(path);
            }

            Debug.Log("[AutoSim] Mesh audit reimported " + changed + " model(s) (UNVERIFIED).\n" + report);
        }

        [MenuItem("Tools/AutoSim/Optimisation/Audio Import Audit", priority = 43)]
        public static void AudioAudit()
        {
            string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/_Project" });
            int changed = 0;
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var importer = AssetImporter.GetAtPath(path) as AudioImporter;
                if (importer == null)
                    continue;
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                float length = clip != null ? clip.length : 0f;
                bool loopBed = length > 10f || path.Contains("/Ambience/") || path.Contains("/Music/");
                var settings = importer.defaultSampleSettings;
                bool dirty = false;
                if (settings.compressionFormat != AudioCompressionFormat.Vorbis)
                {
                    settings.compressionFormat = AudioCompressionFormat.Vorbis;
                    dirty = true;
                }

                if (Mathf.Abs(settings.quality - 0.5f) > 0.02f)
                {
                    settings.quality = 0.5f;
                    dirty = true;
                }

                AudioClipLoadType want = loopBed
                    ? AudioClipLoadType.Streaming
                    : AudioClipLoadType.DecompressOnLoad;
                if (settings.loadType != want)
                {
                    settings.loadType = want;
                    dirty = true;
                }

                if (!dirty)
                    continue;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
                changed++;
            }

            Debug.Log("[AutoSim] Audio audit reimported " + changed + " clip(s). Vorbis 0.5, stream >10s, decompress short SFX (UNVERIFIED).");
        }
    }
}
