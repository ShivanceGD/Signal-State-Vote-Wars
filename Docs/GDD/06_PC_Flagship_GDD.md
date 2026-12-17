# SIGNAL STATE — PC Flagship GDD

> **The new direction (replaces documents 01–05).** A premium, PC-only **RPG / adventure / strategy** game built to compete for indie game of the year awards.
> Still in use: [Story Bible](../Story.md) (expanded here) and [Art Bible](00_Art_Bible.md) (raised to a PC-only quality bar in §9).
> Archived for reference: concepts 01–05 and the mobile and web parts of the [Publishing Bible](00_Publishing_Bible.md).

---

## 0. What wins indie game of the year (and how this design answers it)

Recent indie award winners rarely won by having *more* features. They won by doing a few things nobody else did, done exceptionally well:

| What award winners usually have | Our answer |
|---|---|
| **A hook you can explain in one sentence** | *"Your only weapon is your voice, and it's the best one you'll ever have. Every word you broadcast can win the election or doom it."* |
| **Theme that matches the mechanics** | The game is about truth and propaganda, so the core mechanic is *writing broadcasts*, and the game tracks your honesty |
| **A look you recognise from one screenshot** | A living 1940s propaganda poster: a miniature 3D archipelago where every won home lights a lantern |
| **Systems that produce players' own stories** | A simulated island population: rumours spread, fear spreads, influential islanders sway their neighbours, and the rival responds every night |
| **Writing that people quote** | Morally grey characters, real dilemmas, and endings that tell you exactly what your choices did to each island |
| **Polish and accessibility** | Rich player feedback, full controller support, Steam Deck Verified, extensive accessibility options |
| **Strict scope** | One archipelago, four districts, a 60-day countdown to the election, 15–25 hours. Depth over size |

**Pillars** (every feature must serve at least one, or it is cut):
1. **Your voice is your weapon.** No guns, no combat, ever. What you say, how you say it and who you say it to are the only tools, and the strongest ones in the game.
2. **Every lantern is earned.** Public opinion is simulated, not rolled on a die. Players can see and understand why a home changes its mind.
3. **Truth costs something.** Honesty is harder, lies are powerful, and both have consequences that last.
4. **The sea is alive.** Weather, patrols, curfews and mines make sailing a tense, beautiful adventure.

---

## 1. Overview

| | |
|---|---|
| **Title** | **Signal State** (subtitle at the Steam level: *A Pirate Radio RPG*). "Vote Wars" is dropped as too casual for this audience |
| **Genre** | Narrative RPG × naval stealth adventure × campaign strategy |
| **Platform** | **PC only:** Windows (Steam, GOG, itch.io); Steam Deck Verified; Linux through Proton; Mac optional later |
| **Engine** | Unity 6 (6000.3), URP, fully 3D |
| **Length** | Main story 15–20 h; completionist 25–30 h; replayable (choices, endings, Ironman) |
| **Price** | **$24.99** (−10% at launch); soundtrack $7.99; no in-game purchases, no ads |
| **Audience** | 16–40-year-old PC players who like story-driven RPGs, systemic strategy, cosy-but-tense adventure and political drama |
| **Expected rating** | PEGI 12 / ESRB T: themes of authoritarianism, imprisonment and mild peril; no gore (verify at submission) |
| **Languages at launch** | English (full voice acting for main characters); text in FR, DE, ES, PT-BR, RU, ZH-Hans, JA, KO, HI, TR |

### Elevator pitch
1948. The Halvern Isles hold their first free election in twenty years, but only one party may speak on the radio. You are **Wren**, a former navy radio operator with no gun, no army and no money: just a stolen transmitter bolted to a fishing boat, and **a voice**. That voice is your only weapon, and the best one anyone in the Isles has.

With **two months until the election**, you sail a living archipelago, dock in tense harbour towns, gather islanders' stories, and **write broadcasts** that change what thousands of people believe. Each night you plan the campaign from a hidden war room as the regime responds. The regime doesn't only patrol: it **plays dirty**, with staged interrogations, false arrests and days lost in a cell, all stealing the one thing you can't get back: **time**. Tell the truth and fight uphill, or lie and win faster, until someone checks.

---

## 2. Story and narrative

### 2.1 Foundation
Everything in [Story.md](../Story.md) is kept: the factions, Wren (they/them), Amos, Calder, Hale, Varro, Pell, Mags, Tobias, the Truth or Lie theme, and the lighthouse hub. This GDD **expands** it into a 60-day campaign (two months before the election) with four districts and more characters.

### 2.2 New and expanded characters
| Character | Role | Arc |
|---|---|---|
| **Lena Oduya** *(new)* | Former newspaper editor, now a crew member who collects evidence | She insists every broadcast be backed by evidence; she leaves the crew if your Integrity collapses |
| **Brother Anselm** *(new)* | Monk who runs the Saltmarsh monastery, a hiding place | Neutral; can be won as an influencer for the Saltmarsh, or turned into an informer |
| **Harbourmaster Quill** *(new)* | Hale's man in Foundry Bay; takes bribes from both sides | A recurring wild card; can sell you patrol schedules, or sell *you* out |
| **Dr. Ilse Marr** *(new)* | Hale's head of propaganda (the "Fact Desk") | Your rival writer: she answers your broadcasts every night and exposes your lies |
| Amos, Pell, Mags, Tobias, Varro | From Story.md | Each becomes a **companion** with a loyalty quest (§5.4) |
| Calder | Your candidate | Becomes more ruthless the closer she gets to power; the player can push back or enable her |
| Hale | The rival | His nightly radio addresses respond to your campaign by name ("the pirate who calls themself Lantern…") |

### 2.3 Structure: 60 days and 4 acts
The game opens **two months before the election**. A torn-off wall calendar in the Lighthouse counts down every dawn: *"59 days to the vote."*

| Act | Days | District focus | Main story beats |
|---|---|---|---|
| **Prologue** | Day 0 (T−60) | The Lighthouse | Tobias's arrest; Amos reveals the boat; first broadcast (tutorial) |
| **Act I: The First Lantern** | 1–14 | **Fisher's Reach** | Build the crew (Pell, Lena); first contact with Varro; **the first staged interrogation** (§3.7, the one scripted surprise); Hale dismisses the "pirate rumours" |
| **Act II: Iron and Smoke** | 15–30 | **Foundry Bay** | Mags and the strike; Quill's double game; Marr's Fact Desk starts countering; Tobias's location found |
| **Act III: The Quiet Marsh** *(new district)* | 31–45 | **The Saltmarsh** (farmers, monastery, minefields) | Supply lines cut; mines in the water; Anselm's choice; the prison break mission; Calder's request (Truth or Lie) |
| **Act IV: Election Night** | 46–60 | **Capital Harbour** | Varro's choice; Hale's state of emergency; final broadcast across the whole archipelago; the vote count |
| **Epilogue** | — | Every island | Results district by district, island by island; companion endings |

