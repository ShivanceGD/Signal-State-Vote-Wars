# SIGNAL STATE — Director's Cut GDD

> **What this is:** [GDD 06](06_PC_Flagship_GDD.md) rewritten through an *auteur director's lens*: cinematic storytelling, one theme carried through every system, a stealth sandbox with many solutions, absolute non-violence, playful fourth-wall tricks and obsessive detail. These are design ideas associated with directors such as Hideo Kojima. This document is **not** written or endorsed by him or his studio, does not use his name or brand, and borrows no characters, mechanics or content from any existing game. **Signal State is an original game.**
>
> Where this document is silent, GDD 06 still applies (numbers, opinion simulation, War Room actions, tech stack, store plan). [Story.md](../Story.md) will need a pass to match the new twists in §3.

---

## 0. Director's statement

**A voice outlives the person who speaks.** Everything in this game is about that sentence.
- An empire can be built on a voice, which is how Hale rules.
- A person can be taken away while their voice keeps working, which is what custody does to Wren.
- A voice can be copied, twisted and turned against its owner, which is what the regime does.
- And a voice can be passed on, which is what the ending asks the *player* to do.

GDD 06 was a strong strategy RPG. This version turns it into a **work with a single point of view**, where every system, scene and menu says the same thing. When a feature doesn't serve the theme, it goes. When a detail does, we obsess over it.

### The three movements
The game is structured like a piece of music in three movements, and each act belongs to one:

| Movement | Acts | Theme | What the player learns |
|---|---|---|---|
| **I. VOICE** | Prologue, Act I | Finding the courage to speak | Words change people |
| **II. SILENCE** | Acts II–III | What happens when you're silenced: custody, jamming, fear | Silence is also a message; the regime's weapon is taking time and speech away |
| **III. ECHO** | Act IV, Epilogue | Your words return to you, changed: copied, misquoted, inherited | You are responsible for what your voice becomes after it leaves you |

### What changes from GDD 06
| Area | GDD 06 | Director's Cut |
|---|---|---|
| Framing | A straight campaign | **"The Lantern Tapes":** a 1948 radio serial, rebuilt from recovered tapes 60 years later (§2) |
| Story | Underdog vs regime | Adds a **legacy mystery**: Wren is LANTERN-**7**, so what happened to the first six? (§3) |
| Antagonists | Hale, Marr, Varro, Quill | Adds **the Chorus**: five regime specialists, each embodying an attack on speech, each a unique non-violent duel (§5) |
| Wren's voice | An abstract stat | **A physical voice:** it gets tired, hoarse, cold, shaky after interrogations; tea and honey restore it (§4.1) |
| Input | Keyboard, mouse, gamepad | Adds optional **Microphone Mode:** your real voice's loudness and silences shape broadcasts and stealth (§4.2) |
| Silence | Nothing happens | **Radio Silence is a tactic:** going quiet builds anticipation, or panic (§4.3) |
| Stealth | Patrols, searchlights | A **sound and tide sandbox:** tides reshape channels, dogs and gulls give you away, false flags, the fishing fleet as cover (§4.4) |
| Meta | None | The regime "notices" reloads, the title screen changes with the story, and the final broadcast is addressed to the player (§6) |
| Presentation | Telegram briefings | Episodes with cold opens, "Previously on Lantern Radio", opening credits during play, a late title card (§7) |
| Detail | Standard | A **detail list** of small things nobody asked for (§8) |

---

## 1. Overview

| | |
|---|---|
| **Title** | **SIGNAL STATE** |
| **Coined genre** | **Tactical Broadcast Drama:** a stealth-strategy RPG where your only weapon is your voice |
| **Tagline** | *They have the guns. You have a voice.* |
| **Second tagline** (teasers) | *A voice outlives the speaker.* |
| **Platform** | PC (Steam, GOG, itch.io); Steam Deck Verified |
| **Engine** | Unity 6 (6000.3), URP, fully 3D |
| **Length** | 20–25 h main story; 35 h+ completionist |
| **Price** | $29.99 (−10% at launch); Director's Edition $39.99 (soundtrack, *Lantern Tapes* prequel audio drama, art book) |
| **Rating target** | PEGI 12 / ESRB T |
| **Non-violence** | **Absolute.** Wren never harms anyone. Patrol boats are never sunk; they are evaded, delayed, jammed, persuaded or embarrassed |

---

## 2. The frame: "The Lantern Tapes"

