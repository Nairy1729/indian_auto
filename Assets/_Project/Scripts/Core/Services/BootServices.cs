using AutoSim.Core.Logging;

using AutoSim.Core.Save;

using UnityEngine;



namespace AutoSim.Core.Services

{

    /// <summary>

    /// Place once in Boot / Gameplay root. Registers SaveService (and Pause/SceneFlow if present) and loads save.

    /// Prefer <see cref="GameBootstrap"/> for full boot flow; this remains for harness scenes.

    /// </summary>

    public sealed class BootServices : MonoBehaviour

    {

        [SerializeField] int _startingCurrency = 500;

        [SerializeField] float _startingFuelLitres = 12f;

        [SerializeField] int _dailyTargetRupees = 800;

        [SerializeField] bool _dontDestroyOnLoad = true;

        [SerializeField] bool _registerPauseAndSceneFlow = true;



        void Awake()

        {

            if (_dontDestroyOnLoad)

                DontDestroyOnLoad(gameObject);



            if (GameServices.Save == null)

            {

                var save = new SaveService();

                save.LoadOrCreate(GameSaveData.CreateDefault(_startingCurrency, _startingFuelLitres, _dailyTargetRupees));

                GameServices.RegisterSave(save);

                Log.Info("Boot", "GameServices.Save registered.");

            }



            if (_registerPauseAndSceneFlow)

            {

                if (GameServices.SceneFlow == null)

                {

                    var flow = GetComponent<SceneFlowService>() ?? gameObject.AddComponent<SceneFlowService>();

                    GameServices.RegisterSceneFlow(flow);

                }



                if (GameServices.Pause == null)

                {

                    var pause = GetComponent<PauseService>() ?? gameObject.AddComponent<PauseService>();

                    GameServices.RegisterPause(pause);

                }

            }

        }



        void OnApplicationPause(bool pauseStatus)

        {

            if (pauseStatus && GameServices.Save != null)

            {

                GameServices.Save.Save();

                Log.Info("Save", "Autosave on application pause.");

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

    }

}

