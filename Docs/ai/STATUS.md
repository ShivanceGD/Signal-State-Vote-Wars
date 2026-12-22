# Status

> The handoff note between AI sessions (and between different AIs). **Update it before you stop working.** Keep it under ~60 lines: replace old content, don't pile it up. Last updated: **2026-12-23**. Branch: `pc-build`.

## The fixed goal (read this first)
- **[SIGNAL_STATE_GDD.md](../SIGNAL_STATE_GDD.md) version 2.0 is the design lock** (2026-12-21). It is the one description of the game to build. Its §25 lists the 37 decisions that made it consistent; §14.4 holds the balance targets; numbers marked † are tuned by the balance bot.
- Why it changed: [reports/DESIGN_AUDIT_AND_REPLAN.md](../reports/DESIGN_AUDIT_AND_REPLAN.md) (the audit of the build and every document against the old GDD).
- **The code has not caught up.** No game code was changed for GDD v2.0. Where the build differs from GDD v2.0, the GDD is right and the code is the work to do (audit Part 3; `Narrative/INK_CONTRACT.md` lists the story differences).
- The other documents (Bible, narrative, roadmap, audio, art, store, licences, playtest kits) were aligned with GDD v2.0 on 2026-12-21.

## Phase tracker
Plan: GDD §21; details and gates: [PRODUCTION_ROADMAP.md](../PRODUCTION_ROADMAP.md). **When a phase is completed, mark it here and show the user this whole table** (AGENTS.md §8). A phase closes only when the user has played its build.

| Phase | Name | Status |
|---|---|---|
| F, P0, P1 | Foundation, grey-box simulation, first pass at Prologue + Act I | ✅ Built and committed ("p1 completed"). Closed on script-driven runs; open gates carried into R0, R1 and R3 |
| R0 | Truth pass | 🔄 In progress: documents done; code items below not started |
| R1 | Prove the loop (grey-box, Days 1–7 played by hand) | ⬜ Not started |
| R2 | The whole campaign as a skeleton | ⬜ Not started |
| R3 | Vertical slice at final quality (the demo; launch date set here) | ⬜ Not started |
| R4 | Acts II–IV | ⬜ Not started |
| R5 | Election Day, Count Night, endings (Alpha) | ⬜ Not started |
| R6 | Alpha → Beta → release candidate | ⬜ Not started |
| R7 | Launch and support | ⬜ Not started |

Marketing is paused until the R3 gate (the store kit and capture tools `StoreMedia` / `TrailerRecorder` are ready for then).

