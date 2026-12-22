# SIGNAL STATE — Production Roadmap

**From the current build to a deploy-ready Epic Games Store release.** Version 2.0 · 2026-12-21 (replaces version 1.0 of 2026-12-17)

> - **What to build:** [GDD](SIGNAL_STATE_GDD.md) (v2.0, the fixed master) · **What it means:** [Bible](SIGNAL_STATE_BIBLE.md) · **How it looks:** [Art Bible](SIGNAL_STATE_ART_BIBLE.md) · **Store and legal:** [Publishing Bible](GDD/00_Publishing_Bible.md)
> - This document expands GDD §21 into phases **R0–R7**. Each phase has a **goal**, the **work**, **deliverables**, an **exit gate**, and **the user's time** the gate needs. The reasons for the plan are in the [design audit](reports/DESIGN_AUDIT_AND_REPLAN.md), Part 6.
> - **Who builds it:** AI agents build; one person (the user) plays, listens, looks and decides. There is no team, no hiring and no funding step (GDD §21).
> - **Numbers:** this document holds no game numbers. It points to the GDD section that owns them. Phase sizes are the audit's **estimates**, not promises.
> - **Every scene is built in the Unity Editor and saved, never generated at runtime** (AGENTS.md §6). This applies to every phase below.
> - **Out of scope in every phase:** Steam and Steam Deck, business work (budget, funding, pitching), company and legal setup, hiring and contracts, casting and recording (voices and music are AI-made and ship), analytics.

---

## Principles (audit 6.2)
| Principle | What it means in practice |
|---|---|
| **Skeleton first** | Every system exists in grey-box across the whole campaign before any act is made beautiful, so no act is built twice |
| **The user plays at every gate** | A phase closes only after the user has played a build, plus the balance bot's report against GDD §14.4. A run driven by a script never closes a phase |
| **The GDD is fixed before code is** | A rule changes in the GDD first, then in the config assets, then in code |
| **The user's hours are the budget** | Each phase states how much of the user's time its gate needs |
| **Edit, don't regenerate** | Scenes are hand-editable for real before more of them are made |

---

## Overview
| # | Phase | Agent work (estimate) | The user's time at the gate (estimate) | Ends with |
|---|---|---|---|---|
| **F, P0, P1** | Foundation, grey-box simulation, first pass at Prologue + Act I | done | none (that is the problem: see History) | Closed on script-driven runs |
| **R0** | Truth pass | about 1 week | 1–2 hours of decisions | Documents agree; known bugs fixed; scenes hand-editable; jam content gone |
| **R1** | Prove the loop | 2–3 weeks | three play sessions of about 45 minutes | The user plays the first week by hand and wants to go on |
| **R2** | The whole campaign as a skeleton | 6–8 weeks | one full run, about 6–8 hours, can be spread out | Day 0 to an ending, in grey-box; scope review |
| **R3** | Vertical slice at final quality | 6–8 weeks | play, listen, look: about 6 hours | The demo build; **launch date set; marketing restarts** |
| **R4** | Acts II–IV | three milestones of about 6–8 weeks each | one play of each act | Each act at slice quality |
| **R5** | Election Day, Count Night, endings, replay | about 6 weeks | not estimated in the audit; at least 4 endings reached by hand | **Alpha:** feature lock |
| **R6** | Alpha → Beta → release candidate | depends on translation and outside testing | one full play of the release candidate, plus sign-offs | A release candidate passes the store's checks |
| **R7** | Launch and support | about 1 month, then support | launch-day decisions | Live on the Epic Games Store |

**Schedule (estimate, audit 6.4).** R0–R5 is about 9–11 months of work if the user's gates are met as they come up. R6 depends on translation and outside testing. **No launch date exists, and none is published, before the R3 gate** (GDD §21). The date is set there from the measured length of R0–R3.

