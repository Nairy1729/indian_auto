using UnityEngine;

namespace AutoSim.World
{
    /// <summary>
    /// Marks modular kit pieces for Grid Snapper (1 m grid, 90° yaw).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ModularSnapTarget : MonoBehaviour
    {
        [Tooltip("Grid size in metres (AutoSim modular kit default = 1).")]
        [Min(0.1f)] public float GridSize = 1f;

        [Tooltip("Snap Y as well (usually false for ground-placed buildings).")]
        public bool SnapY;

        public void SnapNow()
        {
            Vector3 p = transform.position;
            float g = GridSize > 0.01f ? GridSize : 1f;
            p.x = Mathf.Round(p.x / g) * g;
            p.z = Mathf.Round(p.z / g) * g;
            if (SnapY)
                p.y = Mathf.Round(p.y / g) * g;
            transform.position = p;

            Vector3 euler = transform.eulerAngles;
            euler.y = Mathf.Round(euler.y / 90f) * 90f;
            transform.rotation = Quaternion.Euler(euler.x, euler.y, euler.z);
        }
    }
}
