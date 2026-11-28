using System;
using System.Collections;
using AutoSim.Core.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AutoSim.Core.Services
{
    /// <summary>
    /// Async scene loads with progress. Register on <see cref="GameServices"/> from Boot.
    /// </summary>
    public sealed class SceneFlowService : MonoBehaviour, ISceneFlowService
    {
        public const string BootScene = "Boot";
        public const string MainMenuScene = "MainMenu";
        public const string GarageScene = "Garage";
        public const string GameplayScene = "Town01_Main";
        public const string DrivingTestTrackScene = "DrivingTestTrack";

        [SerializeField] string _mainMenuScene = MainMenuScene;
        [SerializeField] string _garageScene = GarageScene;
        [SerializeField] string _gameplayScene = GameplayScene;
        [SerializeField] string _drivingTestScene = DrivingTestTrackScene;

        Coroutine _loadRoutine;
        float _progress;

        public bool IsLoading => _loadRoutine != null;
        public float Progress => _progress;

        public event Action<float> ProgressChanged;
        public event Action LoadCompleted;

        public void Configure(string mainMenu, string garage, string gameplay, string drivingTest = null)
        {
            if (!string.IsNullOrEmpty(mainMenu)) _mainMenuScene = mainMenu;
            if (!string.IsNullOrEmpty(garage)) _garageScene = garage;
            if (!string.IsNullOrEmpty(gameplay)) _gameplayScene = gameplay;
            if (!string.IsNullOrEmpty(drivingTest)) _drivingTestScene = drivingTest;
        }

        public void LoadSingle(string sceneName) => BeginLoad(sceneName, LoadSceneMode.Single);

        public void LoadAdditive(string sceneName) => BeginLoad(sceneName, LoadSceneMode.Additive);

        public void Unload(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
                return;
            Scene scene = SceneManager.GetSceneByName(sceneName);
            if (scene.IsValid() && scene.isLoaded)
                SceneManager.UnloadSceneAsync(scene);
        }

        public void GoToMainMenu() => LoadSingle(_mainMenuScene);

        public void GoToGarage() => LoadSingle(_garageScene);

        public void GoToGameplay() => LoadSingle(_gameplayScene);

#if AUTOSIM_LOGS
        public void GoToDrivingTestTrack() => LoadSingle(_drivingTestScene);
#endif

        void BeginLoad(string sceneName, LoadSceneMode mode)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Log.Warn("SceneFlow", "Empty scene name.");
                return;
            }

            if (_loadRoutine != null)
                StopCoroutine(_loadRoutine);

            _loadRoutine = StartCoroutine(LoadRoutine(sceneName, mode));
        }

        IEnumerator LoadRoutine(string sceneName, LoadSceneMode mode)
        {
            _progress = 0f;
            ProgressChanged?.Invoke(0f);
            Log.Info("SceneFlow", $"Loading '{sceneName}' ({mode})…");

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, mode);
            if (op == null)
            {
                Log.Error("SceneFlow", $"LoadSceneAsync returned null for '{sceneName}'.");
                _loadRoutine = null;
                yield break;
            }

            op.allowSceneActivation = false;
            while (op.progress < 0.9f)
            {
                _progress = Mathf.Clamp01(op.progress / 0.9f);
                ProgressChanged?.Invoke(_progress);
                yield return null;
            }

            _progress = 1f;
            ProgressChanged?.Invoke(1f);
            op.allowSceneActivation = true;
            while (!op.isDone)
                yield return null;

            _loadRoutine = null;
            LoadCompleted?.Invoke();
            Log.Info("SceneFlow", $"Loaded '{sceneName}'.");
        }
    }
}
