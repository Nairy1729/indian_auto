# AutoSim — Handoff

Indian auto-rickshaw simulator · Unity 6 LTS · URP Mobile · Android.  
**Agents cannot operate the Unity Editor** — use `Tools/AutoSim/...` menus, then ask the human to verify. Mark new work **UNVERIFIED** until confirmed.

**Active phase:** Code complete M0–M11, **UNVERIFIED**. Verification ladder pending. Do **not** start M12. Known issues: `docs/ISSUES.md`.

---

## 0. First hour for a fresh clone

Open the repo in **Unity 6 LTS**. Wait until the Console finishes importing. A clean compile is the first check. Do not add `AUTOSIM_ADMOB` or `AUTOSIM_IAP`.

### Setup, in this order

1. **Tools → AutoSim → Setup → Ensure Folder Structure**
2. **Setup → Apply M1 Time Settings** (fixed timestep 0.02)
3. **Setup → Create Stub Scenes (Boot/MainMenu/Garage/Town01)**
4. **Setup → Create Default Data (All)**
5. **Setup → Create Default UI Event Channels**
6. **Setup → Create Pause/Settings/Loading UI Prefabs**
7. **UI → Build All UI Prefabs**
8. **UI → Generate Localization Tables From CSV**
9. Edit `Assets/_Project/Settings/SO_ProjectConfig.asset` if the package name still contains `yourstudio` (passwords stay out of the asset)
10. **Setup → Configure Android Player Settings** (min SDK 26, target SDK 36)
11. **Setup → Create Build Profiles**
12. **Setup → Validate Project** — fix every FAIL before continuing

### Content menus

13. **Vehicle → Create Placeholder Auto Prefab**, then **Vehicle → Build Auto01 Prefab From FBX** (placeholder if the FBX is missing), then **Vehicle → Place Auto In Test Track**
14. **World → Build Town01 Greybox**, then **World → Create World Settings** and **World → Create Day-Night Volume Profiles**
15. **Traffic → Create Default Vehicle Specs**, **Traffic → Bake Waypoints From Roads** (Town01 open), **Traffic → Create Traffic Prefab + Test Harness**
16. **Pedestrians → Create Event Assets**, **Pedestrians → Create Placeholder Prefabs**, **Pedestrians → Place Spawner + Cow In Open Scene**
17. **Missions → Create Default FareTable & DailyTarget**, **Missions → Scaffold Ride Loop On Test Track**
18. **Economy → Create Default UpgradeCatalog & Economy Data**, **Economy → Build Economy Test Harness Scene**
19. **Optimisation → Budget Validator** with Town01 open — read `docs/budget_report.md`
20. **Setup → Build Android-Dev APK** — output under `Builds/Android-Dev/`. Keystore and adb: `docs/BUILD_PIPELINE.md`

Then walk the verification ladder below. Mark results in `docs/PROJECT_STATE.md`. Nothing is verified until a person checks it.

### Verification ladder

| Step | Exit |
|---|---|
| **M1** | WheelCollider rickshaw, one input scheme, chase camera, grey-box ground. About 60 FPS on the mid-range phone. |
| **M2** | Auto mesh or the documented placeholder, suspension from `VehicleSpec`, engine and horn, Chase / Hood / Orbit, Recover. |
| **M3** | Town01 roads are drivable. Draw calls and tris noted against `docs/PERFORMANCE_BUDGET.md`. |
| **M4** | Pooled, kinematic, time-sliced traffic on a waypoint network. No traffic WheelColliders. |
| **M5** | Pedestrians, a crossing, a hail. LOD / batching / shadow distance ≤ 50 m. |
| **M6** | One full ride: hail, board, drop-off, fare on the HUD. |
| **M7** | Wallet, fuel, damage, garage, upgrades, save across a restart. |
| **M8** | One realtime directional light. Day/night, clear and rain, street emissives, ambience. Night rain still in budget. |
| **M8.5** | Negotiation, six personalities, rating, horn, dogs/hawkers, radio, rear mirror, haptics. |
| **M9** | EN+HI through the string table, control layouts, tutorial, main menu, garage, photo mode. UI scripts do not reference `MissionManager`, `Wallet`, or Traffic. |
| **M10** | Two phones, 20 minutes each. Frame-time ladder, thermal cap, budget report. Log in `docs/PROFILING_LOG.md`. |
| **M11** | Consent screen, Editor fake rewarded ad, null providers in a player build, target SDK 36. No AdMob package required. Closed-test steps in `docs/RELEASE_CHECKLIST.md`. |

