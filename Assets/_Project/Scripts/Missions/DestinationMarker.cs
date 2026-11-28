using AutoSim.Core.Navigation;
using UnityEngine;

namespace AutoSim.Missions
{
    /// <summary>World marker for pickup/drop. UI/minimap bind via <see cref="INavigationArrowTarget"/>.</summary>
    public sealed class DestinationMarker : MonoBehaviour, INavigationArrowTarget
    {
        [SerializeField] string _label = "Destination";
        [SerializeField] bool _active;
        [SerializeField] Color _gizmoColor = new Color(0.15f, 0.55f, 1f, 0.9f);
        [SerializeField] float _gizmoRadius = 1.5f;

        public bool HasTarget => _active && isActiveAndEnabled;
        public Vector3 WorldPosition => transform.position;
        public string Label => _label;

        public void Show(Vector3 worldPosition, string label = null)
        {
            transform.position = worldPosition;
            if (!string.IsNullOrEmpty(label))
                _label = label;
            _active = true;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            _active = false;
        }

        void OnDrawGizmos()
        {
            if (!_active)
                return;
            Gizmos.color = _gizmoColor;
            Gizmos.DrawWireSphere(transform.position, _gizmoRadius);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 3f);
        }
    }
}
