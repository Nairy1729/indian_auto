using AutoSim.Core.Events;
using AutoSim.Vehicle;
using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor
{
    public static class VehicleAuto01Builder
    {
        [MenuItem("Tools/AutoSim/Vehicle/Build Auto01 Prefab From FBX")]
        public static void BuildAuto01PrefabFromFbx()
        {
            AutoSimEditorPaths.EnsureProjectFolders();

            VehicleSpec spec = AutoSimEditorPaths.LoadOrCreateAsset<VehicleSpec>(AutoSimEditorPaths.VehicleSpecAsset);
            VoidEventChannel horn = AutoSimEditorPaths.LoadOrCreateAsset<VoidEventChannel>(AutoSimEditorPaths.HornEventAsset);
            VoidEventChannel tipOver = AutoSimEditorPaths.LoadOrCreateAsset<VoidEventChannel>(AutoSimEditorPaths.TipOverEventAsset);
            DamageEventChannel damage = AutoSimEditorPaths.LoadOrCreateAsset<DamageEventChannel>(AutoSimEditorPaths.DamageEventAsset);

            GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(AutoSimEditorPaths.Auto01Fbx);
            GameObject root;
            bool usedFbx;

            if (fbx != null)
            {
                root = BuildFromFbx(fbx, spec, horn, tipOver, damage);
                usedFbx = true;
            }
            else
            {
                Debug.LogWarning(
                    $"[AutoSim] FBX missing at {AutoSimEditorPaths.Auto01Fbx}. Building Auto01 prefab from placeholder hierarchy.");
                root = VehicleSetupMenus.BuildPlayableAutoHierarchy(
                    "PFB_Vehicle_Auto01",
                    spec,
                    horn,
                    tipOver,
                    damage,
                    createPrimitiveVisuals: true);
                usedFbx = false;
            }

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, AutoSimEditorPaths.Auto01Prefab);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = prefab;
            Debug.Log(
                $"[AutoSim] Auto01 prefab saved → {AutoSimEditorPaths.Auto01Prefab} " +
                $"({(usedFbx ? "FBX" : "placeholder fallback")}).\n" +
                "Assign AudioClips on VehicleAudio when ready (Engine/Horns folders).");
        }

        static GameObject BuildFromFbx(
            GameObject fbxAsset,
            VehicleSpec spec,
            VoidEventChannel horn,
            VoidEventChannel tipOver,
            DamageEventChannel damage)
        {
            var root = new GameObject("PFB_Vehicle_Auto01");
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(fbxAsset);
            visual.name = "SM_Auto01";
            visual.transform.SetParent(root.transform, false);

            Transform body = FindDeep(visual.transform, VehicleHierarchyNames.Body);
            Transform wheelF = FindDeep(visual.transform, VehicleHierarchyNames.WheelF);
            Transform wheelRL = FindDeep(visual.transform, VehicleHierarchyNames.WheelRL);
            Transform wheelRR = FindDeep(visual.transform, VehicleHierarchyNames.WheelRR);
            Transform handlebar = FindDeep(visual.transform, VehicleHierarchyNames.Handlebar);
            if (handlebar == null)
                Debug.LogWarning("[AutoSim] SM_Auto01.fbx has no Handlebar child — HandlebarVisual skipped.");

            if (wheelF == null || wheelRL == null || wheelRR == null)
            {
                Object.DestroyImmediate(root);
                throw new System.InvalidOperationException(
                    "SM_Auto01.fbx must contain Wheel_F, Wheel_RL, Wheel_RR child transforms.");
            }

            DisableCollidersOn(wheelF);
            DisableCollidersOn(wheelRL);
            DisableCollidersOn(wheelRR);

            EnsureBodyCollider(root, body);

            WheelCollider frontCol = CreateWheelCollider(root.transform, "WC_Front", wheelF.position, spec.WheelRadius);
            WheelCollider rearLCol = CreateWheelCollider(root.transform, "WC_RearLeft", wheelRL.position, spec.WheelRadius);
            WheelCollider rearRCol = CreateWheelCollider(root.transform, "WC_RearRight", wheelRR.position, spec.WheelRadius);

            return VehicleSetupMenus.FinishPlayableAuto(
                root,
                spec,
                horn,
                tipOver,
                damage,
                frontCol,
                rearLCol,
                rearRCol,
                wheelF,
                wheelRL,
                wheelRR,
                handlebar);
        }

        static void EnsureBodyCollider(GameObject root, Transform body)
        {
            if (body != null)
            {
                if (body.GetComponent<Collider>() == null)
                {
                    var box = body.gameObject.AddComponent<BoxCollider>();
                    box.size = new Vector3(1f, 1.4f, 2.4f);
                    box.center = new Vector3(0f, 0.2f, 0f);
                }
            }
            else if (root.GetComponent<Collider>() == null)
            {
                var box = root.AddComponent<BoxCollider>();
                box.size = new Vector3(1f, 1.5f, 2.6f);
                box.center = new Vector3(0f, 0.9f, 0f);
            }
        }

        static void DisableCollidersOn(Transform t)
        {
            foreach (var c in t.GetComponentsInChildren<Collider>())
                c.enabled = false;
        }

        static WheelCollider CreateWheelCollider(Transform parent, string name, Vector3 worldPos, float radius)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            var col = go.AddComponent<WheelCollider>();
            col.radius = radius;
            col.suspensionDistance = 0.18f;
            return col;
        }

        public static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name)
                return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindDeep(root.GetChild(i), name);
                if (found != null)
                    return found;
            }
            return null;
        }
    }
}
