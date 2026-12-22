# Design audit and rebuilt plan

Version 1.0 · 2026-12-21 · branch `pc-build`

> **What this is.** A check of the game as built against the GDD, a list of where they disagree, the design problems the check turned up, and a production plan rebuilt from the start. Section numbers (§) refer to [SIGNAL_STATE_GDD.md](../SIGNAL_STATE_GDD.md). Numbers are quoted here only where two sources disagree; the GDD stays the source of every number.
>
> **Update, later on 2026-12-21:** the proposals in Parts 2, 4, 5, 6 and 7 were applied to the documents. The GDD is now version 2.0 and its §25 lists what was decided; section numbers below refer to the GDD as it was before that (v1.0). Part 3 (the code against the GDD) is still open work.
>
> **When this was written, nothing in the game or the GDD had been changed.** Every fix below is a proposal. The decisions that are the user's to make are collected in [Part 7](#part-7-decisions-needed-from-the-user).

## How this was checked
- **Read in full:** the GDD, `STATUS.md`, `ARCHITECTURE.md`, `DECISIONS.md`, the balance report, the roadmap's overview, P1–P3 sections and the P2 schedule.
- **Code read:** the whole simulation (`Assets/_Game/Scripts/Simulation`) and the Unity-side code (Boat, Regime, Broadcast, UI, Core, Narrative, Audio, the two scene builders, the input actions asset).
- **Other documents** (Bible, story outline, script, Ink contract, audio, art, store kit, playtest kits) were compared with the GDD: [Part 4](#part-4-other-documents-against-the-gdd).
- **Not checked:** scenes, prefabs and ScriptableObject assets were not opened (project rule), so values tuned in the Inspector may differ from the code defaults quoted here. Nothing was run: the Unity Editor was not connected, so no tests, no Play Mode and no balance bot run. Balance claims come from the existing `BALANCE_REPORT.md` and from reading the formulas.

---

## Part 1: The ten findings that matter most

| # | Finding | Why it matters |
|---|---|---|
| 1 | **Lying never pays.** Almost every Fabrication and Rumour is exposed, and exposure takes back more than the lie gave. | Pillar 3 ("lies are powerful") is not true in the game. The balance bot's liar wins 0 seats on every difficulty. |
| 2 | **One way of playing always wins; the others nearly always lose.** The "Balanced" bot wins 100% of runs on Campaign, on Hardline and after losing 15 days. Honest broadcasting alone wins 0–30% on those settings. | There is no real choice of strategy, and the difficulty presets barely change the result. |
| 3 | **The capital does not decide the election.** The first three districts hold 13 seats and 11 win. The winning bot takes all 13 before Act IV. | Act IV, the climax, is optional. |
| 4 | **Awareness is pinned near the top** (85–98 for any active play). | The four regime stances become one; custody is always the longest length; the "sail for the mainland" ending is always open. |
| 5 | **There is no on-foot play at all**, and no characters are modelled. Talking is "press E from the boat". | §8 and the Day 1 first-time experience (§18.2) depend on it. The slice called "built" is missing one of the game's two modes. |
| 6 | **The player cannot see why a household changed its mind.** The reason is stored but no screen shows it; there is no house inspection and no map. | Pillar 2 ("the player can always see why") is not met. |
| 7 | **Whole systems exist only as a number or not at all:** gambits, skills and XP, weather, tides, hull and transmitter condition, mines, searchlight towers, the journal, the election board, Election Day, Count Night, endings. | Expected for this stage, but the roadmap schedules most of them *after* the acts that depend on them. |
| 8 | **The GDD contradicts itself** in about 25 places (Part 2), and still describes a human team, Steam and Steam Deck. | It is the single source of truth; every AI session reads it. |
| 9 | **Nobody has played the game by hand.** P0 and P1 were checked by scripts driving Play Mode. | "Fun for 30 minutes" (the P0 gate) is unproven. Everything after it is built on that. |
| 10 | **Re-running the scene builders wipes hand edits**, and tuning numbers live in three places (GDD, C# defaults, assets). | Breaks the project's own rule that generated scenes stay hand-editable; tuning silently drifts. |

---

## Part 2: Where the GDD contradicts itself or leaves a gap

### 2.1 Rules that conflict
| # | Where | Conflict |
|---|---|---|
| 1 | §6.4 vs §18.2 | §6.4: the Fact Desk checks claims **every night**. §18.2: exposure checks **begin on Day 14**, when Marr opens the Fact Desk. |
| 2 | §6.4 vs §10.2 | §6.4 says every claim is checked every night automatically. §10.2 lists "expose a claim" as one of the regime's limited nightly moves. It cannot be both. |
| 3 | §22 vs §3.1, §10.5 | The demo is "Prologue + Act I, **ending on the Tea Duel**". The Tea Duel is Days 5–9; Act I ends on Day 14. |
| 4 | §3.2 vs §10.1 | Lie Low gives Awareness −8. §10.1 gives −2 every night and a further −3 after a quiet day. The GDD does not say whether these add up (in code they do: −13). |
| 5 | §4.4 vs §4.8 | Fraud happens "without Poll Watchers"; it stops with "2 or more". **One** Watcher is undefined. |
| 6 | §7.7 vs the story | The Jammer comes from Amos in Act II. The story contract unlocks it at Refit I, the end of Act I (flagged as pending in `DECISIONS.md`). |
| 7 | §11.1 vs §7.6 | "Clean Carrier" is both an Engineering perk (Heat −20%) and the Transmitter level 3 special (Long broadcasts at full Clarity). |
| 8 | §11.1 vs §7.6 | The Seamanship perk "Ghost Throttle" and the Silent Gear level 5 special "Ghost Run" do the same thing (Slow throttle is silent). |
| 9 | §11.1 | Level cap 20 with one perk per level, but 5 skills × 5 tiers = 25 perks. Checks such as *[Streetwise 3]* and "Engineering 2" use a skill level that is never defined. |
| 10 | §9.2 vs §7.7 | Leaflets give +5 Support from the War Room and +3 from the Leaflet Cannon; both add Awareness +2. Intended or not, it is not explained. |
| 11 | §3.1 vs §10.5 | **Snap Election** moves the vote to Day 53. Nothing says what happens to the Day 56 newspaper, the Day 59 Last Frequency duel, Act IV's length, or the Postponement gambit (trigger "Day 52+"). |
| 12 | §14.2 vs §3.1 | Custom countdown of 50–75 days, but the register closes on a fixed Day 50 and acts start on fixed days. On a 50-day game the register closes on Election Day. |
| 13 | §13.4 | The archivist table uses "Exiled", which is not a value of any ending variable (presumably the *Over the Horizon* ending). |
| 14 | §13.4 | The Silent Tower layer applies to endings 1–9, including *The Long Silence*, where the polls never open and there is no Count Night for it to follow. |
| 15 | §13.3 | *The People's Signal* is evaluated before win or loss, but Layer 2 (the Count Night choice) is "win endings only". Whether a People's Signal loss gets that choice is not stated. |
| 16 | §4.4, §4.9 | "Six small islands" lose their ferries, but the GDD never says which households live on them. (The code picks six whole constituencies, 180 households, which is 28% of the electorate, not "small islands".) |
| 17 | §6.1, §6.6 | Anticipation needs silence "after a **strong** broadcast". "Strong" is not defined (the code uses "not Short"). |
| 18 | §6.1 vs §6.5, §7.7 | Broadcast lengths are 30 s / 90 s / 3 min, but airing takes "a few seconds" of real time (4 / 7 / 11 s in code). The Recording Buoy still plays for "2 minutes" and frequency hopping happens "during Long broadcasts", which are 11 seconds long. |
| 19 | §6.5 vs §3.2 | Heat falls 2 per real minute; a day is 10–15 real minutes. One Standard broadcast's Heat lasts the whole day, so the decay rule changes nothing. |
| 20 | §3.2 vs §4.9, §7.2 | A normal day runs 15 in-game hours in 10–15 minutes; Election Day runs 12 hours in about 25 minutes. Two clock speeds, never stated. Tides "every 6 in-game hours" turn every 4–6 real minutes. |
| 21 | §9.1 vs §7.1a | Each crew member gives 1–2 AP, and up to 2 crew sail with Wren. The GDD does not say whether crew at sea still work the War Room, or what decides 1 versus 2. |
| 22 | §4.7 | Polls project seats but do not say whether they include the regime's planned fraud. (In code they do not, so every poll flatters the Lantern in unwatched seats.) |

### 2.2 Statements left over from older decisions
| Where | Stale text | Replaced by |
|---|---|---|
| §16 | "Steam Deck: text ≥ 9 px at 1280×800; 30 and 40 fps presets" | No Steam Deck (2026-12-17) |
| §17.5 | AI voices "declared in the **Steam** AI disclosure" | Epic store, no disclosure field (2026-12-19) |
| §2 | "full voice acting for main characters" | AI-designed voices for every line (2026-12-18) |
| §21 | "you plus a core team of 3–4, with contractors"; "P2 **Funding gate**: publisher, fund, grant or crowdfunding" | AI builds it; no business or funding work; P2 is "Announce" |
| §21, §22 | P1 is "the pitch, festival and **Next Fest** demo" | Epic has no Next Fest |
| §19.1 | "Ink … **or** Yarn Spinner" | Ink chosen and in use |
| §19.3 | The three jam level layouts become the cores of three districts | Environment art is procedural (2026-12-19) |
| §21 cut list | Offered as the fallback | Kept only as an emergency brake (2026-12-19) |

### 2.3 Design holes (rules that exist but do no work)
- **The Fearful tone has no reason to exist.** No voter type likes it (§5.2), and it adds Fear, which lowers turnout for the player's own voters (§4.4, §6.1).
- **Mood** changes how tones land (§5.1) but the GDD never says what changes a household's mood. In code it is random at the start and never changes.
- **Shutters** (Fear above 60) are described only as a look. They do not block a broadcast or a conversation.
- **Trust** only ever rises (+1 per honest broadcast heard). Being caught lying costs Support and Integrity but not Trust, the one value that is about believing the station.
- **Parts income** of "about 4,800 per campaign" (§7.6) has no sources that add up to it, and relay towers (§9.2) draw from the same pool.

---

## Part 3: The game as built against the GDD

### 3.1 Simulation (pure C#)
Matches the GDD: the household model, the broadcast formula, Voice costs and sleep, Integrity costs, the turnout formula, choice noise, fraud rates, result bands, registration, poll margins, word of mouth, influencer bonuses, rations, fear decay, state radio, module costs and refit caps, gadget uses.

| # | GDD | Code | Evidence |
|---|---|---|---|
| 1 | 40 influencers, about 10 per district (§8.2) | One per constituency: 21 | `IslandGenerator.cs:141-150` |
| 2 | 20 gambits with triggers, clues and counterplay (§10.4–10.5) | No gambit code. The bot subtracts a number of days | `BotOptions.daysLostToGambits` |
| 3 | Register Purge, Snap Election, Ferry Cancellation, Ballot Box Swap | Absent (ferries are a flag in the election plan) | `ElectionSystem.cs` |
| 4 | Clean count, Fraud Evidence, ending evaluation (§13) | Absent | — |
| 5 | Skills, XP, perks (§11.1) | Absent. All five tones are always available | `Campaign.CanBroadcast` |
| 6 | Each crew member gives 1–2 AP (§9.1) | A flat 3 AP whoever has joined | `WarRoomConfig.crewAp` |
| 7 | Smuggle needs Pell, Rally needs Mags, Investigate needs Lena (§9.2) | Anyone can order anything | `Campaign.Order` |
| 8 | Investigate turns a Rumour into a Fact **or proves it false** (§9.2) | Always succeeds. A rumour has no hidden truth | `Campaign.cs` Investigate case |
| 9 | Heat falls during the day (§6.5) | `heatDecayPerMinute` is never read; Heat resets to 0 at dawn | `BroadcastConfig.cs`, `Campaign.EndDay` |
| 10 | "Expose a claim" is a regime move (§10.2) | It is an **extra** full pass on top of the nightly check | `FactDesk.RunChecks` |
| 11 | Fact Desk opens on Day 14 (§18.2) | Checks run from night 1 | `Campaign.EndDay` |
| 12 | Ferry: up to 8 households per trip (§4.9) | A whole constituency is ferried or not | `ElectionDayPlan.ferried` |
| 13 | Custody: crew on autopilot at 60% (§10.6) | The player still runs the War Room with 60% of the AP | `Campaign.ActionPoints` |
| 14 | Custody: high-Trust districts light lanterns in protest (§6.6) | Absent | — |
| 15 | Hull, Transmitter condition (§7.1) | Absent | `BoatState.cs` |
| 16 | Levels 4–5 need salvage items (§7.6) | Blocked outright ("Needs a salvage item"), no items exist | `Campaign.CanUpgrade` |
| 17 | Difficulty: patrol detection, gambit count (§14.1) | Not applied anywhere. Fuel changes only the starting tank | `SimConfig.ApplyDifficulty` |
| 18 | Custom difficulty, countdown 50–75 days (§14.2) | Absent; act start days and the register day are fixed | `SimConfig.cs` |

Also in code but **not in the GDD** (each marked "proposed" in the config): Awareness +1 per broadcast and +3 at high Heat; +10 on capture; counter-broadcast −6 Support; intimidation +10 Fear; nightly income of Funds and Volunteers per led seat; starting resources; smuggling amounts; relay towers adding ×1.5 range; influencer network of 12 households; the six "island" constituencies; evidence bonus scaled by Clarity. These are real rules of the game today and belong in the GDD or should be removed.

**An exploit:** the regime always tries to arrest the *first* won influencer in the list (`RegimeAI.ChooseMoves`). Protecting that one person every night blocks every arrest.

### 3.2 Unity side: behaviour that differs
| # | GDD | Code | Evidence |
|---|---|---|---|
| 1 | Night starts when Wren reaches a safehouse after 21:00 curfew (§3.2) | The day ends at 21:00 wherever the boat is; dawn moves the boat home | `CampaignRunner.cs:84` |
| 2 | Lie Low and Travel (§3.2) | `Campaign.LieLow()` exists but nothing calls it; Travel absent. An "end day" key (N) exists instead | `HudPanel.cs:97` |
| 3 | A DF boat can't see Wren (§7.3) | DF boats run the full patrol AI: they see, chase and seize | `P0SceneBuilder.cs:462`, `PatrolAI.cs` |
| 4 | Heat ≥ 70: two DF boats, a cutter, searchlights turn (§6.5) | Only DF boats react, and only at the moment a broadcast lands | `DFBoat.cs:40-44` |
| 5 | Lockdown seals the area (§6.5) | A flag that blocks more broadcasts; nothing in the world changes | `Campaign.cs` |
| 6 | Fog halves vision for everyone (§7.2) | Fog is visual only; patrols see through it | `PatrolAI.cs:97-108` |
| 7 | Curfew: any boat is Suspicious on sight (§7.3) | Patrols freeze at night | `PatrolAI.cs:131` |
| 8 | Reefs damage the Hull (§7.1) | A reef costs fuel and stops the boat | `ReefHazard.cs` |
| 9 | Engine noise shown as a ring (§7.1) | HUD text; the ring on screen is broadcast range | `HudPanel.cs:153` |
| 10 | 3 gadget mounts, keys 1–3 (§7.7, §16) | Two actions, two HUD slots. Only the Decoy Buoy and Jammer do anything; other gadgets spend a use for nothing | `GadgetLauncher.cs` |
| 11 | Composer: preview **map**, Integrity preview, named evidence cards, Calder's voice (§6.1, §18.1) | One line of text; evidence is "Fact ×n"; voices are Wren or a won influencer | `ComposerPanel.cs` |
| 12 | Heat preview | Shows the raw Heat, ignoring relays and the Antenna module, so it can be wrong | `ComposerPanel.cs:214` |
| 13 | Opinion lens: a map with Support, Fear, Interest, registration, links, projected winners (§5.4) | Tints houses in the 3D world by Support, Fear or registration | `HouseView.cs:183-196` |
| 14 | HUD shows little; the rest "only when needed" (§18.1) | Always shows Integrity, Awareness, the objective, a boat line and a controls hint; no compass | `HudPanel.cs:142-156` |
| 15 | Title: Continue, New Campaign, Load Reel, Settings, Extras (§18.1) | Continue, New, Quit; one autosave slot; no difficulty choice | `TitleMenu.cs` |
| 16 | War Room: a 3D table with crew figurines (§9.1) | A flat panel of buttons | `GameUI.uxml` |
| 17 | Custody: 3–5 minutes of prison play per day (§10.6) | One story menu per day; the cell reuses the interrogation room | `Systems.ink:63-99` |
| 18 | Interrogation answers checked against what the interrogator knows (§10.7) | Answer types are read from the story but not used | `StoryChoice.cs` |
| 19 | No forced quick-time events (§15) | The Tea Duel timer runs in real time and cannot be paused or slowed | `StoryDirector.cs:258-262` |
| 20 | Reduced motion, camera shake, toggle-not-hold (§15) | Saved and shown in the menu, but nothing reads them | `GameSettings.cs` |
| 21 | Colour-blind: lanterns change **shape** (§15) | Only the lens colours change | `LensPalette.cs` |
| 22 | Full rebinding, full controller support (§15) | Keyboard-only rebinding of some actions; menus have no controller focus code | `SettingsPanel.cs` |
| 23 | Gamepad Start pauses (§16) | Start **ends the day** | input actions asset |

### 3.3 Not built yet (by GDD section)
| § | Feature | State |
|---|---|---|
| 3.2 | Travel, quiet-day montage, Lie Low on a button | Absent |
| 3.3, 17.1 | Episode recaps "Previously on…", reel saves, stingers | Episode cards only |
| 4.6–4.10 | Registration on screen, election board, Poll Watcher assignment, Election Day, Count Night | Simulation only; no screens |
| 5.4 | House inspection, links view, map | Absent |
| 6.5 | Frequency hopping, storms, relay towers in the world | Absent (relays are a counter) |
| 6.8 | Microphone Mode | Absent |
| 7.1 | Hull and Transmitter condition, sleeping aboard | Absent |
| 7.2 | Weather, tides; districts 2–4 | Absent (wind exists) |
| 7.3 | Searchlight towers, mines, checkpoints, Curfew Week | Absent |
| 7.4 | 10 of the 12 ways past a patrol | Line of sight, the sail and two gadgets exist |
| 7.5–7.8 | Visible refits and modules, salvage items, wrecks, 4 gadgets, cosmetics, gifts, Ship's Log | Absent |
| 8 | Towns on foot, social stealth, eavesdropping, photographing evidence | Absent |
| 10.3–10.5 | 5 of 6 duels; 19 of 20 gambits | Tea Duel and the Friendly Questioning exist |
| 11 | Skills, loyalty, 4 of 6 companions | Absent |
| 13 | Endings, layers, epilogue, replay features | Absent |
| 14 | Difficulty select, custom settings, dynamic help, Ironman | Absent |
| 18.1 | Journal, map, election board, Count Night | Absent |

### 3.4 Bugs found while reading (not yet run)
1. After night 14 the HUD shows "Day 15 · Act II · Foundry Bay" although the slice has stopped (`HudPanel.cs:142-144`).
2. **Continue from a Day 15 autosave can leave the player stuck:** the clock and boat are frozen and the summary only opens through the War Room (`CampaignRunner.cs:82,126`).
3. Save-and-quit in the middle of a day does not save the hour or the boat's position; Continue restarts the day at 06:00 with the Voice already spent (`SettingsPanel.cs:165`).
4. Story progress is saved only when a scene ends; quitting during a sailing objective probably replays the scene (`StoryDirector.cs:231`).
5. Patrols keep moving on a custody day while the boat is frozen, and `Campaign.Capture()` does not guard against a second capture (`PatrolAI.cs:131`).
6. Gadgets cannot affect Varro's cutter in the fog chase: it starts inactive and is never added to the launcher's list (`GadgetLauncher.cs:35`).
7. A new tape overwrites the only save at the first dawn, without asking.
8. The Day 14 summary hard-codes district 0 and "of 4" (`WarRoomPanel.cs:173-180`).

### 3.5 Project rules the code breaks (AGENTS.md)
- **Tunable GDD numbers in MonoBehaviours, not ScriptableObjects:** patrol cone and seize values, gadget ranges, boat handling, day length, air times, the duel timer (`PatrolAI`, `GadgetLauncher`, `LanternBoatController`, `CampaignRunner`, `BroadcastStation`, `StoryDirector`). Literals inside logic in `HouseView`, `PatrolAI`, `DialoguePanel`.
- **Simulation numbers live in three places:** the GDD, `SimConfig.CreateDefault()` in C#, and the `SimConfigAsset`. Tests and the bot use the C# copy; the game uses the asset. Nothing checks they agree.
- **Generated scenes are not hand-editable in practice:** `P0SceneBuilder.BuildAll` rebuilds every scene from empty and the P1 builder always calls it first, deleting the NavMesh on the way (rule 9).
- **Static mutable state:** static events on `SalvagePickup` and `ReefHazard`; public static `ActOneBeats.FirstMeeting`.
- **Public fields** throughout `GameSettings`.
- **Jam content is still in the project:** `Assets/Scenes`, `Assets/Scripts`, `GameManager.cs` and the unlicensed third-party art.
- **Shared docs are out of date:** `STATUS.md` is over its own 60-line limit and says nothing since "p0 completed" is committed (a "p1 completed" commit exists); the `ARCHITECTURE.md` target tree names classes that do not exist (`IntegrityLedger`, `SilenceTracker`, `HeatSystem`, `GambitDirector` …).

---

## Part 4: Other documents against the GDD
All 16 other documents and the 13 Ink story files were compared with the GDD. Wren is they/them everywhere; no real party, politician, flag or election appears in story text; no violent act is shown.

### 4.1 Story and rules that disagree
| # | Conflict |
|---|---|
| 1 | **Fact Desk start, three versions:** GDD §18.2, the script and the story outline say Day 14; `INK_CONTRACT.md` plays the Fact Desk stinger "after the Day 7 newspaper"; the P1 playtest kit expects "the Fact Desk mocking a claim" in Days 1–8. The Whisper also announces it during the Tea Duel (Days 5–9). |
| 2 | **On foot:** the script's Act I scenes (café, church, back room) are written as on-foot scenes and §18.2 puts the first town on foot on Day 1. The build talks from the boat, and roadmap P1 has no on-foot item at all. |
| 3 | **Tea Duel trigger:** GDD §10.5: Days 5–9 at the first guarded port, after a papers check. Ink contract: "the first capture, or dawn of Day 9". So an ordinary seizure in that window gives a 1-day tea duel instead of 2–6 days of custody. |
| 4 | **Tea Duel rules that are not in GDD §10.7:** a "Prepared" answer type, a Composure threshold (6 on a 0–10 scale, set in the Ink file), a confession that raises Awareness. §6.2 says interrogation answers cost Voice; the Ink spends none. |
| 5 | **Lena's recruitment needs a Fact card** (`ActI_Lena.ink`), but no story scene gives one before she joins, and §8.3 says Facts come from documents, photographs or Lena herself. Needs a hands-on check that she can always be recruited. |
| 6 | **Lena and the fog chase can land on the same morning:** "first morning after the Tea Duel" (Day 10 if the duel is Day 9) and "morning of Day 10". |
| 7 | **Starting tones:** §6.1 starts with Hopeful and Solemn; the Prologue offers Hopeful, Angry and Solemn. |
| 8 | **Local issues:** §5.2 has 3 per district (12). The Ink contract discovers one per constituency (4 in the Reach), and the Prologue adds "Tobias's arrest" as another. The Reach example is "confiscated nets" in the GDD and "fish prices" in the script. |
| 9 | **Boat name:** §7.1 renames the boat in the Prologue; §7.5 and the Art Bible paint the new name on at Refit I, and §7.5 still calls the Act I boat "the Marigold". |
| 10 | **Refit I:** end of Act I (§7.5) or the night of Day 12 (contract). Roadmap P1 limits modules to levels 1–2, but Refit I raises the cap to 3. |
| 11 | **DF boats on Day 1:** the script's tutorial teaches Heat and DF boats; §10.1 says the Dismissive stance has no DF boats; §6.5 says Heat ≥ 40 always sends one. |
| 12 | **Register deadline:** Day 50 is in Act IV (Days 46–59), but the Bible, the outline and roadmap M2 place "the registration deadline" in Act III. |
| 13 | **Prison:** the Bible puts the prison on Prison Island in the capital (Act IV's district), yet Act I custody, the Act II cellmate and the Act III prison break all need it earlier. |
| 14 | **Duels may never happen:** the Echo's Mirror Broadcast only occurs if *The Double* gambit is drawn (6–9 of 20 are), but §20 counts 6 duels as content every player sees. |
| 15 | **Night sailing is undefined:** §3.2 ends real-time play at 21:00, but the Prologue, the fog chase, the Quiet Marsh duel, "running dark" and the 24 m night searchlight all need real-time night. |
| 16 | **Hale's addresses:** "nightly" but "about 30" for 60 nights; the template airs them before the War Room while reporting arrests that happen after it; the planned `hale_addresses.ink` does not exist (one fixed Day 14 address does). |
| 17 | **Salvage:** levels 4 and 5 both need a salvage item (18 needed for 9 modules), but §7.6 lists 9 items, one per level 5. |
| 18 | **Varro's Log** decides an ending variable (§13.1) and has no system, quest or roadmap item. Calder's voice card (§6.1) has no unlock. |
| 19 | **Hale is called "the First Minister"** in the address template and the Act I ending; the GDD uses that title only for whoever wins the election. |
| 20 | **Wren's "stubble"** (GDD §10.6, §17.4; Bible; Art Bible) against the Bible's own rule "never give Wren a gendered description". Borderline; the user's call. |
| 21 | **Tuning numbers inside Ink files** (duel threshold, Voice costs, Pressure steps) break the rule that numbers live in the GDD and in config assets. |

### 4.2 Numbers that differ between documents
- **Slice length:** roadmap and P1 kit say 60–90 minutes; 14 days at the GDD's day and night lengths is about 3–4.5 hours. Title card: "about 25 minutes" (GDD) or "about 15" (P1 kit).
- **Performance target:** minimum 1080p 30 fps on a GTX 960 (GDD §19.4) against "60 fps at 1080p on a GTX 1060-class GPU" (Art Bible §13).
- **Schedule:** GDD and roadmap say 33–40 months; the roadmap's own phases add up to about 30–36; the P2 schedule's launch date is about 26 months out while claiming to "keep the GDD durations".
- **Telemetry:** GDD §24 plans opt-in telemetry with 17 events; roadmap P4 says "no analytics".
- **Languages:** the GDD and roadmap P4 ship text in 10 languages; the Epic store kit says English only at launch.
- **Voice:** the store kit promises "voiced from first line to last"; narration and lines with runtime text are not voiced. 214 lines exist of about 12,000.
- **Director's Edition** contents differ between GDD §2 and roadmap P6; the launch discount is "−10%" in one and "if any" in the other.
- **Text size** 9 px (GDD §16, a Steam Deck figure) against 18 px at 1080p (Art Bible §12). **Mines** visible within 15 m (Art Bible) against Pell's 40 m (GDD). **Opinion lens key** M/Tab (GDD) against L (STATUS).

### 4.3 Stale text in other documents
- **`AUDIO_DIRECTION.md`** is the worst: §5.2–5.4 still describe casting calls, auditions, a voice director, recording sessions and "the Echo is **a human performance**, never a synthetic copy"; §12 keeps old rules saying the final game uses human actors and the AI voices "must never ship"; §3.3 and §9.2 address a human composer; §13 still lists the audio engine as "decision needed (P0)".
- **Steam and Steam Deck:** Art Bible §2, §12, §13; roadmap P2 ("Next Fest") and P5 (Steam branch and review-key wording).
- **Roadmap:** "you plus a small core team", "cast and record", "lead sign-off", and marketing work inside P1, P3 and P4 although marketing is paused. Its cross-cutting rule says AI-generated material is "reference-only", against shipping AI voices and music.
- **`TECH_RISK_REPORT.md`:** Cinemachine "not installed", levers "need approval", "41 tests" (all out of date).
- **`ASSET_LICENSES.md`:** still lists the jam's build scenes; has no rows for the procedural art in its summary; says the final game uses human actors.
- **`P1_PLAYTEST_KIT.md`:** "grey-box art, no voice or music yet".
- **Art Bible §5, §13:** palette textures, decals, Shader Graph and re-coloured jam assets, against procedural vertex-coloured meshes and a hand-written shader.

### 4.4 Guardrails
- **Still in the project and in use by the jam levels:** a model of a real Russian warship with weapon systems and real US election clip-art (`ASSET_LICENSES.md`, both marked "replace in P0"). They break the no-weapons and fictional-world rules. Phase F's gate "no unlicensed assets left" is unmet although P0 is marked done.
- **Borderline, for the user to judge:** "Render unto Caesar" in a sermon (a real ruler and a real scripture); the war dated 1939–1945; the tagline "They have the guns"; sea mines.

### 4.5 GDD scope that no roadmap phase delivers
Towns on foot and social stealth · character models and animation · about 3 hours of cinematics · the 12 shipwrecks · skills, XP and perks · the six loyalty quests (one is named) · Microphone Mode · tape-damage scenes, weekly stingers, recaps, fourth-wall touches, Archive Mode: Plain · Hale's addresses after Act I · difficulty presets, custom settings, dynamic help · photo mode · weather, hidden coves, relay towers · telemetry · the prequel audio drama and art book · detail touches 16–40. The rebuilt plan (Part 6) places each of these in R2 (as a system) and R3–R5 (as content).

---

## Part 5: Design problems and how to improve the game

Each item says what is wrong, the evidence, and a proposed change. Numbers in the proposals are starting points for the balance bot, not final values.

### 5.1 Make lying a real temptation (Pillar 3)
- **Problem.** The Fact Desk re-rolls every unexposed claim every night with a chance that rises each day, for 14 nights. Worked through, a Fabrication survives with a chance of about 1 in 100,000 and a Rumour about 1 in 150. Exposure then takes back 150% of what the lie gave and costs Integrity twice. A lie is a guaranteed loss a few days later. The bot's Fabricator: 0 seats, 60–70 lies exposed, Integrity 0.
- **Proposal.**
  1. Make checking a **limited regime resource**, as §10.2 already implies: the Fact Desk investigates a few claims per night (more at higher stances), each with one roll. Old claims go cold.
  2. Give the player **ways to manage a live lie**: retract it on air (small Integrity gain, lose the Support), bury it under Facts, or have Lena investigate. Rumours get a hidden true or false value, so "investigate" can go either way as §9.2 says.
  3. Exposure costs **Trust** in the households that heard it, so the damage is to belief, not just a number.
  4. Keep the Day 14 opening of the Fact Desk (§18.2): Act I lets the player learn that lies work before learning what they cost.
- **Target for the bot.** A strategy that lies when behind wins about as often as honest play but ends with Mixed or Low Integrity, which leads to *The Lantern Dims* or *Hollow Victory*. The cost of lying is then the ending, as §13 intends, not an automatic defeat.

### 5.2 Make more than one strategy viable, and make difficulty bite
- **Problem.** Balanced: 100% on every preset. Honest broadcasting alone: 30% on Campaign, 0% on Hardline. Long and loud: 5–15%. The gap between them is the War Room; the day phase (the part the player actually plays) decides very little. Hardline averages 16.0 seats against Campaign's 16.2.
- **Proposal.** Set target bands and tune to them with the bot: on Campaign, a careful player wins 60–75% with 11–14 seats; three different approaches (broadcast-led, organiser-led, stealthy and slow) each win at least 40%; Hardline cuts each by about 20 points; Story stays near 100%. Add bot strategies that match how people play (including a mixed liar and a player who gets caught), and make the bot draw real gambits once they exist.

### 5.3 Make the capital decide the election
- **Problem.** Fisher's Reach, Foundry Bay and the Saltmarsh hold 13 of 21 seats. The Balanced bot wins all 13 and averages 3 of the capital's 8.
- **Proposal** (pick one, test with the bot):
  - **A (recommended):** keep the map, and tune so a good player *arrives* at Act IV projected on 8–10 seats: earlier districts erode faster once Wren leaves unless relays and influencers hold them, and the regime's Act IV moves target the player's weakest held seats. The capital then supplies the winning seats.
  - **B:** move seats: fewer in the first three districts, more in the capital.
  - **C:** raise the bar for the best endings (a Clear win or better for *The Lantern Shines*).

### 5.4 Give Awareness a working range
- **Problem.** Three broadcasts a day add more Awareness than the nightly decay removes, so it climbs to the cap and stays. Stances, custody length (always the maximum) and the *Over the Horizon* trigger all lose their meaning. Lie Low is never worth a day.
- **Proposal.** Make decay proportional to the current value, tie the gain to Heat instead of a flat amount per broadcast, and let a Lie Low day drop a whole stance. Target: active play moves between Concerned and Hunting, and reaching Crackdown is a consequence of specific loud choices.

### 5.5 Show the player why (Pillar 2)
- **Problem.** `lastReason` is recorded for every household and shown nowhere. No hover inspection, no map, no links.
- **Proposal.** Build house inspection and the map lens first in the next phase; they are cheap and the pillar depends on them. Add a "what changed overnight" list to the morning (top gains, top losses, each with its reason).

### 5.6 Make the day phase matter
- **Heat** should fall in real time and faster as Wren sails away (the config value exists and is unused), so "broadcast, move, broadcast" is a real pattern. Rescale it to the short air times.
- **DF boats** should hear, not see: they go to where the signal was. That is what makes them different from cutters.
- **Night and curfew:** let the player sail home after 21:00 under curfew rules instead of cutting to night. This is where night stealth lives (24 m searchlights only matter 19:00–21:00 today).
- **Lie Low and Travel** need buttons; the "end day" key should go.
- **Air time:** decide whether a broadcast is seconds or minutes and make frequency hopping, the Recording Buoy and Microphone Mode agree.

### 5.7 Fix or remove rules that do no work
- **Fearful tone:** give it a job (for example: strong against households that already lean Iron Tide, at the cost of Fear and turnout) or cut it.
- **Mood:** let events change it (an arrest makes a street Afraid, a rally Hopeful, exposed fraud Angry) and show it on inspection, or cut it.
- **Shutters:** a shuttered house hears at reduced Clarity and will not open the door, so Fear is visible *and* costly.
- **Influencer arrests:** target the most valuable won influencer, with some randomness, so protection is a choice.
- **Polls:** say whether they include fraud. Recommended: show "if the count is honest" plus a fraud warning for unwatched seats, which teaches Poll Watchers.
- **One Poll Watcher:** define it (recommended: halves fraud).

### 5.8 Custody as a designed experience
A good player is never caught (0 captures for the Balanced bot), so a "never cut" system is seen only through gambits. Keep the scripted Friendly Questioning as the guaranteed first custody, make the prison a real small scene (not a menu), and make the Tea Duel timer pausable or slowable to honour §15.

### 5.9 Scope: test the expensive modes before multiplying them
The decision to keep the whole GDD scope stands. Within it, two things should be **costed once before being built fourteen or forty times**: one town on foot (third-person controller, crowd, checkpoint, one eavesdrop, one photograph) and one modelled, animated character. If either costs far more than expected, the cut list's "dock scenes" option (§21 item 5) is there. Build one, measure, then decide.

### 5.10 Calendar robustness
Define every calendar date relative to Election Day (register closes 10 days before, Election Eve 1 day before), so Snap Election and the custom countdown work without special cases.

---

## Part 6: The rebuilt plan

### 6.1 What is wrong with the current plan
1. **Content before systems.** The roadmap builds Acts II–IV (M1–M3) and only then gambits, full custody, skills and endings (M4–M5). Every act depends on those systems, so the acts would be built twice.
2. **Gates that need people the plan no longer has.** P0, P1 and Alpha gates ask for external playtests, a cast, final art from an artist, 10+ human playthroughs. The decisions removed or postponed all of them, so the gates were skipped ("signed off without playtests") rather than replaced.
3. **"Built" has meant "runs under a script".** No phase so far ended with a person playing.
4. **Dates from a different project.** The schedule keeps durations sized for a 3–4 person team (launch 2029-02-15) while the work is done by AI agents. The real limit now is the user's time to play, listen and decide.
5. **The slice was polished before the loop was proven.** Art, 214 voice lines and music were made for a loop that the balance report already says has one winning strategy.

### 6.2 Principles for the new plan
- **Skeleton first.** Every system exists in grey-box, across all 60 days, before any act is made beautiful.
- **Every phase ends with the user playing a build**, plus bot targets. A script-driven run does not close a phase.
- **The GDD is fixed before code is.** Rules change in the GDD first, then config, then code.
- **The user's hours are the budget.** Each phase states how much of the user's time its gate needs.
- **Don't regenerate; edit.** Scenes become hand-editable for real before more of them are made.

### 6.3 Phases

**R0: Truth pass** (about 1 week of agent work · user: 1–2 hours of decisions)
- Decide the Part 7 questions.
- GDD v1.1: fix every row of Part 2; write the "proposed" code rules (§3.1) into the GDD or remove them; add the missing definitions (skill levels, AP per crew member, island households, clock speeds).
- Sync the other documents (Part 4; `AUDIO_DIRECTION.md` needs the largest rewrite), `STATUS.md` (back under 60 lines), `ARCHITECTURE.md` (target tree marked planned or built).
- Fix the eight bugs in §3.4.
- Split the scene builders so a rebuild can touch one thing (art meshes, a prefab) without rebuilding saved scenes; move MonoBehaviour tunables into config assets; add a test that the config asset equals the C# defaults.
- Remove the jam scenes, scripts and unlicensed art from the project (needs the user's OK, Part 7).
- **Gate:** no open contradiction in the GDD; tests pass; a rebuild keeps a hand-placed test object.

**R1: Prove the loop** (2–3 weeks · user: three play sessions of about 45 minutes)
- Rebalance the simulation to the targets in 5.1–5.4 (bot first).
- Readability: house inspection, map lens, morning "what changed" list.
- Day phase: real-time Heat, DF boats that hear, curfew sail home, Lie Low and Travel.
- Fearful tone, Mood, shutters, polls, one Watcher (5.7).
- Grey-box only. No new art, voice or music.
- **Gate:** the user plays Days 1–7 of Fisher's Reach by hand and (a) can say why a seat moved, (b) was tempted to lie at least once, (c) wants to play Day 8. Bot: three strategies above 40% on Campaign, none at 0% or 100%; Awareness averages 40–70.

**R2: The whole campaign as a skeleton** (6–8 weeks · user: one full run, about 6–8 hours, can be spread out)
- Systems, all in grey-box with placeholder text: gambit director and all 20 gambits; skills, XP and perks; loyalty; custody as a small playable scene; hull, transmitter, weather, tides, mines, searchlight towers; all 6 gadgets; relays in the world; registration, election board, Poll Watchers; **Election Day and Count Night**; the endings evaluator with all 13 endings and 6 layers as text cards; difficulty presets and custom settings; journal; reel saves.
- Three more districts as blockouts (pipeline steps 1–4 only) so the 60 days can be sailed.
- The on-foot controller and **one** grey-box town; one modelled character (the cost test of 5.9).
- Duels as mechanics with stand-in dialogue.
- **Gate:** the bot and the user each finish Day 0 to an ending; the bot reaches at least 10 of the 13 endings across strategies; a save made on any day loads; "why did you win or lose that seat?" can be answered from the screens alone. **Scope review here:** towns on foot and characters are costed, and the user confirms or cuts.

**R3: Vertical slice at final quality** (6–8 weeks · user: play, listen, look; about 6 hours)
- Prologue + Act I only: the on-foot town(s) of Fisher's Reach, Wren and the Act I cast modelled and animated, UI in the final style, comic panels, the 3D War Room table, the "15 detail touches", voice re-takes (including Wren's hoarse and shaken reads), mix pass, performance measured in a focused build.
- **Gate:** the existing P1 gate, with "external playtest score" replaced by: the user's own sign-off plus as many outside players as the user can get (target 5; none is allowed but must be written down as a risk). This is the demo build.
- **Marketing restarts here** (store page, trailer v1), because the game now looks like itself.

**R4: Acts II–IV** (three milestones of about 6–8 weeks each · user: one play of each act)
- Each district through pipeline steps 5–8; its quests, influencers, duels, gadgets, refit and script; script lock before voice generation for that act.
- Systems are already there, so each milestone is content only.
- **Gate per act:** playable start to end at slice quality; bot targets still hold for the whole campaign.

**R5: Election Day, Count Night, endings, replay** (6 weeks)
- Final presentation of what R2 proved: the 25-minute Election Day, the count, the Silent Tower, epilogue panels, the Archive Shelf, Chapter Select, New Campaign+.
- **Gate = Alpha:** feature lock; every ending reached by the bot and at least 4 by a person.

**R6: Alpha → Beta → Release Candidate** (as the roadmap's P4: polish, localization, accessibility, performance, QA).
**R7: Launch and support** (as the roadmap's P5–P6).

### 6.4 Schedule
With agents doing the building, R0–R5 is about 9–11 months of work if the user's gates are met as they come up; R6 depends on localization and outside testing. The 2029-02-15 date is far later than the build needs. **Recommendation:** do not publish a date until the R3 gate, then set it from measured milestone lengths.

### 6.5 What to do first (R0, in order)
1. Answer Part 7.
2. GDD v1.1 (Part 2 fixes and the decided answers).
3. Fix the stuck-save and HUD bugs (§3.4 items 1–3, 7).
4. Make the scene builders non-destructive.
5. Add house inspection (it is small, and R1's gate needs it).
6. Bot: add the capital-dependence, Awareness and lie-viability measures to the report, so R1 tuning has numbers to hit.
7. Update `PRODUCTION_ROADMAP.md`, `P2_SCOPE_AND_SCHEDULE.md` and `STATUS.md` to the new phases once the user agrees to them.

---

## Part 7: Decisions needed from the user
| # | Question | Recommendation |
|---|---|---|
| 1 | Adopt the rebuilt plan (R0–R7, skeleton first) in place of P1–P5? | Yes |
| 2 | Lies: change the Fact Desk to limited checks with ways to manage a lie (5.1)? | Yes |
| 3 | When does the Fact Desk open: night 1 or Day 14? | Day 14 |
| 4 | Capital: tune so it decides the election (5.3 A), move seats (B), or leave as is? | A |
| 5 | Demo end point: the Tea Duel (Day 9) or the end of Act I (Day 14)? | Day 14 |
| 6 | Jammer: Act II (GDD) or Refit I (story draft)? | Refit I, so the slice has two gadgets as the roadmap asks |
| 7 | Fearful tone and Mood: give them a job or cut them? | Give them a job |
| 8 | Is a broadcast seconds or minutes of real time? | Seconds; rewrite the rules that assume minutes |
| 9 | Influencers: 40 (GDD) or 21 (one per seat, as built)? | 40, with one "lead" per seat |
| 10 | Delete the jam scenes, scripts and unlicensed art now? | Yes (they are in git history) |
| 11 | Towns on foot: commit to 14 now, or build one and decide at the R2 gate? | Build one, then decide |
| 12 | Launch date: keep 2029-02-15 or set it after the slice gate? | Set it after R3 |
| 13 | Outside playtesters: can the user get about 5 for the R3 gate? | Yes if possible; otherwise record the risk |
| 14 | Night: is there real-time sailing after 21:00 (curfew), or does the day end there? | Real-time under curfew until Wren reaches a safehouse |
| 15 | Local issues: 3 per district (GDD) or 1 per constituency (story)? | 1 per constituency (21): it matches how the story teaches them |
| 16 | Tea Duel: fixed scene on Days 5–9, or "the first capture"? | Fixed scene; an earlier ordinary capture is a normal short custody |
| 17 | Telemetry: opt-in (GDD §24) or none (roadmap)? | None at launch; less work and no privacy policy |
| 18 | Launch languages: 10 (GDD) or English only (store kit)? | Decide at Alpha; English only until then |
| 19 | Wren's "stubble after custody" against the no-gendered-description rule? | Replace with tired eyes and the borrowed coat |
| 20 | Borderline guardrail lines (Part 4.4): keep or reword? | Reword the sermon line; keep the rest |
