# Ink contract: how the story files talk to the game

The agreement between the Ink story (`Assets/_Game/Narrative/Ink/`) and the C# side (`SignalState.Narrative`). Writers and programmers both follow it. Change it here first.

> **Checked against GDD v2.0 on 2026-12-21.** This file describes what the code and the Ink files do **today**. Where that differs from GDD v2.0, the difference is listed in the last section, "Differs from GDD v2.0 (to change in R0)". Until R0 changes the code, the tables below stay as they are.

## Files
- `Assets/_Game/Narrative/Ink/SignalState.ink`: the **master file**. It only declares globals and `INCLUDE`s the others; the Ink package compiles it to `SignalState.json` on import.
- One file per part: `Prologue.ink`, `ActI_*.ink` (one per script scene or small group), `Systems.ink` (reusable knots: influencer talk, custody, recovery).
- Text follows the Bible Part 10 writing rules. Wren is **they/them**. No violence. Fictional places and people only.

## Lines
- `Name: text` is a spoken line; the part before the first `: ` is the speaker shown in the subtitle (`Wren: The tide's turning.`). Allowed speaker names: Wren, Amos, Pell, Lena, Rosa, Ibbot, Doran, Varro, Whisper, Hale, Archivist, Guard, Cellmate, Radio, plus one-off names.
- A line with no `Name: ` is narration or a stage note, shown in italics.
- Keep lines short (under 200 characters) so subtitles stay readable.

## Tags (put them at the end of the line they belong to)
| Tag | Meaning |
|---|---|
| `#card:Episode 1: Easier to See` | Show an episode card (full screen, a few seconds) |
| `#title` | Show the late title card "SIGNAL STATE" |
| `#panel:<id>` | Show a comic story panel; the line's text is its caption. ids are lower_snake_case, e.g. `#panel:p2_harbour_1945` |
| `#panel:end` | Close the comic panels and go back to the world |
| `#scene:<name>` | Load an interior behind the dialogue: `lighthouse`, `interrogation`, `cell`, `archive`, `none` |
| `#wait:<event>` | Pause the story until the game raises the event. Events: `arrived_bay`, `first_broadcast`, `escaped_fog`, `docked` |
| `#sail:<goal>` | Close the dialogue and give the player the boat, with an objective marker at a named goal: `cave_to_bay`, `fog_escape`. Always followed by a `#wait:` line |
| `#fog:on` / `#fog:off` | Fog bank for the fog chase |
| `#credits:start` / `#credits:end` | Opening credits over the first sail |
| `#duel:start` / `#duel:end` | Show the Pressure / Composure bars and the tea timer (Tea Duel, interrogations) |
| `#sfx:<id>` / `#music:<id>` / `#vo:<id>` | Audio cues (placeholders until recorded) |
| `#objective:<text>` | Set the HUD objective line |

**Choice tags** (after the choice text, on the same line, before any `]`):
- `#answer:truthful`, `#answer:evasive`, `#answer:defiant`, `#answer:lie`: answer type in duels (GDD §10.7).
- `#cost:<n>`: a Conviction option costing n Voice (GDD §8.4). The game greys it out if Wren has less Voice. Also call `spend_voice(n)` inside the choice.
- Requirements are written visibly in the choice text in square brackets, e.g. `[Voice 10]`, `[Evidence: Testimony]` (GDD §8.4: checks are visible).

