using System.IO;
using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor
{
    internal static class AutoSimEditorPaths
    {
        public const string Root = "Assets/_Project";
        public const string DataVehicles = Root + "/Data/Vehicles";
        public const string DataEvents = Root + "/Data/Events";
        public const string PrefabVehicles = Root + "/Prefabs/Vehicles";
        public const string PrefabUi = Root + "/Prefabs/UI";
        public const string PrefabCore = Root + "/Prefabs/Core";
        public const string PrefabWorld = Root + "/Prefabs/World";
        public const string PrefabTraffic = Root + "/Prefabs/Traffic";
        public const string SceneTest = Root + "/Scenes/Test";
        public const string SceneGameplay = Root + "/Scenes/Gameplay";
        public const string SceneBoot = Root + "/Scenes/Boot.unity";
        public const string SceneMainMenu = Root + "/Scenes/MainMenu.unity";
        public const string SceneGarage = Root + "/Scenes/Garage.unity";
        public const string ProjectConfigAsset = Root + "/Settings/SO_ProjectConfig.asset";
        public const string BuildProfilesFolder = "Assets/Settings/Build Profiles";
        public const string AndroidDevBuildProfile = BuildProfilesFolder + "/Android-Dev.asset";
        public const string AndroidReleaseBuildProfile = BuildProfilesFolder + "/Android-Release.asset";
        public const string DataTraffic = Root + "/Data/Traffic";
        public const string DayEndedEventAsset = DataEvents + "/EVT_Mission_DayEnded.asset";
        public const string AtPumpEventAsset = DataEvents + "/EVT_Economy_AtFuelPump.asset";
        public const string CrossingSignalAsset = DataEvents + "/SO_Crossing_SignalState.asset";
        public const string ArtEnvBuildings = Root + "/Art/Environment/Buildings";
        public const string ArtEnvRoads = Root + "/Art/Environment/Roads";

        public const string Town01Scene = SceneGameplay + "/Town01_Main.unity";
        public const string Town01WaypointNetwork = DataTraffic + "/SO_Traffic_Town01_Waypoints.asset";
        public const string WaypointNetworkAsset = DataTraffic + "/SO_Traffic_WaypointNetwork.asset";
        public const string TrafficHornEventAsset = DataEvents + "/EVT_Traffic_Horn.asset";
        public const string TrafficAgentPrefab = PrefabTraffic + "/PFB_Traffic_Agent.prefab";
        public const string LodTemplatePrefab = PrefabWorld + "/PFB_World_LodTemplate.prefab";

        public const string VehicleSpecAsset = DataVehicles + "/SO_Vehicle_PlaceholderAuto.asset";
        public const string HornEventAsset = DataEvents + "/EVT_Vehicle_Horn.asset";
        public const string TipOverEventAsset = DataEvents + "/EVT_Vehicle_TipOver.asset";
        public const string DamageEventAsset = DataEvents + "/EVT_Vehicle_Damage.asset";
        public const string PassengerHailEventAsset = DataEvents + "/EVT_Pedestrian_PassengerHail.asset";
        public const string RideOfferedEventAsset = DataEvents + "/EVT_Mission_RideOffered.asset";
        public const string RideStateChangedEventAsset = DataEvents + "/EVT_Mission_RideStateChanged.asset";
        public const string FarePaidEventAsset = DataEvents + "/EVT_Mission_FarePaid.asset";
        public const string RideCompletedEventAsset = DataEvents + "/EVT_Mission_RideCompleted.asset";
        public const string WalletChangedEventAsset = DataEvents + "/EVT_Economy_WalletChanged.asset";
        public const string FuelChangedEventAsset = DataEvents + "/EVT_Economy_FuelChanged.asset";
        public const string DataWorld = Root + "/Data/World";
        public const string WorldSettingsAsset = DataWorld + "/SO_World_Settings.asset";
        public const string WeatherSettingsAsset = DataWorld + "/SO_World_Weather.asset";
        public const string AmbienceLibraryAsset = DataWorld + "/SO_World_Ambience.asset";
        public const string TimeOfDayEventAsset = DataEvents + "/EVT_World_TimeOfDay.asset";
        public const string DayPhaseEventAsset = DataEvents + "/EVT_World_DayPhase.asset";
        public const string WetnessEventAsset = DataEvents + "/EVT_World_Wetness.asset";
        public const string PotholeDamageEventAsset = DataEvents + "/EVT_World_PotholeDamage.asset";
        public const string HapticEventAsset = DataEvents + "/EVT_World_Haptic.asset";
        public const string HornPulseEventAsset = DataEvents + "/EVT_Vehicle_HornPulse.asset";
        public const string RatingChangedEventAsset = DataEvents + "/EVT_Economy_RatingChanged.asset";
        public const string BlocksRearViewEventAsset = DataEvents + "/EVT_Passenger_BlocksRearView.asset";
        public const string DataPassengers = Root + "/Data/Passengers";
        public const string PersonalityCatalogAsset = DataPassengers + "/SO_Passenger_Catalog.asset";
        public const string DataRadio = Root + "/Data/Radio";
        public const string RadioStockAsset = DataRadio + "/SO_Radio_TownFM.asset";
        public const string RadioUserAsset = DataRadio + "/SO_Radio_MyMusic.asset";
        public const string FestivalDiwaliAsset = DataWorld + "/SO_Festival_Diwali.asset";
        public const string DogPrefab = Root + "/Prefabs/Pedestrians/PFB_Pedestrian_StrayDog.prefab";
        public const string HawkerPrefab = Root + "/Prefabs/Pedestrians/PFB_Pedestrian_HawkerCart.prefab";
        public const string PedestrianPrefab = Root + "/Prefabs/Pedestrians/PFB_Pedestrian_Placeholder.prefab";
        public const string HoodActiveEventAsset = DataEvents + "/EVT_Camera_HoodActive.asset";
        public const string DayVolumeProfile = Root + "/Settings/Volumes/VP_Day.asset";
        public const string NightVolumeProfile = Root + "/Settings/Volumes/VP_Night.asset";
        public const string DaySkyMaterial = Root + "/Art/Materials/MAT_Sky_Day.mat";
        public const string NightSkyMaterial = Root + "/Art/Materials/MAT_Sky_Night.mat";
        public const string DefaultFareTableAsset = Root + "/Data/Fares/SO_Fare_Default.asset";
        public const string DefaultDailyTargetAsset = Root + "/Data/Missions/SO_Mission_DailyTarget.asset";
        public const string DataUpgrades = Root + "/Data/Upgrades";
        public const string EconomyConfigAsset = DataUpgrades + "/SO_Economy_Config.asset";
        public const string UpgradeCatalogAsset = DataUpgrades + "/SO_UpgradeCatalog_Default.asset";
        public const string EconomyRootPrefab = PrefabCore + "/PFB_Core_EconomyDirector.prefab";
        public const string EconomyTestScene = SceneTest + "/EconomyTestHarness.unity";
        public const string AutoPrefab = PrefabVehicles + "/PFB_Vehicle_PlaceholderAuto.prefab";
        public const string Auto01Prefab = PrefabVehicles + "/PFB_Vehicle_Auto01.prefab";
        public const string HudPrefab = PrefabUi + "/PFB_UI_DrivingHud.prefab";
        public const string DrivingTestTrackScene = SceneTest + "/DrivingTestTrack.unity";
        public const string Auto01Fbx = Root + "/Art/Vehicles/AutoRickshaw/SM_Auto01.fbx";

        public static string ResolvePlayerAutoPrefabPath()
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(Auto01Prefab) != null)
                return Auto01Prefab;
            return AutoPrefab;
        }

        public static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
                return;

            string[] parts = assetPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        public static void EnsureProjectFolders()
        {
            string[] folders =
            {
                "Assets/_Project",
                "Assets/_Project/Art",
                "Assets/_Project/Art/Characters",
                "Assets/_Project/Art/Environment",
                "Assets/_Project/Art/Environment/Buildings",
                "Assets/_Project/Art/Environment/Props",
                "Assets/_Project/Art/Environment/Roads",
                "Assets/_Project/Art/Environment/Nature",
                "Assets/_Project/Art/Vehicles",
                "Assets/_Project/Art/Vehicles/AutoRickshaw",
                "Assets/_Project/Art/Vehicles/Traffic",
                "Assets/_Project/Art/Materials",
                "Assets/_Project/Art/Textures",
                "Assets/_Project/Art/Shaders",
                "Assets/_Project/Art/UI",
                "Assets/_Project/Audio",
                "Assets/_Project/Audio/Engine",
                "Assets/_Project/Audio/Horns",
                "Assets/_Project/Audio/Ambience",
                "Assets/_Project/Audio/UI",
                "Assets/_Project/Audio/Music",
                "Assets/_Project/Audio/Mixers",
                "Assets/_Project/Data",
                "Assets/_Project/Data/Vehicles",
                "Assets/_Project/Data/Fares",
                "Assets/_Project/Data/Missions",
                "Assets/_Project/Data/Traffic",
                "Assets/_Project/Data/Pedestrians",
                "Assets/_Project/Data/Upgrades",
                "Assets/_Project/Data/Events",
                "Assets/_Project/Prefabs",
                "Assets/_Project/Prefabs/Core",
                "Assets/_Project/Prefabs/Vehicles",
                "Assets/_Project/Prefabs/Traffic",
                "Assets/_Project/Prefabs/Pedestrians",
                "Assets/_Project/Prefabs/World",
                "Assets/_Project/Prefabs/UI",
                "Assets/_Project/Scenes",
                "Assets/_Project/Scenes/Gameplay",
                "Assets/_Project/Scenes/Test",
                "Assets/_Project/Settings",
                "Assets/_Project/Localization",
                "Assets/ThirdParty",
                "Assets/Plugins",
                "Assets/StreamingAssets"
            };

            foreach (string folder in folders)
                EnsureFolder(folder);
        }

        public static T LoadOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            EnsureFolder(Path.GetDirectoryName(path)!.Replace('\\', '/'));
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