### 2.1 The frame story
- **2008, the Halvern Isles National Sound Archive.** An archivist (only their hands, their tape machine and their voice are ever shown) receives a crate of **reel-to-reel tapes** found walled up inside the old lighthouse.
- The tapes are the complete recordings of **Lantern Radio, 1948**: every broadcast and every War Room conversation, recorded by Amos "for history".
- **The player is playing those tapes.** Each in-game day is an **episode**, and loading a save is "threading a reel".
- **The archivist** comments at the start and end of some episodes: dry, curious, and increasingly moved.
- **Reveal** (Epilogue): the archivist's voice, older, is **Tobias**. Or, in some endings, **Wren**. Who survived to sit at that desk depends on how the player played.

### 2.2 Radio-serial structure
| Element | Use |
|---|---|
| **Cold open** | Each act opens on a playable 1–3 minute scene *before* any title or menu |
| **"Previously on Lantern Radio…"** | A 20–40 second recap built **from the player's own choices** that week, voiced by the archivist |
| **Episode title cards** | Each in-game day has a title (e.g. *Episode 14: "Tea With a Stranger"*), stamped onto the screen like a reel label |
| **Opening credits** | Roll **during the first playable sail**: names appear on the water, on buoys and on the lighthouse beam |
| **The title card** | **SIGNAL STATE** appears only after the prologue, about 25 minutes in, at the moment the first window lights up |
| **End-of-week stingers** | A short scene after the Sunday newspaper, showing the regime planning the next gambit, so the player knows more than Wren |
| **Tape damage** | Rarely, a reel is damaged: a scene plays with missing audio, and the player must reconstruct what was said from other evidence (an optional mystery layer) |

---

## 3. Story: the changes

The world, factions and 60-day structure from Story.md and GDD 06 stay. The Director's Cut adds **three layers of secrets**.

### 3.1 The legacy mystery: LANTERN-1 to LANTERN-6
- Wren's call sign is LANTERN-**7**. Early on, nobody explains why.
- Amos's eight optional **ghost signals** become a **main mystery thread**: recordings of six earlier pirate broadcasters, all caught, all silenced.
  | Call sign | What happened to them | Found in |
  |---|---|---|
  | LANTERN-1 | *Became the Fact Desk* (see 3.2) | Act IV reveal |
  | LANTERN-2 | Disappeared in custody; their cellmate is still in prison | Custody (Act II) |
  | LANTERN-3 | Gave up, now a café owner who serves Wren coffee every day in the Reach | Act I, hidden in plain sight |
  | LANTERN-4 | Exposed for a lie, and the movement collapsed with them | Saltmarsh wreck |
  | LANTERN-5 | Took the Amnesty Offer and has said nothing since | Saltmarsh monastery |
  | LANTERN-6 | Their last broadcast was cut off mid-sentence; Wren can finish it | Capital radio tower |
- Each earlier Lantern is a **mirror of a choice the player can make**: giving up, lying, taking the deal, being broken by custody. The player meets their own possible futures.

### 3.2 The voices behind the regime
- **Dr. Ilse Marr is LANTERN-1.** She was the first pirate broadcaster, in 1946. After eleven months in custody she came out believing that people don't want truth, they want a voice that sounds sure. Hale gave her the Fact Desk.
  - Her final duel (§5) is built from **the player's own past broadcasts**.
- **Amos wrote Hale's wartime speeches.** The voice that held the Isles together during the war, the one that made Hale a hero, was Amos's writing. Lantern Radio is Amos's attempt to undo his own masterpiece.
- **Hale has no voice.** A wartime injury left him able only to whisper. The famous voice on the nightly addresses is **an actor, the Anthem** (§5). The regime is literally a voice without a man.
  - In Act IV, Wren meets the real Hale in the silent radio tower: an old man who can only whisper. The player chooses whether to broadcast that whisper to the nation.

### 3.3 Character changes
| Character | Change |
|---|---|
| **Wren** | Still they/them and still the player's projection, but now with a physical voice the game tracks (§4.1). After each custody, Wren's appearance shows it (unshaven, tired eyes, a borrowed coat) |
| **Calder** | Her arc becomes a quiet mirror of Marr's: a principled voice getting closer to power |
| **Varro** | The **honourable rival.** Every encounter with her is a **cat-and-mouse duel with mutual respect**. She has her own radio frequency and occasionally speaks to Wren directly, never threatening, only observing |
| **Tobias** | Becomes the possible **archivist** of the frame story |
| **New: Morse** | The lighthouse cat. Sleeps on the warm transmitter. Sometimes she steps on the Composer and adds a random card (a joke that occasionally helps). Can be petted. She has an ending slide |

