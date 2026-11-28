---
trigger: glob
globs: "Assets/_Project/Scripts/**/*.cs"
description: AutoSim C# and mobile performance conventions for _Project scripts
---

# AutoSim C# conventions

Aligned with `docs/ARCHITECTURE.md` and `docs/PERFORMANCE_BUDGET.md`.

## Assemblies & references

- Put code in `Assets/_Project/Scripts/<Domain>/` under asmdef `AutoSim.<Domain>`.
- Respect the asmdef graph: `Core` has no `AutoSim.*` deps; siblings only reference what the graph allows.
- **Never** add Vehicle → Input or Vehicle → Economy (or other forbidden edges). Cross-domain signals go through Core event channels or registered services.
- Editor-only code under `Scripts/Editor/` (`AutoSim.Editor`); menu root **Tools → AutoSim → …**. No gameplay logic in Editor scripts.

## Events & services

- Prefer ScriptableObject event channels over direct cross-domain MonoBehaviour refs.
- Subscribe in `OnEnable`, unsubscribe in `OnDisable`. Assets named `EVT_<Domain>_<Noun>`.
- Long-lived singletons via `GameServices` at Boot (`Log`, save, pools). Do not assume Play-mode leftovers.

## Naming

- Types: PascalCase. Interfaces: `I` + PascalCase. Private fields: `_camelCase`.
- SO assets: `SO_<Type>_<Name>`; prefabs: `PFB_<Category>_<Name>`; constants: `UPPER_SNAKE` for true invariants only.
- Tuning numbers live in ScriptableObjects under `Data/…` — do not hard-code balance when an SO field exists.

## Physics & simulation

- **WheelColliders: player vehicle only.** Traffic: kinematic / transform movers; pooled; time-sliced AI.
- Pedestrians: NavMesh; pooled; time-sliced / LOD AI.
- Keep `FixedUpdate` light; heavy work in staggered Update buckets.

## Performance (hot paths)

- Target 60 FPS; fixed timestep 0.02. No per-frame GC in steady state — no `new`, LINQ, string concat, or boxing in `Update`/`FixedUpdate` hot paths.
- Use Core `Log` wrapper (tagged) instead of raw `Debug.Log` spam.
- Save I/O off the render hotspot; debounce frequent UI/economy events when raising every frame would spam.

## Upgrades / economy boundary

- Upgrades apply via runtime overlays (e.g. `RuntimeVehicleStats`); never mutate `VehicleSpec` assets at runtime.
- Economy may depend on Vehicle; Vehicle must not depend on Economy — write telemetry/multipliers Vehicle already owns, or raise Core events.
