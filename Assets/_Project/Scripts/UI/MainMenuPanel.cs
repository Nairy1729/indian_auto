using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.UI
{
    public sealed class MainMenuPanel : MonoBehaviour
    {
        [SerializeField] SettingsPanel _settings;
        [SerializeField] EndOfDaySummaryPanel _dailySummary;
        [SerializeField] CreditsScreen _credits;
        [SerializeField] ControlLayoutEditor _controls;

        public void OnClickPlay()
        {
            if (GameServices.TryGetSceneFlow(out ISceneFlowService flow))
                flow.GoToGameplay();
        }

        public void OnClickGarage()
        {
            if (GameServices.TryGetSceneFlow(out ISceneFlowService flow))
                flow.GoToGarage();
        }

        public void OnClickSettings()
        {
            if (_settings == null)
                _settings = FindFirstObjectByType<SettingsPanel>();
            _settings?.Show();
        }

        public void OnClickDailySummary()
        {
            if (_dailySummary != null)
                _dailySummary.ShowSaved();
        }

        public void OnClickCredits() => _credits?.Show();

        public void OnClickControls() => _controls?.Show();

        public void OnClickQuit()
        {
            GameServices.Save?.Save();
            Application.Quit();
        }

#if AUTOSIM_LOGS
        public void OnClickDrivingTest()
        {
            if (GameServices.TryGetSceneFlow(out ISceneFlowService flow))
                flow.GoToDrivingTestTrack();
        }
#endif
    }
}