### 3.4 Endings
The 5 headline endings stay (Story.md §7). Added:
- **Ending variants by archivist:** who narrates the frame in 2008 (Tobias, Wren, Lena, or *nobody*, where the tapes play unexplained).
- **The final broadcast is addressed to the player.** In every ending, the last 60 seconds of tape are Wren speaking past the archivist to *whoever is listening*: what they did with the voice they were given, and what they'll do with their own. **No camera, no image, just the tape reel turning.** Then silence. Then credits.
- **Post-credits:** the main menu becomes the archive desk. A new reel is labelled with **the player's save name** and today's date.

---

## 4. Gameplay: the Director's Cut systems

### 4.1 Wren's voice (a physical resource)
- **Voice** (0–100) is spent by speaking: broadcasts (Short 8, Standard 15, Long 30), dialogue checks that need conviction (5–15), interrogation duels, rallies (25).
- **Low Voice:**
  - Below 40, broadcasts lose clarity (−20% impact) and the audio gets **audibly hoarse** (separate voice-actor takes).
  - Below 15, Long broadcasts are impossible and some interrogation answers can't be spoken.
- **Recovery:**
  - sleep (+60 per night)
  - **tea with honey** (+15; must be bought or gifted)
  - rest days (Lie Low: +100)
  - **Cold weather and storms** recover more slowly.
- **Shaken:** after an interrogation, Wren's voice is **Shaken** for a day. Lines come out less sure (−10% VoiceTrust) unless the player spends a scene recovering: Amos's fishing trip, a talk with Tobias, petting Morse.
- **Why this matters:** the voice is the weapon, so it has weight, cost and fragility. Overusing it is a real strategic choice.

### 4.2 Microphone Mode (optional, off by default)
For players who want it, **their own voice becomes part of the input.** Everything is processed **on the device only**. **Nothing is recorded, stored or sent anywhere.** It is fully optional, with an equivalent button for everything.
| Use | What is measured | Effect |
|---|---|---|
| **Going on air** | The player says anything to open the broadcast | Diegetic "ON AIR" moment |
| **Whispering near patrols** | Low loudness while near a patrol | Broadcast heat −30% (a quiet broadcast is harder to triangulate) |
| **Raising your voice at a rally** | High loudness, sustained | Rally effect +15% |
| **Keeping silent during an inspection** | No input for 10 s while soldiers search the boat | Searches end faster; speaking (or pressing a key) breaks the silence |
| **Interrogation pauses** | How long the player waits before answering | Long, calm pauses build Composure; rushed answers lose it |
- **Technical:** Unity `Microphone` API; loudness (RMS) and silence detection only. No speech recognition in the base game. A settings toggle, a calibration screen and a clear privacy explanation are required.
- **Accessibility:** every Microphone Mode action has a keyboard, mouse and gamepad equivalent. Players who can't or don't want to use a mic lose nothing.

### 4.3 Radio Silence (silence as a tactic)
- Not broadcasting for 1–2 days after a strong broadcast builds **Anticipation** in districts that heard it: the next broadcast there gets **×1.3 impact**.
- After **3 or more days of silence**, **Rumours of Capture** spread: fear +5 per day, and the regime's state radio announces Wren's "arrest" (true or not).
- **Custody forces silence.** Whether the islanders keep the lanterns lit while Wren is away depends on how much Trust was built before. Some households light their lanterns *in protest*, which is a moving, systemic moment.
- **The Echo gambit** (§5) exploits silence: when Wren goes quiet, the fake Lantern fills the space.