---

## 1. Read first (in order)

1. `docs/PROJECT_STATE.md` — code complete M0–M11, UNVERIFIED; ladder pending  
2. `docs/ARCHITECTURE.md` — domains, **asmdef graph** (from disk), events  
3. `docs/ROADMAP.md` — exit criteria M0–M12  
4. `docs/PERFORMANCE_BUDGET.md`  
5. `docs/CHANGELOG.md`  
6. `docs/TUNING_GUIDE.md`  
7. `docs/ISSUES.md` — known gaps  
8. `AGENTS.md` + `.cursor/rules/unity-csharp.mdc` + `.agents/rules/unity-csharp.md` + `.agents/skills/verify-milestone/SKILL.md`

Do **not** re-scan large `Art/` or `Library/` trees. Prefer menus + `Assets/_Project/Scripts` + `Data/`.

---

## 2. Honesty: verified vs UNVERIFIED

| Status | Reality |
|---|---|
| **Verified in Editor/device** | **Nothing.** No human checklist marked pass. |
| **On disk (UNVERIFIED)** | M0–M11. Prefabs, scenes, and SOs appear when the first-hour menus have been run. |
| **Current work** | Verification ladder only. **Do not start M12.** |

Assume compile + menus work; assume Play Mode / Android FPS **unproven**.

---

## 3. Environment

- OS: Windows laptop, ~16 GB RAM, SSD  
- Engine: **Unity 6 LTS**, URP Mobile  
- Test: one mid-range Android phone (Snapdragon 6xx / 4 GB class)  
- Repo root: e.g. `C:\auto_india`

---

## 4. How to build (human)

1. Open project in Unity 6 LTS.  
2. Switch Platform → **Android** (ARM64).  
3. **File → Build Settings → Build** (or Build And Run).  
4. Profiling: Development Build + Autoconnect Profiler.

**Build notes (M0 tooling on disk — UNVERIFIED):**

- See **`docs/BUILD_PIPELINE.md`** for keystore, menu order, adb, Profiler.
- Identity: edit `Assets/_Project/Settings/SO_ProjectConfig.asset` (no passwords in asset).
- Scripting backend: IL2CPP via **Setup → Configure Android Player Settings**.
- Min API 26 / target API 36; ARM64; then **Create Build Profiles** + **Validate Project**.
- Keystore: human creates + backups; passwords only in Publishing Settings _(never commit)_.

---

## 5. Tools/AutoSim — menu tree

Scanned from `[MenuItem]` under `Assets/_Project/Scripts/Editor/` on 2026-10-31. 82 items, no duplicate paths. Validate-function pairs (same path with `true`) are one command.

