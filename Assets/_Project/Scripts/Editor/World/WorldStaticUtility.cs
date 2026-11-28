using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor.WorldTools
{
    internal static class WorldStaticUtility
    {
        public static readonly StaticEditorFlags GreyboxStaticFlags =
            StaticEditorFlags.BatchingStatic |
            StaticEditorFlags.ContributeGI |
            StaticEditorFlags.OccluderStatic |
            StaticEditorFlags.OccludeeStatic |
            StaticEditorFlags.ReflectionProbeStatic;

        public static void MarkStaticBatching(GameObject go)
        {
            if (go == null)
                return;
            GameObjectUtility.SetStaticEditorFlags(go, GreyboxStaticFlags);
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, GreyboxStaticFlags);
        }

        public static Material GetOrCreateGreyMat(string name, Color color)
        {
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.Root + "/Art/Materials");
            string path = $"{AutoSimEditorPaths.Root}/Art/Materials/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null)
                return mat;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            if (shader == null)
                shader = Shader.Find("Diffuse");

            mat = new Material(shader) { name = name, color = color };
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }
    }
}
