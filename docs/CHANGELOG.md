# AutoSim — Changelog

All notable project changes by milestone. Keep entries short; link PRs/commits when available.

## [Consolidation] — Static audit M0–M11

_UNVERIFIED. No new features._

- Catalogues in `docs/HANDOFF.md` and the asmdef graph in `docs/ARCHITECTURE.md` were regenerated from the scripts.
- UMP consent uses the public Builder so `AUTOSIM_ADMOB` can compile. The IAP adapter is marked as purchasing 4.x.
- `GaragePanel` raises the repair, refuel, and buy channels when they are assigned. **UI → Wire M9 On Open Scene** assigns them.

## [M11] — Ads, remove-ads IAP, consent, store scaffolding

_Unreleased / UNVERIFIED. Human explicitly requested M11 before M10 was confirmed. The game compiles with no AdMob and no Unity IAP package._

- `AutoSim.Monetisation` references Core only. UI is the only other assembly that references it. `MonetisationBootstrap` sits on the boot object.
- Rewarded placements: DoubleFare, FreeFuel, SkipRepairWait. Ride-active and speed above 1 km/h block every show. Frequency cap lives on `SO_MonetisationSettings`.
- Default providers log and do not grant. The Editor uses a 3-second fake rewarded ad. AdMob (`com.google.ads.mobile`) and Unity IAP stay behind `AUTOSIM_ADMOB` and `AUTOSIM_IAP`.
- `remove_ads` persists `RemoveAds` (save schema v5). When set, placements grant the reward and do not call an ad provider.
- Consent screen: privacy link, analytics off by default, personalised ads, 18+ gate, reopened from Settings. UMP is inside the AdMob define.
- Android target SDK 36, min SDK 26, Play category Game. Store listing, privacy template, release checklist, screenshot capture, adaptive icon placeholders (no legacy icons).

## [M10] — Performance tooling and runtime guards

_Unreleased / UNVERIFIED. Human explicitly requested M10 before M9 was confirmed. No driving, mission, or AI behaviour changes._

- `PerformanceService` samples 5 s windows. Render scale moves in 0.05 steps, floor 0.7, after 10 s above target and recovers after 30 s of headroom. Low-tier devices reduce shadow distance, then mirrors, then the minimap, before scale.
- `AndroidThermalStatus` reads `PowerManager.getCurrentThermalStatus`. Severe forces 30 FPS and disables mirrors.
- `DeviceTierDetector` sets the first-run quality tier. Settings can override it.
- Profiler markers on traffic think, pedestrian think, vehicle fixed update, HUD binders, and save.
- Optimisation menus: Budget Validator, texture / mesh / audio import audits, post-build `docs/build_report.md` parsed from Editor.log.
- `PerformanceDebugOverlay` exists only when `AUTOSIM_LOGS` is defined.
- Texture policy aligned to the budget: props 512, buildings / vehicles / UI 1024, ASTC 6×6, mipmaps on, Read/Write off.

## [M9] — UI, controls, tutorial, EN+HI

_Unreleased / UNVERIFIED. Human explicitly requested M9 before M8.5 was confirmed._

- `LocalizationService` (Core) and `strings.csv` → `SO_Strings_Default` for English and Hindi. `LocalizedLabel` uses TextMeshPro. Noto Sans Devanagari generation is documented in `docs/LOCALIZATION.md` (font not bundled).
- Control layout editor: drag, pinch-scale, 16 px snap, reset, saved per Buttons / Wheel / Tilt. On-screen wheel with return spring. Tilt uses the Input System accelerometer, dead zone, sensitivity, calibrate. Steering assist 0–1 reduces steer as speed rises.
- `TutorialService` first-run steps on DrivingTestTrack and Town01. Skip and resume are saved (schema v4).
- Main menu: Drive, Garage, Settings, Daily Summary, Credits. Credits catalog is filled from `Assets/ThirdParty/*/LICENSE`.
- Garage: preview spin, paint swatches, horn cycle, decal set, upgrades, repair, rating. Reads `IGarageQuery`. Buy / repair / refuel are channels.
- HUD: negotiation card (snapshot + command channels, portrait tint), rating stars, radio, weather/time, compass, minimap (ortho RenderTexture, 10 FPS, Medium+). Photo mode pauses, orbits, hides HUD, writes PNG and inserts it with MediaStore.
- Loading tips EN/HI. Accessibility: UI scale, colour-blind safe tints, haptics, dialogue subtitles.
- Menus: **UI → Build All UI Prefabs**, **Generate Localization Tables From CSV**, **Validate Localization**, **Audit M9**, **Wire M9 On Open Scene**.
- Offer card no longer references `MissionManager`. Garage balance no longer reads `Wallet`.

## [M8.5] — Differentiation pack

_Unreleased / UNVERIFIED. Human explicitly requested M8.5 before earlier milestones were confirmed._

