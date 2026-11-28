namespace AutoSim.Core.Services
{
    public interface IRadioService
    {
        string CurrentStationName { get; }
        bool IsPlaying { get; }
        void Next();
        void Previous();
        void ToggleOff();
        void Duck(float seconds);
    }
}
