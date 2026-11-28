using AutoSim.Core.Events;
using AutoSim.Core.Services;
using AutoSim.Economy;
using AutoSim.Missions;
using AutoSim.Vehicle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AutoSim.Editor
{
    public static class EconomySetupMenus
    {
        [MenuItem("Tools/AutoSim/Economy/Create Default UpgradeCatalog & Economy Data")]
        public static void CreateDefaultEconomyData()
        {
            AutoSimEditorPaths.EnsureProjectFolders();

            EconomyConfig config = AutoSimEditorPaths.LoadOrCreateAsset<EconomyConfig>(AutoSimEditorPaths.EconomyConfigAsset);
            config.StartingSoftCurrency = 500;
            config.TankCapacityLitres = 12f;
            config.StartingFuelLitres = 12f;
            config.LitresPerKmAtFullThrottle = 0.08f;
            config.RefuelPricePerLitre = 95f;
            config.RepairCostPerDamagePoint = 8;
            config.DailyTargetRupees = 800;
            EditorUtility.SetDirty(config);

            FloatEventChannel walletEvt = AutoSimEditorPaths.LoadOrCreateAsset<FloatEventChannel>(
                AutoSimEditorPaths.WalletChangedEventAsset);
            FloatEventChannel fuelEvt = AutoSimEditorPaths.LoadOrCreateAsset<FloatEventChannel>(
                AutoSimEditorPaths.FuelChangedEventAsset);
            RideCompletedEventChannel rideEvt = AutoSimEditorPaths.LoadOrCreateAsset<RideCompletedEventChannel>(
                AutoSimEditorPaths.RideCompletedEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<BoolEventChannel>(AutoSimEditorPaths.AtPumpEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<DayEndedEventChannel>(AutoSimEditorPaths.DayEndedEventAsset);
            EditorUtility.SetDirty(walletEvt);
            EditorUtility.SetDirty(fuelEvt);
            EditorUtility.SetDirty(rideEvt);

            UpgradeDefinition engine = CreateUpgrade(
                AutoSimEditorPaths.DataUpgrades + "/SO_Upgrade_Engine_Tune1.asset",
                "upgrade_engine_1", "Engine Tune I", UpgradeCategory.Engine, 400,
                motor: 1.12f, top: 1.05f, frontBrake: 1f, rearBrake: 1f, steer: 1f);
            UpgradeDefinition brakes = CreateUpgrade(
                AutoSimEditorPaths.DataUpgrades + "/SO_Upgrade_Brakes_Pads1.asset",
                "upgrade_brakes_1", "Brake Pads I", UpgradeCategory.Brakes, 280,
                motor: 1f, top: 1f, frontBrake: 1.15f, rearBrake: 1.12f, steer: 1f);
            UpgradeDefinition paint = CreateUpgrade(
                AutoSimEditorPaths.DataUpgrades + "/SO_Upgrade_Paint_Yellow.asset",
                "upgrade_paint_yellow", "School Yellow Paint", UpgradeCategory.Paint, 150,
                motor: 1f, top: 1f, frontBrake: 1f, rearBrake: 1f, steer: 1f, cosmetic: "paint_yellow");
            UpgradeDefinition horn = CreateUpgrade(
                AutoSimEditorPaths.DataUpgrades + "/SO_Upgrade_Horn_Musical.asset",
                "upgrade_horn_musical", "Musical Horn", UpgradeCategory.Horn, 120,
                motor: 1f, top: 1f, frontBrake: 1f, rearBrake: 1f, steer: 1f, cosmetic: "horn_musical");
            UpgradeDefinition decals = CreateUpgrade(
                AutoSimEditorPaths.DataUpgrades + "/SO_Upgrade_Decals_Fleet.asset",
                "upgrade_decals_fleet", "Fleet Decals", UpgradeCategory.Decals, 90,
                motor: 1f, top: 1f, frontBrake: 1f, rearBrake: 1f, steer: 1f, cosmetic: "decals_fleet");

            UpgradeCatalog catalog = AutoSimEditorPaths.LoadOrCreateAsset<UpgradeCatalog>(
                AutoSimEditorPaths.UpgradeCatalogAsset);
            catalog.Upgrades = new System.Collections.Generic.List<UpgradeDefinition>
            {
                engine, brakes, paint, horn, decals
            };
            EditorUtility.SetDirty(catalog);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = catalog;
            Debug.Log(
                "[AutoSim] Economy data created (UNVERIFIED).\n" +
                $"Config: {AutoSimEditorPaths.EconomyConfigAsset}\n" +
                $"Catalog: {AutoSimEditorPaths.UpgradeCatalogAsset}\n" +
                "Events: Wallet/Fuel/RideCompleted under Data/Events/");
        }

        [MenuItem("Tools/AutoSim/Economy/Create Economy Director Prefab")]
        public static void CreateEconomyDirectorPrefab()
        {
            CreateDefaultEconomyData();

            var root = new GameObject("PFB_Core_EconomyDirector");
            root.AddComponent<BootServices>();
            var director = root.AddComponent<EconomyDirector>();
            root.AddComponent<Wallet>();
            root.AddComponent<FuelSystem>();
            root.AddComponent<MaintenanceSystem>();
            root.AddComponent<UnlockSystem>();
            root.AddComponent<UpgradeService>();

            EconomyConfig config = AssetDatabase.LoadAssetAtPath<EconomyConfig>(AutoSimEditorPaths.EconomyConfigAsset);
            UpgradeCatalog catalog = AssetDatabase.LoadAssetAtPath<UpgradeCatalog>(AutoSimEditorPaths.UpgradeCatalogAsset);
            FloatEventChannel walletEvt = AssetDatabase.LoadAssetAtPath<FloatEventChannel>(AutoSimEditorPaths.WalletChangedEventAsset);
            FloatEventChannel fuelEvt = AssetDatabase.LoadAssetAtPath<FloatEventChannel>(AutoSimEditorPaths.FuelChangedEventAsset);
            RideCompletedEventChannel rideEvt = AssetDatabase.LoadAssetAtPath<RideCompletedEventChannel>(AutoSimEditorPaths.RideCompletedEventAsset);

            director.Configure(config, catalog, null, walletEvt, fuelEvt, rideEvt);

            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.PrefabCore);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, AutoSimEditorPaths.EconomyRootPrefab);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            Selection.activeObject = prefab;
            Debug.Log($"[AutoSim] Economy director prefab: {AutoSimEditorPaths.EconomyRootPrefab}");
        }

        [MenuItem("Tools/AutoSim/Economy/Build Economy Test Harness Scene")]
        public static void BuildEconomyTestHarness()
        {
            CreateEconomyDirectorPrefab();

            if (AssetDatabase.LoadAssetAtPath<GameObject>(AutoSimEditorPaths.ResolvePlayerAutoPrefabPath()) == null)
                VehicleSetupMenus.CreatePlaceholderAutoPrefab();

            MissionSetupMenus.CreateDefaultFareAndDailyAssets();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.15f, 0f);
            ground.transform.localScale = new Vector3(40f, 0.3f, 40f);
            ground.isStatic = true;

            GameObject autoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                AutoSimEditorPaths.ResolvePlayerAutoPrefabPath());
            GameObject auto = (GameObject)PrefabUtility.InstantiatePrefab(autoPrefab);
            auto.name = "Player_Auto";
            auto.transform.position = new Vector3(0f, 0.6f, 0f);
            try
            {
                auto.tag = "Player";
            }
            catch
            {
                // Tag may not exist in project yet.
            }

            GameObject economyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(AutoSimEditorPaths.EconomyRootPrefab);
            GameObject economy = (GameObject)PrefabUtility.InstantiatePrefab(economyPrefab);
            economy.name = "EconomyRoot";

            var director = economy.GetComponent<EconomyDirector>();
            var vehicle = auto.GetComponent<AutoRickshawController>();
            EconomyConfig config = AssetDatabase.LoadAssetAtPath<EconomyConfig>(AutoSimEditorPaths.EconomyConfigAsset);
            UpgradeCatalog catalog = AssetDatabase.LoadAssetAtPath<UpgradeCatalog>(AutoSimEditorPaths.UpgradeCatalogAsset);
            FloatEventChannel walletEvt = AssetDatabase.LoadAssetAtPath<FloatEventChannel>(AutoSimEditorPaths.WalletChangedEventAsset);
            FloatEventChannel fuelEvt = AssetDatabase.LoadAssetAtPath<FloatEventChannel>(AutoSimEditorPaths.FuelChangedEventAsset);
            RideCompletedEventChannel rideEvt = AssetDatabase.LoadAssetAtPath<RideCompletedEventChannel>(AutoSimEditorPaths.RideCompletedEventAsset);
            director.Configure(config, catalog, vehicle, walletEvt, fuelEvt, rideEvt);

            // Lightweight mission manager for fuel session wiring (full ride loop = Missions scaffold).
            FareTable fare = AssetDatabase.LoadAssetAtPath<FareTable>(AutoSimEditorPaths.DefaultFareTableAsset);
            DailyTarget daily = AssetDatabase.LoadAssetAtPath<DailyTarget>(AutoSimEditorPaths.DefaultDailyTargetAsset);
            FarePaidEventChannel farePaid = AssetDatabase.LoadAssetAtPath<FarePaidEventChannel>(AutoSimEditorPaths.FarePaidEventAsset);
            DamageEventChannel damageEvt = AssetDatabase.LoadAssetAtPath<DamageEventChannel>(AutoSimEditorPaths.DamageEventAsset);

            var missionGo = new GameObject("MissionSystems");
            var tracker = missionGo.AddComponent<DailyTargetTracker>();
            tracker.Configure(daily, farePaid, rideEvt);
            var mission = missionGo.AddComponent<MissionManager>();
            mission.Configure(
                fare,
                daily,
                vehicle,
                null,
                null,
                tracker,
                null,
                null,
                null,
                farePaid,
                rideEvt,
                damageEvt,
                economy.GetComponent<FuelSystem>(),
                auto.GetComponent<VehicleDamage>());

            GameObject pump = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pump.name = "Zone_FuelPump";
            pump.transform.position = new Vector3(8f, 0.5f, 6f);
            pump.transform.localScale = new Vector3(3f, 1f, 3f);
            Object.DestroyImmediate(pump.GetComponent<Collider>());
            var pumpTrig = pump.AddComponent<SphereCollider>();
            pumpTrig.isTrigger = true;
            pumpTrig.radius = 1.2f;
            BoolEventChannel atPump = AutoSimEditorPaths.LoadOrCreateAsset<BoolEventChannel>(AutoSimEditorPaths.AtPumpEventAsset);
            pump.AddComponent<FuelPumpZone>().Configure(director, 999f, refuelOnEnter: false, atPump);

            GameObject garage = GameObject.CreatePrimitive(PrimitiveType.Cube);
            garage.name = "Zone_Garage";
            garage.transform.position = new Vector3(-8f, 0.5f, 6f);
            garage.transform.localScale = new Vector3(4f, 1f, 4f);
            Object.DestroyImmediate(garage.GetComponent<Collider>());
            var garageTrig = garage.AddComponent<BoxCollider>();
            garageTrig.isTrigger = true;
            garageTrig.size = Vector3.one;
            garage.AddComponent<GarageZone>().Configure(director);

            var harness = new GameObject("EconomyDebugHarness");
            harness.AddComponent<EconomyDebugHarness>().Configure(director, rideEvt);

            EditorSceneManager.SaveScene(scene, AutoSimEditorPaths.EconomyTestScene);
            AssetDatabase.SaveAssets();
            Debug.Log(
                "[AutoSim] EconomyTestHarness ready (UNVERIFIED).\n" +
                $"Scene: {AutoSimEditorPaths.EconomyTestScene}\n" +
                "Play → F5 synthetic ride, F6 buy upgrade, F7 save; drive into pump/garage zones.");
        }

        static UpgradeDefinition CreateUpgrade(
            string path,
            string id,
            string display,
            UpgradeCategory category,
            int cost,
            float motor,
            float top,
            float frontBrake,
            float rearBrake,
            float steer,
            string cosmetic = null)
        {
            UpgradeDefinition def = AutoSimEditorPaths.LoadOrCreateAsset<UpgradeDefinition>(path);
            def.Id = id;
            def.DisplayName = display;
            def.Category = category;
            def.Cost = cost;
            def.RequiredUnlockId = "unlock_base";
            def.MaxMotorTorqueMul = motor;
            def.TopSpeedMul = top;
            def.FrontBrakeMul = frontBrake;
            def.RearBrakeMul = rearBrake;
            def.SteerMul = steer;
            def.CosmeticKey = cosmetic;
            def.Description = display;
            EditorUtility.SetDirty(def);
            return def;
        }
    }
}
