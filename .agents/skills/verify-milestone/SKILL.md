---
name: verify-milestone
description: Produce a manual Unity/device verification checklist for the current AutoSim milestone and record VERIFIED / FAILED / WAIVED in PROJECT_STATE.md only after human confirmation.
---

# Verify milestone (AutoSim)

Use this skill when the human asks to verify a milestone, prepare a verification pass, or update verification status in `docs/PROJECT_STATE.md`.

## Goal

Produce a concrete **manual** Unity Editor / Android device checklist for the **current** milestone, then record outcomes. Agents **cannot** operate the Unity Editor or device — they prepare steps, menus, and expected results; the **human** runs them and reports back.

## Hard rules

- **Never** mark a milestone or checklist item **VERIFIED** without explicit human confirmation for that item or milestone.
- Do **not** invent pass results from “code looks fine,” compile success, or prior agent claims.
- M0–M7 on disk from parallel agents start as **UNVERIFIED** until the human confirms.
- Prefer existing `Tools/AutoSim/...` menus over asking the human to wire assets by hand.
- Do not start the next roadmap milestone until the current one is **VERIFIED** or the human **WAIVES** it in writing.

## Procedure

1. **Read** `docs/PROJECT_STATE.md` for the active milestone, open checklists, and known gaps. Cross-check exit criteria in `docs/ROADMAP.md` and budgets in `docs/PERFORMANCE_BUDGET.md`.
2. **Assemble the checklist** (table form in `PROJECT_STATE.md`):
   - Numbered tests with clear Pass? column (`☐` until human answers).
   - Ordered **Tools → AutoSim → …** menus to run first (idempotent setup).
   - **Verify after menus** — paths/assets/scenes/events that must exist.
   - Play Mode / harness steps (keys, zones, expected telemetry or UI).
   - Device/build steps when the milestone touches FPS, rendering, or Android (Profiler, draw calls, GC Alloc) per `PERFORMANCE_BUDGET.md`.
3. **Ask the human** to run the checklist and report per-item pass/fail (and any Console errors, FPS, or missing assets).
4. **Record status** in `docs/PROJECT_STATE.md` only from human input:
   - **VERIFIED** — human confirmed the milestone (or listed items) passed.
   - **FAILED** — human reported failures; note failing items and blockers; keep milestone unverified.
   - **WAIVED** — human explicitly waived remaining criteria; document what was waived and why; only then may the next milestone proceed per human direction.
5. Update `docs/CHANGELOG.md` when the human verifies (or waives) — short note of status, not a fake “shipped” claim.

## Status vocabulary

| Status | Who may set it | Meaning |
|---|---|---|
| UNVERIFIED | Default / agent after implementing | On disk; human has not confirmed |
| VERIFIED | Human only (agent records after confirmation) | Checklist passed |
| FAILED | Agent records after human report | Checklist failed; fix before re-verify |
| WAIVED | Human only (agent records after explicit waiver) | Criteria skipped by human decision |

## Output shape

When producing a checklist, include:

1. Milestone id and name  
2. Menus to run (full `Tools/AutoSim/...` paths)  
3. Numbered manual tests (Editor + device as needed)  
4. Assets/scenes/events to spot-check  
5. Exact sentence asking the human to confirm, fail, or waive  

Do not mark VERIFIED in the same turn you only *propose* the checklist.