**Pacing 60 days in 15–20 hours:**
- **Active days** take about 10–15 real minutes (sail, dock, broadcast) plus a 2–4 minute War Room night.
- **Quiet days** can be fast-forwarded with *Lie Low* (Awareness −8, the crew still acts at night) or *Travel* (long crossings between districts take 1 day).
- Not every one of the 60 days is played in full. About 35–45 are played and the rest pass in a montage. The **regime's surprises** (§3.7) can steal days.

Days are **flexible inside each act**. Players choose where to spend time, and the act ends when its story mission is done or its last day arrives. Districts stay open after their act, so you can go back, but the regime keeps working there too.

### 2.4 Choices and consequences (key decisions)
| Decision | When | Effects |
|---|---|---|
| Recruit Pell honestly or by blackmail | Act I | Pell's loyalty, smuggling network quality |
| Back Mags's strike or ask her to call it off | Act II | Foundry Bay support vs fear; Mags's loyalty; a regime crackdown event |
| Pay Quill or expose him | Act II | Patrol schedules vs a public scandal (Integrity +, risk of a Quill betrayal) |
| Calder's fabricated scandal: **Truth or Lie** | Act III | Integrity, an exposure chain, Calder's arc, the main ending branch |
| Shelter refugees at the monastery or keep it secret | Act III | Anselm's loyalty, Saltmarsh support, a raid event |
| Varro: persuade, blackmail or ignore | Act IV | Whether she defects (testimony broadcast), stays neutral, or leads the final hunt |
| Final broadcast content | Day 60 (election eve) | Last swing in every district; shapes the epilogue |
| Accept Hale's amnesty offer (stop broadcasting for 5 days in exchange for Tobias's release) | Act II–III, if triggered (§3.7) | Lose 5 days and keep Tobias safe, or refuse and keep the clock |

### 2.5 Endings
Endings combine **4 variables**: election result (win, narrow win, loss), **Integrity** (high, mixed, low), **Varro** (defected, neutral, hunter) and **Calder** (restrained, unchecked).
- **5 headline endings:**
  - *The Lantern Shines*
  - *Hollow Victory*
  - *Static Again*
  - *The People's Signal* (a secret ending: you refuse to keep backing Calder and broadcast every party's record, letting the islands decide; requires high Integrity plus all companions loyal)
  - *Seized* (Wren captured on election night; the crew finishes the broadcast without you)
- **Epilogue slides:** about 24 slides chosen by state (each district, each key influencer, each companion), giving well over 100 combinations. Players should feel the ending is *theirs*.

### 2.6 Writing scope
| Content | Amount |
|---|---|
| Main quest dialogue | ~45,000 words |
| Companion quests and banter | ~30,000 words |
| Side quests (24) | ~25,000 words |
| Influencer NPCs (40) | ~20,000 words |
| Systemic barks, broadcasts, newspapers, radio replies | ~20,000 words |
| **Total** | **about 140,000 words.** This is a lot for an indie game: it needs a dedicated writer (§14) |

---

## 3. Core gameplay: the four layers

```
         ┌──────────────── DAY (real time) ────────────────┐      ┌──── NIGHT (turn-based) ────┐
SAIL ──► DOCK ──► TALK / INVESTIGATE ──► COMPOSE ──► BROADCAST ──► WAR ROOM ──► REGIME TURN ──► NEXT DAY
 ▲  stealth, weather,     harbour towns,        evidence &     heat,          volunteers,      Hale & Marr     polls every
 │  patrols, mines        dialogue, quests      message design  triangulation  relays, leaflets  respond         5 days
 └────────────────────────────────────────────────────────────────────────────────────────────────────────────┘
```

### 3.1 Layer A: Sailing (adventure and stealth)
- **Free sailing** across a hand-built archipelago of **4 districts** (about 2.5 × 2.5 km in total; each district is a streamed region).
- **The boat feel is kept and improved from the jam:** thrust, drift and steering that depends on speed. Additions:
  - **Throttle levels:** Drift, Slow (silent), Cruise, Full (loud)
  - **Engine noise radius** shown as a faint ring (Seamanship skill makes it smaller)
  - **Weather:** calm, fog (vision −50% for everyone), rain (noise −30%), storm (heavy drift, radio interference, very dangerous)
  - **Day and night cycle:** each active in-game day runs **about 10–15 real minutes** of the day phase; time passes while sailing, so the clock is a resource
- **Threats:**
  | Threat | Behaviour |
  |---|---|
  | Coast Guard cutter | Patrol / Suspicious / Chase / Lost states, searchlight vision cone 60°, 18 m (24 m at night with the light on) |
  | **Direction-finding (DF) boat** *(new)* | Doesn't see you. It **hears your broadcasts** and moves toward your triangulated position (§3.4) |
  | Harbour searchlight towers | Fixed sweeping cones; can be sabotaged at night (War Room task) |
  | **Sea mines** (Saltmarsh, a leftover from the war) | Visible only up close or with a chart; touching one damages the hull; Pell can chart safe channels |
  | Curfew sirens | During curfew hours, any boat on the water is Suspicious on sight |
- **Getting caught is not game over:**
  - Wren is taken into **custody for 2–6 days** (more at higher Awareness) and the boat is impounded. Custody is a playable section of its own (§3.7.2), not a loading screen.
  - The crew can spend War Room actions to shorten it (by bribe, a legal appeal or a jailbreak).
  - Each capture raises the regime's **Awareness** (§3.6).
  - **Ironman mode:** a third capture ends the run.
- **Boat upgrades** (salvage, workshop): Engine, Hull (mine and storm resistance), Fuel, Transmitter (range), Antenna (signal clarity reduces DF triangulation), Silent Gear (quieter at Slow), Cargo (leaflets and supplies).

### 3.2 Layer B: Docking and harbour towns (adventure RPG on foot)
- You dock in **14 harbour towns and villages** (3–4 per district + the Lighthouse). Each is a **small, dense, handcrafted 3D area** (about 80 × 80 m) explored on foot as Wren in third person.
- On foot you **talk, overhear, investigate, recruit and deliver.** There is no combat.
  - **Social stealth:** in Iron Tide-controlled towns, soldiers check papers. Stay out of their view, blend in with crowds, or use a disguise (Streetwise).
  - **Eavesdropping:** stand near conversations to learn **Rumours** and **Facts** (§3.3).
  - **Evidence gathering:** photograph documents, record testimony (Lena), find letters.
