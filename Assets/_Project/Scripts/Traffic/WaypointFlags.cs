using System;

namespace AutoSim.Traffic
{
    [Flags]
    public enum WaypointFlags
    {
        None = 0,
        BusStop = 1 << 0,
        StopLine = 1 << 1,
        SpawnAllowed = 1 << 2
    }
}
