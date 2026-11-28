# AutoSim — Profiling Log

Record device Profiler / Stats runs here. Target budgets: see `PERFORMANCE_BUDGET.md` (60 FPS, &lt;200 draw calls, &lt;350K tris, &lt;1 GB RAM, shadow 50 m).

## How to capture

1. Development Build + Autoconnect Profiler (or attach Profiler to device).
2. Drive a busy block (traffic + pedestrians) for ≥30 s steady state.
3. Note Unity Stats (Game view) or Frame Debugger draw calls with SRP Batcher on.
4. Fill one row per session; mark milestone (e.g. M5).

## Template (copy a block per run)

```
### Session — YYYY-MM-DD — M?

| Field | Value |
|---|---|
| Device | (e.g. Snapdragon 6xx / 4 GB — model name) |
| Build | Development / Release ; IL2CPP ; ARM64 |
| Scene | (e.g. Town01_Main / DrivingTestTrack) |
| Quality tier | Low / Medium / High (detected vs Settings override) |
| Traffic agents (active) | |
| Pedestrians (active) | |
| Cow present | Y/N |
| FPS (avg / 1% low) | |
| Frame ms (CPU / GPU) | |
| Render scale | 1.00–0.70 |
| Thermal status | none / light / moderate / severe / critical |
| Draw calls (SRP Batcher) | |
| Tris on screen | |
| Batches / SetPass | |
| RAM (working set / Unity Memory Profiler) | |
| GC alloc / frame (steady) | |
| Shadow distance | ≤ 50 m |
| Mirror / minimap | on / stepped off |
| GPU Resident Drawer | On / Off / N/A |
| Occlusion baked | Y/N |
| LOD Groups applied | Y/N |
| Notes / hitches | |
| Pass vs budget? | ☐ Pass ☐ Fail |
| Operator | |
```

## M10 device matrix

Copy the template twice. Each row is one phone, one 20-minute Town01 drive.

| Slot | Device | Duration | Build | Result |
|---|---|---|---|---|
| A — primary mid-range | _model, RAM, GPU_ | 20 min | Release after a short dev Profiler attach | ☐ |
| B — second phone | _model, RAM, GPU_ | 20 min | Release | ☐ |

Record thermal status at 0, 10, and 20 minutes. Note any render-scale or mirror step.

## Log entries

_None yet — UNVERIFIED until human fills first device session._