- **Influencer NPCs** (40 named characters, about 10 per district: priest, schoolteacher, union boss, café owner, retired admiral, etc.) each hold sway over a **social network** of households (§4).

### 3.3 Layer C: The Broadcast Composer (the signature mechanic)
Each broadcast is **written by the player** from cards gathered through play. It works like composing a short radio programme.

| Slot | Options | Source |
|---|---|---|
| **Issue** | Peace, Jobs, Tradition, Reform, plus **local issues** you discover (e.g. "The Reach's confiscated nets", "Foundry unpaid wages", "Marsh land seizures") | Local issues are found by talking and eavesdropping |
| **Tone** | Hopeful · Angry · Fearful · Humorous · Solemn | Unlocked through Rhetoric |
| **Evidence** (0–2 slots) | **Facts** (true, checkable), **Testimonies** (true, personal), **Rumours** (unverified), **Fabrications** (false) | Investigation, quests, Lena; Fabrications from Calder or Marr's leaked drafts |
| **Voice** | Wren, Calder, or **a local voice** (a recorded influencer: their own island trusts them most) | Recruiting influencers |
| **Length** | Short (30 s): low heat, low reach · Standard · Long (3 min): high impact, high heat | Choice |

**What a broadcast does to each household that hears it:**
```
ΔSupport = BaseImpact(Length)
         × IssueFit(household values, issue)        // 0.2 … 1.5
         × ToneFit(household mood, tone)             // 0.5 … 1.3
         × VoiceTrust(household, voice)              // 0.6 … 1.6
         × Clarity(signal strength at the house)     // 0 … 1
         + EvidenceBonus(Σ evidence power)           // Fact +8, Testimony +6, Rumour +10, Fabrication +16
ΔFear    = Tone == Fearful ? +6 : (Tone == Hopeful ? −4 : 0)   // fear lowers turnout
ΔInterest= +5 per broadcast heard (capped); interest raises how much later broadcasts matter
```

**Integrity and exposure** (the Truth theme turned into a system):
- **Integrity** starts at 70 out of 100. Facts and Testimonies keep it level; **Rumours −3**; **Fabrications −10**.
- Each night, Marr's **Fact Desk** checks the claims you broadcast. Chance to expose a Fabrication: **20% + 5% per day since it aired + 15% if Lena isn't on the crew**. Rumours are exposed at half that rate.
- **Exposure backlash:** that broadcast's support gain **reverses at 150%** in the districts that heard it, Integrity −10, and Hale broadcasts a mocking rebuttal.
- Low Integrity also makes influencers refuse to lend their voice, and Lena eventually leaves the crew.
- **Telling the truth is slower but compounds:** households that heard only true claims get **+1 Trust per broadcast**, which multiplies future VoiceTrust.

**UI:** a 1940s radio desk with typewritten cards. Before you air, a **preview map** shows the expected effect per district, with a ± range drawn as a fuzzy band. The simulation stays readable but not perfectly predictable.

### 3.4 Layer D: Signal and heat (stealth meets radio)
- Broadcasting lets the regime locate your boat. Each broadcast adds **Triangulation Heat** to the area: **Short 10, Standard 25, Long 45**.
- **Heat ≥ 40:** a DF boat heads to your area. **Heat ≥ 70:** two DF boats + a cutter; searchlights swing toward you. **Heat ≥ 100:** a lockdown of the area for the rest of the day.
- Heat falls by **2 per minute**, and faster when you move away.
- **Ways to reduce it:**
  - **Relay towers** (built at night) split the signal, so heat is shared across towers.
  - **Frequency hopping:** a short tuning mini-game during long broadcasts (match a drifting signal) cuts heat by up to 30%.
  - **The Antenna upgrade.**
  - **Storms:** they hide your signal but make sailing dangerous.

### 3.5 Layer E: The War Room (night strategy)
At the end of each day you return to the **Lighthouse** (or a safehouse) for the night phase, a **turn-based strategy board** on a 3D table map.

- **Action Points:** each crew member gives **1–2 actions** per night (Volunteers give more as they grow).
  | Action | Cost | Effect |
  |---|---|---|
  | Print leaflets | 1 AP + 20 Paper | Next day, +Support in 1 town (no heat), but raises Awareness |
  | Build relay tower | 2 AP + 50 Parts | Extends broadcast reach, splits heat; the regime can find and destroy it |
  | Scout patrols | 1 AP | Reveals a district's patrol routes and searchlight timings for tomorrow |
  | Smuggle supplies | 1 AP (Pell) | +Fuel / Paper / Parts |
  | Protect an influencer | 1 AP | Stops tonight's arrest attempt on them |
  | Organise a rally | 2 AP (Mags) | Big Support boost in a town, plus a high regime response |
  | Investigate | 1 AP (Lena) | Turns a Rumour into a Fact or reveals it as false |
  | Free a prisoner / Wren | 2 AP + bribe or plan | Rescue a detained crew member or influencer |
  | Sabotage | 2 AP | Disable a searchlight tower or DF station for 2 days |
