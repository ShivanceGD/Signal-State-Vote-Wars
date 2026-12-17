# AGENTS.md: Signal State (Unity)

The shared instructions for **every AI coding agent** working in this repository (Claude Code, Codex, Cursor, Copilot, Gemini…). Read this file first. Keep it short: link to other docs instead of copying them.

## 1. Start here
1. Read **[Docs/ai/STATUS.md](Docs/ai/STATUS.md)**: what is in progress, what is next, known problems.
2. Touching code? Read **[Docs/ai/ARCHITECTURE.md](Docs/ai/ARCHITECTURE.md)** (and `Docs/ai/CODEMAP.md` once it exists).
3. Need design rules or numbers? Use the **doc map (§4)** and read **only the section you need**. Never load a whole design document.
4. Before you stop: update `STATUS.md` (and the other files in §8 if they changed).

## 2. The project in one paragraph
**SIGNAL STATE** is a premium **PC** election RPG / adventure / strategy game. In 1948, a pirate radio broadcaster, **Wren** (they/them), sails the boat *the Lantern* around a fictional island nation. They have 60 days to win an election (11 of 21 seats) using only their voice: no combat, ever. The repository is a **game-jam prototype** ("Vote Wars": boat, houses, patrols, 3 levels) that is being **rebuilt** into that game.

## 3. Tech
| | |
|---|---|
| Engine | **Unity 6000.3.5f2**, **URP 17.3** |
| Input | Input System 1.17 (`activeInputHandler` = both) |
| Navigation | AI Navigation 2.0.9 (NavMesh patrols) |
| AI bridge | **MCP for Unity** 10.3.1-beta.13, **embedded** at `Packages/com.coplaydev.unity-mcp`; HTTP server `http://127.0.0.1:8080/mcp` (see `.mcp.json`) |
| Tests | Unity Test Framework 1.6 |
| Planned | Cinemachine 3, Ink or Yarn Spinner, Unity Localization, Steamworks.NET (GDD §19.1) |

## 4. Doc map: read only what the task needs
| Task | Read |
|---|---|
| Any gameplay rule or number | `Docs/SIGNAL_STATE_GDD.md`: §3 calendar · §4 election · §5 voters · §6 broadcasting / Voice / Integrity / Heat · §7 boat and stealth · §8 on foot · §9 War Room · §10 regime, gambits, custody · §11 progression · §13 endings · §14 difficulty · §15 accessibility · §16 controls · §18 UI · §19 tech and systems |
| What a term means, story, characters, places | `Docs/SIGNAL_STATE_BIBLE.md`: Part 9 glossary · Parts 2–6 world and story · Part 7 mechanics in plain words · Part 10 writing rules |
| Story beats, script drafts, dialogue tool (Ink) | `Docs/Narrative/` (`STORY_OUTLINE.md`, `Script_Prologue_ActI.md`, `DIALOGUE_TOOL_DECISION.md`, `Hale_Address_Template.md`) |
| Sound, music, voice-over, mix | `Docs/AUDIO_DIRECTION.md` |
| P0 results: balance, tech risks, playtests | `Docs/reports/`, `Docs/playtest/P0_PLAYTEST_KIT.md` |
| Visuals, shaders, colour, lighting | `Docs/SIGNAL_STATE_ART_BIBLE.md` (style: **Clear-Line Noir with Returning Colour**); tech art §13 |
| Store, legal | `Docs/GDD/00_Publishing_Bible.md` §6 (legal / asset audit), §8.4–9 (Steam) |
| Can this asset ship? Adding any new asset | `Docs/ASSET_LICENSES.md` (add a row before importing) |
| Which phase we're in, what a phase must deliver, release and deploy steps | `Docs/PRODUCTION_ROADMAP.md` |
| Why something was decided | `Docs/ai/DECISIONS.md` |
| Archived / superseded | `Docs/GDD/01–07`, `Docs/Story.md`, `Docs/HybridDesign.md`, `Docs/GDD/00_Art_Bible.md`: **do not use** unless asked |