```
R0 █
R1  ██
R2    ████████
R3            ████████            ◀ launch date set here; marketing restarts
R4                    ████████████████████████
R5                                            ██████   ◀ Alpha
R6                                                  ████…  ◀ Beta, release candidate
R7                                                        █▶ launch, then support
Marketing: paused ·············▶ beats counted back from the launch date (GDD §22)
```

---

## History: F, P0 and P1 (done)
These phases are closed. They produced real work: a clean project skeleton, a tested pure C# simulation, the balance bot, the Fisher's Reach district, the Prologue and Act I story in Ink, a first pass of art, voice and music.

**They were closed on script-driven runs.** No person played a build to close any of them. The gates below were not met and are not forgotten: each one moves into a new phase.

| Old phase | Gate that was not met | Where it goes now |
|---|---|---|
| **F** | "No unlicensed assets left in the project": the jam scenes, scripts and third-party art were still there when the phase closed (removed 2026-12-22), including two items that break the design guardrails (audit 4.4) | **R0** |
| **P0** | Outside playtesters say the loop is fun and can explain why a seat moved | Hands-on play by the user: **R1**. Outside players: **R3** |
| **P0** | The balance bot shows several ways to win and lose: it showed one winning strategy ([BALANCE_REPORT.md](reports/BALANCE_REPORT.md)) | **R1** (targets: GDD §14.4) |
| **P0** | Keyboard and gamepad input pressed by a person ([TECH_RISK_REPORT.md](reports/TECH_RISK_REPORT.md), open items) | **R1** |
| **P1** | Towns on foot: the story's Act I scenes are written on foot and GDD §18.2 puts the first town on foot on Day 1, but the build talks from the boat | System and first town: **R2**. Fisher's Reach towns at final quality: **R3** |
| **P1** | Outside playtest score; no placeholder art, audio or voice; every slice system final; frame rate on the target machines | **R3** |
| **P2** | Store page live; dated schedule agreed | Removed. No funding or announce phase. Marketing restarts at the **R3** gate ([P2_SCOPE_AND_SCHEDULE.md](P2_SCOPE_AND_SCHEDULE.md)) |

The old phases P3, P4, P5 and P6 were never started. Their content is in R4–R7.

---

## The district pipeline (used in R2, R3 and R4)
Every district and interior goes through the same steps, **all in the Unity Editor**:
| Step | What happens | Done when |
|---|---|---|
| 1. **Paper map** | Constituencies, towns, channels, reefs, patrol lanes, wrecks on a 2D map | The user approves the map |
| 2. **Blockout** | Grey-box islands, water, houses (prefab placeholders with household IDs) placed in the district scene and saved | Sail around it; every constituency reachable; scale feels right |
| 3. **Gameplay pass** | Patrol routes, searchlight towers, tides, hiding spots, quests, influencers, dialogue triggers | Every activity in the district can be done by hand |
| 4. **Simulation hook-up** | `HouseholdAuthoring` check: every household in the data has a house in the scene; constituency volumes | Zero validation errors |
| 5. **Art pass** | Final models and props, toon shader, outlines, Returning Colour states | Passes the Art Bible 3-second test |
| 6. **Lighting pass** | Day, dusk, night, storm; lantern and window emissives; light budget | Meets the frame-rate targets (GDD §19.4) |
| 7. **Audio pass** | Ambience, sound stealth sources (bells, dogs, gulls), music cues | Mixed and balanced |
| 8. **Polish and detail touches** | Children's games, graffiti, gifts, Ship's Log entries | The user signs off |

| District | Steps 1–4 | Steps 5–8 |
|---|---|---|
| Fisher's Reach | done (P0), re-checked in R1 | R3 |
| Foundry Bay, the Saltmarsh, Capital Harbour | R2 | R4, one district per milestone |

A scene that has passed a step is **edited, not rebuilt**: after R0 a generator may add or refresh one thing (a mesh, a prefab) but never wipes a saved scene.

---

