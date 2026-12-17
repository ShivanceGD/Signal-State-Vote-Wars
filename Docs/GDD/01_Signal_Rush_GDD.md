# Signal Rush — Game Design Document (Concept #1, Hypercasual)

> Part of the *Signal State* family. Shared rules live in:
> [00_Art_Bible.md](00_Art_Bible.md) (visuals) · [00_Publishing_Bible.md](00_Publishing_Bible.md) (ads, IAP, consent, stores, analytics) · [../Story.md](../Story.md) (world and text) · [../HybridDesign.md](../HybridDesign.md) (flagship design; system names used here match it).
> This document only adds what is specific to *Signal Rush*. Store-policy facts marked **(verify at submission)** can change.

---

## 1. Overview

| | |
|---|---|
| **Title** | *Signal Rush* (store title: **Signal Rush: Lantern Radio**, 26 chars) |
| **Logline** | One thumb, one minute, one pirate radio boat: light up as many island homes as you can before the Coast Guard boxes you in. |
| **Genre** | Hypercasual arcade / score chaser, 3D |
| **Engine** | Unity 6000.3, URP, 3D (Art Bible applies in full) |
| **Session** | 45–60 s rounds, instant retry (< 1 s from results to sailing) |
| **Audience** | 13+ on stores (content suitable for 12+; see Publishing Bible §5.3); casual mobile and web-portal players |
| **Expected rating** | PEGI 7 / ESRB E10+ / IARC 7+ (Publishing Bible §5.3) |

### 1.1 Platform fit

| Platform | Fit | Reasoning |
|---|---|---|
| **Android (Google Play)** | ★★★ | Portrait one-thumb play, 1-minute rounds, offline, rewarded-ad economy is the genre's native model. Primary revenue platform. |
| **iOS (App Store)** | ★★★ | Same build as Android. Ships after Android once revenue covers the Apple fee and Mac access (Publishing Bible §1). |
| **Web (portals + itch.io)** | ★★★ | Plays in under 10 s, tiny download, mouse and touch both natural; portals reward short-session score chasers. Primary acquisition / soft-launch platform. |
| **PC (Steam / itch.io)** | ★☆☆ | Honest assessment: a 1-minute ad-funded arcade game has little value as a premium PC product, and a standalone Steam page would struggle for wishlists. **Recommendation:** (1) itch.io Windows download, free / pay-what-you-want ($0 minimum), no ads; (2) **no standalone Steam release** — instead ship Signal Rush as the *Rush mode* inside the flagship hybrid PC release (HybridDesign §3.5), sharing chunks, skins and code. Only reconsider a standalone Steam app ($1.99, with 20+ Steam achievements and Steam leaderboards) if web DAU exceeds 5,000 for a month. |

### 1.2 Unique selling points
1. **"Paint the map with light."** Every sway lights a lantern; a cleared island glows across the water. The end-of-round pull-up shot is the share image.
2. **Chain-sway combos** — sail a tight line past a row of houses and watch the multiplier stamp climb to ×5.
3. **A world, not a theme** — a 1948 pirate-radio underdog story told in 32 collectible comic panels and character boats.
4. **Readable 3D diorama look** on a one-material budget that runs on low-end phones and in a browser tab.

### 1.3 Design pillars
1. **Thumb-first:** every action is "where the boat goes". No buttons during play.
2. **Always moving, always risky:** the boat never stops, patrols never stop ramping; the round ends by your mistake, not by a timer most of the time.
3. **Fair luck:** randomness (house decisions, layouts) is visible and bounded — pity rules, guaranteed early wins, no invisible deaths.
4. **Respectful monetization:** ads are offered, rarely imposed; nothing that affects score can be bought.

---

## 2. Story & Setting integration

The story is **flavour only** (Story.md §6.1). Nothing in Rush blocks on story.

| Story element (Story.md) | How it appears in Signal Rush |
|---|---|
| Halvern Isles, 1948, Lantern Party vs Iron Tide (§1–2) | Title card, loading telegrams, house reactions, patrol barks |
| Old Amos (§3) | One telegram line before each round (pool of 40, 13–14 per district; e.g. Story.md §7 briefings shortened). Tutorial voice (Story.md §7 tutorial lines 1, 2, 3, 5; line 4 about fuel is replaced: *"Pell leaves boosters floating around. I don't ask how."*) |
| Districts (§4) | Three **map sets**: Fisher's Reach → Foundry Bay → Capital Harbour, each with its own chunks, palette and patrol rules |
| Main story (§5) | **32 comic panels**, one unlocked every 10 rounds: Prologue 6, Act 1 6, Act 2 8, Act 3 8, ending 4. Rush follows the **Truth path** and ends on *The Lantern Shines*; *Hollow Victory* and *Static Again* panels are bonus unlocks (see §6.4) |
| Characters' boats (§6.1) | Skins: Pell's smuggler skiff, Mags's tugboat, Varro's captured cutter, etc. |
| Seized (§7) | Round-end stamp *"SEIZED. Commander Varro's crew tows your boat to harbour."* |
| Time up | *"Polls closed. {N} lanterns lit in {District}."* |

Commander Varro's patrols are the enemy in every round; Capital Harbour daily challenges sometimes feature her two-searchlight boss cutter (Art Bible §6).

---

## 3. Core Gameplay

### 3.1 Moment-to-moment loop (2–5 s)
Steer toward a house → it enters the **broadcast circle** → its **listen meter** fills → it decides (lantern lights or shutters slam) → the combo window resets → steer to the next house while staying out of searchlights.

### 3.2 Session loop (~60 s round + ~15 s between rounds)
1. Home screen shows the generated island cluster; Amos's telegram line types in (skippable, 2 s).
2. **Drag anywhere** to start; the boat sails.
3. Sway houses, chain combos, clear islands (**Landslide!**), grab pickups, dodge patrols that ramp every 15 s.
4. Round ends: **Seized** or **Polls closed** (timer).
5. Optional rewarded **Keep the Signal** continue (once per round).
6. Results: score, best, coins, comic-panel progress (x/10), optional **double coins** ad → **tap to sail again** (new seed).