### 4.4 The stealth sandbox (sound, tide, disguise)
Every patrol situation should have **at least four solutions**:
| Tool | How it works |
|---|---|
| **Tides** | A real tide cycle (about every 6 in-game hours) opens and closes shallow channels; low tide opens shortcuts through reefs but exposes mines |
| **Sound** | Engine noise, radio volume, **dogs barking on shore, gulls taking off, church bells**. Animals reveal you; bells mask you for 8 s |
| **The fishing fleet** | At dawn and dusk, fishing boats leave port. Sail among them with lights off to blend in |
| **False flags** | Fly an Iron Tide pennant: fools distant patrols, fails up close, and is "spotted" if a Chorus agent is near |
| **Lights** | Running dark at night means you're harder to see, and more likely to hit a reef |
| **Fog and rain** | Vision down, sound down; storms hide you but break the transmitter |
| **Distractions** | Drop a lit lantern on a buoy (decoy), fire a flare at an empty cove, broadcast a fake distress call from a relay (−Integrity: it's a lie) |
| **Persuasion** | A patrol crew from a town you've won may **look the other way** (if the crew's home town has support > 40) |
| **Waiting** | Patrols have routines, shift changes and tea breaks. Patience is a tool |
- **No alarms, no combat.** Being seen starts a chase; being caught means custody. Nothing ever explodes.

### 4.5 Kept from GDD 06 (with changes)
| System | Status |
|---|---|
| Broadcast Composer (GDD 06 §3.3) | **Kept.** Adds the Voice cost, the **Echo effect** (quotes mutate as they spread, §4.6) and **Morse's random card** |
| Signal heat and DF boats (§3.4) | Kept; the Static (§5) is the DF boss |
| War Room (§3.5) | Kept. Adds **Listener Letters:** households write in, giving quests, clues and some very funny complaints |
| Awareness (§3.6) | Kept |
| Gambits (§3.7) | **Kept and connected to the Chorus:** each Chorus agent owns 2–4 gambits, so surprises have a face |
| Opinion simulation (§4) | Kept |
| Skills and companions (§5) | Kept. Adds Morse (not a companion, but she has opinions) |

### 4.6 The Echo effect (your words, changed)
- Every broadcast line the player airs is stored as a **Quote**.
- As rumours spread through the simulation (GDD 06 §4.2), each Quote has a chance to **mutate** at each step, telephone-style: exaggerated, missing context, or merged with another Quote.
- Mutated Quotes:
  - come back in the **Sunday newspaper**,
  - are used by Marr's Fact Desk ("Lantern Radio said the Admiral *drowned* fishermen"),
  - and are heard from islanders in towns, quoting Wren wrongly. The player can correct them in dialogue.
- **This makes the theme playable:** your voice, once it leaves you, isn't yours anymore.

---

## 5. The Chorus: the regime's voice unit, and the duels

Marr leads five specialists, each a living attack on speech. **Every encounter is a duel with its own mechanics. None involves violence.**

| Agent | Who they are | Gambits they run | The duel |
|---|---|---|---|
| **The Whisper** | A gentle, grey-haired interrogator who pours tea and remembers every name | Friendly Questioning, Fake Interrogation, The Missing Day | **The Tea Duel** (Act I and II): an interrogation where the **tea's temperature is the timer**. As it cools, Pressure rises. Lies told here come back later as "confessions" |
| **The Echo** | An impressionist who can copy any voice after hearing it for 60 seconds | The Double, Influencer Turned | **The Mirror Broadcast** (Act II): the fake Lantern copies your next broadcast with one twist. To expose it, you must say something **only the real Lantern knows**: memories and evidence from earlier conversations. Then you trace his transmitter through the fog |
| **The Censor** | A radio engineer who believes silence is mercy | Radio Blackout, Quarantine | **The Storm Mast** (Act III): a storm, a relay tower, and a jammer that eats your words. The broadcast must be split across frequency bands in fragments, hopping as he follows, so that listeners can piece the message together |
| **The Static** | A blind DF officer in a silent electric launch who hears everything | The Tail, Sting Operation | **The Quiet Marsh** (Act III): a sound-stealth chase through a minefield at night. Mask your engine with frogs, rain, the monastery bell and tides. If you make a sound, he turns toward it |
| **The Anthem** | The actor whose voice the nation thinks is Hale | Snap Election, Postponement | **The Live Debate** (Act IV): you hijack the state radio during his address. It becomes a **live debate on air**, with the opinion of the **whole nation** moving in real time. Your Composer cards and your Voice are your ammunition. **Truth cards gain power the longer the debate lasts; Lie cards are strong early but the Anthem can call them out** |
| **Marr (LANTERN-1)** | The first Lantern | Mole in the Crew, Show Trial | **The Last Frequency** (finale): both of you on air at once, on neighbouring frequencies. **Her arguments are built from the player's own broadcast history** (exposed lies, mutated Quotes, promises broken). Your answers can only use what you've actually done |

