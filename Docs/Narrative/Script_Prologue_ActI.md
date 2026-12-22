# Script draft: Prologue and Act I

> **Status:** P0 first draft, aligned with GDD v2.0 (2026-12-21). Readable, not final. This draft (Prologue + all of Act I, ending Day 14) is also the demo (GDD §22). Lines will be trimmed for voice and moved into Ink in P1 (see `DIALOGUE_TOOL_DECISION.md`).
> **Outline:** `STORY_OUTLINE.md` §2–3. **Numbers:** none here; mechanics are cited by GDD section.
> **Wren** is they/them and "Captain". Wren's lines are written neutral so the player's tone choices can colour them.

## How to read this draft
- `SCENE` headings: place, time, episode.
- `NAME:` spoken line. *(italic)* = direction. `[SFX]`, `[RADIO]` = sound.
- **▸ CHOICE** blocks list options; `→ flag = value` is what the choice sets (Ink global, naming per `DIALOGUE_TOOL_DECISION.md` §4).
- `{slot}` = text filled from the simulation at runtime.
- `⟨TUTORIAL⟩` = a gameplay prompt, not dialogue.
- **Theme line** budget: used once below (P.5). Do not use it again in Act I.

---

# P. PROLOGUE: "STATIC" · Episode 0 · Day 0

## P.1 · ARCHIVE, 2008 · night
*Black. A tape machine's motor. Only hands are seen: they lift a reel from a crate marked LIGHTHOUSE, WALL CAVITY, EAST. Dust. A strip of masking tape on the box: "L.R. 1948 — keep".*

ARCHIVIST *(off, quiet)*: Reel one.

*The reel turns. Hiss. Then bells.*

## P.2 · GULL HAVEN HARBOUR · 1945 · morning
*Desaturated. Fishing boats, bunting, bells from every steeple across the water. A radio on a windowsill.*

[RADIO] HALE (the Anthem's voice): …and the blockade is broken. You held. The Isles held. Go home to your families. Order has returned.

*A boy on the quay waves a flag of the Isles. People cheer. Bells.*

CAPTION: *1945. The war is over.*

## P.3 · GULL HAVEN · 1948 · evening
CAPTION: *1948.*

*Same harbour, greyer. Coast Guard notices on every wall: MARITIME SECURITY ACT — ALL TRANSMITTERS MUST BE LICENSED. In every window, the same voice.*

[RADIO] HALE: Citizens of the Isles. Our lenders abroad have asked for an election, and I have agreed, because I have nothing to fear from you. In sixty days you will choose. Choose order. Choose safety. Choose strength.

*WREN walks up the quay with a kitbag: back from naval service. A dockhand recognises them.*

DOCKHAND: Captain? Thought the navy kept you.
WREN: It let me go. Is my brother home?
DOCKHAND *(glancing at a grey boat at the end of the pier)*: …You'd best hurry.

## P.4 · GULL HAVEN, END OF THE PIER · night
*Torches. Two Coast Guard officers hold TOBIAS (19) by the arms, firmly, not roughly. A third officer holds a small home-built radio set.*

OFFICER: Unlicensed receiver-transmitter. Under the Act.
TOBIAS: It's a receiver. It only listens.
OFFICER: Then it's listened enough.

*He drops the set onto the boards and puts his boot through the speaker. Valves pop. Quiet.*

*WREN arrives, out of breath.*

WREN: He's nineteen. Whatever he did, I'll answer for it.
OFFICER: Nobody answers for anybody, Captain. That's the point of papers. *(He tears the carbon copy from his order book and puts it in Wren's hand.)* Next of kin gets the copy. *(to the others)* Routine questioning.
TOBIAS *(as they lead him to the grey boat)*: Wren, the frequency's still on the dial. Somebody should use it.

*The grey boat leaves. Wren is left holding the order: a name, a stamp, a date, one typed line. Then Wren picks up a broken valve from the boards.*

→ Wren gains the Fact card *The order for Tobias's arrest* (the one Fact Wren starts with, GDD §6.1). It is true and checkable. Lena will ask for it (1.7).

