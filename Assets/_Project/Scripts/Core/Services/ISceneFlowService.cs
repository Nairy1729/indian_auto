using System;

namespace AutoSim.Core.Services
{
    public interface ISceneFlowService
    {
        bool IsLoading { get; }
        float Progress { get; }
        event Action<float> ProgressChanged;
        event Action LoadCompleted;

        void LoadSingle(string sceneName);
        void LoadAdditive(string sceneName);
        void Unload(string sceneName);
        void GoToMainMenu();
        void GoToGarage();
        void GoToGameplay();
#if AUTOSIM_LOGS
        void GoToDrivingTestTrack();
#endif
    }
}