**And the real Hale:** not a duel. A **quiet scene in the silent tower** with a whispering old man. There are no meters on screen. The player decides whether to put the microphone in front of him.

**Varro** stays separate from the Chorus: an honourable rival, not part of the regime's dirty work. Her encounters are pure stealth chases where both sides play fair.

---

## 6. Fourth-wall touches (used sparingly)
These must **never punish** the player or collect data. They are flavour, and every one can be turned off in Settings ("Archive Mode: Plain").

| Touch | What happens |
|---|---|
| **The Fact Desk notices reloads** | Exposure checks are seeded (GDD 06 §12.2), so reloading doesn't change them. If the player reloads several times around a lie, Marr's next rebuttal includes a line like *"Some people think they can take back what they said. Tape doesn't work that way."* (no penalty) |
| **The title screen changes** | The main menu is the lighthouse; during custody it shows the empty desk and Morse waiting; if The Echo wins a district, the menu radio plays *his* broadcast |
| **The archivist talks to the player** | Rare, careful moments when the frame narrator seems to hear the player pause the tape ("Take your time. They didn't have any.") |
| **Save names** | Saves are labelled as reels: *Reel 23: Day 31, Saltmarsh* |
| **The final broadcast** | Addressed to the listener, meaning the player (§3.4) |
| **The credits** | Roll as a radio programme's end announcement, with a "listener thanks" list that includes the player's Steam display name *only if* they opt in at that moment |

---

## 7. Cinematic presentation
- **Camera language:**
  - Long, unbroken takes during set pieces.
  - Close-ups of hands on the radio dial, lips on the microphone and **steam rising from tea**.
  - At sea, the 3D diorama camera from the Art Bible, which **slowly sinks to water level** during tense moments.
- **Real-time cutscenes** using the game engine (no pre-rendered video), so Wren's boat, scars and souvenirs always appear.
- **Cutscene budget:** about 3 hours in total; every scene is skippable, and players can pause and rewind with tape controls.
- **Cast:** about 20 voiced roles; aim for **2–3 recognisable actors** for Hale/the Anthem, Marr and Amos (budget- or publisher-dependent), plus experienced **radio-drama actors** for the rest. Voice is the theme, so voice acting is the most important asset in the game.
- **Music:**
  - An **original vocal theme song**, a 1940s-style ballad, plays over the late title card.
  - In-world radio stations (a weather report, a cookery show, a music station whose DJ is secretly sympathetic) play original songs and jingles.

---

## 8. The detail list (things nobody asked for)
Small touches that show care. Each takes a day or less; aim for **40 or more** at launch.
1. Rain on the microphone makes the broadcast crackle.
2. Wren's breath fogs on cold nights when speaking.
3. Dogs on shore bark at the boat at night; in towns you've won, they wag their tails.
4. Children in won towns play *"Lantern and Grey Boats"* in the street.
5. Iron Tide posters get **lanterns drawn on them** in won towns.
6. Islanders give Wren small gifts (a scarf, a carved gull, a jar of honey) that **hang in the boat's cabin** for the rest of the game.
7. After custody, Wren's stubble grows; it is shaved off the next morning only if they visit the barber (who is an influencer).
8. The tea in an interrogation actually cools, and the steam fades.
9. The Sunday newspaper's crossword contains a hidden code (a side quest).
10. Song requests on the sympathetic DJ's show carry coded messages.
11. Morse the cat follows the warmest object in the lighthouse: the transmitter, the stove, Amos.
12. The boat collects scratches, patches and paint repairs that are never reset.
13. Wren's hands shake on the dial after an interrogation (an animation layer).
14. Fishermen hum your broadcast slogans while working, but only the lines you actually aired.
15. Hale's actor occasionally coughs live on air, a clue to §3.2.
16. Mines you mark are avoided by fishermen afterwards, and a slide in the epilogue thanks you.
17. The radio dial lets you scroll through every station at any time, and each one is always "live".
18. Lighthouse beam timing is the same as the real-world Morse code for "LANTERN".
19. Listener letters arrive with the handwriting of their household (a font set per voter type).
20. If you never lie in the whole game, the final tape reel label is stamped "UNEDITED".
…(the list continues in production; add to it every sprint.)

---