**Numbers live in the GDD only.** Never copy them into code comments or other docs; reference the section (e.g. `// GDD §6.2`). Put tunable numbers in ScriptableObjects, not constants.

## 5. Folder map
| Path | Contents |
|---|---|
| `Assets/_Game/Scripts/<Area>/` | **New code**, one assembly per area (`SignalState.Core`, `.Simulation`, `.Broadcast`, `.Boat`, `.Regime`, `.Narrative`, `.UI`, `.Editor`) |
| `Assets/Tests/EditMode/` | Unit tests (`SignalState.Tests.EditMode`) |
| `Assets/Scripts/` | Jam gameplay scripts (see ARCHITECTURE) |
| `Assets/GameManager.cs` | Jam game loop (in the Assets root) |
| `Assets/Scenes/` | `MainMenu`, `Level 1`, `Level 2`, `Level 3` (build order) |
| `Assets/Assets/`, `Assets/BrokenVector/`, `Assets/LowPolyMedievalPropsLite/` | Third-party art (licences unchecked: Publishing Bible §6) |
| `Packages/com.coplaydev.unity-mcp/` | Embedded MCP for Unity package (third-party, MIT): **do not edit** |
| `Docs/` | Design docs; `Docs/ai/` = AI context; `Docs/ArtRefs/` = concept images (never ship) |
| `Library/`, `Temp/`, `Logs/`, `UserSettings/` | Unity-generated: **never read or edit** |

## 6. Unity rules (important: these save tokens and prevent broken projects)
1. **Never read or hand-edit Unity YAML:** `*.unity`, `*.prefab`, `*.mat`, `*.asset`, `*.meta`, `*.controller`, `*.anim`. They are huge and easy to corrupt. **Use the MCP** to inspect and change scenes, prefabs, materials and assets.
2. **Never move, rename or delete assets with shell commands.** Use the MCP (`manage_asset`) so `.meta` files and GUID references stay intact. (Exception: `git rm` of a script and its `.meta` when nothing references it.)
3. **After any script change**, read the console (`read_console`, errors only) and fix compile errors before doing anything else. Check `mcpforunity://editor/state` → `data.advice.ready_for_tools` after a domain reload.
4. **Screenshots** go in `Temp/ClaudeShots/` (the MCP only writes inside the project). Use a reduced scale.
5. Don't enter Play Mode, change Project Settings, install packages or **make player builds** unless the task asks for it (builds: Tools > Signal State > Build, only on request).

### Scenes are built in the Unity Editor, never at runtime
6. **Every level, district, town, interior and menu is authored in the Editor and saved** as a `.unity` scene (and prefabs). Opening the scene in Unity must show the finished layout in the Hierarchy and Scene view, with no Play Mode needed.
7. **No runtime world-building:** no `Start()`/`Awake()` code that creates terrain, houses, props, lights, cameras or UI layouts. Scripts only add **behaviour** to objects that already exist in the scene.
8. **When an AI builds a scene**, it uses the MCP in **Edit Mode** (`manage_scene`, `manage_gameobject`, `manage_prefabs`, `manage_material`), places objects from **prefabs**, then **saves the scene** (`manage_scene` save) and takes a screenshot to check it. Never build a scene by entering Play Mode.
9. **Editor generator tools are allowed** (e.g. placing 640 houses from data), but only as Edit Mode tools whose result is **saved into the scene** and is then hand-editable. Generated objects stay linked to their prefab.
10. **Runtime `Instantiate` is only for dynamic, temporary things:** pickups and salvage spawns, VFX, UI pop-ups, pooled patrol reinforcements, ferried voters. They always come from prefabs.
11. Scene layout is **additive** (planned): `Boot` → `Core` (persistent managers) → one district scene + its interiors → `UI`. See ARCHITECTURE §3.

