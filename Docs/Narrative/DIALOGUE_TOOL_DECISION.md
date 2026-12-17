# Dialogue tool decision: Ink vs Yarn Spinner

> **Status:** P0 recommendation, waiting for the user's sign-off. When it's agreed, add one line to `Docs/ai/DECISIONS.md`.
> **Install:** not now. The package is installed at the start of **P1** (roadmap P0 says only "choose").
> **Context:** GDD §19.1 lists both tools ("Ink (inkle, MIT) or Yarn Spinner (MIT), with a custom presentation layer"). The plan leans Ink.

## 1. Recommendation
**Use Ink** (inkle), with a small in-house tool that stamps a stable **line ID** on every line, and a bridge to Unity Localization.

Why, in short:
1. **The runtime is plain C#**, with no `MonoBehaviour`. It can run inside EditMode tests and the balance bot, next to `OpinionSim`, with no scene loaded. This matches the project rule that the simulation is pure C#, deterministic and tested (AGENTS.md §7).
2. **Ink is built for dense, branching, state-heavy prose.** Our hardest writing is not chat trees but text that changes with the simulation: Hale's addresses (variable slots, never repeating), the Tea Duel (answers checked against what the Whisper knows), "Previously on Lantern Radio" recaps, Marr's Last Frequency built from the player's own broadcasts. Ink's inline conditionals, sequences/cycles/shuffles, tunnels and threads handle this with less code.
3. **Save state is one JSON string** (`story.state.ToJson()`), which drops straight into our versioned JSON saves (GDD §19.1).
4. **Inky** (the free Ink editor) lets a writer play a scene instantly with no Unity open.

The cost: Ink has **no built-in line IDs and no built-in localization**. Yarn Spinner has both. We accept that cost and close the gap with tooling (§5). If that tooling turns out too costly in P1, Yarn Spinner is the fallback; nothing in this decision blocks a switch before P1 writing starts in earnest.

