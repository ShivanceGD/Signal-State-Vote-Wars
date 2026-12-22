# Status

> The handoff note between AI sessions (and between different AIs). **Update it before you stop working.** Keep it under ~60 lines: replace old content, don't pile it up. Last updated: **2026-12-23**. Branch: `pc-build`.

## The fixed goal (read this first)
- **[SIGNAL_STATE_GDD.md](../SIGNAL_STATE_GDD.md) version 2.0 is the design lock** (2026-12-21). It is the one description of the game to build. Its §25 lists the 37 decisions that made it consistent; §14.4 holds the balance targets; numbers marked † are tuned by the balance bot.
- Why it changed: [reports/DESIGN_AUDIT_AND_REPLAN.md](../reports/DESIGN_AUDIT_AND_REPLAN.md) (the audit of the build and every document against the old GDD).
- **The code has only partly caught up** (R0 brought four cheap rules to v2.0; see below). Where the build differs from GDD v2.0, the GDD is right and the code is the work to do (audit Part 3; `Narrative/INK_CONTRACT.md` lists the story differences).
- The other documents (Bible, narrative, roadmap, audio, art, store, licences, playtest kits) were aligned with GDD v2.0 on 2026-12-21.

## Phase tracker
Plan: GDD §21; details and gates: [PRODUCTION_ROADMAP.md](../PRODUCTION_ROADMAP.md). **When a phase is completed, mark it here and show the user this whole table** (AGENTS.md §8). A phase closes only when the user has played its build.

| Phase | Name | Status |
|---|---|---|
| F, P0, P1 | Foundation, grey-box simulation, first pass at Prologue + Act I | ✅ Built and committed ("p1 completed"). Closed on script-driven runs; open gates carried into R0, R1 and R3 |
| R0 | Truth pass | 🔄 Code and documents done (2026-12-23); **waiting for the user to play the build** before it closes |
| R1 | Prove the loop (grey-box, Days 1–7 played by hand) | ⬜ Not started |
| R2 | The whole campaign as a skeleton | ⬜ Not started |
| R3 | Vertical slice at final quality (the demo; launch date set here) | ⬜ Not started |
| R4 | Acts II–IV | ⬜ Not started |
| R5 | Election Day, Count Night, endings (Alpha) | ⬜ Not started |
| R6 | Alpha → Beta → release candidate | ⬜ Not started |
| R7 | Launch and support | ⬜ Not started |

Marketing is paused until the R3 gate (the store kit and capture tools `StoreMedia` / `TrailerRecorder` are ready for then).

