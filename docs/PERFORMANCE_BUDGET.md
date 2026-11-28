# AutoSim — Performance Budget

Primary target device class: **Snapdragon 6xx / 4 GB RAM** Android phone. Stretch: keep headroom for slightly weaker SoCs via quality toggles (M10).

## Frame & timing

| Metric | Budget |
|---|---|
| Target frame rate | **60 FPS** |
| Fixed timestep | **0.02 s** (50 Hz) |
| Max allowed hitch (soft) | &lt; 100 ms; investigate any hitch &gt; 50 ms on device |

## Rendering (URP Mobile)

| Metric | Budget |
|---|---|
| Draw calls (after SRP Batcher) | **&lt; 200** |
| Triangles on screen | **&lt; 350,000** |
| Real-time lights | **1** directional |
| Shadow distance | **50 m** |
| Additional realtime point/spot | **0** in Gameplay (bake / emissive / probes instead) |
| MSAA | Prefer off or 2x only if FPS allows |
| Post-processing | Minimal; no expensive stacks on mid-tier |

## Textures & memory

| Metric | Budget |
|---|---|
| Texture compression | **ASTC 6×6** (Android) |
| Prop / building albedo max | **1024** (prefer 512 where possible) |
| Hero vehicle textures | Up to 1024; atlas where practical |
| UI atlases | Packed; avoid huge unique screens |
| Working set RAM | **&lt; 1 GB** on 4 GB devices (leave OS headroom) |

## Physics & simulation

| Rule | Detail |
|---|---|
| WheelColliders | **Player vehicle only** |
| Traffic | Kinematic rigidbodies or transform movers; **pooled**; **time-sliced** AI ticks |
| Pedestrians | NavMesh agents; **pooled**; time-sliced / LOD AI |
| Collision matrix | Strip unused Layer collision pairs |
| Fixed update work | Keep light; heavy logic in time-sliced Update jobs/buckets |

## CPU / systems

- Traffic + pedestrian updates: stagger across frames (e.g. N agents per frame).
- No per-frame GC in steady state (no new in Update hot paths).
- Audio: voice limits documented; 3D horns capped.
- Save I/O: never on the render hotspot; debounce writes.

## Validation checklist (run each milestone that touches rendering/sim)

1. Device build, not only Editor Game view.
2. Unity Profiler (connected) during busy town drive: FPS, GC Alloc, CPU PlayerLoop.
3. Frame Debugger / Stats: draw calls with SRP Batcher on.
4. Memory Profiler snapshot under load &lt; 1 GB.
5. Record results in `PROJECT_STATE.md` Known Issues or Technical Decisions if budgets slip.

## Non-negotiables

- Do not add a second realtime directional/cascade setup without an M10-reviewed quality tier.
- Do not put WheelColliders on traffic.
- Do not raise shadow distance above 50 m without measuring FPS on the primary phone.