## Phase R0: Truth pass (estimate: about 1 week · the user: 1–2 hours of decisions)
**Goal:** one consistent set of rules and a project that is safe to build on. Nothing new is added to the game.

**Work, in this order** (audit 6.5)
1. **Decisions:** the user answers the audit's Part 7. *(Done: recorded in GDD §25.)*
2. **GDD v2.0:** every conflict and gap in audit Part 2 fixed; the rules that lived only in code written down. *(Done 2026-12-21.)*
3. **Bugs** (audit 3.4, all eight). First the ones that can lose a save or strand the player: the Day 15 HUD line, the stuck Continue from a Day 15 autosave, save-and-quit in the middle of a day, the new tape that overwrites the only save without asking. Then: story progress saved only at a scene's end, patrols moving on a custody day and the missing second-capture guard, gadgets that cannot affect Varro's cutter, the hard-coded Day 14 summary.
4. **Scene builders made non-destructive** (audit 3.5): split so a rebuild can refresh one thing without rebuilding saved scenes or deleting the NavMesh.
5. **Project rules** (audit 3.5):
   - tunable numbers moved out of MonoBehaviours and Ink files into config assets;
   - a test that the config asset equals the C# defaults, so the bot and the game use the same numbers;
   - static mutable state removed (`SalvagePickup`, `ReefHazard`, `ActOneBeats`);
   - public fields in `GameSettings` made private and serialized.
6. **Jam content removed (done 2026-12-22)** (GDD §19.3; audit 4.4): the jam scenes, scripts, `GameManager.cs` and the unlicensed third-party art, including the warship model and the election clip-art. Removed through the MCP so references stay intact; `ASSET_LICENSES.md` updated.
7. **Other documents brought in line with GDD v2.0** (audit Part 4): this roadmap, the scope and schedule document, the playtest kits, the audio direction, the Art Bible, the store kit, the asset licence list, the Ink contract and story files where they disagree with the rules (audit 4.1), `STATUS.md` back under its line limit, the `ARCHITECTURE.md` target tree marked planned or built. The borderline sermon line is reworded (audit 4.4).
8. **Balance bot report extended** with the measures R1 needs: dependence on the capital, the Awareness range, whether lying is viable (targets: GDD §14.4).

House inspection is R1 work, but it is small and R1's gate needs it, so it may start as soon as items 1–4 are done.

**Deliverables:** GDD v2.0 · documents that agree with it · a build with the eight bugs fixed · non-destructive scene tools · a project with no jam content · an extended bot report.

**Exit gate**
- [ ] No open contradiction in the design documents
- [ ] All EditMode tests pass, including the new config-equality test
- [ ] A scene rebuild keeps a hand-placed test object
- [x] (2026-12-22) No jam scene, jam script or unlicensed asset is left in the project; every remaining asset has a row in `ASSET_LICENSES.md`
- [ ] The user has made a new tape, quit in the middle of a day and continued, without losing anything

**The user's time (estimate):** 1–2 hours, mostly decisions, plus a short save-and-continue check.

---

## Phase R1: Prove the loop (estimate: 2–3 weeks · the user: three play sessions of about 45 minutes)
**Goal:** the core loop (sail, broadcast, night) is worth playing and can be understood from the screen, **before** anything else is built on it. Grey-box only: no new art, voice or music.

**Work**
- **Rebalance, bot first.** Tune the simulation until the balance bot meets the targets in GDD §14.4. This applies the redesigned rules:
  - the Fact Desk (GDD §6.3, §6.4): limited checks, claims that go cold, ways to manage a live lie, the Day 14 opening;
  - the capital decides the election (GDD §4.2, §5.3, §10.2);
  - Awareness with a working range (GDD §10.1);
  - new bot strategies that match how people play (a mixed liar, a player who gets caught).
