# AutoSim — Issues / Completeness Tracker

Last updated: 2026-10-31 (static audit M0–M11)

All items below are **UNVERIFIED** until a human runs the Editor checklists.

## Static audit (2026-10-31)

Scanned `Assets/_Project/Scripts` and `docs/`. No Unity compile was run.

| Check | Result |
|---|---|
| Duplicate type names | None |
| Duplicate `Tools/AutoSim` menu paths | None (82 items) |
| Asmdef `using` outside the graph | None |
| `UnityEditor` in runtime assemblies | Only inside `#if UNITY_EDITOR` |
| UI `MissionManager`, `Wallet`, Traffic | No code references (comments only) |
| `TODO` / `NotImplemented` | None |
| `AUTOSIM_ADMOB` | UMP now uses `ConsentRequestParameters.Builder` (the property setter is private) |
| `AUTOSIM_IAP` | Targets `com.unity.purchasing` 4.x. Enabling the define on IAP 5 will not compile |

Still open, and not new features:

- `EVT_Traffic_Horn` is raised and has no listener.
- `EVT_World_TimeOfDay` and `EVT_World_DayPhase` are raised. Gameplay reads `ITimeOfDayService` instead.
- `EVT_UI_Repair`, `EVT_UI_Refuel`, and `EVT_UI_BuyUpgrade` are raised when those fields are assigned on `GaragePanel` (**UI → Wire M9 On Open Scene**). Unassigned, the panel still calls the director.
- `OnClickBuyFirstAffordableUpgrade` calls the director because it needs the success bool.
- `SkipRepairWait` sets a save flag. There is no repair timer.
- Noto Sans is not bundled. Package name may still contain `yourstudio`.
- Do not define `AUTOSIM_ADMOB` or `AUTOSIM_IAP` until those packages are installed.

## Earlier tracker

| ID | Item | Status | Notes |
|---|---|---|---|
| C1 | Scene flow (Boot → MainMenu → Garage / Town01) | Implemented / UNVERIFIED | `GameBootstrap`, `SceneFlowService`, stub scene menu |
| C2 | Pause flow + autosave on app pause | Implemented / UNVERIFIED | `PauseService`, `PausePanel`; Save on pause in Boot/GameBootstrap |
| C3 | HUD completeness (no Wallet/MissionManager refs) | Implemented / UNVERIFIED | `DrivingHud` + `HudBinder`; channels + telemetry |
| C4 | GaragePanel catalog / repair / pump prompt | Implemented / UNVERIFIED | Upgrade list + `RefuelPrompt` + `FuelPumpZone` bool channel |
| C5 | EndOfDaySummary panel + day index | Implemented / UNVERIFIED | `DayEndedEventChannel`, save `DayIndex`, schema v2 |
| C6 | Settings panel via SaveService | Implemented / UNVERIFIED | Quality / FPS / scheme / volumes / camera default |
| C7 | Vehicle safety (tip prompt, OOB, grounded motor) | Implemented / UNVERIFIED | Tip 3s + `TipRecoverPrompt`; `VehicleSafetyController`; mid-air motor cut |
| C8 | Create Default Data menus (all SO types) | Implemented / UNVERIFIED | `Tools/AutoSim/Setup/Create Default Data (All)` + domain menus |

## Open follow-ups (not blocking C1–C8)

- Wire Pause / Settings / HUD buttons in Prefabs via Inspector after menus (stubs created).
- Assign URP assets to Quality levels Low/Med/High in Project Settings for true pipeline switch.
- AudioMixer snapshots optional on `PauseService`.
- M8 through M11 are on disk and **UNVERIFIED**. Do not start M12.

## M8 (implemented / UNVERIFIED)

| ID | Item | Status | Notes |
|---|---|---|---|
| M8-1 | Time of day + one directional light | Implemented / UNVERIFIED | No second realtime light |
| M8-2 | Street emissives, no Point Lights | Implemented / UNVERIFIED | Convert menu deletes Point Lights |
| M8-3 | Weather + wet grip | Implemented / UNVERIFIED | Grip via RuntimeVehicleStats |
| M8-4 | Potholes + haptic channel | Implemented / UNVERIFIED | Haptic raised; device vibration consumer not built |
| M8-5 | Ambience zones | Implemented / UNVERIFIED | Silence placeholder clips until real audio |
| M8-6 | Hour / DayPhase channels have no `Raised` listener | Open | HUD and lights read `ITimeOfDayService` |
