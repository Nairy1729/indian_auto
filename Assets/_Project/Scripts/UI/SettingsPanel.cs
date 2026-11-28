using AutoSim.Core.Save;
using AutoSim.Core.Services;
using AutoSim.Input;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>
    /// Graphics / FPS / controls / volumes / camera default — persisted via SaveService.
    /// CameraRig reads CameraDefault from save on Start (no UI→Camera asmdep).
    /// </summary>
    public sealed class SettingsPanel : MonoBehaviour
    {
        [SerializeField] GameObject _root;
        [SerializeField] Text _statusText;
        [SerializeField] TouchVehicleInput _touchInput;
        [SerializeField] AudioSource _musicSource;
        [SerializeField] AudioSource _sfxSource;
        [SerializeField] ControlLayoutEditor _controls;

        PlayerSettingsData _draft = new PlayerSettingsData();

        void Awake()
        {
            if (_root != null)
                _root.SetActive(false);
        }

        public void Show()
        {
            LoadFromSave();
            if (_root != null)
                _root.SetActive(true);
            else
                gameObject.SetActive(true);
            RefreshStatus();
        }

        public void Hide()
        {
            if (_root != null)
                _root.SetActive(false);
        }

        public void OnClickQualityLow() => SetQuality(0);
        public void OnClickQualityMed() => SetQuality(1);
        public void OnClickQualityHigh() => SetQuality(2);

        public void OnClickFps30() => SetFps(30);
        public void OnClickFps60() => SetFps(60);

        public void OnClickSchemeButtons() => SetScheme(ControlScheme.Buttons);
        public void OnClickSchemeWheel() => SetScheme(ControlScheme.Wheel);
        public void OnClickSchemeTilt() => SetScheme(ControlScheme.Tilt);

        public void OnSteeringSensitivityChanged(float value)
        {
            _draft.SteeringSensitivity = Mathf.Clamp(value, 0.25f, 2f);
            ApplyLive();
            Persist();
        }

        public void OnMusicVolumeChanged(float value)
        {
            _draft.MusicVolume = Mathf.Clamp01(value);
            if (_musicSource != null)
                _musicSource.volume = _draft.MusicVolume;
            Persist();
        }

        public void OnSfxVolumeChanged(float value)
        {
            _draft.SfxVolume = Mathf.Clamp01(value);
            if (_sfxSource != null)
                _sfxSource.volume = _draft.SfxVolume;
            Persist();
        }

        public void OnClickControls() => _controls?.Show();

        public void OnClickLocaleEnglish() => GameServices.Localization?.SetLocale(AutoSim.Core.Localization.LocaleId.En);

        public void OnClickLocaleHindi() => GameServices.Localization?.SetLocale(AutoSim.Core.Localization.LocaleId.Hi);

        public void OnClickToggleHaptics()
        {
            _draft.HapticsEnabled = !_draft.HapticsEnabled;
            if (GameServices.Haptics != null)
                GameServices.Haptics.Enabled = _draft.HapticsEnabled;
            Persist();
            RefreshStatus();
        }

        public void OnClickCameraChase() => SetCameraDefault(0);
        public void OnClickCameraHood() => SetCameraDefault(1);
        public void OnClickCameraOrbit() => SetCameraDefault(2);

        public void OnClickClose() => Hide();

        public void OnClickPrivacy()
        {
            ConsentScreen screen = FindFirstObjectByType<ConsentScreen>();
            if (screen == null)
            {
                var go = new GameObject("ConsentScreen");
                screen = go.AddComponent<ConsentScreen>();
            }
            screen.Show(true);
        }

        void SetQuality(int level)
        {
            _draft.GraphicsQuality = level;
            _draft.QualityOverridden = true;
            _draft.DeviceTierApplied = true;
            int q = Mathf.Clamp(level, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            if (QualitySettings.names.Length > 0)
                QualitySettings.SetQualityLevel(q, applyExpensiveChanges: true);
            Persist();
            RefreshStatus();
        }

        void SetFps(int fps)
        {
            _draft.TargetFps = fps == 30 ? 30 : 60;
            Application.targetFrameRate = _draft.TargetFps;
            QualitySettings.vSyncCount = 0;
            Persist();
            RefreshStatus();
        }

        void SetScheme(ControlScheme scheme)
        {
            _draft.ControlScheme = (int)scheme;
            ApplyLive();
            Persist();
            RefreshStatus();
        }

        void SetCameraDefault(int mode)
        {
            _draft.CameraDefault = Mathf.Clamp(mode, 0, 2);
            Persist();
            RefreshStatus();
        }

        void LoadFromSave()
        {
            if (GameServices.TryGetSave(out ISaveService save) && save.Data.Settings != null)
                _draft = save.Data.Settings.Clone();

            ApplyLive();
        }

        void ApplyLive()
        {
            if (_touchInput == null)
                _touchInput = FindFirstObjectByType<TouchVehicleInput>();
            _touchInput?.ApplySettings(_draft);

            if (_musicSource != null)
                _musicSource.volume = _draft.MusicVolume;
            if (_sfxSource != null)
                _sfxSource.volume = _draft.SfxVolume;
        }

        void Persist()
        {
            if (!GameServices.TryGetSave(out ISaveService save))
                return;
            save.Data.Settings = _draft;
            save.Save();
        }

        void RefreshStatus()
        {
            if (_statusText == null)
                return;
            string q = _draft.GraphicsQuality switch { 0 => "Low", 2 => "High", _ => "Med" };
            string scheme = ((ControlScheme)_draft.ControlScheme).ToString();
            _statusText.text =
                $"Quality {q} | {_draft.TargetFps} FPS | {scheme} | Steer {_draft.SteeringSensitivity:0.00} | " +
                $"Mus {_draft.MusicVolume:0.0} SFX {_draft.SfxVolume:0.0} | Cam {_draft.CameraDefault} | " +
                $"Haptics {(_draft.HapticsEnabled ? "On" : "Off")} | Tier {_draft.DetectedDeviceTier} | " +
                $"Ads {(_draft.RemoveAds ? "Removed" : "On")}";
        }
    }
}