### MCP for Unity: token-efficient use
- Only the **core** tool group is on by default. Enable extra groups with `manage_tools` (`list_groups`, `activate`) **only for the task**, then `deactivate` them.
- Many changes → one `batch_execute` call.
- Find objects with `find_gameobjects` (paged, filtered). Never dump a whole scene hierarchy.
- `read_console`: filter by type (Error / Warning) and keep the count small.
- Edit scripts with targeted edits (`script_apply_edits`, `apply_text_edits`), not whole-file rewrites.
- Read **resources** for editor state (`mcpforunity://editor/state`, `mcpforunity://project/info`) instead of probing with tools.

## 7. Code rules
- **Namespace** `SignalState.<Area>` (e.g. `SignalState.Election`, `SignalState.Boat`). One public type per file; file name = type name.
- New systems go in `Assets/_Game/Scripts/<Area>/` with an **assembly definition** per area (planned: `Core`, `Simulation`, `Boat`, `Regime`, `UI`, `Editor`). The simulation (`OpinionSim`, `ElectionSystem`) is **pure C#**: no `MonoBehaviour`, deterministic and seeded, unit-tested.
- `[SerializeField] private` fields, not public fields. No `Find*`/`GetComponent` in `Update`. No `static` mutable game state (the jam's `HouseManager.VoteCount` bug).
- Input through the Input System actions asset (`Assets/InputSystem_Actions.inputactions`), never the legacy `Input` class in new code.
- **Secrets:** never put API keys, tokens or passwords in the repo or in serialized fields. Microphone Mode processes audio on the device only: never record, store or send it.

### Documentation comments (every AI must follow these)
Use standard C# XML doc comments, so every IDE and every AI can read them:
```csharp
/// <summary>Purpose: what this exists for (one line).</summary>
/// <remarks>Usage: when and how to call it; whether to override it.
/// Notes: limitations, side effects, call order, threading.</remarks>
/// <param name="household">The household to update; must be registered.</param>
/// <returns>The new Support value, clamped to -100..100.</returns>
```
- **Add** them to every public class, to methods with non-obvious logic or side effects, and to fields whose purpose isn't obvious. Write them in English, keep them short, and keep the section order (Purpose, Usage, Params, Returns, Notes).
- **Update** them when logic, parameters, usage or meaning change, including after refactoring.
- **Remove** them when they only repeat the name or signature, or when the code is deleted.
- Don't restate the name ("Gets the house" on `GetHouse`).

## 8. Keeping the shared context current
| When you… | Update |
|---|---|
| Finish or pause a work session | `Docs/ai/STATUS.md` (done, in progress, next, blockers): **always** |
| Add, remove or reshape a system, folder or assembly | `Docs/ai/ARCHITECTURE.md` |
| Complete a production phase (or milestone) | Mark it ✅ in the `STATUS.md` phase tracker and **show the user the whole tracker** (done / in progress / not started) |
| Make a design or technical decision the user agreed to | Append to `Docs/ai/DECISIONS.md` (date, decision, why) |
| Change a rule in this file | Keep it under ~200 lines; move details into `Docs/ai/` |
`Docs/ai/CODEMAP.md` is **generated** by `CodeMapGenerator` after every compile: don't edit it by hand. If it looks stale, run Tools > Signal State > Generate Code Map.

## 9. Design guardrails (never break)
- **No violence**: no weapons, combat, blood or killing. Threats are surveillance, arrest, interrogation and time.
- **Fictional setting** only: no real countries, parties, politicians, flags or elections.
- **Wren is they/them** in all text.
- Shipped assets must be licensed for commercial use; AI-generated content must be disclosed on Steam. `Docs/ArtRefs/` images are reference only.

## 10. Git
- Don't commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, builds or secrets (`.gitignore` covers the Unity folders).
- Commit `.meta` files together with their assets.
- Commit or push only when the user asks.
