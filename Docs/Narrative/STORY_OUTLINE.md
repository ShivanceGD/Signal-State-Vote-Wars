# SIGNAL STATE: Story outline

> **Status:** P0 first full outline. Aligned with GDD v2.0 (2026-12-21). Canon comes from the Bible (Parts 2–6) and GDD §3.1, §10, §12, §13, §17.1. Anything marked **(proposal)** is new and needs sign-off before it becomes canon.
> **Numbers:** none are copied here. Thresholds and costs live in the GDD; this file cites the section.
> **Wren** is they/them and "Captain" everywhere.

## 0. Shape of the story
| Movement | Section | Days | District | Core question |
|---|---|---|---|---|
| **VOICE** | Prologue: "Static" | 0 | The Lighthouse | Will Wren speak at all? |
| | Act I: The First Lantern | 1–14 | Fisher's Reach | Can one voice be heard? |
| **SILENCE** | Act II: Iron and Smoke | 15–30 | Foundry Bay | What will Wren risk for others? |
| | Act III: The Quiet Marsh | 31–45 | The Saltmarsh | What will Wren say when the truth isn't enough? |
| **ECHO** | Act IV: Election Night | 46–59 | Capital Harbour | Whose voice is this, really? |
| | Election Day and Count Night | 60 → | All | What does the voice do with power? |

**Theme line** *"A voice outlives the speaker"*: exactly three uses: Prologue (Amos, at the Marigold), the Last Frequency (Marr), the final tape (Wren). Bible §10.2 rule 6.

**Through-lines**
- **The earlier Lanterns:** every act shows Wren one way a Lantern failed (Bible §4.6), so each later temptation has a face.
- **Hale's addresses** answer the player's day (see `Hale_Address_Template.md`). Their tone moves from *dismissive* (I) → *irritated* (II) → *menacing* (III) → *desperate* (IV).
- **The listener:** the child whose window lights up at the first broadcast reappears once per act (a lantern in that window; a drawing on the café wall; a leaflet; a ferry voter on Election Day) **(proposal)**. They may be the 2008 archivist (§6 Layer 4).

---