### 3.3 Long-term loop (days–weeks)
Coins → skins, flags and wake trails · lifetime lanterns → unlock Foundry Bay and Capital Harbour · every 10 rounds → a comic panel · daily district challenge + 7-day login track · weekly event leaderboard.

### 3.4 Mechanics and tuning

All numbers live in ScriptableObjects (§11.3) so they can be tuned without code. Units: 1 u = 1 Unity metre; the boat is ~3 u long.

**Boat (reworked `BoatController`)**
| Parameter | Value | Note |
|---|---|---|
| Cruise speed | 8.0 u/s | Always on; reaches cruise in 0.6 s |
| Max turn rate | 200°/s | Heading eases toward the target with 0.08 s smoothing |
| Boost pickup | 12 u/s for 3.0 s | Replaces the current `speedIncrease`/`setSpeedTimer` |
| Island collision | Slide along shore, lose 40% speed for 0.4 s | No death on collision |
| Fuel | **Removed** in Rush | The timer and patrols are the pressure; one-thumb design has no room for a resource bar |

**Broadcast and houses (reworked `HouseManager`)**
| Parameter | Reach | Foundry | Capital |
|---|---|---|---|
| Broadcast radius | 6.0 u | 6.0 u | 6.0 u |
| Listen time to decide | 1.0 s | 1.2 s | 1.4 s |
| Meter decay outside radius | 50% of full per second (no instant reset) | same | same |
| Yes chance | 65% | 60% | 55% |
| Pity rule | After 2 refusals in a row, next house +20% | same | same |
| FTUE override | First 5 lifetime rounds: 80%; the tutorial's first 3 houses: 100% | | |

- Several houses can fill at once ("multi-sway"); each counts separately for combo.
- A decided house never changes again in that round (as now).
- The current static `VoteCount` becomes a per-round value on `RushController` (fixes the reset bug).

**Combo**
| Combo count | Multiplier | Stamp |
|---|---|---|
| 1–2 | ×1 | — |
| 3–5 | ×2 | "ON AIR ×2" |
| 6–9 | ×3 | "LOUD & CLEAR ×3" |
| 10–14 | ×4 | "THE ISLES ARE LISTENING ×4" |
| 15+ | ×5 (cap) | "LANTERN STORM ×5" |
- **Combo window:** 3.5 s, refilled to full on each sway. A refusal does not break the combo but removes 1.0 s from the window. Window empty → combo resets to 0.

**Score**
| Event | Points |
|---|---|
| House swayed | 100 × multiplier |
| Island cleared (all houses decided) | +200 × multiplier |
| **Landslide** (island cleared with ≥ 75% swayed) | +500 × multiplier, **+4 s** on the timer, 0.5 s slow-mo + camera pull-up |
| Near miss (inside a searchlight cone < 0.5 s and escaped) | +50 (max 10 per round) |
| Pell's Crate picked up | +5 coins, no points |

**Round timer ("polls close")**
- 60 s base. Landslides add 4 s each; total round length capped at **75 s**.
- Expected outcomes (tuning target): average player is **Seized at 40–55 s**; skilled players reach the timer.

**Patrols (reworked `EnemyMover`, HybridDesign §3.2 alert states)**
| Time in round | 0 s | 15 s | 30 s | 45 s | 60 s+ |
|---|---|---|---|---|---|
| Active patrols (Reach) | 1 | 2 | 3 | 4 | 4 |
| Active patrols (Foundry) | 2 | 3 | 4 | 4 | 5 |
| Active patrols (Capital) | 2 | 3 | 4 | 5 | 5 |
| Patrol speed | 5.5 u/s | 6.0 | 6.5 | 7.0 | 7.5 |
| Chase speed | patrol speed + 1.0 u/s (so at 45 s+ a chaser is faster than the boat at cruise; use islands and boosts) |
| Searchlight cone | 11 u long, 60° wide (12 u / 70° in Capital) |

- **Detection:** inside the cone, or within a 4 u all-round bubble. Detected for 0.5 s continuous → **Suspicious (?)** → after another 0.3 s → **Chase (!)**.
- **Seize:** while a chaser is within 2.2 u, the seize ring around your boat fills over **2.0 s** (1.6 s in Capital); drains at 2× speed when you get clear. Full = Seized.
- **Lost:** player farther than 15 u from every chaser for 2.5 s → patrol returns to its loop.
- **Spawn:** new patrols enter from the arena edge, ≥ 25 u from the player, telegraphed 1.5 s earlier by a red edge-of-screen siren arrow.
- Patrols loop forever (no self-destruct, fixes current bug). FTUE: first 5 lifetime rounds cap at 2 patrols.

**Pickups (reworked `PickupSpwanner` → `PickupSpawner`)**
| Pickup | Effect | Spawn | Max on map |
|---|---|---|---|
| Boost (cyan chevron) | 12 u/s for 3 s | every 8–12 s | 2 |
| Signal Flare (amber) | Broadcast radius ×1.5 for 5 s | every 15–20 s | 1 |
| Pell's Crate (barrel model) | +5 coins | 2–3 fixed sockets per layout, no respawn | 3 |

**Continue ("Keep the Signal", rewarded)**: revive in place, all patrols pushed to ≥ 15 u and set to Lost, 3 s of invulnerability, combo and timer kept. Max 1 per round.

### 3.5 Fail and edge cases
- No soft-locks: there is no fuel, and the boat can always move.
- App/tab loses focus → auto-pause, timer stops (Publishing Bible §11).
- Relaxed mode (Publishing Bible §11): timer ×1.5, patrols −25% speed; scores go to a separate leaderboard tagged "Relaxed".

---

## 4. Controls per platform

Defined once with the Input System action map `Rush` (`Steer` vector2, `Pause`) — a subset of the Hybrid map.

