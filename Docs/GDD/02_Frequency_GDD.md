# Signal State: Frequency — Game Design Document (Concept #2, Puzzle)

> **Status:** publish-ready design, v1.0 · **Engine:** Unity 6 (6000.3), URP, 3D
> **Shared documents (not repeated here):** [Story.md](../Story.md) · [00_Art_Bible.md](00_Art_Bible.md) · [00_Publishing_Bible.md](00_Publishing_Bible.md) · system names follow [HybridDesign.md](../HybridDesign.md) where they overlap.
> Store-policy facts that can change are marked **(verify at submission)**.

---

## 1. Overview

| | |
|---|---|
| **Title** | *Signal State: Frequency* |
| **Logline** | Every move you make, the Coast Guard makes one too. Plan a pirate-radio route through a tiled sea, light up every island home and slip away unseen. |
| **Genre** | Turn-based stealth puzzle, handcrafted levels |
| **Session** | 1–4 min per level; 60 levels + 1 secret epilogue level; 6–9 h to 3-star everything |
| **Audience / rating** | 12+, puzzle and casual-strategy players; no reflex skill needed. Expected IARC 7+ / PEGI 7 / ESRB E10+ (see Publishing Bible §5.3) |

### Platform fit
| Platform | Fit | Why |
|---|---|---|
| **Android / iOS** | ★★★★★ | Tap-to-move, one-handed portrait play, short levels, no input lag, plays offline. Puzzle is a proven mobile category for "free first world + unlock". |
| **Web (portals, itch.io)** | ★★★★★ | Small boards = small builds (< 20 MB first load); mouse or touch; instant start; World 1 is a natural free demo. |
| **PC (Steam, itch.io)** | ★★★½ | Premium puzzle buyers exist and turn-based suits mouse and gamepad (Steam Deck), but discoverability is the risk. Sold cheap ($3.99) with a free demo. |

### Unique selling points
1. **Houses are the puzzle pieces.** Each home listens differently: some need patience, some only follow their neighbours, some only hear you from one side. Swaying them in the right order is the solution.
2. **Fully readable stealth.** Every patrol route, every searchlight tile and every next step is shown before you move. If you are caught, you can always see why, and one tap of Undo takes it back.
3. **Chain reactions you can watch.** Word of mouth spreads one house per turn along washing lines and bunting, and the island lights up lantern by lantern.
4. **A miniature 3D diorama per level**, built to the Art Bible: lit lanterns, sweeping searchlights, a hand-painted sea.

### Design pillars
1. **Fair and deterministic.** No dice. The current game's 50% coin flip is removed. Same inputs, same result, always.
2. **Everything visible.** If a rule affects the next turn, it is drawn on the board.
3. **One new idea at a time.** Each level introduces, tests or twists exactly one element.
4. **Mistakes are cheap.** Unlimited Undo and instant Restart; failure is a learning screen, not a punishment.

---

## 2. Story & Setting integration

Frequency tells the **Truth path** of the main story (Story.md §5) through still panels and collectible letters; there is no Truth/Lie choice (Story.md §6, "Puzzle").

| World | District (Story.md §4) | Act | Opens with | Closes with | Tool given |
|---|---|---|---|---|---|
| 1 | Fisher's Reach, golden afternoon | Act 1: The First Lantern | Prologue "Static" (6 panels) + 2 panels | State radio's "technical fault"; Varro studies the map (3 panels) | **Decoy Buoy** (Pell, level 1-11) |
| 2 | Foundry Bay, smoky dusk | Act 2: Iron and Smoke | Mags's test (3 panels) | Smuggled letter: Tobias is alive (3 panels) | **Jammer** (Amos, 2-01) · **Range Boost** (Mags, 2-11) |
| 3 | Capital Harbour, night | Act 3: Election Night | Calder's request is refused; Wren broadcasts the real speech (3 panels) | Ending "The Lantern Shines" (4 panels) | — (all tools) |

