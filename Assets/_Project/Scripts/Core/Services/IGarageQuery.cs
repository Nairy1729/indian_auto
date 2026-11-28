namespace AutoSim.Core.Services
{
    public struct GarageListing
    {
        public string Id;
        public string DisplayName;
        public int Cost;
        public bool Owned;
        public bool Locked;
    }

    /// <summary>Read-only garage facts. Buy, repair, and refuel go through event channels.</summary>
    public interface IGarageQuery
    {
        float Balance { get; }
        float FuelLitres { get; }
        float Damage01 { get; }
        int RepairCost { get; }
        int ListingCount { get; }
        bool TryGetListing(int index, out GarageListing listing);
    }
}
