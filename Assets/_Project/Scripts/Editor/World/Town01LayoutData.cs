using AutoSim.World;
using UnityEngine;

namespace AutoSim.Editor.WorldTools
{
    /// <summary>
    /// Hard-coded grey-box coordinates mirroring docs/TOWN01_LAYOUT.md.
    /// Expand the markdown; refine these values when the human updates the layout.
    /// Units: metres. Origin ≈ town centre. Y = ground.
    /// </summary>
    internal static class Town01LayoutData
    {
        public const float BlockSize = 40f;
        public const float RoadWidth = 8f;
        public const float LaneWidth = 3.5f;
        public const int LaneCount = 2;

        /// <summary>Outer ring road centreline (closed), clockwise from SW.</summary>
        public static readonly Vector3[] RingRoadControls =
        {
            new Vector3(-80f, 0f, -80f),
            new Vector3(0f, 0f, -90f),
            new Vector3(80f, 0f, -80f),
            new Vector3(90f, 0f, 0f),
            new Vector3(80f, 0f, 80f),
            new Vector3(0f, 0f, 90f),
            new Vector3(-80f, 0f, 80f),
            new Vector3(-90f, 0f, 0f)
        };

        /// <summary>North–south arterial through market.</summary>
        public static readonly Vector3[] MarketStreetControls =
        {
            new Vector3(0f, 0f, -70f),
            new Vector3(0f, 0f, -20f),
            new Vector3(0f, 0f, 20f),
            new Vector3(0f, 0f, 70f)
        };

        /// <summary>East–west highway stretch (east side).</summary>
        public static readonly Vector3[] HighwayControls =
        {
            new Vector3(40f, 0f, -10f),
            new Vector3(70f, 0f, -5f),
            new Vector3(110f, 0f, 0f),
            new Vector3(150f, 0f, 0f)
        };

        /// <summary>Residential lane spur (west).</summary>
        public static readonly Vector3[] ResidentialControls =
        {
            new Vector3(-40f, 0f, 20f),
            new Vector3(-55f, 0f, 20f),
            new Vector3(-70f, 0f, 35f),
            new Vector3(-70f, 0f, 55f)
        };

        public struct ZoneSpec
        {
            public TownZoneType Type;
            public string Label;
            public Vector3 Position;
            public float Radius;
            public Vector3 MarkerScale;
        }

