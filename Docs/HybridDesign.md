# Signal State: Vote Wars — Hybrid Design (Rush + Campaign)

> One game, two ways to play: **short arcade missions** (from idea #1, *Signal Rush*) inside a **story campaign with boat upgrades** (from idea #3, *Campaign Trail*).
> The story, characters and text come from [Story.md](Story.md).

---

## 1. Why this design works on all three platforms

| Platform | What that platform needs | How the hybrid delivers it | Score |
|---|---|---|---|
| **Mobile** | Short sessions, one thumb, plays offline, fair monetization | Missions last 2–4 minutes; floating joystick; no internet needed; rewarded ads only, no energy timers | ★★★ |
| **Web** | Instant start, small download, mouse/keyboard *and* touch | Play within 10 seconds of opening the page; download target under 40 MB; input is detected automatically; free first district + endless Rush mode | ★★★ |
| **PC** | Depth, story, keyboard and gamepad, no ads | A 6–8 hour campaign, Truth or Lie choice, 4 endings, upgrade tree, rebindable controls, premium with no ads | ★★★ |

**The key rule:** every platform plays the *same* game and the *same* missions. Only the controls, monetization and graphics settings change, and they switch automatically for each build.

---

## 2. The three loops

### A. Moment to moment (30 seconds): **Broadcast**
1. Steer the boat; the broadcast circle is always on.
2. A house inside the circle fills its **listen meter**, and the house then decides: green ring (yes) or red ring (no).
3. Choose the right **message** for each house (one tap or key press) to raise its chance of saying yes.
4. Sway houses back to back to build a **combo** for bonus support.
5. Dodge patrols, pick up fuel and boosts, and use **gadgets** when cornered.

### B. Per mission (2–4 minutes): **Mission**
1. Read Amos's one-line briefing.
2. Reach the **vote target** before the **polls close** (the timer).
3. Then **escape:** sail to the extraction buoy while patrols close in. This tense finish replaces the current instant level change.
4. Results screen: votes, combo, time and **3 stars**. Rewards are **Parts** (spent on upgrades) and **Coins** (spent on cosmetics).

### C. Long term (hours): **Campaign**
- **3 districts × 8 missions + 1 boss chase each = 27 story missions.**
- Between missions you return to **the Lighthouse** (hub): spend upgrades, read story panels, pick the next mission on the district map.
- Act 3 contains the **Truth or Lie choice**, which leads to **4 endings**, then **New Game+** (tougher patrols, keep your upgrades).
- **Rush mode** unlocks after Mission 1-3: an endless run with daily challenges and a leaderboard.

---

## 3. Core systems

### 3.1 Voters and messages (simplified from the RPG idea)
Each house shows a small icon above it with its voter type.

| Voter type | Likes message | Dislikes message | First appears |
|---|---|---|---|
| 🎣 Fishermen | **Peace** | Reform | District 1 |
| 🏭 Workers | **Jobs** | Tradition | District 2 |
| 🎖️ Veterans | **Tradition** | Peace | District 1 |
| 📚 Young families | **Reform** | Jobs | District 3 |

- District 1 offers **2 messages** and District 3 offers all **4**, so the difficulty grows gently.
- **Chance of a yes** = base 50% (as in the current game) + 25% if the message matches, −25% if the voter dislikes it, + the *Signal Strength* upgrade bonus.
- The house shows its chance as it fills ("72%"), so outcomes feel fair rather than random.
- Hypercasual players can ignore messages entirely; RPG players can min-max them.

### 3.2 Patrol alert states (upgrade of the current `EnemyMover`)
| State | Shown as | Behaviour |
|---|---|---|
| Patrol | Nothing | Follows patrol points (existing) |
| Suspicious | Yellow **?** | Heads to where you were last seen |
| Chase | Red **!** + siren | Chases you (existing); a seize meter fills while close |
| Lost | Grey **…** | Searches for a few seconds, then goes back to patrolling |

- **Seize meter:** a visible ring replaces the hidden 2-second timer, so players can see how close they are to being caught.
- Patrols **never delete themselves** (fixes current bug); they loop their patrol routes.
- The **Quiet Hull** upgrade lowers detection range; gadgets break line of sight.

### 3.3 Upgrades (Lighthouse workshop, paid with Parts)
Each upgrade has 5 levels, and every level is visible on the boat itself.

| Upgrade | Effect per level |
|---|---|
| **Engine** | +Top speed, +turning |
| **Fuel Tank** | +Max fuel, slower burn |
| **Transmitter** | +Broadcast circle radius |
| **Signal Strength** | +Yes chance, faster listen meter |
| **Quiet Hull** | −Patrol detection range |

**Gadgets** (one button each, with a cooldown; unlocked through the story):
- **Decoy Buoy** (from Pell): patrols chase it for 5 seconds.
- **Jammer** (Amos): one patrol is frozen for 3 seconds. This uses the existing `Scramble()` function.
- **Flare Burst** (Mags): pushes all nearby patrols back.

**No pay-to-win:** upgrades are bought only with Parts earned in play, and real money buys cosmetics and convenience only.

### 3.4 Fuel
- If you run out, the boat **drifts slowly** and an emergency **"Call Pell"** button appears (one per mission, or a rewarded ad on mobile/web), so a run never becomes an unwinnable soft-lock.

### 3.5 Rush mode (the pure hypercasual part)
- Uses a random island layout built from the same scenes, enabling a random subset of houses, patrols and pickups.
- The score is houses × combo, and patrols ramp up every 30 seconds.
- **Daily Run:** everyone plays the same random seed that day, with a leaderboard (local or online).
- On the web this is the main free mode that keeps players coming back.

---

## 4. Controls on each platform
All controls are defined once in Unity's **Input System** (Move, Gadget 1, Gadget 2, Next Message, Pause), so each platform only adds its own bindings.

| Action | Mobile (touch) | Web | PC |
|---|---|---|---|
| Steer | Floating joystick on the left half of the screen | WASD / arrow keys, **or** hold mouse to steer toward the cursor, **or** touch (detected automatically) | WASD / arrow keys / gamepad left stick |
| Swap message | Tap the message wheel (bottom right) | Q / E or mouse wheel | Q / E, gamepad bumpers |
| Gadget 1 / 2 | Two round buttons on the right | Space / Shift | Space / Shift, gamepad A / B |
| Pause | Pause icon at the top | Esc | Esc / gamepad Start |

- Mobile is **locked to landscape**. (It is currently set to auto-rotate.)
- PC has **key rebinding** and gamepad support, with on-screen prompts that change to match the device in use.
- The existing `ClampUIWithinSafeArea` keeps the HUD clear of phone notches. It should run only when the screen changes size, not every frame.

---

## 5. Monetization on each platform (same code, compile-time flags)

| | Mobile (Google Play / iOS) | Web (itch.io / CrazyGames / Poki) | PC (Steam / itch.io) |
|---|---|---|---|
| Price | Free | Free | Premium, about $4.99–7.99 |
| Content | Full campaign + Rush | **District 1 campaign + full Rush mode**, with a "Get the full game" link to the stores | Everything, plus extra cosmetics |
| Ads | **Rewarded only:** double Parts, Call Pell, continue once per mission | Rewarded + occasional break ads between missions (through the web portal's SDK) | None |
| Purchases | "Supporter Pack" (removes ads, adds a boat skin); cosmetic skin packs | none | none |
| No-gos | No energy timers, no buying upgrades with money | — | — |

---

## 6. Technical plan

### 6.1 Scene architecture: reuse the 3 levels for 27 missions
```
Boot  →  Lighthouse (hub/menu)  →  District Map (UI)  →  Mission scene (Level 1/2/3)
```
- One **`MissionData` ScriptableObject** per mission configures an existing scene:
  - which scene to load
  - vote target and timer
  - which houses are active
  - patrol count, speed and routes
  - which messages are allowed
  - pickup rate
  - extraction point
  - star thresholds
  - briefing line
- So **8 missions per district come from one island scene**, each using a different area, patrol setup and objective.
- Boss chases use the same scene with a `VarroBoss` patrol variant.

### 6.2 What happens to the existing code
| Current script | Becomes |
|---|---|
| `BoatController` | Reads input through the Input System instead of `Input.GetKey`; fuel/speed values come from upgrades; reverse bug fixed |
| `HouseManager` | Adds voter type, listen meter and chance display; the static `VoteCount` moves into `MissionController` (fixes the reset bug) |
| `EnemyMover` | Adds alert states, seize meter and boss variant; no self-destruct |
| `GameManager` | Splits into `MissionController` (rules, timer, win/lose, extraction) and `HUDController` (UI) |
| `PickupSpawner` | Adds Parts and Coins pickups; spawn rates read from `MissionData` |
| `MainMenu` | Becomes the Lighthouse hub; hides Quit on the web |
| `CameraFollow` | Moves to `LateUpdate` (fixes jitter); a little extra zoom on mobile |
| `HuggingFaceTextToSpeech` | **Removed** (it would expose an API key; the voices are pre-generated with ElevenLabs instead) |

**New:** `SaveSystem` (JSON through PlayerPrefs, which works on all three platforms; on WebGL it is stored in IndexedDB), `UpgradeData`, `PlatformServices` (ads, store links, leaderboard, switched off per build), `StoryPanelPlayer`, `MessageWheel`, `RushModeGenerator`.

### 6.3 Platform build settings
- **Web (WebGL):**
  - Brotli compression; textures under 1024 px; audio as Vorbis.
  - Build size target **under 40 MB**; avoid multithreading; show a quality-select screen first.
  - Ask before playing audio, because browsers block sound until the player clicks.
- **Mobile (Android first):**
  - IL2CPP, ARM64, uploaded as an Android App Bundle (`.aab`); current target API level.
  - Set the **package name** (currently empty), for example `com.shivancegames.signalstate`.
  - 60 fps target; URP mobile quality preset.
- **PC:** Windows 64-bit (Mac/Linux optional); graphics quality presets, resolution and fullscreen options, V-sync.

---

## 7. Content plan

| District | Missions | New mechanic introduced | Boss |
|---|---|---|---|
| 1 · Fisher's Reach | 8 + boss | Steering, broadcast circle, fuel, Peace/Tradition messages, Decoy Buoy | *First Contact:* escape Varro's cutter |
| 2 · Foundry Bay | 8 + boss | Jobs message, Suspicious state, Jammer, night mission | *Dockyard Lockdown:* survive 90 s while Mags rallies workers |
| 3 · Capital Harbour | 8 + boss | Reform message, searchlights, Flare Burst, Truth or Lie choice | *Election Night:* Varro's final chase + the vote count |

Side missions (from the RPG idea): *Pell's Missing Cargo*, *The Silent Village*, *Varro's Log* (needed for the best ending) and *Mags's Strike*. They unlock on the district map.

**Expected play time:** about 3 minutes × 27 missions plus retries and side missions ≈ **4–6 hours** for the campaign, then Rush mode and New Game+.

---

## 8. Roadmap (about 10 weeks working solo)

| Milestone | Weeks | Done when |
|---|---|---|
| **M0: Stabilise** | 1 | Known bugs fixed (reverse, vote reset, patrol self-delete, win/lose screens, camera); TTS script removed; Input System actions in place |
| **M1: Core loop** | 2 | Touch, keyboard and gamepad steering; voter types + messages; patrol alert states; extraction; results screen with stars; `MissionData` driving Level 1 |
| **M2: Meta** | 2 | Lighthouse hub, district map, upgrades, gadgets, save system |
| **M3: Content + story** | 2–3 | 27 missions configured; story panels; Amos voice lines; boss chases; Truth or Lie choice; 4 endings |
| **M4: Rush + platforms** | 1–2 | Rush and daily mode; ads/purchase services behind flags; WebGL size under 40 MB; Android `.aab`; Windows build |
| **M5: Polish + release** | 1–2 | Juice (screen shake, popups, audio); settings menu; tutorial pass; store pages, screenshots, trailer; Google Play closed testing |

**Release order:** **Web first** (fastest feedback; Rush + District 1 free), then **Google Play**, then **PC** (full premium release, timed with an update).

---

## 9. Success checks per platform
- **Mobile:** a full mission is playable with one thumb in under 4 minutes; no frame drops on a mid-range phone; Day-1 retention target 35% or higher.
- **Web:** first mission starts within 15 seconds on a normal connection; works with both mouse and touch; no audio errors in Chrome, Firefox or Safari.
- **PC:** the whole campaign can be finished on gamepad; key rebinding works; no ads or store popups anywhere.
