# AutoSim — Architecture

Original Indian auto-rickshaw driving simulator for Android (Unity 6 LTS, URP Mobile).

## Principles

- Domain code lives in `Assets/_Project/Scripts/<Domain>/` behind assembly definitions `AutoSim.<Domain>`.
- Prefer ScriptableObject event channels over direct cross-domain references.
- Prefer a thin service locator (`GameServices`) for long-lived singleton services (Save, Log, Wallet access at boot).
- No gameplay logic in Editor scripts; Editor only scaffolds scenes, folders, and asset wiring via `Tools/AutoSim/...`.
- Mobile-first: respect `docs/PERFORMANCE_BUDGET.md` on every feature.

## Folder structure

```
Assets/
  _Project/
    Art/
      Characters/
      Environment/{Buildings,Props,Roads,Nature}/
      Vehicles/{AutoRickshaw,Traffic}/
      Materials/
      Textures/
      Shaders/
      UI/
    Audio/{Engine,Horns,Ambience,UI,Music,Mixers}/
    Data/{Vehicles,Fares,Missions,Traffic,Upgrades,Events}/
    Prefabs/{Core,Vehicles,Traffic,Pedestrians,World,UI}/
    Scenes/{Gameplay,Test}/
    Scripts/{Core,Core/Monetisation,Vehicle,Input,Camera,Traffic,Pedestrians,Passenger,Missions,Economy,World,UI,Editor}/
    Settings/
    Localization/
  ThirdParty/
  Plugins/
  StreamingAssets/
```

## System map (domains)

| Assembly | Responsibility | Key types |
|---|---|---|
| `AutoSim.Core` | Boot, services, events, pooling, save, logging | `Boot`, `GameServices`, event channels, `ObjectPool`, `SaveService`, `Log` |
| `AutoSim.Vehicle` | Player rickshaw physics & feedback | `AutoRickshawController`, `WheelVisualSync`, `VehicleAudio`, `VehicleDamage`, `VehicleSpec` (SO) |
| `AutoSim.Input` | Touch schemes & routing | Button / wheel / tilt schemes, `InputRouter` |
| `AutoSim.Camera` | Cinemachine camera rigs | Chase, Hood, Orbit |
| `AutoSim.Traffic` | AI traffic on waypoints | `WaypointNetwork`, `TrafficSpawner`, `TrafficAgent`, `TrafficSignal` |
| `AutoSim.Pedestrians` | Crowds, crossings, hailing | NavMesh agents, hail behaviours |
| `AutoSim.Passenger` | Boarding flow | `PassengerSpot`, `PassengerRequest`, boarding |
| `AutoSim.Missions` | Ride loop | `MissionManager`, `RideMission`, `FareCalculator`, `DailyTarget` |
| `AutoSim.Economy` | Money, fuel, garage | `Wallet`, `Fuel`, `Maintenance`, `Upgrades`, `Unlocks` |
| `AutoSim.World` | Environment simulation | `TimeOfDay`, `Weather`, `StreetLights`, `Ambience`, `RadioService`, `FestivalService`, URP render-scale applier |
| `AutoSim.Monetisation` | Rewarded ads, remove-ads purchase, consent | `IAdProvider`, `IPurchaseProvider`, `ConsentService`, `MonetisationBootstrap`. No Economy or Missions reference. |
| `AutoSim.UI` | HUD and menus | HUD, menus, garage, settings, minimap, photo mode, consent screen. Text via `LocalizationService`. No `MissionManager`, `Wallet`, or Traffic references. |
| `AutoSim.Editor` | Editor automation only | `Tools/AutoSim/...` menu items |

## Assembly definition dependency graph

Scanned from `Assets/_Project/Scripts/**/*.asmdef` `references` arrays (2026-10-31).  
Arrows mean “depends on” (compile-time reference). Package refs listed in parentheses.

```
AutoSim.Core ────────────► (none — Unity modules only; no AutoSim.*)

AutoSim.Vehicle ─────────► Core
AutoSim.Input ───────────► Core  (+ Unity.InputSystem)
AutoSim.Traffic ─────────► Core
AutoSim.Pedestrians ─────► Core
AutoSim.World ───────────► Core  (+ URP)
AutoSim.Camera ──────────► Core, Vehicle  (+ Unity.Cinemachine)
AutoSim.Economy ─────────► Core, Vehicle
AutoSim.Passenger ───────► Core, Pedestrians, Vehicle
AutoSim.Missions ────────► Core, Passenger, Economy, Vehicle
AutoSim.Monetisation ────► Core
AutoSim.UI ──────────────► Core, Monetisation, Missions, Economy, Vehicle, Input, Passenger

AutoSim.Editor ──────────► Core, Vehicle, Input, Camera, UI, World, Traffic,
                           Pedestrians, Economy, Missions, Passenger
                           (+ Cinemachine, Input System, TextMeshPro, URP)
                           [includePlatforms: Editor]
                           Editor does not reference Monetisation. Release menus
                           load that assembly with MonoScript.
```

Rules:

- `Core` never references other `AutoSim.*` assemblies. `AutoSim.Monetisation` is referenced by `AutoSim.UI` only. `MonetisationBootstrap` is placed on the boot object.
- Sibling domains do not reference each other unless the graph above allows it.
- Prefer event channels in `Core` to break cycles (e.g. Vehicle → UI via channels instead of `Vehicle` → `UI`).
- **Never** add Vehicle → Economy or Vehicle → Input.

## Scene flow