▸ **CHOICE** (no effect on numbers; shapes Wren's first-broadcast line options)
- *Pocket the valve.* → `a0_keepsake = valve`
- *Throw it into the sea.* → `a0_keepsake = none`
- *Read the dial before you go.* (Wren notes the frequency) → `a0_keepsake = frequency`

## P.5 · THE LIGHTHOUSE, LIGHTHOUSE POINT · night
*A cluttered radio workshop under the lamp room. Wires, valves, tea tins. MORSE the cat asleep on a warm chassis. AMOS BRANDT (70s) solders by lamplight and doesn't look up.*

AMOS: They took Tobias.
WREN: You heard.
AMOS: Everybody heard. That's what it was for. *(sets down the iron)* Come and see something.

*He leads Wren down a spiral stair into a sea cave under the lighthouse. Lamplight on water. An old fishing boat, peeling paint: MARIGOLD. Bolted to her deck, a transmitter the size of a wardrobe.*

AMOS: Built it out of three wrecks and one bad decision. She'll make a signal from anywhere on the water, and nobody can knock on a boat's door.
WREN: You want me to go on the air.
AMOS: I want somebody to. They have the guns, the boats and the towers, Captain. You have a voice. It's the only weapon they can't confiscate.
WREN: They took Tobias for a receiver.
AMOS: They did. And tomorrow every house in the Reach will know it, and nobody will say it out loud. *(pause)* A voice outlives the speaker. That's the trouble with them, and the hope.

*Morse jumps aboard and settles on the transmitter.*

AMOS: She's decided. That's one of us.

▸ **CHOICE**
- "For Tobias." → `a0_reason = tobias`
- "For everyone who's afraid to say it." → `a0_reason = islands`
- "Because nobody else will." → `a0_reason = duty`

*(No numbers change. `a0_reason` colours Amos's Day 1 line and one line in the Last Frequency.)*

## P.6 · THE CAVE MOUTH → OPEN WATER · night · COLD OPEN SAIL
⟨TUTORIAL⟩ Throttle, steering, the compass. *Opening credits appear on the water as the Marigold leaves the cave.*

AMOS *(radio, from the lighthouse)*: Easy. Keep the light on your stern. Lighthouse Point bay is past the second buoy. Patrols don't bother with it at night. Yet.

## P.7 · LIGHTHOUSE POINT BAY · night · THE FIRST BROADCAST
*Wren drops anchor. The transmitter warms with a hum. Amos talks them through it.*

⟨TUTORIAL: Broadcast Composer, GDD §6 / Bible §7.7⟩ One card per slot. For this broadcast the slots are limited:

| Slot | Options this time |
|---|---|
| **Issue** | *Tobias's arrest* (a temporary story issue, added by P.4; GDD §5.2) · Peace |
| **Tone** | Hopeful · Angry · Solemn |
| **Evidence** | *Testimony: "I saw it."* (Wren's own) |
| **Voice** | Wren |
| **Length** | Short |

*(Starting tones are Hopeful, Angry and Solemn; Humorous and Fearful come later with Rhetoric perks, GDD §6.1. The Fact card from P.4 stays in the journal for now; this first broadcast uses the ready-made Testimony.)*

AMOS: Short. People are frightened. A frightened man will listen to thirty seconds. He'll switch off a sermon.
AMOS: The preview shows you who might hear you. It isn't a promise. People are people.

*The player composes. Wren keys the microphone.*

WREN *(the opening, fixed)*: This is Lantern Radio.

*Then one line by tone (and keepsake):*
- **Hopeful:** "Tonight they took a boy for listening. So listen. You're not the only one awake." *(if `a0_keepsake = valve`: "I'm holding a piece of his radio. It still works, if you know how to hold it.")*
- **Angry:** "Tonight the Coast Guard broke a radio on the Gull Haven pier and called it order. I call it fear."
- **Solemn:** "Tonight a boy named Tobias was taken for owning a radio. I was there. Remember his name."

▸ **CHOICE: the free line** (Wren's sign-off; it will be quoted back on Day 59)
- "Every voice, every island." → `a0_first_words = slogan`
- "I don't have a gun. I have a microphone, and you have a vote." → `a0_first_words = microphone`
- "Leave a light on if you heard me." → `a0_first_words = light`

→ `a0_first_tone = {tone chosen}`

*Silence. Hiss. Across the bay, one kitchen window lights up. A small figure in it: a child, holding the curtain. (The listener: possible 2008 archivist.)*

AMOS *(radio, very quietly)*: …There. You see that?

**TITLE CARD: SIGNAL STATE**

## P.8 · THE CAVE · before dawn
*Wren paints over MARIGOLD with a brush and a tin of amber, then daubs the new name over it by hand, uneven. The old letters show faintly through the first coat. (The name is lettered properly at Refit I, 1.10.)*

AMOS: Every boat that's been in trouble wants a new name.
WREN: The Lantern.
AMOS: Hm. Easier to see than to catch. Let's hope.

*On the workshop wall, a calendar. Amos tears off a page.*

CALENDAR: *60 days to the vote.* *(slot: `{days_left}`)*

---

# ACT I: THE FIRST LANTERN · Days 1–14 · Fisher's Reach

## 1.1 · THE LIGHTHOUSE · Day 1 · morning · Episode 1: "Easier to See"
*"Previously on Lantern Radio…" recap: Tobias's arrest; the tone and free line the player chose.*

AMOS *(by `a0_reason`)*:
- *tobias:* "We'll get word of him. Prisons are leakier than boats."
- *islands:* "Then you'll need to know who's afraid of what. Go and listen first."
- *duty:* "Nobody else will. I've been saying that to myself for four years. Took you one night."

AMOS: Rule one: you can't persuade people you've never met. Rule two: the grey boats can hear you as well as the fishermen can. Every time you go on air they get a little closer to where you are.
⟨TUTORIAL: Heat and DF boats, GDD §6 / Bible §7.10⟩
AMOS: And Captain: if they ever offer you tea, be careful what you say.

## 1.2 · GULL HAVEN · ROSA VELL'S CAFÉ · Day 1–3
*Steamy, crowded. ROSA VELL (50s) behind the counter. A radio playing Hale, turned low. Behind the till, half-hidden: a burned card with a call sign, mostly ash. (LANTERN-3. Never mentioned unless the player examines it twice.)*

ROSA: You're Tobias's sibling. You've got his ears.
WREN: What are people saying?
ROSA: About him? Nothing. About last night's radio? *(wipes the counter)* Nothing very loudly.
WREN: And quietly?
ROSA: Quietly, Mrs. Hallam on Net Lane left her lamp burning till morning. She says she forgot.

⟨TUTORIAL: local issues, Bible §7.7⟩ Talking to Rosa unlocks the local issue *Fish prices* (Gull Haven).

*Examine the burned card (second time):*
ROSA *(not turning around)*: Some fires you leave in the grate, Captain. Order something or go.
→ `lore_l3_seen = true`

## 1.3 · NETMAKERS' ROW · FATHER IBBOT · Day 2–4
FATHER IBBOT: Give the Admiral what is the Admiral's, Captain. He kept us fed when the sea was full of mines.
WREN: And your son?
*(Pause.)*
FATHER IBBOT: …My son was impatient. Good day.
→ unlocks influencer thread *The Priest's Son* (Act I–II side quest; not scripted here)

## 1.4 · RECRUITING PELL · a fuel dump in the reeds, Gull Haven · Day 2–6
*PELL (16) siphoning fuel from a Coast Guard drum into jerry cans. He freezes when the Lantern drifts in.*

PELL: This isn't what it looks like.
WREN: It looks like the Coast Guard's fuel.
PELL: Then it's exactly what it looks like. What do you want?
WREN: Someone who knows every reef between here and Foundry Bay.
PELL: Lots of people know the reefs.
WREN: Someone who knows the minefields.
PELL *(a grin)*: …That's a shorter list.

▸ **CHOICE: how to recruit Pell**
- **Honest offer:** "I can't pay much. I can pay something, and I'll never lie to you about the risk." → `a1_pell_recruit = honest` (Pell loyalty starts higher)
- **Blackmail:** "Or I mention to the harbour office whose cans these are." → `a1_pell_recruit = blackmail` (loyalty starts low; he remembers it in Act II, *Family Business*)
- **Leave him** → `a1_pell_recruit = not_yet` (he can be found again until Day 8)

*If honest:*
PELL: Something's more than Quill pays. *(beat)* Forget I said that name.
*If blackmail:*
PELL *(flat)*: Right. So it's like that. *(loads the cans aboard)* Fine, Captain. I'll show you the reefs.

## 1.5 · THE GAMBIT CLUES · Days 3–6
*Two clues for The Friendly Questioning (Bible §10.2 rule 2). Each one the player notices sets a flag that unlocks a prepared answer in the Tea Duel.*

**Clue 1 (Rosa, café):**
ROSA: There's a new officer at the Gull Haven harbour office. Grey hair, lovely manners. Brings his own teapot. *(beat)* Nobody brings their own teapot to a harbour office.
→ `a1_clue_teapot = true`

**Clue 2 (notice board, any guarded port):**
NOTICE: *BY ORDER: Routine papers checks at all licensed harbours. Masters of vessels will present themselves. Refreshments provided.*
→ `a1_clue_notice = true` *(if read)*

PELL *(if aboard, reading over Wren's shoulder)*: "Refreshments." That's never good.

## 1.6 · THE FRIENDLY QUESTIONING · Days 5–9 · first guarded port · Episode {n}: "Tea With a Stranger"
*Scripted gambit and a fixed scene, GDD §10.5 #1. Triggers the first time Wren docks at a guarded port between Days 5 and 9, or at dawn on Day 9 if that has not happened (the harbour office sends for Wren). A seizure at sea before this scene is ordinary custody in the harbour lock-up and does not replace it (GDD §10.6).*

### 1.6a · The papers check
*A young OFFICER at the harbour office desk. Nervous.*
OFFICER: Papers, please. *(reads)* Wren. Master of the… "Lantern"? Unusual name.
WREN: My mother's idea.
OFFICER: Right. *(glances at a door)* There's… someone would like a word, Captain. It's just routine. There's tea.

*If `a1_clue_teapot` or `a1_clue_notice`:* Wren's inner line: *(Refreshments provided.)* (unlocks the "prepared" answer set)

### 1.6b · The Tea Duel (GDD §10.7)
*A small warm office. Lace on the table. Rain on the window. THE WHISPER (60s, grey-haired, soft-spoken) pours two cups. The steam is the timer: as the tea cools, Pressure rises. Wren's Composure is on screen.*

THE WHISPER: Sit, please. Milk? I never know with sailors. Some of you take it like engine oil.
WREN: However it comes.
THE WHISPER: A cooperative answer. We'll get on. *(pours)* You were a navy operator. Very good marks. Then you came home and your brother was taken. I'm sorry about that. Truly. He's well, by the way. He's eating.

**Round 1: Where were you on the night of Day 0?**
THE WHISPER: You went up to the lighthouse that night. Old Brandt's. Visiting?

▸ **ANSWER** (types per GDD §10.7)
- **Truthful:** "Amos is an old family friend. I needed somewhere to sleep." (Safe: he already knows this.)
- **Evasive:** "I walked. I needed air."
- **Defiant:** "I was where my brother should have been. At home."
- **Lie:** "I didn't go near the lighthouse." *(He knows. Pressure up, Composure down.)*

THE WHISPER *(after a lie)*: Ah. Well. The lighthouse keeper's cat says otherwise. *(smiles)* I'm joking. Cats don't talk. People do.

**Round 2: The broadcast**
THE WHISPER: Somebody spoke on the air that night. "Lantern Radio." A nice phrase. *(sips)* You'd have the skills.

▸ **ANSWER**
- **Truthful** (dangerous): "I did." → Pressure drops (he's surprised), but `a1_tea_leak` gains `confession`; a confession raises Awareness (GDD §10.7).
- **Evasive:** "Lots of navy operators came home."
- **Defiant:** "If I had, would it have been wrong?"
- **Lie:** "I don't own a transmitter." *(He doesn't know about the Lantern's transmitter: the lie holds.)*
- **Prepared** (the fifth answer type, GDD §10.7; only with a clue flag): "Your notice said refreshments. It didn't say questions." → Composure up; THE WHISPER laughs genuinely.

**Round 3: The name** *(the risk round)*
THE WHISPER: You've made friends quickly. A café. A boy with fuel cans. *(sets down cup)* What's the boy's name?

▸ **ANSWER**
- **Truthful:** "Pell." → `a1_tea_leak = name` (the regime watches Pell's fuel dump that night; Pell loyalty falls if he learns how)
- **Evasive:** "Boys sell fuel all over the Reach."
- **Defiant:** "Ask him yourself."
- **Turn the conversation** (needs Composure at or above the duel's threshold, GDD §10.7): "You know his name already. You want to see if I'll give it. Why does that matter to you?"

THE WHISPER *(if turned)*: …You're good at this. *(quieter)* It matters because the people above me think fear works best when you do the work for them. I think tea works better. *(beat)* There's a woman in the capital who has asked for an office and a great many filing cabinets. She hasn't got them yet. When she has, she'll read everything you've said on air, from the first night. Be careful with numbers. She loves numbers.
→ a hint that something is coming, not yet open (the Fact Desk opens on the night of Day 14, with Act I's claims already in its file; GDD §6.4): `a1_knows_fact_desk = true`

**Ending the duel**
*The tea goes cold.*

THE WHISPER: More tea? Take your time. We have all the days in the world. You don't.

→ `a1_tea_outcome`:
- **won** (Composure at or above the threshold when the duel ends, GDD §10.7): THE WHISPER leaves. The young OFFICER from 1.6a brings Wren a blanket in the cell and whispers: "Day after tomorrow, the patrol goes round Kettle Isle the long way." (He becomes the Act I informant, GDD §10.5 #1 counterplay.) → `a1_informant = true`
- **lost** (Composure below the threshold, nothing leaked): held overnight.
- **leaked** (a name, safehouse or relay given): held overnight; the regime acts on it that night.

### 1.6c · Cell · night
*The harbour lock-up (GDD §10.6). A whitewashed room, a cot, a barred window onto the harbour. Far off, through the bars, a lamp burning in a kitchen window.*
WREN *(alone, inner)*: One light. Still on.

### 1.6d · Released at dawn
*An officer unlocks the door without a word. Wren steps out into fog.*
CALENDAR: *Released at dawn. {days_lost} day gone. {days_left} days to the vote.*
AMOS *(radio, as soon as Wren is aboard)*: There you are. Did they give you tea?
- *won:* WREN: "I gave him some back." AMOS: "…Good. Don't make a habit of it."
- *lost:* WREN: "I drank it." AMOS: "Everyone does, the first time."
- *leaked:* WREN: "I said a name." AMOS *(long pause)*: "Then we'd best get to Pell before they do."

⟨TUTORIAL⟩ The War Room shows what the crew did without Wren (GDD §10.6 crew autopilot).

## 1.7 · RECRUITING LENA · about Day 10
*The first morning after the Tea Duel, Day 10 at the latest. It never falls on the morning of the fog chase (1.9, Day 11).*
*LENA ODUYA (40s), former editor of the* Reach Gazette *(closed under the Act), now mends nets in a back room. Every wall is stacked with banned newspapers.*

LENA: I heard your little broadcast. Very moving. Was any of it true?
WREN: All of it.
LENA: That's what Hale says too. *(sets down the net)* Bring me something I can check, Captain. Then we'll talk.

*Wren already holds one Fact she can check: the order for Tobias's arrest (P.4). That is enough to recruit her.*

*Optional fuller proof: the wartime fishing compensation (proposal). Fishermen lent their boats to the blockade runs and were promised payment after the war. Talking to three Gull Haven families, Doran on Kettle Isle, and finding the 1945 promise in Lena's own archive gives the Fact card* The Unpaid Fleet.

▸ **CHOICE: how to answer Lena**
- **Bring the proof** (needs a Fact card; Wren has had one since the Prologue) → `a1_lena_recruit = proved`
LENA *(if shown the arrest order)*: A stamp, a signature, a date. *(turns it over)* They took a boy for a radio and they wrote it down. That I can check.
LENA *(if shown* The Unpaid Fleet*, reading the 1945 page)*: My own paper. I printed that promise.
LENA *(either way, after a beat)*: Fine. I'll check everything you say before you say it. Everything. If you lie to them, you lie to me, and I'll go.
- **Plead** ("There isn't time to prove everything.") → `a1_lena_recruit = pleaded` (she refuses for now; returns at the next Sunday paper if the proof arrives)
- **Air it first, prove it after** → `a1_lena_recruit = not_yet`; airing it as a Rumour costs Integrity and puts a claim in the Fact Desk's file (Bible §7.9, GDD §6.4).

## 1.8 · KETTLE ISLE · CAPTAIN DORAN · Days 8–12
*Veterans' island. Doran lives on its outer islet, the ten households with no polling station (GDD §4.3). A memorial to the blockade runners. CAPTAIN DORAN (70s, retired) feeds gulls.*

DORAN: I sailed with Corvan Hale. He saved this country.
WREN: I know. My father ran the blockade too.
DORAN: Then you know what it cost. And you go on the air calling him a tyrant.
▸ **CHOICE**
- "I never called him that. I called the Act what it is." → `a1_doran_respect = earned`
- "A hero can become a tyrant. It's happened before." → `a1_doran_respect = challenged`
- "You'd know better than me what he's become." → `a1_doran_respect = asked`
DORAN *(if earned or asked)*: …There's no polling station on this island, you know. Never was. If anybody wants our vote, they'll have to come and fetch us.
*(Seeds the Election Day ferry run.)*

## 1.9 · FOG CHASE · VARRO · Day 11
*Night, fog. A grey boat's searchlight sweeps the water: a bigger, faster boat than the usual patrols. COMMANDER INES VARRO on her bridge.*
⟨GAMEPLAY: stealth chase in fog; the player cannot outrun her and isn't meant to.⟩

*The searchlight finds the Lantern. Holds. Varro on the loudhailer:*
VARRO: Unregistered vessel. Heave to.
▸ **CHOICE: answer on the radio**
- **Silent** (say nothing) → `a1_varro_hail = silent`
- **Honest:** "This is Lantern Radio. I'm not armed. I'm not going to run." → `a1_varro_hail = honest`
- **Defiant:** "You'll have to catch me, Commander." → `a1_varro_hail = defiant`

*A long beat. The searchlight swings away, one degree at a time, as if by accident.*
VARRO *(loudhailer, to her own crew)*: Lost them in the fog. Bring her about.
*(The player should believe it was luck. Revealed in Act IV.)*
PELL *(if aboard)*: She had us. She had us cold.
WREN: Then why are we still here?

## 1.10 · REFIT I · THE LIGHTHOUSE · night of Day 12
*Amos and Pell raise a tall mast; a small radio studio is built into the wheelhouse; a lantern is hung at the bow. The name is lettered properly over Wren's hand-daubed coat. A shadow of MARIGOLD still shows under it.*
AMOS: Now they'll hear you on Kettle Isle without you having to row there.
⟨TUTORIAL: refits and range, GDD §7.5⟩
AMOS: And one more thing. Switch this on, and the nearest grey boat's searchlight and wireless go dark for a breath or two. Don't ask me where I learned to build it.
⟨TUTORIAL: the Jammer, fitted with Refit I, GDD §7.7⟩

## 1.11 · SUNDAY PAPERS · Day 7 and Day 14
*Templated (newspaper system, GDD §3.1). Example Day 14 headline slots:*
- Lead: *"REACH CALM AS COAST GUARD DISMISSES 'PIRATE SIGNALS'"*
- Poll box: Fisher's Reach Lantern / Iron Tide / undecided: `{poll_reach}`. A seat with too few Poll Watchers carries the "count at risk" stamp (GDD §4.7)
- If `a1_lena_recruit = proved`: a small advert on page 6: *"Nets mended. Truth by appointment."* (Lena's joke)

## 1.12 · ACT I ENDING · Day 14 · Episode 14: "Rumours of Pirate Signals"
*Night montage, wide aerial over the Reach. Wherever households have reached the lantern threshold (Art Bible: Returning Colour), a lantern lights in a window and the house regains its colour. The child's window from P.7 is lit, with a drawing of a boat taped to the glass.*

[RADIO] HALE: *(The address that closes Act I, heard at dawn after the night's regime turn, GDD §17.5: see `Hale_Address_Template.md`, Example A.)*

*Aboard the Lantern. Amos, Pell (if recruited), Lena (if recruited), Morse.*
AMOS: He said "rumours". Four years he's not had to say anything about anyone.
LENA *(if present)*: When a government denies something nobody asked about, print it on the front page.
WREN: Then we keep going.

### End-of-week stinger · FACT DESK, CAPITAL HARBOUR · the night of Day 14
*The Fact Desk opens tonight (GDD §6.4). A large office, empty desks being unpacked. One filing drawer is already full: every Rumour and Fabrication Lantern Radio has aired since Day 0. DR. ILSE MARR (40s) pins a typed transcript to the wall: Wren's first broadcast, the free line underlined in red (`a0_first_words`).*
MARR *(to an unseen clerk)*: Every word they say. Every night. Typed, dated, filed.
CLERK: To check whether it's true, Doctor?
MARR: To check whether it's *theirs*. *(beat)* I don't need them to confess. I only need them to keep talking.

*She switches off the lamp. On the wall above the transcript, an old faded poster: LANTERN RADIO — 1946. Nobody comments on it. (Act IV payoff.)*

**END OF ACT I.** Reel label: *Reel {n}: Day 14, Fisher's Reach.*

---

## Flags set in this draft
| Flag | Values | Used by |
|---|---|---|
| `a0_keepsake` | valve / none / frequency | P.7 line options |
| `a0_reason` | tobias / islands / duty | 1.1, Last Frequency |
| `a0_first_tone` | Hopeful / Angry / Solemn | Mirror Broadcast, Last Frequency |
| `a0_first_words` | slogan / microphone / light | Fact Desk stinger, Mirror Broadcast, Last Frequency |
| `lore_l3_seen` | bool | Rosa's later reveal |
| `a1_pell_recruit` | honest / blackmail / not_yet | Pell loyalty, *Family Business* |
| `a1_clue_teapot`, `a1_clue_notice` | bool | Tea Duel prepared answers |
| `a1_tea_outcome` | won / lost / leaked | Informant, Amos's line, Whisper's later scenes |
| `a1_tea_leak` | none / confession / name / safehouse / relay | Regime turn that night |
| `a1_informant` | bool | Patrol tips in Act I–II |
| `a1_knows_fact_desk` | bool | An early hint of the Fact Desk (it opens on Day 14); a line from Amos or Lena before the stinger |
| `a1_lena_recruit` | proved / pleaded / not_yet | Lena joins (lower exposure chance, GDD §6.4) |
| `a1_doran_respect` | earned / challenged / asked | Kettle Isle ferry, veterans' network |
| `a1_varro_hail` | silent / honest / defiant | Varro's Act IV persuasion |

## Writing-rule check (Bible §10.2)
- Wren: they/them, "Captain"; no gendered description. ✔
- The Friendly Questioning has two clues (1.5). ✔
- Broadcast lines short and speakable (P.7). ✔
- Hale's Day 14 address responds to the player's act (template slots). ✔
- Theme line used once (P.5). ✔
- No violence: arrests, a broken radio, a cell, a chase. Nobody is hurt. ✔
