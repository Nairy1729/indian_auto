# AutoSim — Project State

Last updated: 2026-10-31 (consolidation audit)

## Current phase

**Code complete M0–M11, UNVERIFIED. Verification ladder pending.**

Known issues: `docs/ISSUES.md`. First hour and catalogues: `docs/HANDOFF.md`.

**Next milestone:** **M12** — do not start until the human marks M11 verified or explicitly waives.

## Completed (verified)

_None._ Human has not confirmed Editor/device checklists for any milestone.

## Completed (UNVERIFIED) — on disk

### M0 — Android build pipeline (this pass — UNVERIFIED)
- `AutoSim.Core.ProjectConfig` (`Assets/_Project/Settings/SO_ProjectConfig.asset` via menu; no passwords in asset).
- **Tools → AutoSim → Setup → Configure Android Player Settings**
- **Tools → AutoSim → Setup → Create Build Profiles** (`Android-Dev` APK / `Android-Release` AAB under `Assets/Settings/Build Profiles/`)
- **Tools → AutoSim → Setup → Build Android-Dev APK** / **Build Android-Release AAB** → `Builds/`
- **Tools → AutoSim → Setup → Validate Project**
- Docs: `docs/BUILD_PIPELINE.md` (keystore backup, menu order, adb, Profiler)

### M0–M7 (prior)
- See prior sections / CHANGELOG. Economy, missions, vehicle, traffic, pedestrians, world tools remain on disk.

### M7.5 Systems Completeness (this session — UNVERIFIED)
1. **Scene flow** — `GameBootstrap`, `SceneFlowService` on `GameServices`, `LoadingScreen`, stub scenes menu (Boot / MainMenu / Garage / Town01_Main).
2. **Pause** — `PauseService` (timeScale + optional AudioMixer snapshots + input block via `VehicleInputBuffer`), `PausePanel` (Resume / Restart Day / Settings / Quit to Menu); autosave on application pause retained.
3. **HUD** — `DrivingHud` + `HudBinder`: speed, gear, fuel/damage bars, wallet/fuel channels, daily/ride/destination, minimap arrow, pause; **no** HUD → `MissionManager` / `Wallet` refs. CAM/horn/recover remain HUD buttons → `TouchVehicleInput`.
4. **GaragePanel** — catalog list (price/owned/locked), buy → Wallet+Unlocks+`RuntimeVehicleStats`, repair → Maintenance; `RefuelPrompt` + `FuelPumpZone` at-pump channel.
5. **EndOfDaySummary** — panel on `DayEndedEventChannel`; day index + best fare + net in save (schema v2).
6. **SettingsPanel** — quality Low/Med/High, FPS 30/60, control scheme, steer sensitivity, music/sfx, camera default — all via `SaveService.PlayerSettingsData`.
7. **Vehicle safety** — tip-over hold default **3s** + `TipRecoverPrompt`; `VehicleSafetyController` OOB → last road point; motor torque zeroed when no wheel grounded.
8. **Create Default Data** — `Tools/AutoSim/Setup/Create Default Data (All)` + per-domain menus; idempotent.

### M11 Monetisation (this session — UNVERIFIED)
- `AutoSim.Monetisation` (Core only). `NullAdProvider` and `NullPurchaseProvider` are the player defaults. `EditorFakeAdProvider` waits 3 seconds in the Editor. `AdMobAdProvider` and `UnityIAPProvider` are wrapped in `AUTOSIM_ADMOB` / `AUTOSIM_IAP` and do not compile until those defines exist.
- Rewarded placements only: DoubleFare, FreeFuel (wallet under the settings threshold), SkipRepairWait. No ad call while a ride is active or speed is above 1 km/h. Frequency cap is on `SO_MonetisationSettings`.
- `remove_ads` sets `RemoveAds` on the save (schema v5). Owned: placements grant the reward and do not call the ad provider.
- Consent screen: privacy link, analytics default off, personalised ads, 18+ gate. Re-opened from Settings. UMP runs only inside `AUTOSIM_ADMOB`.
- Target SDK 36, min SDK 26, Play category Game. `docs/STORE_LISTING.md`, `docs/PRIVACY_POLICY.md`, `docs/RELEASE_CHECKLIST.md`.
- Compile reference to `AutoSim.Monetisation`: **UI only**. The boot object hosts `MonetisationBootstrap`. Economy applies grants through `IRewardGrants` and does not reference the assembly.