## What exists in the build (all committed except where noted)
- **Simulation** (pure C#, seeded): 640 households, broadcasts, word of mouth, rumours, Fact Desk, Heat, regime AI, War Room (12 actions), election, custody, saves, boat modules, gadgets, crew stations. EditMode tests: 58. Balance bot: Tools > Signal State > Run Balance Bot.
- **Game:** `Boot` (title) → `Core` → `District_FishersReach` + interiors → `UI`. Boat, live broadcasts, patrols and DF boats, seizure and custody, HUD, Composer, War Room, Sunday paper, Day 14 summary, opinion lens (on Tab / M in the build; GDD §16 moves it to L), settings menu.
- **Story:** 13 Ink files for the Prologue and Act I (`Assets/_Game/Narrative/Ink/`), `StoryDirector`, set pieces (cave start, fuel dump, fog chase), Tea Duel.
- **Audio:** 10 music tracks, 19 effects, 2 ambiences, 214 voice lines (AI-made, shipped). Prompts: `Tools/audio/`.
- **Art (2026-12-19, not committed):** procedural Clear-Line Noir art for Fisher's Reach, boats and three interiors; `TimeOfDayLighting`, `SkyDome`. Characters: stand-in figures only (see the figure pass below).
- **Look pass (2026-12-22, not committed; the user asked for it outside the R0 list):** colour-space fix (the palette was reaching the shaders un-linearised, so everything was washed out), new toon lighting, screen-space ink lines (`InkEdges` renderer feature), post-processing (`PP_Base`, `PP_Night`), SMAA + MSAA, longer shadows, banded sky with clouds, sun and stars, bigger sea, lofted boat hulls, rounder trees, more house detail, a modelled boathouse, indoor lighting switch (`_SS_Indoor`). Details: ARCHITECTURE §2, Art Bible §13. Before/after images: `Temp/ClaudeShots/compare_*.png` (not in git). Checked with Edit Mode captures only.
- **Model pass (2026-12-22, not committed):** fixed a hole in both boat hulls (NaN at the stem); island ground is now painted per pixel by the toon shader's island mode (`M_Island`: wet sand, sand, three grass tones, trodden earth round houses, rock); rounded rocks; patchy tiled roofs and a yard per house variant (flagstones, bushes, porch and picket fence / rain barrel and bench / dormer and wood pile); boats gained rigging, fenders, lantern cage, funnel, life rafts and a billowing panelled sail; better pier, dinghies, lamp posts, crates and barrels; ~480 ground-cover objects (bushes, grass clumps, field fences) saved in the district scene. Tools: Tools > Signal State > Art > Rebuild Art Meshes, and > Refresh Island Ground and Cover (repaints and re-scatters without moving houses). **Figure and house pass (2026-12-23, not committed):** six house variants (three shapes × two dressings: lean-to, timber framing, shop awning); every house carries three parts that appear as its colour returns (Art Bible §4.2: laundry line, flowers and chalk, bunting and open shutters; `HouseView.colourDetails`); still stand-in figures: Wren on the Lantern, 33 islanders in the towns, a guard on each cutter (not rigged, not animated); long grass no longer inked (`M_Soft`). Tool: > Upgrade House and Boat Prefabs. **Island pass (2026-12-23, not committed):** each island has its own outline (spits and harbour arms pointing away from the channel, patrol routes and set pieces), rocky ridges, painted lanes joining the houses, a stone quay and market stalls at the pier, a well on a green, one landmark (meeting hall, net loft, windmill; the lighthouse on Lighthouse Point), net racks, beached dinghies, and low grass tussocks. Houses were not moved; the sea NavMesh was rebaked. Tool: > Reshape Islands.

## R0: what is left (in order)
1. ~~Fix the four save and HUD bugs~~ done 2026-12-23 (see below). Still open from audit §3.4: items 4, 5, 6, 8.
2. Split the scene builders so a rebuild no longer wipes hand edits; move MonoBehaviour tunables into config assets; add a test that the config asset equals the C# defaults.
3. Bring config and code to GDD v2.0 where it is cheap and R1 needs it: Fact Desk (§6.4), Awareness (§10.1), Heat decay (§6.5), one Poll Watcher (§4.4).
4. Add house inspection (R1's gate needs it).

**Done in R0:** save and HUD bugs (2026-12-23, not committed, **not yet played**): quitting mid-day saves the hour and the boat's place (`CampaignRunner.SaveNow`); Continue after Day 14 shows the summary at once; New tape asks before recording over a save; the HUD shows "Day 14 · END" when the slice is over. Documents aligned with GDD v2.0 (2026-12-21). Jam content deleted through the Unity Editor (2026-12-22, 839 tracked files: scenes, scripts, third-party art, the warship model and election clip-art); build list is now the seven `_Game` scenes with `Boot` first; compile clean, EditMode 56/56. Details: `ASSET_LICENSES.md` "Removed".

## Waiting on the user
1. **Read GDD §25** and say if any of the 37 decisions should be different.
2. **Commit and push** the work since "p1 completed" (art pass, capture tools, the audit, GDD v2.0, the aligned documents, the jam removal).
3. Git LFS (left from Phase F).
4. Story sign-off for the remaining `// PROPOSAL` lines in the Ink files (the Jammer at Refit I is now settled by GDD §7.7).

## Known problems
- The build does not match GDD v2.0 yet: no on-foot play, no house inspection or map, Heat resets at dawn, DF boats see, the day ends at 21:00, the Fact Desk checks every claim every night from night 1, Awareness sits near 100.
- Balance (old rules): one strategy always wins, lying never pays, the capital is optional. To be re-run against GDD §14.4 in R1.
- Nobody has played the game by hand; every check so far was a script driving Play Mode. The only run since the audit is the EditMode test suite (2026-12-22).
- Re-running `P0SceneBuilder` or the P1 builder regenerates scenes and prefabs: hand edits are lost.
- Wren's hoarse and shaken voice takes are not made; placeholder influencer names remain.
- Look pass, not yet checked: Play Mode (camera blends, indoor switch, lit porch lanterns), `Mobile_RPAsset`, `Test_*` scenes. Island pass checked in Edit Mode captures and by NavMesh path queries only, not by sailing; about 920 props on the islands. Figures are still meshes: no rig, no animation, no named cast. Colour-return details were checked in an Edit Mode preview only. **Island follow-up (2026-12-23, not committed):** rock strata and boulders on the arms; colliders on the landmark prefabs; `Int_Landmarks` scene (spots `hall`, `mill`, `loft`, known to `InteriorDirector` and in the build list, **used by no story scene yet**); wake and spray on all three boat prefabs (`BoatFoam`, seen only in Edit Mode previews). Render cost measured in Edit Mode on an RTX 3050 Laptop / Ryzen 7 4800H, PC quality: 6–8 ms at 1080p, 8–11 ms at 1440p (camera render only, no game scripts or UI); the GDD §19.4 Minimum machine is untested and no quality tiers exist yet.

## Next
Continue R0 from the list above: item 2 (builders), then the other audit §3.4 bugs (4, 5, 6, 8).