## External functions (implemented in C#; declare them with `EXTERNAL` in the master file)
| Function | Returns | Effect |
|---|---|---|
| `voice()` | int | Wren's Voice 0..100 |
| `spend_voice(n)` | bool | Spends n Voice; false (and no change) if not enough |
| `integrity()` | int | Integrity 0..100 |
| `change_integrity(n)` | | Adds n (may be negative) |
| `evidence(kind)` | int | Count of "Fact", "Testimony", "Rumour" or "Fabrication" |
| `gain_evidence(kind)` | | +1 of that kind |
| `discover_issue(constituency)` | string | Discovers the next local issue of that constituency; returns its name ("" if none left) |
| `win_influencer(name)` | bool | Tries to win the influencer of that constituency (e.g. "Gull Haven") |
| `support(constituency)` | int | Average Support of a constituency, −100..100 |
| `day()` | int | Campaign day |
| `awareness()` | int | Regime Awareness |
| `add_crew(name)` | | "Pell" or "Lena" joins the crew |
| `unlock_gadget(name)` | | "DecoyBuoy" or "Jammer" |
| `gain_parts(n)` | | +n Parts |
| `gain_tea()` | | +1 Tea with honey |
| `refit(stage)` | | 1 = Refit I (the Lantern) |
| `latest_quote()` | string | Text of the most recent mutated quote ("" if none) |
| `correct_quote()` | bool | Corrects the latest mutated quote (+2 Integrity); false if none |
| `custody_note()` | | Smuggled note: +1 War Room action tonight |
| `custody_escape()` | | Ends custody early; Awareness +15; wanted for 3 days |
| `custody_wait()` | | Waits it out: Prisoner of Conscience (+Trust in every district that knows Lantern Radio) |
| `custody_days()` | int | Custody days left |
| `recover()` | | Clears Shaken (recovery scene) |

## Globals the game reads or writes
- Story flags are Ink `VAR`s (saved with the story state). Use the names in `Script_Prologue_ActI.md` "Flags set in this draft" (e.g. `a1_pell_recruit`).
- `VAR pressure = 0` and `VAR composure = 10`: duel bars. The game adds 1 to `pressure` each time the tea cools a step; the story ends the duel when `pressure >= 10` or `composure <= 0`.
- `VAR current_influencer = ""`: set by the game before `-> talk_influencer` (constituency name).

## Knots the game calls (entry points)
| Knot | When the game starts it |
|---|---|
| `prologue` | New game (Day 0). Runs the Prologue through the first broadcast and the title card, ends at dawn of Day 1 |
| `act1_day1` | Day 1 morning |
| `rosa_cafe` | Talking to Gull Haven's influencer the first time (Rosa Vell) |
| `ibbot` | Talking to Netmakers' Row's influencer the first time (Father Ibbot) |
| `doran` | Talking to Kettle Isle's influencer the first time (Captain Doran), Day 8+ |
| `lighthouse_point` | Talking to Lighthouse Point's influencer the first time |
| `pell_recruit` | Day 2–6, first morning after Day 2 (radio message from the reeds) |
| `gambit_clues` | Night of Day 4 |
| `tea_duel` | Day 5–9: the first capture, or dawn of Day 9 if none happened (friendly questioning at Gull Haven harbour) |
| `lena_recruit` | Day 6–11, first morning after the Tea Duel |
| `fog_chase` | Day 10–13: the first morning with no other morning knot waiting (Day 10 if Lena was already met, otherwise Day 11) |
| `refit_one` | Night of Day 12 |
| `sunday_paper_1` / `sunday_paper_2` | Before the Day 7 / Day 14 newspaper (a few reaction lines) |
| `stinger_fact_desk` | After the Day 7 newspaper |
| `act1_ending` | Day 14 night, before the Act I poll |
| `talk_influencer` | Any later talk with an influencer (uses `current_influencer`) |
| `custody_day` | Each morning in custody |
| `shaken_recovery` | Night after an interrogation, if Shaken |

Every knot ends with `-> DONE` (never `-> END`) so the game can call the next one.

## Differs from GDD v2.0 (to change in R0)
The sections above are the built behaviour. Each line below is a place where it does not match GDD v2.0. Fix the code or the Ink file, then update the section above and delete the line.