### M10 Performance (this session — UNVERIFIED)
- `PerformanceService`: 5 s frame windows; render scale steps of 0.05 down to 0.7 after 10 s over target, back after 30 s headroom. Low-tier devices drop shadow distance, then the mirror, then the minimap, before render scale.
- Android thermal status via `PowerManager`. Severe caps FPS at 30 and disables mirrors. Editor fallback is none.
- `DeviceTierDetector` from RAM / GPU name / core count on first run. Settings quality override persists.
- `ProfilerMarker` on traffic think, pedestrian think, vehicle fixed update, HUD binders, and save.
- Menus: Budget Validator (`docs/budget_report.md`), texture / mesh / audio import audits, build size report (`docs/build_report.md`), Audit M10.
- Debug overlay only in `AUTOSIM_LOGS` builds.

### M9 UI (this session — UNVERIFIED)
- Localization: `strings.csv`, `LocalizationService`, TMP labels. Font steps in `docs/LOCALIZATION.md`.
- Control layout editor per scheme; wheel spring; tilt accelerometer + calibrate; steering assist.
- Tutorial service, 10 steps, skip/resume, save schema v4.
- Main menu screens (one canvas each), credits from `ThirdParty/*/LICENSE`, garage cosmetics, HUD negotiation/stars/radio/weather/compass/minimap, photo mode + MediaStore, loading tips, accessibility, subtitles.
- UI scripts do not reference `MissionManager`, `Wallet`, or Traffic. Negotiation and garage commands are channels. Garage reads `IGarageQuery`.
- Menus under **Tools → AutoSim → UI**.

### M8.5 Differentiation (this session — UNVERIFIED)
- Negotiation on `MissionManager` + `NegotiationCard` (Accept, Counter +15/+30, Insist Meter, Decline, 8 s).
- Six personalities in `Data/Passengers` via **Missions → Create Passenger Personalities**.
- `ReputationSystem` 1–5, `EVT_Economy_RatingChanged`, station/bus spots at rating ≥ 4.
- Horn pulse channel, three `VehicleSpec` horn clips, garage cycle, traffic honk + lane shift, horn-spam rating.
- Street life: max 2 dogs, max 4 hawker clusters, pedestrians step aside within 6 m.
- `RadioService` / Town FM + My Music (`persistentDataPath/Music`), HUD next/prev/off, duck, save station.
- `RearViewMirror` 128×96 @ 15 FPS, Medium/High, Chase/Hood; Medium drops Pedestrians layer.
- `HapticsService` + `HapticsBootstrap`, Settings toggle.
- Empty Diwali set + date window on `WorldSettings`. Save schema v3.
- How to add content without code: `docs/CONTENT_GUIDE.md`.

### M8 World (this session — UNVERIFIED)
- `TimeOfDayService` on `GameServices`: 20 real minutes / day (`WorldSettings`), one directional light, fog, static skybox swap, day/night URP volume weights.
- `StreetLight` + controller: emissive `MaterialPropertyBlock` only; 10% flicker assigned at convert time; no Point Lights.
- `WeatherService`: Clear / Overcast / Rain, pooled rain follow, `_Wetness` global, puddle decals, hood-only windshield overlay.
- Wet grip: `VehicleSpec.WetStiffnessMultiplier` applied on `RuntimeVehicleStats` via `WetRoadGrip` (asset not mutated at runtime).
- `Pothole` / `PotholeField`: impulse + damage tick + `HapticEventChannel`.
- `AmbienceService`: max 2 zone loops, SO clips (silence placeholders).
- Menus under **Tools → AutoSim → World**: Create World Settings, Create Day-Night Volume Profiles, Convert Lights To StreetLight Emissives, Scatter Potholes, Place Ambience Zones From Layout.
- Create Default Data (All) also ensures world SOs and event channels.

