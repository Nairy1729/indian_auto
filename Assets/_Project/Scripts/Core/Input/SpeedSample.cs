namespace AutoSim.Core.Input
{
    /// <summary>Latest player speed in km/h. Vehicle writes; Input reads for steering assist.</summary>
    public static class SpeedSample
    {
        public static float Kmh { get; set; }
    }
}
