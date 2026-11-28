# AutoSim — Agent Instructions

## Project identity

**AutoSim** is an original Indian auto-rickshaw driving simulator for Android, built in **Unity 6 LTS** with **URP Mobile**. Domain code lives under `Assets/_Project/Scripts/<Domain>/` behind `AutoSim.<Domain>` assembly definitions. Authoritative facts: `docs/ARCHITECTURE.md`, `docs/PROJECT_STATE.md`, `docs/ROADMAP.md`, `docs/PERFORMANCE_BUDGET.md`, `docs/CHANGELOG.md`, `docs/HANDOFF.md`.

## Non-negotiables

1. **Original assets only** — create or use project-owned / license-safe original content. Do not pull paid Asset Store packs or copyrighted third-party game assets into the project.
2. **Free tools only** — stick to free Unity packages, free OS tooling, and free editor utilities already approved for this repo. Do not require paid plugins or paid DCC licenses for the pipeline.
3. **Mobile performance first** — every feature respects `docs/PERFORMANCE_BUDGET.md` (60 FPS target, draw-call/tris/RAM caps, one realtime directional light, shadow distance ≤ 50 m).
4. **Nothing is verified until the human confirms** — Editor Play Mode, device FPS, and menu outcomes stay **UNVERIFIED** until the human marks them. Agents never claim “done” or “verified” from assumption.
5. **Do not skip milestones** — work the active milestone’s exit criteria only. Do not jump ahead in `docs/ROADMAP.md` unless the human verifies or explicitly waives the current milestone.

## Current phase

**Code complete M0–M11, UNVERIFIED. Verification ladder pending.**

Do **not** start M12 until the human marks M11 verified or explicitly waives. Known issues: `docs/ISSUES.md`.

See `docs/PROJECT_STATE.md` for live status, gaps, and open checklists.

## Architecture summary

From `docs/ARCHITECTURE.md` (do not invent extra rules):

### Domains (`AutoSim.*`)

| Assembly | Responsibility |
|---|---|
| `Core` | Boot, `GameServices`, event channels, pooling, save, `Log` |
| `Vehicle` | Player rickshaw physics & feedback |
| `Input` | Touch schemes & routing |
| `Camera` | Cinemachine rigs |
| `Traffic` | Waypoint AI traffic |
| `Pedestrians` | Crowds, crossings, hailing |
| `Passenger` | Boarding flow |
| `Missions` | Ride loop, fares, daily targets |
| `Economy` | Wallet, fuel, garage, upgrades, unlocks |
| `World` | Time of day, weather, lights, ambience |
| `UI` | HUD, menus, garage, settings |
| `Monetisation` | Rewarded ads, remove-ads IAP, consent. Depends on Core only. Referenced by UI |
| `Editor` | `Tools/AutoSim/...` scaffolding only |

### Asmdef graph (depends on)

- `Core` → Unity modules only (no other `AutoSim.*`)
- `Vehicle`, `Input`, `Traffic`, `Pedestrians`, `World` → `Core`
- `Camera` → `Core`, `Vehicle`
- `Economy` → `Core`, `Vehicle`
- `Passenger` → `Core`, `Pedestrians`, `Vehicle`
- `Missions` → `Core`, `Passenger`, `Economy`, `Vehicle`
- `Monetisation` → `Core`
- `UI` → `Core`, `Monetisation`, `Missions`, `Economy`, `Vehicle`, `Input`, `Passenger`
- `Editor` → runtime domains as needed for scaffolding

Sibling domains do not reference each other unless the graph allows it. Prefer Core event channels to break cycles (e.g. no Vehicle → UI; no Vehicle → Input / Economy).

### Event channels & GameServices

- ScriptableObject channels under `Scripts/Core/Events/` (assets in `Data/Events/`). Producers `Raise`; consumers subscribe in `OnEnable` / unsubscribe in `OnDisable`. Name assets `EVT_<Domain>_<Noun>`.
- `GameServices` registers long-lived services at Boot (`ILog`/`Log`, `ISaveService`, `IObjectPool`, later economy façade). Prefer channels for one-shot signals; services for shared queryable state. Clear/re-register on Boot.

### Scene flow

`Boot` → `MainMenu` → `Garage` / Settings (additive or separate) → `Gameplay` (additive overlays for pause / ride complete). Test scenes under `Scenes/Test` are dev-only.

### Simulation constraints

- **WheelColliders on the player vehicle only**; traffic uses kinematic / transform movers.
- Traffic and pedestrians are **pooled** and **time-sliced** (stagger AI ticks across frames).

## Unity Editor automation convention

All Editor-only work lives in `AutoSim.Editor` under `Tools/AutoSim/...`.

- One menu item = one idempotent, reproducible setup step.
- **Never ask the human to click through the Editor manually** when a `Tools/AutoSim` menu item can create folders, assets, scenes, or wiring.
- Document: menu path, what it creates, what to verify. After the menu runs, the **human** confirms Console clean / assets present / scene playable.
- No gameplay logic under `Editor/`.

## Workflow for every task

1. **Read** `docs/PROJECT_STATE.md` (and relevant architecture / budget / roadmap / handoff docs).
2. **Plan** against the active milestone exit criteria only.
3. **Implement completely** — code, data SO hooks, and Editor menus as needed. Do not leave half-wired systems.
4. **Manual test checklist** — write concrete Editor/device steps the human can run (or use the verify-milestone skill).
5. **Update** `docs/PROJECT_STATE.md` and `docs/CHANGELOG.md` with what landed and **UNVERIFIED** status until human confirmation.

## C# rules

Cursor: `.cursor/rules/unity-csharp.mdc`  
Antigravity / agents: `.agents/rules/unity-csharp.md`

Both apply to `Assets/_Project/Scripts/**/*.cs`. Milestone verification skill: `.agents/skills/verify-milestone/SKILL.md`.
