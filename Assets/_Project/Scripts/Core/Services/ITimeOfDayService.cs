using AutoSim.Core.World;

namespace AutoSim.Core.Services
{
    public interface ITimeOfDayService
    {
        float Hour { get; }
        DayPhase Phase { get; }
        float NormalizedDay { get; }
    }
}