| Action | Mobile (touch, portrait) | Web (mouse / keyboard / touch) | PC (keyboard / gamepad) |
|---|---|---|---|
| Start round | Touch and drag anywhere | Click-drag, any arrow/WASD key, or touch | Any key / left stick / A |
| Steer | **Relative drag:** touch-down sets an anchor; the drag direction (dead zone 12 px) sets the target heading in camera space. Lifting the finger keeps the current heading | Mouse: hold button, boat heads toward the cursor. Keyboard: WASD/arrows = 8-direction heading. Touch: same as mobile. Last-used device wins automatically | WASD/arrows (8-direction), or A/D = rotate left/right (option). Gamepad left stick = absolute heading |
| Pause | Pause icon (top-left), Android back button | Esc / P, pause icon | Esc / Start |
| Retry on results | Tap anywhere outside buttons | Click / Space / Enter | Space / Enter / A |
| Accept continue | "Keep the Signal" button | Button / Enter | Button / A |

Options: left-handed layout (mirrors pause and shop buttons), steering sensitivity (0.5–1.5×), haptics on/off, rotate mode on keyboard.

---

## 5. Content & Level design

### 5.1 Procedural island clusters
Each round builds an arena from **island chunks** (prefabs cut from the existing Level 1/2/3 scenes and re-skinned per the Art Bible).

| Rule | Value |
|---|---|
| Arena | 90 × 90 u of water, rock/fog boundary ring |
| Islands per round | 3–5 (Reach 3–4, Foundry 4–5, Capital 4–5) |
| Houses per island | 4–8 sockets; 18–30 houses per round |
| Placement | Poisson-disk; island radius 10–16 u; **min water channel 7 u** (boat + patrol width) |
| Player start | Arena edge, facing centre, ≥ 25 u from the first patrol |
| Pickup sockets | 6–10 water sockets from the chunks + 2–3 crate sockets |
| Patrol routes | 4–6 waypoints sampled around island perimeters, 10 u offset from shore |
| Navigation | `NavMeshSurface` (AI Navigation package) rebaked at round start; budget ≤ 150 ms on a mid-range phone, hidden under the 2 s telegram |
| Validation | Flood-fill check: every house socket reachable within 6 u by water; otherwise reroll (max 5 tries, then use a hand-made fallback layout) |
| Seeds | Normal rounds: random. Daily challenge: `hash(UTC date + district)` so every player gets the same map |

### 5.2 Difficulty curve
- **Within a round:** the patrol ramp table in §3.4 (time-based).
- **Across districts:** listen time ↑, yes chance ↓, more patrols, Capital adds 2–3 **static searchlight towers** (sweep 90° every 4 s) and Foundry adds **smoke clouds** (hide the player from cones, but also hide houses).
- **Across lifetime:** FTUE softening for the first 5 rounds (80% yes, max 2 patrols). No hidden dynamic difficulty after that, so leaderboards stay fair.

### 5.3 Districts and unlocks
| District | Unlock | Signature | Coin bonus |
|---|---|---|---|
| Fisher's Reach | Start | Golden afternoon, wooden piers, few patrols | ×1.0 |
| Foundry Bay | 300 lifetime lanterns (≈ end of day 1) | Smoke clouds, cranes, 2 starting patrols | ×1.2 |
| Capital Harbour | 1,000 lifetime lanterns (≈ day 3–4) | Night, searchlight towers, faster seize | ×1.4 |

### 5.4 Launch content
| Item | Count |
|---|---|
| District map sets | 3 |
| Island chunks | 24 (8 per district) |
| Hand-made fallback layouts | 3 (1 per district) |
| House variants | 8 × 3 states (shared with all concepts) |
| Boat skins | 14 (default LANTERN-7 + 10 coin skins + 3 special unlocks) |
| Flags | 10 |
| Wake trails | 6 |
| Comic panels | 32 |
| Amos round lines | 40 |
| Daily-challenge modifiers | 7 (one per weekday) |
| Achievements (Play Games / Game Center / itch none) | 20 |

**Daily modifiers:** Mon *Curfew Night* (Capital lighting in any district) · Tue *Pell's Run* (double boosts) · Wed *Shift Change* (all houses Foundry rules, 2× crates) · Thu *Fog Bank* (cones shorter, vision shorter) · Fri *Loudspeaker* (radius 8 u, patrols +1) · Sat *Varro's Patrol* (boss cutter joins at 30 s) · Sun *Landslide Sunday* (Landslide +6 s).

---

## 6. Progression & Economy

### 6.1 Currency
**Coins** only (brass, Art Bible §3). There are **no gameplay upgrades** in Signal Rush — score depends only on skill, which keeps leaderboards fair and respects the Publishing Bible's no-pay-to-win rule. (Parts exist only in the Hybrid/Campaign.)