## 2. Comparison
| Topic | Ink | Yarn Spinner | Edge |
|---|---|---|---|
| **Licence** | MIT (engine runtime and the Unity integration). Free to ship commercially; keep the licence text in credits / third-party notices | Core language and the Unity package: MIT. Some add-ons and the Asset Store / itch builds are paid (they fund the project) | Tie. Add a row to `Docs/ASSET_LICENSES.md` at install time either way |
| **Unity integration** | `ink-unity-integration` package: compiles `.ink` to JSON on import, inspector preview, a player window. Runtime is a .NET Standard library, no MonoBehaviour required | `DialogueRunner` MonoBehaviour plus line/option views; strong out-of-the-box Unity UI | Ink for our pure-C# architecture; Yarn for speed to first UI |
| **Install route (P1)** | Unity Package Manager → *Add package from git URL* (the inkle GitHub repo, UPM branch), or the free Asset Store entry. Pin an exact tag | Package Manager via git URL / OpenUPM, or the paid store builds | Tie. Pin versions in `Packages/manifest.json` |
| **Localization (Unity Localization)** | Nothing built in. Needs: a line-ID tagger, an export of every line to a String Table, and a presenter that looks up the table entry by ID instead of showing Ink's text | Built in: `#line:` IDs auto-generated; string tables; an official bridge to Unity Localization | **Yarn** |
| **Voice-over line IDs** | Use the same tag as localization (`#id:`); the presenter maps ID → audio clip (Addressables key). Needs our tagger | `#line:` IDs map to voice clips directly; voice-over views included | **Yarn** |
| **Sharing story flags with the simulation** | Global `VAR`s readable/writable from C# (`story.variablesState`), variable observers, and `EXTERNAL` functions bound to C# | Variables live in an `IVariableStorage` (default is a MonoBehaviour; a custom one can be pure C#); commands and functions bound to C# | **Ink** (no Unity objects needed at all) |
| **Text that varies with numbers** (Hale's addresses, recaps) | Inline `{conditions}`, `{&shuffle|cycle}`, functions, lists | Possible with `if` blocks and functions, but wordier; inline variation is lighter | **Ink** |
| **Writer workflow** | Inky: write and play side by side, error highlighting, export JSON. Plain text, merges well in git | VS Code extension with graph view and preview; plain text, merges well | Tie (Ink slightly faster to play-test long scenes) |
| **Determinism** | Story randomness has a seed (`state.storySeed`); we set it from the campaign seed | Random functions can be replaced by our own seeded ones | Tie |

## 3. How it fits the architecture
```
SignalState.Narrative  (pure C#, no MonoBehaviour)
  NarrativeState      owns the Ink Story object(s), loads compiled JSON, saves state JSON
  StoryFlagBridge     binds EXTERNAL functions and variable observers  <->  simulation services
  LineIdIndex         ID -> String Table entry, ID -> voice clip key

SignalState.UI
  DialoguePresenter   shows lines/choices; asks LineIdIndex for localized text + VO; portraits, tea timer, etc.

SignalState.Editor
  InkLineTagger       adds missing #id: tags, checks for duplicates, exports to String Tables (Edit Mode only)
```
- **One story file per act** plus shared files (`globals.ink`, `hale_addresses.ink`, `recaps.ink`, `duels/*.ink`). Ink `INCLUDE` merges them into one compiled story, so flags are global.
- **The simulation owns numbers; Ink owns story flags.**
  - Ink **reads** simulation values only through `EXTERNAL` functions (read-only): `integrity_band()`, `poll_lead(district)`, `days_left()`, `is_in_custody()`, `gambit_queued(name)`.
  - Ink **writes** story outcomes as its own global `VAR`s (e.g. `a1_pell_recruit`). The bridge observes them and raises C# events (`FlagChanged`) that the simulation, War Room and ending evaluator (GDD §13.3) read.
  - Effects that change numbers (Support, Integrity, Awareness) are never computed in Ink. Ink calls an `EXTERNAL` such as `~ apply_effect("a1_lena_proof_aired")`, and C# looks up the effect in a ScriptableObject. This keeps every GDD number out of the script (AGENTS.md §4).
- **Fallbacks:** every `EXTERNAL` gets an Ink fallback function so writers can test in Inky with no Unity.
- **Tests:** an EditMode test loads the compiled JSON, sets a seed, plays a scripted path, and checks the flags. Another test checks every line has a unique `#id:`.

## 4. Flag naming (used in the script drafts)
- `a<act>_<subject>_<what>`; Prologue uses `a0_`. Example: `a1_tea_outcome`.
- Values are Ink LIST items or short strings, never magic numbers. Example: `LIST tea_outcome = won, lost, leaked`.
- Flags that the ending evaluator needs are listed in `STORY_OUTLINE.md` §7 and mapped to GDD §13.1 variables.

## 5. Closing Ink's localization gap (P1 work items)
1. `InkLineTagger` (Edit Mode menu item): scans `.ink` files, adds `#id:<file>_<knot>_<hash>` to any line or choice without one, refuses duplicates. Writers never type IDs.
2. Export: tagged lines → a Unity Localization **String Table** collection (`Narrative_<Act>`), with Ink's text as the source-language entry.
3. Presenter: shows the String Table entry for the line's ID; falls back to Ink's text if missing (dev builds only, with a warning).
4. Variable slots inside a line (`{days_left}`): written as Smart String placeholders in the table so translators can reorder them.
5. Voice-over: the same ID is the Addressables key of the voice clip (`VO/<id>`); the shipping AI voices currently use a key built from speaker + text (`VoiceKey`), see AUDIO_DIRECTION §12.
6. Estimated effort: about one programmer-week in P1. If it overruns badly, re-run this decision with Yarn Spinner before more than one act is written.

## 6. Risks
| Risk | Mitigation |
|---|---|
| Line IDs drift when writers edit text | Tagger keeps an existing ID when only the text changes; IDs never come from text content after creation |
| Ink choices with inline text (`[...]`) are tricky to localize | House style: choice text is a full separate line with its own ID |
| Writers bypass the bridge and hard-code numbers | Review rule plus a test that fails on digits inside `~ apply_effect` arguments |
| Package version drift in Unity 6 | Pin an exact tag; upgrade only at phase boundaries |
