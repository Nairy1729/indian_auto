using AutoSim.Core.Events;
using AutoSim.Core.Services;
using AutoSim.Economy;
using AutoSim.Missions;
using AutoSim.Passenger;
using AutoSim.Vehicle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.Editor
{
    public static class MissionSetupMenus
    {
        const string MenuRoot = "Tools/AutoSim/Missions/";

        [MenuItem(MenuRoot + "Create Default FareTable & DailyTarget", priority = 200)]
        public static void CreateDefaultFareAndDailyAssets()
        {
            AutoSimEditorPaths.EnsureProjectFolders();

            FareTable fare = AutoSimEditorPaths.LoadOrCreateAsset<FareTable>(AutoSimEditorPaths.DefaultFareTableAsset);
            fare.BaseFare = 30f;
            fare.PerKm = 12f;
            fare.WaitingChargePerMinute = 5f;
            fare.SmoothDrivingBonusMax = 15f;
            fare.CollisionPenaltyPerHit = 10f;
            fare.MaxCollisionPenalty = 50f;
            fare.NightStartHour = 22f;
            fare.NightEndHour = 5f;
            fare.NightSurchargeMultiplier = 1.25f;
            EditorUtility.SetDirty(fare);

            DailyTarget daily = AutoSimEditorPaths.LoadOrCreateAsset<DailyTarget>(AutoSimEditorPaths.DefaultDailyTargetAsset);
            daily.TargetRides = 10;
            daily.TargetEarnings = 500f;
            daily.PeriodMinutes = 0f;
            daily.Description = "Complete 10 rides and earn ₹500.";
            EditorUtility.SetDirty(daily);

            AutoSimEditorPaths.LoadOrCreateAsset<PassengerHailEventChannel>(AutoSimEditorPaths.PassengerHailEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<RideOfferedEventChannel>(AutoSimEditorPaths.RideOfferedEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<RideStateChangedEventChannel>(AutoSimEditorPaths.RideStateChangedEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<FarePaidEventChannel>(AutoSimEditorPaths.FarePaidEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<RideCompletedEventChannel>(AutoSimEditorPaths.RideCompletedEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<FloatEventChannel>(AutoSimEditorPaths.WalletChangedEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<FloatEventChannel>(AutoSimEditorPaths.FuelChangedEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<DayEndedEventChannel>(AutoSimEditorPaths.DayEndedEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<BoolEventChannel>(AutoSimEditorPaths.AtPumpEventAsset);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(
                "[AutoSim] Created/updated FareTable, DailyTarget, and mission/economy event channels under Data/. " +
                "UNVERIFIED — open assets in Inspector to confirm.");
        }

        [MenuItem(MenuRoot + "Scaffold Ride Loop On Test Track", priority = 210)]
        public static void ScaffoldRideLoopOnTestTrack()
        {
            CreateDefaultFareAndDailyAssets();

            var scene = EditorSceneManager.OpenScene(AutoSimEditorPaths.DrivingTestTrackScene, OpenSceneMode.Single);
            if (!scene.IsValid())
            {
                Debug.LogError("[AutoSim] DrivingTestTrack scene missing. Run Tools/AutoSim/Vehicle/Place Auto In Test Track first.");
                return;
            }

            AutoRickshawController vehicle = Object.FindFirstObjectByType<AutoRickshawController>();
            if (vehicle == null)
            {
                Debug.LogError("[AutoSim] No AutoRickshawController in scene. Place Auto first.");
                return;
            }

            FareTable fare = AssetDatabase.LoadAssetAtPath<FareTable>(AutoSimEditorPaths.DefaultFareTableAsset);
            DailyTarget daily = AssetDatabase.LoadAssetAtPath<DailyTarget>(AutoSimEditorPaths.DefaultDailyTargetAsset);
            PassengerHailEventChannel hail = AssetDatabase.LoadAssetAtPath<PassengerHailEventChannel>(AutoSimEditorPaths.PassengerHailEventAsset);
            RideOfferedEventChannel offered = AssetDatabase.LoadAssetAtPath<RideOfferedEventChannel>(AutoSimEditorPaths.RideOfferedEventAsset);
            RideStateChangedEventChannel stateCh = AssetDatabase.LoadAssetAtPath<RideStateChangedEventChannel>(AutoSimEditorPaths.RideStateChangedEventAsset);
            FarePaidEventChannel farePaid = AssetDatabase.LoadAssetAtPath<FarePaidEventChannel>(AutoSimEditorPaths.FarePaidEventAsset);
            RideCompletedEventChannel rideCompleted = AssetDatabase.LoadAssetAtPath<RideCompletedEventChannel>(AutoSimEditorPaths.RideCompletedEventAsset);
            DamageEventChannel damageEvt = AssetDatabase.LoadAssetAtPath<DamageEventChannel>(AutoSimEditorPaths.DamageEventAsset);

            GameObject systems = GameObject.Find("MissionSystems");
            if (systems == null)
                systems = new GameObject("MissionSystems");

            var boarding = vehicle.GetComponent<BoardingSequence>() ?? vehicle.gameObject.AddComponent<BoardingSequence>();
            boarding.Configure(vehicle);

            var nav = systems.GetComponent<NavigationArrowHook>() ?? systems.AddComponent<NavigationArrowHook>();
            DestinationMarker marker = systems.GetComponentInChildren<DestinationMarker>();
            if (marker == null)
            {
                var markerGo = new GameObject("DestinationMarker");
                markerGo.transform.SetParent(systems.transform, false);
                marker = markerGo.AddComponent<DestinationMarker>();
            }

            nav.Configure(marker);

            EconomySetupMenus.CreateDefaultEconomyData();
            EconomyConfig ecoConfig = AssetDatabase.LoadAssetAtPath<EconomyConfig>(AutoSimEditorPaths.EconomyConfigAsset);
            UpgradeCatalog catalog = AssetDatabase.LoadAssetAtPath<UpgradeCatalog>(AutoSimEditorPaths.UpgradeCatalogAsset);
            FloatEventChannel walletChanged =
                AssetDatabase.LoadAssetAtPath<FloatEventChannel>(AutoSimEditorPaths.WalletChangedEventAsset);
            FloatEventChannel fuelChanged =
                AssetDatabase.LoadAssetAtPath<FloatEventChannel>(AutoSimEditorPaths.FuelChangedEventAsset);

            if (systems.GetComponent<BootServices>() == null)
                systems.AddComponent<BootServices>();
            var director = systems.GetComponent<EconomyDirector>() ?? systems.AddComponent<EconomyDirector>();
            if (systems.GetComponent<Wallet>() == null) systems.AddComponent<Wallet>();
            if (systems.GetComponent<FuelSystem>() == null) systems.AddComponent<FuelSystem>();
            if (systems.GetComponent<MaintenanceSystem>() == null) systems.AddComponent<MaintenanceSystem>();
            if (systems.GetComponent<UnlockSystem>() == null) systems.AddComponent<UnlockSystem>();
            if (systems.GetComponent<UpgradeService>() == null) systems.AddComponent<UpgradeService>();
            director.Configure(ecoConfig, catalog, vehicle, walletChanged, fuelChanged, rideCompleted);

            FuelSystem fuel = systems.GetComponent<FuelSystem>();
            VehicleDamage vDamage = vehicle.GetComponent<VehicleDamage>();

            var tracker = systems.GetComponent<DailyTargetTracker>() ?? systems.AddComponent<DailyTargetTracker>();
            // DayEnded wired below after asset load.

            EnsurePickupDropSpots(systems.transform, hail);
            PassengerSpot[] spots = systems.GetComponentsInChildren<PassengerSpot>(true);

            var manager = systems.GetComponent<MissionManager>() ?? systems.AddComponent<MissionManager>();
            DayEndedEventChannel dayEnded = AssetDatabase.LoadAssetAtPath<DayEndedEventChannel>(AutoSimEditorPaths.DayEndedEventAsset);
            tracker.Configure(daily, farePaid, rideCompleted, dayEnded);
            manager.Configure(
                fare,
                daily,
                vehicle,
                boarding,
                nav,
                tracker,
                hail,
                offered,
                stateCh,
                farePaid,
                rideCompleted,
                damageEvt,
                fuel,
                vDamage,
                spots,
                dayEnded);
            WireRideHud(offered, stateCh, farePaid, nav, tracker, vehicle);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log(
                "[AutoSim] Scaffolded MissionSystems + EconomyDirector + spots + boarding on DrivingTestTrack. " +
                "Play: wait for offer, Enter=accept, stop within 3 m @ <2 km/h to board/alight. " +
                "Ride complete → wallet + autosave. UNVERIFIED.");
        }

        static void EnsurePickupDropSpots(Transform parent, PassengerHailEventChannel hail)
        {
            PassengerSpot[] existing = Object.FindObjectsByType<PassengerSpot>(FindObjectsSortMode.None);
            if (existing != null && existing.Length >= 2)
            {
                foreach (PassengerSpot spot in existing)
                    spot.Configure(hail);
                return;
            }

            Transform dropA = CreateMarker(parent, "Drop_A", new Vector3(40f, 0f, 25f));
            Transform dropB = CreateMarker(parent, "Drop_B", new Vector3(-35f, 0f, 40f));

            CreateSpot(parent, "PassengerSpot_A", new Vector3(8f, 0f, 0f), hail,
                new DestinationWeight { Destination = dropA, Weight = 1f },
                new DestinationWeight { Destination = dropB, Weight = 0.5f });
            CreateSpot(parent, "PassengerSpot_B", new Vector3(-8f, 0f, 12f), hail,
                new DestinationWeight { Destination = dropB, Weight = 1f },
                new DestinationWeight { Destination = dropA, Weight = 0.75f });
        }

        static Transform CreateMarker(Transform parent, string name, Vector3 pos)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
            {
                existing.position = pos;
                return existing;
            }

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            return go.transform;
        }

        static void CreateSpot(
            Transform parent,
            string name,
            Vector3 pos,
            PassengerHailEventChannel hail,
            params DestinationWeight[] destinations)
        {
            Transform existing = parent.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name);
            if (existing == null)
                go.transform.SetParent(parent, false);
            go.transform.position = pos;

            var spot = go.GetComponent<PassengerSpot>() ?? go.AddComponent<PassengerSpot>();
            spot.Configure(hail, destinations);
        }

        static void WireRideHud(
            RideOfferedEventChannel offered,
            RideStateChangedEventChannel stateCh,
            FarePaidEventChannel farePaid,
            NavigationArrowHook nav,
            DailyTargetTracker tracker,
            AutoRickshawController vehicle)
        {
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
                return;

            Transform hudRoot = canvas.transform.Find("RideHud");
            GameObject rideHudGo;
            if (hudRoot == null)
            {
                rideHudGo = new GameObject("RideHud", typeof(RectTransform));
                rideHudGo.transform.SetParent(canvas.transform, false);
                var rt = rideHudGo.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.sizeDelta = new Vector2(0f, 90f);
                rt.anchoredPosition = Vector2.zero;
            }
            else
            {
                rideHudGo = hudRoot.gameObject;
            }

            Text dest = EnsureHudText(rideHudGo.transform, "DestinationText", new Vector2(0.5f, -8f));
            Text fare = EnsureHudText(rideHudGo.transform, "FareText", new Vector2(0.5f, -28f));
            Text progress = EnsureHudText(rideHudGo.transform, "ProgressText", new Vector2(0.5f, -48f));
            Text daily = EnsureHudText(rideHudGo.transform, "DailyText", new Vector2(0.5f, -68f));

            var binder = rideHudGo.GetComponent<AutoSim.UI.RideHudBinder>() ??
                         rideHudGo.AddComponent<AutoSim.UI.RideHudBinder>();
            binder.Configure(offered, stateCh, farePaid, nav, tracker, dest, fare, progress, daily, vehicle.Telemetry, vehicle.transform);
        }

        static Text EnsureHudText(Transform parent, string name, Vector2 anchoredPos)
        {
            Transform t = parent.Find(name);
            GameObject go;
            if (t == null)
            {
                go = new GameObject(name, typeof(RectTransform));
                go.transform.SetParent(parent, false);
            }
            else
            {
                go = t.gameObject;
            }

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(-24f, 20f);
            rt.anchoredPosition = anchoredPos;

            Text text = go.GetComponent<Text>() ?? go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (text.font == null)
                text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 16;
            text.alignment = TextAnchor.UpperCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }
    }
}