## Pending / known gaps

- Human: run M7.5 menus + consolidated checklist below
- URP Quality level assets must be assigned in Project Settings for graphics tiers to swap pipelines
- Pause/Settings button wiring on driving HUD prefab may need Inspector connect after menu scaffold
- FBX optional
- Human must replace `yourstudio` in `SO_ProjectConfig`, create/backup keystore, run M0 Setup menus + Validate (see `docs/BUILD_PIPELINE.md`)
- Full garage cosmetics = M9

## Technical Decisions (M7.5)

| # | Decision | Rationale | Date |
|---|---|---|---|
| 23 | SceneFlow + Pause on GameServices | HUD/menus never Find managers; Core façades | 2026-10-31 |
| 24 | Save schema v2: DayIndex + PlayerSettingsData | Persist settings + end-of-day index | 2026-10-31 |
| 25 | HUD binds FloatEventChannels + telemetry | Avoid Wallet/MissionManager refs in HUD | 2026-10-31 |
| 26 | TipOverHoldSeconds default 3s | Matches auto-recover prompt requirement | 2026-10-31 |
| 27 | Mid-air motor cut via WheelCollider.GetGroundHit | Prevent wheel spin in air | 2026-10-31 |
| 28 | Radio and haptics on GameServices | UI does not reference World or Input implementations | 2026-10-31 |
| 29 | Horn position is a Core channel | Traffic and pedestrians react without referencing Vehicle | 2026-10-31 |
| 30 | Save schema v3 | Haptics, radio index, horn index, rating, decline streak live on settings | 2026-10-31 |
| 31 | Save schema v4 | Locale, layouts, tutorial progress, paint, tilt, UI scale | 2026-10-31 |
| 32 | UI talks to channels and read-only services | No MissionManager, Wallet, or Traffic types in UI scripts | 2026-10-31 |
| 33 | URP render scale applied from World | Core does not reference the URP package | 2026-10-31 |
| 34 | Quality ladder does not change AI or fares | Only scale, shadows, mirror, minimap, and thermal FPS cap | 2026-10-31 |
| 35 | Monetisation asmdef → Core only | UI is the only other compile reference. A Core reference would cycle | 2026-10-31 |
| 36 | Rewards go through IRewardGrants | Economy does not reference Monetisation. Fares and AI are unchanged | 2026-10-31 |
| 37 | Ad SDK and IAP SDK compiled out | Defines stay off until the packages are installed | 2026-10-31 |

## Next Step

1. Human: run `docs/HANDOFF.md` §0, then the verification ladder M1 → M11. Checklists below stay open.
2. Do not start **M12**. Known issues stay in `docs/ISSUES.md`.

---

## M11 Manual Test Checklist (UNVERIFIED)

### Menus
1. **Tools → AutoSim → Release → Create Monetisation Settings**
2. **Tools → AutoSim → Release → Add Monetisation Bootstrap To Boot Scene** — save Boot
3. **Tools → AutoSim → UI → Generate Localization Tables From CSV** (new consent strings)
4. **Tools → AutoSim → Setup → Configure Android Player Settings** — Console shows minSdk 26 and targetSdk 36
5. **Tools → AutoSim → Release → Add Consent And Offer Buttons To Open Scene** on MainMenu, then save
6. **Tools → AutoSim → Release → Capture Store Screenshots** — six PNGs in `docs/store/screenshots`
7. **Tools → AutoSim → Release → Generate Adaptive Icon Placeholders** — adaptive layers only
8. **Tools → AutoSim → Release → Audit M11** — Console PASS
9. Confirm the project still compiles with no AdMob and no Unity Purchasing package

