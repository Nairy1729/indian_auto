namespace AutoSim.Core.Services
{
    /// <summary>Read-only weather for HUD. World registers the implementation.</summary>
    public interface IWeatherReadout
    {
        string ConditionKey { get; }
        float Wetness01 { get; }
    }
}
