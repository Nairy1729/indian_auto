using AutoSim.Core.Navigation;
using UnityEngine;

namespace AutoSim.Missions
{
    /// <summary>
    /// Holds the current navigation target for HUD/minimap arrow (M9).
    /// Assign a DestinationMarker or any INavigationArrowTarget provider.
    /// </summary>
    public sealed class NavigationArrowHook : MonoBehaviour, INavigationArrowTarget
    {
        [SerializeField] DestinationMarker _marker;

        INavigationArrowTarget _overrideTarget;

        public bool HasTarget
        {
            get
            {
                if (_overrideTarget != null)
                    return _overrideTarget.HasTarget;
                return _marker != null && _marker.HasTarget;
            }
        }

        public Vector3 WorldPosition
        {
            get
            {
                if (_overrideTarget != null && _overrideTarget.HasTarget)
                    return _overrideTarget.WorldPosition;
                return _marker != null ? _marker.WorldPosition : transform.position;
            }
        }

        public string Label
        {
            get
            {
                if (_overrideTarget != null && _overrideTarget.HasTarget)
                    return _overrideTarget.Label;
                return _marker != null ? _marker.Label : string.Empty;
            }
        }

        public DestinationMarker Marker => _marker;

        public void Configure(DestinationMarker marker) => _marker = marker;

        public void SetOverride(INavigationArrowTarget target) => _overrideTarget = target;

        public void ClearOverride() => _overrideTarget = null;

        public void PointTo(Vector3 worldPosition, string label)
        {
            if (_marker == null)
            {
                var go = new GameObject("DestinationMarker");
                go.transform.SetParent(transform, false);
                _marker = go.AddComponent<DestinationMarker>();
            }

            _marker.Show(worldPosition, label);
        }

        public void Clear()
        {
            _overrideTarget = null;
            if (_marker != null)
                _marker.Hide();
        }

        /// <summary>Direction from <paramref name="from"/> to current target on XZ; zero if none.</summary>
        public Vector3 GetFlatDirectionFrom(Vector3 from)
        {
            if (!HasTarget)
                return Vector3.zero;
            Vector3 delta = WorldPosition - from;
            delta.y = 0f;
            return delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector3.zero;
        }

        public float GetFlatDistanceFrom(Vector3 from)
        {
            if (!HasTarget)
                return 0f;
            Vector3 a = from;
            Vector3 b = WorldPosition;
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }
}
