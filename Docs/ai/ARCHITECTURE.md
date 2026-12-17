# Architecture

> What the code is today and what it is becoming. Update this when a system, folder or assembly is added, removed or reshaped. Rules: [AGENTS.md](../../AGENTS.md). Planned systems: [GDD §19](../SIGNAL_STATE_GDD.md#19-technical-design).

## 1. Today: the game-jam prototype
**Loop:** Main menu → Level 1 → 2 → 3. Each level is one boat, about 37 houses, 4 patrol boats and a 300-second timer. Drive the boat to houses to "collect votes"; reach the level's target before the timer runs out, without being caught.

### Scenes (build order)
| Scene | Notes |
|---|---|
| `Assets/Scenes/MainMenu.unity` | Start / quit |
| `Assets/Scenes/Level 1.unity` | 37 houses, 4 enemies, maxVotes 10 |
| `Assets/Scenes/Level 2.unity` | maxVotes 20 |
| `Assets/Scenes/Level 3.unity` | maxVotes 100 (unreachable: bug) |

### Scripts (all in the global namespace, no assembly definitions)
| Script | Role | Known problems |
|---|---|---|
| `Assets/Scripts/Player Scripts/BoatController.cs` | Rigidbody boat: thrust, drift, speed-dependent turning, fuel, speed boost | Reverse pushes the boat forward when `speedTimer` is 0; no way out of an empty tank |
| `Assets/Scripts/Houses Scripts/HouseManager.cs` | Per house: on contact, 50% yes/no coin flip; ring turns green or red; increments the vote count | `static VoteCount` is never reset between levels; vote is random |
| `Assets/Scripts/Enemy Script/EnemyMover.cs` | NavMesh patrol; chase within 10 units; catch after 2 s within 2.1 units | Patrols delete themselves after a few loops; `Scramble()` is never called |
| `Assets/GameManager.cs` | Vote and fuel sliders, 300 s timer, win → next level, lose → MainMenu | No win/lose screens |
| `Assets/Scripts/CameraFollow.cs` | Lerp follow | Lerps in `FixedUpdate` (jitter) |
| `Assets/Scripts/Spwanner/PickupSpwanner.cs` | Spawns pickups (class name is `PickupSpawner`) | File name ≠ class name |
| `Assets/Scripts/Generic Scripts/MainMenu.cs` | Scene loading | — |
| `Assets/Prefabs/UiClamp/ClampUIWithinSafeArea.cs` | Mobile safe-area clamp | Recalculates every frame; not needed on PC |
| `Assets/TutorialInfo/…` | Unity template readme | Delete |

Input is keyboard only (legacy). Removed: `HuggingFaceTextToSpeech.cs` (2026-12-17).

## 2. Target: the PC game (GDD §19.2)
**Status (P0 grey-box, 2026-12-17):** assemblies `SignalState.Core` → `Simulation`; `.Simulation` (pure C#, no engine references); `.Broadcast`, `.Boat` (+ Input System), `.Regime` (+ Broadcast), `.Narrative` (empty), `.UI` (UI Toolkit), `.Editor`; tests `SignalState.Tests.EditMode`. Per-type detail: [CODEMAP.md](CODEMAP.md).
- **Simulation** (`Simulation/`): `Model/` (state DTOs with public fields, JsonUtility-saveable), `Config/` (`SimConfig` + per-system configs; defaults mirror the GDD), `Systems/` (`IslandGenerator`, `BroadcastResolver`, `OpinionSim`, `FactDesk`, `ReachModel`), `Election/` (`ElectionSystem`), `Regime/` (`RegimeAI`), `Campaign/` (`Campaign` facade: day actions, War Room `Order`, `EndDay`), `Bot/` (`BalanceBot` + strategies).
- **Unity side:** `GameSession` (ScriptableObject, replaces static singletons) holds the `CampaignRunner` (Core scene: clock, broadcasts, nights, autosave). `HouseView`/`HouseRegistry`/`BroadcastStation` (Broadcast), `LanternBoatController`/`WindSystem`/`BoatCamera` (Boat), `PatrolAI`/`DFBoat` (Regime), `HudPanel`/`ComposerPanel` (radio-desk strip, live airing)/`WorldOverlay` (seat labels, floating numbers)/`WarRoomPanel`/`DebugOverlay` + `Assets/_Game/UI/GameUI.uxml|uss` (UI), `TimeOfDayLighting`, `WorldLabel` (registered in `GameSession`), `SaveSystem`, `SimConfigAsset` (Core).
- **Editor tools:** `P0SceneBuilder` (Tools > Signal State > P0 > Build Grey-box Scenes: prefabs, materials, scenes; re-running overwrites them), `HouseholdAuthoring`, `SimConfigAssetCreator`, `BalanceBotRunner`, `CodeMapGenerator`, `BuildScript`.
- **Shaders:** `SignalState/Toon` (ramp, `_Saturation`, rim, ink outline pass, own shadow/depth passes) and `SignalState/LightCone` in `Assets/_Game/Art/Shaders/`.
- **Scenes now:** `Boot` → loads `Core`, `UI`, `District_FishersReach` additively. `Test_StyleTest`, `Test_LanternStress` are Editor-only. Camera is a simple chase `BoatCamera` that turns with the boat (no Cinemachine yet). Broadcasts are live: `BroadcastStation.StartAir` → timer → `AirEnded(result, per-house deltas)`; seizure or night cancels.

**Status (P1 build side, 2026-12-18):**
- **Narrative** (`SignalState.Narrative`, refs Ink-Libraries + Cinemachine): `StoryDirector` (implements `Core.IStoryPlayer`, registered in `GameSession.Story`; plays knots from `SignalState.json`, binds the externals of `Docs/Narrative/INK_CONTRACT.md`, holds the clock while a scene plays, suspends on `#wait:` until `RaiseEvent`), `ActOneBeats` (pure scheduler: which knot on which trigger/day, from Ink visit counts), `StoryLine`/`StoryChoice`/`StoryTags`, `SetPieceDirector` + `StoryGoal` (district side of `#sail`/`#fog`/`#wait`), `InteriorDirector` + `InteriorSet` (additive interior scenes, Cinemachine priorities), `StoryAudio` + `AudioCueLibrary`, `ComicPanelLibrary`.
- **Cross-scene rule:** Core-scene objects (story) and UI-scene objects (dialogue) never reference each other in the Inspector; UI finds the story through `GameSession.Story`, and the story waits until something listens before it starts a knot.
- **Simulation additions:** `Campaign` is `partial` (`CampaignBoatAndStory.cs`: modules, gadgets, crew, salvage, tea, quotes, custody choices); `BoatState`, `BoatConfig`, `Gadget`, `BoatModule`, `CrewMember`.
- **Unity additions:** `GadgetLauncher` (Regime), `SalvagePickup`, `ReefHazard` (Boat), `SettingsPanel`, `SettingsApplier`, `TitleMenu`, `DialoguePanel`, `WorkshopSection` (UI), `GameSettings`/`LensPalette`/`ColourBlindMode` (Core; `settings.json`).
- **Audio** (`SignalState.Audio`, new): `GameplayAudio` (Core scene: music by state, sea ambience, engine loop, event sounds). `StoryAudio` plays story cues and each spoken line's voice from `VoiceLibrary`, keyed by `VoiceKey` (sha1 of speaker + text; same as `Tools/audio/vo_manifest.py`). Components look clips up by id in `Data/Story/AudioCues.asset`; **Tools > Signal State > Audio > Link Audio** fills it and `VoiceLines.asset` from `Assets/_Game/Audio/{Music,SFX,Ambience,VO}`. `UiSounds` clicks on UI buttons.
- **Camera:** Cinemachine brain on the main camera; `CM_Chase` follows the Lantern; interior cameras win by priority (cut blends). `BoatCamera` remains for old scenes only.
- **Scenes:** `Boot` (title) → `Core`, `UI`, `District_FishersReach`; interiors `Int_Lighthouse`, `Int_InterrogationRoom` (interrogation + cell), `Int_Archive` load on demand. Built by `VerticalSliceBuilder` (Tools > Signal State > P1), which runs `P0SceneBuilder` first. `StoryCompiler` (Tools > Signal State > Compile Story) compiles the Ink.

```
Assets/_Game/
  Scripts/
    Core/        CampaignClock, SaveSystem, EpisodeFramer, services      (SignalState.Core)
    Simulation/  OpinionSim, ElectionSystem, IntegrityLedger, FactDesk,   (SignalState.Simulation)
                 BroadcastHistory, QuoteEcho, SilenceTracker; pure C#, seeded, unit-tested
    Broadcast/   BroadcastComposer, VoiceResource, HeatSystem, MicInputService
    Boat/        BoatController, BoatLoadout, ShipsLog, TideSystem, SoundStealth
    Regime/      RegimeAI, PatrolAI, GambitDirector, ChorusDirector, Custody, Interrogation
    Narrative/   QuestSystem, DialogueRunner, DuelFramework, MetaTouches
    UI/          WarRoom, Composer UI, HUD, newspaper
    Editor/      tools, CodeMap generator
  Data/          ScriptableObjects (tuning numbers from the GDD)
  Art/ Audio/ Scenes/
Assets/Tests/    EditMode tests for Simulation
```
**Dependency rule:** `Simulation` depends on nothing Unity-specific. `Broadcast`, `Boat`, `Regime` and `UI` depend on `Core` and `Simulation`. Nothing depends on `UI`.

## 3. Scenes (target)
**All scenes are authored in the Unity Editor and saved. Nothing is built at runtime** (AGENTS.md §6, rules 6–11).
| Scene | Contents | Loaded |
|---|---|---|
| `Boot` | Splash, settings load, Steam init | First, then unloaded |
| `Core` | Persistent managers (`CampaignClock`, `ElectionSystem` host, `SaveSystem`, audio) | Always |
| `MainMenu_Archive` | The 2008 archive desk (title screen) | Menu only |
| `District_FishersReach`, `District_FoundryBay`, `District_Saltmarsh`, `District_CapitalHarbour` | Sea, islands, towns, every household as a placed `House` prefab (with a household ID), patrol routes, wrecks | One at a time (additive) |
| `Int_Lighthouse`, `Int_Prison`, `Int_RadioTower`, `Int_…` | Interiors: War Room, cells, duel sets | Additive, on demand |
| `UI` | HUD, Composer, War Room UI, newspaper | Always (additive) |
| `Test_*` | Style test, systems sandboxes | Dev only, not in the build |
**Houses and the simulation:** each house in a district scene carries a `HouseView` with a stable household ID; the Edit Mode tool `HouseholdAuthoring` checks that every ID in the data exists in a scene and vice versa.

## 4. Jam to target
- **Kept and grown:** `BoatController` → Boat; `EnemyMover` → `PatrolAI`; pickups → salvage and supplies; level layouts → district cores.
- **Replaced:** `HouseManager` → house view of `OpinionSim`; `GameManager` → `CampaignClock` + `ElectionSystem`; `CameraFollow` → Cinemachine.
- **Deleted:** `ClampUIWithinSafeArea`, TextMesh Pro examples, unlicensed assets.