```
Tools/AutoSim
  Setup
    Ensure Folder Structure
    Create Default Data (All)
    Create Stub Scenes (Boot/MainMenu/Garage/Town01)
    Create Default UI Event Channels
    Create Pause/Settings/Loading UI Prefabs
    Add M8.5 Services To Open Scene
    Apply M1 Time Settings
    Configure Android Player Settings
    Create Build Profiles
    Build Android-Dev APK
    Build Android-Release AAB
    Validate Project
  Vehicle
    Create Placeholder Auto Prefab
    Build Auto01 Prefab From FBX
    Place Auto In Test Track
    Create Default Vehicle Spec Data
    Create Horn Variants
  World
    Build Town01 Greybox
    Create World Settings
    Create Day-Night Volume Profiles
    Convert Lights To StreetLight Emissives
    Scatter Potholes
    Place Ambience Zones From Layout
    Create Radio Stations
    Create Festival Sets
    Road Builder
    Create Road Path (Empty)
    Prop Scatter
    Grid Snapper
    Snap Selection To 1m Grid
    Rotate Selection +90 Y
    Rotate Selection -90 Y
    Apply Baked Lighting Settings
    Create LOD Group Template Prefab
    Mark Selection Static Batching
  Traffic
    Create Default Waypoint Network Data
    Create Default Vehicle Specs
    Bake Waypoints From Roads
    Create Traffic Prefab + Test Harness
  Pedestrians
    Create Default Crossing Signal Data
    Create Event Assets
    Create Placeholder Prefabs
    Create Street Life Prefabs
    Place Spawner + Cow In Open Scene
  Missions
    Create Default FareTable & DailyTarget
    Create Default DayEnded Event
    Scaffold Ride Loop On Test Track
    Create Passenger Personalities
    Mark Premium Pickup Spots
  Economy
    Create Default UpgradeCatalog & Economy Data
    Create Default At-Pump Event
    Create Economy Director Prefab
    Build Economy Test Harness Scene
    Create Rating Channel
  UI
    Build All UI Prefabs
    Generate Localization Tables From CSV
    Validate Localization
    Audit M9
    Wire M9 On Open Scene
  Optimisation
    Apply ASTC Texture Import Presets
    Apply ASTC To Selected Textures
    Configure Occlusion Culling Bake Settings
    Mark Selection Occlusion Static
    Enable GPU Resident Drawer
    Add LOD Groups To Selected Folders
    Add LOD Groups To Environment + Prefabs
    Add Performance Service To Open Scene
    Budget Validator
    Texture Import Audit & Fix
    Mesh Import Audit
    Audio Import Audit
    Audit M10
  Release
    Create Monetisation Settings
    Add Monetisation Bootstrap To Boot Scene
    Add Consent And Offer Buttons To Open Scene
    Capture Store Screenshots
    Generate Adaptive Icon Placeholders
    Audit M11
  Debug
    Audit M8.5
    Toggle Traffic Gizmos
    Log Service Locator State
```

One menu item is one idempotent step. After it runs, a person confirms the Console and the assets. Editor does not reference `AutoSim.Monetisation`; Release menus load that assembly through `MonoScript`.

---

## 6. ScriptableObject catalogue

`[CreateAssetMenu]` types. Assets are created by the menus in §5, not by hand.

| Type | Create menu | Typical asset |
|---|---|---|
| `ProjectConfig` | AutoSim/Settings/Project Config | `Settings/SO_ProjectConfig.asset` |
| `MonetisationSettings` | AutoSim/Settings/Monetisation Settings | `Settings/SO_MonetisationSettings.asset` |
| `StringTable` | AutoSim/Localization/String Table | `Localization/SO_Strings_Default.asset` |
| `TutorialSequence` | AutoSim/Tutorial/Sequence | `SO_Tutorial_FirstRun` |
| `TutorialStep` | AutoSim/Tutorial/Step | `SO_Tutorial_Step` |
| `VehicleSpec` | AutoSim/Vehicle/Vehicle Spec | `Data/Vehicles/SO_Vehicle_PlaceholderAuto.asset` |
| `DecalSet` | AutoSim/Vehicle/Decal Set | `SO_DecalSet` |
| `CosmeticCatalog` | AutoSim/Vehicle/Cosmetic Catalog | `SO_CosmeticCatalog` |
| `TrafficVehicleSpec` | AutoSim/Traffic/Vehicle Spec | `Data/Traffic/SO_Traffic_*.asset` |
| `WaypointNetwork` | AutoSim/Traffic/Waypoint Network | `SO_Traffic_WaypointNetwork.asset`, `SO_Traffic_Town01_Waypoints.asset` |
| `FareTable` | AutoSim/Missions/Fare Table | `Data/Fares/SO_Fare_Default.asset` |
| `DailyTarget` | AutoSim/Missions/Daily Target | `Data/Missions/SO_Mission_DailyTarget.asset` |
| `PassengerPersonality` | AutoSim/Passenger/Personality | `Data/Passengers/` |
| `PassengerPersonalityCatalog` | AutoSim/Passenger/Personality Catalog | `SO_Passenger_Catalog.asset` |
| `EconomyConfig` | AutoSim/Economy/Economy Config | `Data/Upgrades/SO_Economy_Config.asset` |
| `UpgradeCatalog` | AutoSim/Economy/Upgrade Catalog | `SO_UpgradeCatalog_Default.asset` |
| `UpgradeDefinition` | AutoSim/Economy/Upgrade Definition | `SO_Upgrade_*.asset` |
| `WorldSettings` | AutoSim/World/World Settings | `Data/World/SO_World_Settings.asset` |
| `WeatherSettings` | AutoSim/World/Weather Settings | `SO_World_Weather.asset` |
| `AmbienceLibrary` | AutoSim/World/Ambience Library | `SO_World_Ambience.asset` |
| `RadioStation` | AutoSim/World/Radio Station | `SO_Radio_TownFM.asset`, `SO_Radio_MyMusic.asset` |
| `FestivalDecorationSet` | AutoSim/World/Festival Decoration Set | `SO_Festival_Diwali.asset` |
| `CreditsCatalog` | AutoSim/UI/Credits Catalog | `SO_Credits` |
| `CrossingSignalState` | AutoSim/Events/Crossing Signal State | `Data/Events/SO_Crossing_SignalState.asset` |