| # | Built today | GDD v2.0 says | Where |
|---|---|---|---|
| 1 | `stinger_fact_desk` plays after the **Day 7** newspaper | The Fact Desk opens on the **night of Day 14**; the stinger closes Act I (GDD §6.4, §18.2) | `ActOneBeats`, `ActI_SundayPapers.ink` |
| 2 | Because of 1, Hale's line in `act1_ending` says the new office "now checks" what is said | The address after Day 14 reports that the office opened last night (`Hale_Address_Template.md` Example A) | `ActI_Ending.ink` |
| 3 | `tea_duel` starts on the **first capture** on Days 5–9, or at dawn of Day 9 | A fixed scene: the first time Wren **docks at a guarded port** on Days 5–9, or dawn of Day 9. A seizure at sea before it is ordinary custody and does not replace it (GDD §10.5 #1, §10.6) | `ActOneBeats` |
| 4 | `lena_recruit` can run as late as Day 11; `fog_chase` can run on Day 10 | Lena joins about Day 10 (Day 10 at the latest); the fog chase is on Day 11 (GDD §12, §18.2) | `ActOneBeats` |
| 5 | The Tea Duel is `won` only if the conversation was turned and `composure > 0` | Wren wins if Composure is at or above the threshold when the duel ends; turning the conversation is a reward, not the win rule (GDD §10.7) | `ActI_TeaDuel.ink` |
| 6 | There is no `#answer:prepared`; the prepared answer is tagged `#answer:evasive` | Five answer types: truthful, evasive, defiant, prepared, lie (GDD §10.7) | Choice tags above, `ActI_TeaDuel.ink` |
| 7 | Tuning numbers are written in the Ink files: the `CONST`s `DUEL_PRESSURE_MAX`, `TURN_COMPOSURE`, `CONVICTION_COST` and `CAMPAIGN_DAYS`; the Pressure and Composure change of every duel answer; the starting `composure`; `#cost:<n>` values; the "One day gone" line | Story files hold no tuning numbers; they read them from the config assets (GDD §19.1). `CAMPAIGN_DAYS` also breaks the custom countdown and Snap Election (GDD §3.1): "days to the vote" must come from the game | `SignalState.ink`, `ActI_TeaDuel.ink`, `Systems.ink` |
| 8 | The tea timer runs only while the player is choosing an answer, and there is no *Relaxed timers* setting | The timer stops while the player is choosing when *Relaxed timers* is on (GDD §10.7, §15) | Duel presenter |
| 9 | The Whisper says "There's a man at the Fact Desk who'll read everything you say on air from now on" | The Fact Desk is not open yet in the Tea Duel (Days 5–9). The line is a hint of something coming (script 1.6b) | `ActI_TeaDuel.ink` |
| 10 | Ibbot says "Render unto Caesar, Captain" | Fictional setting only. Script 1.3 now reads "Give the Admiral what is the Admiral's, Captain" | `ActI_Influencers.ink` |
| 11 | The barber (Finch) talks about shaving Wren's face after a cell | Wren gets no gendered description; after custody it is tired eyes and a borrowed coat (GDD §10.6, §17.4) | `ActI_Influencers.ink` |
| 12 | The Prologue has no beat for the arrest order, and Wren only paints over MARIGOLD | Wren is handed the order for Tobias's arrest (the starting Fact, which the game already gives through its starting stock) and daubs the new name by hand (GDD §6.1, §7.1; script P.4, P.8) | `Prologue.ink` |
| 13 | `refit_one` does not letter the name, and its comment says the GDD lists the Jammer in Act II | The name is lettered properly at Refit I, and the Jammer comes with Refit I in Act I, as built (GDD §7.5, §7.7). Only the comment and the missing line are wrong | `ActI_Refit.ink` |
| 14 | `discover_issue(constituency)` returns "the next" local issue and can fall back to another issue of the district | One local issue per constituency, 21 in all (GDD §5.2) | `StoryDirector`, table above |
| 15 | The custody scene (`custody_day`, `#scene:cell`) is one generic cell | Custody is served in the district's harbour lock-up, one interior dressed per district; only long-term prisoners are on Prison Island (GDD §10.6) | `Systems.ink`, the `cell` interior |
| 16 | Hale's Act I address plays at night inside `act1_ending` and opens "Good evening" | Addresses air at dawn, after the regime turn, only after a night when something changed (GDD §17.5) | `ActI_Ending.ink`, `ActOneBeats` |