- **Readability** (GDD §5.4, §18.2): house inspection with the plain-language reason, the map and opinion lens, the morning "what changed overnight" list.
- **Day phase**
  - Heat that falls in real time and faster as Wren leaves (GDD §6.5).
  - DF boats that hear and never see (GDD §7.3).
  - Curfew sailing to a safehouse (GDD §3.2).
  - Lie Low and Travel chosen on the map; the "end day" key removed (GDD §3.2, §16).
  - Broadcast length in seconds, with the rules that depend on it (GDD §6.1).
- **Rules that did no work, given a job:** the Fearful tone, Mood changed by events, shutters, honest-count polls with the "count at risk" stamp, one Poll Watcher (GDD §4.7, §4.8, §5.3, §5.4, §6.1).
- **Controls** brought in line with GDD §16 for everything the build already has.
- **Hands-on input check** with keyboard and with a gamepad (the open item from P0).

**Deliverables:** a grey-box build of Days 1–7 of Fisher's Reach · a new balance report against GDD §14.4 · the playtest kit updated for the new controls and screens.

**Exit gate**
- [ ] The user plays Days 1–7 of Fisher's Reach **by hand** and:
  - can say why a seat moved, from the screens alone;
  - was tempted to lie at least once;
  - wants to play Day 8.
- [ ] The balance bot meets GDD §14.4 on Campaign difficulty for the measures that can be judged this early: several strategies viable, none always winning or always losing, Awareness inside its range, lying viable at a cost
- [ ] The gate questions of GDD §24 are answered and written down ([playtest kit](playtest/P0_PLAYTEST_KIT.md))

**The user's time (estimate):** three play sessions of about 45 minutes, so tuning can happen between them.

---

## Phase R2: The whole campaign as a skeleton (estimate: 6–8 weeks · the user: one full run of about 6–8 hours)
**Goal:** every system in the GDD exists and works together from Day 0 to an ending, in grey-box with stand-in text. After this phase, the later phases add content only.

**Work: systems** (all grey-box; stand-in text, no final art, voice or music)
| Area | Systems | GDD |
|---|---|---|
| **Regime** | The gambit director and the whole gambit deck with clues and counterplay; the bot draws real gambits. Searchlight towers, mines, checkpoints, Curfew Week. Hale's addresses built from the template after the regime turn, with stand-in text | §7.3, §10.2–§10.5, §17.5 |
| **Duels and custody** | The duel framework with every Chorus duel as a mechanic and stand-in dialogue. Custody as a small playable scene in the harbour lock-up; interrogation; the crew on autopilot. The Tea Duel timer honours the relaxed-timers setting | §10.3, §10.6, §10.7, §15 |
| **Progression** | Skills, XP and perks. Loyalty, with the loyalty quests as stand-ins. All companions present as stand-ins, with crew stations | §7.1a, §11 |
| **Boat** | Hull and Transmitter condition; sleeping aboard and hidden coves; weather and tides; every gadget; every way past a patrol; refit stages and module levels with stand-in meshes; wrecks and salvage items; cosmetics, gifts and the Ship's Log as data | §7 |
| **Broadcast** | Relay towers in the world; frequency hopping; storms; the Echo effect; Microphone Mode in a first working form, off by default | §6.5–§6.8 |
| **Election** | Registration on screen; the election board; Poll Watcher assignment; **Election Day**; **Count Night** | §4.6–§4.10 |
| **Endings** | The endings evaluator; every headline ending and every ending layer as a text card; epilogue slides as text | §13 |
| **Campaign frame** | Difficulty presets, custom settings, dynamic help, Ironman. Journal and map. Reel saves; a save made on any day loads. Episode framing: recaps, weekly stingers, tape-damage scenes, the fourth-wall touches and Archive Mode: Plain, all with stand-in text. The quiet-day montage | §3.2, §3.3, §14, §17.1, §17.3, §18.1 |
| **Story plumbing** | The quest system, with main and side quests as stand-ins; all influencers as data; cinematic and comic-panel playback with stand-in panels; a basic photo mode | §8.2, §17.2, §17.4, §20 |