Save file at runtime: `Application.persistentDataPath/autosim_save.json` (schema 5).

---

## 7. Event channel catalogue

Producers call `Raise`. Consumers use `Raised +=` in `OnEnable` and `-=` in `OnDisable`.

| Asset | Type | Raisers | Listeners |
|---|---|---|---|
| `EVT_Vehicle_Horn` | Void | `AutoRickshawController` | `VehicleAudio`, `VoidEventLogger` |
| `EVT_Vehicle_TipOver` | Void | `AutoRickshawController` | `TipRecoverPrompt`, `VoidEventLogger` |
| `EVT_Vehicle_CosmeticChanged` | Void | `GaragePanel` | `VehicleCosmeticApplier` |
| `EVT_UI_Repair` | Void | `GaragePanel` when the field is set; otherwise the panel calls the director | `EconomyDirector` |
| `EVT_UI_Refuel` | Void | same as repair | `EconomyDirector` |
| `EVT_Traffic_Horn` | Void | `TrafficAgent` | none |
| `EVT_Vehicle_Damage` | Damage | `VehicleDamage` | `MissionManager`, `RadioService`, `DamageEventLogger` |
| `EVT_Pedestrian_PassengerHail` | Hail | `PassengerSpot`, `PedestrianAgent`, `PedestrianHailBroadcaster` | `MissionManager`, `PassengerHailEventLogger` |
| `EVT_Mission_RideOffered` | Ride offered | `MissionManager` | `HudBinder`, `RideHudBinder` |
| `EVT_Mission_RideStateChanged` | Ride state | `MissionManager` | `HudBinder`, `RideHudBinder`, `TutorialService`, `MonetisationBootstrap` |
| `EVT_Mission_FarePaid` | Fare paid | `MissionManager` | `DailyTargetTracker`, `HudBinder`, `RideHudBinder`, `TutorialService`, `MonetisationBootstrap` |
| `EVT_Mission_RideCompleted` | Ride completed | `MissionManager`, `EconomyDirector` debug, `EconomyDebugHarness` | `DailyTargetTracker`, `EconomyDirector` |
| `EVT_Mission_DayEnded` | Day ended | `DailyTargetTracker` | `EndOfDaySummaryPanel` |
| `EVT_Mission_Negotiation` | Negotiation snapshot | `MissionManager` | `NegotiationCard` |
| `EVT_UI_NegotiationCommand` | Negotiation command | `NegotiationCard` | `MissionManager` |
| `EVT_UI_Dialogue` | String | `MissionManager` | `SubtitleBar` |
| `EVT_UI_BuyUpgrade` | String | `GaragePanel.OnClickBuyIndex` when the field is set | `EconomyDirector` |
| `EVT_Economy_WalletChanged` | Float | `Wallet` | `DrivingHud`, `GaragePanel` |
| `EVT_Economy_FuelChanged` | Float | `FuelSystem` | `DrivingHud`, `TutorialService` |
| `EVT_Economy_AtFuelPump` | Bool | `FuelPumpZone` | `RefuelPrompt` |
| `EVT_Economy_RatingChanged` | Float | `ReputationSystem` | `RatingStars` |
| `EVT_Passenger_BlocksRearView` | Bool | `MissionManager` | `RearViewMirror` |
| `EVT_Vehicle_HornPulse` | Horn pulse | `AutoRickshawController` | `TrafficAgent`, `PedestrianAgent`, `StrayDogAgent`, `RadioService` |
| `EVT_World_TimeOfDay` | Float (hour) | `TimeOfDayService` | none — readers use `ITimeOfDayService` |
| `EVT_World_DayPhase` | Day phase | `TimeOfDayService` | none — readers use `ITimeOfDayService.Phase` |
| `EVT_World_Wetness` | Float | `WeatherService` | `WetRoadGrip`, `WindshieldRainOverlay` |
| `EVT_World_PotholeDamage` | Float | `Pothole` | `PotholeDamageListener` |
| `EVT_World_Haptic` | Haptic | `Pothole` | `HapticsService` |
| `EVT_Camera_HoodActive` | Bool | `CameraRig` | `WindshieldRainOverlay` |

