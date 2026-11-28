using UnityEngine;

namespace AutoSim.Vehicle
{
    public sealed class WheelVisualSync : MonoBehaviour
    {
        [SerializeField] WheelCollider _collider;
        [SerializeField] Transform _visual;

        public void Configure(WheelCollider wheelCollider, Transform visual)
        {
            _collider = wheelCollider;
            _visual = visual;
        }

        void LateUpdate()
        {
            if (_collider == null || _visual == null)
                return;

            _collider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            _visual.SetPositionAndRotation(pos, rot);
        }
    }
}