**Work: world**
- **Three more districts as blockouts** (pipeline steps 1–4 only), so the whole campaign can be sailed.
- **The cost test** (audit 5.9; GDD §23):
  - the on-foot controller and **one** grey-box town: crowd, social stealth, a checkpoint, one eavesdrop, one photograph (GDD §8);
  - **one** modelled and animated character.
  - The agent time and the user's review time for each are written down.

**Not built, by decision:** telemetry (GDD §24). A tester build may write a local log file that the tester chooses to share; that is R6 work.

**Deliverables:** a grey-box build of the whole campaign · a bot report for the whole campaign against GDD §14.4 · a written cost for one town on foot and one character.

**Exit gate**
- [ ] The balance bot and the user each play from Day 0 to an ending
- [ ] Across its strategies the bot reaches at least 10 of the headline endings (GDD §13.2)
- [ ] A save made on any day loads
- [ ] "Why did you win or lose that seat?" can be answered from the screens alone
- [ ] GDD §14.4 holds for the whole campaign
- [ ] **Scope review:** with the measured costs in hand, the user confirms the full scope or applies the cut list (GDD §21). This is the only planned point where the cut list is opened

**The user's time (estimate):** one full run, about 6–8 hours, which can be spread over several days, plus the scope decision.

---

## Phase R3: Vertical slice at final quality (estimate: 6–8 weeks · the user: about 6 hours)
**Goal:** the Prologue and all of Act I look, sound and play like the finished game. This build is the demo (GDD §22).