## 9. Marketing (as a work of authorship)
| Beat | Idea |
|---|---|
| **Teaser 1** (−18 months) | 60 seconds of black screen, radio static, a lighthouse beam, one whispered line: *"Is anyone listening?"* Title only at the very end |
| **ARG** | A web page streaming **"Lantern Radio"**, short in-world audio broadcasts released weekly. Coded messages lead to concept art and the LANTERN-1 to -6 mystery |
| **Audio drama prequel** | *The Lantern Tapes*: a 6-episode podcast about LANTERN-1 to -6. Doubles as marketing and as part of the Director's Edition |
| **Reveal trailer** (−12 months) | Gameplay plus the Steam page; the tagline *"They have the guns. You have a voice."* |
| **Next Fest demo** | Prologue + Act I, ending on The Whisper's first Tea Duel and a sudden cut to static |
| **Launch trailer** | Built around the theme song and the line *"A voice outlives the speaker."* |
- **Never show** the twists (Marr = LANTERN-1, Hale's lost voice, the archivist) in any marketing.

---

## 10. Technical additions to GDD 06
| System | Notes |
|---|---|
| `VoiceResource` | Wren's Voice meter, hoarse and shaken states; picks which voice-actor take plays |
| `MicInputService` | Optional; Unity `Microphone`; RMS loudness and silence detection on the device; never writes audio to disk; calibration screen |
| `SilenceTracker` | Anticipation and Rumours of Capture per district |
| `QuoteEcho` | Stores aired Quotes; mutation per spread step (exaggerate, cut context, merge); feeds the newspaper, NPCs and the Fact Desk |
| `ChorusDirector` | Each agent's gambits and duel triggers, linked to the `GambitDirector` |
| `DuelFramework` | Shared base for the Tea Duel, Mirror Broadcast, Storm Mast, Quiet Marsh, Live Debate and Last Frequency |
| `LiveDebate` | Real-time national opinion meter driven by `OpinionSim`, sped up for the scene |
| `BroadcastHistory` | Log of every broadcast, lie, exposure and promise. Used by Marr's final duel, the archivist's recaps and the "UNEDITED" label |
| `EpisodeFramer` | Cold opens, "Previously on" recaps from saved choices, episode titles, tape-damage scenes |
| `MetaTouches` | Title-screen variants, reload notice lines, save naming; one toggle turns all of it off |
| `TideSystem` | Tide height drives which channels and reefs are passable |
| `SoundStealth` | Sound events (engine, radio, animals, bells) and how far patrols hear them; masking zones |

**Privacy rule:** Microphone Mode and the meta touches **never** collect, store or send personal data. The only opt-in exception is putting the player's Steam display name in the credits, and that is used locally only.

---

## 11. Production impact (honest)
The Director's Cut **adds about 4–6 months** to GDD 06's plan (about 32–39 months in total with a core team of 3–4). Priorities:

| Priority | Feature |
|---|---|
| **Essential** (the identity) | Voice resource, Radio Silence, the frame story and episode structure, the LANTERN-1 to -6 mystery, the Whisper's Tea Duel, The Echo, the Live Debate, Marr's Last Frequency, the final broadcast to the player |
| **Important** | The Static and the Censor duels, the Echo effect on quotes, the tide and sound sandbox, the detail list (40 items), listener letters |
| **Ambitious** (cut first) | Microphone Mode, tape-damage scenes, the ARG, the audio-drama prequel, recognisable actors, title-screen variants |

**Vertical slice** (6 months): Prologue + Act I with the frame story, cold open, late title card, The Whisper's Tea Duel, the voice resource, Radio Silence and 15 detail-list items. This is the build that has to make people say *"I've never played anything like this."*

---

## 12. Store copy (Director's Cut)
- **Short description:**
  > 1948. One party owns the radio. You have a fishing boat, a stolen transmitter, sixty days, and a voice. In this tactical broadcast drama, every word you speak can light up an island, or be turned against you.
- **Feature bullets:**
  - **Your voice is your only weapon.** Write broadcasts, win hearts, and protect the one thing they can't confiscate, until they find a way.
  - **A regime that fights with silence:** interrogations over cooling tea, false arrests, jammed frequencies and a fake voice that sounds just like yours.
  - **Duels without violence:** outwit a blind signal hunter, out-argue the nation's most famous voice live on air, and face the woman who was Lantern before you.
  - **A living archipelago:** tides, fog, gulls, dogs, fishing fleets and searchlights; every patrol has a dozen ways around it.
  - **Your words echo:** quotes spread, mutate and come back to haunt you.
  - **The Lantern Tapes:** a story told across sixty days of recovered radio reels, with an ending that speaks to *you*.