        public static readonly ZoneSpec[] Zones =
        {
            new ZoneSpec
            {
                Type = TownZoneType.PlayerSpawn, Label = "PlayerSpawn",
                Position = new Vector3(5f, 0f, -60f), Radius = 3f,
                MarkerScale = new Vector3(2f, 0.2f, 2f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.BusStand, Label = "BusStand",
                Position = new Vector3(-50f, 0f, -50f), Radius = 12f,
                MarkerScale = new Vector3(18f, 0.15f, 10f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.RailwayStationEntrance, Label = "RailwayStationEntrance",
                Position = new Vector3(55f, 0f, 55f), Radius = 14f,
                MarkerScale = new Vector3(20f, 0.15f, 12f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.MarketStreet, Label = "MarketStreet",
                Position = new Vector3(0f, 0f, 0f), Radius = 25f,
                MarkerScale = new Vector3(12f, 0.1f, 50f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.ResidentialLanes, Label = "ResidentialLanes",
                Position = new Vector3(-60f, 0f, 40f), Radius = 20f,
                MarkerScale = new Vector3(30f, 0.1f, 30f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.HighwayStretch, Label = "HighwayStretch",
                Position = new Vector3(110f, 0f, 0f), Radius = 30f,
                MarkerScale = new Vector3(80f, 0.1f, 14f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.TempleSquare, Label = "TempleSquare",
                Position = new Vector3(-30f, 0f, 55f), Radius = 16f,
                MarkerScale = new Vector3(22f, 0.12f, 22f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.SignalledJunction, Label = "Junction_Market_Ring_S",
                Position = new Vector3(0f, 0f, -80f), Radius = 8f,
                MarkerScale = new Vector3(14f, 0.2f, 14f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.SignalledJunction, Label = "Junction_Market_Ring_N",
                Position = new Vector3(0f, 0f, 80f), Radius = 8f,
                MarkerScale = new Vector3(14f, 0.2f, 14f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.ZebraCrossing, Label = "Zebra_01_MarketS",
                Position = new Vector3(0f, 0.02f, -40f), Radius = 4f,
                MarkerScale = new Vector3(8f, 0.05f, 3f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.ZebraCrossing, Label = "Zebra_02_MarketN",
                Position = new Vector3(0f, 0.02f, 40f), Radius = 4f,
                MarkerScale = new Vector3(8f, 0.05f, 3f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.ZebraCrossing, Label = "Zebra_03_Temple",
                Position = new Vector3(-30f, 0.02f, 70f), Radius = 4f,
                MarkerScale = new Vector3(8f, 0.05f, 3f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.ZebraCrossing, Label = "Zebra_04_Station",
                Position = new Vector3(50f, 0.02f, 50f), Radius = 4f,
                MarkerScale = new Vector3(3f, 0.05f, 8f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.FuelPump, Label = "FuelPump",
                Position = new Vector3(70f, 0f, -40f), Radius = 6f,
                MarkerScale = new Vector3(8f, 0.15f, 8f)
            },
            new ZoneSpec
            {
                Type = TownZoneType.Garage, Label = "Garage",
                Position = new Vector3(-70f, 0f, -20f), Radius = 8f,
                MarkerScale = new Vector3(12f, 0.15f, 10f)
            }
        };

        /// <summary>Simple building footprint boxes (position xz, size xyz, yaw deg).</summary>
        public struct BuildingFootprint
        {
            public string Name;
            public Vector3 Position;
            public Vector3 Size;
            public float YawDeg;
        }

        public static readonly BuildingFootprint[] BuildingBlocks =
        {
            new BuildingFootprint { Name = "Bldg_Market_A", Position = new Vector3(-10f, 3f, -10f), Size = new Vector3(8f, 6f, 12f), YawDeg = 0f },
            new BuildingFootprint { Name = "Bldg_Market_B", Position = new Vector3(10f, 2.5f, 8f), Size = new Vector3(8f, 5f, 10f), YawDeg = 0f },
            new BuildingFootprint { Name = "Bldg_Market_C", Position = new Vector3(-12f, 4f, 15f), Size = new Vector3(6f, 8f, 8f), YawDeg = 90f },
            new BuildingFootprint { Name = "Bldg_BusStand_Shed", Position = new Vector3(-50f, 2f, -50f), Size = new Vector3(16f, 4f, 6f), YawDeg = 45f },
            new BuildingFootprint { Name = "Bldg_Station", Position = new Vector3(60f, 4f, 60f), Size = new Vector3(24f, 8f, 14f), YawDeg = -30f },
            new BuildingFootprint { Name = "Bldg_Temple", Position = new Vector3(-30f, 3.5f, 55f), Size = new Vector3(10f, 7f, 10f), YawDeg = 0f },
            new BuildingFootprint { Name = "Bldg_Res_01", Position = new Vector3(-55f, 2.5f, 30f), Size = new Vector3(6f, 5f, 6f), YawDeg = 0f },
            new BuildingFootprint { Name = "Bldg_Res_02", Position = new Vector3(-65f, 2f, 45f), Size = new Vector3(6f, 4f, 8f), YawDeg = 90f },
            new BuildingFootprint { Name = "Bldg_Res_03", Position = new Vector3(-50f, 3f, 50f), Size = new Vector3(7f, 6f, 5f), YawDeg = 0f },
            new BuildingFootprint { Name = "Bldg_Fuel", Position = new Vector3(70f, 1.5f, -40f), Size = new Vector3(4f, 3f, 4f), YawDeg = 0f },
            new BuildingFootprint { Name = "Bldg_Garage", Position = new Vector3(-70f, 2.5f, -20f), Size = new Vector3(10f, 5f, 8f), YawDeg = 0f },
            new BuildingFootprint { Name = "Bldg_Highway_Shop", Position = new Vector3(100f, 2f, -12f), Size = new Vector3(8f, 4f, 5f), YawDeg = 0f }
        };
    }
}