**Work** (Prologue + Act I only)
- **Fisher's Reach:** pipeline steps 5–8 on the district, its town or towns on foot (as confirmed at the R2 scope review), its wrecks and hidden coves, and the interiors (the Lighthouse War Room, the lock-up and interrogation room, the Archive).
- **Characters:** Wren and the Act I cast modelled and animated.
- **Presentation:** UI in the final style; comic panels; Act I's cinematics; the 3D War Room table; the Lantern Tapes frame for these days (cold open, recaps, the first stingers, the late title card); photo mode at slice quality; the first set of detail touches.
- **Story content:** Act I's quests, influencers, local issues, loyalty beats and Hale's addresses in final text; the Tea Duel and the fog chase as final set pieces; Refit I and its gadget visible on the boat (GDD §7.5).
- **Voice and music:** AI-made voice re-takes for the final script, including Wren's hoarse and shaken reads (GDD §6.2); music for the slice; a mix pass ([AUDIO_DIRECTION.md](AUDIO_DIRECTION.md)).
- **Accessibility basics:** remappable controls, subtitles, colour-blind palettes, the outline slider, relaxed timers (GDD §15).
- **Microphone Mode** checked in the slice, still off by default (GDD §6.8).
- **Performance** measured in a focused build against GDD §19.4.
- **A player build** of the demo (made on the user's request, AGENTS.md §6).

**Deliverables:** the demo build (length: GDD §22) · a performance report · capture footage for the first trailer.

**Exit gate**
- [ ] The user plays the whole slice and signs it off
- [ ] Outside players have played it: as many as the user can find (target 5). If none are found, that is written down as an open risk (GDD §23), and the gate can still pass
- [ ] The gate questions of GDD §24 are answered by every player ([P1 playtest kit](playtest/P1_PLAYTEST_KIT.md))
- [ ] No placeholder art, audio, voice or text in the slice
- [ ] Every system in the slice is final, except the full election
- [ ] The frame-rate targets of GDD §19.4 are met
- [ ] GDD §14.4 still holds

**At this gate, and not before**
- **A launch date is set**, from the measured length of R0–R3.
- **Marketing restarts** (GDD §22): the Epic "Coming Soon" page from the [store kit](store/EPIC_STORE_KIT.md), the first trailer, and the beats counted back from the launch date ([P2_SCOPE_AND_SCHEDULE.md](P2_SCOPE_AND_SCHEDULE.md)).

**The user's time (estimate):** about 6 hours to play, listen and look, plus the time to find and sit with outside players.

---

## Phase R4: Acts II–IV (estimate: three milestones of about 6–8 weeks each · the user: one play of each act)
**Goal:** the rest of the campaign at slice quality. The systems exist, so each milestone is **content only**.

**Milestones** (each ends with the user playing the act and a build tagged in git)
| Milestone | Content |
|---|---|
| **R4.1: Act II, Foundry Bay** | The district through pipeline steps 5–8; its towns; Mags and the dock strike; Quill; the Echo and the Mirror Broadcast duel; Refit II; cargo, smuggling and leaflets in final form |
| **R4.2: Act III, the Saltmarsh** | The district; its towns; mines and tides in final form; Brother Anselm; the Storm Mast and Quiet Marsh duels; the prison break; Refit III; the Truth or Lie scandal |
| **R4.3: Act IV, Capital Harbour** | The district; its towns and Prison Island; the register closing; the state of emergency; Varro's choice; the Live Debate; the Last Frequency |

**In every milestone**
- That act's quests, side quests, influencers, local issues, loyalty quests, gambit scenes, wrecks, gadgets, cosmetics and gifts in final form (amounts: GDD §20).
- That act's characters modelled and animated; its cinematics and comic panels; its recaps, stingers and tape-damage scenes; its share of the remaining detail touches.
- Hale's addresses for that act in final text.
- **Script lock for the act before its voices are generated**, then AI-made voice and that act's music.
- A bot run for the whole campaign.

**Exit gate (per act)**
- [ ] The act is playable from start to end at slice quality, and the user has played it
- [ ] GDD §14.4 still holds for the whole campaign
- [ ] The gate questions of GDD §24 are answered

**The user's time (estimate):** one play of each act. The audit gives no hour figure; the calendar in GDD §3.1 and the clock in GDD §3.2 give the length of an act.

---

## Phase R5: Election Day, Count Night, endings, replay (estimate: about 6 weeks)
**Goal:** the final presentation of what R2 proved in grey-box.

**Work**
- **Election Day** in final form: ferrying, Poll Watchers, incidents (GDD §4.9).
- **Count Night** in final form, and the Silent Tower (GDD §4.10, §13).
- **Every headline ending and every ending layer** in final form: epilogue panels and slides, the boat fates, the archivists, the final tape; the ending cinematics (GDD §13).
- **Replay:** the Archive Shelf, Chapter Select, New Campaign+ (GDD §13.6).
- The last title-screen variants and fourth-wall touches that depend on an ending (GDD §17.3).
- Voice and music for all of the above.

**Deliverables:** the **Alpha** build: the whole game from Day 0 to every ending.

**Exit gate = ALPHA**
- [ ] **Feature lock:** no new features after this
- [ ] The balance bot reaches every headline ending
- [ ] A person reaches at least 4 endings by hand
- [ ] Save files work across the whole campaign
- [ ] GDD §14.4 holds on Campaign; the other presets sit where GDD §14.4 puts them
- [ ] **Languages decided:** English is certain; the user decides here which others ship (GDD §2)
- [ ] The Director's Edition extras (the prequel audio drama, the art book) are confirmed or cut (GDD §21 cut list, GDD §22)

**The user's time:** not estimated in the audit. The gate needs Election Day and Count Night played by hand and at least 4 endings reached; Chapter Select shortens this.

---

## Phase R6: Alpha → Beta → release candidate (size depends on translation and outside testing)
**Goal:** turn a complete game into a **shippable** one.

### Alpha → Beta
- **Content lock:** replace every remaining placeholder (art, voice, text, sound).
- **Balance:** every difficulty preset tuned to GDD §14.4; gambit timing; the lost-days test; the economy (Parts, Fuel, Funds).
- **Performance:** profile every district against GDD §19.4: LODs, culling, the light budget, lantern emissive switching, memory, load times.
- **Translation** (only if other languages were chosen at Alpha): text freeze, then translation; in-game font checks; a check of each language in the game.
- **Accessibility:** the full GDD §15 list.
- **Epic Online Services (optional):** achievements and cloud saves through the EOS SDK (GDD §19.1).
- **Director's Edition extras,** if confirmed at Alpha: the prequel audio drama, the digital art book, the soundtrack (GDD §22).
- **QA:** functional test passes; a bug list with priorities (A = crash or blocker … D = cosmetic).

**Exit gate = BETA:** no placeholders · text frozen · zero A-priority bugs · performance targets met.

### Beta → release candidate
- **Bug fixing only**, in order of priority.
- **Closed test** through the Epic Developer Portal's Dev and Stage sandboxes, with as many outside players as can be found. The tester build may write a **local log file** that the tester chooses to share (GDD §24). The game itself sends nothing.
- **Credits and store disclosures:** credits including every asset licence; **no analytics**, so no privacy-policy work; AI content disclosed wherever a store requires it (GDD §22).
- **Ratings:** an IARC rating in the Epic Developer Portal (recommended, not required).
- **Store and press:** final store page, trailer and screenshots from in-game shots only; preview builds for press and creators on the beat in GDD §22.
- **Other stores:** none planned.

**Exit gate = RELEASE CANDIDATE (1.0.0)**
- [ ] Zero A- and B-priority bugs; known C and D bugs listed
- [ ] A full playthrough by the user, and by outside players where they exist, on the closest machines available to the minimum and recommended specs (GDD §19.4); the machines used are written down
- [ ] Clean install, update and uninstall tested; saves from the test builds load, or are deliberately reset with a warning
- [ ] Epic review passed for the build with a "Specific" release date (allow several working days); store page review passed
- [ ] Day-one patch branch prepared

**The user's time (estimate):** one full play of the release candidate, plus sign-offs on the store page and trailer.

---

## Phase R7: Launch and support
**Goal:** release a stable game and react fast.

### Building and deploying (deploy-ready checklist)
| Item | Setting |
|---|---|
| Platform | Windows x64 (Linux / macOS only if tested) |
| Scripting backend | **IL2CPP**, Release configuration, managed code stripping tested |
| Graphics | DX11 default, DX12 tested; Vulkan for a Linux build |
| Build contents | Only release scenes in Build Settings (no `Test_*`); debug menus compiled out |
| Versioning | `1.0.0` + build number shown on the title screen and in the local crash log |
| Crash information | A local crash log on the player's machine. The player chooses whether to send it. No crash-reporting service and no analytics (GDD §24) |
| Upload | **Epic BuildPatch Tool** to the product's artifact; Dev → Stage → Live sandboxes in the Developer Portal; soundtrack and Director's Edition as add-on offers |
| Backup | Every release build archived with its git tag, symbols and Epic build version |

Builds are made with Tools > Signal State > Build, only when the user asks (AGENTS.md §6).

### Launch sequence
1. **2 weeks before:** release candidate locked; uploaded to the Epic Stage sandbox; launch trailer final.
2. **1 week before:** review embargo lifts (or on launch day); creators show preview builds.
3. **Launch day:** release the build to the Live sandbox at the price and launch discount in GDD §22; post the launch trailer; publish the patch notes.
4. **Days 1–14:** read reviews and bug reports every day; **hotfix** builds go through the Stage sandbox, then to Live.

**Exit gate:** no blocker bugs open; every crash report that players sent has an answer; reviews stable.

### Support
- **Patches 1.0.x:** bug fixes, balance, performance.
- **Free update 1.1:** the *Short Campaign* mode, photo mode additions, accessibility requests (GDD §22).
- **Director's Edition** content, if not shipped at launch.
- **Ports:** Linux / macOS considered; each is its own small R6.
- **Post-mortem:** what worked, what the user's hours were really spent on, what to do differently.

---

## Where the audit's unplaced scope now lives
Audit 4.5 listed GDD scope that no old phase delivered. Every item has a phase now.
| Scope (GDD) | As a system | As content |
|---|---|---|
| Towns on foot and social stealth (§8) | R2: controller and one grey-box town (the cost test) | R3: Fisher's Reach · R4: the other districts |
| Character models and animation | R2: one character (the cost test) | R3: Wren and the Act I cast · R4: each act's cast |
| Cinematics (§17.2) | R2: playback with stand-in panels | R3: Prologue and Act I · R4: each act · R5: endings |
| The shipwrecks (§7.6, §20) | R2: wrecks and salvage in every blockout | R3: Fisher's Reach · R4: the other districts |
| Skills, XP and perks (§11.1) | R2 | R3–R4: perk text and feedback; R6: tuning |
| The loyalty quests (§11.2) | R2: loyalty, with stand-in quests | R3–R4: each quest in the act where its companion belongs |
| Microphone Mode (§6.8) | R2: first working form, off by default | R3: checked in the slice · R6: accessibility pass |
| Tape-damage scenes, weekly stingers, recaps, fourth-wall touches, Archive Mode: Plain (§3.3, §17.1, §17.3) | R2: all with stand-in text | R3: Act I · R4: each act · R5: the ones that depend on an ending |
| Hale's addresses after Act I (§17.5, §20) | R2: built from the template after the regime turn | R4: each act's final text and voice |
| Difficulty presets, custom settings, dynamic help (§14) | R2 | R6: tuned to §14.4 |
| Photo mode (§17.4) | R2: basic | R3: slice quality · R7: additions in the free update |
| Weather, hidden coves, relay towers (§6.5, §7.1, §7.2) | R2 | R3: Fisher's Reach art · R4: the other districts |
| Telemetry | **Not built** (GDD §24) | R6: an optional local log file in tester builds |
| The prequel audio drama and the art book (§22) | none needed | R5 gate: confirmed or cut · R6: made |
| Detail touches beyond the slice's first set (§20) | none needed | R4: pipeline step 8 of each district · R5: the ending ones |

---

## Cross-cutting rules (all phases)
| Area | Rule |
|---|---|
| **Scenes** | Built in the Unity Editor and saved; never generated at runtime (AGENTS.md §6). After R0, rebuild tools never wipe a saved scene |
| **Gates** | Every phase ends with the user playing a build. A script-driven run is a test, not a gate |
| **Gate questions** | The same questions at every gate (GDD §24), written down each time. Outside players are added from R3 |
| **Balance** | The balance bot's report against GDD §14.4 is part of every gate |
| **Data** | All tuning numbers in ScriptableObjects that match the GDD; change the GDD first, then the data. No game numbers in this roadmap, in code comments or in story files |
| **Builds** | The project always compiles and the tests pass. The user plays in the Editor, or asks for a player build |
| **AI workflow** | Every AI session starts with `AGENTS.md` + `Docs/ai/STATUS.md` and updates `STATUS.md` before stopping; decisions go in `DECISIONS.md` |
| **Assets** | No asset enters the project without a row in `ASSET_LICENSES.md`. **AI-made voices and music ship** (decision 2026-12-18) and are disclosed wherever a store requires it. Store art uses in-game shots only. Nothing from the jam ships (GDD §19.3) |
| **Privacy** | The game sends nothing: no analytics, no telemetry. Microphone Mode works on the device only (GDD §6.8, §24) |
| **Marketing** | Paused until the R3 gate. No launch date before it |
| **Scope** | The whole GDD is the goal. The cut list (GDD §21) is an emergency brake, opened at the R2 scope review; the "never cut" list is never cut |
| **Risk review** | GDD §23 risks re-checked at every gate |