### Play
| # | Test | Pass? |
|---|---|---|
| 1 | First launch shows the consent screen. Continue stays off until the age toggle is on. Analytics starts off | ☐ |
| 2 | Privacy control opens the policy URL. Settings can open the same screen again | ☐ |
| 3 | In the Editor, Double Fare after a completed ride, with the vehicle slower than 1 km/h, waits about 3 seconds and then credits the last fare once | ☐ |
| 4 | The same offer does nothing while a ride is active, and nothing while speed is above 1 km/h | ☐ |
| 5 | Free Fuel is offered only when the wallet is under the settings threshold. It adds litres and does not charge | ☐ |
| 6 | A second rewarded offer inside the frequency gap is refused | ☐ |
| 7 | With `RemoveAds` set on the save, the offer grants immediately and the log shows no `ShowRewarded` | ☐ |
| 8 | A development player build (not the Editor) logs `NullAdProvider` / `NullPurchaseProvider` and still plays | ☐ |

Closed-test upload steps are in `docs/RELEASE_CHECKLIST.md`. Do not add `AUTOSIM_ADMOB` or `AUTOSIM_IAP` until those packages are installed.

---

## M10 Manual Test Checklist (UNVERIFIED)

### Menus (Editor)
1. **Tools → AutoSim → Optimisation → Add Performance Service To Open Scene** on Boot or Town01, then save
2. **Tools → AutoSim → Optimisation → Budget Validator** — read `docs/budget_report.md` (PASS / WARN / FAIL)
3. **Tools → AutoSim → Optimisation → Texture Import Audit & Fix**
4. **Tools → AutoSim → Optimisation → Mesh Import Audit**
5. **Tools → AutoSim → Optimisation → Audio Import Audit**
6. **Tools → AutoSim → Optimisation → Audit M10**
7. A dev or release build writes `docs/build_report.md`

### Device matrix
Run a **20-minute** town drive on each phone. Development build with Autoconnect Profiler for the first 2 minutes, then a release build for the thermal run. Fill `docs/PROFILING_LOG.md`.

| Device | Class | 20 min scene | Watch |
|---|---|---|---|
| Phone A | Primary mid-range (about 4 GB, Snapdragon 6xx class) | Town01, traffic + pedestrians | Stays near 60 FPS; render scale stays 1.0 unless the scene is over budget |
| Phone B | Weaker or hotter SoC | Same route | Low tier drops shadows, then mirror, then minimap, before scale. Scale never goes under 0.7 |

| # | Test | Pass? |
|---|---|---|
| 1 | First launch picks Low, Medium, or High and saves it. Changing quality in Settings survives restart | ☐ |
| 2 | Profiler shows markers `AutoSim.Traffic.Think`, `AutoSim.Pedestrians.Think`, `AutoSim.Vehicle.FixedUpdate`, `AutoSim.UI.HudBinder`, `AutoSim.Save` | ☐ |
| 3 | Dev overlay (`AUTOSIM_LOGS`) shows FPS, frame ms, render scale, traffic, pedestrians, pool counts, memory. Release build has no overlay | ☐ |
| 4 | If frame time stays 20% over target for 10 s, quality steps down. After 30 s of headroom it steps back. Shadow distance never exceeds 50 m | ☐ |
| 5 | On a severe thermal status, FPS caps at 30 and the rear mirror turns off, then restores when the status clears | ☐ |
| 6 | Budget report matches the open scene. Texture audit leaves Android ASTC 6×6, mipmaps on, Read/Write off | ☐ |
| 7 | Neither phone shows a gameplay change (fares, traffic routes, steering) from this milestone | ☐ |

---

## M9 Manual Test Checklist (UNVERIFIED)

Install TextMeshPro (`com.unity.textmeshpro`) if the console asks for `Unity.TextMeshPro`. Generate the Noto font using `docs/LOCALIZATION.md` before judging Hindi.