- **Amos narrates** every chapter panel and the one-line telegram briefing before each level (reuse the Story.md §7 lines for 1-01, 2-01 and 3-01; write 57 more in the same voice).
- **Intercepted letters (60):** one per level, on a tile that is reachable but usually off the par route. W1: Hale's orders to Varro and Tobias's first prison note. W2: Mags and Calder, Varro's growing doubts, Pell's ledger. W3: Calder's scandal draft, Varro's log pages, Tobias's last letter. Read them in the **Archive** at the Lighthouse.
- **All 60 letters** unlock the secret level **"Every Voice"** and the epilogue panel (Varro's broadcast testimony).
- **Story beats as levels:** 2-10 "Cornered" (Varro's flagship spots you by design and turns away: the Act 2 midpoint), 3-18 to 3-20 prison escort and the Varro finale.
- **Seized** shows the Story.md §7 line and a one-panel comic of the boat being towed.

---

## 3. Core Gameplay

### 3.1 The board
- A rectangular grid of square tiles, **1 tile = 4 Unity units**. Boards range from 6×8 (W1) to 14×16 (W3).
- Movement is **4-directional** (no diagonals). Broadcast range is measured in **Chebyshev distance** (diagonals count as 1).

| Tile | Boat | Patrol | Blocks vision | Notes |
|---|---|---|---|---|
| Water | ✔ | ✔ | — | Default |
| Land / rock | ✖ | ✖ | ✔ | Houses stand on land tiles |
| Reeds | ✔ | ✔ | — | The boat is **invisible** while on reeds; capture still applies |
| Current (arrow) | ✔ | ✔ (patrols ignore it) | — | Ending your move here pushes you 1 tile in the arrow's direction; chains up to 3 tiles (W2) |
| Smoke | ✔ | ✔ | ✔ | Some smoke is a *pulse stack*: on 2 turns, off 2 turns, counter shown (W2) |
| Tailwind buoy | ✔ | ✔ | — | Entering it slides you 1 more tile in the same direction in the same turn (W1) |
| Start pier / Exit buoy | ✔ | ✖ | — | Exactly one each per level |

**Pickups** (collected by entering the tile): **Letter** (collectible), **Fuel barrel** (+5 fuel, W2+).

### 3.2 Turn order (one turn = one player action)
1. **Act:** the player chooses **Move** (1 tile), **Wait** (stay, engine idle) or **Tool** (use a tool; the boat stays).
2. **Resolve the move:** tailwind slide, then currents, then pickups. Entering a patrol's tile = **Seized**.
3. **Detection A:** if the boat stands on any vision tile → **Spotted** (see 3.4).
4. **Broadcast:** every Undecided house within range gains 1 *Listen* tick; every Undecided house outside range drops to 0 ticks. Houses that reach their requirement become **Swayed**.
5. **Word of mouth:** Followers marked *Heard* last turn become Swayed (3.5).
6. **Win check:** if the boat is on the Exit buoy and swayed votes ≥ quota → **Level complete** (patrols do not move).
7. **Patrol phase:** patrols move one at a time in ascending ID order (3.3). A patrol entering the boat's tile = **Seized**.
8. **Detection B:** vision is checked again, plus the *engine noise* rule (3.4).
9. **Consequences of Spotted** are applied (3.4), then timers tick (tools, pulse smoke, fuel, turn limit).

### 3.3 Patrols
| Type | First seen | Moves per turn | Vision |
|---|---|---|---|
| **Cutter** | 1-03 | 1 | Own tile + **3 tiles** straight ahead (stops at land/smoke) |
| **Launch** | 2-06 | 2 (vision checked after each step) | Own tile + 2 ahead |
| **Searchlight tower** (static, on land) | 3-01 | 0; rotates 90° clockwise each turn (or an authored sweep sequence) | **4 tiles** in its facing |
| **Varro's flagship** | 2-10, 3-15 | 1 | Own tile + 3 ahead + the 2 tiles to its left and right (T shape) |

- **Routes** are fixed and always drawn: **ping-pong** (reverses at the ends; facing flips on the turning turn) or **loop**. A patrol faces the direction of its *next* step, so its vision already points where it is going.
- **Modes:** `Route` → `Lured` (Decoy) / `Pursuit` (after spotting you) → `Returning` → `Route`.
  - **Pursuit:** moves 1 step per turn along the shortest water path to your **last-seen tile**; it updates when it sees you again. If it cannot see you at the end of 2 patrol phases in a row, it switches to Returning.
  - **Returning:** shortest path to the nearest tile of its route (ties → lowest route index), then resumes in its original direction.
  - **Path ties** break in the order North, East, South, West (world axes), so the solver and the game always agree.
- Two patrols may share a tile; they never block each other.

### 3.4 Detection and capture
- **Spotted** if, at Detection A or B, the boat (not on reeds) is on a vision tile.
- **Engine noise:** if you **moved** this turn and a patrol ends the patrol phase orthogonally adjacent to you, you are Spotted regardless of its facing. **Waiting is silent.**
- **Range Boost is loud:** while it is active, all vision lengths are +1 against you.
- **Consequences of Spotted** (each event):
  1. The spotting patrol enters **Pursuit**.
  2. Every **Undecided house within your broadcast range refuses** ("Turn that off before they hear!"): it becomes **Refused** for this attempt and its ticks are lost.
  3. The *Unseen* star is lost for this attempt.
- **Seized** (attempt over): you enter a patrol's tile, or a patrol enters yours. You also fail on **Engine dry** (fuel 0 and not on the Exit) and **Polls closed** (turn limit reached, W3).
- **Quota impossible:** if Refused houses make the quota unreachable, a banner says "Not enough homes left" with **Undo** and **Restart** buttons. It is not a fail screen, so the player can still look around.

### 3.5 Houses
All houses are worth **1 vote** unless stated. A tally pennant shows how many ticks they need.

| House | First seen | Exact rule |
|---|---|---|
| **Open Door** | 1-01 | Needs 1 tick: sways at the end of any turn in which the boat is in range. |
| **Skeptic (2 / 3)** | 1-05, 1-14 | Needs 2 or 3 **consecutive** ticks; leaving range resets to 0. |
| **Stubborn** | 1-08 | Has one lit window facing N, E, S or W. It only ticks when the boat is on its **listening row**: the 3 tiles directly in front of the window at distance 1 (with Range Boost, also the 5 tiles at distance 2). Needs 1 tick unless the pennant says more. |
| **Follower** | 1-09 | Linked by washing lines to one or more houses. It **cannot be broadcast to**. When any linked house sways, the Follower is marked *Heard* and sways at step 5 of the **next** turn. Chains propagate one link per turn. If you are Spotted while a Follower is *Heard* and in range, it still refuses. |
| **Doubter** | 1-17 | Needs **all** its linked houses Swayed, then 1 normal tick. |
| **Informer** (anchor flag, 0 votes) | 2-08 | Never sways. If it is in your range at step 4, the **nearest patrol** (path distance; ties → lowest ID) enters Pursuit with your tile as last-seen. Does not cost the Unseen star unless you are actually seen. |
| **Tenement** (2×1 tiles, **3 votes**) | 2-04 | Needs 3 consecutive ticks; range is measured to either of its tiles. |
| **Night Shift** | 3-03 | Lights on/off alternate each turn (shown). Only ticks on lit turns; an unlit turn in range does **not** reset its ticks. |
| **Watched** | 3-07 | Cannot gain ticks while any patrol's vision covers its tile or a tile next to it (a patrol icon hovers over it). |

### 3.6 Tools (charges per level are authored: 0–3 each; restored on Restart; restored by Undo)
Using a tool is the turn's action. Broadcast still resolves (you stayed in place).

| Tool | Story origin | Unlock | Exact rule |
|---|---|---|---|
| **Decoy Buoy** | Pell's floating radio (Story.md §6) | 1-11 | Place on an empty water tile within **2 tiles** (path distance). Every patrol with water-path distance **≤ 4** to the buoy becomes **Lured**: it moves toward the buoy, spends 1 turn on it (*Inspect*; the buoy sinks), then Returns. An unreached buoy sinks after 4 patrol phases. Lured patrols still see and spot. Max 1 buoy on the board. |
| **Jammer** | Amos's invention | 2-01 | Target one patrol or tower within **3 tiles** (Chebyshev). It is **frozen and blind for 2 patrol phases** (flagship: 1), and any Pursuit is cancelled (it Returns afterwards). |
| **Range Boost** | Mags's union transmitter | 2-11 | Lasts 3 turns including this one: broadcast range 1 → 2 and Stubborn rows extend to distance 2. While active, patrol vision is +1 against you. |

### 3.7 Resources and limits
- **Fuel (W2+):** a level may set a fuel budget. Each tile moved (including slides and currents) costs 1; Wait and Tool cost 0. Barrels give +5.
- **Polls close (W3):** some levels set a hard turn limit (all actions count). Shown as a clock on the HUD.

### 3.8 Win, lose, undo, restart
- **Win:** boat on the Exit buoy with swayed votes ≥ quota. Quota = all houses in 1-01 to 1-08; later it is usually 60–80% of the votes.
- **Lose:** Seized, Engine dry, Polls closed.
- **Undo:** unlimited, rewinds one full turn (your action plus all patrol responses), also from the Seized screen. Hotkey and button always visible.
- **Restart:** instant (< 0.3 s), no confirmation after the first time.
- Neither affects stars; only the final run's path counts.

### 3.9 Stars (3 per level, earned independently, best of all runs)
| Star | Name | Condition |
|---|---|---|
| ★ | **Full House** | All houses swayed (all votes, not just the quota) |
| ★ | **Unseen** | Never Spotted during the winning run |
| ★ | **Par** | Turns ≤ par. Par = the solver's minimum turns for a run that is Full House **and** Unseen, so all 3 stars are always possible in one run. |

---

## 4. Controls per platform

All actions live in one Input System map (`Move`, `Wait`, `Tool1–3`, `Undo`, `Restart`, `Hint`, `RotateCam`, `Zoom`, `Inspect`, `Pause`). Directional input is **camera-relative** (after a camera rotation, "up" still means screen-up).

| Action | Mobile (touch) | Web (mouse / keyboard / touch) | PC (keyboard / gamepad) |
|---|---|---|---|
| Move | Tap an adjacent tile **or** swipe anywhere | Click adjacent tile · WASD / arrows · tap | WASD / arrows · D-pad or left stick (flick) |
| Wait | Tap the boat, or the ⏸︎ Wait button | Space · click boat | Space · gamepad **A** on the boat |
| Undo | ↶ button (bottom left) | Z / Backspace / Ctrl+Z | Z · gamepad **B** |
| Restart | ⟲ button | R | R · hold **Select/View** 0.5 s |
| Tool 1/2/3 | Tool tray; tap tool, then tap a target tile | 1 / 2 / 3, then click target | 1 / 2 / 3 · gamepad **X** opens radial, stick selects |
| Inspect a patrol / house | Long-press (shows full route, vision, rule card) | Hover / right-click | Hover · gamepad **Y** cycles objects |
| Threat preview toggle | Eye button | Tab | Tab · **R3** |
| Rotate camera 90° | Two-finger twist or ⟳ buttons | Q / E | Q / E · **LB / RB** |
| Zoom | Pinch | Mouse wheel | Wheel · **LT / RT** |
| Hint | 💡 button | H | H · in pause menu |
| Pause | ☰ | Esc | Esc · **Start/Menu** |

- Mobile defaults to **portrait** on phones (board auto-fits) and landscape on tablets; both orientations are supported. This differs from the landscape lock in HybridDesign §4.
- Touch targets ≥ 9 mm (Art Bible §10). A **left-handed layout** mirrors the button rail.
- PC: full rebinding; on-screen glyphs switch between keyboard and gamepad. Steam Deck: 1280×800 layout, gamepad-only.

---

## 5. Content & Level design

### 5.1 Principles
1. **Introduce → Test → Twist → Combine.** A new element appears alone in a safe board, is then required, is then used in an unexpected way, and is finally mixed with older elements.
2. **One "aha" per level.** The solver's solution must contain a step that a greedy player would not take (waiting, going the long way, swaying in an unusual order).
3. **Small boards early.** W1 boards ≤ 9×12 and ≤ 3 patrols; nothing hidden off-screen on a phone in portrait.
4. **Every level fits one screen** at default zoom on a 6" phone.
5. **Breather every 5th level** (shorter par, a showy chain reaction) before a spike.
6. **Letters reward curiosity:** about 2–6 extra turns off the par route, sometimes in plain danger.
7. **No trial-and-error deaths:** any danger must be visible at least 1 turn ahead with Threat preview on.

### 5.2 Mechanic introduction order
W1: move/exit → Open Door → Cutter + vision → Wait → Skeptic → Spotted/refusal/Pursuit → Reeds → Stubborn → Follower → loop routes → **Decoy** → Tailwind → Skeptic 3 → engine noise → Doubter.
W2: **Jammer** → fuel/barrels → Tenement → currents → Launch → smoke → Informer → Varro beat → **Range Boost** → pulse smoke.
W3: Searchlight tower → Night Shift → turn limit → Watched → flagship pursuit → escort.

### 5.3 World 1 — Fisher's Reach (full list)
| ID | Name | New element | Board | Houses / quota | Patrols | Par |
|---|---|---|---|---|---|---|
| 1-01 | First Lantern | Move, Exit, Open Door | 6×8 | 1 / 1 | 0 | 6 |
| 1-02 | Two Kitchens | Diagonal range (one spot reaches 2 houses) | 6×8 | 2 / 2 | 0 | 7 |
| 1-03 | Grey Boat | Cutter, vision line, route preview | 7×9 | 2 / 2 | 1 | 9 |
| 1-04 | Hold Steady | **Wait** to let a patrol pass | 7×9 | 2 / 2 | 1 | 10 |
| 1-05 | Patient Ears | Skeptic 2 (ticks reset) | 7×9 | 3 / 3 | 1 | 11 |
| 1-06 | Shutters | Spotted → in-range houses refuse; Pursuit | 7×10 | 4 / 3 | 1 | 12 |
| 1-07 | In the Reeds | Reeds break Pursuit | 7×10 | 3 / 3 | 2 | 12 |
| 1-08 | Back Window | Stubborn house | 8×10 | 3 / 3 | 1 | 13 |
| 1-09 | Word Gets Around | Follower (1 link) | 8×10 | 3 / 2 | 1 | 10 (breather) |
| 1-10 | Washing Lines | Follower chain of 3 | 8×10 | 5 / 4 | 2 | 14 |
| 1-11 | Pell's Gift | **Decoy Buoy** (1 charge) | 8×11 | 4 / 3 | 2 | 13 |
| 1-12 | Round the Rock | Loop route | 8×11 | 4 / 3 | 2 | 15 |
| 1-13 | Tailwind | Tailwind buoys | 8×11 | 4 / 3 | 2 | 11 |
| 1-14 | Hard of Hearing | Skeptic 3 | 9×11 | 5 / 4 | 2 | 16 |
| 1-15 | Lanterns in a Row | Breather: long chain from one sway | 9×11 | 6 / 4 | 1 | 12 (breather) |
| 1-16 | Engine Off | Engine noise rule (adjacent + moved) | 9×12 | 5 / 4 | 3 | 17 |
| 1-17 | The Doubter | Doubter house | 9×12 | 6 / 4 | 2 | 18 |
| 1-18 | Two Buoys | Decoy ×2, two patrol groups | 9×12 | 6 / 5 | 3 | 19 |
| 1-19 | Harbour Mouth | Mastery mix (no new element) | 9×12 | 7 / 5 | 3 | 22 |
| 1-20 | Ten Lanterns | Chapter finale: 10 houses, every W1 element | 10×12 | 10 / 8 | 3 | 26 |

### 5.4 Worlds 2–3 outline
| Levels | World 2 — Foundry Bay (par 14–34) | World 3 — Capital Harbour (par 18–45) |
|---|---|---|
| x-01 – x-03 | **Jammer** intro, test, twist (jam a patrol inside a narrow channel) | Searchlight towers (static, rotating) |
| x-04 – x-05 | Tenement (3 votes); fuel budgets + barrels | Night Shift houses; first turn limit "Polls close" |
| x-06 – x-07 | Launch (2 steps/turn); currents | Watched houses; towers + Jammer combos |
| x-08 – x-09 | Informer houses; smoke tiles | Night Shift chains (timing a Follower cascade to lit turns) |
| x-10 | **"Cornered"** story level: Varro's flagship spots you and turns away (scripted, does not cost Unseen) | Breather: harbour festival chain of 8 |
| x-11 – x-13 | **Range Boost** intro/test/twist (loudness trade-off) | Mixed districts, 4–5 patrols, all tools with 1 charge each |
| x-14 – x-15 | Pulse smoke; breather (Mags's blocks: 3 Tenements chain) | Varro's flagship on a route (T vision); flagship Pursuit |
| x-16 – x-17 | Currents + Launch + Decoy | Tobias's letter levels: tight turn limits |
| x-18 – x-19 | Mastery mix | **Escort:** after the Prison pier tile, Tobias's skiff follows your path 1 tile behind and is also detectable |
| x-20 | **"Iron and Smoke"** finale: 3 Tenements, 2 Launches, fuel | **"Election Night"**: flagship Pursuit + escort + turn limit, 14×16 |
| Secret | — | **"Every Voice"** (all 60 letters): every house type on one board |

### 5.5 Difficulty curve (targets checked by playtests and analytics)
| Band | Levels | Median first-clear time | First-clear in ≤ 3 attempts | Hint usage |
|---|---|---|---|---|
| Teach | 1-01 – 1-10 | 0.5–1.5 min | ≥ 90% | < 3% |
| Build | 1-11 – 2-10 | 1.5–3 min | ≥ 75% | < 10% |
| Master | 2-11 – 3-15 | 3–5 min | ≥ 60% | < 18% |
| Finale | 3-16 – 3-20 | 4–8 min | ≥ 45% | < 25% |

The solver's metrics (5.6) give a pre-playtest difficulty score: `minTurns`, `optimal solutions count`, `dead-end ratio` (states with no winning continuation) and `required waits`. Levels are ordered by this score, then by playtest data.

### 5.6 Level-authoring tool plan
- **`FrequencyLevel` ScriptableObject** (one per level, `Assets/Frequency/Levels/W1/1-01.asset`): id, display name, world, board size, **ASCII tile layer**, entity list (houses with type/params/links, patrols with type/route/mode, pickups, start, exit), quota, tool charges, fuel, turn limit, stored par, briefing string-table key, letter id, nudge text key.
- **ASCII tile layer** (diff-friendly in Git; importable/exportable):
  ```
  # 1-03 Grey Boat   legend: . water  # land  " reeds  S start  X exit
  #                          > < ^ v current  s smoke  T tailwind  L letter  F fuel
  ##.....#
  #..##..X
  S..##...
  #.....L.
  ##..#..#
  ```
- **Editor window "Frequency Level Painter"** (`Window ▸ Signal State ▸ Level Painter`): paint tiles with brushes, drop entities from a palette, draw routes by clicking tiles in order, draw house links by dragging, live 3D preview in the scene view, **Play from here** with any start state.
- **Buttons:** `Validate` (rules lint: one start, one exit, reachable exit, no route over land, links valid), `Solve` (runs the solver, writes par, shows the optimal path as a ghost line), `Difficulty report`, `Export ASCII`.
- **Batch validator:** `Signal State ▸ Validate All Levels` and an EditMode test that solves all 61 levels and fails the build if any level is unsolvable or its stored par does not match.

---

## 6. Progression & Economy

| Item | Rule / number |
|---|---|
| Stars | 3 per level × 60 = **180** (secret level gives a letter-panel, not stars) |
| Level unlock | Completing a level unlocks the next; up to **3 levels may be skipped** (open at once) per world |
| World 2 gate | Complete 1-20 **and** 30 ★ (of 60) |
| World 3 gate | Complete 2-20 **and** 75 ★ total |
| Boat skins (cosmetic) | 45 ★ Pell's skiff · 90 ★ Mags's tug · 135 ★ newspaper hull · 180 ★ captured cutter |
| Letters | 60, one per level; Archive shows found/total per world; all 60 → secret level + epilogue |
| Tools | Unlocked permanently by story; charges are authored per level, never bought |

**Hints** (two kinds):
| Kind | Cost | What it does |
|---|---|---|
| **Amos's Nudge** | Free, unlimited; appears after 2 restarts or 120 s in a level | Shows a hand-written telegram pointing at the key idea ("Watch which way the east cutter turns."). One per level. |
| **Hint** | 1 from the hint stock | Ghost boat plays the **next 3 turns** of an optimal solution from the current state (runtime solver, 200k-state budget). If the current state cannot reach a 3-star solution it says so and offers to rewind to the last state that can. |

- **Hint stock:** start with **5**; **+1 per 10 stars** earned (max 18 from stars); **+10** with the full-game unlock / premium; free builds: **+2 per rewarded ad, max 5 ad-hints per day**. Stock cap 99.
- **Hint penalty:** none on stars. A small "lantern with a bulb" mark appears on levels solved with a hint (private, removable by re-solving without hints).
- **Skip a level:** available after 5 failed attempts. Free builds: watch a rewarded ad. Premium: free. Skipped levels count as open, not complete (no stars, no world gate credit).

---

## 7. Monetization & Ads

Build flags and SDK rules follow Publishing Bible §2–§4. Frequency-specific choices:

| | **PC (Steam / itch.io)** | **Android / iOS** | **Web portals** | **itch.io web** |
|---|---|---|---|---|
| Model | **Premium $3.99** (launch −15%); itch: min $3.99, pay-what-you-want above | **Free World 1 (20 levels) + one-time unlock** of Worlds 2–3 | **World 1 free demo + ads**, "Get the full game" link (verify portal link rules at submission) | Free World 1 demo, no ads, links to PC purchase |
| Defines | `SS_PREMIUM`, `SS_STEAM` | `SS_ADS`, `SS_IAP` | `SS_ADS`, `SS_DEMO`, `SS_PORTAL_*` | `SS_DEMO` |
| Ads | None | Rewarded + capped interstitials until any purchase | Portal rewarded + commercial breaks | None |
| Steam demo | Levels 1-01 – 1-12 for Next Fest (`SS_DEMO`) | — | — | — |

### 7.1 IAP SKUs (mobile; names aligned with Publishing Bible §4)
| SKU | Type | Price (USD tier) | Contents |
|---|---|---|---|
| `full_campaign` | Non-consumable | **$3.99** | Worlds 2–3 + secret level, **removes interstitials**, +10 hints |
| `supporter_pack` | Non-consumable | **$5.99** | `full_campaign` + "Golden Lantern" skin + Amos's commentary letters (10 bonus Archive notes) + supporter badge |
| `remove_ads` | Non-consumable | **$1.99** | Removes interstitials only (for World 1-only players); no discount on a later `full_campaign` purchase |
| `restore_purchases` | Button | — | Required on iOS (Publishing Bible §8.3) |

Not sold: coins, hint packs, tool charges, skips, stars. (The Publishing Bible's `coins_*` and `skin_pack_harbour` SKUs are **not used** in this concept.) Regional pricing: use store tiers; India / Indonesia / Brazil at roughly 40–50% of USD.

### 7.2 Ad placements and caps (free mobile and web only)
| Placement | Format | Trigger | Caps |
|---|---|---|---|
| `hint_reward` | Rewarded | Player taps "Watch for 2 hints" in the hint panel | Max 5 per day |
| `skip_reward` | Rewarded | "Skip level" after 5 failed attempts | Max 3 skipped levels open per world |
| `between_levels` | Interstitial / portal `commercialBreak` | On "Next level" from the Results screen | Never before 1-06 or in the first session; at most **1 per 3 completed levels and 1 per 4 minutes**; never after a fail, restart, skip or hint; never within 60 s of a rewarded ad; none after any purchase |
| `world_complete` | — | No ad on world-complete or story panels | — |

- Interstitials are expected to give 0.4–0.7 impressions per session on mobile. Rewarded target: 1–2 per daily player (puzzle players use fewer than the Publishing Bible §7 action target).
- Web: `gameplayStop()` on pause, Results and ads; `gameplayStart()` on the first move of a level. CrazyGames `happytime()` on a 3-star clear.
- Block ad categories per Publishing Bible §3.3.

### 7.3 Never monetized
Undo, Restart, Nudges, stars, tools and their charges, story panels and letters, accessibility options, level progress within a purchased world, and any **solution sold for money**. No energy, lives or timers anywhere.

---

## 8. Visual direction

Everything follows the Art Bible ("a miniature world in a 1940s poster"); these are the Frequency-specific rules.

- **Diorama board:** each level is a floating island chunk on the district's sea, built from modular 4×4 m tile pieces (`M_Palette_Lit`). The district scene (lighting, LUT, skybox, distant islands) frames the board. Board edges fade into open water with foam.
- **Grid readability:** a faint grid is drawn by `SG_Water` (a `_GridStrength` parameter, 0.08 default, 0.2 in high-contrast mode). Land tiles are raised 0.6 m; reeds are 0.4 m tall clumps; currents are animated foam arrows; smoke uses soft billboards with a hard edge decal so the blocked tiles are exact.
- **Tile highlights:**
  | Highlight | Look | Colour-blind shape |
  |---|---|---|
  | Reachable tiles | Amber dots | Dot |
  | Vision tiles (now) | Red-tinted tiles under the searchlight cone (`SG_Searchlight`) | Diagonal hatch |
  | **Threat preview** (vision after the patrols' next step) | Yellow outline | Dashed outline |
  | Broadcast range | Soft amber ring tiles around the boat (3×3 or 5×5) | Ring pattern |
  | Stubborn listening row | Glowing strip from the lit window | Arrow chevrons |
  | Hint ghost path | Translucent boat, numbered 1–3 | Numbers |
- **Patrol route preview:** a dashed grey-red ribbon on the water with direction arrows; the **next step** is a translucent ghost hull. Pursuit routes turn solid red with a siren icon; Lured routes point to the buoy with a dotted line.
- **House readability:** the Art Bible §5 states plus Frequency icons: tally pennant (ticks needed) with filled pips under the house; Followers' washing lines/bunting turn amber as the chain travels; Informer = anchor flag; Night Shift = window light on/off with a moon/sun badge; Watched = eye badge.
- **Camera:** fixed perspective, **55° pitch, 22° FOV** (near-orthographic for readable tiles), auto-framed to the board inside the safe area; rotates in **90° steps** (4 views, 0.25 s ease); **3 zoom levels** (fit, 1.5×, 2×). No follow camera; it stays still unless the player rotates or zooms. Replaces `CameraFollow` (differs from Art Bible §8).
- **Juice:** boat moves in a 0.18 s tween with a small bob; patrols move together after it (0.18 s); a chain reaction is staged with 0.25 s per link. **Fast mode** (setting) halves all tweens.
- **End shot:** camera tilts up and every lit lantern glows (Art Bible §5); this is the share/store screenshot.
- **Quality tiers:** Art Bible §9 unchanged; Low tier keeps all gameplay highlights.

---

## 9. Audio

Follows Art Bible §12. Frequency-specific:
- **Musical turns:** each move is a soft engine putter on the beat; each sway plays a note from the district's scale; chain reactions play rising arpeggios. Refusal is a minor chord + shutter slam.
- **Adaptive music:** 3 stems per district (base / tension / pursuit). Tension fades in when the boat is next to a threat-preview tile; pursuit stem plays while any patrol is in Pursuit.
- **SFX set (≈40):** move, wait (engine idle cough), undo (tape rewind), restart (radio dial sweep), spotted (siren sting), seized (stamp thud + tow horn), tool sounds (buoy splash/beeping, jammer static burst, boost hum), letter pickup (typewriter ding), star stamps ×3.
- **Voice:** Amos chapter narration (≈ 30 lines) and telegram reads (optional, 60 lines), plus the Story.md §7 broadcast lines through the old-radio filter. All subtitled.

---

## 10. UI/UX

### 10.1 Screen flow
```
Boot ─► Consent (EEA/UK; Publishing Bible §5.2) ─► Title: Lighthouse diorama
                                                      │
          ┌──────────────┬─────────────┬──────────────┼───────────────┐
       Settings       Archive        Shop*        World Map ──► Story panels (first visit)
                    (letters,      (unlock,          │
                     panels)       restore)      Level Select (20 buoys per district)
                                                      │
                                              Briefing telegram (1 line, tap to skip)
                                                      │
                               ┌──────────────── Gameplay HUD ◄────────┐
                               │                  │   │                │
                            Pause            Hint panel  Seized ──Undo/Restart
                                                  │
                                         Results (stars, letter, next) ─► [interstitial*] ─► next level
                                                  │
                                   World complete ─► Story panels ─► World Map
  * free mobile / web builds only
```

### 10.2 Screens
| Screen | Contents |
|---|---|
| **Title** | Live Lighthouse diorama, Play / Continue, Archive, Settings, Shop*, Quit (PC only) |
| **World Map** | 3 district charts; star totals; gate requirements ("30 ★ to sail to Foundry Bay"); lock icon + unlock button* on W2–3 |
| **Level Select** | 20 buoys on a nautical chart, each showing 3 star slots, letter icon and hint mark |
| **Briefing** | Amos telegram typed out (Art Bible §10), quota and par shown as stamps |
| **Gameplay HUD** | Top: level name, votes `4 / 6 (quota 5)`, turns `12 / par 14`, fuel or clock if used. Bottom rail: Undo, Restart, Wait, Threat toggle, Hint, tool tray (charges as pips). Portrait: rail at the bottom; landscape: rail on the right |
| **Inspect card** | Long-press: name, rule in one sentence, icon, ticks/route/vision |
| **Pause** | Resume, Restart, Settings, Level Select, How-to (rule cards seen so far) |
| **Seized / Fail** | Comic panel + reason ("A cutter entered your tile"), the fatal tile highlighted, big **Undo** button (default), Restart, Hint |
| **Results** | 3 stamps (Full House, Unseen, Par), turns vs par, letter found, Next / Replay / Map |
| **Archive** | Letters by world, panel gallery, ending replay |
| **Shop*** | `full_campaign`, `supporter_pack`, `remove_ads`, Restore |
| **Settings** | Audio ×3, graphics tier, Fast mode, Threat preview default, high-contrast grid, colour-blind palette, text size, left-handed, language, privacy / consent, credits |

### 10.3 FTUE (no text walls; Amos lines from Story.md §7, adapted)
1. **1-01:** board shows the boat and one pulsing amber tile. Amos: "Tap where you want to go. One tile at a time, Captain." Only the next tile is tappable for 2 moves.
2. A house enters range and sways at once; camera pauses 0.5 s on the lantern lighting. Amos: "That circle is your signal. Get close and they listen."
3. Exit buoy pulses. "Now slip away." → first Results screen, all 3 stars explained one by one.
4. **1-02:** no prompts; one board spot reaches both houses (teaches diagonals by discovery).
5. **1-03:** the cutter's route draws itself; the vision tiles flash red. "Grey boats see in straight lines. Never stand in the red." A hand points at the ghost next-step hull.
6. **1-04:** the only safe path needs a Wait; after 10 s idle the Wait button pulses. "Sometimes the bravest move is none at all."
7. **1-05:** first Undo prompt the first time the player leaves the Skeptic early: "Changed your mind? Undo is free."
8. **1-06:** the first Spotted event freezes for 1 s, shows houses refusing and the patrol switching to Pursuit; Amos: "Shutters closing. They're scared when the grey boats are near."
9. Threat preview, Inspect and camera rotation are each introduced by a one-line toast the first time they matter (1-07, 1-08, 1-12). Interstitials stay off until 1-06 and the second session.

---

## 11. Technical design

### 11.1 Architecture
```
FrequencyLevel (SO) ─► SimState (pure C#, deterministic) ─► FrequencySim.Step(state, action) ─► (newState, List<SimEvent>)
                                    ▲                                         │
                              Undo stack (states)                    BoardPresenter plays events as 3D animations
                                    ▲
                    Solver (same Step function, BFS)  ─►  par, hints, validation
```
- **Pure, engine-free simulation** in assembly `SignalState.Frequency.Sim` (no `UnityEngine` reference) so the game, the solver and unit tests run the exact same rules. `SimState` is a compact struct + arrays (≤ 2 KB) and is cloned per turn; Undo = stack of states (max 500, ring buffer).
- **View** (`SignalState.Frequency.View`) never changes rules; it animates `SimEvent`s (`BoatMoved`, `PatrolMoved`, `HouseTicked`, `HouseSwayed`, `HouseRefused`, `Spotted`, `Seized`, `ToolUsed`, `PickupTaken`, `LevelWon`).

### 11.2 Existing code: reuse / change / replace
| Current | Fate in Frequency |
|---|---|
| `BoatController` (physics, fuel, speed timer, `Speeches`, `boostSound`) | **Replaced** by `GridBoatView` (tile tween). Reused: `Speeches` AudioSource array → broadcast VO; `boostSound` → tailwind. Fuel logic moves into `SimState.fuel`. Physics, `Rigidbody` and `Input.GetKey` removed. |
| `HouseManager` (trigger, 2–5 s timer, 50% roll, static `VoteCount`) | **Split:** rules → `HouseRule` in Sim (deterministic, no random); visuals → `HouseView` (keeps `ringsObject`, success/fail sound objects; Green/Red materials replaced by Art Bible 3-state prefabs). Static `VoteCount` **deleted** (count lives in `SimState`). |
| `EnemyMover` (patrol points, chase range, `Scramble()`, `KillPlayer()`, static `isGameOver`) | **Split:** `PatrolRule` in Sim (routes as tile lists, modes, vision); `PatrolView` (searchlight cone, alert icons, `chaseSound` reused). `Scramble()` becomes the Jammer rule; `KillPlayer()` → `Seized` event; static `isGameOver` deleted. Random patrol picking removed. |
| `GameManager` (sliders, 300 s timer, panels, `NextLevel` string) | **Replaced** by `FrequencyLevelController` (load level, input → Sim, undo/restart, win/fail) and `FrequencyHUD`. Timer removed (optional turn limit). Panels rebuilt to the Art Bible UI. Next level comes from the level list, not a string. |
| `PickupSpawner` (timed random spawns) | **Removed.** Barrels, tailwinds and letters are authored tiles. |
| `CameraFollow` | **Replaced** by `BoardCameraRig` (Cinemachine, fixed angle, 90° rotate, 3 zoom steps, auto-fit). |
| `MainMenu.OnPlayButton` | **Reused**, now loads `FrequencyHub`; Quit hidden on web and mobile. |
| `HuggingFaceTextToSpeech` | **Deleted** (API-key risk, Publishing Bible §6). |
| Scenes `Level 1/2/3` | Stripped of gameplay objects and kept as **district backdrop scenes** loaded additively under the board (lighting, LUT, sky, distant islands). `MainMenu` → `FrequencyHub` (Lighthouse). New `FrequencyBoard` scene hosts the board. |

The old scripts are not deleted from the repository if other concepts still need them; Frequency code lives in `Assets/Frequency/` with its own assembly definitions and never references them.

### 11.3 New scripts
`FrequencySim`, `SimState`, `HouseRule`, `PatrolRule`, `ToolRule`, `Pathing` (BFS with N-E-S-W tie-break), `FrequencyLevel` (SO), `LevelAsciiIO`, `FrequencySolver`, `BoardBuilder` (spawns tile prefabs from data), `BoardPresenter`, `GridBoatView`, `PatrolView`, `HouseView`, `HighlightLayer` (instanced quads for tiles), `BoardCameraRig`, `GridInput` (tap/swipe/keys/gamepad → `Action`), `FrequencyLevelController`, `FrequencyHUD`, `HintService`, `ProgressService` (stars, gates, letters), `SaveSystem` (shared), `PlatformServices` (shared, Publishing Bible §2), `StoryPanelPlayer` (shared), `AnalyticsService`, Editor: `LevelPainterWindow`, `LevelValidator`, `SolveAllLevelsTest`.

### 11.4 Solver / validator
- **Search:** breadth-first search over `SimState` (boat tile, turn mod route period, patrol modes/positions, house ticks/states, tool charges and timers, buoy, fuel, letters ignored). States hashed with 64-bit Zobrist keys.
- **Outputs per level:** min turns to any win; min turns to Full House; **par** = min turns to Full House + Unseen; number of optimal solutions (capped at 50); dead-end ratio; required Waits; optimal path (stored for hints and the "Watch solution" debug view).
- **Budgets:** editor/CI 5M states per level (W3 boards are expected to need < 2M); runtime hints 200k states, falling back to the stored optimal path from the nearest state on it.
- **CI rule:** the EditMode test `SolveAllLevelsTest` fails if a level is unsolvable, par is stale, or the 3-star solution needs more than 60 turns.

### 11.5 Save schema (JSON in PlayerPrefs key `ssf_save`; IndexedDB on WebGL; Steam Cloud on PC)
```json
{
  "schema": 1,
  "levels": { "1-03": { "done": true, "stars": 7, "bestTurns": 9, "letter": true, "hinted": false, "skipped": false } },
  "hints": 12, "adHintsToday": 2, "adDay": "2026-12-17",
  "tools": ["decoy", "jammer"],
  "skins": { "owned": ["default", "pell"], "equipped": "pell" },
  "entitlements": { "full_campaign": true, "remove_ads": false },
  "ftue": { "undoPrompt": true, "threatToast": true },
  "settings": { "fast": false, "threatDefault": true, "contrastGrid": false, "lang": "en" },
  "lastInterstitialUtc": 0, "levelsSinceAd": 1
}
```
`stars` is a bitmask (1 Full House, 2 Unseen, 4 Par). Entitlements are re-checked against the store on launch; the save only caches them. Saves migrate by `schema` number.

### 11.6 Platform notes
- **WebGL:** boards are tiny; target **< 15 MB first load** (World 1 + hub), Worlds 2–3 as Addressables (not in the demo build). Publishing Bible §8.1 otherwise.
- **Mobile:** portrait + landscape; 30 fps is enough on Low (turn-based), 60 on Medium+. The game pauses nothing on background (no timers) but saves the undo stack so a killed app resumes mid-level.
- **PC:** Steam achievements (one per world, all letters, 180 stars, "No hints"), Steam Cloud, Steam Deck verified target.
- **Determinism:** no `Random`, no float math in Sim (ints only), so solver and runtime always agree on all platforms.

---

## 12. Analytics

Standard events from Publishing Bible §7, with `mission_*` renamed `level_*`. Frequency-specific events:

| Event | Parameters |
|---|---|
| `level_start` | level_id, attempt, entry (map / next / retry / skip_return), hints_in_stock |
| `level_end` | level_id, result (win / fail / quit), turns, par, stars_mask, undo_count, restart_count, hints_used, nudge_seen, spotted_count, duration_s |
| `level_fail_reason` | level_id, reason (seized_entered / seized_caught / engine_dry / polls_closed / quota_impossible_quit), turn, patrol_type, tile |
| `hint_used` | level_id, source (stock / ad / unlock_bonus), turn_index, stock_after |
| `nudge_shown` / `nudge_opened` | level_id, trigger (restarts / time) |
| `undo_burst` | level_id, count (sent once per attempt if ≥ 5 undos in a row) |
| `tool_used` | level_id, tool, turn, target_type |
| `letter_found` | level_id, letter_id, letters_total |
| `level_skipped` | level_id, attempts, via (ad / free) |
| `world_gate_blocked` | world, stars_have, stars_need |
| `paywall_shown` / `paywall_action` | source (world_map / results_1-20 / shop), action (buy / close / restore) |
| `star_gained` | level_id, star (full / unseen / par), first_time |

**KPIs** (on top of Publishing Bible §7):
| KPI | Target |
|---|---|
| Per-level funnel: `level_start` → first win | ≥ 85% (W1), ≥ 70% (W2), ≥ 60% (W3); flag any level more than 10 points below its neighbours |
| Drop-off between consecutive levels | ≤ 5% (flag > 8%) |
| Hint rate per level | See 5.5; flag > 25% |
| Average undos per win | 3–15 (fewer = too easy, more = unclear) |
| World 1 completion (free) | ≥ 30% of installers / web players |
| Unlock conversion (`full_campaign` or `supporter_pack`) | 4–7% of players who finish 1-20; 1.5–2.5% of all installers |
| Steam demo → wishlist | ≥ 15% |
| 3-star completion of W1 | ≥ 20% of W1 finishers (shows the mastery loop works) |

---

## 13. Production plan

Total **6 weeks** to a store-ready build (5 weeks at minimum if art is reused heavily). Art overhaul is the Frequency subset of Art Bible §13 (board tiles, houses, two boats, UI): ~3 weeks of art in parallel.

| Week | Milestone | Done when |
|---|---|---|
| 1 | **Sim core + tools** | All rules in §3 implemented in `FrequencySim` with ≥ 80 unit tests; ASCII levels load; grey-box board playable with Undo/Restart in the Editor |
| 2 | **Solver + Painter + W1 first half** | Level Painter usable; solver gives par in < 10 s for a 9×12 board; levels 1-01 to 1-10 authored; Art Bible style test scene approved on phone, WebGL and PC |
| 3 | **W1 complete + UX** | 20 W1 levels solver-validated; HUD, Results, Seized, FTUE, camera rig, input on all 3 platforms; 5 external playtesters finish W1 |
| 4 | **World 2 + art production** | W2 20 levels, Jammer/Range Boost, currents, smoke, Launch, Informer; house 3-state prefabs and tile kit in palette |
| 5 | **World 3 + story + platform services** | W3 20 levels + secret; story panels and 60 letters in; `PlatformServices` (ads/IAP/portal/Steam), save, analytics, consent; Android internal test build |
| 6 | **Polish + release prep** | Difficulty pass from playtest data, audio, localization strings frozen, store assets (§15), Publishing Bible §12 checklist; Play closed test started (14 days, runs past week 6) |

| Role | Who | Load |
|---|---|---|
| Design + code | Lead developer | Full time, 6 weeks |
| Level design | Lead + 1 helper (optional) | ~3 levels/day in weeks 2–5 |
| 3D art (tile kit, houses, boats, tower, flagship) | Lead or a contractor | ~3 weeks |
| 2D panels and portraits (≈ 22 panels) | Contractor or AI drafts painted over (Art Bible §4.4) | ~1.5 weeks |
| Audio + VO | Contractor or existing AI tools with commercial plans | ~1 week |
| Playtesters | 10–15 people (also covers Play's 12-tester rule) | Weeks 3–6 |

**Cost:** store fees per Publishing Bible §13 (≈ $125 for Web + Android + Steam; +$99/year for iOS). Optional contracting: 2D panels $0–1,200, 3D kit $0–600, audio $0–400. **Range: $125–2,300.**

---

## 14. Risks & mitigations

| Risk | Impact | Mitigation |
|---|---|---|
| 60 good levels in ~4 weeks is a lot | High | ASCII format + Painter + solver metrics; author 70, cut the weakest 10; reuse templates between worlds |
| Unsolvable or cheesy levels ship | High | CI solver test; check "optimal solutions count" (too many = no aha); playtest every level once |
| Rules too many for casual players | Medium | One element per level; Inspect card on every object; Threat preview on by default; how-to cards in Pause |
| Small tiles unreadable on phones in portrait | Medium | Max board 9×12 in W1; zoom levels; high-contrast grid; test on a 5.5" phone every week |
| Runtime hint solver too slow on low-end phones / WebGL | Medium | 200k-state budget, run over several frames, fall back to stored path |
| Feels like an existing turn-based stealth game | Medium | Original core: houses as puzzle pieces, chain reactions, broadcast range, refusal-on-spotted, engine noise; no hunting/combat; reviewed against this list before marketing |
| Free-to-unlock conversion too low on mobile | Medium | Unlock offered at the emotional peak (after 1-20 panels); supporter pack; price tests by region; web and PC premium carry revenue |
| Portal rules on external links or exclusivity | Low | One web build per portal; remove links where not allowed (verify at submission) |
| Political theme flagged by ad networks | Low | Fictional framing in all metadata; sensitive categories blocked (Publishing Bible §3.3) |

---

## 15. Release & marketing plan per platform

Order: **Web (itch + one portal) soft launch → Google Play → Steam → iOS**, per Publishing Bible §12.

### 15.1 Store listing copy
- **Title:** Signal State: Frequency
- **App Store subtitle (≤ 30):** `Stealth puzzles at sea`
- **Short description (≤ 80, Google Play):** `Turn-based stealth puzzles: slip past patrols and light up every island home.` (77 characters)
- **Long description:**
> 1948. The Halvern Isles are holding their first free election in twenty years, and only one party is allowed on the radio.
>
> You are LANTERN-7, a pirate broadcaster in a patched fishing boat. Every time you move one tile, every Coast Guard patrol moves one too. Their routes and searchlights are always visible, so plan your course, time your waits and reach every home before you slip away.
>
> • 60 handcrafted puzzles across three districts, plus a secret level
> • Houses that think for themselves: patient listeners, stubborn shutters, and neighbours who only follow each other
> • Watch word of mouth spread house by house as the island lights up
> • Decoy buoys, jammers and range boosts, each with a story
> • 60 intercepted letters tell the story of a fictional nation's first free vote
> • Unlimited undo, no timers, no energy; just you and the puzzle
>
> Every voice. Every island. Get on the air.

- Mobile listing adds: "Play the first district free. Unlock the full campaign once, no subscriptions."
- Tags/keywords: puzzle, turn-based, stealth, strategy, boats, story, offline, relaxing, 1940s.

### 15.2 Screenshot list (8, captured on High tier with poster captions)
1. Night harbour board, lanterns lit everywhere — "Light up every island"
2. Patrol routes and red vision tiles with the boat in reeds — "See every route. Plan every move."
3. A Follower chain mid-cascade — "Word gets around"
4. Stubborn house listening row — "Every home listens differently"
5. Decoy buoy luring two cutters — "Outsmart the Coast Guard"
6. Results screen with 3 stamps — "Three stars for the perfect broadcast"
7. Story panel with Amos — "A story told in 60 letters"
8. Portrait phone shot of Foundry Bay smoke + currents — "Three districts, new rules in each"

Steam adds a short GIF per mechanic; web portals use 1 and 2 as thumbnails.

### 15.3 Trailer beat sheet (30 s, 1080p60; a 15 s 9:16 cut for Shorts)
| Time | Beat |
|---|---|
| 0–3 s | Black; radio static; Amos: "They own the sea, Captain." Searchlight sweeps across a tiled sea |
| 3–8 s | One move → every patrol steps in sync (on the music beat). Text: "Every move you make…" / "…they make one too." |
| 8–14 s | Quick cuts: Skeptic filling, Stubborn window, Decoy lure, Jammer freeze |
| 14–20 s | Long Follower chain lighting a whole island; music swells |
| 20–24 s | Near miss: threat tile, Wait, cutter passes; Undo rewind effect on a capture |
| 24–28 s | Camera pulls up over a fully lit Capital Harbour at night |
| 28–30 s | Logo, "Free first district" (mobile) / "Wishlist now" (Steam) |

### 15.4 Per platform
- **Web:** itch.io page (demo + PC link) at week 6; one portal (CrazyGames or Poki per their review) in soft-launch; 2–4 weeks of level-funnel tuning before Android launch.
- **Google Play:** closed test (12 testers × 14 days, verify at submission) → open test → staged rollout 10% → 50% → 100%; pre-registration optional.
- **Steam:** "Coming Soon" page as soon as the style test is approved (target ≥ 3 months before launch, ≥ 2 weeks minimum); demo (1-01 to 1-12) for the next Next Fest; launch at $3.99 with −15%.
- **iOS:** after Android is stable; same SKUs; ATT only if IDFA is used.
- **Community:** daily GIFs of chain reactions; a weekly "par challenge" level shared on socials; press kit per Publishing Bible §9.

---

## 16. Launch checklist (Frequency-specific; shared items in Publishing Bible §6 and §12)

- [ ] `SolveAllLevelsTest` passes: 61 levels solvable, stored par = solver par
- [ ] Every level playtested by at least 1 person who did not design it; funnel targets in §5.5 met in the soft launch
- [ ] Sim determinism: the same replay file gives identical results on Android, WebGL and Windows builds
- [ ] Undo stack survives app kill and tab close; save migration from schema 0 (jam build) handled or reset cleanly
- [ ] Hints: runtime solver ≤ 1.5 s on the lowest target phone and in Firefox WebGL; fallback path works
- [ ] Portrait and landscape layouts on 5.5", 6.7", 10" tablet, 21:9 and 4:3; nothing under the notch
- [ ] Every element has an Inspect card and a colour-blind-safe shape (§8)
- [ ] Interstitial caps verified with a debug overlay: none before 1-06 or in session 1, ≤ 1 per 3 levels / 4 min, none after a fail, none after purchase
- [ ] `full_campaign` unlocks Worlds 2–3 immediately; Restore works on a fresh install (Android licence tester, iOS sandbox)
- [ ] `SS_DEMO` builds contain no World 2–3 data (check build report) and the upgrade link is allowed by each portal (verify at submission)
- [ ] All 60 letters, 22+ panels and all briefings in string tables; no hard-coded text
- [ ] Old jam scripts not referenced by Frequency scenes; `HuggingFaceTextToSpeech.cs` deleted
- [ ] Steam achievements and Cloud tested; Steam Deck gamepad-only run through W1
- [ ] Store copy says "fictional island nation"; no real parties, elections or games named in any metadata
