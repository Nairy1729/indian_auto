using AutoSim.World;
using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor.WorldTools
{
    public sealed class GridSnapperWindow : EditorWindow
    {
        float _gridSize = 1f;
        bool _snapY;
        bool _addComponentIfMissing = true;

        [MenuItem("Tools/AutoSim/World/Grid Snapper")]
        public static void Open()
        {
            var win = GetWindow<GridSnapperWindow>("Grid Snapper");
            win.minSize = new Vector2(320f, 260f);
            win.Show();
        }

        [MenuItem("Tools/AutoSim/World/Snap Selection To 1m Grid")]
        public static void SnapSelectionQuick()
        {
            SnapSelection(1f, false, true);
        }

        [MenuItem("Tools/AutoSim/World/Rotate Selection +90 Y")]
        public static void RotatePlus90()
        {
            RotateSelection(90f);
        }

        [MenuItem("Tools/AutoSim/World/Rotate Selection -90 Y")]
        public static void RotateMinus90()
        {
            RotateSelection(-90f);
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("Modular Kit Grid Snap", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Snaps selected transforms to a 1 m modular grid and 90° yaw. " +
                "Optionally adds ModularSnapTarget for kit pieces.",
                MessageType.Info);

            _gridSize = EditorGUILayout.FloatField("Grid Size (m)", _gridSize);
            _snapY = EditorGUILayout.Toggle("Snap Y", _snapY);
            _addComponentIfMissing = EditorGUILayout.Toggle("Add ModularSnapTarget", _addComponentIfMissing);

            EditorGUILayout.Space(6);
            using (new EditorGUI.DisabledScope(Selection.transforms.Length == 0))
            {
                if (GUILayout.Button("Snap Selection", GUILayout.Height(28)))
                    SnapSelection(_gridSize, _snapY, _addComponentIfMissing);

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Yaw +90°"))
                    RotateSelection(90f);
                if (GUILayout.Button("Yaw −90°"))
                    RotateSelection(-90f);
                if (GUILayout.Button("Yaw 0°"))
                    SetYaw(0f);
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField($"Selected: {Selection.transforms.Length}", EditorStyles.miniLabel);
        }

        static void SnapSelection(float gridSize, bool snapY, bool addComponent)
        {
            float g = gridSize > 0.01f ? gridSize : 1f;
            int count = 0;
            foreach (Transform t in Selection.transforms)
            {
                if (t == null)
                    continue;
                Undo.RecordObject(t, "Grid Snap");
                if (addComponent)
                {
                    var snap = t.GetComponent<ModularSnapTarget>();
                    if (snap == null)
                        snap = Undo.AddComponent<ModularSnapTarget>(t.gameObject);
                    snap.GridSize = g;
                    snap.SnapY = snapY;
                    snap.SnapNow();
                }
                else
                {
                    Vector3 p = t.position;
                    p.x = Mathf.Round(p.x / g) * g;
                    p.z = Mathf.Round(p.z / g) * g;
                    if (snapY)
                        p.y = Mathf.Round(p.y / g) * g;
                    t.position = p;
                    Vector3 e = t.eulerAngles;
                    e.y = Mathf.Round(e.y / 90f) * 90f;
                    t.rotation = Quaternion.Euler(e.x, e.y, e.z);
                }
                count++;
            }
            Debug.Log($"[AutoSim] Snapped {count} transform(s) to {g} m grid.");
        }

        static void RotateSelection(float deltaYaw)
        {
            foreach (Transform t in Selection.transforms)
            {
                if (t == null)
                    continue;
                Undo.RecordObject(t, "Rotate 90");
                t.Rotate(0f, deltaYaw, 0f, Space.World);
                Vector3 e = t.eulerAngles;
                e.y = Mathf.Round(e.y / 90f) * 90f;
                t.rotation = Quaternion.Euler(e.x, e.y, e.z);
            }
        }

        static void SetYaw(float yaw)
        {
            foreach (Transform t in Selection.transforms)
            {
                if (t == null)
                    continue;
                Undo.RecordObject(t, "Set Yaw");
                Vector3 e = t.eulerAngles;
                e.y = yaw;
                t.rotation = Quaternion.Euler(e.x, e.y, e.z);
            }
        }
    }
}