## What exists in the build (all committed except where noted)
- **Simulation** (pure C#, seeded): 640 households, broadcasts, word of mouth, rumours, Fact Desk, Heat, regime AI, War Room (12 actions), election, custody, saves, boat modules, gadgets, crew stations. EditMode tests: 70. Balance bot: Tools > Signal State > Run Balance Bot.
- **Game:** `Boot` (title) → `Core` → `District_FishersReach` + interiors → `UI`. Boat, live broadcasts, patrols and DF boats, seizure and custody, HUD, Composer, War Room, Sunday paper, Day 14 summary, opinion lens (on Tab / M in the build; GDD §16 moves it to L), settings menu.
- **Story:** 13 Ink files for the Prologue and Act I (`Assets/_Game/Narrative/Ink/`), `StoryDirector`, set pieces (cave start, fuel dump, fog chase), Tea Duel.
- **Audio:** 10 music tracks, 19 effects, 2 ambiences, 214 voice lines (AI-made, shipped). Prompts: `Tools/audio/`.
- **Art (2026-12-19, not committed):** procedural Clear-Line Noir art for Fisher's Reach, boats and three interiors; `TimeOfDayLighting`, `SkyDome`. Characters: stand-in figures only (see the figure pass below).
- **Look pass (2026-12-22, not committed; the user asked for it outside the R0 list):** colour-space fix (the palette was reaching the shaders un-linearised, so everything was washed out), new toon lighting, screen-space ink lines (`InkEdges` renderer feature), post-processing (`PP_Base`, `PP_Night`), SMAA + MSAA, longer shadows, banded sky with clouds, sun and stars, bigger sea, lofted boat hulls, rounder trees, more house detail, a modelled boathouse, indoor lighting switch (`_SS_Indoor`). Details: ARCHITECTURE §2, Art Bible §13. Before/after images: `Temp/ClaudeShots/compare_*.png` (not in git). Checked with Edit Mode captures only.
- **Model pass (2026-12-22, not committed):** fixed a hole in both boat hulls (NaN at the stem); island ground is now painted per pixel by the toon shader's island mode (`M_Island`: wet sand, sand, three grass tones, trodden earth round houses, rock); rounded rocks; patchy tiled roofs and a yard per house variant (flagstones, bushes, porch and picket fence / rain barrel and bench / dormer and wood pile); boats gained rigging, fenders, lantern cage, funnel, life rafts and a billowing panelled sail; better pier, dinghies, lamp posts, crates and barrels; ~480 ground-cover objects (bushes, grass clumps, field fences) saved in the district scene. Tools: Tools > Signal State > Art > Rebuild Art Meshes, and > Refresh Island Ground and Cover (repaints and re-scatters without moving houses). **Figure and house pass (2026-12-23, not committed):** six house variants (three shapes × two dressings: lean-to, timber framing, shop awning); every house carries three parts that appear as its colour returns (Art Bible §4.2: laundry line, flowers and chalk, bunting and open shutters; `HouseView.colourDetails`); still stand-in figures: Wren on the Lantern, 33 islanders in the towns, a guard on each cutter (not rigged, not animated); long grass no longer inked (`M_Soft`). Tool: > Upgrade House and Boat Prefabs. **Island pass (2026-12-23, not committed):** each island has its own outline (spits and harbour arms pointing away from the channel, patrol routes and set pieces), rocky ridges, painted lanes joining the houses, a stone quay and market stalls at the pier, a well on a green, one landmark (meeting hall, net loft, windmill; the lighthouse on Lighthouse Point), net racks, beached dinghies, and low grass tussocks. Houses were not moved; the sea NavMesh was rebaked. Tool: > Reshape Islands.

## R0: done in code (2026-12-23), not yet played by the user
- **Save and HUD bugs** and audit §3.4 items 4, 5, 6, 8: an open story scene is saved and resumed (`StoryDirector.WriteSave`); no capture at night or while in custody; gadgets ignore switched-off patrols; the Day 14 summary names the act's own district.
- **Rules at GDD v2.0:** Fact Desk (§6.4: opens Day 14, one check a night, most-heard first, cold after 10 nights), Awareness (§10.1), Heat cools in real time (§6.5; it never cooled before), one Poll Watcher (§4.4). `SimConfig_*` assets reset to the code defaults.
- **House inspection** (§5.4): `HouseInspection` (text) + `HouseInspectPanel` (card beside the pointer, or docked for the house nearest the boat).
- **Builders split:** a full build only creates missing scenes unless "Rebuild everything" is chosen (`SceneBuildChoice`); Tools > Signal State > Rebuild One Scene. **Tunables:** real-time numbers live in `Data/Config/GameplayTuning.asset` (`GameSession.Tuning`); two tests fail if a config asset and the code defaults differ.
- **Also added (user asked):** later influencer talks open the hall / loft / mill rooms (`influencer_room()` in `Systems.ink`, a `// PROPOSAL`); graphics tiers Low / Medium / High (`GraphicsQuality`, Tools > Signal State > Art > Set Up Quality Tiers); boat refit parts for stages 1–3 (`BoatRefitVisuals`); wreck and searchlight-tower models (three wrecks placed at salvage grounds; the tower is a prefab only).

## Checked in Play Mode by script (2026-12-23)
New tape asks before recording over a save · quit mid-day then Continue (same hour, boat place, open story objective) · Continue after Day 14 (summary shows) · Heat cools at the §6.5 rate · house colour follows Support · wake and spray · house card text. Found and fixed: the Prologue started the boat 6 m from the cave rocks, bow-on; the summary listed Foundry Bay.

## Waiting on the user
1. **Play the build** (Days 1–3 are enough) so R0 can close; then R1 starts.
2. **Read GDD §25** and say if any of the 37 decisions should be different.
3. Story sign-off for the `// PROPOSAL` lines in the Ink files (now including where later talks are staged).
4. Rule choices made in R0 to confirm: Heat is kept per district (the GDD says per constituency waters); a Rumour is true half the time, fixed by seed (proposed number); Act I claims go cold 10 nights after the Fact Desk opens.
5. Git LFS (left from Phase F).

## Known problems
- Still not GDD v2.0: no on-foot play, no map, DF boats see, the day ends at 21:00, no Retract / Bury, no Hardline "reopen once", Heat ≥ 70 does not send a cutter or turn towers, Lockdown has no world effect.
- Resuming a save made in the middle of a spoken line continues from the next line.
- Balance (old targets): to be re-run against GDD §14.4 in R1 (the Fact Desk and Awareness rules changed).
- Nobody has played the game by hand. Keyboard input cannot be scripted while the Editor is in the background, so sailing was checked by pushing the boat, not by steering.
- Art: figures have no rig, animation or named cast; only Fisher's Reach has art; no mines, no 3D War Room table, no comic panels, no final UI. The Minimum-spec machine is untested; on the dev laptop the three tiers render in 6.5–7.7 ms at 1080p (little difference: the scene is CPU-bound there).
- The searchlight tower has no behaviour (R2). Salvage flotsam is still two plain crates.
- Wren's hoarse and shaken voice takes are not made; placeholder influencer names remain.

## Next
R1 (prove the loop): on-foot play, the map, the 23:00 day end, then Days 1–7 played by hand against GDD §14.4.
