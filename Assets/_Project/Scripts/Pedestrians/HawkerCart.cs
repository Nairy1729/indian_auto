using UnityEngine;

namespace AutoSim.Pedestrians
{
    /// <summary>Static street stall. Pedestrians cluster beside it and do not walk away.</summary>
    public sealed class HawkerCart : MonoBehaviour
    {
        [SerializeField] float _clusterRadius = 2.4f;

        bool _active;

        public bool IsActive => _active;
        public float ClusterRadius => _clusterRadius;

        public void Activate(Vector3 position)
        {
            transform.position = position;
            _active = true;
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            _active = false;
            gameObject.SetActive(false);
        }

        public Vector3 ClusterPoint(int index)
        {
            float angle = index * 1.7f;
            return transform.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * _clusterRadius;
        }
    }
}