### Menus
1. **Tools → AutoSim → UI → Generate Localization Tables From CSV**
2. **Tools → AutoSim → UI → Validate Localization** — Console should report no missing keys
3. **Tools → AutoSim → UI → Build All UI Prefabs** — one canvas per prefab under `Prefabs/UI`. Run it twice; the second run must not duplicate prefabs
4. **Tools → AutoSim → UI → Audit M9** — no MissionManager, Wallet, or Traffic hits
5. Open Boot or Town01, add `LocalizationService` if the wire step does not find one, then **Tools → AutoSim → UI → Wire M9 On Open Scene** and save

### Play
| # | Test | Pass? |
|---|---|---|
| 1 | Main menu: Drive, Garage, Settings, Daily Summary, Credits. Credits lists any `Assets/ThirdParty/*/LICENSE` file | ☐ |
| 2 | Settings → Controls → Edit Layout. Drag a HUD control, pinch to scale, it snaps, Reset restores it. Repeat on Wheel and Tilt; each scheme keeps its own layout after restart | ☐ |
| 3 | Wheel scheme: the on-screen wheel steers and springs back. Tilt: dead zone ignores small lean; Calibrate levels the current hold; assist slider 1 makes high speed steer less than assist 0 | ☐ |
| 4 | First launch on DrivingTestTrack or Town01 shows the tutorial. Skip saves completion. A quit mid-way resumes the same step | ☐ |
| 5 | Offer card shows name, greeting in the current language, fare, countdown, portrait tint, and the five negotiation buttons. Stars follow rating | ☐ |
| 6 | Radio, weather/time, and compass stay visible. Minimap updates on Medium/High and hides on Low, leaving the compass | ☐ |
| 7 | Photo mode pauses, orbits, changes FOV and roll, hides the HUD, and writes a PNG under `persistentDataPath/Screenshots`. On device it also appears in Pictures/AutoSim | ☐ |
| 8 | Loading overlay shows a progress bar and rotating EN/HI tips | ☐ |
| 9 | UI scale changes label size. Colour-blind toggle swaps indicator colours to blue/yellow/orange. Haptics toggle still persists. Subtitles show the passenger line, then hide | ☐ |
| 10 | Garage preview spins. Paint and decal change the vehicle without editing `VehicleSpec`. Horn cycle, upgrade list, and repair still work. Hindi locale renders Devanagari after the Noto font is assigned | ☐ |

---

## M8.5 Manual Test Checklist (UNVERIFIED)

### Menus
1. **Tools → AutoSim → Setup → Create Default Data (All)** (personalities, radio, Diwali, horns, street-life prefabs, channels)
2. Open Town01 or the driving test scene, then **Tools → AutoSim → Setup → Add M8.5 Services To Open Scene** and save the scene
3. **Tools → AutoSim → Missions → Mark Premium Pickup Spots** (spots whose name contains station or bus)
4. **Tools → AutoSim → Debug → Audit M8.5** — Console should list assets present. Legacy debug keys in `MissionManager` are the known Input API exception.
5. On the HUD prefab, wire `NegotiationCard` buttons to Accept / Counter15 / Counter30 / Insist Meter / Decline, and `RadioHudButton` to Next / Previous / Off. Wire Settings **OnClickToggleHaptics** and Garage **OnClickCycleHorn**.

### Play
| # | Test | Pass? |
|---|---|---|
| 1 | An offer card shows a personality name, Meter or Flat rupees, and an 8 s countdown | ☐ |
| 2 | Accept starts the ride. Counter sometimes raises the flat fare and sometimes the passenger leaves. Insist Meter switches the offer to the meter. Decline, or waiting 8 s, clears the offer | ☐ |
| 3 | After three declines, the rating drops by about 0.15 (Console log) | ☐ |
| 4 | A completed ride moves the 1–5 rating. Horn spam and collisions pull it down | ☐ |
| 5 | A spot named Station or Bus does not offer until rating ≥ 4 | ☐ |
| 6 | Traffic honks when stuck, when filtering, and shortly after a light turns green. Player horn within 15 m makes a slow vehicle ahead drift sideways if it can | ☐ |
| 7 | Garage horn cycle changes which of the three clips plays. Many horns in one ride lower the post-ride rating | ☐ |
| 8 | At most two dogs; they pause in the road and run from the horn. At most four hawker carts with people beside them. People within 6 m step aside | ☐ |
| 9 | Radio next/prev/off changes Town FM and My Music. Horn and a collision duck the radio. Restart keeps the last station | ☐ |
| 10 | Drop a short `.ogg` or `.mp3` into the My Music folder (see CONTENT_GUIDE) and hear it after restart | ☐ |
| 11 | Rear mirror updates on Medium/High in Chase and Hood, and is dark on Low or Orbit. Market vendor accept blanks it. Medium hides the Pedestrians layer if that layer exists | ☐ |
| 12 | With haptics on, a pothole vibrates the phone (Editor: no vibration, no errors). Settings toggle persists | ☐ |
| 13 | Outside the Diwali window nothing extra spawns. Inside 18 Oct–5 Nov the empty set activates with no errors. Adding a prefab to `SO_Festival_Diwali` shows it without a code change | ☐ |

