using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>Resume / Restart Day / Settings / Quit to Menu.</summary>
    public sealed class PausePanel : MonoBehaviour
    {
        [SerializeField] GameObject _root;
        [SerializeField] SettingsPanel _settingsPanel;

        void OnEnable()
        {
            if (GameServices.TryGetPause(out IPauseService pause))
                pause.PauseChanged += OnPauseChanged;
            SetVisible(GameServices.Pause != null && GameServices.Pause.IsPaused);
        }

        void OnDisable()
        {
            if (GameServices.TryGetPause(out IPauseService pause))
                pause.PauseChanged -= OnPauseChanged;
        }

        void Update()
        {
            // Escape / Android back as pause toggle when panel exists.
            if (UnityEngine.InputSystem.Keyboard.current != null &&
                UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (GameServices.TryGetPause(out IPauseService pause))
                    pause.Toggle();
            }
        }

        void OnPauseChanged(bool paused) => SetVisible(paused);

        void SetVisible(bool visible)
        {
            if (_root != null)
                _root.SetActive(visible);
        }

        public void OnClickResume()
        {
            GameServices.Pause?.Resume();
        }

        public void OnClickRestartDay()
        {
            GameServices.Pause?.Resume();
            GameServices.Save?.Save();
            if (GameServices.TryGetSceneFlow(out ISceneFlowService flow))
                flow.GoToGameplay();
        }

        public void OnClickSettings()
        {
            if (_settingsPanel != null)
                _settingsPanel.Show();
        }

        public void OnClickQuitToMenu()
        {
            GameServices.Pause?.Resume();
            GameServices.Save?.Save();
            if (GameServices.TryGetSceneFlow(out ISceneFlowService flow))
                flow.GoToMainMenu();
        }
    }
}
