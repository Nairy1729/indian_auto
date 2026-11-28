namespace AutoSim.Core.Events
{
    /// <summary>Mirror of mission states for cross-domain events (avoids Missions → UI compile deps on concrete types).</summary>
    public enum RideMissionStateId
    {
        Offered = 0,
        Accepted = 1,
        EnRouteToPickup = 2,
        Boarding = 3,
        EnRouteToDrop = 4,
        Completed = 5,
        Failed = 6
    }
}
