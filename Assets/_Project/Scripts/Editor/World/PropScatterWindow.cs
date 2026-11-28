using System.Collections.Generic;
using AutoSim.World;
using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor.WorldTools
{
    public sealed class PropScatterWindow : EditorWindow
    {
        RoadPath _path;
        GameObject _prefab;
        int _count = 20;
        float _posJitter = 0.75f;
        float _yawJitter = 25f;
        float _heightOffset;
        bool _clearExisting = true;
        string _containerName = "ScatteredProps";

        [MenuItem("Tools/AutoSim/World/Prop Scatter")]
        public static void Open()
        {
            var win = GetWindow<PropScatterWindow>("Prop Scatter");
            win.minSize = new Vector2(360f, 360f);
            win.Show();
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("Scatter Prefabs Along Spline", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Places N instances of a prefab along a RoadPath with position/yaw jitter. " +
                "Use for trees, stalls, bollards along kerbs.",
                MessageType.Info);

            _path = (RoadPath)EditorGUILayout.ObjectField("Spline (RoadPath)", _path, typeof(RoadPath), true);
            if (_path == null && Selection.activeGameObject != null)
                _path = Selection.activeGameObject.GetComponent<RoadPath>();

            _prefab = (GameObject)EditorGUILayout.ObjectField("Prefab", _prefab, typeof(GameObject), false);
            _count = EditorGUILayout.IntSlider("Count", _count, 1, 500);
            _posJitter = EditorGUILayout.FloatField("Position Jitter (m)", _posJitter);
            _yawJitter = EditorGUILayout.FloatField("Yaw Jitter (deg)", _yawJitter);
            _heightOffset = EditorGUILayout.FloatField("Height Offset", _heightOffset);
            _clearExisting = EditorGUILayout.Toggle("Clear Existing Container", _clearExisting);
            _containerName = EditorGUILayout.TextField("Container Name", _containerName);

            using (new EditorGUI.DisabledScope(_path == null || _prefab == null))
            {
                if (GUILayout.Button("Scatter Prefabs", GUILayout.Height(32)))
                    Scatter();
            }
        }

        void Scatter()
        {
            if (_path == null || _prefab == null)
                return;

            var samples = new List<Vector3>();
            _path.SampleWorldPoints(1f, samples);
            if (samples.Count < 2)
            {
                EditorUtility.DisplayDialog("Prop Scatter", "RoadPath needs at least 2 samples.", "OK");
                return;
            }

            Transform parentRoot = _path.transform;
            Transform container = parentRoot.Find(_containerName);
            if (container != null && _clearExisting)
            {
                Undo.DestroyObjectImmediate(container.gameObject);
                container = null;
            }
            if (container == null)
            {
                var go = new GameObject(_containerName);
                Undo.RegisterCreatedObjectUndo(go, "Scatter Container");
                go.transform.SetParent(parentRoot, false);
                container = go.transform;
            }

            var rng = new System.Random(unchecked(_path.GetInstanceID() * 397) ^ _count);
            for (int i = 0; i < _count; i++)
            {
                float t = _count == 1 ? 0.5f : i / (float)(_count - 1);
                int idx = Mathf.Clamp(Mathf.RoundToInt(t * (samples.Count - 1)), 0, samples.Count - 1);
                Vector3 pos = samples[idx];
                Vector3 forward = RoadMeshUtility.EstimateForward(samples, idx, _path.Closed);
                Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

                float jx = ((float)rng.NextDouble() * 2f - 1f) * _posJitter;
                float jz = ((float)rng.NextDouble() * 2f - 1f) * _posJitter * 0.25f;
                pos += right * jx + forward * jz;
                pos.y += _heightOffset;

                float yaw = Quaternion.LookRotation(forward, Vector3.up).eulerAngles.y;
                yaw += ((float)rng.NextDouble() * 2f - 1f) * _yawJitter;

                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(_prefab);
                if (instance == null)
                    instance = Object.Instantiate(_prefab);
                Undo.RegisterCreatedObjectUndo(instance, "Scatter Prop");
                instance.name = $"{_prefab.name}_{i:D3}";
                instance.transform.SetParent(container, true);
                instance.transform.position = pos;
                instance.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            }

            Debug.Log($"[AutoSim] Scattered {_count} × '{_prefab.name}' under {container.name}.");
        }
    }
}
