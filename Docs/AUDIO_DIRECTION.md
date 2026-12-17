# SIGNAL STATE — Audio Direction

**Version 0.1 (Phase P0) · 2026-12-17**

> - **What this is:** the sound direction for the whole game: pillars, music, the radio chain, voice-over, ambience, stealth audio, UI sounds, the mix, accessibility, and the temporary-voice rules.
> - **Sources:** [GDD](SIGNAL_STATE_GDD.md) §6 (broadcasting, Voice), §7.1–7.4 (boat, sea, threats), §15 (accessibility), §17.5 (audio); [Art Bible](SIGNAL_STATE_ART_BIBLE.md) §1–2 (mood).
> - **Numbers:** gameplay numbers (Voice thresholds, Heat, masking times, ranges) live in the **GDD only**. This document points to the section; it never copies the number. Mix and loudness targets in §9 are audio specs and live here.
> - **Status:** direction, not final. Anything marked **Decision needed** goes to `Docs/ai/DECISIONS.md` once the user agrees.

---

## Contents
1. [Sound in one line](#1-sound-in-one-line)
2. [Pillars](#2-pillars)
3. [Music](#3-music)
4. [The radio: broadcast and receiver chain](#4-the-radio-broadcast-and-receiver-chain)
5. [Voice-over](#5-voice-over)
6. [Ambience, sea and weather](#6-ambience-sea-and-weather)
7. [Stealth audio](#7-stealth-audio)
8. [UI and frame-story sounds](#8-ui-and-frame-story-sounds)
9. [Mixing and loudness (PC)](#9-mixing-and-loudness-pc)
10. [Accessibility](#10-accessibility)
11. [Microphone Mode and privacy](#11-microphone-mode-and-privacy)
12. [Temporary voice plan (development only)](#12-temporary-voice-plan-development-only)
13. [Technical plan](#13-technical-plan)
14. [Audio by phase](#14-audio-by-phase)

---

## 1. Sound in one line
> **"A voice in the dark, carried over water."**

The Art Bible draws the Isles as a clear-line comic in which **colour is a vote** (Art Bible §1). The sound does the same with **voice**: the game starts nearly silent, full of state radio and wind, and fills with music, talk and song as people find their voice. By day the sea is calm and open. At night it is film noir: engine throbs, searchlight hum, a dog barking two islands away.

---

## 2. Pillars
| # | Pillar | What it means in practice |
|---|---|---|
| 1 | **1948 radio is the instrument** | Valve warmth, narrow bandwidth, static, heterodyne whistles, Bakelite switches, a ribbon microphone. Nothing sounds digital in the 1948 story. The only clean, modern sound is the 2008 archive frame (§8.3). |
| 2 | **The sea is the stage** | The water is always there: hull slap, rope creak, gulls, the engine's beat. The sea tells the player about weather, speed and danger before the HUD does. |
| 3 | **Silence is a mechanic** | Quiet is a choice with a cost and a reward: Radio Silence (GDD §6.6), sailing instead of motoring (§7.1), waiting for a bell (§7.4). The mix must make silence *felt*: ambience drops, the score stops, and the player leans in. |
| 4 | **Sound returns with the vote** | The audio twin of Returning Colour (Art Bible §4). Districts that lean toward the Lantern get more music from windows, more singing, more radios tuned to Lantern Radio. Afraid districts stay quiet; regime districts play only state radio. |
| 5 | **Every important sound is also seen** | No information is audio-only (Art Bible pillar 6, GDD §15). Every stealth sound, alert and cue has a visual partner (§10). |
| 6 | **No violence, in sound too** | No gunshots, explosions as weapons, blows or screams of pain. Threat is the searchlight hum, a megaphone, footsteps on a gangway, a cell door, a quiet question over tea. |

---

## 3. Music

### 3.1 Score overview (GDD §17.5)
- **Length and style:** the GDD sets the total running time. 1940s radio jazz, swing and noir, with **folk instruments per district**.
- **Original vocal theme song** over the late title card; it returns, re-arranged, at the end.
- **Adaptive layers:** **explore → suspicious → chase → on air** (GDD §17.5). Each district cue is written as stems that can be added or removed on the bar.
- **Returning Music:** the number of folk-instrument layers in a district grows with its average Support, the way colour does (Art Bible §4). A won district plays its full band; a lost one plays a single line.

### 3.2 Leitmotifs
| Motif | Character | First heard |
|---|---|---|
| **The Lantern** | A rising four-note figure that can be whistled, hummed or played on any instrument. The theme song is built from it | Prologue, the first broadcast |
| **The Iron Tide** | A brass march in a major key that sounds proud but never resolves. It "takes colour away": when it plays, other layers thin out | Hale's first address |
| **Hale's silence** | A held, breathy string harmonic with no melody: the real Hale who can only whisper | Hinted early; heard fully at the Silent Tower |
| **The Whisper** | A teacup-and-music-box waltz, gentle and wrong | The Tea Duel |
| **The Echo** | The Lantern motif played slightly out of tune, a beat late | Act II, the fake Lantern |

### 3.3 Music by act
| Section | Movement (GDD §3.1) | District palette | Direction |
|---|---|---|---|
| **Prologue: "Static"** | Voice | The Lighthouse | Almost no score. A detuned receiver, wind, an upright piano heard through a wall. The Lantern motif appears **once**, when the first window lights, under the late title card. |
| **Act I: The First Lantern** | Voice | Fisher's Reach | Hopeful folk: accordion, fiddle, a fishermen's work-song rhythm, guitar. Small ensembles. The theme grows from a whistle to a full verse by the end of the act. |
| **Act II: Iron and Smoke** | Silence | Foundry Bay | Industrial swing: muted brass, hammered metal percussion, double bass, dock call-and-response. The Iron Tide march is heard more often, louder. Strike scenes use voices only (no instruments). |
| **Act III: The Quiet Marsh** | Silence | The Saltmarsh | Sparse and slow: harmonium, low reeds, monastery chant (wordless or in an invented liturgy), long drones. Mines and fog bring the score down to near-silence. |
| **Act IV: Election Night** | Echo | Capital Harbour | Full noir jazz orchestra: strings, saxophone, piano, brushed drums. State radio is everywhere, so the Lantern motif must fight for space in the mix. |
| **Election Day** | Echo | All districts | Every district palette, layered by how each district leans. The theme in full. |
| **Count Night** | Echo | All | One sustained chord per declared seat; the chord's colour (major, minor, unresolved) follows who won it. The final cue depends on the headline ending (GDD §13). |

**Rules for the composer**
- Write cues as **stems** (rhythm, harmony, melody, folk layer, on-air layer) at a fixed tempo and key per cue, with clean loop points and 1-bar transitions.
- **No real anthems, real party songs or recognisable folk tunes** from a real country (fictional-world rule). Original melodies only.
- Instruments may be any real instruments; the **tunes and words** must be original.
- The theme song's lyrics follow the Bible Part 10 writing rules and use they/them for Wren if Wren is mentioned.

### 3.4 Diegetic music
- Radios, gramophones, a dance hall piano, dockworkers singing. Each source is a positional emitter (§4.4).
- When Lantern Radio is **off air**, radios in the world play state radio, a dance-band station or static, so the player hears the regime filling the silence.

---

## 4. The radio: broadcast and receiver chain
The radio is the game's main sound and its main mechanic. A broadcast passes through **three stages**; each stage has its own processing so the player can hear *where* the sound is.

### 4.1 Stage 1: the studio (inside the Lantern's wheelhouse)
What Wren hears while speaking. Close, dry, intimate.
- Ribbon-mic proximity: warm low-mids; a little boat-room reflection; the engine and water very low under the voice.
- Desk sounds: valve hum, switch clunks, the needle of the level meter, a teacup on the desk.

### 4.2 Stage 2: the transmitter (what goes out)
Applied to Wren's voice, the music bed and any local voices or recordings:
1. **High-pass and low-pass:** an AM-broadcast band shape (roughly telephone-plus: thin bass, no air).
2. **Valve saturation:** soft, warm harmonic distortion.
3. **Broadcast compressor/limiter:** heavy, slow release: the "pumping" 1940s radio sound.
4. **Transmitter condition** (GDD §7.1): as the Transmitter meter falls, add hum, crackle and drop-outs. At zero there is no signal.
5. **Jamming** (the Censor) and **storm interference** (GDD §7.2): a separate interference bus (sweeping whistles, crashes of static) mixed on top.

### 4.3 Stage 3: the receiver (what a household hears)
Each radio in the world reproduces the transmitted signal with:
- **Clarity** at that house (GDD §6.1) driving the **static-to-signal ratio** and slow fading. Clarity 1 = clear; Clarity near 0 = mostly static with words breaking through.
- **Set character:** a small speaker resonance (cheap set, good set, café radio) chosen per emitter.
- **Room and distance:** normal 3D spatialisation, occlusion through walls and windows.

**Design rule:** the player can tell, *by ear alone*, roughly how well a district is receiving them, and the opinion lens shows the same information visually (§10).

### 4.4 Diegetic radio network (GDD §17.5)
- One **on-air bus** feeds every radio emitter in the world (Lantern Radio, Hale's addresses, other stations). Emitters do not each play their own copy of the voice file; they read the shared stream with their own Stage 3 processing.
- **Voice budget:** only the nearest radios play the full chain; distant ones fall back to a cheap filtered copy or are culled. Set the limit in the audio settings asset (§13).
- **Frequency hopping** (GDD §6.5): the tuning mini-game is heard as a real dial sweep through static and other stations. In automatic mode the sweep plays without input.

### 4.5 Hale's nightly addresses
- Played on state radio every night (GDD §17.5), through the same chain but with a **cleaner, more expensive** transmitter: full bass, a big hall reverb. The regime sounds rich; the Lantern sounds homemade.
- The voice is **the Anthem**, the actor who speaks for Hale (see the Bible's character list). The real Hale is a **whisper**, never processed for broadcast.

---

## 5. Voice-over

### 5.1 Scope (GDD §17.5)
- About 20 voiced characters and about 12,000 lines (the GDD is the source; update this table if it changes).
- **AI-designed voices ship** (decision 2026-12-18, §12). Each character has one voice designed from a written description; no cloning or imitation of any real person.
- English voice; other languages are subtitles only (GDD §2).

### 5.2 Wren's three takes
Wren's Voice is a physical resource (GDD §6.2). The player must *hear* it.
| Take | When it plays | Performance direction |
|---|---|---|
| **Healthy** | Voice above the hoarse threshold (GDD §6.2) | Warm, quick, confident; a natural "radio voice" on air and a looser voice off air |
| **Hoarse** | Voice below the hoarse threshold | Rough, breathy, shorter phrases, a swallow before long lines. Same words, same intent: Wren is tired, not defeated |
| **Shaken** | The day after an interrogation, unless the recovery scene was played (GDD §6.2) | Quieter, clipped, a fraction slower to answer; recovers mid-line when Wren finds their footing |

**Which lines get which takes** (planning estimate; confirm against the script in P1):
| Line group | Healthy | Hoarse | Shaken |
|---|---|---|---|
| Broadcast lines (Composer output, rallies) | ✔ | ✔ | ✔ |
| Main-story dialogue | ✔ | ✔ | Only scenes that can fall on a "shaken" day |
| Barks (sailing, stealth, reactions) | ✔ | ✔ | ✔ (short) |
| Cutscenes with a fixed state | One take, performed for that state | — | — |

**File naming:** `VO_<Character>_<Act>_<LineID>_<State>`, State = `N` (healthy), `H` (hoarse), `S` (shaken). If a take is missing, the game falls back `S → N` and `H → N` and logs a warning in development builds.

**Actor safety:** hoarseness is **performed, never real.** Record hoarse and shaken takes in short blocks at the end of a session, with breaks and water. Never ask an actor to damage their voice to sound tired. The voice director stops the session if the actor reports strain.

### 5.3 Voice design notes
These briefs now guide the AI voice designs (`Tools/audio/voice_designs.json`); they still apply if any role is later recorded by an actor.
General:
- Cast for **voice and acting first**. Radio-drama and stage experience is a plus: the game is about speaking to an audience.
- **Accents:** the Halvern Isles are fictional. Build an **invented accent family** with a dialect coach: one shared island base, small district colourings (Fisher's Reach softer, Foundry Bay clipped, Capital Harbour polished). Do not map villains or heroes onto a recognisable real-world regional accent.
- **No AI voice cloning** of any actor, for any reason, without a separate written consent and payment. Any voice agreement must say this explicitly.

| Character | Notes for the casting call |
|---|---|
| **Wren** (they/them) | The lead. Mid-range, warm, witty, able to carry a long broadcast monologue and to sound hopeful, angry and frightened. **Open to performers of any gender**; non-binary performers are encouraged to audition. The casting call describes the character, not a gender. The voice must also work hoarse and shaken (§5.2). |
| **Old Amos Brandt** | Elderly, gravelly, with the precise diction of a man who once wrote the nation's speeches. Tender with Wren. |
| **Pell** | A teenager. **Cast an adult who can sound young** (avoids child-performer rules and long recording schedules). Fast, cocky, hides fear. |
| **Lena** | Journalist. Crisp, sceptical, dry humour. |
| **Mags** | Dock organiser. Big projection for rallies; warm and blunt in private. |
| **Tobias** | Wren's younger brother; idealistic; the "second voice" on air must sit well beside Wren's. Cast after Wren, and audition them together. |
| **Commander Varro** (she) | Controlled, exact, never raises her voice. Must be able to turn. |
| **The Whisper** | A gentle, grey-haired interrogator. Kindness is the threat. Soft, slow, never cruel in tone. |
| **The Anthem** | The actor who voices Hale on state radio. A rich, booming 1940s orator. |
| **Admiral Corvan Hale** (real voice) | Whisper only. A separate performer from the Anthem is recommended; keep the casting quiet (it is a story secret). |
| **Senator Iris Calder** | Polished politician whose warmth slowly sounds rehearsed. |
| **Harbourmaster Quill** | Friendly to everyone, loyal to no one. |
| **Brother Anselm** | Calm, low, unhurried. |
| **The Echo** | Imitates Wren's cadence. **A human performance**, never a synthetic copy of Wren's actor. Cast after Wren. |
| **Marr** | A story secret (Bible): cast under an alias in the casting call. |
| Others (the Censor, influencers, townsfolk, patrol crews) | A small pool of versatile actors covering several roles each. |

**Secrets in casting:** casting calls and contracts must not reveal the "never reveal" story secrets (GDD §22). Use cover descriptions and an NDA.

### 5.4 Recording specs
- 48 kHz / 24-bit WAV, mono, dry (no reverb, no radio processing: all of that is done in the game, §4).
- Consistent microphone and room per character across sessions; record the session setup so pickups match.
- One take file per line per state; script lock per act before recording (Production Roadmap P3).

---

## 6. Ambience, sea and weather

### 6.1 The Lantern (GDD §7.1)
| Sound | Behaviour |
|---|---|
| **Engine** | A diesel beat whose pitch and loudness follow the throttle levels (Drift · Slow · Cruise · Full). Loud enough at Full that the player *feels* it is giving them away. |
| **Sail** | Raising the sail: rope, canvas, a block creak. Under sail, the engine sound is gone and the world gets louder: water, wind in the rigging, distant shore sounds. This contrast teaches the stealth value of the sail. |
| **Wind pennant** | Flapping speed follows wind strength (an audio partner to the visual pennant). |
| **Hull** | Water slap varies with speed and sea state. Below the low-Hull threshold (GDD §7.1): a slow leak drip and a heavier, sluggish slap. |
| **Spaces** | Wheelhouse (radio hum, glass), cabin (stove tick, kettle, the cat Morse), engine room (loud, oily), hold (hollow). |
| **Crew stations** (GDD §7.1a) | Each companion at a station has quiet idle sounds and short barks (Pell calling a reef, Amos swearing mildly at the engine). |

### 6.2 The sea and the shore
- **Open water:** swell, wind, occasional distant gulls.
- **Near shore:** surf on rocks, harbour clanks, voices, radios (§4.4), dogs, children, church bells on the hour.
- **Day vs night:** day is open and busy; night is sparse (curfew), with searchlight hum, patrol engines and the odd shutter closing.
- **Returning sound** (Pillar 4): as a town's Support rises, add music from windows, singing, more radios tuned to Lantern Radio. Afraid towns are quiet; regime-held towns play state radio from loudspeakers.

### 6.3 Weather (GDD §7.2)
| Weather | Sound |
|---|---|
| **Calm** | Full detail; the sea is gentle. |
| **Fog** | Distant sounds are muffled and blurred (low-pass by distance); foghorns; nearby sounds feel very close. Fog reduces vision for everyone, so sound becomes the main sense. |
| **Rain** | Rain on canvas, deck and water masks other sounds; the GDD's rain noise reduction (§7.2) is *heard* as rain covering the engine. |
| **Storm** | Wind roar, heavy hull impacts, rigging strain, radio interference on the on-air bus (§4.2). Thunder is allowed (it is weather, not violence). |
| **Tides** | Low tide: exposed mud, birds feeding, water running in channels. High tide: fuller water slap. |

---

## 7. Stealth audio
Sound is a stealth tool both ways: the player hears threats, and threats hear the player (GDD §7.3–7.4).

### 7.1 Sounds that give Wren away
| Source | Audio design | Visual partner |
|---|---|---|
| **Engine noise ring** (GDD §7.1) | The ring's size follows the throttle; the engine sound gets harder and louder with it. Seamanship and Silent Gear soften the tone, not only the radius | The faint ring on the water |
| **Dogs on shore** (GDD §7.4) | A dog notices: a low growl, then barking that carries across water. The bark is spatialised so the player can find the dog | A bark icon at the dog's position, and a pulse on the noise ring |
| **Gulls** (GDD §7.4) | A flock lifts off with loud cries when the boat passes too close | Gull icon over the flock |
| **Broadcasting** (Heat, GDD §6.5) | On the studio monitor, rising Heat is heard as a faint, growing direction-finder tick under Wren's voice | The Heat meter |

### 7.2 Sounds that hide Wren
| Source | Audio design | Visual partner |
|---|---|---|
| **Church bells** (GDD §7.4) | A clear, loud peal that ducks every other sound. While it rings, patrols cannot hear the engine; the masking window length is in the GDD | A bell icon with a draining timer ring |
| **Rain and storm** (GDD §7.2) | Rain masks the engine (§6.3) | Weather icon; smaller noise ring |
| **The fishing fleet** (GDD §7.4) | Many engines at dawn and dusk; Wren's engine blends into the chorus | Fleet zone outline |
| **Sail** | No engine at all (§6.1) | No noise ring |

### 7.3 Threat audio
| Threat (GDD §7.3) | Sound |
|---|---|
| **Patrol cutter** | Its own engine signature (deeper, steadier than the Lantern). State changes have stingers: **Patrol** (none) → **Suspicious** (a megaphone call, a short rising brass note) → **Chase** (the chase music layer, an engine surge, a bell-like alarm on the cutter) → **Lost** (the engine settles, a muttered order) |
| **Searchlights** | A carbon-arc hum and a shutter clack when a beam turns. The hum gets louder as the cone nears |
| **DF boats** | A loop-antenna whine that rises while Wren is on air. They never "see" Wren, so they have no Suspicious stinger |
| **Sea mines** | A soft chain clink and a hollow knock against the hull when close (no explosion sounds; a touch damages the hull with a heavy *thud* and a grinding scrape) |
| **Seize meter** (GDD §7.3) | A rising tone tied to the meter, plus Wren's breathing. Stops instantly if Wren escapes |
| **Custody** (GDD §10.6) | A cell door, footsteps, a ticking clock, then near-silence. The interrogation room is dry and close; the Whisper's teacup is the loudest sound in it |

### 7.4 Music and stealth
- The **suspicious** and **chase** layers come in only on a state change (§3.1), never on a timer.
- When the player chooses to wait, sail or drift in silence, the score drops to a single sustained note or nothing (Pillar 3).

---

## 8. UI and frame-story sounds

### 8.1 Style
**Physical 1940s objects, never modern beeps.** Every UI sound comes from something Wren could touch: Bakelite switches, paper, a pencil, a typewriter, a teacup, a tuning dial.

### 8.2 Key UI sounds
| Screen | Sounds |
|---|---|
| **Broadcast Composer** (GDD §6.1) | Card slide and drop into a slot; a different "material" per card type (Facts: typed paper; Testimonies: tape reel; Rumours: a whisper of paper; Fabrications: a slightly wrong, hollow tone the player learns to distrust). "On air": a heavy switch, the ON AIR lamp's buzz, then silence before the first word |
| **Preview map** | A soft pencil scratch as ranges appear |
| **War Room** (GDD §9) | Chalk, map pins, a kettle; the regime's turn is heard as a distant teleprinter |
| **Sunday newspaper** (GDD §9.3) | Paper unfolding, the press thump |
| **Lantern lit** | A match strike and a warm, low chime. It must be the most satisfying sound in the game: it is the score going up |
| **Lantern out** | The flame guttering; a low, falling tone |
| **Integrity, Voice, Heat changes** | Short, quiet, distinct cues (a pen stroke, a breath, a static tick). Always paired with a visual change |
| **Menus** | Paper and switch sounds, low and short; no sound on hover by default (option to enable for screen-reader-style navigation) |

### 8.3 The Lantern Tapes frame (GDD §17.1)
- **2008 archive:** the only modern, clean audio in the game: a quiet archive room, a reel-to-reel machine, the archivist's voice.
- **Saves are reels:** saving plays a reel-change sound; loading plays a tape threading and a short leader hiss.
- **Cinematics** use tape transport sounds for pause and rewind (GDD §17.2).
- **"Previously on Lantern Radio…"** recaps use a tape-splice cut between clips.
- **Tape damage** scenes (optional mystery): drop-outs, warble and missing audio that the player reconstructs. The damaged audio must still be subtitled as "[audio missing]" so deaf and hard-of-hearing players can play the mystery.

---

## 9. Mixing and loudness (PC)

### 9.1 Mix priority (highest first)
1. Dialogue and Wren's on-air voice
2. Critical gameplay cues (Seize meter, patrol state stingers, bell masking, lantern lit/out)
3. Diegetic radio (other stations, Hale)
4. Music
5. Ambience and weather
6. UI

Higher groups **duck** lower groups by a small amount (sidechain on the mixer). Dialogue never ducks under music.

### 9.2 Loudness targets (starting values; confirm in P1 by measuring real play)
| Output | Target | Notes |
|---|---|---|
| **Game, "Standard" range** (default) | **−18 LUFS integrated** (±2 LU), measured over a representative 30-minute play capture | Comfortable on PC headphones and desk speakers |
| **Game, "Full" range** | **−24 LUFS integrated** (±2 LU) | Home theatre; more dynamic range |
| **Game, "Night" range** | About −16 LUFS, heavy compression | Quiet listening, small speakers, laptop speakers |
| **True peak, all game modes** | **≤ −1 dBTP** | Master limiter |
| **Dialogue** | Normalised per line; dialogue loudness held steady across characters and sessions | So the player never rides the volume between speakers |
| **Trailers and store videos** | **−14 LUFS integrated, ≤ −1 dBTP** | Matches common video-platform normalisation |
| **Soundtrack release** (Director's Edition) | Mastered separately by the composer's mastering engineer | Not the in-game mix |

### 9.3 Check list for every mix pass
- Listen on: closed headphones, cheap desk speakers, a TV, and **laptop speakers**.
- Mono check (accessibility mono option, §10).
- Long-session fatigue check: one hour of play without volume changes.
- The silence test: in Radio Silence and sail-only stealth, the drop in sound must be obvious.

---

## 10. Accessibility
Built from GDD §15; every item here is required by P4 (Production Roadmap).

| Feature | Detail |
|---|---|
| **Subtitles** | On by default. Speaker names (in the speaker's colour **and** a name label), text size options, background box opacity, dyslexia-friendly font (GDD §15). |
| **Closed captions** | Optional captions for important non-speech sounds: `[Church bells: patrols can't hear you]`, `[Dog barking, left]`, `[Searchlight turning]`, `[Static]`. |
| **Directional indicators** | Visual sound cues at the screen edge for off-screen stealth sounds (dogs, gulls, patrol engines, searchlights), with direction and distance. |
| **Visual partner for every cue** | No audio-only information (Pillar 5). Hoarse and shaken states also show as a HUD icon, not just a different voice. |
| **Broadcast transcripts** | On-air broadcasts are subtitled, and the Clarity-degraded version is also readable: words lost to static are shown as `…` so the player can *see* the reception. |
| **Volume sliders** | Master, Dialogue, On-air radio, Music, Ambience, Effects, UI. |
| **Dynamic range** | Standard / Full / Night (§9.2). |
| **Mono audio** | Option, for single-sided hearing. |
| **Reduce harsh sounds** | Option that softens static bursts, jamming whistles and alarm stingers (people with tinnitus or sensory sensitivity). |
| **Frequency hopping** | Can be automatic (GDD §6.5); no listening skill is required to pass it. |
| **Microphone Mode** | Always optional, with button equivalents (GDD §6.8, §15). |
| **Pause and focus** | Audio pauses when the game pauses or loses focus (GDD §15); option to keep ambience playing in the background. |

---

## 11. Microphone Mode and privacy
Microphone Mode (GDD §6.8) is optional and **off by default**.
- **Processed on the device only.** The game measures loudness and pauses in memory, frame by frame. **Nothing is recorded, saved, stored or sent**, ever: no audio files, no logs of audio, no network traffic, no speech recognition.
- **No hidden listening:** the microphone opens only while the mode is on and a mic-driven action is active. A visible **mic-active indicator** shows whenever the microphone is open.
- **Levels only:** a simple level meter in the settings lets the player calibrate; it shows the level, never plays the sound back.
- **Every action** has a keyboard, mouse and gamepad equivalent (GDD §6.8).
- **Privacy policy:** the game's privacy policy states all of the above in plain words.
- **Code rule:** no audio buffer from the microphone is ever written to disk, sent over the network or passed to an external service (AGENTS.md §7).

---

## 12. AI voice plan (shipping)
**Decision (2026-12-18):** the user chose to ship AI-generated voices instead of casting actors. This replaces the earlier "development only" rule. The rules now:

1. **Shipping voices are AI-designed** with the Ludo voice tools (Ludo Pro plan: commercial licence, no attribution). Files: `Assets/_Game/Audio/VO/<Character>/VO_<Character>_<key>`, where `key` is the line key (`VoiceKey`, `Tools/audio/vo_manifest.py`). Re-voice a line by regenerating that file; **Tools > Signal State > Audio > Link Audio** relinks.
2. **One voice per character, designed from a written description.** Prompts live in `Tools/audio/voice_designs.json`. Never clone or imitate a real person, actor or public figure, and never use "sounds like" prompts.
3. **Keep the generation records** (prompts, job IDs, plan and date) in `Tools/audio/` as proof of the licence.
4. **Steam AI disclosure:** the Content Survey must say that voices, music and sound effects are AI-generated (Publishing Bible §6). Credits name the tool if its terms ever require it.
5. **Wren's hoarse and shaken takes (§5.2)** are generated as separate takes with delivery notes, using the same voice design.
6. **Quality bar:** every line is listened to before a content lock; bad reads are regenerated with a delivery note. Lines whose text is filled in at runtime are written as fixed variants or left unvoiced (subtitles only).
7. **The jam's ElevenLabs clips** stay listed in `ASSET_LICENSES.md` as unsafe to ship and are removed.

The earlier development-only rules, kept for the record:

1. **Text-to-speech (TTS) placeholders are allowed in development builds only.** They must **never ship**: not in a release build, not in the demo, not in a trailer, a store page, a press build or a festival build.
2. **Tag everything temporary.** Every placeholder voice file is named `TEMP_VO_<Character>_<LineID>` and lives under one `TEMP_VO` folder, so it is easy to find and delete.
3. **Release check (to build in P1):** the release and demo build steps fail if any `TEMP_VO_` asset is referenced by an included scene or bundle. Until that check exists, the build owner checks by hand before every external build.
4. **Licence first.** The TTS tool's terms must allow use in development. Record each tool and plan in [`ASSET_LICENSES.md`](ASSET_LICENSES.md) as **"Placeholder: never ship"** before importing its output.
5. **No imitation of real people.** No voice cloning of any real person, actor or public figure, and no "sounds like" prompts. Generic synthetic voices only.
6. **Scratch VO by the team** (a team member reading lines into a decent microphone) is often better than TTS for timing and is equally fine for development. Same naming and same "never ship" rule unless that person signs a voice release (§5).
7. **The jam's ElevenLabs clips are being replaced.** They are listed in `ASSET_LICENSES.md` as unsafe to ship (commercial use depends on the plan used when they were made, and the final game uses human actors: GDD §17.5). They may be used as temporary voice in development until the new placeholders exist, then removed.
8. **Disclosure:** if any AI-generated audio is still in a build shown to the public by mistake, treat it as a release blocker and fix it; the Steam AI disclosure (Publishing Bible §6) describes only what actually ships.
9. **Done when:** the P1 exit gate says "no placeholder art, audio or voice in the slice" (Production Roadmap P1) and P4 Beta says "no placeholders" anywhere.

---

**Status (2026-12-18):** voices for all 214 spoken Act I / Prologue lines were generated with Ludo voice design (one designed voice per character, no cloning of real people) under `Assets/_Game/Audio/VO/`; they are the shipping voices (§12). Prompts and voice descriptions: `Tools/audio/voice_designs.json`; line list: `Tools/audio/vo_manifest.json` (rebuild with `python -I Tools/audio/vo_manifest.py`). The P0–P1 score, effects and ambience were also generated (prompts in `Tools/audio/audio_jobs.json`); they follow §3 (original melodies, no real anthems) and may ship with the Steam AI disclosure.

---

## 13. Technical plan
| Item | Direction |
|---|---|
| **Audio engine** | **Decision needed (P0):** Unity's built-in Audio Mixer or a middleware (FMOD or Wwise). Adaptive stems, ~12,000 lines with three Wren states, and the shared on-air bus all favour middleware. Check each tool's current licence terms and fees for the project's budget before deciding, and record the choice in `DECISIONS.md`. |
| **Tunable values** | Mixer levels, ducking amounts, voice limits, radio-chain settings per Clarity level: in a ScriptableObject (`AudioSettings`), not in code (AGENTS.md §4). |
| **Code** | `SignalState.Broadcast` owns the on-air bus and radio chain; a future `SignalState.Audio` area (or the Core assembly) owns the mixer, music state machine and VO playback. Update `Docs/ai/ARCHITECTURE.md` when it is created. |
| **Formats** | Source: 48 kHz / 24-bit WAV. In the build: compressed (Vorbis) for music and VO, streamed from disk; short SFX decompressed on load. |
| **Voice budget** | A fixed real-voice limit with priority by mix group (§9.1); distant world radios use the cheap path (§4.4). Target set and tested in the P0 technical risk tests. |
| **VO pipeline** | Script (Ink or Yarn line IDs) → recording script export → recorded files named by line ID and state → automatic import and linking. Missing takes reported in development builds. |
| **Localization** | English voice only; all VO and captions have text keys for subtitles in every language (GDD §2). |
| **Licensing** | Every SFX library, music track and voice file gets a row in `ASSET_LICENSES.md` before import. |

---

## 14. Audio by phase
| Phase | Audio work | Done when |
|---|---|---|
| **P0** | This document · temporary voice rules in force · grey-box sounds for the engine ring, bells, dogs, gulls, patrol states · radio chain prototype (Clarity → static) · audio engine decision | The grey-box loop can be played by ear; Clarity is audible |
| **P1** | Main theme · Act I score · AI voices for Wren, Amos, Pell, Lena, the Whisper and Act I Hale addresses (§12) · full radio chain · Fisher's Reach audio pass (district pipeline step 7) · subtitles | **Every spoken slice line voiced and listened to** |
| **P2** | Trailer mixes (§9.2) · theme for the teaser | Trailer passes the loudness target |
| **P3** | AI voice generation per act after each script lock · remaining score and the vocal theme song · audio pass per district | All content has final audio (placeholders allowed until Beta) |
| **P4** | Final mix and loudness pass · all accessibility features · listen-through of every voice line | Beta: zero placeholders |
| **P5–P6** | Soundtrack release (Director's Edition) · fixes | — |
