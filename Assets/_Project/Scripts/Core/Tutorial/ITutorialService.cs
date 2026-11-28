namespace AutoSim.Core.Tutorial
{
    public interface ITutorialService
    {
        bool IsActive { get; }
        string TitleKey { get; }
        string BodyKey { get; }
        int StepIndex { get; }
        int StepCount { get; }
        void Skip();
    }
}
