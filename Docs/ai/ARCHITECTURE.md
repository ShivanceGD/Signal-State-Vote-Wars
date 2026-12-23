# Architecture

> What the code is today and what it is becoming. Update this when a system, folder or assembly is added, removed or reshaped. Rules: [AGENTS.md](../../AGENTS.md). Planned systems: [GDD §19](../SIGNAL_STATE_GDD.md#19-technical-design).
> Updated 2026-12-22. **The production phases are now R0–R7** (GDD §21, `Docs/PRODUCTION_ROADMAP.md`). "P0" and "P1" below are the old, closed phases; the planned systems in §2 are built as grey-box in R2.

## 1. The game-jam prototype (removed)
The repository began as a jam game, "Vote Wars": main menu, three levels, one boat, houses that flipped a coin, patrol boats, a timer. Its scenes, scripts and third-party art were **deleted on 2026-12-22** (GDD §19.3; they remain in git history up to commit "p1 completed"). Nothing in `Assets/_Game` used them. Only ideas were carried over: how the boat handles, patrols on a NavMesh, pickups at sea.

`Assets/` now holds only `_Game/`, `Tests/`, `Settings/` (URP assets), `TextMesh Pro/` and `InputSystem_Actions.inputactions`. The build list is the seven `_Game` scenes, `Boot` first.

## 2. Target: the PC game (GDD §19.2)
**Status (P0 grey-box, 2026-12-17):** assemblies `SignalState.Core` → `Simulation`; `.Simulation` (pure C#, no engine references); `.Broadcast`, `.Boat` (+ Input System), `.Regime` (+ Broadcast), `.Narrative` (empty), `.UI` (UI Toolkit), `.Editor`; tests `SignalState.Tests.EditMode`. Per-type detail: [CODEMAP.md](CODEMAP.md).
- **Simulation** (`Simulation/`): `Model/` (state DTOs with public fields, JsonUtility-saveable), `Config/` (`SimConfig` + per-system configs; defaults mirror the GDD), `Systems/` (`IslandGenerator`, `BroadcastResolver`, `OpinionSim`, `FactDesk`, `ReachModel`), `Election/` (`ElectionSystem`), `Regime/` (`RegimeAI`), `Campaign/` (`Campaign` facade: day actions, War Room `Order`, `EndDay`), `Bot/` (`BalanceBot` + strategies).
- **Unity side:** `GameSession` (ScriptableObject, replaces static singletons) holds the `CampaignRunner` (Core scene: clock, broadcasts, nights, autosave). `HouseView`/`HouseRegistry`/`BroadcastStation` (Broadcast), `LanternBoatController`/`WindSystem`/`BoatCamera` (Boat), `PatrolAI`/`DFBoat` (Regime), `HudPanel`/`ComposerPanel` (radio-desk strip, live airing)/`WorldOverlay` (seat labels, floating numbers)/`WarRoomPanel`/`DebugOverlay` + `Assets/_Game/UI/GameUI.uxml|uss` (UI), `TimeOfDayLighting`, `WorldLabel` (registered in `GameSession`), `SaveSystem`, `SimConfigAsset` (Core).
- **Editor tools:** `P0SceneBuilder` (Tools > Signal State > P0 > Build Grey-box Scenes: prefabs, materials, scenes; asks before replacing anything, see the R0 status below), `HouseholdAuthoring`, `SimConfigAssetCreator`, `BalanceBotRunner`, `CodeMapGenerator`, `BuildScript`.
- **Shaders** (`Assets/_Game/Art/Shaders/`): `SignalState/Toon` (two-step ramp, tinted shadow, `_Saturation`, rim, vertex colour, night-only emission, own shadow/depth/normals passes; no outline pass), `SignalState/Water`, `SignalState/Sky` (three bands, flat clouds, sun/moon disc, stars), `SignalState/LightCone`, and `Hidden/SignalState/InkEdges` (all ink lines: a full-screen depth + normals edge pass, added to `Settings/PC_Renderer` as the renderer feature "InkEdges" with `M_InkEdges`). Globals: `TimeOfDayLighting` sets `_SS_Night`, `_SS_SkyTop/Mid/Horizon`, `_SS_Cloud`, `_SS_SunDisc`, `_SS_SeaDay/Deep/Night`; `InteriorDirector` sets `_SS_Indoor` (1 while an interior is on screen: rooms ignore the sun and outdoor ambient); `SettingsApplier` sets `_SS_OutlineReduce`.
- **Colour space:** the project is linear; palette colours are authored in sRGB. The Toon shader converts vertex colours, and scripts pass `.linear` to `Shader.SetGlobal*` and to `[HDR]` emission colours. Forgetting this washes the picture out.
- **Post-processing:** `Art/PostFX/PP_Base` is the default volume profile of `Settings/PC_RPAsset` (neutral tonemapping, bloom, colour adjustments, vignette). `PP_Night` sits on the district's global Volume `PostFX_Night`, whose weight `TimeOfDayLighting` drives. Cameras: post-processing on, SMAA; the pipeline asset uses HDR grading, MSAA 4x and a 180 m shadow distance. `Mobile_RPAsset` is unchanged.
- **Art generators (Editor):** `ArtKit` (mesh builder plus houses in six variants, colour-return details, stand-in figures, shaped island terrain with lanes, town landmarks, foam, props, boats, lighthouse), `FishersReachArt` (art materials, prop prefabs in `Prefabs/Art/`, island terrain and set dressing), `InteriorArt` (room shells and furniture). Boat foam: `FishersReachArt.AddBoatFoam` puts Wake and Spray particle systems on a boat prefab; `Boat/BoatFoam` (runtime, look only) sizes the wake and switches the spray by speed. Landmark rooms: `VerticalSliceBuilder.BuildLandmarkInteriors` builds `Int_Landmarks` (spots `hall`, `mill`, `loft`). Meshes are saved to `Data/Meshes/Art/`; the scene builders place them, so a rebuild regenerates them. **Tools > Signal State > Art > Rebuild Art Meshes** (`ArtKit.RebuildAll`) regenerates every art mesh in place without touching scene layout. **Island ground:** terrain meshes carry masks, not colours, in their vertex colour (`ArtKit.TerrainMask`: r = distance inland, g = wear near houses); material `M_Island` (`_TerrainMode` on `SignalState/Toon`) paints the ground per pixel. Interiors keep `M_Terrain`. **Tools > Signal State > Art > Refresh Island Ground and Cover** (`FishersReachArt.RefreshIslands`) repaints the masks and re-scatters each island's `GroundCover` child (bush, grass and fence prefabs in `Prefabs/Art/`); safe to re-run. House yards are part of the house Body mesh, so they grey and bloom with the household.
- **Scenes now:** `Boot` → loads `Core`, `UI`, `District_FishersReach` additively. `Test_StyleTest`, `Test_LanternStress` are Editor-only. Camera is a simple chase `BoatCamera` that turns with the boat (no Cinemachine yet). Broadcasts are live: `BroadcastStation.StartAir` → timer → `AirEnded(result, per-house deltas)`; seizure or night cancels.

**Status (P1 build side, 2026-12-18):**
- **Narrative** (`SignalState.Narrative`, refs Ink-Libraries + Cinemachine): `StoryDirector` (implements `Core.IStoryPlayer`, registered in `GameSession.Story`; plays knots from `SignalState.json`, binds the externals of `Docs/Narrative/INK_CONTRACT.md`, holds the clock while a scene plays, suspends on `#wait:` until `RaiseEvent`), `ActOneBeats` (pure scheduler: which knot on which trigger/day, from Ink visit counts), `StoryLine`/`StoryChoice`/`StoryTags`, `SetPieceDirector` + `StoryGoal` (district side of `#sail`/`#fog`/`#wait`), `InteriorDirector` + `InteriorSet` (additive interior scenes, Cinemachine priorities), `StoryAudio` + `AudioCueLibrary`, `ComicPanelLibrary`.
- **Cross-scene rule:** Core-scene objects (story) and UI-scene objects (dialogue) never reference each other in the Inspector; UI finds the story through `GameSession.Story`, and the story waits until something listens before it starts a knot.
- **Simulation additions:** `Campaign` is `partial` (`CampaignBoatAndStory.cs`: modules, gadgets, crew, salvage, tea, quotes, custody choices); `BoatState`, `BoatConfig`, `Gadget`, `BoatModule`, `CrewMember`.
- **Unity additions:** `GadgetLauncher` (Regime), `SalvagePickup`, `ReefHazard` (Boat), `SettingsPanel`, `SettingsApplier`, `TitleMenu`, `DialoguePanel`, `WorkshopSection` (UI), `GameSettings`/`LensPalette`/`ColourBlindMode` (Core; `settings.json`).
- **Audio** (`SignalState.Audio`, new): `GameplayAudio` (Core scene: music by state, sea ambience, engine loop, event sounds). `StoryAudio` plays story cues and each spoken line's voice from `VoiceLibrary`, keyed by `VoiceKey` (sha1 of speaker + text; same as `Tools/audio/vo_manifest.py`). Components look clips up by id in `Data/Story/AudioCues.asset`; **Tools > Signal State > Audio > Link Audio** fills it and `VoiceLines.asset` from `Assets/_Game/Audio/{Music,SFX,Ambience,VO}`. `UiSounds` clicks on UI buttons.
- **Camera:** Cinemachine brain on the main camera; `CM_Chase` follows the Lantern; interior cameras win by priority (cut blends). `BoatCamera` remains for old scenes only.
- **Scenes:** `Boot` (title) → `Core`, `UI`, `District_FishersReach`; interiors `Int_Lighthouse`, `Int_InterrogationRoom` (interrogation + cell), `Int_Archive` load on demand. Built by `VerticalSliceBuilder` (Tools > Signal State > P1), which runs `P0SceneBuilder` first. `StoryCompiler` (Tools > Signal State > Compile Story) compiles the Ink.

**Status (R0, 2026-12-23):**
- **Tuning has two homes.** Simulation rules: `SimConfig` (code defaults mirror the GDD) and the `SimConfig_<Difficulty>` assets the game reads. Real-time feel (day clock, boat handling, patrol senses, gadgets, air times, tea timer): `Core/GameplayTuning` (one asset, `Data/Config/GameplayTuning.asset`), read through `GameSession.Tuning`; behaviours hold no tunable numbers. `CampaignTests` fails if either asset differs from the code defaults (`SimConfigAssetCreator.ResetAll` rewrites the SimConfig assets).
- **Scene builders** write only the scenes they are told to: `P0SceneBuilder.Build(set, rebuildPrefabs)` and `VerticalSliceBuilder.Build(...)`; the menus ask through `SceneBuildChoice` (build missing / rebuild everything), and Tools > Signal State > Rebuild One Scene regenerates a single scene.
- **House inspection** (GDD §5.4): `Simulation/Systems/HouseInspection` (pure text: family name from seed + id, type, values, mood, Trust, registration, last broadcast, last reason) and `UI/HouseInspectPanel` (`house-card` in `GameUI.uxml`; picks the house from the pointer ray, or the one nearest the boat).
- **Heat** cools in real time: `CampaignRunner.Update` → `Campaign.CoolHeat(seconds, PresentDistrict)`; the boat sets `PresentDistrict`. **Story saves:** `StoryDirector.WriteSave` stores the open knot, what it waits for, the queue and the sticky tags (fog, sail, scene, duel); `SetPieceDirector` replays them after a load.
- **Graphics tiers:** `GraphicsQuality` (Low / Medium / High) in `GameSettings`; `SettingsApplier` switches the Unity quality level of the same name (High = "PC"). `QualityTierSetup` (Editor) makes `Settings/PC_Low_RPAsset` and `PC_Medium_RPAsset`; all tiers share `PC_Renderer`.
- **Boat refits:** `Boat/BoatRefitVisuals` switches the prefab's `Refit1..3` children (and the bow lantern glass) on by `BoatState.refit`; meshes from `ArtKit.LanternRefit`. Also new in the kit: `Wreck`, `SearchlightTower` (prefabs in `Prefabs/Art/`).
- **Settings** (GDD §18.3): `Core/GameSettings` (+ `SettingsTab`, `WindowMode`, `AntiAliasingMode`, `ShadowLevel`) saved as `settings.json`; `UI/SettingsPanel` (seven tabs in `SettingsMenu.uxml`, used by the title and the pause menu; rebinding through Input System overrides) and `UI/SettingsApplier` (display, quality level, URP asset render scale and shadow distance, camera AA and post-processing, brightness through the `SettingsVolume` in the UI scene; the Boot copy has `applyGraphics` off). `Boat/ChaseCameraControl` applies FOV, distance and free look to `CM_Chase`. `Editor/SettingsSceneSetup` puts these objects in the saved scenes.
- **Regime in the world:** `Regime/SearchlightTower` (sweeps, raises `Spotted`), `Regime/RegimeDispatcher` (one per district: Heat ≥ 70 sends the nearest cutter and turns the towers; Lockdown holds every boat at a `LockdownPost_*` until dawn; a tower sighting sends one cutter). `Editor/RegimeSceneSetup` places towers, posts and the dispatcher. Numbers: `GameplayTuning.tower`, `PatrolTuning.lockdownSuspicionStart`.
- **Hull** (GDD §7.1): `BoatState.hull`, `Campaign.DamageHull` / `Leaking` (in `CampaignBoatAndStory`), overnight repair in `EndDay`; `ReefHazard` and `SeaMine` call it; at 0 `CampaignRunner.TowHome` ends the day. **Corrections** (§6.4): `BroadcastPlan.correctionOf`, `FactDesk.Retract` / `Bury`.
- **People:** `ArtKit.Cast(name)` builds the seven named figures (prefabs `Cast_*`); `Core/FigureIdle` sways a figure and turns it to the Lantern; `Editor/CastSceneSetup` stands the influencers at their houses and Amos in the lighthouse, and sets up `Narrative/WarRoomTable` (seat flags coloured by `CampaignState.lastNewspaper`).

**Target tree: built and planned** (checked against `Assets/_Game/Scripts` on 2026-12-21). The planned names follow GDD §19.2 and are a guide, not a promise; no class with a *planned* name exists yet. For what exists, [CODEMAP.md](CODEMAP.md) is the truth.
```
Assets/_Game/
  Scripts/
    Core/        BUILT:   SaveSystem, GameSession, CampaignRunner, SimConfigAsset,       (SignalState.Core)
                          GameSettings, GameplayTuning, GraphicsQuality, TimeOfDayLighting
                 PLANNED: EpisodeFramer
    Simulation/  BUILT:   OpinionSim, ElectionSystem, FactDesk, BroadcastResolver,       (SignalState.Simulation)
                          ReachModel, RegimeAI, Campaign, CampaignClock, BalanceBot, HouseInspection
                 PLANNED: IntegrityLedger, BroadcastHistory, QuoteEcho, SilenceTracker
                 pure C#, seeded, unit-tested
    Broadcast/   BUILT:   BroadcastStation, HouseView, HouseRegistry
                 PLANNED: BroadcastComposer, VoiceResource, HeatSystem, MicInputService
    Boat/        BUILT:   LanternBoatController, WindSystem, SalvagePickup, ReefHazard, SeaMine, BoatFoam, BoatRefitVisuals, ChaseCameraControl
                 PLANNED: BoatLoadout, ShipsLog, TideSystem, SoundStealth, OnFootController
    Regime/      BUILT:   PatrolAI, DFBoat, GadgetLauncher, SearchlightTower, RegimeDispatcher
                 PLANNED: GambitDirector, ChorusDirector, CustodyController, InterrogationDuel
    Narrative/   BUILT:   StoryDirector, ActOneBeats, SetPieceDirector, InteriorDirector, StoryAudio
                 PLANNED: QuestSystem, DuelFramework, MetaTouches
    Audio/       BUILT:   GameplayAudio                                                  (SignalState.Audio)
    UI/          BUILT:   HudPanel, ComposerPanel, WarRoomPanel (with the newspaper), DialoguePanel,
                          SettingsPanel, TitleMenu, WorldOverlay, HouseInspectPanel
                 PLANNED: map and journal, election board, Count Night
    Editor/      BUILT:   scene builders, art generators, CodeMapGenerator, BalanceBotRunner, BuildScript
  Data/          ScriptableObjects (tuning numbers from the GDD)
  Art/ Audio/ Scenes/
Assets/Tests/    EditMode tests for Simulation
```
Notes on names that differ from GDD §19.2:
- `CampaignClock` and `RegimeAI` are pure C# and live in `Simulation/`, not in `Core/` or `Regime/`.
- The boat is `LanternBoatController` (the GDD's `BoatController`); the dialogue runner is `StoryDirector` (the GDD's `DialogueRunner`); the Composer is `ComposerPanel` + `BroadcastStation` + `BroadcastResolver`.
- Today Voice, Integrity, Heat, Quotes, custody and the Tea Duel are handled inside `Campaign`, `CampaignState`, `BoatState`, `FactDesk` and the Ink story. They are not separate classes yet.
**Dependency rule:** `Simulation` depends on nothing Unity-specific. `Broadcast`, `Boat`, `Regime` and `UI` depend on `Core` and `Simulation`. Nothing depends on `UI`.

## 3. Scenes (target)
**All scenes are authored in the Unity Editor and saved. Nothing is built at runtime** (AGENTS.md §6, rules 6–11).
| Scene | Contents | Loaded |
|---|---|---|
| `Boot` | Splash, settings load, store SDK init (EOS, optional) | First, then unloaded |
| `Core` | Persistent managers (`CampaignClock`, `ElectionSystem` host, `SaveSystem`, audio) | Always |
| `MainMenu_Archive` | The 2008 archive desk (title screen) | Menu only |
| `District_FishersReach`, `District_FoundryBay`, `District_Saltmarsh`, `District_CapitalHarbour` | Sea, islands, towns, every household as a placed `House` prefab (with a household ID), patrol routes, wrecks | One at a time (additive) |
| `Int_Lighthouse`, `Int_Prison`, `Int_RadioTower`, `Int_…` | Interiors: War Room, cells, duel sets | Additive, on demand |
| `UI` | HUD, Composer, War Room UI, newspaper | Always (additive) |
| `Test_*` | Style test, systems sandboxes | Dev only, not in the build |
**Houses and the simulation:** each house in a district scene carries a `HouseView` with a stable household ID; the Edit Mode tool `HouseholdAuthoring` checks that every ID in the data exists in a scene and vice versa.

## 4. Jam to target
The jam code is gone (§1). Its replacements: boat handling → `LanternBoatController`; `EnemyMover` → `PatrolAI`; pickups → salvage and supplies; `HouseManager` → `HouseView` over `OpinionSim`; `GameManager` → `Campaign` + `CampaignRunner`; `CameraFollow` → Cinemachine.
