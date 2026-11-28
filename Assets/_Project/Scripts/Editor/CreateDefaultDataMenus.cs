using AutoSim.Core.Events;
using AutoSim.Economy;
using AutoSim.Missions;
using AutoSim.Traffic;
using AutoSim.Vehicle;
using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor
{
    /// <summary>
    /// Idempotent "Create Default Data" entries for every ScriptableObject data type.
    /// Delegates to domain menus where they already exist.
    /// </summary>
    public static class CreateDefaultDataMenus
    {
        [MenuItem("Tools/AutoSim/Setup/Create Default Data (All)", priority = 5)]
        public static void CreateAllDefaultData()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            CreateVehicleDefaultData();
            MissionSetupMenus.CreateDefaultFareAndDailyAssets();
            EconomySetupMenus.CreateDefaultEconomyData();
            TrafficSetupMenus.CreateDefaultVehicleSpecs();
            CreateWaypointNetworkDefault();
            PedestrianSetupMenus.CreateEventAssets();
            SetupSceneMenus.CreateUiEventChannels();
            CreateCrossingSignalDefault();
            WorldTools.WorldM8SetupMenus.CreateWorldSettings();
            DifferentiationMenus.CreateAllData();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AutoSim] All default SO data ensured (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Vehicle/Create Default Vehicle Spec Data", priority = 50)]
        public static void CreateVehicleDefaultData()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            VehicleSpec spec = AutoSimEditorPaths.LoadOrCreateAsset<VehicleSpec>(AutoSimEditorPaths.VehicleSpecAsset);
            // Only fill if brand-new defaults still look empty-ish.
            if (spec.MassKg < 1f)
                spec.MassKg = 400f;
            spec.TipOverHoldSeconds = 3f;
            EditorUtility.SetDirty(spec);

            AutoSimEditorPaths.LoadOrCreateAsset<VoidEventChannel>(AutoSimEditorPaths.HornEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<VoidEventChannel>(AutoSimEditorPaths.TipOverEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<DamageEventChannel>(AutoSimEditorPaths.DamageEventAsset);
            AssetDatabase.SaveAssets();
            Debug.Log($"[AutoSim] Vehicle default data ensured: {AutoSimEditorPaths.VehicleSpecAsset} (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Traffic/Create Default Waypoint Network Data", priority = 55)]
        public static void CreateWaypointNetworkDefault()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.LoadOrCreateAsset<WaypointNetwork>(AutoSimEditorPaths.WaypointNetworkAsset);
            AssetDatabase.SaveAssets();
            Debug.Log($"[AutoSim] WaypointNetwork default ensured (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Pedestrians/Create Default Crossing Signal Data", priority = 55)]
        public static void CreateCrossingSignalDefault()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.LoadOrCreateAsset<CrossingSignalState>(AutoSimEditorPaths.CrossingSignalAsset);
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] CrossingSignalState default ensured (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Missions/Create Default DayEnded Event", priority = 205)]
        public static void CreateDayEndedEvent()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.LoadOrCreateAsset<DayEndedEventChannel>(AutoSimEditorPaths.DayEndedEventAsset);
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] DayEnded event channel ensured (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Economy/Create Default At-Pump Event", priority = 25)]
        public static void CreateAtPumpEvent()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.LoadOrCreateAsset<BoolEventChannel>(AutoSimEditorPaths.AtPumpEventAsset);
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] AtFuelPump bool event ensured (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Debug/Log Service Locator State", priority = 900)]
        public static void LogServices()
        {
            Debug.Log(
                $"[AutoSim] GameServices Save={(AutoSim.Core.Services.GameServices.Save != null)} " +
                $"SceneFlow={(AutoSim.Core.Services.GameServices.SceneFlow != null)} " +
                $"Pause={(AutoSim.Core.Services.GameServices.Pause != null)}");
        }
    }
}