### 6.2 Sources
| Source | Amount | Cap |
|---|---|---|
| Round end | `floor(score / 100) × district bonus` | 150 per round |
| Pell's Crates | 5 each, 2–3 per round | — |
| Rewarded "double coins" (results) | +100% of that round's coins | 1 per round |
| Rewarded "Pell's Tip" (shop) | 50 coins | 3 per day |
| Daily login track (7 days, loops) | 50 / 75 / 100 / 125 / 150 / 200 / 250 + day-7 skin on the first loop (Pell's Skiff) | 1 per day |
| Daily challenge, first finish over target score | 150 | 1 per day |
| Weekly event top 50% / top 10% (local or online board) | 300 / 600 | weekly |
| Achievements | 25–200 each, 1,500 total | one-time |
| IAP coin packs | see §7 | — |

### 6.3 Sinks
| Item | Price | Count | Total |
|---|---|---|---|
| Common skin | 500 | 4 | 2,000 |
| Rare skin | 1,500 | 4 | 6,000 |
| Epic skin | 4,000 | 2 | 8,000 |
| Flag | 250 | 8 (+2 free) | 2,000 |
| Wake trail | 750 | 5 (+1 free) | 3,750 |
| **Whole coin catalogue** | | | **21,750** (≈ 25–30 days of regular play) |

Non-purchasable skins: **Pell's Skiff** (login day 7), **Varro's Captured Cutter** (all 32 panels), **Golden Lantern** (`supporter_pack`). Three skins also come in `skin_pack_harbour` and can be bought with coins (Mags's Tugboat 1,500, Newspaper Hull 1,500, Parade Float 4,000).

Monthly drop: 1 skin + 1 flag (1,500 + 250 coins).

### 6.4 Unlock schedule
| Lifetime round | Unlock |
|---|---|
| 0 | Tutorial island (§10.3) |
| 1 | Normal rounds, Reach |
| 3 | Shop button appears; first "Pell's Tip" ad offer |
| 5 | FTUE softening ends; interstitials eligible (not in first session); local leaderboard |
| 10 | First comic panel; every 10 rounds afterwards |
| 15 | Daily challenge |
| 300 lanterns | Foundry Bay (telegram from Mags) |
| 1,000 lanterns | Capital Harbour (telegram from Calder) |
| 320 | Panel 32 (*The Lantern Shines*) + Varro's Cutter skin |
| 320+ | Bonus panels *Hollow Victory* / *Static Again* every 25 rounds, then rotating "alt-history" telegrams |

### 6.5 First 7 days (planning model, average engaged player)
Assumptions: ~1.3 min per round including menus; rewarded doubles taken ~2× per day; Pell's Tip ignored in this model.

| Day | Rounds | Avg coins / round | Round coins | Ad doubles | Login | Daily chall. | Day total | Cumulative | Typical unlock / purchase |
|---|---|---|---|---|---|---|---|---|---|
| 1 | 20 | 25 | 500 | 50 | 50 | — | 600 | 600 | Panels 1–2; first common skin (500) |
| 2 | 15 | 30 | 450 | 60 | 75 | 150 | 735 | 1,335 | Foundry Bay; flag |
| 3 | 14 | 35 | 490 | 70 | 100 | 150 | 810 | 2,145 | First rare skin (1,500) |
| 4 | 12 | 38 | 456 | 76 | 125 | 150 | 807 | 2,952 | Capital Harbour; panels 6–7 |
| 5 | 12 | 40 | 480 | 80 | 150 | 150 | 860 | 3,812 | Wake trail + flag |
| 6 | 10 | 42 | 420 | 84 | 200 | 150 | 854 | 4,666 | Second rare skin |
| 7 | 12 | 45 | 540 | 90 | 250 | 150 | 1,030 | 5,696 | Pell's Skiff (login); panel 9 |

Check: a purchase roughly every 1–2 days; catalogue ~25% done after a week. If D7 cumulative exceeds 7,000 in soft-launch data, raise the coin divisor from 100 to 120.

---

## 7. Monetization & Ads

All calls go through `PlatformServices` with `AdPacing` rules (Publishing Bible §2–§4). Placements below are **concept-specific**; shared format rules are in Publishing Bible §3.1.

### 7.1 Mobile (Android / iOS)
| Placement ID | Type | Trigger | Reward | Caps |
|---|---|---|---|---|
| `rw_continue` | Rewarded | On Seized, if score ≥ 1,000 or ≥ 50% of best | Keep the Signal (§3.4) | 1 per round; not in tutorial or daily challenge |
| `rw_double_coins` | Rewarded | Results screen | ×2 round coins | 1 per round |
| `rw_pells_tip` | Rewarded | Shop button | 50 coins | 3 per day |
| `rw_headstart` | Rewarded | Pre-round button (from round 10) | Start at combo 3 (×2) | 3 per day; off in daily challenge and weekly event |
| `int_round_end` | Interstitial | Between results and next round | — | Not in first session or lifetime rounds < 5; min **3 rounds** and **180 s** since the last interstitial **or** rewarded ad; never after a new personal best or after a round shorter than 15 s; max 15 per day |

- Total rewarded cap: 15 per day. Interstitials pause audio; resume with a 1 s "Ready…" before control returns.
- Banners: none (Publishing Bible §3.1).

**IAP (Publishing Bible §4 SKU names)**
| SKU | Price | Signal Rush contents |
|---|---|---|
| `remove_ads` | $2.99 | No interstitials; rewarded stay optional |
| `supporter_pack` | $4.99 | Remove Ads + Golden Lantern skin + 500 coins + supporter flag |
| `skin_pack_harbour` | $1.99 | Mags's Tugboat, Newspaper Hull, Parade Float |
| `coins_small` | $0.99 | 600 coins |
| `coins_medium` | $2.99 | 2,000 coins |
| `coins_large` | $6.99 | 5,000 coins |

`full_campaign` is not used. Restore Purchases in Settings on both stores. Starter offer: after round 20, `supporter_pack` shown once as a card (no countdown timers, no fake discounts).

### 7.2 Web
| Portal | Rewarded | Midgame/commercial break | Notes |
|---|---|---|---|
| CrazyGames / Poki / GameDistribution | `rw_continue`, `rw_double_coins`, `rw_pells_tip` (same caps) | Same pacing as `int_round_end`; also allowed on returning to Home after ≥ 3 rounds | Call `gameplayStart/Stop` on round start/end and pause; CrazyGames `happytime()` on Landslide and new best. Portal rules on links and exclusivity **(verify at submission)** |
| itch.io web | None | None | "Get it on Google Play" link on results every 10th round |

No IAP on web. Coins earned on web are local to that portal build.

### 7.3 PC
itch.io download: no ads, no shop purchases with money; all skins earned with coins (prices ×0.75). Inside the Hybrid Steam release: same, premium (HybridDesign §5).

### 7.4 Never monetized
Score multipliers beyond `rw_headstart`; extra time; seize-meter or patrol changes; comic panels; districts; daily-challenge attempts (unlimited, free); leaderboard placement. No energy/lives, no loot boxes, no paid currency gacha.

### 7.5 LiveOps calendar
| Cadence | Content | Effort |
|---|---|---|
| Daily | District challenge (seeded, modifier of the weekday), login track | 0 (automatic) |
| Weekly (Mon 00:00 UTC) | Event leaderboard with a theme (e.g. *Fog Week*, *Double Patrols*), 300/600 coin rewards | Config only (remote config JSON) |
| Monthly | 1 skin + 1 flag drop, 3 new Amos lines | ~3 days art |
| Seasonal | *Lantern Festival* (winter): blue lanterns, festival skin, 2× panel progress for 7 days | ~1 week |

Remote config via Unity Remote Config (or a static JSON on the web host) holds: daily modifier table, weekly theme, ad caps, coin divisor.

---

## 8. Visual direction

Applies [00_Art_Bible.md](00_Art_Bible.md) fully (palette texture, `SG_ToonLit`, `SG_Water`, `SG_Searchlight`, house 3 states, propaganda-print UI). Differences for Signal Rush:

| Area | Signal Rush specifics |
|---|---|
| **Orientation** | **Portrait** on phones (9:16 to 9:21); landscape and portrait on web; landscape on PC. Differs from the landscape-only HUD in Art Bible §10 |
| **Camera** | Cinemachine follow, pitch **62°** (higher than the Art Bible's 55° so more water is visible ahead), height 30 u portrait / 24 u landscape, look-ahead 4 u in the heading direction, damping 0.25 s. Zoom out +10% per chasing patrol (max +25%). Landslide: 0.6 s pull-up to 45 u and back. Results: pull-up to an overview of the whole arena (lantern shot, Art Bible §5) |
| **Readability** | Houses 1.2× scale vs campaign; ? pennant always visible; listen meter is a ground ring that fills amber; the combo window is a thin amber arc around the boat |
| **Juice** | Sway: lantern ignite + 30-particle leaflet burst + 2-frame hit-stop at ×4/×5 combo. Landslide: every lantern on the island pulses, "LANDSLIDE!" stamp, slow-mo 0.5 s. Seized: screen desaturates, red stamp, siren flashes |
| **Districts** | Same palettes as Art Bible §3; Capital night relies on emissive lanterns and searchlights — keep cones readable at Low tier |
| **Budget** | Whole scene ≤ 120k tris on mobile/web (below the Art Bible's 150k, since procedural chunks can overlap the view). Swayed-house glow = emissive + sprite halo on Low/Medium; real point lights only on High (max 8 nearest) |
| **Skins** | 14 hulls use the boat livery exception (Art Bible §4.2); one 256×256 livery texture each; flags are cloth-sim-free vertex-animated quads |

**Key screens:** Home (live arena diorama, boat idling, "DRAG TO SAIL" poster banner), HUD, Continue card, Results (lantern overview + stamps), Shop (boat on a turntable in the Lighthouse workshop), Panel viewer (halftone comic pages).

**Portrait HUD**
```
┌──────────────────────────┐
│ [⏸]   ⏱ 0:42    [coin 312]│
│        SCORE 4,850        │
│     ×3 LOUD & CLEAR       │
│                          │
│      ( 3D game view )     │
│                          │
│ ◄ siren arrow (spawn)     │
│                          │
│   (drag anywhere to steer)│
└──────────────────────────┘
```

---

## 9. Audio

Shared direction: Art Bible §12. Rush specifics:

| Element | Spec |
|---|---|
| Music | One 120 BPM swing loop per district (60–90 s), **4 stems**: base (always), percussion (combo ≥ ×2), brass (×4+), chase layer (any patrol in Chase). Crossfade 0.5 s |
| Sway sting | Bell/clarinet note that **rises one semitone per combo step** (8 steps, then repeats an octave up) |
| Refusal | Shutter slam + muttered line (3 variants per district) |
| Landslide | 2 s brass fanfare, music ducks −6 dB |
| Patrol | Siren on Chase, bark text + voice (Story.md §7 patrol barks), seize-meter heartbeat ticks |
| Seized | Rubber-stamp thud + foghorn |
| Amos | 40 short round lines (2–4 s, old-radio filter); tutorial 5 lines |
| Haptics (mobile) | Light tick per sway, medium on Landslide, heavy on Seized; off switch in Settings |
| Web | All audio starts on the first input (autoplay rules); mute when tab hidden |
| Format | Vorbis, mono SFX, music streamed; total audio ≤ 6 MB in the first web download |

---

## 10. UI/UX

### 10.1 Screen flow
```
 [Boot/Splash] ─► [Consent (EEA/UK; ATT explainer iOS, after round 3)]
        │
        ▼
 [Home / Arena diorama] ◄────────────────────────────────┐
   │  drag            │ buttons                           │
   ▼                  ├─► [Shop: Skins|Flags|Trails|Coins]│
 [Round HUD] ─pause─► [Pause] ─► Home                     │
   │ seized/time      ├─► [Daily Challenge] ─► Round HUD  │
   ▼                  ├─► [Panels archive]                │
 [Continue offer]?    ├─► [Leaderboard]                   │
   │                  └─► [Settings] ─► [Credits][Privacy]│
   ▼                                                      │
 [Results] ─► (interstitial if paced) ─► new seed ────────┘
   ├─► [Panel unlocked popup] (every 10 rounds)
   └─► [District unlocked telegram]
```

### 10.2 Screens
| Screen | Contents |
|---|---|
| Splash | Logo stamp, Unity splash as licence requires |
| Consent | UMP form (EEA/UK); ATT explainer + prompt on iOS after round 3 |
| Home | Arena diorama, district selector (locked ones show lantern counts), best score, coin count, Daily/Shop/Panels/Leaderboard/Settings buttons, Amos telegram line |
| Round HUD | Pause, timer, coins, score, combo stamp, siren arrows |
| Pause | Resume, Restart, Home, Settings |
| Continue offer | "Keep the Signal?" card, 5 s auto-dismiss, reward shown before ad |
| Results | Stamp (SEIZED / POLLS CLOSED), score, best, sways, Landslides, coins, ×2 button, panel progress bar x/10, Retry, Home |
| Shop | Turntable boat, tabs, prices, IAP tab (mobile), Restore Purchases |
| Daily Challenge | Today's modifier, target score, best today, time to reset |
| Panels archive | 32 panels in comic pages, locked silhouettes with "Round N" |
| Leaderboard | Daily / weekly / all-time; Relaxed tab |
| Settings | Graphics tier, music/SFX, haptics, steering sensitivity, left-handed, relaxed mode, reduce flashes/shake, language, privacy, restore purchases, credits |
| Credits | Per Publishing Bible §6 |

### 10.3 FTUE (round 0, fixed tutorial island, ~60 s)
1. Boat idles; Amos: *"Drag to steer. Gently, she's older than me."* A ghost finger loops on screen until the first drag ≥ 40 px.
2. Three houses in a line ahead (100% yes). Amos: *"See that circle? Keep a house inside it…"* First sway → lantern + "We're with you!" popup.
3. Second and third sways within 3.5 s → "ON AIR ×2" stamp; tooltip: *"Keep them coming!"*
4. Fourth house is scripted to refuse. Amos line 3 (*"Red means they're not ready. Move on."*).
5. Finish the island (6 houses) → first **Landslide!**, +4 s explained by a timer flash.
6. A slow patrol (4.5 u/s) enters with a siren arrow. Amos line 5. Seize ring demo: if caught, the tutorial resets the patrol instead of ending.
7. Boost pickup placed on the escape line; Amos: *"Pell leaves boosters floating around."*
8. Timer runs out at 30 s → Results with guaranteed 150 coins → "Sail again" goes straight into round 1. No ads, no shop prompt.
Each step logs `tutorial_step`. Skippable from Settings for reinstalls (save flag).

---

## 11. Technical design

### 11.1 Systems
`RushController` (round state machine, timer, score, end conditions) · `ComboSystem` · `IslandGenerator` · `PatrolDirector` (ramp, spawns) · `SteerInput` · `HUDController` · `ResultsController` · `EconomyService` · `SaveSystem` · `DailySeedService` · `PlatformServices` (+ `AdPacing`) · `AnalyticsService` · `PanelUnlocks` · `QualityTierService`.

### 11.2 Existing code
| Script | Action |
|---|---|
| `Assets/Scripts/Player Scripts/BoatController.cs` | **Changed:** reads `SteerInput` (Input System) instead of `Input.GetKey`; auto-forward at cruise; heading-based steering; fuel code removed for Rush (kept behind `useFuel` for Hybrid); boost via `BoostPickup`; reverse bug irrelevant (no reverse) |
| `Assets/Scripts/Houses Scripts/HouseManager.cs` | **Changed:** listen meter with decay, chance from `DistrictData`, 3-state visuals (Art Bible §5), raises `OnDecided(house, swayed)` event; static `VoteCount` removed |
| `Assets/Scripts/Enemy Script/EnemyMover.cs` | **Changed:** alert states, cone + bubble detection, visible seize meter, looping routes, no `Destroy`; `Scramble()` reused for the continue push-back |
| `Assets/Scripts/Spwanner/PickupSpwanner.cs` | **Changed/renamed** `PickupSpawner.cs` (file name matches class): socket list from the generator, per-type intervals and caps |
| `Assets/GameManager.cs` | **Replaced** by `RushController` + `HUDController` |
| `Assets/Scripts/CameraFollow.cs` | **Removed**, replaced by Cinemachine rig (`LateUpdate`, look-ahead) |
| `Assets/Scripts/Generic Scripts/MainMenu.cs` | **Replaced** by Home screen controller; Quit hidden on web |
| `Assets/Scripts/HuggingFaceTextToSpeech.cs` | **Deleted** (API key risk, Publishing Bible §6) |
| Scenes `Level 1/2/3` | Source for chunk prefabs; not shipped as scenes in Rush |
| Scene `MainMenu` | Replaced by `Boot` + `Rush` (single gameplay scene, arena regenerated in place for instant retry) |

### 11.3 Data (ScriptableObjects)
| Asset | Key fields |
|---|---|
| `MissionData` (Rush profile, shared schema with Hybrid) | `mode = Rush`, `district`, `baseTime 60`, `timeCap 75`, `rampCurve`, `starThresholds` (unused) |
| `DistrictData` | palette/LUT, chunk list, listen time, yes chance, seize time, patrol table, coin bonus, music stems |
| `IslandChunkData` | prefab, radius, house sockets, pickup sockets, crate sockets, waypoint ring |
| `PatrolRampData` | time → count/speed/cone (AnimationCurve per district) |
| `ComboData` | thresholds, multipliers, window, refusal penalty, stamp strings (localization keys) |
| `CosmeticData` | id, type (skin/flag/trail), price, rarity, unlock rule, prefab/texture |
| `PanelData` | index, act, image, caption key |
| `AdPacingData` | caps from §7, remote-config overridable |

### 11.4 Save data (JSON in PlayerPrefs, key `ss_rush_save`)
```json
{
  "version": 1,
  "coins": 0,
  "lifetimeRounds": 0,
  "lifetimeLanterns": 0,
  "bestScore": { "reach": 0, "foundry": 0, "capital": 0 },
  "districtsUnlocked": ["reach"],
  "panelsUnlocked": 0,
  "owned": ["skin_lantern7", "flag_lantern", "trail_foam"],
  "equipped": { "skin": "skin_lantern7", "flag": "flag_lantern", "trail": "trail_foam" },
  "login": { "lastDayUtc": "2026-12-17", "streakDay": 1, "firstLoopDone": false },
  "daily": { "dayUtc": "2026-12-17", "best": 0, "rewardClaimed": false },
  "weekly": { "weekId": "2026-W51", "best": 0 },
  "adCounters": { "dayUtc": "2026-12-17", "rewarded": 0, "interstitial": 0, "pellsTip": 0, "headstart": 0, "lastAdTime": 0, "roundsSinceInterstitial": 0 },
  "iap": { "removeAds": false, "supporter": false },
  "tutorialDone": false,
  "settings": { "tier": "auto", "music": 0.8, "sfx": 1.0, "haptics": true, "sensitivity": 1.0, "leftHanded": false, "relaxed": false, "reduceFlash": false, "lang": "en" }
}
```
Migration by `version`; save after every round end, purchase and setting change (`PlayerPrefs.Save()`). IAP entitlements are re-validated from the store on launch (Restore).

### 11.5 Platform notes
- **Single scene, no reloads:** retry regenerates the arena in place with chunk pooling (target ≤ 300 ms incl. NavMesh bake on mid-range Android).
- **WebGL:** first download **≤ 15 MB** Brotli (Reach + UI + audio); Foundry and Capital chunks via Addressables (~4 MB each) downloaded in the background after round 2. Medium tier default, auto-drop to Low (Art Bible §9).
- **Android/iOS:** portrait lock (both portrait orientations), IL2CPP ARM64, `.aab`; haptics via a small native wrapper (Android `Vibrator`, iOS `UIImpactFeedbackGenerator`); Android back = pause/close popup.
- **Leaderboards:** local always; online via Unity Gaming Services Leaderboards behind `PlatformServices` (Play Games / Game Center optional); score submissions include round duration and sway count, server rejects > 1,200 points/s.
- **Defines:** `SS_ADS`, `SS_IAP`, `SS_PORTAL_*`, `SS_PREMIUM` (itch PC) per Publishing Bible §2.

---

## 12. Analytics

Standard events: Publishing Bible §7. Rush rounds are sent as `mission_start` / `mission_end` with `mission_id = "rush_<district>"` (or `"daily_<date>"`), plus these extra events:

| Event | Parameters |
|---|---|
| `round_detail` | district, seed_type (random/daily/weekly), score, sways, refusals, combo_max, landslides, near_misses, end_cause (seized/time), duration_s, patrols_at_end, continue_used, headstart_used |
| `combo_break` | combo_count, cause (window/seized), time_in_round (sampled 10%) |
| `landslide` | island_houses, swayed_pct, time_in_round |
| `continue_offer` | score, best, accepted |
| `retry_latency` | ms from results shown to next drag |
| `panel_unlocked` | panel_index, lifetime_rounds |
| `district_unlocked` | district, lifetime_rounds, days_since_install |
| `cosmetic_equipped` / `cosmetic_bought` | item_id, price, coins_after |
| `daily_challenge` | day, modifier, attempts, best, reward_claimed |
| `generator_fallback` | district, rerolls |

**Concept KPIs (planning targets; Publishing Bible §7 for shared ones)**
| KPI | Target |
|---|---|
| Rounds per DAU | ≥ 15 mobile, ≥ 10 web |
| Retry within 5 s of results | ≥ 70% |
| Median round length | 40–55 s |
| Time from page open to first drag (web) | ≤ 10 s median |
| `rw_continue` accept rate | 25–35% |
| Rewarded ads per DAU | 3–5 mobile, 2–3 web |
| Interstitials per DAU | ≤ 6 |
| D1 / D7 retention (mobile) | ≥ 40% / ≥ 12% |
| Generator fallback rate | < 1% of rounds |

---

## 13. Production plan

Scope: **~3 weeks code + ~4 weeks art in parallel**, then store testing. Art follows Art Bible §13 but only for Rush's needs (no workshop upgrades, no story-mission dressing).

| Milestone | Weeks | Done when |
|---|---|---|
| **M0 Prototype** | 0.5 | Greybox: auto-move + drag steering on a phone, listen meter, one hand-placed island; feels good in a 5-person hallway test |
| **M1 Core round** | 1 | Combo, Landslide, patrol alert states + seize ring, ramp table, results, retry < 1 s; round tuned to 40–55 s median for testers |
| **M2 Generator + districts** | 1 | `IslandGenerator` with 24 greybox chunks, validation + fallback, daily seed, 3 `DistrictData` presets |
| **M3 Meta + services** | 0.5–1 | Save, coins, shop, panels, login track, `PlatformServices` (ads test mode, IAP sandbox, portal SDK), analytics, consent |
| **Art A** (parallel W1–2) | 2 | Style test scene approved on phone/web/PC; palette conversion; house states; player boat + cutter |
| **Art B** (parallel W3–4) | 2 | 24 chunks dressed, 14 skins, UI pass, 32 panels (8 final + 24 drafts at soft launch, rest by D+30) |
| **M4 Polish + web soft launch** | 1 | Juice, audio stems, FTUE, ≤ 15 MB web build; itch.io + CrazyGames basic launch |
| **M5 Mobile** | 2+ | Play closed test (12+ testers, 14 consecutive days — **verify at submission**) → open test → staged production; iOS after |

**Calendar:** ~5 weeks to web soft launch, ~7–8 weeks to Google Play production.

**Team:** 1 programmer/designer (lead) · 1 3D/UI artist (part-time OK) · audio from licensed AI tools + cleanup (commercial-use plans; Publishing Bible §6) · 12–20 volunteer testers · optional freelance comic artist for 32 panels (~$15–40 per panel if outsourced).

**Cost:** base launch costs per Publishing Bible §13 (about $125 + tool subscriptions). Signal Rush adds: $0 Steam (no standalone app), optional panel art $500–1,300, marketing CPI test $100–300. Apple $99/year only when iOS ships.

---

## 14. Risks & mitigations

| Risk | Impact | Mitigation |
|---|---|---|
| Crowded hypercasual market; low organic discovery | High | Web portals first for free traffic; test 15 s vertical clips before investing; the lantern-map visual is the hook in every creative |
| 50/50-style randomness feels unfair | High | Yes chance 55–65%, pity rule, refusals do not break combo, FTUE guarantees |
| Runtime NavMesh bake too slow on WebGL/low-end phones | Medium | Budget 150 ms; pre-baked per-layout NavMesh cache for the 3 fallbacks; reduce arena to 70 u on Low tier |
| Generator makes unwinnable or ugly layouts | Medium | Reachability validation, reroll, fallback layouts, `generator_fallback` analytics, designer review of 100 seeds per district |
| Ad fatigue lowers retention | Medium | Strict caps (§7.1), no ad after a new best, Remove Ads at $2.99, A/B test interstitial spacing 3 vs 4 rounds |
| Political theme triggers ad-network sensitivity | Medium | Fictional-only metadata, sensitive-category blocks (Publishing Bible §3.3) |
| Portrait (mobile) vs landscape (web/PC) doubles UI work | Medium | One responsive canvas with two layout presets; camera height by aspect; test 9:21, 9:16, 4:3, 16:9 every build |
| No upgrades → weak long-term retention | Medium | Daily/weekly boards, panels every 10 rounds, monthly drops; if D7 < 10%, add cosmetic "district mastery" badges (no power) |
| Play closed-test requirement delays launch | Low | Recruit testers during M3; web soft launch runs in parallel |
| Leaderboard cheating on web | Low | Server-side plausibility check (points/s, sways vs houses), local board as default |

---

## 15. Release & marketing plan

### 15.1 Store listing (Google Play / App Store)
- **Title:** Signal Rush: Lantern Radio (Play limit 30 chars; App Store 30 — **verify at submission**)
- **iOS subtitle (≤ 30):** One-thumb pirate radio rush
- **Short description (78 chars):** `Steer a pirate radio boat, light up whole islands and outrun the grey patrols.`
- **Long description:**
> 1948, the Halvern Isles — a fictional island nation holding its first free vote in twenty years. Only one side is allowed on the radio. You have a battered fishing boat, a transmitter, and about sixty seconds.
>
> Drag anywhere to steer. Sail close to island homes and your broadcast does the rest: lanterns light up, windows glow, and a whole island can swing your way in one sweeping pass. Chain sways for multipliers, clear islands for a LANDSLIDE, and keep clear of the Coast Guard's searchlights.
>
> • One-thumb arcade rounds — pick up and play in seconds
> • Chain combos up to ×5 and light up entire islands
> • Three districts: sunny fishing villages, smoky shipyards, the searchlit capital at night
> • A daily challenge map everyone shares, plus weekly events
> • Unlock 32 comic panels telling the story of Lantern Radio
> • Collect character boats: Pell's smuggler skiff, Mags's tugboat and more
> • Plays offline
>
> Every voice. Every island. Get on the air.

- **Tags/category:** Arcade; keywords (iOS ≤ 100 chars): `boat,arcade,radio,islands,one thumb,score,chase,stealth,lantern,retro`

### 15.2 Web portal listing
- **Description (portal):** "Steer a pirate radio boat through a fictional 1948 island nation. Drag to sail, broadcast to light up houses, chain combos and escape the Coast Guard."
- **Controls text:** "Mouse: hold and move to steer · WASD/Arrows: steer · Touch: drag anywhere · Esc: pause"
- Thumbnails per portal size (Publishing Bible §9); 10 s gameplay GIF of a Landslide.

### 15.3 itch.io (web + PC)
Free / pay-what-you-want, web build playable on the page, Windows zip download, devlog per update, link to the flagship game page when it exists.

### 15.4 Screenshots (8, portrait 1080×1920 for mobile; landscape 1920×1080 set for web/itch)
1. Night Capital Harbour overview, every lantern lit — caption "LIGHT UP THE ISLES"
2. Mid-combo ×4 stamp, boat carving past a row of houses — "CHAIN YOUR BROADCAST"
3. Landslide moment with slow-mo — "LANDSLIDE!"
4. Searchlight cone near-miss with ! patrol — "DODGE THE GREY BOATS"
5. Foundry Bay smoke and cranes — "THREE DISTRICTS"
6. Skin turntable with 4 character boats — "SAIL IN STYLE"
7. Comic panel page (Amos and the boat) — "UNCOVER THE STORY"
8. Daily challenge card + leaderboard — "A NEW MAP EVERY DAY"

### 15.5 Trailer beat sheets
**30 s (store / portal, 16:9 and 9:16 cuts)**
| Time | Beat |
|---|---|
| 0–3 s | Black; radio static; a single lantern ignites on a dark island. Text: "They control the sea." |
| 3–6 s | Pull back: the boat's antenna pulses. "We control the signal." |
| 6–14 s | Finger-drag gameplay: sway, sway, sway, ×2 → ×4 stamps, rising notes |
| 14–18 s | LANDSLIDE: island lights up, slow-mo |
| 18–24 s | Searchlight sweeps, siren, boost escape by a hair |
| 24–27 s | Quick cuts of the 3 districts and 4 skins |
| 27–30 s | Map overview all lit; logo; "Play free" + store badges |

**15 s vertical (Shorts/Reels/TikTok):** 0–2 s lantern ignite hook → 2–10 s combo chain to ×5 → 10–13 s near-miss → 13–15 s whole map glowing + logo. Test 3 hook variants (lantern ignite, searchlight near-miss, "SEIZED" fail) in the CPI test.

### 15.6 Launch order
Web soft launch (itch.io + CrazyGames, 2–4 weeks, tune ramp and ad caps) → Google Play closed/open test → staged rollout 10% → 50% → 100% → iOS → itch.io PC → Rush mode in the flagship Steam release.

---

## 16. Launch checklist (concept-specific)

Shared checks: Publishing Bible §12 (QA), §5 (consent), §6 (asset audit), §9 (store assets).

- [ ] Round median 40–55 s and retry latency < 1 s on a mid-range Android phone
- [ ] 100 seeds per district reviewed; generator fallback < 1%; no unreachable houses
- [ ] NavMesh bake + regeneration ≤ 300 ms on the low-end test phone; WebGL first load ≤ 15 MB
- [ ] Portrait layouts verified at 9:16, 9:19.5, 9:21 with notch safe areas; web at 16:9 and portrait mobile browser
- [ ] FTUE completes without ads, shop prompts or a possible loss; `tutorial_step` events arrive
- [ ] Ad pacing verified in test mode: no interstitial in session 1 or before round 5, ≥ 3 rounds and ≥ 180 s spacing, none after a new best, daily caps reset at UTC midnight
- [ ] `rw_continue` restores combo and timer exactly; disabled in daily challenge
- [ ] Remove Ads / Supporter Pack remove interstitials immediately and after reinstall (Restore)
- [ ] Coin economy: day-1 tester reaches 500 coins; coin cap per round enforced; remote config overrides work offline (cached defaults)
- [ ] Daily seed identical across Android, iOS and web for the same UTC date
- [ ] Leaderboard plausibility check rejects tampered scores; Relaxed mode scores go to their own board
- [ ] All 32 panel slots present (placeholders marked) and the first 8 final art at soft launch
- [ ] Haptics off switch works; reduce-flash disables Landslide pulse and siren flash
- [ ] Portal builds: one SDK per build, `gameplayStart/Stop` around every round and pause, audio muted during ads
- [ ] Store copy mentions "fictional island nation"; no real-world political references anywhere in metadata or creatives
- [ ] Achievements (20) mapped for Play Games / Game Center if enabled