- **Regime turn** (Hale's AI) answers with 2–4 of these moves, weighted by the opinion map and Awareness:
  - arrest an influencer
  - curfew a town
  - raid a relay tower
  - broadcast a counter-message
  - bribe a town with food rations (a temporary Support swing)
  - add patrols
  - expose a lie (Fact Desk)
  - state of emergency (Act IV)
- **Polls:** a newspaper every 7 days (each Sunday) shows the estimated vote per district, with a ±5% error so the result isn't perfectly certain.

### 3.6 Regime Awareness (the global difficulty curve)
A value from 0 to 100 that rises with captures, rallies, leaflets and high-heat broadcasts, and falls slowly over quiet days.
| Awareness | Regime stance |
|---|---|
| 0–24 | Dismissive: few patrols, no DF boats |
| 25–49 | Concerned: DF boats deployed, influencer arrests begin |
| 50–74 | Hunting: curfews, checkpoints in towns, more Fact Desk checks |
| 75–100 | Crackdown: state-of-emergency events, mines laid, rallies broken up |
Being too loud too early is a strategic mistake. Pacing the campaign is part of the game.

### 3.7 The Regime's Gambits: hidden surprises that steal time
> **Spoiler-sensitive section.** These are **never shown** in tutorials, the journal or the store page. Players discover them the hard way, which is what makes them talk about the game afterwards.

With 60 days on the clock, **time is the real resource**, and the regime's best weapon is taking it from you. Hale and Marr don't only patrol; they set **traps, stage arrests and fake things**.

#### 3.7.1 How gambits work
- There is a **hidden deck of 18 gambits**. Each one has trigger conditions (act, Awareness, poll lead, your recent actions, which companions you have).
- Each playthrough draws **6–9** of them, so **no two campaigns go the same way**, and a second playthrough can still surprise.
- **Pacing rules:**
  - At most **one gambit every 4 days**; never two in a row on the same district.
  - Only **one is scripted:** the Act I staged interrogation, which teaches the player that the regime plays dirty and that custody exists.
- **Every gambit is fair:** each leaves **1–2 clues** beforehand for attentive players to notice:
  - an overheard line in a café
  - a newspaper headline
  - a companion's uneasy remark
  - a patrol that suddenly changes its route
  - Spotting the clue and reacting in time (Streetwise, Lena's investigation, scouting) lets you **avoid or soften** the gambit.
- **Time budget:** on Campaign difficulty, gambits steal about **6–12 days** of the 60 on average. The balance bot checks that the game can still be won after losing 15 days.

#### 3.7.2 Custody (the playable cell)
Being taken into custody, from a capture or a gambit, starts a **playable jail section** instead of a black screen:
- **Length:** 2–6 days (Awareness, charges and difficulty). Each day in custody is about **3–5 minutes** of play.
- **Inside you can:**
  - **talk to cellmates.** Prisoners are often influencers the regime arrested, so jail is a hidden **recruiting ground**: a won cellmate gives a big influence boost once released.
  - **smuggle a note out** with a guard you've persuaded, so the crew gets an extra War Room action.
  - **listen to the prison radio,** where Hale's address shows what the regime is planning (the next gambit's clue).
  - **plan an escape** (Streetwise + crew help). It ends custody early, but Awareness +15 and you're wanted for 3 days.
  - **wait it out,** which keeps your Integrity clean and gives a "Prisoner of Conscience" story beat (+trust in towns that heard about it).
- **Outside, the clock keeps running:**
  - The crew runs the War Room on **autopilot at 60% efficiency**, or the player can give them short orders through smuggled notes.
  - Districts lose 1 support per night without broadcasts.
  - Each night in custody counts against the 60 days.

#### 3.7.3 Interrogations (dialogue duels)
A tense, fully voiced **dialogue duel** across a table, with no combat and no QTEs. **Your voice is your weapon here too.**
- The interrogator has a **Pressure** meter; you have **Composure**.
- Your answers can be **truthful, evasive, defiant or a lie**. Each choice is checked against what the interrogator *actually* knows, revealed in pieces through Streetwise.
- **Danger:** let slip a safehouse, a companion's name or a relay location, and the regime acts on it that night.
- **Reward:** turn the conversation around and you **learn the regime's plans**, or recruit the interrogator. Some interrogators are tired conscripts.

#### 3.7.4 The gambit deck
| # | Gambit | Trigger (hidden) | What happens | Time cost | Clue | Counterplay |
|---|---|---|---|---|---|---|
| 1 | **The Friendly Questioning** *(scripted, Act I)* | Day 5–9, first docking at a guarded port | A "routine papers check" turns into an interrogation over tea in a back room. The friendly officer is fishing for information. Wren is released the next morning | 1 day | Guards checking only one dock that day | A good duel gets you the officer's name: they become an informant later |
| 2 | **The Fake Interrogation** | Awareness ≥ 30 | A second interrogation that's staged *in front of* another prisoner, who is a regime plant meant to win your trust. Trust the plant and they later leak your plans | 1 day + a later leak | The cellmate knows things they shouldn't | Lena checks the cellmate's story; Streetwise 3 sees the act |
| 3 | **False Arrest** | Poll lead > 5% in a district | Wren is arrested on made-up smuggling charges at a checkpoint | 2–6 days custody | A newspaper calls the pirate a smuggler the day before | Keep the boat's cargo clean; Pell spots the setup; a Calder lawyer cuts custody to 2 days |
| 4 | **Planted Evidence** | Docked at an Iron Tide port overnight | Contraband is hidden on your boat. If it isn't found and dumped before the next checkpoint: custody | 0, or 3–5 days | Footprints on deck, a loose panel | Search the boat (on foot); Amos's routine check |
| 5 | **The Tail** | After any release from custody | You're released "for lack of evidence", but a shadow boat follows you to your safehouse | 0, or a raid that night (lose a relay + 1 day of repairs) | A boat with no lights at the harbour mouth | Shake it in fog or through the reeds; Lie Low a day |
| 6 | **The Double** | Integrity ≥ 60 and rising support | A fake "Lantern Radio" airs hateful messages in your voice style. Support falls until you expose it | −support each day it runs | Islanders quoting things you never said | Track the fake transmitter (DF in reverse) and expose it: big Integrity win |
| 7 | **Snap Election** | Lantern leads nationally on Day 35–45 | Hale moves the election **7 days earlier** | −7 days on the countdown | Calder's parliamentary contact goes quiet | Side quest *The Court of the Isles*: get the move blocked (needs evidence + influencers) |
| 8 | **Curfew Week** | Awareness ≥ 60 | 3 days of total curfew: anyone moving in daylight is Suspicious | Daytime lost for 3 days (night sailing only) | Posters going up at docks | Silent Gear, night broadcasts, leaflet drops |
| 9 | **The Quarantine** | You win a district too fast | A fake "fever outbreak" closes an island for 4 days | That island is unreachable for 4 days | A doctor in a café says "what fever?" | Lena exposes the fake quarantine and it backfires on the regime |
| 10 | **Mole in the Crew** | Night 20+, a new volunteer was recruited | War Room plans leak: the regime counters your actions before you make them | Actions wasted until it's found | Raids land exactly where you planned | An investigation chain; confront the mole (or feed them false plans) |
| 11 | **Influencer Turned** | A won influencer's family is under threat | Your best ally denounces you on state radio | −support in their network | Their shutters stay closed; they avoid you | Protect them in the War Room beforehand; a rescue mission for their family |
| 12 | **Radio Blackout** | 3+ Long broadcasts in a week | Your frequency is jammed for 2 days | 2 days with no broadcasts | Static creeping into your own broadcasts | Engineering 3 switches frequency; leaflets and rallies in the meantime |
| 13 | **Show Trial** | A companion is captured | The companion's trial is broadcast live: they're pressured to denounce you | 3 days to respond | — (comes after a capture) | Rescue mission (high risk) **or** a counter-broadcast with Facts that turns the trial into a scandal |
| 14 | **The Amnesty Offer** | Tobias is still imprisoned, Act II–III | Hale offers to release Tobias if Lantern Radio goes silent for 5 days. A real moral choice: it might also be a trick | 5 days (if accepted) | — (open offer) | Accept, refuse, or fake the silence through relays (very risky if caught) |
| 15 | **Sting Operation** | Seeking a better transmitter | A "resistance contact" offers a powerful transmitter. It's a trap at the meeting point | 2–6 days custody, or 0 | The contact knows your call sign but not Amos | Send Pell to scout first; Varro (if she has defected) warns you |
| 16 | **Storm of the Century** | Weather (random, Act II–IV) | Sea crossings are impossible for 2 days | 2 days | Barometer falling, gulls inland | Use the time: on-foot quests in the town you're in. The storm also hides you from patrols |
| 17 | **Postponement** | The regime is losing badly on Day 52+ | Hale tries to postpone the election "for national security" | Act IV becomes a race to stop it | Troops gathering at the parliament | A final set-piece: broadcast the order before it's signed (all influencers needed) |
| 18 | **The Missing Day** *(rare)* | Ironman or Hardline, late game | Wren wakes up in a cell with no memory of the last day (Varro's men drugged the tea). What did you say? | 1 day + unknown leaks | A strange taste in the tea | Afterwards, you must find out which secret was leaked (investigation) |

#### 3.7.5 Why this matters for the game's identity
- **Players will share these stories:** "They threw me in a cell for four days right before the polls." This supports pillar 2 (*every lantern is earned*) and gives streamers memorable clips.
- **The theme stays honest:** the regime is a real opponent that cheats, which makes the player's own Truth-or-Lie choices feel heavier.
- **Replay value:** a different draw of gambits every campaign, plus the rare ones, gives people reasons to talk about and replay the game.

---

## 4. The opinion simulation (the systemic heart)

### 4.1 Households
- About **640 households** across 4 districts (Reach 120, Foundry 180, Saltmarsh 100, Capital 240). Each is a lit or unlit **home in the 3D world**. Apartment blocks contain several households.
- Each household has:
  | Field | Range | Meaning |
  |---|---|---|
  | `support` | −100…+100 | Iron Tide ↔ Lantern |
  | `fear` | 0…100 | Above 60, the household may not vote at all |
  | `interest` | 0…100 | How much broadcasts move them |
  | `trust` | 0…100 | Trust in Lantern Radio |
  | `values` | weights for Peace / Jobs / Tradition / Reform + local issues | Built from the voter type with noise |
  | `mood` | Hopeful / Angry / Afraid / Proud | Shapes ToneFit |
  | `links[]` | 3–8 neighbouring, workplace or family links | Used for spreading rumours and influence |
  | `influencer` | id or null | Who they listen to |

### 4.2 Nightly spread
- **Word of mouth:** each household moves **10% toward the average support of its links**, weighted by trust.
- **Influencers:** a won influencer gives **+15** to their network once, then +2 per night. An arrested one gives **fear +10** to their network.
- **Rumours** (true or false) spread along links for **3 nights**, and can be exposed partway through.
- **Rations / bribes** (regime): +10 support toward the Iron Tide, fading after 3 nights.

### 4.3 Seeing the simulation in the world
- **Lanterns:** the porch lantern of any household with support > 30 is lit. Brightness follows support, so the archipelago visibly glows as you win.
- **Shutters:** households with fear > 60 close their shutters, and you hear fewer radios through the windows.
- **Opinion lens:** a toggle on the map shows each district's support, fear and links as a heat map, like an old printed chart.
- **Every home can be inspected:** hover a house to read its family name, values, last broadcast heard and what changed their mind ("Heard about the unpaid wages from neighbour Rosa").

### 4.4 Election day
- **Turnout:** fear > 60 means a 35% chance to vote; otherwise 85%, plus a bonus for interest.
- **Choice:** the household votes for whichever side its support leans to, with noise of ±10.
- **Win condition:** more than 50% of votes cast nationwide (a *narrow win* is 50–55%). District results feed the epilogue.

---

## 5. RPG progression

### 5.1 Wren's skills (XP from quests, broadcasts and discoveries)
| Skill | Raises | Example perks (5 tiers) |
|---|---|---|
| **Rhetoric** | Broadcast impact, tones, length options | *Plain Speech* (Facts +25%), *Stirring Close* (Long broadcasts +interest), *Disarm Fear* (Hopeful tone −fear ×2) |
| **Engineering** | Relays, boat upgrades, frequency hopping | *Field Splice* (relays cost −30%), *Clean Carrier* (heat −20%) |
| **Seamanship** | Handling, quiet sailing, weather | *Ghost Throttle* (Slow is silent), *Storm Runner* |
| **Streetwise** | Dialogue options, disguises, informants, bribes | *Forged Papers*, *Read the Room* (see NPC values in dialogue) |
| **Organisation** | War Room actions, volunteers, rallies | *Night Shift* (+1 AP), *Phone Tree* (leaflets +1 town) |
- **Level cap 20**, with 1 perk per level. You can't max everything, so each playthrough builds a different Wren.

### 5.2 Dialogue checks
- Checks are **open and deterministic**: requirements are shown (e.g. *[Streetwise 3]*, *[Evidence: Quill's ledger]*, *[Mags loyal]*). There are no hidden dice.
- Knowledge works as currency: **Facts and Rumours** unlock dialogue options.

### 5.3 Resources
| Resource | Source | Used for |
|---|---|---|
| **Fuel** | Ports, Pell, smuggling | Sailing |
| **Paper** | Printers, smuggling | Leaflets |
| **Parts** | Salvage (wrecks, side quests), Amos | Boat upgrades, relays |
| **Funds** | Donations (from towns you've won), Calder | Bribes, repairs, bail |
| **Volunteers** | Grow with support in towns you've won | War Room AP, rallies |

### 5.4 Companions (crew)
| Companion | Boat ability | War Room role | Loyalty quest |
|---|---|---|---|
| **Amos** | Repairs during storms | Engineering ×1.5 | *The Last Transmitter:* recover his wartime transmitter from a sunken ship |
| **Pell** | Charts mines, finds salvage | Smuggling | *Family Business:* his father works for Quill; choose sides |
| **Lena** | Records testimony | Investigation, lowers exposure risk | *Front Page:* reprint the newspaper Hale shut down |
| **Mags** | Rallies dock workers | Rallies, volunteers | *The Strike* (Act II): win without bloodshed |
| **Tobias** (after the rescue) | Young voice: big Reform bonus | Recruits the young | *Second Voice:* he wants to broadcast himself; do you let him take the risk? |
| **Varro** (if she defects) | Knows every patrol route | Sabotage | *Testimony:* her broadcast on election eve |
- **Loyalty** goes from −3 to +3 based on choices that matter to each companion. At −3 the companion leaves (or betrays you, in Pell's and Varro's cases).

---

## 6. World and level design

| District | Size | Towns | Households | Landmarks | Signature threat |
|---|---|---|---|---|---|
| **Fisher's Reach** (from the `Level 1` layout) | 600 × 600 m | 3 villages + the Lighthouse | 120 | Lighthouse, net-drying fields, a sunken wartime hulk | Light patrols, fog banks |
| **Foundry Bay** (from `Level 2`) | 700 × 700 m | 4 (shipyard town, tenements, company village, Quill's harbour) | 180 | Shipyard cranes, rail ferry, union hall | DF boats, checkpoints, oil slicks |
| **The Saltmarsh** *(new)* | 700 × 600 m | 3 (monastery, farm hamlets, reed-cutters' stilt village) | 100 | Monastery bell tower, tidal reeds, an old seaplane base | **Minefields**, shallow water, low bridges |
| **Capital Harbour** (from `Level 3`) | 800 × 800 m | 4 (old town, embassy row, naval base, prison island) | 240 | Parliament dome, naval base, prison pier | Searchlight towers, curfews, Varro |

- **Streaming:** each district is an additive scene with Addressables-loaded cells; open water in between is a light "sea" scene with weather. On PC the whole district stays loaded.
- **Side content:** 24 side quests (6 per district), 12 shipwrecks to salvage, 30 letters/documents, 8 radio "ghost signals" (an optional mystery chain about a wartime broadcaster: Amos's past).
- **Set-piece missions:**
  - *First Contact* (Varro chase)
  - *The Strike* (protect the dock rally)
  - *The Minefield Run*
  - *Prison Break* (on foot + boat)
  - *Hale's Speech* (hijack the state radio for 60 seconds)
  - *Election Night* (finale)

---

## 7. Controls (PC)
| Action | Keyboard / mouse | Gamepad |
|---|---|---|
| Sail | W/S throttle levels, A/D steer | Left stick; triggers for throttle |
| Walk (on foot) | WASD + mouse camera | Left / right sticks |
| Interact / talk | E | A / ✕ |
| Throttle level up / down | R / F | Bumpers |
| Broadcast Composer | B (only when the transmitter is ready) | Y / △ |
| Map / opinion lens | M / Tab | View / Touchpad |
| Gadgets (decoy buoy, flare, jammer) | 1–3 | D-pad |
| Photograph evidence | Right mouse | Left trigger |
| Pause / journal | Esc / J | Start / Select |
- Full rebinding; mouse-only menu navigation; button prompts switch automatically between Xbox, PlayStation and Deck glyphs.
- **Steam Deck:** all text ≥ 9 px at 1280×800, preset 30 and 40 fps modes, sleep and resume supported.

---

## 8. Difficulty and accessibility
| Mode | Differences |
|---|---|
| **Story** | Detection −40%, Fact Desk exposure −50%, polls exact, custody at most 1 day, gambits always leave an obvious clue |
| **Campaign** (default) | As designed |
| **Hardline** | Faster awareness growth, a Fact Desk that never forgets, tighter fuel |
| **Ironman** | Single save; a third capture ends the run; earns a different epilogue line |

Each part can also be set separately: detection, regime aggression, exposure risk, time pressure (the countdown can be 50–75 days), gambit frequency (off / fewer / standard / more).

**Accessibility:**
- subtitles with speaker names
- text size and dyslexia-friendly font
- colour-blind palettes (lanterns also change shape: lit / ✔ / ✖)
- hold-to-press alternatives
- no forced QTEs (the frequency-hopping mini-game can be switched to auto)
- reduced motion
- camera shake toggle
- full controller and mouse-only support
- high-contrast UI mode
- narration of menus (screen reader through the OS where possible)

---

## 9. Visual direction: the PC-only bar
The [Art Bible](00_Art_Bible.md) applies, **raised** because there is no mobile or web limit anymore:

| Area | PC flagship target |
|---|---|
| Lighting | Real-time day and night cycle; URP forward+ with **many small lights** (a lantern on every won house, about 600); light probes for the towns |
| Water | Planar reflections, moving shoreline foam, buoyancy for boats and floating objects, storm waves (Gerstner) |
| Atmosphere | **Volumetric searchlights** and lighthouse beam, fog banks, rain, lightning, heat haze over the Foundry |
| Towns | Handcrafted dioramas with walkable streets, interiors you can see through windows (radios glowing), crowds of 20–40 NPCs |
| Characters | Stylised 3D characters (head about 1/6 of body height, poster-like faces); 40 named NPCs + crowd variants; facial animation for dialogue close-ups |
| Opinion lens | A full-screen "printed chart" post effect: the world turns to sepia paper and support shows as halftone ink |
| Story panels | Painted comic panels for chapter transitions (about 60 panels) |
| Photo mode | Required for streamers and screenshots: poster frame filters, captions in the propaganda typeface |
| Performance target | 60 fps at 1080p on a GTX 1060 / RX 580-class GPU (Medium); 1440p60 on an RTX 3060 (High); Steam Deck 30–40 fps (Low/Deck preset) |

**Key art moments to design for screenshots:**
1. The whole archipelago glowing with lanterns on election night
2. A searchlight beam crossing fog as the boat hides in its shadow
3. Wren at the radio desk composing a broadcast, typewriter cards spread out
4. A crowded union hall rally in Foundry Bay
5. A minefield run in the misty Saltmarsh

---

## 10. Audio
- **Score:** about 90 minutes of original music. 1940s radio jazz, swing and noir, plus folk instruments for each district:
  - accordion and fiddle in the Reach
  - brass and anvil percussion in the Foundry
  - choir and hurdy-gurdy in the Saltmarsh
  - saxophone noir in the Capital
- **Adaptive layers:** explore → suspicious → chase → broadcast-on-air.
- **Diegetic radio:** every radio in the world plays **live** what is on air: your broadcast, Hale's rebuttal or state music. Walking through a town, you hear opinion through the windows.
- **Voice acting:** about 20 voiced characters; main-story and companion lines fully voiced (about 12,000 lines). Use **human actors** for main characters (award juries, critics and players notice); AI voices only for placeholders during development.
- **Hale's nightly radio address** is a real story device (about 30 addresses that react to what you did).
- **Sound design:** hull creak, rope, rain on tarp, Morse beeps, valve-radio warm-up hum, typewriter, printing press, crowd murmur that changes with mood.

---

## 11. UI / UX
```
Title (living Lighthouse diorama)
 ├─ New Campaign → difficulty → Prologue
 ├─ Continue / Load (manual + autosave + quicksave)
 └─ Settings · Extras (photo gallery, soundtrack, endings, credits)

In game: HUD (minimal) · Map / Opinion lens · Journal (quests, facts, rumours, people) · Crew · Boat workshop
         Broadcast Composer · Dialogue · War Room (night) · Newspaper (polls) · Photo mode
```
| Screen | Notes |
|---|---|
| HUD | Clock and day counter, heat meter (radio needle), throttle, fuel, compass; everything else appears only in context |
| Broadcast Composer | Radio desk with card slots, a preview of impact per district, Integrity and heat preview, "ON AIR" lever |
| War Room | 3D table map with crew figurines; drag figurines onto tasks; the regime's turn plays as telegrams and stamps |
| Journal | Typewritten pages: quests, Facts (stamped VERIFIED), Rumours (unverified), people (influencer cards with portraits) |
| Newspaper | Every Sunday (7 days): poll per district, headlines that react to events (including your exposed lies) |
| Dialogue | Cinematic close-up camera, portrait expressions, checks shown with their requirements |

**First-time experience:**
1. Prologue (20 min): sail out of the lighthouse cave, first patrol dodge, first broadcast with ready-made cards.
2. Day 1: first harbour town, eavesdrop and learn the first local issue, compose your own broadcast.
3. Night 1: the War Room, with only 2 actions.
4. Systems unlock day by day (relays on day 3, the Fact Desk on day 5, the opinion lens on day 2); a new system never arrives without a story reason.

---

## 12. Technical design

### 12.1 Stack
| Area | Choice |
|---|---|
| Engine | Unity 6000.3 LTS line, URP (Forward+) |
| Dialogue | **Ink** (inkle, MIT licence) or **Yarn Spinner** (MIT), with a custom presentation layer |
| Camera | Cinemachine 3 |
| Input | Input System (already installed) + Steam Input |
| Navigation | AI Navigation (already installed) for boats and on-foot NPCs |
| Data | ScriptableObjects + JSON for the simulation state |
| Localization | Unity Localization |
| Platform | Steamworks.NET (achievements, cloud saves, rich presence), GOG Galaxy SDK optional |
| Tests | Unity Test Framework: simulation unit tests, save round-trip tests, a balance bot that plays all 60 days with a scripted strategy, including runs that lose 15 days to gambits |

### 12.2 Key systems
| System | Notes |
|---|---|
| `OpinionSim` | Pure C#, deterministic and seeded; ticks at night; ~640 households and ~3,000 links (cheap); separated from visuals for testing |
| `BroadcastComposer` | Card data → effect preview → apply to households in range (signal falloff from boat or relays) |
| `HeatSystem` | Per area; drives DF boats and lockdowns |
| `RegimeAI` | Utility AI: scores each possible move against opinion, awareness and the act |
| `FactDesk` | Exposure rolls per claim (seeded, so a reload doesn't reroll it: no save-scumming) |
| `DayNightClock` | Day phase in real time; the 60-day countdown; Lie Low / Travel fast-forward; scheduled events; curfews |
| `GambitDirector` | Hidden deck of 18 gambits; trigger conditions, cooldowns (≥ 4 days apart), clue seeding 1–3 days ahead; seeded per campaign so reloading doesn't change the draw |
| `CustodyController` | Jail scene state: days held, cellmates, smuggled notes, escape plan, crew autopilot (60%) |
| `InterrogationDuel` | Dialogue duel layer on top of Ink/Yarn: Pressure / Composure, the interrogator's knowledge model, leaks applied to that night's regime turn |
| `PatrolAI` | Built from the jam's `EnemyMover` (NavMesh kept; states, vision cones, DF hearing added) |
| `BoatController` | The jam's handling kept; buoyancy, weather forces, throttle levels |
| `OnFootController` | Third-person, crowds, social stealth |
| `QuestSystem` / `DialogueRunner` | Story flags shared with the simulation |
| `WarRoom` | Turn-based board: actions, regime turn, newspaper |
| `SaveSystem` | Versioned JSON; autosave each dawn; Steam Cloud |

### 12.3 What happens to the jam code
- **Kept and grown:** `BoatController` handling, `EnemyMover` NavMesh patrols (become `PatrolAI`), pickups (become salvage and supply caches), the 3 level layouts (become the cores of 3 districts).
- **Replaced:** `HouseManager` (becomes the household view of `OpinionSim`; the coin flip is removed), `GameManager` (becomes `CampaignController` + `DayNightClock`), `CameraFollow` (becomes Cinemachine), `MainMenu`.
- **Deleted:** `HuggingFaceTextToSpeech.cs`, `ClampUIWithinSafeArea` (no mobile notch), TMP example scenes, unlicensed assets.

### 12.4 Minimum and recommended PC specs (targets)
| | Minimum (Low, 1080p30) | Recommended (High, 1440p60) |
|---|---|---|
| OS | Windows 10 64-bit | Windows 11 |
| CPU | Intel i5-6600 / Ryzen 5 1500X | i5-10400 / Ryzen 5 3600 |
| GPU | GTX 960 4 GB / RX 470 | RTX 3060 / RX 6600 |
| RAM | 8 GB | 16 GB |
| Storage | 12 GB SSD recommended | 12 GB SSD |

---

## 13. Business model and release
- **Premium $24.99.** No ads, no microtransactions, no season pass. Steam price parity with regional pricing.
- **Soundtrack DLC** $7.99; **Supporter Edition** $34.99 (game + soundtrack + digital art book + a name in the in-game "Lantern Wall" credits).
- **Free post-launch updates:** photo mode additions, a challenge mode (*Short Campaign*: a 20-day remix with random districts and a heavier gambit deck), a community-requested accessibility pass.
- **Storefronts:** Steam (main), GOG (DRM-free), itch.io; Humble Store optional. Consider Xbox Game Pass or console ports only *after* launch, or as part of a publisher deal.

### 13.1 Road to awards and visibility
| When | Event |
|---|---|
| Vertical slice (§14) | Publisher / fund pitch deck; apply to indie showcases and festival submissions (check each year's dates and rules) |
| −12 months | Steam "Coming Soon" page + announcement trailer; Discord; devlogs |
| −9 months | Festival submissions for independent games (e.g. IGF-style competitions: verify categories and deadlines each year) |
| −6 months | Steam Next Fest demo (Act I, days 1–14, including the scripted interrogation; the other gambits stay hidden) |
| −3 months | Press and streamer preview build; key art finalised |
| Launch | Launch trailer, press embargo, streamer keys, launch discount −10% |
| +1–3 months | First free update; awards submissions where open (e.g. a "best independent game" category); localization wave 2 |

**Wishlist target before launch:** 50k+ (a planning goal: indie launches that do well often hit tens of thousands of wishlists).

---

## 14. Production plan (honest scope)

> A game that competes for indie game of the year is usually made by a **small team over 2–4 years**. This plan assumes **you plus a core team of 3–4**, with contractors. Working solo, double every timeline, or use the cut list in §15.

| Phase | Duration | Goal | Done when |
|---|---|---|---|
| **P0 Pre-production** | 3 months | Prove the fun | A paper prototype + Unity grey-box of `OpinionSim` + Composer + one War Room night is fun for 30 minutes with testers; Art Bible style test signed off |
| **P1 Vertical slice** | 6 months | One district at shippable quality | **Fisher's Reach fully playable, Days 1–14 (2–3 h):** sailing, 3 towns on foot, Composer, Fact Desk, War Room, the scripted interrogation + one custody section + 3 gambits, 2 companions, final-quality art/audio/VO. This is the **pitch, festival and Next Fest build** |
| **P2 Funding gate** | (overlaps) | Money for full production | A publisher deal, fund/grant, or crowdfunding campaign is closed, **or** the scope is cut to the self-funded version |
| **P3 Production** | 12–15 months | Districts 2–4, all quests, VO, endings | Content complete; balance bot passes; full playthrough with all endings |
| **P4 Alpha → Beta** | 4–6 months | Polish, localization, performance, QA | No critical bugs; Steam Deck Verified submitted; certification of the localization |
| **P5 Launch + post-launch** | 3 months | Release and support | Launch, hotfixes, first free update |
| **Total** | **about 28–33 months** | | |

### Team
| Role | Who | Cost guess (part-time / contract, varies by country) |
|---|---|---|
| Creative director, design, gameplay programming | **You** | — |
| Systems / tools programmer | Hire or partner | Main cost |
| 3D environment + character artist | 1–2 | Main cost |
| Narrative designer / writer | Contract (140k words) | Significant |
| Composer + sound designer | Contract | Medium |
| Voice cast + direction | Contract (in P3) | Medium |
| QA + localization | Contract (in P4) | Medium |

**Budget:** wide range depending on country, rates and how much is outsourced. Build a full budget in P0 with real quotes. The vertical slice budget is the first number to secure.

---

## 15. Risks, and the scope cut ladder
| Risk | Mitigation |
|---|---|
| The opinion simulation is unreadable ("why did they vote that way?") | Inspection on every house, the opinion lens, causes logged in plain language; playtest this every month from P0 |
| The Composer feels like a spreadsheet | Diegetic radio desk, voiced output, visible effects in the world (lanterns, overheard radios); keep it to 3–5 decisions per broadcast |
| Political themes could polarise the audience | A fictional nation; the game criticises propaganda on *every* side (Calder can become the villain); marketing emphasises adventure and choice |
| Scope (on-foot + naval + strategy + RPG) | Cut ladder below; vertical slice proves all four layers before full production |
| Solo developer burnout | Hire or partner after the vertical slice; publisher or fund support |
| AI-made assets hurt reception and award eligibility | Final art, voices and music made by people; AI only for internal placeholders, with every AI-made asset disclosed and replaced before launch |

**Cut ladder** (cut from the top if behind):
1. Ghost-signal mystery chain → post-launch update
2. Fourth district (the Saltmarsh) → merge its key story into Foundry Bay
3. Voice acting → main characters only, with narrated text for the rest
4. Towns on foot → shrink to "dock scenes" (one street + dialogue)
5. Companions → 4 instead of 6 (Tobias and Varro become story-only)
6. Gambit deck → 10 gambits instead of 18 (keep the interrogation, False Arrest, The Double, Snap Election, Amnesty Offer)
7. **Never cut:** Broadcast Composer, opinion simulation, Integrity and Fact Desk, War Room, lantern visuals, custody + interrogation. **These are the game.**

---

## 16. Analytics and playtesting (PC, with opt-in)
- Opt-in telemetry only (a GDPR-friendly toggle in the first-launch menu).
- **Events:**
  - `broadcast_aired` (cards, heat, predicted vs actual)
  - `exposure`
  - `captured`
  - `gambit_triggered` (id, clue_noticed, countered, days_lost)
  - `custody_end` (days, method: served / bail / appeal / escape)
  - `interrogation_end` (leaks, composure_left)
  - `war_room_action`
  - `regime_move`
  - `poll`
  - `day_end` (support per district)
  - `choice`
  - `ending`
  - `quit_point`
- **Playtest cadence:** monthly external tests from P1 on; Steam Playtest in P4; key questions: *"Can you explain why you won or lost that district?"* and *"Was the lie tempting?"*

---

## 17. Steam store copy (draft)
- **Short description:**
  > 1948. One party owns the radio. You have a fishing boat, a stolen transmitter, two months until the election, and the only weapon that matters: your voice. Write broadcasts, outwit the regime, and decide how far you will bend the truth to win.
- **Feature bullets:**
  - **Write the broadcasts that change minds:** pick the issue, tone, evidence and voice; every word reaches real households in a simulated archipelago.
  - **Truth or propaganda:** lies win fast, until the regime's Fact Desk exposes them.
  - **A regime that plays dirty:** interrogations, false arrests and days lost in a cell. Every day stolen is a day closer to the vote.
  - **Sail a living sea:** fog, storms, searchlights, minefields and direction-finding boats that hear your signal.
  - **Plan the campaign each night:** print leaflets, build relay towers, protect informants and outmanoeuvre the Admiral's crackdowns.
  - **A crew worth fighting for:** six companions with their own loyalties, quests and breaking points.
  - **Light up the islands:** every home you win lights a lantern; by election night, the map tells your story.
  - **Endings shaped by every choice:** district by district, island by island.
- **Tags:** RPG, Strategy, Adventure, Narrative, Choices Matter, Stealth, Sailing, Political, Atmospheric, Multiple Endings.

---

## 18. Next steps
1. **Lock this direction:** archive concepts 01–05 (done in the README).
2. **Asset and licence clean-up** (Publishing Bible §6). It still applies, and it matters even more for festival and award entries.
3. **P0 prototype, first 4 weeks:**
   - Week 1: `OpinionSim` in pure C# with tests; a debug view of 120 Reach households
   - Week 2: Broadcast Composer grey-box (UI cards → simulation)
   - Week 3: Heat + DF boat + improved `PatrolAI` in the existing Level 1 scene
   - Week 4: one War Room night + regime turn; playtest the full loop of one day and one night
4. **Art style test scene** (Art Bible §13.1, at PC quality).
