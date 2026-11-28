using AutoSim.Core.Haptics;
using AutoSim.Core.Localization;
using AutoSim.Core.Save;
using AutoSim.Core.Tutorial;

namespace AutoSim.Core.Services
{
    /// <summary>
    /// Thin service locator for long-lived, scene-independent services.
    /// Populate during Boot; clear on domain unload / Editor play-mode exit.
    /// </summary>
    public static class GameServices
    {
        public static ISaveService Save { get; private set; }
        public static ISceneFlowService SceneFlow { get; private set; }
        public static IPauseService Pause { get; private set; }
        public static ITimeOfDayService TimeOfDay { get; private set; }
        public static IRadioService Radio { get; private set; }
        public static IHapticsPlayer Haptics { get; private set; }
        public static ILocalizationService Localization { get; private set; }
        public static IWeatherReadout Weather { get; private set; }
        public static IGarageQuery Garage { get; private set; }
        public static ITutorialService Tutorial { get; private set; }
        public static IRewardGrants Rewards { get; private set; }

        public static void RegisterSave(ISaveService saveService) => Save = saveService;
        public static void RegisterSceneFlow(ISceneFlowService sceneFlow) => SceneFlow = sceneFlow;
        public static void RegisterPause(IPauseService pause) => Pause = pause;
        public static void RegisterTimeOfDay(ITimeOfDayService timeOfDay) => TimeOfDay = timeOfDay;
        public static void RegisterRadio(IRadioService radio) => Radio = radio;
        public static void RegisterHaptics(IHapticsPlayer haptics) => Haptics = haptics;
        public static void RegisterLocalization(ILocalizationService localization) => Localization = localization;
        public static void RegisterWeather(IWeatherReadout weather) => Weather = weather;
        public static void RegisterGarage(IGarageQuery garage) => Garage = garage;
        public static void RegisterTutorial(ITutorialService tutorial) => Tutorial = tutorial;
        public static void RegisterRewards(IRewardGrants rewards) => Rewards = rewards;

        public static void Clear()
        {
            Save = null;
            SceneFlow = null;
            Pause = null;
            TimeOfDay = null;
            Radio = null;
            Haptics = null;
            Localization = null;
            Weather = null;
            Garage = null;
            Tutorial = null;
            Rewards = null;
        }

        public static bool TryGetSave(out ISaveService save)
        {
            save = Save;
            return save != null;
        }

        public static bool TryGetSceneFlow(out ISceneFlowService sceneFlow)
        {
            sceneFlow = SceneFlow;
            return sceneFlow != null;
        }

        public static bool TryGetPause(out IPauseService pause)
        {
            pause = Pause;
            return pause != null;
        }

        public static bool TryGetTimeOfDay(out ITimeOfDayService timeOfDay)
        {
            timeOfDay = TimeOfDay;
            return timeOfDay != null;
        }
    }
}