`OnClickBuyFirstAffordableUpgrade` calls `EconomyDirector.TryBuyUpgrade` directly because that method returns whether the purchase succeeded. The buy channel does not.

Fare path: `MissionManager` raises FarePaid and RideCompleted. `EconomyDirector` credits the wallet. Do not credit again from missions.

### Scripting defines

| Define | Default | When it is on |
|---|---|---|
| `AUTOSIM_LOGS` | Android-Dev profile only | `PerformanceDebugOverlay`, extra log, driving-test menu entry |
| `AUTOSIM_ADMOB` | **Off** | Compiles `AdMobAdProvider` and the UMP call. Needs OpenUPM `com.google.ads.mobile`. Leave off until that package resolves |
| `AUTOSIM_IAP` | **Off** | Compiles `UnityIAPProvider` for `com.unity.purchasing` **4.x** (`IStoreListener`). IAP 5 will not compile this file |
| `UNITY_EDITOR` | Editor only | `EditorFakeAdProvider` (3 s rewarded stand-in) and authoring gizmos |

### Settings tiers

| Tier | How it is chosen | What the ladder changes |
|---|---|---|
| Low (0) | GPU name keywords, or RAM ≤ 2800 MB, or ≤ 4 cores | Shadow distance down to 20 m, then mirror off, then minimap off, then render scale |
| Medium (1) | Neither low nor high | Render scale only |
| High (2) | High GPU and RAM ≥ 5500 and ≥ 6 cores, or RAM ≥ 7500 and ≥ 8 cores | Render scale only |
| Settings override | Quality buttons set `QualityOverridden` | Detector does not replace the saved quality |
| 30 / 60 FPS | Settings `TargetFps` | Frame-time target 33.4 ms or 16.7 ms |
| Thermal severe | Android `PowerManager` | 30 FPS and mirrors off until the status clears |
| Render scale | 0.05 steps | Floor 0.7, back up after 30 s of headroom. Shadow distance never above 50 m |

### Asmdef graph

Scanned from `Assets/_Project/Scripts/**/*.asmdef`. Details and package refs: `docs/ARCHITECTURE.md`.

```
Core → (no AutoSim)
Monetisation → Core
Vehicle, Input, Traffic, Pedestrians → Core
World → Core (+ URP)
Camera → Core, Vehicle (+ Cinemachine)
Economy → Core, Vehicle
Passenger → Core, Pedestrians, Vehicle
Missions → Core, Passenger, Economy, Vehicle
UI → Core, Monetisation, Missions, Economy, Vehicle, Input, Passenger
Editor → every runtime assembly except Monetisation
```

Core must not reference Monetisation (cycle). Vehicle must not reference Economy or Input.

---

## 8. Performance budget pointers

See `docs/PERFORMANCE_BUDGET.md`. Non-negotiables:

- 60 FPS target; fixed timestep 0.02  
- Draw calls &lt; 200 (SRP Batcher); tris &lt; 350K; RAM &lt; 1 GB  
- **1** realtime directional light; shadow distance **50 m**  
- WheelColliders **player only**; traffic kinematic/pooled  
- Save I/O off hot path; fuel events debounced  

Night and rain still have to meet the FPS budget on a device. That check is part of the M8 and M10 steps.

---

## 9. After ladder — ROADMAP

M8 through M11 are on disk and **UNVERIFIED**. Do not start **M12** until `docs/PROJECT_STATE.md` says so. Content without code: `docs/CONTENT_GUIDE.md`. Strings: `docs/LOCALIZATION.md`. Store: `docs/STORE_LISTING.md`, `docs/PRIVACY_POLICY.md`, `docs/RELEASE_CHECKLIST.md`.

