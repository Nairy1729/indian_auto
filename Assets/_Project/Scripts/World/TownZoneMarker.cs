using UnityEngine;

namespace AutoSim.World
{
    /// <summary>
    /// Scene marker for town landmarks. No gameplay logic in M3 — used by grey-box builder and later systems.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TownZoneMarker : MonoBehaviour
    {
        public TownZoneType ZoneType = TownZoneType.Generic;
        public string Label;
        [Min(0.5f)] public float Radius = 5f;

        void OnDrawGizmos()
        {
            Color c = ZoneGizmoColor(ZoneType);
            c.a = 0.35f;
            Gizmos.color = c;
            Gizmos.DrawSphere(transform.position + Vector3.up * 0.5f, Mathf.Min(Radius, 3f));
            Gizmos.color = new Color(c.r, c.g, c.b, 1f);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.5f, Radius);
        }

        static Color ZoneGizmoColor(TownZoneType type)
        {
            switch (type)
            {
                case TownZoneType.BusStand: return new Color(0.2f, 0.6f, 1f);
                case TownZoneType.RailwayStationEntrance: return new Color(0.9f, 0.5f, 0.1f);
                case TownZoneType.MarketStreet: return new Color(1f, 0.85f, 0.2f);
                case TownZoneType.ResidentialLanes: return new Color(0.4f, 0.8f, 0.4f);
                case TownZoneType.HighwayStretch: return new Color(0.5f, 0.5f, 0.55f);
                case TownZoneType.TempleSquare: return new Color(1f, 0.4f, 0.7f);
                case TownZoneType.SignalledJunction: return new Color(1f, 0.2f, 0.2f);
                case TownZoneType.ZebraCrossing: return Color.white;
                case TownZoneType.FuelPump: return new Color(0.2f, 0.9f, 0.5f);
                case TownZoneType.Garage: return new Color(0.6f, 0.4f, 1f);
                case TownZoneType.PlayerSpawn: return new Color(0.1f, 1f, 0.9f);
                default: return Color.gray;
            }
        }
    }
}
