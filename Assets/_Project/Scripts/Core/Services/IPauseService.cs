using System;

namespace AutoSim.Core.Services
{
    public interface IPauseService
    {
        bool IsPaused { get; }
        bool InputBlocked { get; }
        event Action<bool> PauseChanged;

        void Pause();
        void Resume();
        void Toggle();
    }
}