---

## M8 Manual Test Checklist (UNVERIFIED)

### Menus (open Town01 or DrivingTestTrack first)
1. **Tools → AutoSim → World → Create World Settings**
2. **Tools → AutoSim → World → Create Day-Night Volume Profiles**
3. **Tools → AutoSim → World → Convert Lights To StreetLight Emissives** (Point Lights only; the directional sun stays)
4. **Tools → AutoSim → World → Scatter Potholes** (needs a `RoadPath` in the scene)
5. **Tools → AutoSim → World → Place Ambience Zones From Layout** (needs town zone markers)

### Play
| # | Test | Pass? |
|---|---|---|
| 1 | Exactly **one** realtime directional light; no Point/Spot lights after convert | ☐ |
| 2 | Sun colour/intensity and fog change across the shortened day (20 real minutes default) | ☐ |
| 3 | Night swaps to the static night skybox material; dawn/day/dusk/night phase logs or inspector hour moves | ☐ |
| 4 | Day vs Night volume weights crossfade; Bloom stays low | ☐ |
| 5 | Street emissives and signboards turn on at dusk/dawn/night; about 1 in 10 flickers; no extra lights | ☐ |
| 6 | Weather cycles Clear / Overcast / Rain; rain particles follow the camera; rain audio fades with wetness | ☐ |
| 7 | Road `_Wetness` rises in rain; puddle decals fade in; grip gets looser; `VehicleSpec` asset is unchanged | ☐ |
| 8 | Windshield drops show **only** in Hood camera during rain (CAM / C) | ☐ |
| 9 | Driving over a pothole kicks the suspension, adds a little damage, raises the haptic channel | ☐ |
| 10 | Entering Market / Residential / Highway / Station / Temple zones crossfades at most two loops; one-shots play | ☐ |
| 11 | Device frame time still under **16.6 ms** in rain at night (note in `PROFILING_LOG.md`) | ☐ |

---

## M7.5 Manual Test Checklist (UNVERIFIED)

See consolidated checklist at end of agent response / below by scene.

### Menus to run

1. **Tools → AutoSim → Setup → Ensure Folder Structure**
2. **Tools → AutoSim → Setup → Create Default Data (All)**
3. **Tools → AutoSim → Setup → Create Stub Scenes (Boot/MainMenu/Garage/Town01)**
4. **Tools → AutoSim → Setup → Create Pause/Settings/Loading UI Prefabs**
5. **Tools → AutoSim → Vehicle → Place Auto In Test Track** (if needed)
6. **Tools → AutoSim → Missions → Scaffold Ride Loop On Test Track**
7. **Tools → AutoSim → Economy → Build Economy Test Harness Scene** (pump prompt)
8. **M0 Android (see BUILD_PIPELINE.md):** edit `SO_ProjectConfig` → Configure Android → Create Build Profiles → Validate → optional Dev APK

Prefer Build Profiles scene lists (Android-Dev / Android-Release) over manual EditorBuildSettings once M0 menus have been run.

---

## Earlier checklists

M7 economy checklist still open (☐). See git history for M1–M6.
