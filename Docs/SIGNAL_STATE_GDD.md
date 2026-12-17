# SIGNAL STATE — Game Design Document

**Version 1.0 · master document · PC**

> This is the **single source of truth** for the game. It replaces GDD 06, the Director's Cut (07) and the old Story.md, which are kept only as source material.
>
> **Companion document:** [SIGNAL STATE — Bible](SIGNAL_STATE_BIBLE.md). Every term used here (for example *Integrity*, *Heat*, *Gambit*, *Constituency*) is explained in plain language in the Bible's glossary (Bible Part 9). This GDD gives the rules and numbers; the Bible explains what they mean and why they exist.

---

## Table of contents
1. [Vision](#1-vision)
2. [Key facts](#2-key-facts)
3. [Game structure](#3-game-structure)
4. [The election: the heart of the game](#4-the-election-the-heart-of-the-game)
5. [The voters: opinion simulation](#5-the-voters-opinion-simulation)
6. [Broadcasting](#6-broadcasting)
7. [The Lantern: boat, sailing and stealth](#7-the-lantern-boat-sailing-and-stealth)
8. [On foot: towns, people, evidence](#8-on-foot-towns-people-evidence)
9. [The War Room: night strategy](#9-the-war-room-night-strategy)
10. [The regime: Awareness, the Chorus, gambits, custody](#10-the-regime-awareness-the-chorus-gambits-custody)
11. [Progression: skills, crew, resources, boat](#11-progression-skills-crew-resources-boat)
12. [Story overview](#12-story-overview)
13. [Endings](#13-endings)
14. [Difficulty](#14-difficulty)
15. [Accessibility](#15-accessibility)
16. [Controls](#16-controls)
17. [Presentation: frame story, camera, art, audio](#17-presentation-frame-story-camera-art-audio)
18. [UI and first-time experience](#18-ui-and-first-time-experience)
19. [Technical design](#19-technical-design)
20. [Content scope](#20-content-scope)
21. [Production plan](#21-production-plan)
22. [Business, release and marketing](#22-business-release-and-marketing)
23. [Risks](#23-risks)
24. [Analytics and playtesting](#24-analytics-and-playtesting)

---

## 1. Vision

### 1.1 One-line pitch
**"Your only weapon is your voice, and it's the best one you'll ever have. Sixty days. One pirate radio. One election."**

### 1.2 The game in one paragraph
1948. The Halvern Isles, a fictional island nation, will hold its first free election in twenty years in **sixty days**. The ruling regime owns every radio station, boat and harbour. The player is **Wren**, call sign **LANTERN-7**, a former navy radio operator with a stolen transmitter bolted to a fishing boat. Over sixty in-game days, Wren sails a living archipelago, listens to islanders, writes broadcasts that change what households believe, and organises a campaign from a hidden lighthouse. The goal is concrete: **win a majority of the 21 seats in the Assembly of the Isles on Election Day.** The regime fights back with patrols, propaganda, interrogations, false arrests and tricks designed to steal days, voters and ballots. Wren never fights anyone; persuasion is the only tool. Every lie Wren broadcasts can win votes faster, until someone checks.

### 1.3 Genre
**Tactical Broadcast Drama:** a narrative RPG with naval stealth and campaign strategy, where the player's only weapon is a voice.

### 1.4 Theme
**"A voice outlives the person who speaks."** The game is structured in three *movements*:

| Movement | Acts | What it explores |
|---|---|---|
| **I. VOICE** | Prologue, Act I | Finding the courage to speak; words change people |
| **II. SILENCE** | Acts II–III | Being silenced: custody, jamming, fear, lost time |
| **III. ECHO** | Act IV, Election Day, Epilogue | Your words come back changed; the vote decides what your voice was worth |

### 1.5 Pillars
Every feature must serve at least one pillar, or it is cut.
1. **Your voice is your weapon.** No combat, ever. What you say, how you say it, and who you say it to are the only tools.
2. **Every vote is earned.** Voters are simulated, not rolled on a die. The player can always see *why* a household changed its mind.
3. **Truth costs something.** Honesty is slower; lies are powerful; both have lasting consequences.
4. **Time is the enemy.** Sixty days, and the regime's best weapon is stealing them.
5. **The election is real.** Seats, registration, turnout, polls, polling stations, fraud and a vote count: winning hearts is not enough if people can't, or don't dare, vote.

---

## 2. Key facts

| | |
|---|---|
| **Title** | SIGNAL STATE |
| **Tagline** | *They have the guns. You have a voice.* |
| **Platform** | PC: Windows (Steam, GOG, itch.io); Steam Deck Verified target |
| **Engine** | Unity 6 (6000.3), Universal Render Pipeline (URP), fully 3D |
| **Length** | Main story 20–25 h; completionist 35 h+ |
| **Price** | $29.99 (−10% at launch). Director's Edition $39.99 (soundtrack, *Lantern Tapes* prequel audio drama, digital art book) |
| **Monetization** | Premium only. No ads, no in-game purchases |
| **Audience** | 16–40-year-old PC players who enjoy story-driven RPGs, systemic strategy and stealth |
| **Rating target** | PEGI 12 / ESRB T (authoritarian themes, imprisonment, mild peril, no gore). Verify at submission |
| **Violence** | None. Wren never harms anyone; no boat is ever sunk |
| **Languages** | English with full voice acting for main characters. Text: FR, DE, ES, PT-BR, RU, ZH-Hans, JA, KO, HI, TR |
| **Setting** | Fictional. No real country, party, candidate or election is referenced |

---

## 3. Game structure

### 3.1 The campaign calendar
The game runs from **Day 0** (the Prologue, sixty days before the vote) to **Day 60** (Election Day), followed by **Count Night**.

| Section | Days | District (main area) | Movement |
|---|---|---|---|
| **Prologue: "Static"** | Day 0 | The Lighthouse | Voice |
| **Act I: The First Lantern** | 1–14 | Fisher's Reach | Voice |
| **Act II: Iron and Smoke** | 15–30 | Foundry Bay | Silence |
| **Act III: The Quiet Marsh** | 31–45 | The Saltmarsh | Silence |
| **Act IV: Election Night** | 46–59 | Capital Harbour | Echo |
| **Election Day** | 60 | All districts | Echo |
| **Count Night + Epilogue** | after Day 60 | All | Echo |

**Key calendar dates:**
| Day | Event |
|---|---|
| 7, 14, 21, 28, 35, 42, 49, 56 | **Sunday newspaper:** polls and headlines |
| 50 | **Register closes:** after this, no new voters can be registered |
| 59 | **Election Eve:** the final broadcast (the Last Frequency duel) |
| 60 | **Election Day:** polls open 07:00–19:00 in-game |
| after 60 | **Count Night:** results announced constituency by constituency |

- Districts stay open after their act. Players can return, but the regime keeps working there too.
- The countdown can be moved by the regime (the **Snap Election** gambit moves Election Day 7 days earlier; **Postponement** tries to cancel it). See §10.5.

### 3.2 A day
Each in-game day has two phases:

```
DAY (real time, 10–15 min)                                         NIGHT (turn-based, 2–4 min)
Sail ─► Dock ─► Talk / Investigate ─► Compose ─► Broadcast ─► Return ─► War Room ─► Regime turn ─► Dawn
```
- **Day phase:** real-time sailing, exploring towns on foot, conversations and broadcasts. The in-game clock runs from 06:00 to 21:00; at 21:00 curfew begins and the night phase starts when Wren reaches a safehouse.
- **Night phase:** the War Room, a turn-based strategy board. The player assigns crew to tasks, then the regime takes its turn.
- **Quiet days:** to keep 60 days within 20–25 hours, the player can skip a day:
  - **Lie Low:** stay hidden. Awareness −8, Voice fully restored, the crew still works at night.
  - **Travel:** a crossing between districts takes the rest of the day (you arrive at dusk).
- About 35–45 of the 60 days are played in full; the others pass as a short montage.

### 3.3 Episodes (presentation)
Each in-game day is presented as an **episode** of a 1948 radio serial (see §17.1 *The Lantern Tapes*): a cold open, a "Previously on Lantern Radio" recap built from the player's choices, and an episode title stamped like a tape reel label.

---

## 4. The election: the heart of the game

### 4.1 The goal
The **Assembly of the Isles** has **21 seats**. Each seat represents one **constituency** (a group of nearby towns and households). Whoever wins **11 or more seats** forms the government, and their leader becomes **First Minister**.
- The Lantern Party's leader is **Senator Iris Calder**. The Iron Tide's leader is **Admiral Corvan Hale**.
- **The player wins the election if the Lantern Party wins 11 or more seats.**

### 4.2 The 21 constituencies
| District | Seats | Constituencies | Households | Starting lean* |
|---|---|---|---|---|
| **Fisher's Reach** | 4 | Lighthouse Point · Gull Haven · Netmakers' Row · Kettle Isle | 120 | −15 |
| **Foundry Bay** | 6 | Shipyard Town · The Tenements · Company Village · Quill's Harbour · Ferry Landing · Smokestack Hill | 180 | −10 |
| **The Saltmarsh** | 3 | Monastery Reach · Reedcutters' Stilts · Barley Hamlets | 100 | −20 |
| **Capital Harbour** | 8 | Old Town · Embassy Row · Parliament Quay · Naval Yard · Prison Island · University Hill · Market Ward · The Heights | 240 | −40 |
| **Total** | **21** | | **640** | |

*Starting lean = average household **Support** at Day 0 (−100 is fully Iron Tide, +100 fully Lantern). At the start the Iron Tide would win every seat.

### 4.3 Who votes
- Each **household** has **1–5 eligible voters** (about 1,900 eligible voters in total, roughly 90 per constituency).
- For simplicity, all voters in a household vote the same way.
- A household can only vote if it is **registered** (on the electoral register). At Day 0, **90%** of households are registered.
- On Election Day, each registered household decides **whether to vote** (turnout) and **who to vote for** (choice).

### 4.4 The vote on Election Day
**1. Turnout:** the chance that a registered household goes to vote:
```
turnout = clamp( 0.55
               + 0.30 × (Interest / 100)
               − 0.40 × (Fear / 100) × WatcherFactor   // WatcherFactor = 0.5 if Poll Watchers guard the station, else 1.0
               + GOTVBonus                               // +0.10 if it heard an Election Day broadcast
               + FerryBonus,                             // island households: −0.50 if no ferry runs, 0 if Wren or a ferry carries them
               0.05, 0.98 )
```
**2. Choice:** a household that votes picks the Lantern Party if `Support + random(−10…+10) > 0`, otherwise the Iron Tide. Households near zero are genuinely undecided.

**3. Fraud:** in each constituency **without Poll Watchers**, the regime adds false ballots equal to **8%** of that constituency's turnout to the Iron Tide (12% on Hardline). Constituencies with **2 or more Poll Watchers** have no fraud.

**4. Seat result:** the party with more valid votes in a constituency wins its seat. A tie triggers a recount; if it is still tied, the regime-appointed Speaker decides, so the seat goes to the Iron Tide.

### 4.5 Election results
| Result | Lantern seats | Meaning |
|---|---|---|
| **Landslide** | 15–21 | A clear mandate |
| **Clear win** | 13–14 | A working majority |
| **Narrow win** | 11–12 | A fragile majority |
| **Loss** | 0–10 | The Iron Tide keeps power |
- The **national vote share** (all Lantern votes ÷ all valid votes) is also tracked. It is possible to win the seats and lose the national vote, or the reverse; the epilogue comments on it.

### 4.6 Registration
- **The register closes on Day 50.** After that, the number of registered households is fixed.
- The regime can strike households from the register (the **Register Purge** gambit: −30% registration in up to 2 Lantern-leaning constituencies).
- The player restores registration with the War Room action **Registration Drive** (+15% registration in one constituency, until Day 50).

### 4.7 Polls
- Every **Sunday** (Days 7, 14, … 56), the **newspaper** prints an estimated seat projection and vote share for every constituency, with a **±5 point** margin of error.
- The War Room action **Canvass** gives a precise reading (±2) for one constituency and also adds Interest +5 there.
- On Story difficulty, polls are exact.

### 4.8 Poll Watchers
- **Poll Watchers** are trained volunteers who guard polling stations on Election Day.
- Trained in the War Room (**Train Poll Watchers:** 1 AP + 10 Funds = +3 Watchers).
- On the morning of Election Day, the player assigns them on the board: **2 per constituency** stops fraud and halves fear's effect on turnout there. Covering all 21 needs 42.
- Each Watcher comes from your Volunteers pool, so Watchers compete with other uses of people.

### 4.9 Election Day (Day 60): a special day
Polls are open 07:00–19:00 in-game (about 25 real minutes). There is no War Room that night; Count Night follows.

| Election Day activity | What it does |
|---|---|
| **Get-out-the-vote broadcasts (GOTV)** | Short broadcasts urging people to vote: +0.10 turnout in range. No Fact Desk check on Election Day, but lies still cost Integrity |
| **Ferrying voters** | Six small islands have no polling station. If the regime cancels the ferries (**Ferry Cancellation** gambit), Wren's boat can carry voters (up to 8 households per trip) |
| **Incidents** | Soldiers intimidating a queue, a polling station "moved" without notice, a ballot box being swapped. Wren handles them by dialogue or on-foot stealth |
| **Watcher alerts** | Poll Watchers radio in problems; the player chooses which to respond to |
| **Varro and the Chorus** | Final encounters depending on story choices |

### 4.10 Count Night
- Results are read on the radio, constituency by constituency, as lanterns across the 3D map flicker on (Lantern seat) or go dark (Iron Tide seat).
- After the count: the **Silent Tower** scene with the real Hale (§12), then the Epilogue.

---

## 5. The voters: opinion simulation

### 5.1 Households
Every one of the 640 households is a real house in the 3D world with these values:

| Field | Range | Meaning |
|---|---|---|
| `support` | −100…+100 | −100 fully Iron Tide, +100 fully Lantern |
| `fear` | 0…100 | How afraid they are; lowers turnout; above 60, shutters close |
| `interest` | 0…100 | How much they pay attention; raises broadcast effect and turnout |
| `trust` | 0…100 | How much they trust Lantern Radio |
| `voterType` | one of 6 | Sets their values and preferred tones (§5.2) |
| `values` | weight per issue | How much each issue matters (0.3–1.5) |
| `mood` | Hopeful / Angry / Afraid / Proud | Changes how tones land |
| `links` | 3–8 households | Neighbours, workmates and family who talk to each other |
| `influencer` | id or none | A named islander they listen to |
| `registered` | yes / no | On the electoral register |
| `voters` | 1–5 | Votes cast if they turn out |

### 5.2 Voter types
| Voter type | Main districts | Peace | Jobs | Tradition | Reform | Tones they like | Start fear |
|---|---|---|---|---|---|---|---|
| **Fishermen** | Reach | 1.4 | 0.9 | 1.0 | 0.5 | Hopeful, Humorous | 35 |
| **Dockworkers** | Foundry | 0.8 | 1.5 | 0.4 | 1.0 | Angry, Hopeful | 40 |
| **Farmers** | Saltmarsh | 0.9 | 1.0 | 1.2 | 0.6 | Solemn, Hopeful | 45 |
| **Veterans** | All | 0.6 | 0.8 | 1.4 | 0.4 | Solemn, Angry | 30 |
| **Students & young families** | Capital | 1.0 | 0.9 | 0.3 | 1.5 | Hopeful, Humorous | 40 |
| **Civil servants** | Capital | 0.8 | 1.1 | 1.0 | 0.7 | Solemn | 60 |

Each district also has **3 local issues** (12 in total), discovered through conversation, for example *the Reach's confiscated nets*, *Foundry's unpaid wages*, *the Marsh land seizures*, *the Capital's closed university press*. A local issue has a weight of **1.6** for the households it affects.

### 5.3 Overnight changes
Every night, after the regime's turn:
1. **Word of mouth:** each household moves **10%** of the way toward the average Support of its links, weighted by Trust.
2. **Influencers:** a newly won influencer gives **+15 Support** to their network once, then **+2** each night. An arrested influencer gives **+10 Fear** to their network.
3. **Rumours** (true or false) spread along links for **3 nights**. Each step has a **15%** chance to *mutate* (the **Echo effect**, §6.7).
4. **Regime rations** (a regime move): +10 Support toward the Iron Tide in a town, fading over 3 nights.
5. **Fear decay:** −2 Fear per night everywhere, unless a regime move added fear there that night.
6. **State radio:** the regime's everyday propaganda takes **1.5 × (1 − Trust / 200)** Support from every household each night. Households that trust Lantern Radio resist it; gains in a place you never revisit slowly fade.

### 5.4 Making the simulation readable
- **Lanterns:** any household with Support above +30 lights its porch lantern; brightness follows Support.
- **Shutters:** households with Fear above 60 close their shutters.
- **Inspection:** hover over any house to see its family name, voter type, values, registration, last broadcast heard and *why* it last changed ("Heard about the unpaid wages from neighbour Rosa").
- **Opinion lens:** a map view that shows Support, Fear, Interest, registration and links as a printed chart. Also shows each constituency's projected winner.

---

## 6. Broadcasting

### 6.1 The Broadcast Composer
Each broadcast is assembled by the player at the radio desk from cards:

**Live airing.** The radio desk is a strip at the bottom of the screen, not a pause menu: the world and the clock keep running. Houses in range glow while it is open. Going on air takes a few seconds by length; the effect lands when the broadcast ends, on the houses in range at that moment, and shows as floating +/− Support numbers. Being seized or curfew falling cuts the broadcast off with no effect. A repeat key airs the last broadcast again without opening the desk.

| Slot | Options | Where cards come from |
|---|---|---|
| **Issue** | Peace, Jobs, Tradition, Reform, plus discovered local issues | Local issues come from conversations and eavesdropping |
| **Tone** | Hopeful, Angry, Fearful, Humorous, Solemn | Unlocked through the Rhetoric skill (Hopeful and Solemn at start) |
| **Evidence** (0–2) | **Facts** (true, checkable), **Testimonies** (true, personal), **Rumours** (unverified), **Fabrications** (false) | Investigation, quests, Lena; Fabrications from Calder or leaked regime drafts |
| **Voice** | Wren, Calder, or a recorded **local voice** (an influencer) | Recruiting influencers |
| **Length** | Short (30 s), Standard (90 s), Long (3 min) | Always available (Long needs Voice ≥ 15) |

**Effect on each household that hears the broadcast:**
```
ΔSupport  = BaseImpact(Length)                 // Short 4, Standard 8, Long 14
          × IssueFit(values, issue)            // 0.3 … 1.6
          × ToneFit(voterType, mood, tone)     // 0.5 … 1.3
          × VoiceTrust(trust, voice)           // 0.6 … 1.6 (local voices ×1.3 in their own constituency)
          × Clarity(signal at the house)       // 0 … 1
          × VoiceCondition                     // 1.0, or 0.8 if Wren is hoarse
          × Anticipation                       // 1.0, or 1.3 after 1–2 days of radio silence
          + EvidenceBonus                      // per card: Fact +8, Testimony +6, Rumour +10, Fabrication +16
          then, if ΔSupport > 0:
          × Headroom = (100 − Support) / 200   // 1.0 at −100, 0.5 at 0, 0 at +100: the last converts are the hardest
ΔFear     = Fearful tone: +6 · Hopeful tone: −4 · others: 0
ΔInterest = +5 per broadcast heard (max 100)
ΔTrust    = +1 per broadcast heard that contained only true claims
```
Before going on air, a **preview map** shows the expected effect per constituency as a range (not an exact number).

### 6.2 Wren's Voice (a physical resource)
**Voice** goes from 0 to 100.
| Spends Voice | Cost |
|---|---|
| Short / Standard / Long broadcast | 8 / 15 / 30 |
| Rally speech | 25 |
| Convincing someone in dialogue | 5–15 |
| Interrogation answers | 3–10 each |

| Restores Voice | Amount |
|---|---|
| A night's sleep | +60 |
| Tea with honey (item) | +15 |
| Lie Low day | full |
| Cold weather or storm | recovery halved |
- **Below 40:** Wren is **hoarse**: −20% broadcast impact, with audibly different voice takes.
- **Below 15:** Long broadcasts and some dialogue options are impossible.
- **Shaken:** after an interrogation, VoiceTrust −10% for one day, unless the player spends a short recovery scene (with Amos, Tobias, or Morse the cat).

### 6.3 Integrity
**Integrity** (0–100, starts at **70**) measures how honest Lantern Radio has been.
| Change | Amount |
|---|---|
| Broadcasting Facts or Testimonies | 0 |
| Broadcasting a Rumour | −3 |
| Broadcasting a Fabrication | −10 |
| A lie is exposed by the Fact Desk | −10 |
| A fake distress call (stealth trick) | −5 |
| Correcting a misquote in a town | +2 |
| Refusing Calder's fabricated scandal (Act III) | +10 |
| Exposing The Double with evidence | +8 |

**Effects:** influencers refuse to lend their voice below 40; Lena leaves the crew below 25; endings depend on it (§13).

### 6.4 The Fact Desk (exposure of lies)
Each night the regime's **Fact Desk** checks every unexposed Fabrication and Rumour that Wren has aired.
- **Chance to expose a Fabrication:** `20% + 5% per day since it aired + 15% if Lena is not in the crew`, max 95%.
- **Rumours:** half that chance.
- On Campaign difficulty, a claim stops being checked 14 days after it aired. On Hardline, checks never stop.
- **Exposure backlash:** the Support that broadcast gave is reversed at **150%** in the constituencies that heard it, Integrity −10, and the regime airs a mocking rebuttal.
- Exposure rolls are **seeded**: reloading a save does not change them.

### 6.5 Heat and triangulation
Broadcasting reveals Wren's position to the regime's direction-finding boats (**DF boats**).
| Broadcast | Heat added to the area |
|---|---|
| Short / Standard / Long | 10 / 25 / 45 |

| Heat | Regime response |
|---|---|
| ≥ 40 | A DF boat heads to the area |
| ≥ 70 | Two DF boats + a patrol cutter; searchlights turn toward Wren |
| ≥ 100 | **Lockdown:** the area is sealed for the rest of the day |
- Heat falls by 2 per real minute, faster when Wren moves away.
- **Relay towers** (built at night) share the heat between them.
- **Frequency hopping:** a short tuning mini-game during Long broadcasts that cuts heat by up to 30% (can be set to automatic).
- **Storms** hide the signal but make sailing dangerous.

### 6.6 Radio Silence
- **1–2 days without broadcasting** after a strong broadcast builds **Anticipation:** the next broadcast in those districts has ×1.3 impact.
- **3 or more days of silence** start **Rumours of Capture:** Fear +5 per day in districts that knew Lantern Radio, and state radio announces Wren's "arrest".
- During custody (§10.6) Wren is forcibly silent. Districts with high Trust (average ≥ 60) may light their lanterns *in protest* instead of losing heart.

### 6.7 The Echo effect
- Every aired line is stored as a **Quote**.
- When a Quote spreads as a rumour, each step has a **15%** chance to **mutate**: exaggerated, missing context, or merged with another Quote.
- Mutated Quotes appear in the newspaper, in islanders' dialogue, and in the Fact Desk's attacks. Wren can **correct** a misquote in conversation (+2 Integrity, small Trust gain).

### 6.8 Microphone Mode (optional)
Off by default. When on, the loudness and pauses of the **player's own voice** (picked up by their microphone) affect play. It is **processed on the PC only; nothing is recorded, saved or sent.**
| Situation | What is measured | Effect |
|---|---|---|
| Starting a broadcast | Any sound | Opens the broadcast ("on air") |
| Whispering near patrols | Low loudness | Heat −30% for that broadcast |
| Rally speech | Sustained loudness | Rally effect +15% |
| Boat inspection | Silence for 10 s | The search ends faster |
| Interrogation | Calm pauses before answering | Composure bonus |
Every action has a keyboard, mouse and gamepad equivalent.

---

## 7. The Lantern: boat, sailing and stealth

### 7.1 The Lantern: Wren's boat
The boat is the game's **second main character**: Wren's home, radio studio, campaign bus and only way to reach voters. It starts as a battered fishing boat and grows, visibly, into the most wanted vessel in the Isles.

| | |
|---|---|
| **Name** | Registered as the *Marigold* (1931); renamed **the Lantern** in the Prologue. Wren paints over the old name, and the outline never fully disappears |
| **Type** | 11 m wooden fishing boat with a diesel engine **and** an auxiliary sail |
| **Spaces** | Wheelhouse (helm + **radio studio**), deck (gadget mounts, lantern at the bow), cabin (bunk, stove, gifts), engine room, cargo hold |
| **Roles** | Travel · broadcasting studio · mobile safehouse · cargo and smuggling · **voter ferry on Election Day** |

**Movement** (built on the jam prototype's handling: thrust, drift, speed-dependent turning):
- **Engine:** throttle levels Drift · Slow (quiet) · Cruise · Full (loud). Uses fuel.
- **Sail:** raise the sail to move **silently and without fuel**. Speed depends on the wind (a wind pennant on the mast shows direction and strength). The boat can't sail into the wind (less than 60° off it; 45° with the Racing Rig). A raised sail is easier to see by day.
- **Engine noise** is shown as a faint ring; Seamanship and Silent Gear shrink it.

**Condition** (shown on the HUD only when it matters):
| Meter | Damaged by | Effect when low | Repair |
|---|---|---|---|
| **Hull** (0–100) | Reefs, mines, storms, scraping docks | Below 30: leaking, speed −30%. At 0: the boat **doesn't sink**; it drifts and is towed home, costing the rest of the day | At the Lighthouse (Parts + one night), or a field patch at sea (Engineering 2, uses Parts) |
| **Transmitter** (0–100) | Storms, the Censor's jamming, rough seas while broadcasting | Below 50: Clarity −25%. At 0: no broadcasts | Amos at the Lighthouse; field repair with Engineering 3 |
| **Fuel** | Engine use | Empty: sail only | Ports, Pell, smuggled supplies, the hidden reserve tank |

**Mobile safehouse:** Wren can anchor in a **hidden cove** and sleep aboard instead of returning to the Lighthouse. The night phase still happens, with a smaller War Room (only the crew members aboard, max 2 AP), and sleeping aboard restores +40 Voice instead of +60.

### 7.1a Crew stations
Up to **2 companions** can sail with Wren. Each takes a station and gives a bonus:
| Companion | Station | Bonus at sea |
|---|---|---|
| **Amos** | Engine room | Field repairs without Parts once per day; storm damage −30% |
| **Pell** | Lookout | Marks mines and reefs within 40 m; spots floating salvage |
| **Lena** | Recorder | Records Testimonies at docks; −10% exposure risk on today's broadcasts |
| **Mags** | Deck | Dockside rallies straight from the boat (no War Room action needed, once per day) |
| **Tobias** | Second microphone | Broadcasts get a second Voice: Reform issues ×1.2; shares Wren's Voice cost |
| **Varro** | Helm | Shows current patrol routes in the district |

### 7.2 The world at sea
- **Size:** about 2.5 × 2.5 km across 4 districts, each streamed as its own region.
- **Day and night:** the clock runs 06:00–21:00 during the day phase; curfew from 21:00.
- **Weather:** calm; fog (vision −50% for everyone); rain (noise −30%); storm (heavy drift, radio interference, signal hidden).
- **Tides:** high and low tide every 6 in-game hours open and close shallow channels and reveal or hide mines.

### 7.3 Threats
| Threat | Behaviour |
|---|---|
| **Patrol cutter** | States: Patrol → Suspicious (?) → Chase (!) → Lost (…). Searchlight cone 60°, 18 m (24 m at night) |
| **DF boat** | Can't see Wren; hears broadcasts and moves to the triangulated position |
| **Searchlight towers** | Fixed sweeping cones in harbours; can be sabotaged |
| **Sea mines** | Saltmarsh and, late game, Capital Harbour. Visible only up close or on a chart. Touching one damages the hull |
| **Curfew** | From 21:00, or all day during **Curfew Week**: any boat is Suspicious on sight |
| **Checkpoints** | On-foot document checks in regime-held towns |

**Being caught:** a patrol within 2.5 m fills the **Seize meter** in 2.0 s. When full, Wren is taken into **custody** (§10.6). The game does not end (except on Ironman, §14).

### 7.4 Ways past a patrol (at least four in every situation)
| Tool | How it works |
|---|---|
| Hiding in fog, rain, reeds, shadows of ships | Breaks line of sight |
| **Tides** | Use shallow channels at low tide |
| **Sound** | Dogs and gulls on shore give you away; church bells mask you for 8 s |
| **The fishing fleet** | At dawn and dusk, blend in among fishing boats with lights off |
| **False flag** | Fly an Iron Tide pennant: fools distant patrols, fails up close |
| **Running dark** | Lights off at night: harder to see, more likely to hit a reef |
| **Gadgets** | Decoy Buoy, Jammer, Flare, Fog Pot, Recording Buoy (§7.7) |
| **Sail** | Raise the sail for silent, fuel-free movement when the wind allows (§7.1) |
| **Lower the mast** | With the Collapsible Mast upgrade, hide the boat's silhouette behind rocks and hulls (§7.6) |
| **Fake distress call** | Broadcast from a relay to pull patrols away (a lie: Integrity −5) |
| **Persuasion** | Patrol crews from towns with Support > 40 may look the other way |
| **Waiting** | Patrols have routines, shift changes and breaks |

### 7.5 Refits: the boat's four stages
Four story **refits** change the Lantern's look and raise how far its parts can be upgraded (the **level cap**).

| Stage | When | Look | Module level cap |
|---|---|---|---|
| **The Marigold** | Prologue | Patched hull, army-surplus transmitter in a crate, a thin whip antenna | 2 |
| **Refit I: the Lantern** | End of Act I (Amos) | Tall antenna mast, the wheelhouse becomes a radio studio, a lantern hung at the bow, the new name painted on | 3 |
| **Refit II: the Dockyard Refit** | End of Act II (Mags's shipyard, secretly at night) | Reinforced hull, bigger engine housing, a cargo hold, union-red trim | 4 |
| **Refit III: the Last Transmitter** | Act III (Amos's loyalty quest; otherwise a weaker version at the start of Act IV) | Amos's wartime transmitter installed; a directional antenna array; brass fittings | 5 |

### 7.6 Module upgrades
Bought with **Parts** at Amos's workshop (or a shipyard after Refit II). Every module has **5 levels**:
- **Costs per level:** 40 / 80 / 140 / 220 / 320 Parts (800 per module).
- **Levels 4–5** also need a **salvage item** from one of the 12 shipwrecks.
- A campaign earns about 4,800 Parts. The 9 modules would cost 7,200 to max, so **players choose a build**: a fast smuggler, a silent ghost, a long-range broadcaster or a voter ferry.
- **Every level is visible on the boat.**

| Module | Per level | Level 3 special | Level 5 special (salvage item) |
|---|---|---|---|
| **Engine** | +8% speed and turning | *Muffled Exhaust:* engine noise −15% | *Twin Screw:* turn on the spot (Brass Screw) |
| **Sail & Rigging** | +10% speed under sail | *Dark Canvas:* the sail is hard to see at night | *Racing Rig:* sail 45° off the wind (Naval Rigging) |
| **Hull** | +20% resistance to reefs, mines and storms | *Shallow Keel:* cross tide flats one tide earlier | *Ironwood Planking:* mine and reef damage −50% (Ironwood Planks) |
| **Fuel Tanks** | +20 fuel, −5% consumption | *Fuel Filter:* cheap smuggled fuel no longer damages the engine | *Smuggler's Reserve:* a hidden +30 tank that survives inspections (Naval Valve Set) |
| **Transmitter** | +15% broadcast range | *Clean Carrier:* Long broadcasts at full Clarity | *Two Channels:* broadcast on two frequencies at once; Heat split between two areas (Wartime Crystal Set) |
| **Antenna** | −8% Heat per broadcast | *Collapsible Mast:* lower the mast to hide the boat's silhouette (range −50% while lowered) | *Directional Array:* aim a broadcast at one constituency: Clarity +25%, Heat −30% (Signal Lamp Lens) |
| **Silent Gear** | −10% engine noise at Slow and Cruise | *Rubber Mounts:* idle engine is silent | *Ghost Run:* Slow throttle is completely silent (Brass Screw) |
| **Cargo** | +1 cargo slot | *Hidden Compartment:* contraband and planted evidence have a 50% chance to escape inspections | *Passenger Benches:* ferry 16 households per trip on Election Day instead of 8 (Ironwood Planks) |
| **Lights & Signals** | Night visibility −8% | *Signal Lamp:* Morse-flash allies at sea, so Pell can resupply anywhere once per day | *False Lights:* at night the Lantern looks like an ordinary trawler, even up close (Signal Lamp Lens) |

**Salvage items** (one per shipwreck, 12 wrecks; some items appear twice): Brass Screw ×2, Naval Rigging, Ironwood Planks ×2, Naval Valve Set, Wartime Crystal Set, Signal Lamp Lens ×2, plus 3 story wrecks with unique logbooks and letters.

### 7.7 Gadgets (deck mounts)
The deck has **3 gadget mounts** (2 until Refit II). Gadgets are unlocked by the story and companions, and recharge each day.
| Gadget | Unlocked by | Effect | Uses per day |
|---|---|---|---|
| **Decoy Buoy** | Pell (Act I) | A buoy that plays static; patrols within 15 m investigate it for 5 s | 2 |
| **Jammer** | Amos (Act II) | One patrol's searchlight and radio go dark for 3 s | 2 |
| **Flare** | Mags (Act II) | Fires a flare at a chosen point; patrols go to look | 1 |
| **Fog Pot** | Saltmarsh reed-cutters (Act III) | Creates a fog patch 25 m wide for 20 s | 1 |
| **Leaflet Cannon** | Printing quest (Act II) | Fires leaflets onto a shore: +3 Support to nearby households with no broadcast and no Heat, but Awareness +2 | 2 (uses Paper) |
| **Recording Buoy** | Lena + Amos (Act III) | Leaves a recorded broadcast playing from a buoy for 2 minutes while Wren sails away; the Heat goes to the buoy | 1 |

### 7.8 Making the boat your own (cosmetics, all earned)
There are no purchases. Everything is earned through play.
- **Hull paint** (8), **sail patterns** (6), **flags and pennants** (Lantern Party variants + flags gifted by towns you win), **bow lanterns** (5 styles), **wheelhouse decorations**.
- **Gifts from islanders** (30): a knitted scarf, a carved gull, a jar of honey, a child's drawing. They hang in the cabin **permanently** and appear in cutscenes.
- **Wear and history:** scratches, patches and repairs from each voyage stay on the hull. After a refit they show as newer wood next to old.
- **The Ship's Log:** a journal page per day, written in Wren's hand: where you sailed, what you broadcast, who you carried. It becomes part of the Lantern Tapes frame.
- **Morse's basket:** the lighthouse cat sometimes comes aboard and sleeps on the warm transmitter.

---

## 8. On foot: towns, people, evidence

### 8.1 Towns
- **14 harbour towns and villages** (3–4 per district) plus the Lighthouse. Each is a handcrafted area about 80 × 80 m, explored on foot in third person.
- **No combat.** On foot, Wren talks, listens, investigates, recruits and delivers.
- **Social stealth:** in regime-held towns, soldiers check papers. Avoid their view, blend into crowds, or use a disguise (Streetwise skill).

### 8.2 People
- **40 influencers** (about 10 per district): named islanders with portraits and voice lines who sway a network of households. Examples: café owner Rosa Vell, Father Ibbot, Brother Anselm, teacher Hanne Sorel, Captain Doran (retired).
- Winning an influencer usually needs a quest, evidence, or a dialogue check, not just broadcasts.
- **Influencers can be arrested** by the regime; protecting them is a War Room action.

### 8.3 Information
| Type | Truth | How to get it | Use |
|---|---|---|---|
| **Fact** | True, verified | Documents, photographs, Lena's investigation | Strong, safe evidence |
| **Testimony** | True, personal | Recorded interviews with islanders | Safe evidence, emotional |
| **Rumour** | Unknown | Eavesdropping in cafés, docks, markets | Strong but risky evidence; can be investigated into a Fact or proven false |
| **Fabrication** | False | Offered by Calder, found in leaked regime drafts | Strongest evidence; costs Integrity and can be exposed |
| **Local issue** | — | Conversations | Unlocks a powerful Issue card for that district |

### 8.4 Dialogue
- **Checks are visible and deterministic:** requirements are shown, e.g. *[Streetwise 3]*, *[Evidence: Quill's ledger]*, *[Mags loyal]*. There are no hidden dice in dialogue.
- **Conviction options** cost Voice.
- Knowledge (Facts, Rumours, local issues) unlocks dialogue options.

---

## 9. The War Room: night strategy

### 9.1 How a night works
1. The crew gathers at the Lighthouse (or a safehouse) around a 3D table map.
2. The player has **Action Points (AP):** each crew member gives 1–2 AP; Volunteers give +1 AP per 20 Volunteers (max +3).
3. The player assigns crew figurines to actions.
4. The **regime turn** follows (§10.2), shown as telegrams and stamps.
5. The overnight simulation runs (§5.3). Dawn.

### 9.2 Actions
| Action | Cost | Effect |
|---|---|---|
| **Print leaflets** | 1 AP + 20 Paper | Next day: +5 Support in one town, no Heat; Awareness +2 |
| **Build relay tower** | 2 AP + 50 Parts | Extends broadcast range; shares Heat; can be found and destroyed |
| **Scout patrols** | 1 AP | Reveals a district's patrol routes and searchlight timings for tomorrow |
| **Smuggle supplies** | 1 AP (Pell) | +Fuel, Paper or Parts |
| **Protect an influencer** | 1 AP | Blocks tonight's arrest attempt on them |
| **Organise a rally** | 2 AP (Mags) | Next day: rally event (+12 Support, +10 Interest in a town); Awareness +6 |
| **Investigate** | 1 AP (Lena) | Turns a Rumour into a Fact, or proves it false |
| **Canvass** | 1 AP | Exact poll (±2) of one constituency; Interest +5 there |
| **Registration Drive** | 1 AP + 10 Funds | +15% registration in one constituency (until Day 50) |
| **Train Poll Watchers** | 1 AP + 10 Funds | +3 Poll Watchers |
| **Free a prisoner** | 2 AP + bribe or plan | Free a detained crew member or influencer; or shorten Wren's custody |
| **Sabotage** | 2 AP | Disable a searchlight tower or DF station for 2 days |

### 9.3 The Sunday newspaper
Every 7 days: projected seats and vote share per constituency (±5), headlines reacting to the week (including exposed lies and mutated quotes), and one regime clue.

---

## 10. The regime: Awareness, the Chorus, gambits, custody

### 10.1 Awareness
**Awareness** (0–100) is how much the regime is focused on Lantern Radio. It rises with captures, rallies, leaflets and high-Heat broadcasts. It falls by **2 every night**, and by a further **3** after a quiet day (no broadcasts, no rallies), so the regime's stance can cool down.
| Awareness | Regime stance |
|---|---|
| 0–24 | **Dismissive:** few patrols, no DF boats |
| 25–49 | **Concerned:** DF boats, influencer arrests begin |
| 50–74 | **Hunting:** curfews, town checkpoints, more Fact Desk activity |
| 75–100 | **Crackdown:** state-of-emergency events, mines laid, rallies broken up |

### 10.2 The regime turn
Every night the regime makes **2 moves** (Dismissive), **3** (Concerned/Hunting) or **4** (Crackdown), chosen by a utility AI that looks at polls, Awareness and the act:
- arrest an influencer
- curfew a town
- raid a relay tower
- counter-broadcast on state radio (−Support where Lantern is strong)
- hand out rations (+10 Support toward Iron Tide, fades in 3 nights)
- add patrols
- expose a claim (Fact Desk, §6.4)
- intimidate voters (+Fear in a constituency)
- state of emergency (Act IV only)

### 10.3 The Chorus
The regime's propaganda chief **Dr. Ilse Marr** leads five specialists, each an attack on free speech. Each runs certain gambits and has one **duel**: a unique, non-violent set-piece encounter.

| Agent | Who | Duel |
|---|---|---|
| **The Whisper** | A gentle interrogator who pours tea | **The Tea Duel:** an interrogation where the tea cooling is the timer (§10.7) |
| **The Echo** | An impressionist who can copy any voice | **The Mirror Broadcast:** expose a fake Lantern Radio by saying what only the real Lantern knows, then trace its transmitter in fog |
| **The Censor** | A radio engineer who believes silence is mercy | **The Storm Mast:** broadcast in fragments across frequencies during a storm while he jams you |
| **The Static** | A blind direction-finding officer in a silent launch | **The Quiet Marsh:** a sound-only stealth chase through a minefield at night |
| **The Anthem** | The actor whose voice the nation believes is Hale's | **The Live Debate:** hijack the state radio and debate him live, with the national opinion meter moving in real time |
| **Marr** (LANTERN-1) | The regime's propaganda chief, and the first Lantern | **The Last Frequency** (Election Eve): both on air at once; her arguments are built from the player's own broadcast history |

### 10.4 Gambits
**Gambits** are the regime's hidden dirty tricks. They are never shown in tutorials or the journal.
- **The deck:** 20 gambits. Each campaign draws **6–9** of them (plus the Election Day ones if their conditions are met).
- **Only one is scripted:** *The Friendly Questioning* (Act I).
- **Pacing:** at most one every 4 days; never two in a row in the same district.
- **Fairness:** each gambit leaves **1–2 clues** beforehand (an overheard line, a headline, a companion's unease, a changed patrol route). Noticing and acting on the clue avoids or softens it.
- **Time budget:** on Campaign difficulty, gambits cost about **6–12 days** on average. The game is tested to stay winnable after losing 15.

### 10.5 The gambit deck
| # | Gambit | Owner | Trigger (hidden) | Effect | Time / vote cost | Counterplay |
|---|---|---|---|---|---|---|
| 1 | **The Friendly Questioning** *(scripted)* | Whisper | Days 5–9, first guarded port | Papers check turns into a tea interrogation; released next morning | 1 day | Win the duel: the officer later becomes an informant |
| 2 | **The Fake Interrogation** | Whisper | Awareness ≥ 30 | Interrogation staged in front of a planted "fellow prisoner" | 1 day + later leak | Lena checks the cellmate's story; Streetwise 3 spots the act |
| 3 | **False Arrest** | Static | Lantern leads a district poll by 5+ | Arrest on made-up smuggling charges | 2–6 days custody | Clean cargo; Pell spots the setup; a lawyer cuts custody to 2 days |
| 4 | **Planted Evidence** | Static | Docked overnight in a regime port | Contraband hidden aboard; found at next checkpoint → custody | 0 or 3–5 days | Search the boat; Amos's routine check |
| 5 | **The Tail** | Static | After a release from custody | A dark boat follows Wren to the safehouse | 0, or a raid (lose a relay, 1 day) | Shake it in fog or reeds; Lie Low |
| 6 | **The Double** | Echo | Integrity ≥ 60 and rising Support | A fake Lantern Radio airs hateful messages in Wren's style | −Support daily until exposed | The Mirror Broadcast duel (+8 Integrity) |
| 7 | **Snap Election** | Anthem | Lantern leads nationally on Days 35–45 | Election Day moved 7 days earlier | −7 days | Side quest *The Court of the Isles* blocks it |
| 8 | **Curfew Week** | Censor | Awareness ≥ 60 | 3 days of all-day curfew | Daytime lost for 3 days | Night sailing, Silent Gear, leaflets |
| 9 | **The Quarantine** | Censor | A district swings fast | A fake fever outbreak closes an island | Island unreachable 4 days | Lena exposes it; backfires on the regime |
| 10 | **Mole in the Crew** | Marr | Night 20+, a new volunteer joined | War Room plans leak; the regime pre-empts them | Actions wasted until found | Investigation; confront or feed false plans |
| 11 | **Influencer Turned** | Echo | A won influencer's family is threatened | They denounce Wren on state radio | −Support in their network | Protect them beforehand; rescue their family |
| 12 | **Radio Blackout** | Censor | 3+ Long broadcasts in a week | Frequency jammed | 2 days without broadcasts | Engineering 3 switches frequency |
| 13 | **Show Trial** | Marr | A companion is captured | Their trial is broadcast live | 3 days to respond | Rescue, or a counter-broadcast with Facts |
| 14 | **The Amnesty Offer** | Marr | Tobias imprisoned, Acts II–III | Tobias freed if Lantern Radio is silent for 5 days; then Marr asks for silence until the election (accepting ends the campaign: *The Quiet Life*, §13.2) | 5 days if accepted | Accept, refuse, or fake silence via relays |
| 15 | **Sting Operation** | Static | Wren seeks a better transmitter | A "resistance contact" is a trap | 0 or 2–6 days custody | Send Pell to scout; Varro warns Wren (if defected) |
| 16 | **Postponement** | Anthem | Lantern projected to win, Day 52+ | Hale tries to cancel the election | Race against time | Broadcast the order before it's signed (needs influencers) |
| 17 | **The Missing Day** *(rare)* | Whisper | Hardline/Ironman, late game | Wren wakes with no memory of a day | 1 day + unknown leaks | Investigate what leaked |
| 18 | **Register Purge** | Censor | Days 30–49, a constituency leans Lantern | −30% registration in up to 2 constituencies | Lost voters | Registration Drives before Day 50 |
| 19 | **Ferry Cancellation** | Marr | Election Day | Ferries to 6 small islands cancelled | Island turnout −50% | Wren's boat ferries voters |
| 20 | **Ballot Box Swap** | Anthem | Election Day, a constituency without Watchers | A box of real ballots replaced with fake ones | That station's votes lost | On-foot stealth to catch it; Poll Watchers prevent it |

### 10.6 Custody
**Custody** happens when Wren is caught or a gambit says so.
- **Length:** 2–6 days (based on Awareness, the charges and difficulty).
- **Playable:** each custody day is 3–5 minutes of play in the prison:
  - talk to **cellmates** (often arrested influencers; winning one gives a big influence boost after release)
  - **smuggle a note** to the crew through a persuaded guard (+1 War Room action)
  - listen to the **prison radio** (Hale's address hints at the next gambit)
  - plan an **escape** (ends custody early; Awareness +15; "wanted" for 3 days)
  - **wait it out** (keeps Integrity clean; a "Prisoner of Conscience" story beat: +Trust in towns that hear about it)
- **Meanwhile:** the clock runs; the crew runs the War Room on **autopilot at 60% efficiency** (or follows smuggled orders); each district without broadcasts loses 1 Support per night.
- After custody, Wren's appearance shows it (stubble, tired eyes, a borrowed coat).

### 10.7 Interrogations
A voiced **dialogue duel**, used by the Whisper and the custody system.
- The interrogator has **Pressure**; Wren has **Composure**.
- In the Tea Duel, the tea's temperature is the visible timer; as it cools, Pressure rises.
- Answers can be **truthful, evasive, defiant or a lie**, checked against what the interrogator actually knows (revealed piece by piece through Streetwise).
- **Risk:** reveal a safehouse, a name or a relay, and the regime acts on it that night.
- **Reward:** turn the conversation and learn regime plans, or recruit the interrogator.

---

## 11. Progression: skills, crew, resources, boat

### 11.1 Wren's skills
Wren gains **XP** from quests, broadcasts, discoveries and duels. **Level cap 20**, one perk per level. Five skills, five perk tiers each:
| Skill | Improves | Example perks |
|---|---|---|
| **Rhetoric** | Broadcast impact, new tones, conviction | *Plain Speech* (Facts +25%), *Disarm Fear* (Hopeful tone removes double fear) |
| **Engineering** | Relays, upgrades, frequency hopping | *Field Splice* (relays −30% cost), *Clean Carrier* (Heat −20%) |
| **Seamanship** | Handling, quiet sailing, weather | *Ghost Throttle* (Slow is silent), *Storm Runner* |
| **Streetwise** | Dialogue, disguises, informants, interrogations | *Forged Papers*, *Read the Room* (see values in dialogue) |
| **Organisation** | War Room, volunteers, rallies, the election | *Night Shift* (+1 AP), *Poll School* (Watchers cost −50%) |

### 11.2 The crew (companions)
| Companion | At sea | In the War Room | Loyalty quest |
|---|---|---|---|
| **Amos** | Repairs in storms | Engineering ×1.5 | *The Last Transmitter* |
| **Pell** | Charts mines, finds salvage | Smuggling | *Family Business* (his father works for Quill) |
| **Lena** | Records testimony | Investigation; lowers exposure risk | *Front Page* |
| **Mags** | Rallies dockworkers | Rallies, volunteers | *The Strike* |
| **Tobias** (after rescue) | Strong Reform voice | Recruits the young | *Second Voice* |
| **Varro** (if she defects) | Knows every patrol route | Sabotage | *Testimony* |
- **Loyalty** runs from −3 to +3. At −3 a companion leaves (Pell and Varro may betray Wren instead).

### 11.3 Resources
| Resource | From | For |
|---|---|---|
| **Fuel** | Ports, Pell, smuggling | Sailing |
| **Paper** | Printers, smuggling | Leaflets |
| **Parts** | Salvage, quests, Amos | Boat module upgrades, repairs, relays |
| **Salvage items** | The 12 shipwrecks | Level 4–5 boat upgrades |
| **Funds** | Donations from won towns, Calder | Bribes, repairs, registration, Watchers, bail |
| **Volunteers** | Grow with Support in won towns | War Room AP, rallies, Poll Watchers |
| **Poll Watchers** | Trained from Volunteers | Election Day protection |
| **Tea with honey** | Bought or gifted | Voice recovery |

---

## 12. Story overview
The full story, characters and world are in the **[Bible](SIGNAL_STATE_BIBLE.md) Parts 2–6**. Summary:

- **Prologue (Day 0):** Hale announces the election in sixty days. That night Wren's brother **Tobias** is arrested for owning a radio. **Old Amos** reveals the boat and the transmitter. First broadcast. The title appears about 25 minutes in, when the first window lights up.
- **Act I (Days 1–14, Fisher's Reach):** recruit **Pell** and **Lena**; the first Tea Duel with **the Whisper**; first contact with **Commander Varro**.
- **Act II (Days 15–30, Foundry Bay):** **Mags** and the dock strike; **Quill's** double game; **the Echo** and the fake Lantern; Tobias found alive in the Capital prison.
- **Act III (Days 31–45, the Saltmarsh):** mines, **Brother Anselm**, **the Censor** and **the Static**; the prison break; **Calder** asks Wren to broadcast a fabricated scandal (**Truth or Lie**).
- **Act IV (Days 46–59, Capital Harbour):** state of emergency; Varro's choice; **the Live Debate** against **the Anthem**; on Election Eve, **the Last Frequency** against **Marr**.
- **Election Day (Day 60), Count Night:** the vote, the count, and **the Silent Tower**: the real Hale, who can only whisper.
- **Secrets:** Wren is the seventh pirate broadcaster (LANTERN-1 to -6 were all silenced); **Marr was LANTERN-1**; **Amos wrote Hale's wartime speeches**; **Hale lost his voice** in the war and the voice on the radio is an actor.
- **Frame:** the whole game is presented as **The Lantern Tapes**, reels recovered in 2008 and played by an archivist whose identity depends on the ending.

---

## 13. Endings

The game has **13 headline endings** (4 of them early endings that can happen before Day 60, and 2 secret) and **6 ending layers** that combine with them. Two players who both "win" should still get noticeably different endings.

### 13.1 Ending variables
| Variable | Values | Decided by |
|---|---|---|
| **Election result** | Landslide / Clear / Narrow / Loss / Postponed | Seats (§4.5); Postponement gambit not stopped |
| **Clean count** | Seats Lantern would have won with no fraud and no Register Purge | Computed on Count Night alongside the real count |
| **Fraud Evidence** | 0–5 | +1 each: Quill's ledger (Act II), Register Purge documents, a Ballot Box Swap caught on Election Day, Poll Watcher reports from 5+ constituencies, Varro's testimony |
| **Integrity** | High (≥ 60) / Mixed (30–59) / Low (< 30) | §6.3 |
| **Calder** | Restrained / Unchecked | Restrained if the player pushed back in at least 2 of her 3 key moments (Act II strike, the Act III scandal, the Act IV victory speech) |
| **Varro** | Defected / Cold ally / Neutral / Hunter | Varro's Log + persuasion + Integrity ≥ 50 → Defected; blackmail → Cold ally; ignored → Neutral or Hunter |
| **Wren** | Free / Seized | In custody on Election Day → Seized |
| **Companions** | Loyalty −3…+3 each; present or gone | Epilogue slides, secret endings, the archivist, the boat's fate |
| **Count Night choice** | Open Air / Watchdog / Minister / Sail Away | Wren's choice after a win (§13.4) |
| **Silent Tower choice** | Broadcast the Whisper / Let Him Speak / Leave Him Silent | Wren's choice with the real Hale (§13.4) |

### 13.2 The 13 headline endings
**After a win (11+ seats, or won on recount):**
| # | Ending | Condition | What happens |
|---|---|---|---|
| 1 | **The Lantern Shines** | Win + Integrity High + Calder Restrained | Calder governs honestly; the Maritime Security Act is repealed; radios across the Isles play many different voices. Full version adds Varro's testimony and Tobias free |
| 2 | **The Lantern Dims** | Win + Integrity Mixed + Calder Restrained | A government that means well but carries the weight of half-truths; the Fact Desk keeps reminding it |
| 3 | **Hollow Victory** | Win + (Integrity Low **or** Calder Unchecked) | Calder signs her own version of Hale's law. Amos switches off his radio. Lena's desk is empty |
| 4 | **The Recount** | Loss, **but** clean count ≥ 11 + Fraud Evidence ≥ 3 + (Varro Defected **or** Lena still in the crew) | Wren airs the evidence live on Count Night; the islands light their lanterns in silent vigil; a recount watched by foreign press overturns the result. Then judged as a win (Integrity and Calder decide the epilogue tone) |
| 5 | **The People's Signal** *(secret)* | Integrity ≥ 75 + every companion loyalty ≥ +2 + choosing "Every Record" in the Last Frequency | Wren broadcasts every party's true record, Hale's and Calder's included, and asks the islands to decide. The seat result is shown, but the ending is about the choice: whoever wins, the radio stays free |

**After a loss or postponement:**
| # | Ending | Condition | What happens |
|---|---|---|---|
| 6 | **Static Again** | Loss, and clean count ≤ 10 | Wren, Amos and Tobias repair a new transmitter. *"There's always another election. There's always another voice."* |
| 7 | **The Stolen Vote** | Loss, clean count ≥ 11, conditions for The Recount not met | The regime wins with fraud and everyone knows it. Lanterns stay lit in protest for weeks; the epilogue hints the next election will be different |
| 8 | **The Long Silence** | Postponed (Postponement gambit not stopped), conditions for The Bells not met | The polls never open; Hale rules on; the lanterns stay lit anyway |
| 9 | **The Bells** *(secret)* | Postponed + Integrity High + Mags loyalty ≥ +2 + Brother Anselm won | Every church and monastery bell in the Isles rings at once; a peaceful general strike closes every harbour for nine days until Hale restores Election Day. A short playable epilogue: Election Day 30 days later |

**Early endings (the campaign stops before Day 60):**
| # | Ending | Trigger | What happens |
|---|---|---|---|
| 10 | **The Quiet Life** | Accept the **Amnesty Offer** (gambit 14), then accept its final terms: after the 5 silent days Marr asks for silence until the election | Tobias is freed; Wren never broadcasts again. The election is simulated without Lantern Radio; Wren hears the result on Hale's radio, at home, in silence. LANTERN-5's path |
| 11 | **The New Anthem** | In the Last Frequency, accept Marr's offer to become the voice of the state | Wren becomes the regime's new voice. The election result is simulated; whoever wins, Wren's voice reads it. The mirror of Marr's own story |
| 12 | **Over the Horizon** | After Day 46, at Awareness ≥ 75, choose **"Sail for the mainland"** at the Lighthouse | Wren and the Lantern escape the Isles. The crew runs the last days at 60% (as in custody). Wren hears Election Day from a foreign harbour, on a weak signal |
| 13 | **The Seventh Silence** | Ironman only: a third capture | Wren disappears into the prison like LANTERN-2. The crew finishes the campaign without them (simulated at 60%) |

**Seized** *(overlay, not counted in the 13)*: Wren in custody on Election Day. The crew finishes the broadcast; Wren hears their own words read in Tobias's voice from a cell. Combines with endings 1–9.

### 13.3 How the ending is chosen (evaluation order)
1. If an early ending was triggered (10–13), use it.
2. If the election was **Postponed:** The Bells if its conditions are met; otherwise The Long Silence.
3. If "Every Record" was chosen and its conditions are met: **The People's Signal**.
4. If **Win:** Hollow Victory if Integrity Low or Calder Unchecked; otherwise The Lantern Shines (High) or The Lantern Dims (Mixed).
5. If **Loss:** The Recount if its conditions are met (then step 4 decides the epilogue tone); otherwise The Stolen Vote if clean count ≥ 11; otherwise Static Again.
6. Apply the **Seized** overlay if Wren is in custody.
7. Assemble the **ending layers** (§13.4) and the **epilogue** (§13.5).

### 13.4 Ending layers (combine with every headline ending)
**Layer 1: The Silent Tower** (endings 1–9). Wren meets the real Hale, who can only whisper:
| Choice | Result |
|---|---|
| **Broadcast the Whisper** | The nation hears the real Hale. The myth breaks; he is pitied rather than feared. Integrity unaffected; Hale's epilogue slide: a quiet old man on a pier |
| **Let Him Speak** | Wren gives Hale the microphone to say what he wants, in his own whisper. He apologises (Integrity High) or defends himself (otherwise). The most divisive choice |
| **Leave Him Silent** | Wren keeps his secret. The Anthem keeps the voice; in some endings the actor confesses years later |

**Layer 2: What the Lantern does next** (Count Night choice, win endings only):
| Choice | Result |
|---|---|
| **Open Air** | Wren gives the transmitter to the people: every island gets a community station. Lantern Radio ends; many radios begin |
| **Watchdog** | Lantern Radio keeps broadcasting, now to watch the new government. Calder's slide changes if she is Unchecked: Wren becomes the new pirate |
| **Minister** | Wren accepts Calder's offer to run state broadcasting. With Integrity Low, this quietly becomes The New Anthem's epilogue in a better suit |
| **Sail Away** | Wren leaves the radio to Tobias and goes back to the sea. The final tape is recorded at sea |

**Layer 3: The boat's fate** (decided automatically):
| Fate | When |
|---|---|
| **The Museum Berth** | The Lantern Shines + Open Air: the boat is moored outside the National Sound Archive, where the 2008 archivist works |
| **The Island Ferry** | Watchdog, People's Signal or The Bells, with Pell loyalty ≥ +1: Pell runs the Lantern as a ferry, lantern still on the bow |
| **Pell's Boat** | Seized or The Seventh Silence, with Pell loyalty ≥ +2: Pell takes the helm and keeps the signal alive |
| **Scuttled in the Cove** | Static Again, The Stolen Vote or The Long Silence: the crew sinks it in a hidden cove so the regime can't take the transmitter. In 2008 divers find it; its tapes join the archive |
| **Painted Grey** | Hollow Victory, The New Anthem or Minister with Integrity Low: the boat becomes a Coast Guard launch. The outline of "Lantern" shows through the grey paint, as "Marigold" once did |
| **Over the Horizon** | Over the Horizon, Sail Away: the boat sails on, out of the story |
| **Moored at Home** | Any other case: tied up under the Lighthouse; Morse sleeps on the warm transmitter |
The boat as the player built it (refit stage, upgrades, paint, flags, gifts, scratches) appears in its final shot.

**Layer 4: The archivist** (who plays the tapes in 2008):
| Archivist | When |
|---|---|
| **Tobias** | Tobias freed + loyalty ≥ +1 + Wren Seized, Exiled, or chose Sail Away |
| **Wren** | Wren Free and chose Watchdog or Open Air, or The People's Signal |
| **Lena** | Lena still in the crew + Integrity High, and neither of the above |
| **A listener** | Any other case: the child whose window lit up in the Prologue, now grown up |

**Layer 5: Varro, Calder, companions and districts:** the epilogue slides (§13.5).

**Layer 6: The final tape:** the last 60 seconds are Wren speaking to *whoever is listening*: the player. The text changes with the headline ending; there is no image, only the reel turning.

### 13.5 Epilogue
- About **30 slides**, in the art style's comic panels, chosen from about 110 variants:
  - each of the **21 constituencies** grouped by district (won / lost / stolen; lanterns lit; what changed)
  - key influencers (freed, won, lost, arrested)
  - each companion (6 × 3–4 variants by loyalty and fate)
  - Calder's government (or Hale's)
  - Varro (4 variants)
  - Hale (by the Silent Tower choice)
  - Marr (redeemed, still in office, or alone)
  - the boat (Layer 3)
  - Morse the cat
- The **Count Night map** stays in colour for won islands and grey for lost ones (if the Returning Colour art system is used).

### 13.6 Replay support
- **The Archive Shelf:** the main menu shows 13 reel boxes, one per headline ending. Found ones are labelled; missing ones show a one-line hint ("Some lanterns are lit by bells").
- **Chapter Select** (after the first ending): restart from the start of any act with that act's saved state, to try a different ending without replaying 30 hours.
- **New Campaign+:** keep cosmetics, gifts and the Ship's Log; the gambit deck is reshuffled; Marr remembers you in the Last Frequency.
- **Steam achievements:** one per headline ending, plus one for each boat fate.
- **Expected playthrough:** a first campaign sees 1 headline ending; most players who replay will see 3–4.

---

## 14. Difficulty

### 14.1 Presets
| Setting | **Story** | **Campaign** (default) | **Hardline** | **Ironman** |
|---|---|---|---|---|
| Patrol detection | −40% | normal | +20% | +20% |
| Fact Desk exposure | −50% | normal | normal, never stops checking | as Hardline |
| Poll accuracy | exact | ±5 | ±7 | ±7 |
| Custody length | max 1 day | 2–6 days | 3–7 days | 3–7 days |
| Gambits per campaign | 4–5, obvious clues | 6–9 | 8–10 | 8–10 |
| Election fraud (no Watchers) | off | 8% | 12% | 12% |
| Awareness growth | −30% | normal | +50% | +50% |
| Voice drain | −50% | normal | normal | normal |
| Fuel | +25% | normal | −25% | −25% |
| Saves | free | free | free | **one save**, autosave only |
| Captures | — | — | — | **a third capture ends the run** (The Seventh Silence ending) |

### 14.2 Custom settings
Each part can be set separately: detection, regime aggression, exposure risk, **countdown length (50–75 days)**, gambit frequency (off / fewer / standard / more), fraud (off / 4% / 8% / 12%), Voice drain, fuel, poll accuracy, frequency hopping (manual / auto).

### 14.3 Dynamic help
- After 3 failures of the same set-piece, offer a hint from Amos.
- After 5, offer to lower that set-piece's difficulty only.
- Story mode shows clue highlights for gambits.

---

## 15. Accessibility
- Subtitles with speaker names; text size; dyslexia-friendly font.
- Colour-blind palettes. Lanterns also change shape (lit / ✔ / ✖), never colour alone.
- Hold-to-press alternatives; no forced quick-time events; frequency hopping can be automatic.
- Reduced motion; camera shake toggle; high-contrast UI.
- Full controller support and mouse-only menus; full rebinding.
- Microphone Mode is always optional, with button equivalents.
- Pause anywhere; the game pauses when the window loses focus.
- **Archive Mode: Plain:** turns off all fourth-wall touches (§17.3).

---

## 16. Controls
| Action | Keyboard / mouse | Gamepad |
|---|---|---|
| Sail: hold to drive ahead / hold to brake, then reverse · steer | W / S · A/D | Right / left trigger · left stick |
| Speed notch up / down (Slow, Cruise, Full) | R / F | Bumpers |
| Raise / lower sail | Space | X / ☐ |
| Walk / camera (on foot) | WASD / mouse | Left / right stick |
| Interact, talk | E | A / ✕ |
| Radio desk; press again to go on air | B (when the transmitter is ready) | Y / △ |
| Repeat last broadcast | Q | D-pad up |
| Map / opinion lens | M / Tab | View / Touchpad |
| Gadgets | 1–3 | D-pad |
| Photograph evidence | Right mouse | Left trigger |
| Journal / pause | J / Esc | Select / Start |
Steam Deck: text ≥ 9 px at 1280×800; 30 and 40 fps presets.

---

## 17. Presentation: frame story, camera, art, audio

### 17.1 The Lantern Tapes (frame story)
- **2008:** an archivist at the Halvern Isles National Sound Archive receives reels of tape found walled up in the old lighthouse: the complete recordings of Lantern Radio, 1948.
- **The player is playing those tapes.** Each day is an **episode**; saves are **reels** ("Reel 23: Day 31, Saltmarsh").
- **Cold opens** start each act with play before any title.
- **"Previously on Lantern Radio…"**: 20–40 s recaps built from the player's choices.
- **Opening credits** roll during the first playable sail; the title card appears after about 25 minutes.
- **End-of-week stingers:** short scenes of the regime planning, so the player knows more than Wren.
- **Tape damage** (optional mystery): rare scenes with missing audio that the player reconstructs from evidence.

### 17.2 Cinematics
- Real-time, in-engine cutscenes (about 3 hours), all skippable, with tape-style pause and rewind.
- Camera language: long unbroken takes in set pieces; close-ups of hands on the dial, lips at the microphone, steam from tea; at sea, a high-angle third-person view that sinks to water level in tense moments.

### 17.3 Fourth-wall touches (all optional)
- The Fact Desk comments if the player reloads around a lie (no penalty: rolls are seeded).
- The title screen changes with the story (an empty desk during custody; the Echo's broadcast if he wins a district).
- The final tape is addressed to the player.
- Credits optionally include the player's Steam display name (opt-in, local only).

### 17.4 Art direction (summary)
- **Style: Clear-Line Noir with Returning Colour** (decided 2026-12-17): *"a clear-line comic album in which colour is a vote."* Ink outlines, flat colour and toon shading; film-noir nights; the world starts almost colourless and each home regains colour as its Support rises (afraid homes stay muted). Full rules: the [Art Bible](SIGNAL_STATE_ART_BIBLE.md). Reference images: [ArtRefs](ArtRefs/index.html).
- **Light and colour are the score:** every household with Support above +30 lights a lantern and is in full colour; by Count Night won islands are vivid and lost ones grey.
- **PC-only quality:** real-time day/night, many small lights (about 600 lanterns), volumetric searchlights, fog, rain, storms, buoyancy, Gerstner storm waves, photo mode.
- **Readability:** amber = Lantern; steel grey and red = regime; lantern shapes and icons back up every colour.
- **Wren and the boat change over time:** stubble after custody, gifts from islanders hanging in the cabin, scratches and patches that never reset.

### 17.5 Audio
- **Score:** about 90 minutes; 1940s radio jazz, swing and noir, with folk instruments per district. Adaptive layers: explore → suspicious → chase → on air.
- **Original vocal theme song** over the late title card.
- **Diegetic radio:** every radio in the world plays what is on air (Lantern Radio, Hale's address, other stations).
- **Voice:** about 20 voiced characters, about 12,000 lines; Wren has normal, hoarse and shaken takes. **Final voices are AI-designed voices** (one designed voice per character, no cloning of real people), declared in the Steam AI disclosure; see AUDIO_DIRECTION §5 and §12.
- **Hale's nightly addresses** (about 30) respond to the player's actions.

---

## 18. UI and first-time experience

### 18.1 Screens
| Screen | Contents |
|---|---|
| **Title** | The archive desk (2008) and a tape machine; Continue, New Campaign, Load Reel, Settings, Extras |
| **HUD** | Day and time, days to the vote, Voice, Heat needle, throttle, fuel, compass; everything else appears only when needed |
| **Broadcast Composer** | Radio desk, card slots, impact preview per constituency, Integrity, Heat and Voice preview, "ON AIR" lever |
| **Map / opinion lens** | Constituencies, projected winners, Support, Fear, registration, links |
| **War Room** | 3D table map, crew figurines, action cards, AP counter, regime telegrams |
| **Election board** | Seat projection (21 seats), registration per constituency, Poll Watchers assignment |
| **Journal** | Quests, Facts (stamped VERIFIED), Rumours, Quotes (with mutations), people, gambit clues found |
| **Newspaper** | Every Sunday: polls, headlines |
| **Dialogue / interrogation** | Close-ups, portraits, visible checks; Pressure, Composure and the tea timer in duels |
| **Count Night** | Radio results, the seat bar filling, the map lighting or darkening |

### 18.2 First-time experience
1. **Cold open:** sailing out of the lighthouse cave with Amos on the radio; opening credits on the water.
2. **First broadcast** with ready-made cards; a window lights up; **title card**.
3. **Day 1:** first town on foot, first eavesdrop, first local issue, the player's own broadcast.
4. **Night 1:** War Room with 2 actions; the election board explained ("21 seats, we need 11").
5. **Day 2:** opinion lens. **Day 3:** relay towers. **Day 5–9:** the Friendly Questioning (introduces custody and gambits). **Day 7:** first Sunday newspaper (polls). **Day 14 (end of Act I):** Marr opens the Fact Desk and exposure checks begin.
6. Every new system arrives with a story reason; none before it is needed.

---

## 19. Technical design

### 19.1 Stack
| Area | Choice |
|---|---|
| Engine | Unity 6000.3, URP (Forward+) |
| Dialogue | Ink (inkle, MIT licence) or Yarn Spinner (MIT), with a custom presentation layer |
| Camera | Cinemachine 3 |
| Input | Input System (already in the project) + Steam Input |
| Navigation | AI Navigation (already in the project) for boats and townspeople |
| Data | ScriptableObjects for content; versioned JSON saves |
| Localization | Unity Localization |
| Platform | Steamworks.NET (achievements, cloud saves); GOG Galaxy optional |
| Tests | Unity Test Framework: simulation unit tests, save round-trips, a balance bot that plays all 60 days |

### 19.2 Systems
| System | Responsibility |
|---|---|
| `CampaignClock` | Days, the countdown, day phase timing, Lie Low / Travel, scheduled dates (Sundays, Day 50, 59, 60) |
| `ElectionSystem` | Constituencies, registration, polls, Poll Watchers, Election Day turnout, choice, fraud, the count, results |
| `OpinionSim` | Pure C#, deterministic and seeded; 640 households, ~3,000 links; overnight changes |
| `BroadcastComposer` | Cards → preview → apply to households in range |
| `VoiceResource` | Wren's Voice, hoarse and shaken states, voice take selection |
| `IntegrityLedger` + `FactDesk` | Integrity changes, exposure checks (seeded), backlash |
| `BroadcastHistory` + `QuoteEcho` | Every aired line, mutations, misquotes; feeds the newspaper, NPCs and Marr's duel |
| `HeatSystem` | Heat per area, DF boats, lockdowns |
| `SilenceTracker` | Anticipation and Rumours of Capture |
| `RegimeAI` | Utility AI for nightly moves |
| `GambitDirector` + `ChorusDirector` | The deck, triggers, clue seeding, owners and duels |
| `DuelFramework` | Tea Duel, Mirror Broadcast, Storm Mast, Quiet Marsh, Live Debate, Last Frequency |
| `CustodyController` / `InterrogationDuel` | Jail days, cellmates, notes, escape, crew autopilot; Pressure / Composure |
| `WarRoom` | Actions, AP, regime turn presentation, newspaper |
| `PatrolAI` | Built from the jam's `EnemyMover` (NavMesh kept); alert states, vision cones, hearing |
| `BoatController` | Built from the jam's handling; engine throttle levels and sail (wind), buoyancy, weather, tides |
| `BoatLoadout` | Refit stage, module levels, salvage items, gadget mounts, cosmetics, crew stations, Hull / Transmitter / Fuel condition, visible upgrade meshes |
| `ShipsLog` | Daily voyage log page (feeds the frame story) |
| `TideSystem`, `SoundStealth` | Tides and channels; sound events and masking |
| `OnFootController` | Third-person movement, crowds, social stealth |
| `QuestSystem`, `DialogueRunner` | Quests and story flags shared with the simulation |
| `EpisodeFramer`, `MetaTouches` | Episodes, recaps, title-screen variants, reel saves |
| `MicInputService` | Optional; loudness and silence on the device only |
| `SaveSystem` | Versioned JSON, autosave at dawn, Steam Cloud |

### 19.3 From the jam prototype
- **Kept and grown:** `BoatController` handling, `EnemyMover` patrols (→ `PatrolAI`), pickups (→ salvage and supply caches), the three level layouts (→ the cores of Fisher's Reach, Foundry Bay and Capital Harbour).
- **Replaced:** `HouseManager` (→ the house view of `OpinionSim`; the 50% coin flip is removed), `GameManager` (→ `CampaignClock` + `ElectionSystem`), `CameraFollow` (→ Cinemachine), `MainMenu`.
- **Deleted:** `HuggingFaceTextToSpeech.cs`, `ClampUIWithinSafeArea.cs`, TextMesh Pro example scenes, unlicensed assets.

### 19.4 PC specs (targets)
| | Minimum (Low, 1080p 30 fps) | Recommended (High, 1440p 60 fps) |
|---|---|---|
| OS | Windows 10 64-bit | Windows 11 |
| CPU | Intel i5-6600 / Ryzen 5 1500X | i5-10400 / Ryzen 5 3600 |
| GPU | GTX 960 4 GB / RX 470 | RTX 3060 / RX 6600 |
| RAM | 8 GB | 16 GB |
| Storage | 15 GB (SSD recommended) | 15 GB SSD |

---

## 20. Content scope
| Content | Amount |
|---|---|
| Districts | 4 (about 2.5 × 2.5 km in total) |
| Boat refit stages | 4 |
| Boat modules × levels | 9 × 5 (each level visible on the model) |
| Gadgets | 6 |
| Shipwrecks / salvage items | 12 |
| Boat cosmetics | 8 hull paints, 6 sail patterns, ~20 flags, 5 bow lanterns, 30 islander gifts |
| Constituencies / seats | 21 |
| Households | 640 (about 1,900 voters) |
| Towns on foot | 14 + the Lighthouse + the prison |
| Influencers | 40 |
| Companions | 6 |
| Chorus duels | 6 (including Marr) |
| Gambits | 20 |
| Main quests | 1 per act + set pieces |
| Side quests | 24 (6 per district) |
| Local issues | 12 |
| Endings | 13 headline (4 early, 2 secret) + Seized overlay; 6 ending layers (Silent Tower, Count Night choice, 7 boat fates, 4 archivists, slides, final tape); ~30 epilogue slides from ~110 variants |
| Written words | about 140,000 |
| Voice lines | about 12,000 |
| Music | about 90 minutes + theme song |
| Hale's addresses | about 30 |
| Detail touches | 40+ (stubble, gifts, children's games, lantern graffiti…) |

---

## 21. Production plan
Assumes **you plus a core team of 3–4**, with contractors. A solo developer should double the timeline or use the cut list.
The full phase-by-phase plan, with work, deliverables and exit gates for each phase, is in **[PRODUCTION_ROADMAP.md](PRODUCTION_ROADMAP.md)**.

| Phase | Duration | Done when |
|---|---|---|
| **F Foundation** | 3–5 weeks | The repo is clean and builds a Windows .exe; unlicensed assets removed; AI workflow and code skeleton ready |
| **P0 Pre-production** | 3–4 months | `OpinionSim` + `ElectionSystem` + Composer + one War Room night are fun for 30 minutes in grey-box; the art style test is approved |
| **P1 Vertical slice** | 6–7 months | Prologue + Act I at final quality: the frame story, cold open, late title card, the Tea Duel, Voice, Radio Silence, a mock "Act I election" poll, 15 detail touches. This is the pitch, festival and Next Fest demo |
| **P2 Funding gate** | overlaps | Publisher, fund, grant or crowdfunding secured, or scope cut to the self-funded version |
| **P3 Production** | 14–17 months | Acts II–IV, Election Day, Count Night, all duels, quests, voice, endings |
| **P4 Alpha → Beta** | 5–6 months | Polish, localization, performance, QA, Steam Deck Verified |
| **P5 Launch + support** | 3 months | Launch, fixes, first free update |
| **Total** | **about 33–40 months** | |

**Cut list** (from the top if behind):
1. Microphone Mode
2. Tape-damage scenes, the ARG, the prequel audio drama
3. (Removed: voices are AI-designed, no casting.)
4. The Saltmarsh district → merge its story into Foundry Bay (3 seats move to Foundry)
5. Towns on foot → smaller "dock scenes"
6. Companions 6 → 4 (Tobias and Varro become story-only)
7. Gambits 20 → 12
**Never cut:** the election system, the opinion simulation, the Broadcast Composer, Voice, Integrity and the Fact Desk, the War Room, custody and interrogation, the Tea Duel, the Last Frequency, the lanterns.

---

## 22. Business, release and marketing
- **Storefronts:** Steam (main), GOG (DRM-free), itch.io.
- **Price:** $29.99; Director's Edition $39.99; soundtrack $7.99 separately.
- **Post-launch (free):** *Short Campaign* mode (a 20-day remix with random constituencies and a heavier gambit deck), photo mode additions, accessibility updates.
- **Marketing beats:**
  | When | Beat |
  |---|---|
  | −18 months | Teaser: black screen, static, a lighthouse beam, a whisper: *"Is anyone listening?"* |
  | −15 months | ARG: a web page streaming in-world "Lantern Radio" broadcasts weekly |
  | −12 months | Reveal trailer + Steam "Coming Soon" page |
  | −9 months | Festival submissions (check each event's rules and dates) |
  | −6 months | Next Fest demo (Prologue + Act I, ending on the Tea Duel) |
  | −3 months | Press and creator preview builds |
  | Launch | Launch trailer around the theme song and *"A voice outlives the speaker."* |
- **Never reveal** in marketing: Marr = LANTERN-1, Hale's lost voice, the archivist's identity.
- **Legal checklist** (see [Publishing Bible §6](GDD/00_Publishing_Bible.md)): remove unlicensed assets; human-made final art, voices and music; disclose any AI content where stores require it.

---

## 23. Risks
| Risk | Mitigation |
|---|---|
| The election feels abstract ("numbers going up") | Lanterns, shutters, visible registration, voters ferried by Wren's own boat, Count Night as the emotional peak |
| The simulation is unreadable | House inspection with plain-language reasons; the opinion lens; monthly playtests asking "why did you lose that seat?" |
| The Composer feels like a spreadsheet | A physical radio desk, voiced output, effects seen in the world, 3–5 decisions per broadcast |
| Gambits feel unfair | Clues for every gambit; counterplay; Story mode highlights; the 15-day test |
| Political themes polarise | Fictional nation; propaganda criticised on every side (Calder can become the next Hale) |
| Scope | Vertical slice proves every layer; cut list ready; funding gate before full production |
| Microphone and meta features worry players | Off by default; local processing only; one toggle disables all meta touches |

---

## 24. Analytics and playtesting
- **Opt-in telemetry only** (a toggle at first launch).
- **Events:** `broadcast_aired`, `exposure`, `integrity_change`, `captured`, `custody_end`, `gambit_triggered`, `interrogation_end`, `war_room_action`, `regime_move`, `poll`, `registration_change`, `watchers_assigned`, `election_result` (seats, vote share, turnout per constituency), `duel_end`, `choice`, `ending`, `quit_point`.
- **Playtest questions every month:** *Could you explain why you won or lost that seat? Was the lie tempting? Did the gambit feel fair? Did Count Night move you?*