- Fare negotiation on `MissionManager`: Meter or Flat (estimate × personality multiplier), 8 s window, Accept / Counter +15% or +30% / Insist Meter / Decline. Three declines in a row nudge rating −0.15.
- Six `PassengerPersonality` assets (EN/HI names, boarding, patience, tip, dialogue keys). Market vendor blocks the rear view.
- `ReputationSystem` rating 1–5, `EVT_Economy_RatingChanged`, premium spots require rating ≥ 4 (`premium_queue`).
- Contextual traffic honks; player horn pulse makes slow traffic ahead shift if a gap exists. Three horn clips on `VehicleSpec`, chosen in the garage. Honk spam feeds the rating.
- `StrayDogAgent` (max 2) and `HawkerCart` clusters (max 4), pooled. Pedestrians step aside within 6 m of the horn.
- `RadioService` behind `IRadioService`: Town FM placeholder plus My Music from `persistentDataPath/Music`. Ducks under horn and damage. Last station saved.
- `RearViewMirror`: 128×96 at 15 FPS, Medium/High, Chase and Hood only. Medium excludes the Pedestrians layer.
- `HapticsService` + Android `VibrationEffect` via `HapticsBootstrap` (no plugin). Settings toggle.
- Empty Diwali `FestivalDecorationSet` and a date window on `WorldSettings`.
- Menus under Missions, World, Vehicle, Pedestrians, Economy, Setup, and Debug. Save schema **v3** (settings fields only).

## [M8] — Day/night, rain, lighting, ambience

_Unreleased / UNVERIFIED. Human explicitly requested M8 before M7 verification._

- `TimeOfDayService` (`ITimeOfDayService` on `GameServices`): 24h clock, `WorldSettings` day length (default 20 min), hour + day-phase channels, **one** directional light, fog, static skybox swap, day/night volume weights.
- `StreetLight` / `StreetLightController`: emissive property blocks + optional cookie quad; flicker on 10% when converted; Point Lights deleted by menu.
- `WeatherService`: Clear / Overcast / Rain, pooled rain, rain audio, global `_Wetness`, puddle decals, hood-only `WindshieldRainOverlay`.
- Wet grip via `WetRoadGrip` → `RuntimeVehicleStats.GripScale` using new `VehicleSpec.WetStiffnessMultiplier` (runtime does not write the SO).
- `Pothole` impulse + damage tick + `HapticEventChannel` (consumed by `HapticsService` in M8.5).
- `AmbienceService`: two-loop crossfade, zone beds from `AmbienceLibrary` (silence placeholder clip).
- Editor: Create World Settings, Create Day-Night Volume Profiles, Convert Lights To StreetLight Emissives, Scatter Potholes, Place Ambience Zones From Layout. Wired into Create Default Data (All).

## [M7.5] — Systems Completeness + Reconciliation

_Unreleased / UNVERIFIED pending Editor + device confirmation._

### Systems Completeness
- **Scene flow:** `GameBootstrap`, `SceneFlowService` (+ `GameServices`), `LoadingScreen`; Editor stub scenes Boot / MainMenu / Garage / Town01_Main.
- **Pause:** `PauseService` (timeScale, optional mixer snapshots, input blocked), `PausePanel`; autosave on application pause retained.
- **HUD:** `DrivingHud` / `HudBinder` — speed, gear, fuel/damage bars, wallet+fuel channels, daily/ride/destination, minimap arrow, pause; no MissionManager/Wallet refs.
- **Garage:** catalog list + buy/repair; `RefuelPrompt` + `FuelPumpZone` at-pump `BoolEventChannel`.
- **End of day:** `EndOfDaySummaryPanel`, `DayEndedEventChannel`, day index / best fare / net; save schema v2 + `PlayerSettingsData`.
- **Settings:** quality / FPS / control scheme / steer sensitivity / volumes / camera default via SaveService.
- **Vehicle safety:** tip hold 3s + `TipRecoverPrompt`; `VehicleSafetyController` OOB respawn; grounded wheel check cuts mid-air motor.
- **Menus:** `Setup/Create Default Data (All)`, stub scenes, UI prefabs; domain Create Default Data entries.

### Reconciliation (parallel audit)
- Canonical pool: `ObjectPool` (removed `SimpleObjectPool`).
- Split `PassengerHailPayload`; removed unused `IHailingPedestrian`.
- Runtime Find* removed from mission/economy hot paths; zones use `EconomyDirector.Active`.
- Menu rename: `Project/...` → `Setup/...`; Debug traffic gizmos.
- Docs: `ISSUES.md` C1–C8 tracker, HANDOFF/ARCHITECTURE sync.

## [M7] — Economy, fuel, garage, upgrades, save/load

_Unreleased / UNVERIFIED pending Editor + device confirmation._

