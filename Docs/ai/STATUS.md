# Status

> The handoff note between AI sessions (and between different AIs). **Update it before you stop working.** Keep it under ~60 lines: replace old content, don't pile it up. Last updated: **2026-12-17**. Branch: `pc-build`.

## Phase tracker
Details and exit gates: [PRODUCTION_ROADMAP.md](../PRODUCTION_ROADMAP.md). **When a phase is completed, mark it here and show the user this whole table** (AGENTS.md §8).

| Phase | Name | Status |
|---|---|---|
| F | Foundation | 🔄 In progress: waiting on the user (asset sources, LFS, commit) |
| P0 | Pre-production | ⬜ Not started |
| P1 | Vertical slice | ⬜ Not started |
| P2 | Funding and announce (overlaps P1) | ⬜ Not started |
| P3 | Production (M1–M5, ends at Alpha) | ⬜ Not started |
| P4 | Alpha → Beta → Release Candidate | ⬜ Not started |
| P5 | Launch | ⬜ Not started |
| P6 | Post-launch support | ⬜ Not started |

## Done in Phase F
- AI workflow: `AGENTS.md`, `CLAUDE.md`, `Docs/ai/`, token guards, `.mcp.json`; MCP for Unity embedded in `Packages/`.
- **Code skeleton:** `Assets/_Game/Scripts/{Core,Simulation,Broadcast,Boat,Regime,Narrative,UI,Editor}` with one assembly per area (`SignalState.*`); `Assets/_Game/{Data,Art,Audio,Scenes}`; EditMode tests in `Assets/Tests/EditMode`.
- **First code:** `SimRandom` (seeded, saveable random numbers for the simulation; 6 passing tests), `GameInfo` (version label).
- **Code map:** `CodeMapGenerator` rewrites `Docs/ai/CODEMAP.md` after every compile (menu: Tools > Signal State > Generate Code Map).
- **Build script** (not run, by the user's request): Tools > Signal State > Build > Windows (Development | Release); output in `Builds/` (git-ignored).
- **Project settings:** product name "Signal State", ID `com.ShivanceGames.SignalState`, version 0.0.1, Windows 64-bit, Mono backend (IL2CPP is installed for release builds later).
- **Licence audit:** `Docs/ASSET_LICENSES.md`.
- Deleted `HuggingFaceTextToSpeech.cs` (unused; API-key field). No secrets found anywhere in git history.
- Deleted unused clutter (362 files incl. `.meta`): TMP examples, template readme, 3 unused house packs, WhatsApp clips, Medieval Props demo scenes. Nothing referenced them; compile and tests still pass.

## Waiting on the user (Phase F exit gate)
1. **Asset sources:** fill in the 🔴 rows of `Docs/ASSET_LICENSES.md` (boats, barrel, rings, environment, menu art, sound effects, remove.bg images, Sketchfab house licences, Asset Store proof).
2. **Git LFS:** git-lfs 3.7.1 is installed, but turning on LFS for existing binaries rewrites how they're stored (and uses GitHub LFS quota), so it needs the user's OK.
3. **Commit:** nothing committed yet (user said "not yet"); review the auto-modified `.mat` files and `UniversalRenderPipelineGlobalSettings.asset` first.

## Known problems
- **Cannot ship** (used by the jam levels; replace during P0): the real aircraft-carrier model set in `Assets/textures/`, the demo font, the US election clip-art, the ElevenLabs clips.
- Jam bugs: ARCHITECTURE §1. `ClampUIWithinSafeArea` is still used by the MainMenu scene and `Canvas 1.prefab` (remove when the UI is rebuilt).
- Input stays on "both" systems until `BoatController` is rewritten in P0 (it uses the old `Input` class).

## Next (after the user's answers)
1. Phase F exit-gate checklist (roadmap).
2. P0: art style test scene (Art Bible §15); `OpinionSim` + `ElectionSystem` in pure C# with tests; Fisher's Reach blockout in the Editor.
