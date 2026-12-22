# P0 technical risk report

> **Note added 2026-12-21 (historical record; the text below is unchanged).** This report records the state at P0, measured on 2026-12-17. The production phases are now R0–R7 (GDD §21), so "P1" in the tables below means work that now sits in R1–R3. Statements known to be out of date:
> - **"Cinemachine 3: not installed":** it has been installed and in use since the P1 build (`Docs/ai/ARCHITECTURE.md`).
> - **"Three balance levers ... still need the user's approval":** settled. The rules were redesigned in GDD v2.0 (GDD §25).
> - **"41 EditMode tests":** the count has grown since. Run the tests for the current number.
> - **"Full grey-box loop ... ran end to end (driven by script)":** still true, and still the only kind of run. A script-driven run no longer closes a phase; the hand-played input test listed under open items is now part of the R1 gate.
> - Frame-rate targets live in GDD §19.4. Performance is measured again in a focused build in R3.

> Phase P0 deliverable ([PRODUCTION_ROADMAP.md](../PRODUCTION_ROADMAP.md), P0 "Technical risk tests"). Measured 2026-12-17 on the development machine. Targets come from the roadmap and GDD §19; they are not repeated here.
> **Machine:** AMD Ryzen 7 4800H (16 threads) · NVIDIA GeForce RTX 3050 Laptop GPU (4 GB) · 16 GB RAM · Direct3D 11 · Unity 6000.3.5f2, URP 17.3.
> **All figures are Editor figures.** A player build is normally faster. No player build was made (user instruction).
> Steam Deck testing is out of scope (decision 2026-12-17).

## Summary

| Risk | Result | Verdict |
|---|---|---|
| `OpinionSim` night update for 640 households | Median **0.15 ms** (EditMode perf test) | ✅ Far below the target |
| Save and load round trip | `.lantern` JSON save → load → the next nights match exactly; newer save versions are refused | ✅ Covered by tests |
| Determinism | Same seed → same campaign, across 60 days | ✅ Covered by tests |
| 600 lanterns + 600 houses on screen, night | **14–15 ms per 1080p frame** (about 65–70 fps), including a GPU sync; ~2,700 draw calls | ✅ Passes in the Editor; re-check in a focused Play Mode run |
| Clear-Line Noir look in URP | Hand-written toon shader (3-step ramp, shadow tint, rim, `_Saturation`, emission) + inverted-hull ink outline with distance fade + volumetric searchlight cone | ✅ Works; style test awaits approval |
| NavMesh patrols on open water | Baked NavMesh on the sea; cutters patrol routes; DF boats reach a triangulated position ~300 m away | ✅ Works |
| Full Grey-box loop in Play Mode | Boot → sail → broadcast → Heat → DF boats → seizure → custody → War Room → telegrams → Sunday paper → Day 14 summary | ✅ Ran end to end (driven by script) |

No "can't be done" risk is left open.

## Details

### Simulation
- 41 EditMode tests pass (broadcast formula, word of mouth, fear, Fact Desk, Heat thresholds, election, fraud and ties, registration close, War Room costs, save round trip, determinism, winnable and losable campaigns).
- Balance: see [BALANCE_REPORT.md](BALANCE_REPORT.md). Three proposed balance levers are on by default; the matching GDD changes still need the user's approval.

### Rendering (`Test_LanternStress`, `Test_StyleTest`)
- **How it was measured:** 30 renders of the main camera at 1920×1080 into a render texture, then a pixel read-back to wait for the GPU. The Editor's own frame counter was not usable: with the Editor unfocused it caps Play Mode at 30 fps (33.3 ms), which hides the real cost.
- **SRP Batcher:** the first toon shader borrowed URP Lit's shadow and depth passes (`UsePass`). Those passes use a different material buffer, so the shader could not be SRP-Batcher compatible. The shader now has its own ShadowCaster, DepthOnly and DepthNormals passes. The frame time did not change measurably: the cost is draw calls (forward + outline + shadow per object), not material setup.
- **If frame time becomes a problem later:** merge each house's parts into one mesh, switch lanterns to an instanced emissive mesh (GPU Resident Drawer), or drop the outline pass for distant houses (the outline already fades by distance).

### Fixed during P0 testing
- DF boats gave up the search while still travelling to the broadcast position. The search timer now starts only on arrival.
- The Seize meter measured centre to centre, which two hulls can never reach. It now measures hull to hull.
- Cutters rammed and shoved the Lantern. They now stop alongside.
- Night lighting: the shader's ambient probe and rim light ignored the time of day, so the night sea looked warm grey. Both now follow the lighting.

## Open items (not blockers)
| Item | Why open | When |
|---|---|---|
| Frame time in a focused Play Mode run | Unfocused Editor caps frames; measured by render timing instead | Any time: open `Test_LanternStress`, press Play, read the `[Perf]` line in the Console |
| Full Screen Pass edge detection (Art Bible §13) | Needs a renderer feature on the URP renderer asset (a project setting); the inverted-hull outline covers P0 | P1 lighting pass, with the user's OK |
| Cinemachine 3 | Not installed; a simple `BoatCamera` follows the boat | P1, if the camera needs framing or blends |
| Hand-played input test | The loop was driven by script; keyboard and gamepad bindings exist but weren't pressed by a person | First playtest (see the playtest kit) |
