using AutoSim.Core.Logging;
using AutoSim.Core.Performance;
using AutoSim.Core.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AutoSim.Core.Services
{
    /// <summary>
    /// Boot scene entry: registers Save / SceneFlow / Pause, then loads MainMenu additively.
    /// MonetisationBootstrap is added to this same object by Tools/AutoSim/Release.
    /// It lives in AutoSim.Monetisation so this assembly does not reference it.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] int _startingCurrency = 500;
        [SerializeField] float _startingFuelLitres = 12f;
        [SerializeField] int _dailyTargetRupees = 800;
        [SerializeField] bool _loadMainMenuAdditive = true;
        [SerializeField] string _mainMenuScene = SceneFlowService.MainMenuScene;
        [SerializeField] bool _dontDestroyOnLoad = true;

        SceneFlowService _sceneFlow;
        PauseService _pause;

        void Awake()
        {
            if (_dontDestroyOnLoad)
                DontDestroyOnLoad(gameObject);

            EnsureSave();
            EnsureSceneFlow();
            EnsurePause();
            ApplyPersistedSettings();

            Log.Info("Boot", "GameBootstrap ready.");
        }

        void Start()
        {
            if (!_loadMainMenuAdditive)
                return;

            Scene menu = SceneManager.GetSceneByName(_mainMenuScene);
            if (menu.IsValid() && menu.isLoaded)
                return;

            _sceneFlow.LoadAdditive(_mainMenuScene);
        }

        void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && GameServices.Save != null)
            {
                GameServices.Save.Save();
                Log.Info("Save", "Autosave on application pause (bootstrap).");
            }
        }

        void OnApplicationQuit()
        {
            GameServices.Save?.Save();
        }

        void OnDestroy()
        {
            if (!Application.isPlaying)
                GameServices.Clear();
        }

        void EnsureSave()
        {
            if (GameServices.Save != null)
                return;

            var save = new SaveService();
            save.LoadOrCreate(GameSaveData.CreateDefault(_startingCurrency, _startingFuelLitres, _dailyTargetRupees));
            GameServices.RegisterSave(save);
        }

        void EnsureSceneFlow()
        {
            _sceneFlow = GetComponent<SceneFlowService>() ?? gameObject.AddComponent<SceneFlowService>();
            _sceneFlow.Configure(_mainMenuScene, SceneFlowService.GarageScene, SceneFlowService.GameplayScene);
            GameServices.RegisterSceneFlow(_sceneFlow);
        }

        void EnsurePause()
        {
            _pause = GetComponent<PauseService>() ?? gameObject.AddComponent<PauseService>();
            GameServices.RegisterPause(_pause);
        }

        static void ApplyPersistedSettings()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;

            PlayerSettingsData s = save.Data.Settings;
            DeviceTierDetector.ApplyIfNeeded();
            int fps = s.TargetFps == 30 ? 30 : 60;
            Application.targetFrameRate = fps;
            QualitySettings.vSyncCount = 0;

            int q = Mathf.Clamp(s.GraphicsQuality, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            if (QualitySettings.names.Length > 0)
                QualitySettings.SetQualityLevel(q, applyExpensiveChanges: true);
        }
    }
}
