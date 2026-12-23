# SIGNAL STATE — Game Design Document

**Version 2.0 · 2026-12-21 · master document · PC · design lock**

> This is the **single source of truth** for the game and the **fixed goal**: what is written here is what gets built. It replaces GDD 06, the Director's Cut (07) and the old Story.md, which are kept only as source material. Every other document follows this one; where another document disagrees, this one is right.
>
> **Version 2.0** removes the contradictions found by the [design audit](reports/DESIGN_AUDIT_AND_REPLAN.md) and writes in the redesigned rules. What changed is listed in [§25](#25-changes-in-version-20).
>
> **How this document changes.** A rule changes here first, then in the config assets, then in code. Each change is recorded in `Docs/ai/DECISIONS.md`.
>
> **Numbers marked †** are starting values that the balance bot tunes (targets: §14.4). Every other number is fixed unless the bot shows it breaks a target.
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
24. [Playtesting](#24-playtesting)
25. [Changes in version 2.0](#25-changes-in-version-20)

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
| **Platform** | PC: Windows, **Epic Games Store** (decision 2026-12-19; other stores may be added later) |
| **Engine** | Unity 6 (6000.3), Universal Render Pipeline (URP), fully 3D |
| **Length** | Main story 20–25 h; completionist 35 h+ |
| **Price** | $29.99 (−10% at launch). Director's Edition $39.99 (soundtrack, *Lantern Tapes* prequel audio drama, digital art book) |
| **Monetization** | Premium only. No ads, no in-game purchases |
| **Audience** | 16–40-year-old PC players who enjoy story-driven RPGs, systemic strategy and stealth |
| **Rating target** | PEGI 12 / ESRB T (authoritarian themes, imprisonment, mild peril, no gore). Verify at submission |
| **Violence** | None. Wren never harms anyone; no boat is ever sunk |
| **Languages** | English, with AI-designed voices for every scripted line (§17.5); narration and text built at run time are not voiced. Text is built for translation from the start; which other languages ship is decided at Alpha (candidates: FR, DE, ES, PT-BR, RU, ZH-Hans, JA, KO, HI, TR) |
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

**Key calendar dates.** Every date is defined by its distance from **Election Day**, so it moves when Election Day moves. The "Day" column is the standard 60-day campaign.
| Rule | Day | Event |
|---|---|---|
| Every 7th day before Election Day | 7, 14, 21, 28, 35, 42, 49, 56 | **Sunday newspaper:** polls and headlines |
| 10 days before | 50 | **Register closes:** after this, no new voters can be registered |
| 1 day before | 59 | **Election Eve:** the final broadcast (the Last Frequency duel) |
| Election Day | 60 | Polls open 07:00–19:00 in-game |
| The night after | after 60 | **Count Night:** results announced constituency by constituency |

- Districts stay open after their act. Players can return, but the regime keeps working there too.
- **Snap Election** (gambit, §10.5) moves Election Day 7 days earlier, to Day 53. Act IV then runs Days 46–52, the register closes on Day 43, the Last Frequency is on Day 52 and the last newspaper is Day 49. Nothing else changes.
- **Postponement** (gambit, §10.5) tries to cancel Election Day.
- **Custom countdown** (§14.2, 50–75 days): Act I is always 14 days; the days added or removed are spread evenly over Acts II–IV, and the dates above move with Election Day.

### 3.2 A day
Each in-game day has two phases:

```
DAY (real time, about 12 min, plus up to 3 min of curfew)                    NIGHT (turn-based, 2–4 min)
Sail ─► Dock ─► Talk / Investigate ─► Compose ─► Broadcast ─► Sail home under curfew ─► War Room ─► Regime turn ─► Dawn
```
- **Day phase:** real-time sailing, exploring towns on foot, conversations and broadcasts. The in-game clock runs from 06:00 to 21:00.
- **The clock:** one in-game hour lasts **50 real seconds**† on a normal day (15 hours in about 12.5 minutes). The clock stops in dialogue, menus and the pause screen; it keeps running while the radio desk is open (§6.1). Election Day uses a slower clock (§4.9).
- **Curfew (21:00–24:00):** play stays in real time. Wren must get to a safehouse (the Lighthouse or a hidden cove, §7.1); any patrol that sees a boat is Suspicious at once (§7.3). The night phase starts when Wren reaches a safehouse. At 24:00 Wren sleeps wherever the boat is: this counts as sleeping aboard (§7.1), and the boat starts the next day in the open. Night scenes in the story (the Prologue, the fog chase, the Quiet Marsh duel) are scripted and do not use this clock.
- **Night phase:** the War Room, a turn-based strategy board. The player assigns crew to tasks, then the regime takes its turn.
- **Quiet days:** to keep 60 days within 20–25 hours, the player can skip a day. Both are buttons on the map at a safehouse; there is no "end the day now" key.
  - **Lie Low:** stay hidden for the whole day. Awareness drops one full stance (§10.1), Voice is fully restored, the crew still works at night.
  - **Travel:** a crossing between districts takes the rest of the day (you arrive at dusk). It counts as a quiet day for Awareness (§10.1).
- About 35–45 of the 60 days are played in full; the others pass as a short montage.

### 3.3 Episodes (presentation)
Each in-game day is presented as an **episode** of a 1948 radio serial (see §17.1 *The Lantern Tapes*): a cold open, a "Previously on Lantern Radio" recap built from the player's choices, and an episode title stamped like a tape reel label.

---

## 4. The election: the heart of the game

### 4.1 The goal
The **Assembly of the Isles** has **21 seats**. Each seat represents one **constituency** (a group of nearby towns and households). Whoever wins **11 or more seats** forms the government, and their leader becomes **First Minister**.
- The Lantern Party's leader is **Senator Iris Calder**. The Iron Tide's leader is **Admiral Corvan Hale**, who has held the office of First Minister for twenty years without a vote; state radio calls him "the First Minister".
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

**The capital decides the election.** The first three districts hold 13 seats, more than the 11 needed, but they must not be enough in practice. The game is tuned so that a good player reaches Act IV projected to win **8–10 seats**, and the capital's 8 seats supply the rest. Two rules do this: seats that Wren has left behind slip back unless they are held (§5.3 step 6), and in Act IV the regime works on the Lantern's weakest held seats (§10.2).

### 4.3 Who votes
- Each **household** has **1–5 eligible voters** (about 1,900 eligible voters in total, roughly 90 per constituency).
- For simplicity, all voters in a household vote the same way.
- A household can only vote if it is **registered** (on the electoral register). At Day 0, **90%** of households are registered.
- On Election Day, each registered household decides **whether to vote** (turnout) and **who to vote for** (choice).
- **Island households:** 60 households (10 in each of six constituencies: Kettle Isle, Quill's Harbour, Ferry Landing, Monastery Reach, Reedcutters' Stilts, Prison Island) live on a small island with no polling station. They reach the polls by ferry (§4.4, §4.9).

### 4.4 The vote on Election Day
**1. Turnout:** the chance that a registered household goes to vote:
```
turnout = clamp( 0.55
               + 0.30 × (Interest / 100)
               − 0.40 × (Fear / 100) × WatcherFactor   // WatcherFactor: 1.0 with no Poll Watchers, 0.75 with one, 0.5 with two or more
               + GOTVBonus                               // +0.10 if it heard an Election Day broadcast
               + FerryBonus,                             // island households: −0.50 if no ferry runs, 0 if Wren or a ferry carries them
               0.05, 0.98 )
```
**2. Choice:** a household that votes picks the Lantern Party if `Support + random(−10…+10) > 0`, otherwise the Iron Tide. Households near zero are genuinely undecided.

**3. Fraud:** in each constituency **without Poll Watchers**, the regime adds false ballots equal to **8%** of that constituency's turnout to the Iron Tide (12% on Hardline). **One** Poll Watcher halves the fraud. **Two or more** stop it.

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
- **The register closes 10 days before Election Day** (Day 50). After that, the number of registered households is fixed.
- The regime can strike households from the register (the **Register Purge** gambit: −30% registration in up to 2 Lantern-leaning constituencies).
- The player restores registration with the War Room action **Registration Drive** (+15% registration in one constituency, until the register closes).

### 4.7 Polls
- Every **Sunday** (Days 7, 14, … 56), the **newspaper** prints an estimated seat projection and vote share for every constituency, with a **±5 point** margin of error.
- **Polls show an honest count:** the result if every ballot were counted fairly. Any constituency that would have fewer than 2 Poll Watchers today is stamped **"count at risk"**, with the seats that fraud would flip shown beside the projection. This is how the game teaches Poll Watchers.
- The War Room action **Canvass** gives a precise reading (±2) for one constituency and also adds Interest +5 there.
- On Story difficulty, polls are exact.

### 4.8 Poll Watchers
- **Poll Watchers** are trained volunteers who guard polling stations on Election Day.
- Trained in the War Room (**Train Poll Watchers:** 1 AP + 10 Funds = +3 Watchers).
- On the morning of Election Day, the player assigns them on the board: **2 per constituency** stops fraud and halves fear's effect on turnout there; **1** does half as much (§4.4). Covering all 21 fully needs 42, so most players must choose which seats to guard.
- Each Watcher comes from your Volunteers pool, so Watchers compete with other uses of people.

### 4.9 Election Day (Day 60): a special day
Polls are open 07:00–19:00 in-game. Election Day runs on a slower clock, **2 real minutes per in-game hour**† (about 25 real minutes), because the whole day is played and nothing can be skipped. There is no War Room that night; Count Night follows.

| Election Day activity | What it does |
|---|---|
| **Get-out-the-vote broadcasts (GOTV)** | Short broadcasts urging people to vote: +0.10 turnout in range. No Fact Desk check on Election Day, but lies still cost Integrity |
| **Ferrying voters** | The six small islands (§4.3, 10 households each) have no polling station. If the regime cancels the ferries (**Ferry Cancellation** gambit), Wren's boat can carry voters, up to 8 households per trip. There is not time to carry all 60 and do everything else |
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
| `fear` | 0…100 | How afraid they are; lowers turnout; above 60, shutters close (§5.4) |
| `interest` | 0…100 | How much they pay attention; raises turnout |
| `trust` | 0…100 | How much they trust Lantern Radio. Rises with honest broadcasts, falls when a lie is exposed (§6.4) |
| `voterType` | one of 6 | Sets their values and preferred tones (§5.2) |
| `values` | weight per issue | How much each issue matters (0.3–1.5) |
| `mood` | Hopeful / Angry / Afraid / Proud | Changes how tones land (§6.1); changed by events (§5.3 step 7) |
| `links` | 3–8 households | Neighbours, workmates and family who talk to each other. About 1 link in 5 goes to another constituency of the same district |
| `influencer` | id or none | A named islander they listen to (§8.2) |
| `island` | yes / no | Lives on a small island with no polling station (§4.3) |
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

**Fearful** is liked by no voter type. It has its own rule (§6.1): it works on households that lean Iron Tide, and it always adds Fear.

Each constituency has **1 local issue** (21 in total), discovered through conversation and eavesdropping there, for example *confiscated nets*, *unpaid wages*, *land seizures*, *the closed university press*. A local issue has a weight of **1.6** for the households of its own constituency and counts as an ordinary issue of weight 0.6† elsewhere in the district. Story events can add a temporary issue on top (for example *Tobias's arrest* in the Prologue).

### 5.3 Overnight changes
Every night, after the regime's turn:
1. **Word of mouth:** each household moves **10%** of the way toward the average Support of its links, weighted by Trust.
2. **Influencers:** a newly won influencer gives **+15 Support** to their network (12 households†) once, then **+2** each night. An arrested influencer gives **+10 Fear** to their network.
3. **Rumours** (true or false) spread along links for **3 nights**, giving +2 Support† to each household they reach. Each step has a **15%** chance to *mutate* (the **Echo effect**, §6.7).
4. **Regime rations** (a regime move): +10 Support toward the Iron Tide in a town, fading over 3 nights.
5. **Fear decay:** −2 Fear per night everywhere, unless a regime move added fear there that night.
6. **State radio:** the regime's everyday propaganda takes **1.5 × (1 − Trust / 200)** Support from every household each night. Households that trust Lantern Radio resist it. **Held ground:** the loss is doubled† in a constituency that is *not held*. A constituency is held if any one of these is true: a relay tower covers it, one of its influencers is won and free, or its households heard a Lantern broadcast in the last 7 days†. So ground Wren wins and then abandons slips back, and relays and influencers are how a district is kept after its act.
7. **Mood:** events change the mood of the households they touch, and the mood stays until the next event.
   | Event in the constituency | Mood becomes |
   |---|---|
   | An influencer arrested, voters intimidated, a town closed | Afraid |
   | A rally, a newly won influencer, a prisoner freed | Hopeful |
   | A regime trick or lie exposed on air, a Register Purge, cancelled ferries | Angry |
   | A Sunday poll showing the household's own side ahead there | Proud |
   At Day 0 mood follows the voter type's starting fear (Afraid above 50, otherwise mixed by seed).

### 5.4 Making the simulation readable
The player must always be able to answer "why did that household change?" from the screen (Pillar 2).
- **Lanterns:** any household with Support above +30 lights its porch lantern; brightness follows Support.
- **Shutters:** households with Fear above 60 close their shutters. A shuttered household hears broadcasts at **half Clarity**† and will not open the door on foot (no conversation, no Testimony) until its Fear falls or an influencer it follows is won.
- **Inspection:** hover over any house, from the boat or on foot, to see its family name, voter type, values, mood, Trust, registration, last broadcast heard and *why* it last changed ("Heard about the unpaid wages from neighbour Rosa").
- **Morning list:** each dawn shows the five biggest gains and the five biggest losses of the night, each with its reason.
- **Opinion lens:** a map view that shows Support, Fear, Interest, registration and links as a printed chart. Also shows each constituency's projected winner and whether it is held (§5.3 step 6).

---

## 6. Broadcasting

### 6.1 The Broadcast Composer
Each broadcast is assembled by the player at the radio desk from cards:

**Live airing.** The radio desk is a strip at the bottom of the screen, not a pause menu: the world and the clock keep running. Houses in range glow while it is open. Going on air takes **4 / 7 / 11 real seconds**† (Short / Standard / Long); the effect lands when the broadcast ends, on the houses in range at that moment, and shows as floating +/− Support numbers. Being seized cuts the broadcast off with no effect. A repeat key airs the last broadcast again without opening the desk. **A broadcast is always seconds of real time.** The 30 s, 90 s and 3 min below are how long it is in the story; no rule depends on them.

| Slot | Options | Where cards come from |
|---|---|---|
| **Issue** | Peace, Jobs, Tradition, Reform, plus discovered local issues | Local issues come from conversations and eavesdropping |
| **Tone** | Hopeful, Angry, Solemn, Humorous, Fearful | Hopeful, Angry and Solemn from the start; Humorous at Rhetoric 1, Fearful at Rhetoric 2 (§11.1) |
| **Evidence** (0–2) | **Facts** (true, checkable), **Testimonies** (true, personal), **Rumours** (unverified: each is secretly true or false), **Fabrications** (false) | Investigation, quests, Lena; Fabrications from Calder or leaked regime drafts. Wren starts with one Fact (the order for Tobias's arrest) |
| **Voice** | Wren, Calder, or a recorded **local voice** (an influencer) | Local voices: recruiting influencers. Calder: her recorded statements, from Act II |
| **Length** | Short (30 s), Standard (90 s), Long (3 min) | Always available (Long needs Voice ≥ 15) |

**Effect on each household that hears the broadcast:**
```
ΔSupport  = BaseImpact(Length)                 // Short 4, Standard 8, Long 14
          × IssueFit(values, issue)            // 0.3 … 1.6
          × ToneFit(voterType, mood, tone)     // 0.5 … 1.3
          × VoiceTrust(trust, voice)           // 0.6 … 1.6 (local voices ×1.3 in their own constituency)
          × Clarity(signal at the house)       // 0 … 1
          × VoiceCondition                     // 1.0, or 0.8 if Wren is hoarse
          × Anticipation                       // 1.0, or 1.3 after 1–2 days of radio silence (§6.6)
          + EvidenceBonus × Clarity            // per card: Fact +8, Testimony +6, Rumour +10, Fabrication +16
          then, if ΔSupport > 0:
          × Headroom = (100 − Support) / 200   // 1.0 at −100, 0.5 at 0, 0 at +100: the last converts are the hardest
ΔFear     = Fearful tone: +6 · Hopeful tone: −4 · others: 0
ΔInterest = +5 per broadcast heard (max 100)
ΔTrust    = +1 per broadcast heard whose evidence was only Facts and Testimonies (or none)
```
**ToneFit** has two parts, multiplied together and kept within 0.5–1.3:
- **Voter type:** ×1.2† for a tone the type likes (§5.2), ×0.8† for any other.
- **Mood:** ×1.15† when the tone suits the mood, ×0.85† when it clashes.
  | Mood | Suits | Clashes |
  |---|---|---|
  | Hopeful | Hopeful, Humorous | Fearful |
  | Angry | Angry | Humorous |
  | Afraid | Solemn | Angry |
  | Proud | Solemn, Hopeful | Fearful |
- **Fearful (the warning)** ignores voter type: ×1.3 on households with Support below 0, ×0.6 on the rest. It is the tool for shaking regime strongholds. Its price is Fear +6 on everyone who hears it, which lowers turnout for both sides (§4.4).

**Clarity** falls with distance from the transmitter (and from any relay tower in range), is halved for shuttered households (§5.4), and drops with a damaged Transmitter (§7.1).

Before going on air, a **preview map** shows the expected effect per constituency as a range (not an exact number), with the Integrity, Heat and Voice the broadcast will cost. The preview uses the same modifiers as the real broadcast (relays, modules, perks).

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
| Retracting a lie on air before it is exposed (§6.4) | +3† |
| An aired Rumour is later proved true | +3 (the cost is refunded) |
| A fake distress call (stealth trick) | −5 |
| Correcting a misquote in a town | +2 |
| Refusing Calder's fabricated scandal (Act III) | +10 |
| Exposing The Double with evidence | +8 |

**Effects:** influencers refuse to lend their voice below 40; Lena leaves the crew below 25; endings depend on it (§13).

### 6.4 The Fact Desk (exposure of lies)
A lie must be a real temptation (Pillar 3): it works, it can be got away with, and the player can manage the risk. The price of lying is the ending (§13), not an automatic loss.

**The file.** Every Fabrication and Rumour Wren airs becomes a **claim** in the Fact Desk's file. The Fact Desk **opens on the night of Day 14**, when Marr sets it up (§18.2). Nothing is checked before then, but every claim aired in Act I is already in the file when it opens.

**Checking is limited.** The Fact Desk cannot check everything.
- It investigates **1 claim per night**†. The regime move *Press the Fact Desk* (§10.2) adds **2** more that night.
- It picks the claim the most households heard; the newest wins a tie.
- Each investigated claim gets **one roll**:
  | Claim | Chance to be exposed |
  |---|---|
  | Fabrication | 60%† |
  | Rumour that is false | 40%† |
  | Rumour that is true | none: the Fact Desk finds nothing and drops it |
  Lena in the crew: −15 points. Lena at the Recorder station that day: a further −10 for that day's claims (§7.1a).
- After every reduction (Lena, burying, difficulty) the chance is never below **10%**†.
- A claim that survives its roll **goes cold** and is never checked again. A claim that is not investigated within **10 nights**† of airing also goes cold.
- No checks happen on Election Day or Count Night.
- Rolls are **seeded**: reloading a save does not change them.

**Exposure.** When a claim is exposed:
- the Support that broadcast gave is taken back in full (100%†) from the households that heard it;
- those households lose **10 Trust**†, so later broadcasts land weaker there and state radio pulls harder (§5.3);
- Integrity −10, the regime airs a mocking rebuttal, and the Sunday newspaper prints it.

**Managing a live lie.** While a claim is still in the file the player can:
| Action | How | Result |
|---|---|---|
| **Retract** | Air a Short broadcast with the *Correction* card for that claim | The claim leaves the file. Households in range lose the Support it gave them (no more than that) and gain Trust +1. Integrity +3† |
| **Bury** | Air Facts on the same issue to the same constituency | Each such broadcast lowers that claim's exposure chance by 10 points† |
| **Investigate** | War Room action, Lena (§9.2) | Reveals whether a Rumour is true. True: it becomes a Fact, the claim leaves the file, Integrity +3. False: the card is destroyed; if it was already aired the claim stays in the file and can be retracted |

**By difficulty:** Story halves every exposure chance. On Hardline and Ironman a claim never goes cold by age, and a claim that survived its roll can be reopened once.

### 6.5 Heat and triangulation
Broadcasting reveals Wren's position to the regime's direction-finding boats (**DF boats**). **Heat** (0–100) belongs to the waters of the constituency Wren broadcast from.
| Broadcast | Heat added to the area |
|---|---|
| Short / Standard / Long | 10 / 25 / 45 |

| Heat | Regime response |
|---|---|
| ≥ 40 | A DF boat heads to the point of the last broadcast |
| ≥ 70 | Two DF boats and the nearest patrol cutter head there; the area's searchlight towers turn toward it |
| ≥ 100 | **Lockdown** for the rest of the day: no broadcast can be started from that area, every patrol in it is Suspicious on sight, and patrol boats sit on its exits. Awareness +5† |
- **Heat falls in real time:** 8 per real minute† while Wren stays in the area, 16† once Wren has left it. "Broadcast, move, broadcast" is the intended rhythm. Heat does not carry over to the next day.
- **Relay towers** (built at night) take a share of the Heat: with a relay covering the area, 60%† of a broadcast's Heat lands on the boat's area and 40% on the relay's, where it draws DF boats to the tower instead (and can get the tower raided, §10.2).
- **Frequency hopping:** while a Long broadcast is on air a tuning needle drifts, and holding it centred for the whole air time cuts that broadcast's Heat by up to 30%. Set to automatic it gives a flat 15%.
- **Storms** hide the signal (Heat ×0.5 for broadcasts made in a storm) but make sailing dangerous.

### 6.6 Radio Silence
- **Anticipation:** a district that heard a Standard or Long broadcast and then hears nothing from Lantern Radio for **1–2 whole days** gives the next broadcast there ×1.3 impact.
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
| **Name** | Registered as the *Marigold* (1931); renamed **the Lantern** in the Prologue, when Wren paints over the old name and daubs the new one by hand. The outline of *Marigold* never fully disappears. At Refit I the new name is lettered properly |
| **Type** | 11 m wooden fishing boat with a diesel engine **and** an auxiliary sail |
| **Spaces** | Wheelhouse (helm + **radio studio**), deck (gadget mounts, lantern at the bow), cabin (bunk, stove, gifts), engine room, cargo hold |
| **Roles** | Travel · broadcasting studio · mobile safehouse · cargo and smuggling · **voter ferry on Election Day** |

**Movement** (thrust, drift, speed-dependent turning):
- **Engine:** throttle levels Drift · Slow (quiet) · Cruise · Full (loud). Uses fuel.
- **Sail:** raise the sail to move **silently and without fuel**. Speed depends on the wind (a wind pennant on the mast shows direction and strength). The boat can't sail into the wind (less than 60° off it; 45° with the Racing Rig). A raised sail is easier to see by day.
- **Engine noise** is shown as a faint ring on the water; Seamanship and Silent Gear shrink it. Patrol cutters and DF boats inside the ring hear the boat (§7.3). The broadcast range is a different, amber ring that shows only while the radio desk is open.

**Condition** (shown on the HUD only when it matters):
| Meter | Damaged by | Effect when low | Repair |
|---|---|---|---|
| **Hull** (0–100) | Reefs, mines, storms, scraping docks | Below 30: leaking, speed −30%. At 0: the boat **doesn't sink**; it drifts and is towed home, costing the rest of the day | At the Lighthouse (Parts + one night), or a field patch at sea (Engineering 2, uses Parts) |
| **Transmitter** (0–100) | Storms, the Censor's jamming, rough seas while broadcasting | Below 50: Clarity −25%. At 0: no broadcasts | Amos at the Lighthouse; field repair with Engineering 3 |
| **Fuel** | Engine use | Empty: sail only | Ports, Pell, smuggled supplies, the hidden reserve tank |

**Mobile safehouse:** Wren can anchor in a **hidden cove** and sleep aboard instead of returning to the Lighthouse. The night phase still happens, with a smaller War Room (only Wren and the crew aboard act, 2 AP at most), and sleeping aboard restores +40 Voice instead of +60. Being caught out at 24:00 (§3.2) gives the same small night, but the boat is in the open at dawn.

### 7.1a Crew stations
Up to **2 companions** can sail with Wren. Each takes a station and gives a bonus. Crew who sail come home with Wren and still give their AP in the War Room that night (§9.1):
| Companion | Station | Bonus at sea |
|---|---|---|
| **Amos** | Engine room | Field repairs without Parts once per day; storm damage −30% |
| **Pell** | Lookout | Marks mines and reefs within 40 m; spots floating salvage |
| **Lena** | Recorder | Records Testimonies at docks; −10 points of exposure chance for claims aired that day (§6.4) |
| **Mags** | Deck | Dockside rallies straight from the boat (no War Room action needed, once per day) |
| **Tobias** | Second microphone | Broadcasts get a second Voice: Reform issues ×1.2; shares Wren's Voice cost |
| **Varro** | Helm | Shows current patrol routes in the district |

### 7.2 The world at sea
- **Size:** about 2.5 × 2.5 km across 4 districts, each streamed as its own region.
- **Day and night:** the clock runs 06:00–21:00 during the day phase; curfew sailing from 21:00 to 24:00 (§3.2).
- **Weather:** calm; fog (vision −50% for everyone, patrols included); rain (noise −30%); storm (heavy drift, radio interference, signal hidden).
- **Tides:** the tide turns every 6 in-game hours (high at 06:00 and 18:00, low at 12:00 and 24:00), which is about every 5 real minutes. Tides open and close shallow channels and reveal or hide mines.

### 7.3 Threats
| Threat | Behaviour |
|---|---|
| **Patrol cutter** | States: Patrol → Suspicious (?) → Chase (!) → Lost (…). Searchlight cone 60°, 18 m (24 m at night) |
| **DF boat** | **Hears, never sees.** It has no searchlight and cannot seize. It goes to the point Heat sends it to (§6.5) and listens there: if the Lantern's engine noise ring reaches it, it calls the nearest patrol cutter to that spot. Under sail or at Drift it cannot find Wren at all |
| **Searchlight towers** | Fixed sweeping cones in harbours; can be sabotaged |
| **Sea mines** | Saltmarsh and, late game, Capital Harbour. Visible within 15 m, or from 40 m with Pell on lookout, or on a chart. Touching one damages the hull |
| **Curfew** | From 21:00, or all day during **Curfew Week**: patrols keep sailing, and any boat they see is Suspicious at once |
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
| **The old boat** (the *Marigold* as found) | Prologue | Patched hull, army-surplus transmitter in a crate, a thin whip antenna, the new name daubed by hand | 2 |
| **Refit I: the Lantern** | Act I, the night of Day 12 (Amos) | Tall antenna mast, the wheelhouse becomes a radio studio, a lantern hung at the bow, the name lettered properly. Amos also fits the Jammer (§7.7) | 3 |
| **Refit II: the Dockyard Refit** | End of Act II (Mags's shipyard, secretly at night) | Reinforced hull, bigger engine housing, a cargo hold, union-red trim | 4 |
| **Refit III: the Last Transmitter** | Act III (Amos's loyalty quest; otherwise a weaker version at the start of Act IV) | Amos's wartime transmitter installed; a directional antenna array; brass fittings | 5 |

### 7.6 Module upgrades
Bought with **Parts** at Amos's workshop (or a shipyard after Refit II). Every module has **5 levels**:
- **Costs per level:** 40 / 80 / 140 / 220 / 320 Parts (800 per module).
- **Level 5** also needs that module's **salvage item** from a shipwreck (9 items, one per module).
- A campaign earns about 4,800 Parts†: about 1,600 from salvage and supply caches at sea, 1,400 from quests and refit gifts, 1,000 from Pell's smuggling runs (25 a run) and 800 from won towns. Relay towers (50 each) and repairs come out of the same pool. The 9 modules would cost 7,200 to max, so **players choose a build**: a fast smuggler, a silent ghost, a long-range broadcaster or a voter ferry.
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

**Salvage items** (12 wrecks: 9 hold one item each, and some items come in pairs): Brass Screw ×2, Naval Rigging, Ironwood Planks ×2, Naval Valve Set, Wartime Crystal Set, Signal Lamp Lens ×2. The other 3 are story wrecks with unique logbooks and letters.

### 7.7 Gadgets (deck mounts)
The deck has **3 gadget mounts** (2 until Refit II), on keys 1–3. Gadgets are unlocked by the story and companions, and recharge each day.
| Gadget | Unlocked by | Effect | Uses per day |
|---|---|---|---|
| **Decoy Buoy** | Pell (Act I) | A buoy that plays static; patrols within 15 m investigate it for 5 s | 2 |
| **Jammer** | Amos (Act I, with Refit I) | One patrol's searchlight and radio go dark for 3 s | 2 |
| **Flare** | Mags (Act II) | Fires a flare at a chosen point; patrols go to look | 1 |
| **Fog Pot** | Saltmarsh reed-cutters (Act III) | Creates a fog patch 25 m wide for 20 s | 1 |
| **Leaflet Cannon** | Printing quest (Act II) | Fires leaflets onto a shore: +3 Support to nearby households at once, with no broadcast and no Heat, but Awareness +2. Weaker than printed leaflets (+5, §9.2) because it costs no AP and lands the same day | 2 (uses 10 Paper†) |
| **Recording Buoy** | Lena + Amos (Act III) | Drop a buoy loaded with a composed broadcast. It goes on air 30 real seconds† later from where it floats: the effect and the Heat are at the buoy, not the boat | 1 |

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
- **40 influencers:** named islanders with portraits and voice lines who each sway a network of 12 households†. Every constituency has one **lead influencer** (21), whose voice can be recorded for broadcasts (§6.1); the other 19 are spread over the larger constituencies. Examples: café owner Rosa Vell, Father Ibbot, Brother Anselm, teacher Hanne Sorel, Captain Doran (retired).
- Winning an influencer usually needs a quest, evidence, or a dialogue check, not just broadcasts. An influencer can only be won once their own household's Support is 0 or higher.
- **Influencers can be arrested** by the regime (§10.2); protecting them is a War Room action.

### 8.3 Information
| Type | Truth | How to get it | Use |
|---|---|---|---|
| **Fact** | True, verified | Documents, photographs, Lena's investigation | Strong, safe evidence |
| **Testimony** | True, personal | Recorded interviews with islanders | Safe evidence, emotional |
| **Rumour** | Hidden: each Rumour is true or false, fixed when it is found | Eavesdropping in cafés, docks, markets | Strong but risky evidence; Lena can investigate it into a Fact or prove it false (§6.4) |
| **Fabrication** | False | Offered by Calder, found in leaked regime drafts | Strongest evidence; costs Integrity and can be exposed |
| **Local issue** | — | Conversations | Unlocks a powerful Issue card for that constituency (§5.2) |
| **Varro's Log** | True | Four pages of Commander Varro's private logbook, one hidden in each act | With all four, Varro can be persuaded to defect (§13.1) |

### 8.4 Dialogue
- **Checks are visible and deterministic:** requirements are shown, e.g. *[Streetwise 3]* (three Streetwise perks, §11.1), *[Evidence: Quill's ledger]*, *[Mags loyal]*. There are no hidden dice in dialogue.
- **Conviction options** cost Voice.
- Knowledge (Facts, Rumours, local issues) unlocks dialogue options.

---

## 9. The War Room: night strategy

### 9.1 How a night works
1. The crew gathers at the Lighthouse (or a safehouse) around a 3D table map.
2. The player has **Action Points (AP):** Wren gives 1; each companion in the crew gives 1, or 2 at loyalty +2 or higher (§11.2); Volunteers give +1 AP per 20 Volunteers (max +3). Night 1 is Wren and Amos: 2 AP.
3. The player assigns crew figurines to actions. Three actions need their specialist in the crew and free that night: **Smuggle** (Pell), **Rally** (Mags), **Investigate** (Lena). Any figurine can do the others.
4. The **regime turn** follows (§10.2), shown as telegrams and stamps.
5. The overnight simulation runs (§5.3). Dawn.

### 9.2 Actions
| Action | Cost | Effect |
|---|---|---|
| **Print leaflets** | 1 AP + 20 Paper | Next day: +5 Support in one town, no Heat; Awareness +2 |
| **Build relay tower** | 2 AP + 50 Parts | A tower in one constituency: broadcasts made in the district reach it at ×1.5 range†, it takes a share of Heat (§6.5) and it keeps the constituency held (§5.3). Can be found and raided |
| **Scout patrols** | 1 AP | Reveals a district's patrol routes and searchlight timings for tomorrow |
| **Smuggle supplies** | 1 AP (Pell) | One of: +30 Fuel, +20 Paper or +25 Parts† |
| **Protect an influencer** | 1 AP | Blocks tonight's arrest attempt on them |
| **Organise a rally** | 2 AP (Mags) | Next day: rally event (+12 Support, +10 Interest in a town); Awareness +6 |
| **Investigate** | 1 AP (Lena) | Reveals whether a Rumour is true: it becomes a Fact, or is proved false (§6.4) |
| **Canvass** | 1 AP | Exact poll (±2) of one constituency; Interest +5 there |
| **Registration Drive** | 1 AP + 10 Funds | +15% registration in one constituency (until the register closes) |
| **Train Poll Watchers** | 1 AP + 10 Funds | +3 Poll Watchers |
| **Free a prisoner** | 2 AP + 20 Funds (a bribe) or a plan from a quest | Free a detained crew member or influencer; or shorten Wren's custody by 1 day |
| **Sabotage** | 2 AP | Disable a searchlight tower or DF station for 2 days |

### 9.3 The Sunday newspaper
Every 7 days: projected seats and vote share per constituency (±5), headlines reacting to the week (including exposed lies and mutated quotes), and one regime clue.

---

## 10. The regime: Awareness, the Chorus, gambits, custody

### 10.1 Awareness
**Awareness** (0–100) is how much the regime is focused on Lantern Radio. It must move: careful play sits between Concerned and Hunting, and Crackdown is the result of specific loud choices (§14.4).

**It rises with:**
| Cause | Awareness |
|---|---|
| A broadcast | The area's Heat just after it, divided by 25, rounded down†. A Short broadcast into a cool area adds 0; a broadcast that takes the area to 100 adds 4 |
| Lockdown (Heat 100) | +5† |
| Printed leaflets · Leaflet Cannon shot | +2 each |
| A rally | +6 |
| Wren captured | +10 |
| Escaping custody | +15 |

**It falls:**
- **Every night:** by 10% of its current value, at least 2†.
- **After a quiet day** (no broadcasts, no rallies; a Travel day counts): the nightly fall is doubled.
- **After a Lie Low day:** instead, it drops by 8, or to the top of the stance below if that is lower (from 62 to 49, from 40 to 24, from 26 to 18, from 20 to 12).

| Awareness | Regime stance |
|---|---|
| 0–24 | **Dismissive:** few patrols; one slow DF boat per district |
| 25–49 | **Concerned:** two DF boats per district; influencer arrests begin |
| 50–74 | **Hunting:** town closures, town checkpoints, the Fact Desk is pressed more often |
| 75–100 | **Crackdown:** state-of-emergency events, mines laid, rallies broken up |

### 10.2 The regime turn
Every night the regime makes **2 moves** (Dismissive), **3** (Concerned/Hunting) or **4** (Crackdown), chosen by a utility AI that looks at polls, Awareness and the act. About 1 move in 7† goes to a random target instead of the best one, so the regime cannot be read perfectly.
| Move | Effect | Target |
|---|---|---|
| Arrest an influencer | Their nightly bonus stops; +10 Fear in their network (§5.3) | The won influencer whose network holds the most Lantern Support. Not available while Dismissive |
| Close a town | +5 Fear†; the town cannot be entered on foot next day | Where Lantern Support rose most |
| Raid a relay tower | The tower is destroyed | The tower that took the most Heat |
| Counter-broadcast on state radio | −6 Support† in a constituency | Where the Lantern leads narrowly |
| Hand out rations | +10 Support toward the Iron Tide in a town, fading over 3 nights | Where the seat is closest |
| Add patrols | One more cutter in a district next day | Where Wren broadcast most |
| Press the Fact Desk | +2 investigations tonight (§6.4) | Only after Day 14, and only if the file is not empty |
| Intimidate voters | +10 Fear in a constituency | Where Lantern turnout matters most |
| State of emergency (Act IV only) | +5 Fear† across a district; all-day checkpoints | The capital first |

**Act IV:** counter-broadcasts, rations and intimidation go first to the constituencies the Lantern holds by the smallest margin anywhere in the Isles, not only in the capital (§4.2).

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
- **The deck:** 20 gambits. Each campaign plays **6–9** of them (plus the Election Day ones, 19 and 20, if their conditions are met).
- **Two are in every campaign:** *The Friendly Questioning* (Act I, a fixed scene) and *The Double* (Act II, when its trigger is met), because each carries a Chorus duel every player must see. The rest are drawn.
- **Pacing:** at most one every 4 days; never two in a row in the same district.
- **Fairness:** each gambit leaves **1–2 clues** beforehand (an overheard line, a headline, a companion's unease, a changed patrol route). Noticing and acting on the clue avoids or softens it.
- **Time budget:** on Campaign difficulty, gambits cost about **6–12 days** on average. The game is tested to stay winnable after losing 15.

### 10.5 The gambit deck
| # | Gambit | Owner | Trigger (hidden) | Effect | Time / vote cost | Counterplay |
|---|---|---|---|---|---|---|
| 1 | **The Friendly Questioning** *(scripted)* | Whisper | Days 5–9: the first time Wren docks at a guarded port, or at dawn on Day 9 if that has not happened | Papers check turns into a tea interrogation; released next morning | 1 day | Win the duel: the officer later becomes an informant |
| 2 | **The Fake Interrogation** | Whisper | Awareness ≥ 30 | Interrogation staged in front of a planted "fellow prisoner" | 1 day + later leak | Lena checks the cellmate's story; Streetwise 3 spots the act |
| 3 | **False Arrest** | Static | Lantern leads a district poll by 5+ | Arrest on made-up smuggling charges | 2–6 days custody | Clean cargo; Pell spots the setup; a lawyer cuts custody to 2 days |
| 4 | **Planted Evidence** | Static | Docked overnight in a regime port | Contraband hidden aboard; found at next checkpoint → custody | 0 or 3–5 days | Search the boat; Amos's routine check |
| 5 | **The Tail** | Static | After a release from custody | A dark boat follows Wren to the safehouse | 0, or a raid (lose a relay, 1 day) | Shake it in fog or reeds; Lie Low |
| 6 | **The Double** *(always played)* | Echo | Act II, once the Lantern leads any Foundry Bay seat; Day 24 at the latest | A fake Lantern Radio airs hateful messages in Wren's style | −Support daily until exposed | The Mirror Broadcast duel (+8 Integrity) |
| 7 | **Snap Election** | Anthem | Lantern leads nationally on Days 35–45 | Election Day moved 7 days earlier; every dated event moves with it (§3.1) | −7 days | Side quest *The Court of the Isles* blocks it |
| 8 | **Curfew Week** | Censor | Awareness ≥ 60 | 3 days of all-day curfew | Daytime lost for 3 days | Night sailing, Silent Gear, leaflets |
| 9 | **The Quarantine** | Censor | A district swings fast | A fake fever outbreak closes an island | Island unreachable 4 days | Lena exposes it; backfires on the regime |
| 10 | **Mole in the Crew** | Marr | Night 20+, a new volunteer joined | War Room plans leak; the regime pre-empts them | Actions wasted until found | Investigation; confront or feed false plans |
| 11 | **Influencer Turned** | Echo | A won influencer's family is threatened | They denounce Wren on state radio | −Support in their network | Protect them beforehand; rescue their family |
| 12 | **Radio Blackout** | Censor | 3+ Long broadcasts in a week | Frequency jammed | 2 days without broadcasts | Engineering 3 switches frequency |
| 13 | **Show Trial** | Marr | A companion is captured | Their trial is broadcast live | 3 days to respond | Rescue, or a counter-broadcast with Facts |
| 14 | **The Amnesty Offer** | Marr | Tobias imprisoned, Acts II–III | Tobias freed if Lantern Radio is silent for 5 days; then Marr asks for silence until the election (accepting ends the campaign: *The Quiet Life*, §13.2) | 5 days if accepted | Accept, refuse, or fake silence via relays |
| 15 | **Sting Operation** | Static | Wren seeks a better transmitter | A "resistance contact" is a trap | 0 or 2–6 days custody | Send Pell to scout; Varro warns Wren (if defected) |
| 16 | **Postponement** | Anthem | Lantern projected to win, in the last 8 days before Election Day | Hale tries to cancel the election | Race against time | Broadcast the order before it's signed (needs influencers) |
| 17 | **The Missing Day** *(rare)* | Whisper | Hardline/Ironman, late game | Wren wakes with no memory of a day | 1 day + unknown leaks | Investigate what leaked |
| 18 | **Register Purge** | Censor | From Day 30 until the register closes, a constituency leans Lantern | −30% registration in up to 2 constituencies | Lost voters | Registration Drives before the register closes |
| 19 | **Ferry Cancellation** | Marr | Election Day | Ferries to the 6 small islands cancelled (§4.3) | Island households: turnout −0.50 | Wren's boat ferries voters |
| 20 | **Ballot Box Swap** | Anthem | Election Day, a constituency without Watchers | A box of real ballots replaced with fake ones | That station's votes lost | On-foot stealth to catch it; Poll Watchers prevent it |

### 10.6 Custody
**Custody** happens when Wren is caught or a gambit says so. A careful player may never be seized at sea, so the Friendly Questioning (gambit 1) is everyone's first taste of it. A seizure before that scene is ordinary custody and does not replace it.
- **Length** on Campaign: 2 days while the regime is Dismissive, 3 Concerned, 4 Hunting, 5 Crackdown; +1 day for a serious charge (contraband aboard, or an earlier escape). Other difficulties: §14.1.
- **Where:** each district's **harbour lock-up**, a small cell block (one interior layout, dressed per district). Only long-term prisoners such as Tobias are held on Prison Island in the capital.
- **Playable:** each custody day is 3–5 minutes of play in the lock-up, as a small walkable scene, not a menu:
  - talk to **cellmates** (often arrested influencers; winning one gives a big influence boost after release)
  - **smuggle a note** to the crew through a persuaded guard (+1 War Room action)
  - listen to the **prison radio** (Hale's address hints at the next gambit)
  - plan an **escape** (ends custody early; Awareness +15; "wanted" for 3 days)
  - **wait it out** (keeps Integrity clean; a "Prisoner of Conscience" story beat: Trust +5† in districts that know Lantern Radio)
- **Meanwhile:** the clock runs. The crew runs the War Room **on autopilot**: the player gives no orders; the crew has 60% of its AP (rounded down) and spends it by a fixed priority (protect influencers, then leaflets, then registration and Watchers). A smuggled note adds one action of the player's choice. Each district without broadcasts loses 1 Support per night.
- After custody, Wren's appearance shows it (tired eyes, a borrowed coat, hands that shake on the dial).

### 10.7 Interrogations
A voiced **dialogue duel**, used by the Whisper and the custody system.
- The interrogator has **Pressure**; Wren has **Composure** (both 0–10). Composure starts at 10†. Wren wins if Composure is **6 or more**† when the duel ends and no name, safehouse or relay was given away.
- In the Tea Duel, the tea's temperature is the visible timer; as it cools, Pressure rises. The timer stops whenever the game is paused, and the *Relaxed timers* setting (§15) stops it while the player is choosing an answer.
- Answers can be **truthful, evasive, defiant, prepared or a lie**, checked against what the interrogator actually knows (revealed piece by piece through Streetwise). A **prepared** answer is one rehearsed beforehand with a companion; it exists only if the player acted on the gambit's clue.
- Each answer costs Voice (§6.2).
- **Risk:** reveal a safehouse, a name or a relay, and the regime acts on it that night. A confession adds Awareness +5†.
- **Reward:** turn the conversation and learn regime plans, or recruit the interrogator.

---

## 11. Progression: skills, crew, resources, boat

### 11.1 Wren's skills
Wren gains **XP** from quests, broadcasts, discoveries and duels. Wren starts at level 0 and the **level cap is 20**: each level gives one perk point. There are five skills with five perks each, bought in order (25 perks), so no campaign can buy everything. A **skill level** is the number of perks owned in that skill (0–5); this is the number that checks such as *[Streetwise 3]* and "Engineering 2" refer to.
| Skill | Improves | Example perks |
|---|---|---|
| **Rhetoric** | Broadcast impact, new tones, conviction | *Light Touch* (level 1: the Humorous tone), *The Warning* (level 2: the Fearful tone), *Plain Speech* (Facts +25%), *Disarm Fear* (Hopeful tone removes double fear) |
| **Engineering** | Relays, upgrades, frequency hopping | *Field Splice* (relays −30% cost), *Tight Band* (Heat −20%) |
| **Seamanship** | Handling, quiet sailing, weather | *Quiet Hands* (engine noise ring −20% at Slow and Cruise), *Storm Runner* |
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
- **Loyalty** runs from −3 to +3. At −3 a companion leaves (Pell and Varro may betray Wren instead). At +2 or higher a companion gives 2 AP in the War Room instead of 1 (§9.1).

### 11.3 Resources
| Resource | From | For |
|---|---|---|
| **Fuel** | Ports, Pell, smuggling | Sailing |
| **Paper** | Printers, smuggling | Leaflets |
| **Parts** | Salvage, quests, Amos | Boat module upgrades, repairs, relays |
| **Salvage items** | The shipwrecks | Level 5 boat upgrades |
| **Funds** | Donations from won towns, Calder | Bribes, repairs, registration, Watchers, bail |
| **Volunteers** | Grow with Support in won towns | War Room AP, rallies, Poll Watchers |
| **Poll Watchers** | Trained from Volunteers | Election Day protection |
| **Tea with honey** | Bought or gifted | Voice recovery |
- **Starting stock**†: Fuel 100, Paper 40, Parts 50, Funds 30, Volunteers 10, one Fact.
- **Nightly income**†: each constituency the Lantern leads gives +3 Funds and +2 Volunteers.

---

## 12. Story overview
The full story, characters and world are in the **[Bible](SIGNAL_STATE_BIBLE.md) Parts 2–6**. Summary:

- **Prologue (Day 0):** Hale announces the election in sixty days. That night Wren's brother **Tobias** is arrested for owning a radio. **Old Amos** reveals the boat and the transmitter. First broadcast. The title appears about 25 minutes in, when the first window lights up.
- **Act I (Days 1–14, Fisher's Reach):** recruit **Pell**; the first Tea Duel with **the Whisper** (Days 5–9); **Lena** joins on the first free morning after the Tea Duel (Day 10 at the latest); first contact with **Commander Varro**; the fog chase (Day 11); **Refit I** on the night of Day 12; on Day 14 **Marr opens the Fact Desk**.
- **Act II (Days 15–30, Foundry Bay):** **Mags** and the dock strike; **Quill's** double game; **the Echo** and the fake Lantern; Tobias found alive in the Capital prison.
- **Act III (Days 31–45, the Saltmarsh):** mines, **Brother Anselm**, **the Censor** and **the Static**; the prison break; **Calder** asks Wren to broadcast a fabricated scandal (**Truth or Lie**).
- **Act IV (Days 46–59, Capital Harbour):** the register closes on Day 50; state of emergency; Varro's choice; **the Live Debate** against **the Anthem**; on Election Eve, **the Last Frequency** against **Marr**.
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
| **Varro** | Defected / Cold ally / Neutral / Hunter | All four pages of Varro's Log (§8.3) + persuasion + Integrity ≥ 50 → Defected; blackmail → Cold ally; ignored → Neutral or Hunter |
| **Wren** | Free / Seized | In custody on Election Day → Seized |
| **Companions** | Loyalty −3…+3 each; present or gone | Epilogue slides, secret endings, the archivist, the boat's fate |
| **Count Night choice** | Open Air / Watchdog / Minister / Sail Away | Wren's choice after a win or The People's Signal (§13.4) |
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
**Layer 1: The Silent Tower** (endings 1–9). It follows Count Night; in the two Postponed endings (8 and 9) there is no count, and it happens on the night the count should have been. Wren meets the real Hale, who can only whisper:
| Choice | Result |
|---|---|
| **Broadcast the Whisper** | The nation hears the real Hale. The myth breaks; he is pitied rather than feared. Integrity unaffected; Hale's epilogue slide: a quiet old man on a pier |
| **Let Him Speak** | Wren gives Hale the microphone to say what he wants, in his own whisper. He apologises (Integrity High) or defends himself (otherwise). The most divisive choice |
| **Leave Him Silent** | Wren keeps his secret. The Anthem keeps the voice; in some endings the actor confesses years later |

**Layer 2: What the Lantern does next** (Count Night choice: the win endings 1–4, and The People's Signal whichever way the seats fall; if that one ends in a loss, *Minister* is not offered):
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
| **Tobias** | Tobias freed + loyalty ≥ +1 + one of: Wren Seized, the *Over the Horizon* ending, or Wren chose Sail Away |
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
- **Achievements** (Epic Games Store achievements via the EOS SDK; optional on an Epic-only release): one per headline ending, plus one for each boat fate.
- **Expected playthrough:** a first campaign sees 1 headline ending; most players who replay will see 3–4.

---

## 14. Difficulty

### 14.1 Presets
| Setting | **Story** | **Campaign** (default) | **Hardline** | **Ironman** |
|---|---|---|---|---|
| Patrol detection | −40% | normal | +20% | +20% |
| Fact Desk exposure (§6.4) | every chance halved | normal | claims never go cold by age; a survived claim can be reopened once | as Hardline |
| Poll accuracy | exact | ±5 | ±7 | ±7 |
| Custody length (§10.6) | max 1 day | 2–6 days | 3–7 days (one day longer at every stance) | 3–7 days |
| Gambits per campaign | 4–5, obvious clues | 6–9 | 8–10 | 8–10 |
| Election fraud (no Watchers) | off | 8% | 12% | 12% |
| Awareness growth | −30% | normal | +50% | +50% |
| Voice drain | −50% | normal | normal | normal |
| Fuel | +25% | normal | −25% | −25% |
| Saves | free | free | free | **one save**, autosave only |
| Captures | — | — | — | **a third capture ends the run** (The Seventh Silence ending) |

### 14.2 Custom settings
Each part can be set separately: detection, regime aggression, exposure risk, **countdown length (50–75 days;** how the calendar stretches is in §3.1**)**, gambit frequency (off / fewer / standard / more), fraud (off / 4% / 8% / 12%), Voice drain, fuel, poll accuracy, frequency hopping (manual / auto).

### 14.3 Dynamic help
- After 3 failures of the same set-piece, offer a hint from Amos.
- After 5, offer to lower that set-piece's difficulty only.
- Story mode shows clue highlights for gambits.

### 14.4 Balance targets
The balance bot plays whole campaigns. The † numbers in this document are tuned until all of these hold on **Campaign** difficulty:
| Target | Value |
|---|---|
| A careful player's win rate | 60–75%, with 11–14 seats |
| Different ways to play | Broadcast-led, organiser-led (War Room first) and quiet-and-slow each win at least 40%; no strategy wins 0% or 100% |
| Lying | A player who lies when behind wins about as often as an honest one, but finishes with Mixed or Low Integrity |
| The capital | A winning player is projected on 8–10 seats at the start of Act IV |
| Awareness | Averages 40–70 in active play; reaching Crackdown takes repeated loud play |
| Gambits | Still winnable after losing 15 days |
| Other presets | Hardline: about 20 points lower on each win rate. Story: close to 100% |

---

## 15. Accessibility
- Subtitles with speaker names; text size (never below 18 px at 1080p); dyslexia-friendly font.
- Colour-blind palettes. Lanterns also change shape (lit / ✔ / ✖), never colour alone.
- Hold-to-press alternatives; no forced quick-time events; frequency hopping can be automatic.
- **Relaxed timers:** one setting that stops every timed scene (the tea timer, duel clocks) while the player is choosing.
- Reduced motion; camera shake toggle; high-contrast UI.
- Full controller support and mouse-only menus; full rebinding of keyboard and gamepad (§18.3).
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
| Opinion lens (hold or toggle) | L | Click the right stick |
| Map and journal (two tabs of one screen) | M / J | View / Touchpad |
| Gadgets 1 / 2 / 3 | 1 / 2 / 3 | D-pad left / right / down |
| Look round the boat (free look, §18.3) | Hold right mouse and move | Right stick |
| Inspect a house | Hover the mouse | Aim with the right stick |
| Photograph evidence (on foot) | Right mouse | Left trigger |
| Drink tea with honey | H | Hold Y / △ |
| Pause | Esc | Start / Options |
Lie Low and Travel are chosen on the map at a safehouse (§3.2). Every action can be rebound, on keyboard and on gamepad (§18.3).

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
- Credits optionally include the player's Epic display name (opt-in, local only).

### 17.4 Art direction (summary)
- **Style: Clear-Line Noir with Returning Colour** (decided 2026-12-17): *"a clear-line comic album in which colour is a vote."* Ink outlines, flat colour and toon shading; film-noir nights; the world starts almost colourless and each home regains colour as its Support rises (afraid homes stay muted). Full rules: the [Art Bible](SIGNAL_STATE_ART_BIBLE.md). Reference images: [ArtRefs](ArtRefs/index.html).
- **Light and colour are the score:** every household with Support above +30 lights a lantern and is in full colour; by Count Night won islands are vivid and lost ones grey.
- **PC-only quality:** real-time day/night, many small lights (about 600 lanterns), volumetric searchlights, fog, rain, storms, buoyancy, Gerstner storm waves, photo mode.
- **Readability:** amber = Lantern; steel grey and red = regime; lantern shapes and icons back up every colour.
- **Wren and the boat change over time:** tired eyes and a borrowed coat after custody, gifts from islanders hanging in the cabin, scratches and patches that never reset.

### 17.5 Audio
- **Score:** about 90 minutes; 1940s radio jazz, swing and noir, with folk instruments per district. Adaptive layers: explore → suspicious → chase → on air.
- **Original vocal theme song** over the late title card.
- **Diegetic radio:** every radio in the world plays what is on air (Lantern Radio, Hale's address, other stations).
- **Voice:** about 20 voiced characters, about 12,000 lines; Wren has normal, hoarse and shaken takes. **Final voices are AI-designed voices** (one designed voice per character, no cloning of real people), disclosed wherever a store asks for it; see AUDIO_DIRECTION §5 and §12. Every scripted line is voiced; narration and text built at run time are not.
- **Hale's addresses** (about 30): Hale speaks at dawn after a night on which something changed, about every second day, not every day. There is an address when the regime arrested someone, closed a town, exposed a claim or began a gambit that night, and every Sunday. Each is built after the regime turn, so it can report the night. A few special addresses sit outside this rule (the one the Live Debate interrupts is in the afternoon).

---

## 18. UI and first-time experience

### 18.1 Screens
| Screen | Contents |
|---|---|
| **Title** | The archive desk (2008) and a tape machine; Continue, New Campaign, Load Reel, Settings (§18.3), Extras |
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
3. **Day 1:** first town on foot, first eavesdrop, first local issue, the player's own broadcast, house inspection ("why did they change?"), Heat and the first DF boat.
4. **Night 1:** War Room with 2 actions; the election board explained ("21 seats, we need 11").
5. **Day 2:** opinion lens and the morning list. **Day 3:** relay towers. **Day 5–9:** the Friendly Questioning (introduces custody and gambits). **Day 7:** first Sunday newspaper (polls). **The morning after the Tea Duel, Day 10 at the latest:** Lena joins. **Day 11:** the fog chase. (she asks for a Fact; Wren has had one since the Prologue). **Night of Day 12:** Refit I and the Jammer. **Day 14 (end of Act I):** Marr opens the Fact Desk; every claim aired so far is in its file, and checks begin that night (§6.4). Lies have worked for two weeks; now the player learns what they cost.
6. Every new system arrives with a story reason; none before it is needed.

### 18.3 Settings
One settings screen, opened from the **title screen** and from the **pause menu** (Esc / Start). It has seven tabs. Every change applies at once and is saved to `settings.json` beside the saves, never inside a campaign save. Each tab has **Restore defaults** for that tab only. Changing the display mode or resolution asks "Keep these settings?" and goes back after 15 seconds without an answer.

| Tab | Setting | Values (default in bold) |
|---|---|---|
| **Display** | Display mode | **Borderless full screen**, Exclusive full screen, Windowed |
| | Resolution | Every resolution the monitor reports (**native**) |
| | V-Sync | **On**, Off |
| | Frame-rate limit | 30, **60**, 120, 144, 240, Unlimited (used when V-Sync is off) |
| | Brightness | −1 to +1 stops (**0**) |
| **Graphics** | Preset | Low, Medium, **High**, Custom. Low is the Minimum-spec target and High the Recommended one (§19.4). Choosing a preset sets the rows below; changing a row shows "Custom". |
| | Render scale | 50–100 % (Low 80, Medium **100**, High **100**) |
| | Anti-aliasing | Off, FXAA, SMAA (Low FXAA, Medium and High **SMAA**) |
| | Shadows | Off, Short, Medium, **Full**: how far shadows are drawn, as a share of the preset's distance |
| | Post-processing | **On**, Off (bloom, grain, vignette, colour grade; ink outlines stay on) |
| **Camera** | Field of view | 40–80° (**50**) at sea; the same slider scales the on-foot camera |
| | Camera distance | 70–150 % (**100**) |
| | Look sensitivity: mouse / stick | 0.2–3.0 (**1.0**) each |
| | Invert look: vertical / horizontal | On, **Off** each |
| | Camera shake | **On**, Off |
| | Reduced motion | On, **Off** |
| **Controls** | Key bindings | Every action in §16, one **keyboard** and one **gamepad** binding each. A binding already in use is swapped with the action that had it. Reset all. |
| | Stick dead zone | 5–40 % (**15**) |
| | Toggle instead of hold | On, **Off** |
| **Audio** | Master, Music, Effects, Voice | 0–100 % (100, **80**, 100, 100) |
| **Accessibility** | Everything in §15 | Subtitles, speaker names, text size, dyslexia-friendly font, high-contrast UI, colour-blind palette, ink outline width, relaxed timers |
| **Game** | Pause when the window loses focus | **On**, Off |
| | Archive Mode: Plain (§17.3) | On, **Off** (added with the Archive, R3) |
| | Language | English (the row appears when a second language ships, §19.1) |

- **Free look at sea:** hold the right mouse button (or move the right stick) to look round the Lantern; the camera returns behind the boat when released. Look sensitivity and invert apply to it and to the on-foot camera.
- The game pauses and is silent while its window is not in focus, so there is no separate mute setting.
- Nothing in this screen changes the simulation: no setting alters Support, Heat, time or difficulty (difficulty is chosen per campaign, §14).

---

## 19. Technical design

### 19.1 Stack
| Area | Choice |
|---|---|
| Engine | Unity 6000.3, URP (Forward+) |
| Dialogue | Ink (inkle, MIT licence), with a custom presentation layer. Story files hold no tuning numbers: they read them from the config assets |
| UI | UI Toolkit |
| Camera | Cinemachine 3 |
| Input | Input System (already in the project): keyboard, mouse and gamepads |
| Navigation | AI Navigation (already in the project) for boats and townspeople |
| Data | ScriptableObjects for content; versioned JSON saves |
| Localization | Unity Localization |
| Platform | Epic Online Services (EOS) SDK: achievements and cloud saves, both optional for an Epic-only release |
| Tests | Unity Test Framework: simulation unit tests, save round-trips, a balance bot that plays all 60 days |

### 19.2 Systems
These are the responsibilities the finished game needs. The names are a guide; what exists today and what it is called is in `Docs/ai/ARCHITECTURE.md`.
| System | Responsibility |
|---|---|
| `CampaignClock` | Days, the countdown, day phase timing, curfew, Lie Low / Travel, dates relative to Election Day (Sundays, register close, Election Eve) |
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
| `PatrolAI` | NavMesh patrols; alert states, vision cones, hearing; DF boats that hear only |
| `BoatController` | Engine throttle levels and sail (wind), buoyancy, weather, tides |
| `BoatLoadout` | Refit stage, module levels, salvage items, gadget mounts, cosmetics, crew stations, Hull / Transmitter / Fuel condition, visible upgrade meshes |
| `ShipsLog` | Daily voyage log page (feeds the frame story) |
| `TideSystem`, `SoundStealth` | Tides and channels; sound events and masking |
| `OnFootController` | Third-person movement, crowds, social stealth |
| `QuestSystem`, `DialogueRunner` | Quests and story flags shared with the simulation |
| `EpisodeFramer`, `MetaTouches` | Episodes, recaps, title-screen variants, reel saves |
| `MicInputService` | Optional; loudness and silence on the device only |
| `SaveSystem` | Versioned JSON, autosave at dawn, Epic cloud saves (optional) |

### 19.3 From the jam prototype
- **Kept as ideas only:** how the boat handles (thrust, drift, speed-dependent turning), patrols on a NavMesh, pickups at sea (now salvage and supply caches).
- **Nothing else from the jam ships.** Its scenes, scripts and third-party art were removed from the project on 2026-12-22; the districts are new, and environment art is procedural (decision 2026-12-19).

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
| Shipwrecks / salvage items | 12 wrecks (9 with a salvage item, 3 story wrecks) |
| Boat cosmetics | 8 hull paints, 6 sail patterns, ~20 flags, 5 bow lanterns, 30 islander gifts |
| Constituencies / seats | 21 |
| Households | 640 (about 1,900 voters) |
| Towns on foot | 14 + the Lighthouse + the harbour lock-up (one interior, dressed 4 ways) + Prison Island |
| Influencers | 40 (21 lead influencers, one per constituency, and 19 others) |
| Companions | 6 |
| Chorus duels | 6 (including Marr) |
| Gambits | 20 |
| Main quests | 1 per act + set pieces |
| Side quests | 24 (6 per district) |
| Local issues | 21 (one per constituency) |
| Endings | 13 headline (4 early, 2 secret) + Seized overlay; 6 ending layers (Silent Tower, Count Night choice, 7 boat fates, 4 archivists, slides, final tape); ~30 epilogue slides from ~110 variants |
| Written words | about 140,000 |
| Voice lines | about 12,000 |
| Music | about 90 minutes + theme song |
| Hale's addresses | about 30 |
| Detail touches | 40+ (tired eyes after custody, gifts, children's games, lantern graffiti…) |

---

## 21. Production plan
The game is built by AI agents working with one person (the user), who plays, listens, looks and decides. There is no team to hire and no funding step. The limit on speed is the user's time at each gate, so every phase ends with **the user playing a build**; a run driven by a script never closes a phase.
The phase-by-phase plan, with work, deliverables and exit gates, is in **[PRODUCTION_ROADMAP.md](PRODUCTION_ROADMAP.md)**.

**Order of work: skeleton first.** Every system exists in grey-box across all 60 days before any act is made beautiful, so no act is built twice.

| Phase | What | Done when |
|---|---|---|
| **F, P0, P1** *(done)* | Foundation, the grey-box simulation, a first pass at Prologue + Act I | Closed on script-driven runs. Their open gates move into R0, R1 and R3 |
| **R0 Truth pass** | This document made consistent; the other documents brought in line; known bugs fixed; scene builders stop wiping hand edits; jam content removed | No open contradiction in the design documents; tests pass |
| **R1 Prove the loop** | Rebalance to §14.4; house inspection, the map lens and the morning list; real-time Heat, DF boats that hear, curfew sailing, Lie Low and Travel. Grey-box only | The user plays Days 1–7 by hand, can say why a seat moved, was tempted to lie, and wants to play Day 8. The bot meets the §14.4 targets that can be judged this early (no strategy at 0% or 100%, Awareness in range) |
| **R2 The whole campaign as a skeleton** | Every system in grey-box with stand-in text: gambits, skills, loyalty, custody scene, hull and transmitter, weather, tides, mines, towers, all gadgets, relays, registration, election board, Poll Watchers, Election Day, Count Night, all endings as text cards, difficulty, journal, reel saves. Three more districts as blockouts. **One** town on foot and **one** modelled character, to measure their cost | The bot and the user each play Day 0 to an ending; the bot reaches at least 10 of the 13 endings; a save made on any day loads; "why did you win or lose that seat?" can be answered from the screens alone. **Scope review:** the cost of towns on foot and characters is known |
| **R3 Vertical slice** | Prologue + Act I at final quality: the on-foot town or towns of Fisher's Reach (as confirmed at the R2 review), characters, final UI, comic panels, the 3D War Room table, voice, music, mix. This is the demo | The user signs off, with as many outside players as can be found (target 5). **A launch date is set here**, and marketing restarts |
| **R4 Acts II–IV** | Three milestones, one per district: final art, quests, influencers, duels, refits, script, voice. Content only, because the systems exist | Each act playable from start to end at slice quality; §14.4 still holds |
| **R5 Election Day, Count Night, endings, replay** | The final presentation of what R2 proved; the Archive Shelf, Chapter Select, New Campaign+ | **Alpha:** feature lock; the bot reaches every ending and a person reaches at least 4 |
| **R6 Alpha → Beta → release candidate** | Polish, translation, accessibility, performance, QA | A release candidate passes the store's checks |
| **R7 Launch and support** | Launch, fixes, the first free update | — |

**No launch date is published before the R3 gate.**

**Cut list.** The whole scope of this document is the goal (decision 2026-12-19). The list below is an emergency brake, used only if the R2 scope review shows a part costs far more than it is worth. From the top:
1. Microphone Mode
2. Tape-damage scenes, the ARG, the prequel audio drama
3. Towns on foot → smaller "dock scenes"
4. The Saltmarsh district → merge its story into Foundry Bay (3 seats move to Foundry)
5. Companions 6 → 4 (Tobias and Varro become story-only)
6. Gambits 20 → 12

**Never cut:** the election system, the opinion simulation, the Broadcast Composer, Voice, Integrity and the Fact Desk, the War Room, custody and interrogation, the Tea Duel, the Last Frequency, the lanterns, house inspection.

---

## 22. Business, release and marketing
- **Storefront:** **Epic Games Store** (decision 2026-12-19). Store kit: [store/EPIC_STORE_KIT.md](store/EPIC_STORE_KIT.md); dated plan: [P2_SCOPE_AND_SCHEDULE.md](P2_SCOPE_AND_SCHEDULE.md).
- **Price:** $29.99 (−10% at launch); Director's Edition $39.99 (soundtrack, *Lantern Tapes* prequel audio drama, digital art book); soundtrack $7.99 separately.
- **Demo:** the Prologue and all of Act I, ending on Day 14 with Marr opening the Fact Desk. About 3–4 hours.
- **Post-launch (free):** *Short Campaign* mode (a 20-day remix with random constituencies and a heavier gambit deck), photo mode additions, accessibility updates.
- **Marketing is paused until the R3 gate**, when the game looks like itself and a launch date is set. The beats are counted back from that date; if launch is less than 18 months after R3, the early beats are brought closer together, in the same order:
  | When | Beat |
  |---|---|
  | −18 months | Teaser: black screen, static, a lighthouse beam, a whisper: *"Is anyone listening?"* The Epic "Coming Soon" page goes live |
  | −15 months | ARG: a web page streaming in-world "Lantern Radio" broadcasts weekly |
  | −12 months | Reveal trailer |
  | −9 months | Festival submissions (check each event's rules and dates) |
  | −6 months | Free demo on the Epic store (Prologue + Act I) |
  | −3 months | Press and creator preview builds |
  | Launch | Launch trailer around the theme song and *"A voice outlives the speaker."* |
- **Never reveal** in marketing: Marr = LANTERN-1, Hale's lost voice, the archivist's identity.
- **Legal checklist** (see [Publishing Bible §6](GDD/00_Publishing_Bible.md)): remove unlicensed assets; AI voices and music are allowed (decision 2026-12-18); store art uses in-game shots only; disclose AI content wherever a store requires it (Epic does not, as of 2026-12-19).

---

## 23. Risks
| Risk | Mitigation |
|---|---|
| The election feels abstract ("numbers going up") | Lanterns, shutters, visible registration, voters ferried by Wren's own boat, Count Night as the emotional peak |
| The simulation is unreadable | House inspection with plain-language reasons; the morning list; the opinion lens; at every gate the user answers "why did you lose that seat?" from the screens alone |
| One way of playing always wins | The balance targets (§14.4) are part of every phase gate |
| Lying is pointless or free | The Fact Desk checks only a few claims (§6.4); the cost is Trust and the ending |
| The Composer feels like a spreadsheet | A physical radio desk, voiced output, effects seen in the world, 3–5 decisions per broadcast |
| Gambits feel unfair | Clues for every gambit; counterplay; Story mode highlights; the 15-day test |
| Political themes polarise | Fictional nation; propaganda criticised on every side (Calder can become the next Hale) |
| Scope: towns on foot and animated characters cost more than planned | One of each is built and measured in R2 before the rest; the cut list is the brake |
| Nobody but the user has played | Outside players are sought for the R3 gate; if none are found, that is written down as an open risk |
| Microphone and meta features worry players | Off by default; local processing only; one toggle disables all meta touches |

---

## 24. Playtesting
- **No telemetry at launch.** The game sends nothing. (A build for testers may write a local log file that the tester chooses to share.)
- **Every phase gate is a play session by the user**, plus the balance bot's report against §14.4.
- **Questions asked at every gate:** *Could you explain why you won or lost that seat? Was the lie tempting? Did the gambit feel fair? Did Count Night move you?*
- Outside players are added from R3.

---

## 25. Changes in version 2.0
Version 2.0 (2026-12-21) applies the [design audit](reports/DESIGN_AUDIT_AND_REPLAN.md). Each line is a decision; to overturn one, change the rule in its section and record it in `Docs/ai/DECISIONS.md`.

**Rules that were redesigned**
| # | Decision | Section |
|---|---|---|
| 1 | The Fact Desk checks a few claims a night with one roll each; claims go cold; a lie can be retracted, buried or investigated; exposure costs Trust | §6.3, §6.4 |
| 2 | The Fact Desk opens on the night of Day 14, with Act I's claims already in its file | §6.4, §18.2 |
| 3 | "Expose a claim" is the regime move *Press the Fact Desk* (extra checks), not a second system | §10.2 |
| 4 | The capital decides the election: unheld seats slip back, and the regime works on the weakest held seats in Act IV | §4.2, §5.3, §10.2 |
| 5 | Awareness rises with Heat and falls by a share of itself; Lie Low drops a whole stance | §3.2, §10.1 |
| 6 | Heat falls in real time, faster once Wren leaves; DF boats hear and never see; Lockdown is defined | §6.5, §7.3 |
| 7 | Curfew is played: real-time sailing from 21:00 to 24:00 | §3.2, §7.3 |
| 8 | A broadcast is seconds of real time; frequency hopping and the Recording Buoy are rewritten to fit | §6.1, §6.5, §7.7 |
| 9 | The Fearful tone has a job (shaking Iron Tide households, at the cost of turnout); Mood is changed by events; shutters cost Clarity and close the door | §5.3, §5.4, §6.1 |
| 10 | One Poll Watcher halves fraud; polls show an honest count with a "count at risk" stamp | §4.4, §4.7, §4.8 |
| 11 | Influencer arrests target the most valuable won influencer, with some randomness | §10.2 |
| 12 | Balance targets are written down | §14.4 |

**Conflicts that were settled**
| # | Decision | Section |
|---|---|---|
| 13 | Every calendar date is counted from Election Day; Snap Election and the custom countdown are defined | §3.1 |
| 14 | The clock: 50 real seconds per in-game hour; Election Day is slower; tide times are fixed | §3.2, §4.9, §7.2 |
| 15 | The six small islands are 60 named households | §4.3 |
| 16 | Local issues: one per constituency (21) | §5.2, §20 |
| 17 | Influencers: 40, of which 21 are lead influencers | §8.2, §20 |
| 18 | Starting tones are Hopeful, Angry and Solemn | §6.1, §11.1 |
| 19 | Skill level = perks owned in that skill; 20 points for 25 perks; two perks renamed (*Tight Band*, *Quiet Hands*) | §11.1 |
| 20 | AP: Wren 1, each companion 1 (2 at loyalty +2); specialists are needed for Smuggle, Rally and Investigate | §9.1 |
| 21 | Custody: length by stance; served in a harbour lock-up; the crew really is on autopilot | §10.6 |
| 22 | The Tea Duel is a fixed scene on Days 5–9; "prepared" answers, the Composure threshold and the confession cost are rules | §10.5, §10.7 |
| 23 | The Double is in every campaign, so every player meets the Echo | §10.4, §10.5 |
| 24 | Refit I is the night of Day 12 and brings the Jammer; the boat is renamed in the Prologue and lettered at Refit I | §7.1, §7.5, §7.7 |
| 25 | Only level 5 of a module needs a salvage item; Parts income has named sources | §7.6 |
| 26 | The demo is the Prologue and all of Act I (ends Day 14) | §22 |
| 27 | Hale holds the office of First Minister now; the election decides who holds it next | §4.1 |
| 28 | Endings: the Silent Tower in the Postponed endings, the Count Night choice in The People's Signal, and "Exiled" are defined; Varro's Log is four pages | §8.3, §13 |
| 29 | Wren after custody: tired eyes and a borrowed coat (no gendered description) | §10.6, §17.4 |
| 30 | Controls: one button per action on the gamepad; no "end day" key; Steam Deck line removed | §16 |

**Rules that were in the code but not written down** (now in this document, marked †): Awareness from broadcasts and capture; counter-broadcast and intimidation sizes; nightly income and starting stock; smuggling amounts; relay range; the influencer network size; rumour Support; evidence scaled by Clarity.

**Production and release**
| # | Decision | Section |
|---|---|---|
| 31 | The plan is R0–R7, skeleton first; every phase ends with the user playing | §21 |
| 32 | No launch date before the R3 gate; marketing paused until then | §21, §22 |
| 33 | One town on foot and one character are built and costed in R2 before the rest | §21, §23 |
| 34 | No telemetry at launch | §24 |
| 35 | English at launch is certain; other languages are decided at Alpha | §2 |
| 36 | Ink is the dialogue tool; story files hold no tuning numbers | §19.1 |
| 37 | Nothing from the jam ships | §19.3 |