```
Boot (optional lightweight) 
  → MainMenu
      → Garage / Settings (additive or separate)
      → Gameplay (city + player + systems)
          → Pause / RideComplete overlays (UI additive)
  → Test scenes under Scenes/Test (dev only; excluded from release builds)
```

- `Gameplay`: persistent city root, player spawn, traffic/pedestrian managers, mission/economy services, HUD.
- `Test/*`: isolated harnesses (vehicle pad, traffic loop, boarding sandbox). Never ship in player builds.
- Additive UI scenes optional; prefer canvas prefabs under `Prefabs/UI` spawned by Boot/UI root unless scene size demands split.

## Event-channel pattern

Location: `Assets/_Project/Scripts/Core/Events/`  
Assets: `Assets/_Project/Data/Events/` (created by Tools/AutoSim menus / `AutoSimEditorPaths`)

```
ScriptableObject channel
  ├── Raise(...) from producers
  └── Raised += / -= from consumers (OnEnable / OnDisable)
```

Full raiser/listener catalogue, CreateAssetMenu list, scripting defines, and settings tiers: `docs/HANDOFF.md` §6–§7 (scanned 2026-10-31).

`CrossingSignalState` is a shared walk flag, not a channel. Traffic writes it. Pedestrians read it. It does not `Raise`.

Conventions:

- Channels are ScriptableObject assets — assign in Inspectors; avoid runtime Find wiring for production paths.
- Producers never hold consumer references.
- Consumers subscribe in `OnEnable`, unsubscribe in `OnDisable`.
- Name assets: `EVT_<Domain>_<Noun>` (e.g. `EVT_Mission_RideCompleted`).
- Keep payloads small (primitives, structs, or lightweight request IDs).

Full SO CreateAssetMenu + default paths: `docs/HANDOFF.md` §6.

## Service locator pattern

`GameServices` (in `Core`) is populated during Boot:

| Service | Owner domain | Notes |
|---|---|---|
| `ILog` / `Log` | Core | Wrappers around `Debug` with tags |
| `ISaveService` | Core | JSON under `persistentDataPath` |
| `IObjectPool` | Core | Prefab pools for traffic/pedestrians/FX |
| Economy façade (later) | Economy | Wallet/Fuel accessed via interface registered at boot |

Rules:

- Register only long-lived, scene-independent services.
- Prefer event channels for one-shot gameplay signals; use services for state that many systems query.
- Clear / re-register on Boot; never assume Editor Play-mode leftovers.

## Naming conventions

| Kind | Pattern | Example |
|---|---|---|
| Runtime scripts | PascalCase, no Hungarian | `AutoRickshawController.cs` |
| Interfaces | `I` + PascalCase | `ISaveService` |
| ScriptableObjects | Noun + purpose | `VehicleSpec`, `FareTable` |
| SO assets | `SO_<Type>_<Name>` | `SO_Vehicle_BajajRE` |
| Event assets | `EVT_<Domain>_<Name>` | `EVT_Economy_WalletChanged` |
| Prefabs | `PFB_<Category>_<Name>` | `PFB_Vehicle_PlayerRickshaw` |
| Scenes | PascalCase | `Gameplay`, `MainMenu` |
| asmdefs | `AutoSim.<Domain>` | `AutoSim.Vehicle` |
| Private fields | `_camelCase` | `_wheelRadius` |
| Serialized tuning | public or `[SerializeField]` with clear names | `maxSteerAngle` |
| Constants | `UPPER_SNAKE` only for true invariants | `MAX_PASSENGERS` |

## Editor automation (`Tools/AutoSim`)

All Editor-only code lives in `Assets/_Project/Scripts/Editor` (`AutoSim.Editor`).

- Menu root: **Tools → AutoSim → …**
- Top-level groups on disk: **Setup**, **Vehicle**, **World**, **Traffic**, **Pedestrians**, **Missions**, **Economy**, **UI**, **Optimisation**, **Release**, **Debug**.
- M0 Android: **Setup → Configure Android Player Settings**, **Create Build Profiles**, **Build Android-Dev APK**, **Build Android-Release AAB**, **Validate Project** (see `docs/BUILD_PIPELINE.md`).
- One menu item = one reproducible setup step (folders, prefabs, scenes, data SOs).
- Menu items must be idempotent where practical (safe to run twice).
- After running a menu item, the human verifies in the Editor (Console clean, assets present, scene opens).
- Agents document: **menu path**, **what it creates**, **what to verify**. Agents never assume Editor state without human confirmation.
- Never put runtime gameplay code under `Editor/`.
- Full menu table + recommended order: `docs/HANDOFF.md` §5.

## Data & tuning

- Vehicle, fare, mission, traffic, and upgrade numbers live as ScriptableObjects under `Assets/_Project/Data/...`.
- Do not hard-code balance numbers in MonoBehaviours when an SO field exists.
- Localization strings under `Assets/_Project/Localization/` (EN + HI from M9).

## Related docs

- `docs/PROJECT_STATE.md` — code complete M0–M11, UNVERIFIED
- `docs/CONTENT_GUIDE.md` — personalities, radio stations, festival sets
- `docs/LOCALIZATION.md` — EN/HI CSV, TMP Noto font steps
- `docs/ROADMAP.md` — milestones M0–M12
- `docs/PERFORMANCE_BUDGET.md` — device targets
- `docs/HANDOFF.md` — menus, SO catalog, first hour, verification ladder
- `docs/ISSUES.md` — known issues
- `docs/CHANGELOG.md` — shipped changes per milestone