## 1. Frame story: The Lantern Tapes (GDD §17.1, Bible §6.1)
- **2008, the National Sound Archive.** Reels of tape are found walled up in the old lighthouse: every broadcast and War Room talk of Lantern Radio, recorded by Amos "for history".
- **The player plays the tapes.** Each day is an **episode** (*Episode N: "Short phrase"*); saves are **reels** (*Reel N: Day X, District*).
- **Every episode:** cold open → "Previously on Lantern Radio…" (built from the player's choices) → title stamped like a reel label.
- **End-of-week stingers:** short regime scenes (Hale, Marr, the Chorus) after each Sunday paper, so the player knows more than Wren.
- **The archivist** is only hands, a tape machine and a voice. Their identity is decided by the ending (§6 Layer 4) and is **never said aloud until the final reel**; earlier hints are small: a hand's age, a cat-scratch on the wrist, an amber pin **(proposal)**.
- **Tape damage** (optional mystery): a few scenes have missing audio that the player rebuilds from evidence. Candidates: The Missing Day gambit; LANTERN-6's cut-off broadcast; Amos's 1944 reel **(proposal)**.

---

## 2. Prologue: "Static" (Day 0, The Lighthouse)
Script: `Script_Prologue_ActI.md` §P.
1. **Archive cold open (2008):** hands thread a reel. A hiss. "Reel one."
2. **1945:** the war ends; bells across the water.
3. **1948:** every radio plays only Hale's voice (actually **the Anthem**). Hale announces the election, sixty days away.
4. **That night:** **Tobias** is arrested on the Gull Haven dock for an unlicensed radio; the set is broken on the boards. Wren arrives too late. No one is hurt; the menace is the uniforms, the papers, the silence afterwards. The officer leaves Wren the carbon copy of the order for the arrest: Wren's first **Fact** card (GDD §6.1), and the temporary local issue *Tobias's arrest* (GDD §5.2).
5. **The Lighthouse:** Amos shows the old fishing boat *Marigold* with a transmitter bolted to the deck. Theme line, use 1 of 3.
6. **Cold open sail:** the player sails out of the lighthouse cave; opening credits on the water.
7. **First broadcast** (Composer tutorial). Across the water, one kitchen window lights up. **Title card: SIGNAL STATE.**
8. Wren paints over *Marigold* and daubs the new name by hand; she becomes **the Lantern**. The old name still shows through. (The name is lettered properly at Refit I, GDD §7.5.)

**Flags:** `a0_first_tone` (the tone of the first broadcast, echoed by Marr on Day 59), `a0_first_words` (the free line Wren chooses).

---

## 3. Act I: The First Lantern (Days 1–14, Fisher's Reach) · VOICE
**Goal of the act:** learn to sail, listen, compose and hide; light the first lanterns; learn that the regime plays dirty and that every day costs something.
**Demo:** the Prologue and all of Act I, ending on Day 14 with Marr opening the Fact Desk (GDD §22).

| Beat | Days | What happens | Choice → flag |
|---|---|---|---|
| Learning the Reach | 1–3 | Sailing, docking, on-foot talk in Lighthouse Point and Gull Haven. Rosa Vell's café (secretly **LANTERN-3**: hidden in plain sight, a burned call-sign card behind the till). Father Ibbot (his son is in prison). | — |
| **Recruit Pell** | 2–6 | The teenage fuel smuggler who knows every reef. | Honest offer, or blackmail over his smuggling → `a1_pell_recruit` (honest / blackmail). Blackmail starts his loyalty low and plants his breaking point ("being used as a tool") |
| **Gambit clues** | 3–6 | Two clues for The Friendly Questioning (Bible §10.2 rule 2): Rosa mentions a new officer at the harbour office "who brings his own teapot"; a posted notice of "routine papers checks" | Noticing them unlocks prepared answers in the Tea Duel |
| **The Friendly Questioning** *(scripted gambit, a fixed scene)* | 5–9 | The first time Wren docks at a guarded port, or at dawn on Day 9 if that has not happened, a papers check becomes tea with **the Whisper**: the **Tea Duel** (GDD §10.7). Released the next morning. A seizure at sea before this scene is ordinary custody in the harbour lock-up and does not replace it (GDD §10.6). | `a1_tea_outcome` (won / lost / leaked); `a1_tea_leak` (what slipped: nothing, a safehouse, a name, a relay). Winning turns the papers officer into a later informant (GDD §10.5 #1) |
| **Recruit Lena** | about 10 | The first morning after the Tea Duel (Day 10 at the latest). The former editor won't join until Wren shows her a **Fact** she can check. Wren has had one since the Prologue: the order for Tobias's arrest. A second, fuller proof can be found (proposal: the unpaid wartime fishing compensation, with Lena's own archive of banned papers as the proof). | `a1_lena_recruit` (proved / pleaded / not yet). She joins only on "proved" |
| Kettle Isle | 8–12 | Captain Doran and the veterans: Hale's old comrades, no polling station. Seeds the Election Day ferry run | `a1_doran_respect` |
| **Varro in the fog** | 11 | First contact with **Commander Ines Varro**: a fog chase that ends with her letting Wren go. The player thinks it was luck. (She did it on purpose: her secret, revealed in Act IV) | Wren's reply when she hails them → `a1_varro_hail` (silent / honest / defiant): seeds her Act IV persuasion |
| **Refit I** | night of 12 | Tall mast and radio studio at the Lighthouse; the name is lettered properly; Amos fits the **Jammer** (GDD §7.5, §7.7) | — |
| **Sunday papers** | 7, 14 | Polls and headlines; first poll shows the Reach moving | — |
| **Act ending** | 14 | Lanterns begin to glow across the Reach. Hale's address dismisses "rumours of pirate signals". Stinger: **Marr opens the Fact Desk** and pins Wren's first transcript to the wall. Every claim Wren aired in Act I is already in its file, and checks begin that night (GDD §6.4) | — |

**Calder in Act I (proposal):** one smuggled letter (Day 10-ish) introducing herself. She is charming and right; nothing yet hints she can go wrong. Her **Voice** card (her recorded statements) arrives in Act II (GDD §6.1).

**Deck gambits:** none besides the scripted one (pacing rule, GDD §10.4).

---

## 4. Act II: Iron and Smoke (Days 15–30, Foundry Bay) · SILENCE
**Goal of the act:** the stakes become other people. Wren learns that a speech costs listeners more than it costs the speaker.

| Beat | What happens | Choice → flag |
|---|---|---|
| **Mags's test** | *"Words are cheap. Show me you won't run when the grey boats come."* Wren must hold a dockside broadcast while patrols close in | `a2_mags_test` (held / fled) |
| **The strike** · *Calder key moment 1* | Calder asks Wren to stop supporting the dock strike (it frightens moderate voters). Back it (big support, big crackdown) or ask Mags to call it off | `a2_strike` (backed / called_off); `calder_pushback_1` (true if Wren refuses Calder) |
| **Quill's double game** | Buy his patrol schedules, or expose him. Exposing him (or stealing it) gets **Quill's ledger**: Fraud Evidence | `a2_quill` (bought / exposed / ignored); `ev_quill_ledger` |
| **Pell: Family Business** | Pell's father works for Quill. Pell's loyalty quest runs into the Quill choice | `a2_pell_father` (spared / exposed / turned) |
| **The Echo** *(The Double: in every campaign, trigger in GDD §10.5 #6)* | A fake Lantern Radio airs hateful messages in Wren's style. **Mirror Broadcast** duel: say what only the real Lantern knows (callbacks to `a0_first_words`, the tea, the listener's window), then trace his transmitter in fog | `a2_mirror` (exposed / not) |
| **LANTERN-2's cellmate** | Only if Wren is in custody this act: the cellmate who remembers LANTERN-2 | `lore_l2` |
| **Tobias is alive** | A smuggled letter: Tobias is on Prison Island in the capital, where long-term prisoners are kept. His own handwriting, a joke only Wren would understand | — |
| **The Amnesty Offer** *(if drawn)* | Marr: silence for Tobias's freedom (GDD §10.5 #14). Accept / refuse / fake silence via relays. Accepting the final terms ends the campaign: **The Quiet Life** | `amnesty` (refused / faked / accepted) |
| **Refit II** | At Mags's shipyard, secretly at night | — |
| **Act ending (Day 30)** | Foundry Bay chooses. Stinger: the regime closes the supply lines to the Saltmarsh | — |

**Echo fallback:** not needed. The Double is in every campaign (GDD §10.4), so every player meets the Echo.

---

## 5. Act III: The Quiet Marsh (Days 31–45, the Saltmarsh) · SILENCE
**Goal of the act:** isolation. Supplies cut, channels mined, the crew tired. The temptation to lie arrives at the moment the truth feels slowest.

| Beat | What happens | Choice → flag |
|---|---|---|
| **The mined channels** | Pell's charts become life or death for the boat (hull damage, never people) | — |
| **Brother Anselm's choice** | Shelter the refugees at the monastery, or keep it secret and safe | `a3_anselm` (won / lost) feeds **The Bells** |
| **LANTERN-4 and -5** | The Saltmarsh shipwreck (LANTERN-4, exposed for a lie) and the monastery's silent brother (LANTERN-5, took the amnesty) | `lore_l4`, `lore_l5` |
| **The Censor** | **Storm Mast** duel: broadcast in fragments across frequencies during a storm while he jams | `a3_storm_mast` |
| **The Static** | **Quiet Marsh** duel: sound-only stealth through a minefield at night | `a3_quiet_marsh` |
| **Refit III · Amos: The Last Transmitter** | Amos's wartime transmitter raised from a wreck. **Reveal (proposal):** the reel inside it is Hale's 1943 speech in Amos's handwriting. Amos confesses he wrote Hale's voice | `a3_amos_forgiven` (forgive / reproach) |
| **Prison break** | Free Tobias from the Prison Island pier: on foot (stealth, disguise, a persuaded guard), then by boat. No fighting: if spotted, Wren is caught, not hurt | `tobias_free` |
| **Truth or Lie** · *Calder key moment 2* | *"Broadcast this. It says Hale took bribes from the lenders. It isn't true, but it will win."* | `a3_scandal` (refused / aired / aired_as_rumour); `calder_pushback_2` |
| **Registration drives** | The Register Purge gambit (if drawn) can strike from Day 30, so registration drives start to matter here. The register itself closes in Act IV | `ev_purge_docs` if purge documents are found |
| **Act ending (Day 45)** | Tobias's first broadcast in his own voice (*Second Voice* starts). Stinger: Hale signs the state of emergency | — |

---

## 6. Act IV: Election Night (Days 46–59, Capital Harbour) · ECHO
**Goal of the act:** Wren's words come back changed: quoted, mimicked, misused, believed. Every secret surfaces.

| Beat | What happens | Choice → flag |
|---|---|---|
| **State of emergency** | Curfews, checkpoints, mines in the harbour | — |
| **The register closes** | Ten days before Election Day (GDD §3.1). After it, no new voters can be registered; the last registration drives must be done before it | — |
| **Varro's choice** | Persuade her (she defects and records a testimony: Fraud Evidence), blackmail her (cold ally), or ignore her (neutral or hunter). She reveals she let Wren go in Act I | `varro` (defected / cold_ally / neutral / hunter); `ev_varro_testimony` |
| **LANTERN-6** | At the capital radio tower, the last broadcast cut off mid-sentence. Wren can finish it | `a4_l6_finished` |
| **The Live Debate** vs **the Anthem** | Hijack the State Radio Tower during Hale's address; debate the Anthem live. Wren hears **the Anthem cough**: the voice isn't Hale's | `a4_debate` (won / lost); `knows_anthem_secret` |
| **Calder key moment 3** | Her victory speech draft promises to "keep order" with Hale's own laws | `calder_pushback_3` → `calder` (restrained / unchecked) |
| **Postponement** *(if drawn)* | Hale tries to cancel the election; broadcast the order before it's signed | `postponed` |
| **Sail for the mainland** | After Day 46, at high Awareness, the Lighthouse offers escape (GDD §13.2 #12) | ends in **Over the Horizon** |
| **The Last Frequency** (Day 59) | Wren and Marr on air at once, on neighbouring frequencies. Her arguments are built from Wren's own past broadcasts. **Marr reveals she was LANTERN-1.** Theme line, use 2 of 3 (Marr). Choices: answer her; accept her offer (**The New Anthem**); or choose **"Every Record"** (secret path) | `last_freq` (answered / accepted / every_record) |

---

## 7. Election Day and Count Night (Day 60 →)
- **Election Day** (polls open and close per GDD §3.1): ferry the island voters (Kettle Isle first: Doran's payoff), answer Poll Watchers' calls, catch a Ballot Box Swap on foot, broadcast to get people out.
- **If Wren is in custody:** the **Seized** overlay. The crew airs Wren's words in Tobias's voice; Wren hears them from a cell.
- **Count Night:** results read seat by seat; lanterns flicker on or go dark across the map; won islands return to colour.
- **The Silent Tower:** Wren meets the real Hale, an old man who can only whisper. *Broadcast the Whisper / Let Him Speak / Leave Him Silent.* In the two Postponed endings there is no count, and the scene happens on the night the count should have been (GDD §13.4).
- **After a win, or The People's Signal:** *Open Air / Watchdog / Minister / Sail Away.*
- **Epilogue slides**, then **the final tape** (theme line, use 3 of 3): Wren speaking to whoever is listening.

---

## 8. Branch points that feed the endings
The ending evaluator follows GDD §13.3; the variables are GDD §13.1. This table lists where the story sets each one.

| GDD §13.1 variable | Set by (act · beat · flag) |
|---|---|
| **Election result** / **clean count** | Simulation (`ElectionSystem`); `postponed` from Act IV |
| **Fraud Evidence** | II Quill (`ev_quill_ledger`) · III Register Purge (`ev_purge_docs`) · Day 60 Ballot Box Swap caught · Day 60 Poll Watcher reports · IV Varro (`ev_varro_testimony`) |
| **Integrity** | Simulation (`IntegrityLedger`); story moments that move it: III `a3_scandal`, II Mirror Broadcast |
| **Calder** | `calder_pushback_1` (II strike) · `calder_pushback_2` (III scandal) · `calder_pushback_3` (IV speech) |
| **Varro** | I `a1_varro_hail` (seeds trust) · Varro's Log (four pages, one hidden in each act, GDD §8.3) · IV `varro` |
| **Wren** (Free / Seized) | Custody state on Day 60 |
| **Companions** | Loyalty from every act; I `a1_pell_recruit`, `a1_lena_recruit`; II `a2_mags_test`, `a2_strike`, `a2_pell_father`; III `a3_amos_forgiven`, `tobias_free` |
| **Count Night choice** | Day 60, after a win or The People's Signal |
| **Silent Tower choice** | Count Night |

**Ending → the story beats that most decide it** (conditions in GDD §13.2):
| # | Ending | Decided mostly by |
|---|---|---|
| 1 | The Lantern Shines | Honest campaign + Calder pushed back |
| 2 | The Lantern Dims | Some rumours or half-truths + Calder pushed back |
| 3 | Hollow Victory | Many lies, or Calder left unchecked |
| 4 | The Recount | Fraud Evidence gathered across II–Day 60 + Varro defected or Lena still aboard |
| 5 | The People's Signal *(secret)* | Very high Integrity + every companion loyal + "Every Record" in the Last Frequency |
| 6 | Static Again | Lost fairly |
| 7 | The Stolen Vote | Lost to fraud, not enough proof |
| 8 | The Long Silence | Postponement not stopped |
| 9 | The Bells *(secret)* | Postponed + high Integrity + Mags loyal + Anselm won |
| 10 | The Quiet Life | Amnesty Offer accepted to the end (Act II–III) |
| 11 | The New Anthem | Marr's offer accepted (Day 59) |
| 12 | Over the Horizon | Sail for the mainland (Act IV) |
| 13 | The Seventh Silence | Ironman, third capture |
| — | *Seized* overlay | In custody on Day 60 |

---

## 9. Companion arcs
| Companion | Joins | Arc (want → test → answer) | Loyalty quest | Breaking point |
|---|---|---|---|---|
| **Amos Brandt** | Prologue | Wants to hear free radio before he dies → his secret surfaces in Act III → forgiven or not; in Hollow Victory he switches his radio off | *The Last Transmitter* (III) | Wren becoming a propagandist |
| **Pell** | Act I | Money → something to believe in; his father is Quill's man (II) | *Family Business* (II) | Being used as a tool (blackmail recruit starts him close to it) |
| **Lena Oduya** | Act I | To print the truth again; proves Wren first, then holds them to it | *Front Page* (proposal: II–III, printing a real paper from her archive) | Lies: she leaves when Integrity falls too low (GDD §6.3) |
| **Mags Okafor** | Act II | Fair wages and safety → the strike → her old bribe confessed | *The Strike* (II) | Risking her workers for a speech |
| **Tobias** | Act III (rescue) | From the brother Wren protects to a voice of his own | *Second Voice* (III–IV) | Being protected instead of trusted |
| **Ines Varro** | Act IV (if she defects) | Serving something worth believing → let Wren go in Act I → defect or hunt | *Testimony* (IV) | Being used as a trophy |
| **Morse** (cat) | Prologue | Sleeps on the warm transmitter; steps on the Composer; has an epilogue slide | — | — |

**Calder's arc:** three key moments (II, III, IV). Pushed back at least the number of times GDD §13.1 requires → **Restrained**; otherwise **Unchecked**, the next Hale.
**Marr's arc:** offstage voice (I–III, via the Fact Desk and Amnesty Offer) → onstage at the Last Frequency → epilogue: redeemed, still in office, or alone.
**Hale's arc:** a voice everywhere (I–III) → a cough in the Live Debate (IV) → a whisper in the Silent Tower.

---

## 10. Chorus duel placement
| Act | Duel | Agent | Fixed or drawn |
|---|---|---|---|
| I | **Tea Duel** | The Whisper | **Fixed** (The Friendly Questioning, Days 5–9); the Whisper can return in custody later |
| II | **Mirror Broadcast** | The Echo | **Fixed** (The Double is in every campaign; its trigger decides the day) |
| III | **Storm Mast** | The Censor | Fixed story beat (proposal: always happens once; its gambits stay drawn) |
| III | **Quiet Marsh** | The Static | Fixed story beat |
| IV | **Live Debate** | The Anthem | Fixed |
| IV (Day 59) | **Last Frequency** | Marr | Fixed |

## 11. Open questions for sign-off
1. Calder's Act I letter (§3).
2. Lena's proof case (wartime fishing compensation).
3. Amos's secret revealed in Act III through the raised transmitter's reel.
4. ~~Echo fallback stinger when The Double isn't drawn.~~ Closed: The Double is in every campaign (GDD v2.0).
5. Storm Mast and Quiet Marsh as fixed beats (the Bible lists them in Act III without saying "if drawn").
6. The listener's once-per-act cameo, and archivist hints.