- `AutoSim.Economy`: Wallet, FuelSystem, MaintenanceSystem, UpgradeCatalog/Definition/Service, UnlockSystem, EconomyDirector, FuelPumpZone, GarageZone, EconomyConfig, EconomyDebugHarness.
- `RuntimeVehicleStats` + controller overlay — upgrades never mutate `VehicleSpec` assets; damage scales handling; empty fuel zeros drive power via telemetry.
- `AutoSim.Core`: `SaveService` (versioned JSON, atomic write), `GameSaveData`, `EndOfDaySummary`, `GameServices`, `BootServices`, `FloatEventChannel`, `RideCompletedEventChannel`.
- Mission integration: `MissionManager` raises `RideCompleted` → EconomyDirector credits wallet + autosave; Missions scaffold wires EconomyDirector.
- UI: minimal `GaragePanel` stub.
- Editor: `Tools/AutoSim/Economy/Create Default UpgradeCatalog & Economy Data`, `Create Economy Director Prefab`, `Build Economy Test Harness Scene`.
- Docs: PROJECT_STATE, HANDOFF (full rewrite for external IDE), TUNING_GUIDE damage/upgrade notes.

## [M6] — Passenger + ride missions + fares

_Unreleased / UNVERIFIED (parallel disk work)._

- Passenger spots/requests/boarding, MissionManager ride loop, FareTable/FareCalculator, DailyTargetTracker, RideHudBinder.
- Editor: `Tools/AutoSim/Missions/Create Default FareTable & DailyTarget`, `Scaffold Ride Loop On Test Track`.

## [M5] — Pedestrians / hail / first optimisation menus

_Unreleased / UNVERIFIED (partial)._

- Pedestrian agents, hail broadcaster, crossing stubs, cow agent; Optimisation ASTC/LOD/occlusion/GPU drawer menus.

## [M4] — Traffic system

_Unreleased / UNVERIFIED (partial)._

- WaypointNetwork, TrafficSpawner/Agent/Signal; Editor traffic menus + test harness.

## [M3] — Town grey-box / world tools

_Unreleased / UNVERIFIED (partial)._

- Town01 greybox builder, road builder, prop scatter, grid snapper, lighting/LOD menus; `TownZoneType` (FuelPump/Garage).

## [M2] — Real auto, audio, cameras, damage

_Unreleased / UNVERIFIED pending Editor + device confirmation._

- `HandlebarVisual`, `VehicleAudio` (≤4 sources), `VehicleDamage` + `DamageEventChannel`.
- `CameraRig` Chase / Hood / Orbit with HUD/keyboard toggle.
- Editor: `Tools/AutoSim/Vehicle/Build Auto01 Prefab From FBX` (FBX hierarchy or placeholder fallback).
- Place Auto prefers Auto01 prefab; test track wires three Cinemachine cameras.
- TUNING_GUIDE extended for audio/damage/camera.

## [M1] — Grey-box driving prototype

_Unreleased / UNVERIFIED pending device + Editor confirmation._

- Placeholder three-wheeler physics via `VehicleSpec` + `AutoRickshawController` (steer, torque curve, brakes, handbrake, soft suspension, rear anti-roll, tip-over event, recover).
- Touch HUD + keyboard debug (`TouchVehicleInput` / `InputRouter` / `VehicleInputBuffer`).
- Cinemachine 3 chase `CameraRig` with speed FOV.
- Editor: `Tools/AutoSim/Setup/Ensure Folder Structure` (renamed from Project in M7.5), `Vehicle/Create Placeholder Auto Prefab`, `Vehicle/Place Auto In Test Track`.
- `docs/TUNING_GUIDE.md` added.

## [M0] — Project setup & build pipeline

_Unreleased / UNVERIFIED pending human Editor + device confirmation._

- Folders + asmdefs (carry-over from M1); Setup menus under `Tools/AutoSim/Setup/`.
- `AutoSim.Core.ProjectConfig` ScriptableObject (`CreateAssetMenu` AutoSim/Settings); validator errors if `packageName` contains `yourstudio`; **no passwords** in asset.
- Editor: `Configure Android Player Settings` (IL2CPP, ARM64, Vulkan→GLES3, Linear, minSdk 26, targetSdk Auto, ASTC, landscape, Incremental GC, stripping Medium, frame pacing, splash off if licence allows, keystore path/alias only).
- Editor: `Create Build Profiles` → `Android-Dev` (APK, Development, Autoconnect Profiler, `AUTOSIM_LOGS`) and `Android-Release` (AAB when active, LZ4HC on build, release scenes); stub scenes created if missing.
- Editor: `Build Android-Dev APK` / `Build Android-Release AAB` via `BuildPipeline.BuildPlayer(BuildPlayerWithProfileOptions)` → `Builds/`.
- Editor: `Validate Project` pass/fail report (config, player settings, Input System only, fixedDeltaTime 0.02, URP quality best-effort, required scenes).
- Docs: `docs/BUILD_PIPELINE.md` (keystore create/backup/unrecoverable loss, menu order, adb install, Profiler).