### M8 — Day/night, rain, lighting, ambience
- `TimeOfDay`, `Weather` (clear + rain), `StreetLights`, ambience beds (`AutoSim.World`)  
- Keep single realtime directional; bake/mix others  

### M8.5 — Differentiation pack
- Negotiation, six personalities, rating, honk culture, dogs/hawkers, radio, rear mirror, haptics, empty Diwali set

### M9 — UI/UX, controls, tutorial, EN+HI
- On disk, **UNVERIFIED**. See `docs/LOCALIZATION.md` and the M9 checklist in `docs/PROJECT_STATE.md`.

### M10 — Performance tooling and runtime guards
- On disk, **UNVERIFIED**. Checklist and 20-minute device matrix in `docs/PROJECT_STATE.md`. Log template in `docs/PROFILING_LOG.md`.

### M11 — Ads, remove-ads IAP, consent, store scaffolding
- On disk, **UNVERIFIED**. No AdMob or Unity IAP package is required to compile. Checklist in `docs/PROJECT_STATE.md`. Closed-test steps in `docs/RELEASE_CHECKLIST.md`.

### M12 — Release

Details: `docs/ROADMAP.md`.

---

## 10. What NOT to redo

- Do not rewrite WheelCollider player vehicle / CameraRig / InputRouter from scratch.  
- Do not mutate `VehicleSpec` assets for upgrades — use `RuntimeVehicleStats`.  
- Do not add Vehicle→Economy references.  
- Do not re-scaffold entire town/traffic if menus already exist — extend.  
- Do not start M12 until M11 is verified or the human waives it.  
- Do not commit keystores / secrets / `Library/`.

---

## 11. Known gaps

See `docs/ISSUES.md`. Highlights:

| Gap | Notes |
|---|---|
| Nothing verified | Checklists in `docs/PROJECT_STATE.md` are still open |
| `EVT_Traffic_Horn` | Raised, no listener |
| Hour and day-phase channels | Raised; gameplay reads `ITimeOfDayService` |
| AdMob / IAP defines | Must stay off until those packages are installed. IAP file targets purchasing 4.x |
| Package name | `yourstudio` must be replaced before a store build |
| FBX | Menus fall back to the placeholder if `SM_Auto01.fbx` is missing |

---

## 12. Key script map

```
Scripts/Core/Save/*          SaveService, GameSaveData, EndOfDaySummary
Scripts/Core/Services/*      GameServices, BootServices
Scripts/Core/Events/*        All event channel SOs
Scripts/Economy/*            Wallet, Fuel, Maintenance, Upgrades, Unlocks, Director, Zones
Scripts/Vehicle/RuntimeVehicleStats.cs
Scripts/Vehicle/AutoRickshawController.cs
Scripts/Missions/MissionManager.cs
Scripts/UI/GaragePanel.cs, RideHudBinder.cs
Scripts/Editor/*             Tools/AutoSim menus + AutoSimEditorPaths
```

---

## 13. Scenes

| Scene | Role |
|---|---|
| `Scenes/Boot` | `GameBootstrap`, then Main Menu |
| `Scenes/MainMenu` | Drive, garage, settings |
| `Scenes/Garage` | Upgrades, repair, fuel |
| `Scenes/Gameplay/Town01_Main` | City / strip (after World greybox menu) |
| `Scenes/Test/DrivingTestTrack` | Drive + mission scaffold |
| `Scenes/Test/EconomyTestHarness` | Economy pump/garage/F5–F7 |

---

## 14. Working rules for incoming agents

- Concise explanations; complete code.  
- Update `PROJECT_STATE.md` + `CHANGELOG.md`; mark **UNVERIFIED**.  
- Respect asmdef graph + performance budget.  
- Do not start M12. Verification ladder only.  
- After menus: tell human exact path, created assets, Console checks.  
- Use `.agents/skills/verify-milestone/SKILL.md` for verification passes.

---

## Session handoff (paste)

```
Date: 2026-10-31
Phase: Code complete M0–M11, UNVERIFIED. Verification ladder pending.
Do not start M12.
Known issues: docs/ISSUES.md
Next: human runs HANDOFF §0, then the M1→M11 ladder in PROJECT_STATE.md
```
