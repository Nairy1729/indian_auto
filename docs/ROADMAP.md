# AutoSim — Roadmap

Milestones are sequential. Do not start the next milestone until the current milestone’s exit criteria are met and marked verified in `docs/PROJECT_STATE.md`.

## M0 — Project setup & build pipeline

**Goal:** Reproducible project skeleton, folders, asmdefs, Editor tools entry points, Android build path.

**Exit criteria:**
- `_Project` folder tree exists (Art, Audio, Data, Prefabs, Scenes, Scripts domains, Settings, Localization).
- Asmdefs `AutoSim.*` created with dependency graph per `ARCHITECTURE.md`.
- At least one `Tools/AutoSim/...` menu item runs and is documented.
- Empty `Gameplay` + one `Test` scene exist.
- Android build settings configured (IL2CPP or project-chosen backend documented, ARM64, orientation, company/product).
- Development APK or Build Report path documented; human can trigger a device/build attempt.
- `PROJECT_STATE.md` updated; `CHANGELOG.md` M0 entry filled after verification.

## M1 — Grey-box driving prototype on device at 60 FPS

**Goal:** Drive a placeholder rickshaw on a flat/grey-box strip on the mid-range phone at ~60 FPS.

**Exit criteria:**
- Player vehicle with WheelColliders; basic accel/brake/steer via one input scheme.
- Chase camera follow.
- Grey-box ground + barriers; no city kit yet.
- Profiler / device: sustained ~60 FPS on target phone; budgets in `PERFORMANCE_BUDGET.md` not grossly violated.
- Recover-from-stuck optional stub OK; full recover deferred to M2 if needed.

## M2 — Real auto model, suspension, audio, 3 cameras, recover button

**Goal:** Presentable player vehicle loop.

**Exit criteria:**
- Authored (or licensed-safe original) auto-rickshaw mesh + WheelVisualSync.
- Suspension feel tuned via `VehicleSpec` SO.
- Engine/horn audio basics.
- Cinemachine: Chase, Hood, Orbit switchable.
- On-screen Recover button resets upright nearby.
- Still within performance budget on device.

## M3 — Modular Indian building kit + town grey-box

**Goal:** Driveable town footprint with modular buildings.

**Exit criteria:**
- Modular building/prop kit under `Art/Environment`.
- Grey-box (or kit-blocked) town loop with roads navigable by player.
- Occlusion / batching-friendly layout notes captured.
- Draw-call and tris budgets checked on a town drive-through.

## M4 — Traffic system

**Goal:** Other vehicles on a waypoint network.

**Exit criteria:**
- `WaypointNetwork`, `TrafficSpawner`, `TrafficAgent`, basic `TrafficSignal` or stop logic.
- Traffic kinematic, pooled, time-sliced updates.
- Player can drive among traffic without catastrophic collisions/physics spikes.
- Pool counts and spawn radii documented in Data SOs.

## M5 — Pedestrians, crossings, hailing, first optimisation pass

**Goal:** Living sidewalks + hail affordance; first optimisation.

**Exit criteria:**
- NavMesh pedestrians, crossings behaviour.
- Hail gesture/spot visible to player.
- First optimisation pass: LOD, batching, pool sizes, shadow distance verified at 50 m.
- Device FPS still on target in busy block.

## M6 — Passenger system + ride missions + fares

**Goal:** Core fantasy loop — pick up, drop off, earn fare.

**Exit criteria:**
- `PassengerSpot`, `PassengerRequest`, boarding/alighting.
- `MissionManager`, `RideMission`, `FareCalculator`, `DailyTarget` stubs functional.
- HUD shows destination / fare / progress.
- One complete ride loop playable on device.

## M7 — Economy, fuel, damage, garage, upgrades, save/load

**Goal:** Meta-progression between rides.

**Exit criteria:**
- Wallet, Fuel, Maintenance, Upgrades, Unlocks.
- Garage UI for inspect/upgrade.
- VehicleDamage affects handling or costs.
- `SaveService` persists wallet, unlocks, upgrades across sessions.
- Cheat-resistant enough for soft currency (no online anti-cheat required).

## M8 — Day/night, rain, lighting, audio ambience

**Goal:** Atmosphere pass.

**Exit criteria:**
- `TimeOfDay`, `Weather` (at least clear + rain), `StreetLights`, ambience beds.
- Single real-time directional light retained; other lights baked/mixed within budget.
- Night + rain still meet FPS target on device.

## M9 — UI/UX polish, control editor, tutorial, EN+HI localisation

**Goal:** Ship-ready UX and language support.

**Exit criteria:**
- HUD/Menus/Garage/Settings polish.
- Control scheme picker/editor (buttons / wheel / tilt).
- First-run tutorial.
- English + Hindi strings via Localization.
- Accessibility basics (readable HUD scale).

## M10 — Deep optimisation on 2 devices

**Goal:** Harden performance beyond the primary phone.

**Exit criteria:**
- Profiled on primary mid-range + second Android device.
- Draw calls &lt; 200 (SRP Batcher), tris &lt; 350K on screen, RAM &lt; 1 GB under load.
- Known spikes documented with mitigations.
- Quality tiers documented if dual-tier needed.

## M11 — Rewarded ads + remove-ads IAP, privacy policy, store assets, closed test

**Goal:** Soft-launch commercial readiness.

**Exit criteria:**
- Rewarded ads integrated (non-blocking to core loop).
- Remove-ads IAP.
- Privacy policy URL and store listing assets.
- Closed track test uploaded; crash-free session rate acceptable to team.

## M12 — Release

**Goal:** Public store release.

**Exit criteria:**
- Production signing, final version code/name.
- Store listing live (or submitted pending review).
- `CHANGELOG.md` release notes; `PROJECT_STATE.md` marks M12 complete (verified).
- Handoff doc updated for post-launch hotfixes.
