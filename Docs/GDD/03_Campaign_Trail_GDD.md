# Signal State: Campaign Trail — Game Design Document (Concept #3, Adventure / RPG)

> **Status:** publish-ready design, v1.0 · **Engine:** Unity 6000.3, URP, fully 3D
> **Shared sources (not repeated here):** story and text → [Story.md](../Story.md) · visuals → [00_Art_Bible.md](00_Art_Bible.md) · ads, IAP, consent, store and legal → [00_Publishing_Bible.md](00_Publishing_Bible.md) · names, base systems → [HybridDesign.md](../HybridDesign.md)
> This document adds only what is specific to the open-archipelago campaign.

---

## 1. Overview

| | |
|---|---|
| **Title** | Signal State: Campaign Trail |
| **Logline** | Captain Wren sails a pirate radio boat across three districts of the Halvern Isles, winning a free election one kitchen radio at a time while the Coast Guard hunts their signal. |
| **Genre** | Narrative stealth-adventure RPG on open water (exploration, light stealth, persuasion, territory control) |
| **Session shape** | PC: 45–90 min · mobile: 10–20 min (quest steps are 5–15 min, save anywhere) |
| **Length** | 6–10 h main campaign; 12 h with all side content |
| **Audience** | 13+ store setting, content suitable for 12+ (see Publishing Bible §5.3); fans of story-driven indie adventures, stealth and light management |
| **Expected rating** | PEGI 7 / ESRB E10+ / IARC 7+ (verify at submission) |

### Platform fit
| Platform | Fit | Reasoning | Model |
|---|---|---|---|
| **PC (Steam, itch.io)** | ★★★ | Long sessions, story and choice, keyboard and gamepad, premium buyers expect 6–10 h | Premium, no ads |
| **Android / iOS** | ★★☆ | Works with save-anywhere and short quest steps, but an open map with three districts is heavier on memory and sessions | Free Act 1, one-time full unlock |
| **Web (portals, itch.io)** | ★★☆ for Act 1 demo · ★☆☆ for full game | A single district fits WebGL budgets; the full game is too large and too long for portal sessions | Act 1 demo only |

### Unique selling points
1. **Persuasion as the weapon.** There is no combat: you win by choosing the right message for each household and defending the homes you have lit.
2. **A living vote map.** A rival state-radio boat flips houses back, so the archipelago is a territory you hold, not a checklist you clear.
3. **The hunter can become an ally.** Commander Varro chases you in three boss pursuits; your actions decide whether she switches sides.
4. **One choice that changes the ending.** Truth or Lie in Act 3, combined with your vote share and Tobias's rescue, leads to one of four endings.
5. **Light is the score.** Every swayed home lights its lantern; election night shows your whole campaign glowing across the map (Art Bible §1).

### Design pillars
1. **Every voice is a puzzle, not a number.** Voter types, messages and reputation make each house a small, readable decision.
2. **Hunted, never helpless.** Patrols are dangerous but readable (searchlight cones, alert icons, seize meter), and gadgets always offer a way out.
3. **The map remembers.** Reputation, flipped houses, quest outcomes and choices persist and show on the map.
4. **Respect the player's time and wallet.** Save anywhere, no grinding walls, no ads in paid content, no paid power.

---

## 2. Story & Narrative design

The world, characters, acts, dialogue lines and endings are defined in [Story.md](../Story.md) §1–5 and §7. This section maps them onto play.

### 2.1 Act structure mapped to gameplay
| Act | District | Story beats (Story.md §5) | New mechanics | Gadget / unlock | Target length |
|---|---|---|---|---|---|
| Prologue | Lighthouse | "Static" panels, Amos's boat | Steering, broadcast circle | — | 5 min |
| **1 · The First Lantern** | Fisher's Reach | First house lit, Hale dismisses "rumours", Varro ordered in | Peace + Tradition messages, fuel, ports, reputation, rival boat (late act) | Decoy Buoy (Pell) | 1.5–2.5 h |
| **2 · Iron and Smoke** | Foundry Bay | Mags's test, near capture, Tobias is alive | Jobs message, night cycle, vote blocks (tenements), searchlight cranes, Speech Slot 3 | Jammer (Amos) | 2–3 h |
| **3 · Election Night** | Capital Harbour | Calder's envelope, prison pier, Varro's choice, the count | Reform message, searchlight towers, net gates, escorted rival boat, Speech Slot 4 | Flare Burst (Mags) | 2–3.5 h |
| Epilogue | All | Ending panels, tally | New Game+ | — | 5 min |

Districts unlock in order, but earlier districts stay open for backtracking (side quests, Varro's Log pages, re-securing flipped houses, Young families in Fisher's Reach who need Reform).

### 2.2 Quest list

**Main quests** (`MQ`). Rewards in Parts (P) and Coins (C); reputation (Rep) is per district.

| ID | Quest | Objectives | Reward |
|---|---|---|---|
| MQ1.1 | Static | Prologue panels; steer to 3 buoys; sway 3 tutorial houses | 60 P, map unlocked |
| MQ1.2 | Light the First Lantern | Sway 10 households in Fisher's Reach (Story.md Level 1 target) | 100 P, 40 C, +10 Rep |
| MQ1.3 | Pell's Barrels | Find Pell at Driftwood Cove; refuel at a port; learn to drift with no fuel | 80 P, Decoy Buoy |
| MQ1.4 | A Technical Fault | Rival boat *Steadfast* arrives; keep 5 named houses Swayed for 2 min | 120 P, +5 Rep, relay masts revealed |
| MQ1.5 | First Contact (boss) | Escape Varro's cutter: break line of sight and reach the reeds within 120 s | 150 P, Act 2 sea lane |
| MQ2.1 | Iron and Smoke | Reach Foundry Bay; dock at the Union Steps port; unlock Jobs | 100 P, 50 C |
| MQ2.2 | Words Are Cheap | Mags's test: sway 6 Harbour Row houses while 2 patrols run a sweep | 140 P, +10 Rep |
| MQ2.3 | Amos's Jammer | Salvage 3 valve crates from the shipyard; return to the Lighthouse | 120 P, Jammer |
| MQ2.4 | Dockyard Lockdown (boss) | Survive 90 s in the closed dockyard; Varro corners you and lets you go (scripted) | 150 P, Speech Slot 3 blueprint |
| MQ2.5 | The Smuggled Letter | Reach 30 Foundry votes (Story.md Level 2 target ×1.5); receive the letter | 120 P, Act 3 sea lane |
| MQ3.1 | Capital Lights | Enter Capital Harbour past the net gate; unlock Reform | 120 P, Flare Burst |
| MQ3.2 | Calder's Envelope | Dialogue at the safehouse: **Truth or Lie** (§2.4) | Sets `choice_truth` |
| MQ3.3 | The Prison Pier | Stealth run under 6 searchlight towers; reach the pier and back with Tobias | 200 P, `tobias_rescued` |
| MQ3.4 | Election Night (boss) | Final 5-minute broadcast (existing 300 s timer) + Varro's final chase | `climax_done` |
| MQ3.5 | The Count | Tally cutscene; ending | Ending, NG+ |

MQ3.3 is optional but strongly signposted: if you start MQ3.4 without it, Amos warns once ("Tobias gets moved at midnight, Captain. After that, he's gone.").

**Side quests** (`SQ`; the four from Story.md §6.3 plus three light repeatables)

| ID | Quest | District | Objectives | Reward |
|---|---|---|---|---|
| SQ1 | Pell's Missing Cargo | Fisher's Reach | Recover 5 fuel barrels before patrols reach them (each barrel has a 90 s patrol timer once you are spotted) | Fuel Tank +1 level free, Pell's port price −25% |
| SQ2 | The Silent Village | Fisher's Reach (unlocks Act 2) | Fetch 3 radio kits from Amos; deliver to Greyrock while 2 patrols guard the strait | +5 bonus votes (Reach), 100 P |
| SQ3 | Varro's Log | One page per district | Find 3 logbook pages in patrol wrecks / the naval office; read them to Varro by radio in Act 3 | Unlocks Varro's defection; 50 P per page |
| SQ4 | Mags's Strike | Foundry Bay | Protect the Union Steps dock for 60 s: keep patrols and *Steadfast* out of the 20 m dock ring | +12-vote block (Foundry), Flare Burst cooldown −20% |
| SQ5 | Relay Masts (×4 per district) | All | Reach and repair hidden masts | 30 P each, fast travel, autosave point, 20 m flip immunity |
| SQ6 | Salvage (×15 per district) | All | Collect wrecks and crates | 20–40 P each |
| SQ7 | Harbour Errands (repeatable) | Ports | Deliver radios/leaflets between ports within a time limit | 20–50 C |

### 2.3 Dialogue system spec (lightweight)
- **Presentation:** bottom panel on paper card; speaker portrait left (Art Bible §4.4, 3 expressions); name stamp; typewriter text at 40 characters/s (tap/click/A to complete, again to advance); optional VO.
- **Node data (`DialogueNode`):** speaker id, expression, localisation key, optional VO clip (Addressable), up to 3 choices, conditions (flags, quest state, rep tier), effects (set flag, rep ±, start/complete quest, give item, Parts/Coins).
- **Choice UI:** max 3 options, each ≤ 60 characters; consequential choices carry a small lantern icon; the Truth/Lie choice requires a 1 s hold to confirm.
- **Radio calls:** while sailing, Amos/Pell/Mags speak through a small portrait bubble (top-left) without pausing play; max one call per 45 s; never during Chase.
- **Barks:** patrols and houses use 1-line text popups from Story.md §7 with 3D-anchored bubbles.
- **Accessibility:** subtitles always on by default, text size 3 steps, auto-advance toggle, dialogue log (last 50 lines) in the pause menu.
- **Volume target:** ≈ 2,200 lines of dialogue text, ≈ 500 voiced (see §9).

### 2.4 Choice and consequence
| Choice / state | Where | Immediate effect | Long-term effect |
|---|---|---|---|
| **Truth vs Lie** | MQ3.2 | Lie: +15% yes chance on every Capital house for the rest of Act 3 | Lie → Hollow Victory if you win; blocks Varro's defection |
| Pell's barrels returned (SQ1) | Act 1 | Free Fuel Tank level | Pell appears in Act 3 with a free emergency refuel |
| Silent Village completed (SQ2) | Act 2 | +5 votes | Epilogue panel shows Greyrock's radios |
| Mags's Strike completed (SQ4) | Act 2 | +12 votes | Mags speaks at the count; Flare Burst cooldown −20% |
| Varro's Log pages (SQ3) | All acts | 0–3 pages | All 3 + Truth → Varro defects in the climax (ends the chase at 60 s, she broadcasts testimony) |
| Tobias rescued (MQ3.3) | Act 3 | Tobias joins the crew (Lighthouse) | Required for The Lantern Shines |
| Hostile houses | Any | −2 Rep, nearest patrol goes Suspicious | Many hostile houses → Hale's address quotes "violent pirate signals" (flavour) |

### 2.5 Ending conditions
Votes at polls close: **Win = Lantern votes ≥ the difficulty's target share of 180 house votes** (Standard: 91 = 50% + 1; see §6.5). Quest bonus votes (up to +17) count.

| Ending (Story.md §5) | Condition |
|---|---|
| **The Lantern Shines** | Win + Truth + Tobias rescued. Epilogue shows Varro's testimony if all 3 log pages were found; otherwise she resigns quietly (variant panel). |
| **Hollow Victory** | Win + Lie |
| **Static Again** | Votes below target (Truth or Lie). Unlocks New Game+. |
| **Seized** | Not an ending in this mode: being caught tows you to port (§3.6). Only the Ironman option ends the run on a third seizure. |

Win + Truth without Tobias shows The Lantern Shines with a variant final panel (Tobias still imprisoned, Calder's pardon promised). **Landslide** (≥ 65% share) adds a bonus panel and achievement.

---

## 3. Core Gameplay

### 3.1 Exploration
- Third-person 3/4 top-down camera (Art Bible §8), free sailing in a district of 0.5–0.8 km².
- **Fog of war on the map** clears within 60 m of the boat; relay masts reveal a 250 m radius.
- **Ports** (docking zones) are safe: no patrols enter, autosave, refuel, errands, dialogue.
- **Points of interest** show as map pins once seen: villages, wrecks, masts, quest givers, Log pages (shown as "?" until found).

### 3.2 Broadcasting (from the jam build, extended)
- The broadcast circle is always on (radius 8 m at Transmitter L0).
- A house inside the circle fills its **listen meter**: base 3.5 s (the jam build used a random 2–5 s), −8% per Signal Strength level, −20% at night.
- When the meter is full the house decides: **Swayed**, **Refused** or **Hostile** (§3.3). Its chance is shown as it fills.
- **Word of mouth:** each sway gives +5% to houses of the same voter type within 10 m (stacks to +15%).
- **Broadcast VO:** on entering Listening, the selected message plays a short pre-generated line (6-s cooldown, subtitled). This revives the commented-out `Speeches` code in `BoatController`.

### 3.3 Message system
The player switches the active message on the fly with the message wheel. Messages unlock by act: Peace + Tradition (Act 1), Jobs (Act 2), Reform (Act 3). The wheel holds **Speech Slots** messages (2 → 3 → 4); you choose the loadout at any port.

| Voter type | Likes (+25%) | Dislikes (−25%) | Neutral (0%) |
|---|---|---|---|
| Fishermen | Peace | Reform | Jobs, Tradition |
| Workers | Jobs | Tradition | Peace, Reform |
| Veterans | Tradition | Peace | Jobs, Reform |
| Young families | Reform | Jobs | Peace, Tradition |

**Yes chance** = 50% base + message modifier (+25 / 0 / −25) + Signal Strength (+3% per level, max +15) + reputation tier (0 / +5 / +10 / +15) + word of mouth (max +15) + Lie bonus (+15, Capital, Act 3 only), clamped to **5–95%**.

**Wrong message consequence.** If a house refuses while hearing a *disliked* message it becomes **Hostile**: shutters slam, −2 district Rep, and the nearest patrol within 60 m goes Suspicious toward the house. A Hostile house can't be retried until the next in-game day. A normally **Refused** house can be retried after 1 in-game day (24 min) or immediately after a relevant quest completes. Story difficulty: retry after 5 min, and Hostile acts like Refused.

**Secured houses.** A house swayed with its *liked* message is **Secured** (✔ plus a small star): the rival boat needs twice as long to flip it.

### 3.4 Territory defence vs the rival broadcast boat
Hale's state-radio tender **Steadfast** (Art Bible cutter hull, loudspeaker horns, no searchlight) appears from MQ1.4 onward.

| Parameter | Fisher's Reach | Foundry Bay | Capital Harbour |
|---|---|---|---|
| Tenders active | 1 | 2 | 3 (each escorted by 1 patrol) |
| Activity cycle | Every 5 min, lasts 2 min | Every 4 min, lasts 2.5 min | Every 3 min, lasts 3 min |
| Ring radius | 14 m | 14 m | 16 m |
| Flip time (Swayed → Undecided) | 10 s | 10 s | 8 s |
| Flip time (Secured) | 20 s | 20 s | 16 s |
| Max flips per cycle | 4 | 5 | 6 |

- Flipped houses go back to **Undecided** (never Refused), so they can be re-swayed immediately.
- **Signal clash:** when your circle overlaps the tender's ring, all flipping and listening in the overlap freezes. Hold the overlap for **6 s** and the tender is "drowned out" and retreats to its harbour for 120 s (+3 Rep).
- **Jammer** on a tender silences it for 8 s. **Decoy Buoy** draws its escort, not the tender.
- **Relay masts** make houses within 20 m immune.
- Tenders only act in the district the player is in (no off-screen losses). Between acts, **Hale's Address** flips 10% of unsecured Swayed houses in each completed district whose Rep is below 50; it is announced on the map so the player can return.
- On the district map, flipped houses pulse grey so defence is easy to plan.

### 3.5 Patrol AI (upgrade of `EnemyMover`)
| State | Trigger | Behaviour | Numbers (Standard) |
|---|---|---|---|
| **Patrol** | Default | Loops its route (never self-destructs) | 5 m/s; searchlight cone 60°, 18 m by day / 24 m at night; hearing radius 6 m (12 m while you boost) |
| **Suspicious** (yellow ?) | Detection gauge ≥ 0.35, hostile house report, noise | Moves to last known position, then searches | Gauge fills in 1.2 s at cone edge, 0.4 s at < 6 m; 6 m/s; searches 6 s |
| **Chase** (red !, siren) | Gauge reaches 1.0 | Pursues; alerts patrols within 40 m (they go Suspicious) | 8.5 m/s; seize meter fills while within 2.1 m for 2.0 s, drains at 2× when outside |
| **Lost** (grey …) | You are outside the cone and > 26 m away for 4 s | Spiral search, then returns to route | 8 s search; then Patrol |

- The player cruises at 8 m/s (11 m/s at Engine L5) and boosts to +4 m/s for 3 s (existing `setSpeedTimer`), so a L0 boat must use terrain, reeds, boosts or gadgets to escape; a L3 Engine can just outrun on open water.
- Night: cone +33% length, hearing −50%. Camouflage (§6.2) shortens cones when you are slow in reeds or shadow.
- **Searchlight towers/cranes** (Acts 2–3): fixed sweeping cones (30 m, 40° sweep at 15°/s) that raise the gauge of the nearest patrol.
- **Gadgets** (2 equip slots, chosen at ports): Decoy Buoy (patrols chase it for 5 s, 25 s cooldown), Jammer (one patrol or tender frozen 3 s / silenced 8 s, 30 s cooldown; uses the existing `Scramble()` logic), Flare Burst (pushes all patrols within 15 m back 20 m and resets their gauge, 45 s cooldown).

### 3.6 Fuel and economy on the open map
- **Fuel:** 100 units at L0; burn 0.1 per metre (jam-build value) → 1 km of range; boost burns ×1.5.
- **Refuel:** at ports for Coins (1 C per 4 units; a full L0 tank ≈ 25 C), free at Trusted Rep; Pell's floating barrels refill 40 units.
- **Out of fuel:** you drift at 1.5 m/s toward the nearest port; "Call Pell" refills 30 units once per in-game day (mobile free Act 1: also available through a rewarded ad).
- **Seized:** towed to the nearest port; you lose 25% of carried Coins (Parts are never lost), the nearest district's tender gets a free cycle, and −5 Rep. No reload needed. Ironman: the third seizure ends the run with the Seized panel.

### 3.7 Bosses (Commander Varro)
| Boss | Act | Arena | Win condition | Fail | Tuning |
|---|---|---|---|---|---|
| First Contact | 1 | Fisher's Reach east channel | Break line of sight and reach the reeds within 120 s | Seized → retry from checkpoint | Varro cutter 9 m/s, 2 searchlights; 2 support patrols |
| Dockyard Lockdown | 2 | Foundry dockyard (closed gates) | Survive 90 s; scripted capture and release | Seized before 75 s → retry | 4 patrols + Varro; cranes sweep the yard |
| Election Night | 3 | Capital Harbour, whole district | Keep broadcasting until polls close (300 s), then escape to the prison pier | Seized → the count happens without the last broadcast (−10 votes), not game over | Varro 9.5 m/s; defects at 60 s if 3 Log pages + Truth |

---

## 4. Controls per platform

All actions live in one Input System action asset (Hybrid §4) with these campaign additions: Interact, Map, Quest Log, Message Wheel (hold), Camera Zoom.

| Action | PC keyboard + mouse | Gamepad (PC, Steam Deck) | Mobile touch | Web |
|---|---|---|---|---|
| Steer / throttle | WASD / arrows | Left stick, RT throttle, LT reverse | Floating joystick (left half) | Keyboard, or hold mouse to steer to cursor, or touch (auto-detected) |
| Next / previous message | E / Q, mouse wheel | RB / LB | Tap MSG button | E / Q, wheel |
| Message wheel | Hold Tab | Hold Y | Hold MSG button | Hold Tab |
| Gadget 1 / 2 | Space / Shift | A / B | Two round buttons | Space / Shift |
| Interact (dock, talk, pick up) | F | X | Context button over the HUD | F |
| Map | M | View / Back | Map icon | M |
| Quest log | J | D-pad up | Journal icon | J |
| Camera zoom | Mouse wheel + Ctrl | Right stick Y | Pinch | Ctrl + wheel |
| Pause / save | Esc | Start | Pause icon | Esc |

Full rebinding on PC; left-handed layout on mobile; prompts swap to the last used device.

---

## 5. World & Level design

### 5.1 Approach: three open districts, not one seamless world
Each district is its own open area of 4–6 streamed **cells** (≈ 200 × 200 m each). Travel between districts is a short "sea lane" telegram transition from the Lighthouse or a district edge buoy. This fits WebGL and mobile memory budgets, keeps each district a separate Addressables group, and maps cleanly onto the existing `Level 1/2/3` scenes.

### 5.2 Fisher's Reach (expands `Level 1`)
| | |
|---|---|
| Size | 700 × 700 m, 4 cells |
| Look | Golden afternoon (Art Bible §3); 24-min day cycle: 12 min afternoon, 4 dusk, 6 night, 2 dawn |
| Zones | **Lantern Cove** (the current `Level 1` island layout, tutorial), **Driftwood Cove** (Pell), **Greyrock** (Silent Village), **East Channel** (boss reeds) |
| POIs | Lighthouse sea lane, 4 relay masts, 15 salvage wrecks, Log page 1 (wrecked patrol launch), Pell's barrel field |
| Houses (40 votes) | Fishermen 24 · Veterans 12 · Young families 4 (need Reform → return in Act 3) · Workers 0 |
| Patrols | 4 cutters (≈ 8 per km²), 0 towers; Varro boss route in East Channel |
| Ports / refuel | 2: Lantern Cove dock, Driftwood Cove (Pell, −25% after SQ1) |

### 5.3 Foundry Bay (expands `Level 2`)
| | |
|---|---|
| Size | 800 × 800 m, 5 cells |
| Look | Smoky dusk; cycle 6 min afternoon, 10 dusk, 6 night, 2 dawn; rain and fog ambient |
| Zones | **Harbour Row** (current `Level 2` layout), **Shipyards** (cranes, dry docks), **Union Steps** (Mags, strike dock), **Slag Flats** (shallow maze, reeds), **Dockyard** (boss, gated) |
| POIs | 4 masts, 15 wrecks, Log page 2 (harbour patrol office barge), valve crates (MQ2.3) |
| Houses (48 buildings, 60 votes) | Workers 24 (10 tenements ×2 = 34 votes) · Veterans 10 (2 tenements = 12) · Fishermen 8 · Young families 6 |
| Patrols | 8 cutters (≈ 12.5 per km²; the current scene already places 6), 2 searchlight cranes |
| Ports / refuel | 3: Union Steps, Harbour Row fuel barge, Slag Flats smuggler pier |

### 5.4 Capital Harbour (expands `Level 3`)
| | |
|---|---|
| Size | 900 × 900 m, 6 cells |
| Look | Night only; the Act 3 clock advances with quest progress (19:00 → 23:59) instead of a day cycle |
| Zones | **Old Town Quay** (current `Level 3` layout), **Embassy Row** (mansions), **Naval Base** (no-go, towers), **Prison Pier** (MQ3.3), **Student Quarter** (apartment blocks), **Net Gate** entrance |
| POIs | 4 masts, 15 wrecks, Log page 3 (naval office window, read by mast), Calder's safehouse |
| Houses (64 buildings, 80 votes) | Young families 24 (10 blocks = 34 votes) · Veterans 18 (3 blocks = 21) · Workers 12 (3 blocks = 15) · Fishermen 10 |
| Patrols | 12 cutters (≈ 15 per km²), 6 searchlight towers, 2 timed net gates (open 20 s / closed 40 s) |
| Ports / refuel | 2: Calder's safehouse boathouse, Old Town fuel barge (closes during MQ3.4) |

### 5.5 The Lighthouse hub
Live 3D diorama (Art Bible §1): workshop (upgrades), paint shop (cosmetics), message board (quest log), Tobias's bunk after the rescue, the "supporter wall". Reachable by sea lane from every district edge.

### 5.6 How the existing scenes are expanded
1. Keep each current island layout as the **central zone** of its district (fast start, reuse the jam work).
2. Convert terrain and props to `M_Palette_Lit` (Art Bible §4.2), then add new cells around it with ProBuilder blockouts first.
3. Bake one NavMesh per cell; patrol routes stay within their cell plus one neighbour.
4. Replace hand-placed houses with the unified house prefab carrying a `HouseData` (voter type, weight).

### 5.7 Streaming
| Platform | Rule |
|---|---|
| PC | Whole district loaded (all cells); distant cells use LOD and impostor islands |
| Mobile | Current cell + adjacent cells loaded (max 4); others unloaded; patrols in unloaded cells simulate on a simple route timeline |
| Web (Act 1 demo) | Same as mobile; Fisher's Reach only |

---

## 6. Progression & Economy

### 6.1 XP and reputation
- No character levels: **Parts** are the progression currency (upgrades); **reputation** is the per-district progression.
- **Reputation 0–100 per district.** Start: Reach 20, Foundry 10, Capital 0.

| Tier | Rep | Effect |
|---|---|---|
| Unknown | 0–24 | — |
| Heard | 25–49 | +5% yes; harbourmaster tips available |
| Trusted | 50–74 | +10% yes; free refuel; safe from Hale's Address |
| Beloved | 75–100 | +15% yes; tender flip time ×1.5 |

Gains: sway +1, secured sway +2, main quest +10, side quest +5, tender drowned out +3. Losses: hostile house −2, seized −5.

### 6.2 Upgrade trees (Lighthouse workshop, Parts only)
Core five (names as Hybrid §3.3); levels 3 need Act 2 started, levels 5 need Act 3 started.

| Upgrade | Effect per level | L1 | L2 | L3 | L4 | L5 | Total |
|---|---|---|---|---|---|---|---|
| Engine | +0.6 m/s cruise, +6% turn | 40 | 80 | 140 | 220 | 320 | 800 |
| Fuel Tank | +25 fuel, −4% burn | 40 | 80 | 140 | 220 | 320 | 800 |
| Transmitter | +1.2 m broadcast radius (8 → 14 m) | 40 | 80 | 140 | 220 | 320 | 800 |
| Signal Strength | +3% yes, −8% listen time | 40 | 80 | 140 | 220 | 320 | 800 |
| Quiet Hull | −8% patrol detection range, −0.8 m hearing | 40 | 80 | 140 | 220 | 320 | 800 |

Campaign Trail extras:

| Upgrade | Effect | L1 | L2 | L3 | Total |
|---|---|---|---|---|---|
| Speech Slots | Wheel capacity 2 → 3 → 4 (L1 needs MQ2.4 blueprint) | 150 | 300 | — | 450 |
| Camouflage | Below 2 m/s in reeds or shadow, cone length −20 / −35 / −50% | 100 | 200 | 300 | 600 |

**Total sink: 5,050 P.** Every level is visible on the boat (Art Bible §6).

### 6.3 Gadget unlocks
Decoy Buoy (MQ1.3) · Jammer (MQ2.3) · Flare Burst (MQ3.1). Two equip slots; each gadget has 1 workshop upgrade for 200 P (−20% cooldown).

### 6.4 Parts and Coins
| | Parts (upgrades) | Coins (in-world money) |
|---|---|---|
| Sources | Sway 5 (secured 8); main quests 60–200; side quests 50–100; salvage 20–40 (15 per district); masts 30; bosses 150 | Sway 2; errands 20–50; salvage sold at ports; Act start stipends from Calder (50/100/150) |
| Sinks | Upgrades (4,000), extras (1,050), gadget upgrades (600) | Refuel, harbourmaster tips (40 C: reveal patrol routes 3 min), paint shop cosmetics (150–600 C), seizure losses |
| Expected earned | Act 1 ≈ 1,000 · Act 2 ≈ 1,700 · Act 3 ≈ 2,100 → **≈ 4,800** | ≈ 2,500 across the campaign |
| Real money? | **Never** | **Never sold** in this concept (no coin packs) |

The player can buy ≈ 85–95% of all upgrades in one playthrough; New Game+ carries upgrades over.

### 6.5 Playtime and difficulty
| Act | Main path | With side content |
|---|---|---|
| Prologue + Act 1 | 1.5 h | 2.5 h |
| Act 2 | 2 h | 3 h |
| Act 3 + finale | 2.5 h | 3.5 h |
| **Total** | **≈ 6 h** | **≈ 9–10 h** |

| Setting | Story | Standard | Hard | Ironman (toggle) |
|---|---|---|---|---|
| Vote target (of 180) | 45% (81) | 50% + 1 (91) | 55% (99) | Any |
| Patrol speed | −25% | 100% | +10% | — |
| Seize time | 3.5 s | 2.0 s | 1.5 s | — |
| Tender flip time | ×1.5 | ×1 | ×0.75 | — |
| Polls timer (MQ3.4) | 450 s | 300 s | 270 s | — |
| Refused retry | 5 min | 1 day | 1 day | — |
| Saves | Anywhere | Anywhere | Anywhere | One slot, autosave only; 3rd seizure ends run |

Story matches the Publishing Bible "Relaxed mode" accessibility rule. Difficulty can be changed at any time except Ironman.

---

## 7. Monetization & Ads

Builds use the Publishing Bible defines (`SS_PREMIUM`, `SS_DEMO`, `SS_ADS`, `SS_IAP`, portal defines) and route every call through `PlatformServices`.

| | PC (Steam / itch.io) | Android / iOS | Web |
|---|---|---|---|
| Build | `SS_PREMIUM` (+ `SS_STEAM`) | `SS_ADS` + `SS_IAP` | `SS_DEMO` + one portal define (`SS_PORTAL_POKI` / `SS_PORTAL_CRAZY` / `SS_PORTAL_GD`), or no ads on itch.io |
| Price | **$12.99** (launch −15%); itch.io same minimum | Free Act 1 + **`full_campaign` $4.99** non-consumable (local tiers, lower in emerging markets) | Free Act 1 demo |
| Content | Everything | Act 1 free; Acts 2–3, NG+ and the full paint shop after unlock | Act 1 + "Wishlist on Steam / Get it on Google Play" end card (check each portal's link rules, verify at submission) |
| Ads | None | **Act 1 only:** rewarded only — "Call Pell" extra refuel, ×2 Parts on a side-quest turn-in (max 3 per in-game day). **No interstitials, no banners.** All ads stop after `full_campaign` | Portal `rewardedBreak` for the same two rewards; `commercialBreak` only on district-map return after a quest completes, max 1 per 5 min, never during dialogue |
| Optional IAP | — | `skin_pack_harbour` $1.99 (cosmetic); `supporter_pack` replaced by a **Campaign Supporter Edition** = `full_campaign` + Golden Lantern skin at $6.99 | — |
| Steam extras | Soundtrack DLC $3.99 (post-launch, optional) | — | — |

**Why not ads in the full game:** a 6–10 h narrative game loses trust if breaks interrupt story beats; a one-time unlock is the standard expectation for premium-story mobile titles and keeps the Families/ads-policy surface small. `full_campaign` is priced at $4.99 here (the Publishing Bible placeholder is $3.99) because the content is 6–10 h; A/B $3.99 vs $4.99 in the web/Android soft launch.

**Never monetized:** upgrades, Parts, Coins, fuel beyond the optional rewarded refill, votes, reputation, the Truth/Lie choice, endings, difficulty options, accessibility, save slots, Varro's Log pages. No loot boxes, no energy, no timers.

---

## 8. Visual direction

Follows the [Art Bible](00_Art_Bible.md) fully (palette material, toon shader, house states, boats, UI style, quality tiers). Concept-specific additions:

- **Day/night per district:** Reach and Foundry run a real-time cycle on Medium/High (sun rotation + LUT blend); on Low, two baked lighting presets cross-fade. Capital is night-only. Swayed lanterns stay on all night — the map gets visibly brighter as you win.
- **Reputation on the map:** each village gets a district banner that changes from torn → hung → lit as tiers rise.
- **Rival tender *Steadfast*:** grey hull, red loudspeaker horns, cold-white "static" rings (`SG_InfluencePulse` in Iron Tide steel/red).

### Key set pieces
| Set piece | Where | Visual |
|---|---|---|
| **The Searchlight Harbour** | Capital, MQ3.3 | 6 towers sweeping ink-blue water; volumetric cones; the pier silhouetted by the prison floodlight |
| **Smoky Shipyards** | Foundry, MQ2.3–2.4 | Crane searchlights cut through orange smoke; sparks; wet steel |
| **The Reeds** | Reach, MQ1.5 | Tall golden reeds that bend around the boat; patrol cones flicker through stalks |
| **Election Night** | Capital, MQ3.4–3.5 | Camera pulls up over all three districts as lanterns ignite house by house during the count |
| **The Lighthouse** | Hub | Blue-hour diorama, rotating beam, upgrade parts on the workbench |

### Comic panels and cutscenes (Art Bible §4.4 style)
| # | Scene | Panels |
|---|---|---|
| 1 | Prologue "Static" (Story.md §5) | 6 |
| 2 | Hale's first address (end MQ1.2) | 2 |
| 3 | Varro studies the map (end Act 1) | 2 |
| 4 | Mags's test / union rally | 2 |
| 5 | Varro lets you go (MQ2.4) | 3 |
| 6 | The smuggled letter | 2 |
| 7 | Calder's envelope (choice) | 2 |
| 8 | Tobias on the pier | 2 |
| 9 | Varro's choice (defect / arrest variants) | 2 + 2 |
| 10 | Endings ×4 + Lantern Shines variant + landslide | 3 each ≈ 18 |
| **Total** | | **≈ 45 panels** |

In-engine cutscenes (Timeline, no new animation rigs): boss intros, Signal clash first time, the count fly-over.

---

## 9. Audio

### Adaptive music (Art Bible §12 instruments)
| District | Explore | Suspicious layer | Chase layer | Territory clash | Stinger |
|---|---|---|---|---|---|
| Fisher's Reach | Accordion swing, 96 bpm | Muted trumpet + shaker | Brushed drums double-time | Radio static duel motif | Quest complete bell |
| Foundry Bay | Brass + anvil percussion, 104 bpm | Low trombone | Industrial hits | Same motif, brass | Union whistle |
| Capital Harbour | Noir sax, 84 bpm | Upright bass ostinato | Full band, sirens | Motif, sax | Clock chime (polls countdown) |
| Lighthouse | Solo clarinet + radio crackle | — | — | — | — |

Stems are crossfaded by the highest patrol alert state (1.5 s fade). Night variants drop percussion by half.

### VO list (ElevenLabs, pre-generated, old-radio filter; licences per Publishing Bible §6)
| Speaker | Lines | Notes |
|---|---|---|
| Amos | ≈ 180 | Briefings, tutorial (Story.md §7), radio calls, workshop |
| Calder | ≈ 40 | Speeches, envelope scene |
| Hale | 6 addresses × 30–45 s + 10 | State radio between acts |
| Varro | ≈ 60 | Boss barks, radio, defection/arrest |
| Pell | ≈ 40 | Fuel, cargo quest |
| Mags | ≈ 50 | Test, strike |
| Tobias | ≈ 15 | Rescue, epilogue |
| Broadcast lines | 4 messages × 6 = 24 + 5 generic (Story.md §7) | Played on Listening |
| Patrol barks | ≈ 30 | 3 variants per state |
| House reactions | ≈ 40 | Swayed / refused / hostile |
| **Total** | **≈ 500 clips** | Wren is silent. Text-only lines remain subtitled. Localised VO is out of scope (subtitles only). |

No runtime speech generation and no API keys in the client: `HuggingFaceTextToSpeech.cs` is deleted.

---

## 10. UI/UX

### 10.1 Screen flow
```
Splash ─► Consent (mobile/web, EEA) ─► Title (Lighthouse diorama)
                                          │
            ┌──────────────┬──────────────┼───────────────┬───────────────┐
         Continue        New Game      Load (3+auto)    Settings       Extras (panels,
            │          (difficulty)                                    endings, credits)
            ▼               ▼
      ┌──────────────── Sailing HUD ◄──────────────────────────────┐
      │   │        │         │          │            │            │
      │  Map    Quest log  Message   Dialogue     Port menu ── Workshop / Paint shop
      │ (M)       (J)      wheel     (talk/radio)  (dock)          (Lighthouse only)
      │                                                            │
      ├─► Pause ─► Save / Load / Settings / Dialogue log / Quit    │
      ├─► Boss ─► Results stamp ───────────────────────────────────┘
      └─► MQ3.5 The Count ─► Ending panels ─► Credits ─► NG+ prompt
Mobile/web demo: end of Act 1 ─► Unlock screen (store / wishlist) ─► Title
```

### 10.2 Screens
| Screen | Content | Notes |
|---|---|---|
| **Sailing HUD** | Art Bible §10 layout + active message chip, quest tracker (1 line), Rep badge, clock (Capital: time to polls close) | Quest tracker collapses on phones < 6" |
| **Map** | Paper sea chart; cells, fog, houses as dots (cream / amber / red / grey for flipped), ports, masts, tender positions (last seen), quest pins, district vote % | Tap a mast to fast travel (not in Chase) |
| **Quest log** | Telegram stack: Main / Side / Done; each with objectives, rewards, "Track" | Max 1 tracked quest + main |
| **Dialogue** | §2.3 | Portrait left, choices right |
| **Message wheel** | Radial with 2–4 slots; each shows icon, the liked voter types and a nearby-house hint ("3 Fishermen in range") | Time slows to 30% while open (PC/gamepad/mobile), not on Hard |
| **Workshop** | 3D boat on a turntable; 7 upgrade cards with level pips, cost, before/after numbers; gadget rack | Shows the visible boat part on hover |
| **Port menu** | Refuel slider, message loadout, gadget loadout, errands, harbourmaster tips, save | Docking pauses tenders |
| **Election tally** | Three district columns filling with lantern icons, quest bonus votes, final share, stamp | Skippable after first view |
| **Unlock (mobile)** | What Acts 2–3 contain, price, Restore Purchases, "Not now" | Shown at end of Act 1 and from Title; never mid-quest |

### 10.3 FTUE (first 15 minutes)
1. Prologue panels (≤ 90 s, skippable).
2. MQ1.1: steer through 3 buoys (Amos line 1), sway 3 houses (lines 2–3) with Peace forced as the only message.
3. Unlock Tradition; a Veteran house shows the wheel hint and the ✖ preview for the disliked message.
4. First patrol seen at a distance in Patrol state; Amos explains the cone (line 5). Safe Suspicious demo: the patrol investigates a buoy.
5. MQ1.2 opens with the map; first port docking teaches save and refuel.
6. Pell and the Decoy Buoy arrive at ~12 min, Act 1 rival boat at ~45 min, first boss at ~75 min.
Targets: tutorial completion ≥ 90% PC / ≥ 85% mobile / ≥ 75% web (Publishing Bible §7).

---

## 11. Technical design

### 11.1 Systems
| System | Responsibility |
|---|---|
| `GameEvents` (static C# events / SO channels) | Decouples houses, quests, UI, analytics |
| `QuestSystem` | Loads `QuestData`, tracks objective counters from events, grants rewards, sets flags |
| `DialogueRunner` | Plays `DialogueGraph`, evaluates conditions, applies effects, streams VO |
| `SaveSystem` | JSON save, 3 manual slots + autosave + Ironman slot, versioned migration |
| `TerritoryManager` | House states per district, vote totals, secured/immune rules, Hale's Address |
| `RivalTenderAI` | Tender cycles, flip logic, Signal clash |
| `PatrolAI` | 4-state machine (§3.5), seize meter, boss variants |
| `ReputationSystem` | Rep per district, tiers, modifiers |
| `DayNightController` | Per-district cycle, LUT blend, tier fallback |
| `DistrictStreamer` | Addressables loading of district scenes and cells |
| `PlatformServices` | Ads, IAP, achievements, cloud save (Publishing Bible §2) |

### 11.2 Existing code: reuse / change / remove
| Current | Decision | Change |
|---|---|---|
| `BoatController` | **Change** | Input System; stats from `UpgradeState`; fix reverse logic (`speedTimer < 0` branch pushes forward); revive `Speeches` as `BroadcastVO`; drop static `canPlaySpeech` |
| `HouseManager` | **Change** → `House` + `HouseData` | Voter type, weight, states (Undecided/Listening/Swayed/Secured/Refused/Hostile), chance formula; remove static `VoteCount` (moves to `TerritoryManager`) |
| `EnemyMover` | **Change** → `PatrolAI` | Alert states, cone detection, seize meter; remove self-destruct and static `isGameOver`; keep `Scramble()` for the Jammer |
| `GameManager` | **Replace** | Split into `CampaignController` (acts, polls clock, endings) and `HUDController` |
| `PickupSpawner` | **Reuse** | Rates from `CellData`; add salvage and barrel types |
| `MainMenu` | **Change** | Lighthouse title; hide Quit on web |
| `CameraFollow` | **Remove** | Cinemachine (Art Bible §8) |
| `ClampUIWithinSafeArea` | **Reuse** | Run only on resolution change |
| `HuggingFaceTextToSpeech` | **Remove** | Security risk (API key field) |

### 11.3 New ScriptableObject data
`DistrictData` (cells, palette/LUT, cycle, tender params, patrol density) · `CellData` (Addressable scene ref, bounds, spawn tables) · `HouseData` (voter type, weight) · `VoterTypeData` (liked/disliked messages) · `MessageData` (id, icon, VO lines) · `QuestData` (objectives, rewards, prerequisites) · `DialogueGraph` · `UpgradeData` (costs, effects per level, gating) · `GadgetData` · `DifficultyData` · `CharacterData` (portraits, voice id).

### 11.4 Save schema (JSON, version 1)
```json
{
  "version": 1, "slot": "auto", "savedAt": "2027-05-01T20:15:00Z", "playtimeSec": 12840,
  "difficulty": "Standard", "ironman": false, "seizures": 1,
  "act": 2, "district": "FoundryBay", "boat": { "pos": [412.0, 0, -88.5], "rotY": 140, "fuel": 63.5 },
  "parts": 410, "coins": 155,
  "upgrades": { "Engine": 2, "FuelTank": 2, "Transmitter": 1, "SignalStrength": 2, "QuietHull": 1, "SpeechSlots": 1, "Camouflage": 0 },
  "gadgets": { "owned": ["DecoyBuoy", "Jammer"], "equipped": ["DecoyBuoy", "Jammer"] },
  "messages": { "unlocked": ["Peace", "Tradition", "Jobs"], "loadout": ["Jobs", "Tradition", "Peace"] },
  "reputation": { "FishersReach": 58, "FoundryBay": 31, "CapitalHarbour": 0 },
  "houses": { "FR_017": "Secured", "FR_018": "Refused@day3", "FB_102": "Swayed" },
  "quests": { "MQ2.3": { "state": "Active", "counters": { "valves": 2 } }, "SQ1": { "state": "Done" } },
  "flags": { "choice_truth": null, "tobias_rescued": false, "varro_pages": 2, "silent_village": true },
  "clock": { "FishersReach": 912.4, "FoundryBay": 301.0 }, "collected": ["FR_wreck_03", "FR_mast_02"],
  "cosmetics": { "owned": ["Default"], "equipped": "Default" }
}
```
- Size ≈ 15–30 KB. PC: file in `persistentDataPath` + Steam Cloud. Mobile: file in `persistentDataPath`. WebGL: `PlayerPrefs` (IndexedDB) with `PlayerPrefs.Save()` on every autosave; keep under the WebGL storage limit (verify at submission).
- **Save anywhere** except during Chase, boss fights and dialogue; **autosave** on quest step, docking, district entry, mast repair and every 3 min of free sailing (skipped while Suspicious/Chase).

### 11.5 Addressables plan
| Group | Contents | Approx. size | Ships in |
|---|---|---|---|
| `Core` (in base build) | Boot, Lighthouse, UI, shared palette, boats, house prefab, Amos VO | 18 MB | All |
| `District_Reach` | Reach scene + 4 cells, Reach VO/music | 14 MB | All (web demo base download ≈ 32 MB) |
| `District_Foundry` | 5 cells, VO, music | 22 MB | PC, mobile (download after unlock / first Act 2 entry) |
| `District_Capital` | 6 cells, VO, music, endings panels | 28 MB | PC, mobile |
| `Cosmetics` | Skins | 6 MB | PC, mobile |

Mobile: base `.aab` contains `Core` + `District_Reach`; Foundry/Capital as **Play Asset Delivery** fast-follow packs (Addressables integration, verify at submission) and On-Demand Resources or remote catalog on iOS. Web: the `SS_DEMO` build excludes the other district groups entirely.

### 11.6 Platform notes
- **Memory:** budget ≤ 900 MB RAM on a 3 GB Android phone (Medium tier), ≤ 600 MB WebGL heap.
- **Draw calls:** ≤ 150 on mobile/web via one palette material + SRP Batcher; house lights as emissive on Low.
- **NavMesh:** baked per cell; patrols in unloaded cells move along route timelines and re-spawn on load.
- **Steam:** achievements (≈ 30: each act, each ending, all Log pages, landslide, Ironman, no-seize act), Cloud, Steam Input, Deck Verified target.
- **Pause on focus loss** stops polls clock and tenders (Publishing Bible §11).

---

## 12. Analytics

Uses the standard events in Publishing Bible §7 plus:

| Event | Parameters |
|---|---|
| `act_start` / `act_complete` | act, playtime_sec, difficulty |
| `quest_start` / `quest_complete` / `quest_abandon` | quest_id, duration, attempts |
| `district_enter` | district, act, rep |
| `message_switch` (10% sampled) | from, to, houses_in_range |
| `house_flipped` (10% sampled) | district, secured, tender_id |
| `signal_clash` | district, result (drowned / broken) |
| `rep_tier_change` | district, tier |
| `seized` | district, cell, state_before, upgrades_hash |
| `boss_attempt` | boss_id, result, duration |
| `dialogue_choice` | node_id, choice_id |
| `ending_reached` | ending, vote_share, truth, tobias, varro_pages |
| `save_used` | type (manual / auto), platform |
| `unlock_screen_view` / `full_unlock_purchase` | source (act_end / title), price_tier |

### KPIs
| KPI | Target |
|---|---|
| Act 1 completion (of starters) | PC ≥ 70% · mobile ≥ 45% · web ≥ 30% |
| Act 2 completion | PC ≥ 55% · mobile (unlocked) ≥ 65% |
| Act 3 / any ending | PC ≥ 45% · mobile (unlocked) ≥ 55% |
| Mobile Act 1 finishers → `full_campaign` | 8–12% (≈ 3–5% of all installs) |
| Web demo → store click | ≥ 4% of Act 1 finishers |
| Truth/Lie split | Healthy band 55–75% Truth; outside it, revisit the Lie bonus |
| Best ending share | 25–40% of finishers |
| Seizures per hour | 1–3 Standard (higher → tune cones) |
| Median playtime to credits | 6–8 h |

---

## 13. Production plan

Assumes 1 developer full-time + 1 part-time artist (portraits/panels/hero models) + contract writing/edit pass. Art Bible §13 work overlaps M1–M5. Start: January 2027.

| Milestone | Weeks | Done when |
|---|---|---|
| **M0 Stabilise** | 1 | Hybrid M0 fixes done; Input System; TTS script removed; asset audit started |
| **M1 Vertical slice** | 3 | Lantern Cove cell overhauled to Art Bible style; boat, patrol AI, houses with messages, 1 quest, dialogue, save; runs at target fps on mid-range Android + WebGL |
| **M2 Campaign systems** | 3 | Quest, reputation, territory + tender, streaming, map, workshop, day/night all working in Reach |
| **M3 Act 1 = demo** | 3 | Fisher's Reach complete (4 cells, MQ1.x, SQ1, masts, boss 1); web demo + Steam demo builds; mobile unlock flow in sandbox |
| **M4 Act 2** | 3 | Foundry Bay complete with MQ2.x, SQ2/SQ4, boss 2, VO pass 1 |
| **M5 Act 3 + endings** | 3 | Capital complete, choice, prison pier, finale, 4 endings + variants, NG+ |
| **M6 Platform + polish** | 2 | Localisation hooks, accessibility, achievements, perf passes, PAD packs, store builds |
| **M7 Release** | 2 | Store pages live, Play closed test passed, launch builds submitted |
| **Total** | **20 weeks (≈ 5 months)** | |

| Role | Load | Cost estimate (USD) |
|---|---|---|
| Developer / designer | 20 weeks full-time | In-house |
| Artist (portraits 8 × 3, ≈ 45 panels, key art, hero boats) | ≈ 10 weeks part-time | $2,000–5,000 if contracted; $0 in-house |
| Writer / editor (2,200 lines) | 2 weeks | $500–1,500 |
| VO (≈ 500 clips, ElevenLabs commercial plan) | 3 months of plan | Plan-dependent (verify at submission) |
| Music (4 themes × 4 stems) | — | $0–1,500 (AI tool plan or commission) |
| Store fees | — | $25 Play + $100 Steam + $99/yr Apple (Publishing Bible §13) |
| QA (Play closed test 12+ testers, Steam playtest) | 2 weeks | $0–300 |
| **Total cash** | | **≈ $3,000–9,000**, or ≈ $250 + tool plans with in-house art |

---

## 14. Risks & mitigations

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| **Scope:** three open districts are 4–5× the jam content | High | High | Cell-based districts reuse jam layouts; strict MVP and cut list below; Act 1 demo ships first and validates the loop |
| Mobile performance with open water + lights | Medium | High | Cell streaming, emissive lights on Low, performance gate at M1 on a real device |
| WebGL size above 40 MB | Medium | Medium | Demo contains Reach only; Brotli; Addressables groups excluded |
| Rival tender feels like a chore | Medium | High | No off-screen flipping, caps per cycle, Secured/mast immunity, Story mode ×1.5; analytics on `house_flipped` |
| Message system too fiddly on touch | Medium | Medium | Wheel slows time, range hint, auto-suggest toggle (Story mode) |
| Political theme triggers ad/store sensitivity | Low | Medium | Fictional setting copy; block sensitive ad categories; no ads after unlock (Publishing Bible §3.3) |
| AI voice/art licences | Medium | High | Commercial plans only, generation records, Steam AI disclosure |
| Solo burnout | Medium | High | 20-week plan has 2 buffer weeks inside M6/M7; demo revenue/wishlist checkpoint at M3 |

### MVP (must ship) and cut list (cut in this order if behind at M4)
**MVP:** 3 districts with **3 cells each**, all main quests, SQ3 Varro's Log (needed for endings), Truth/Lie, 4 endings, 5 core upgrades, 3 gadgets, rival tender in Acts 2–3, save anywhere, Story/Standard difficulty, Amos VO.

| # | Cut | Saves |
|---|---|---|
| 1 | Real-time day/night → fixed Art Bible time per district | 1 week |
| 2 | Camouflage and Speech Slots trees (all messages always in wheel) | 0.5 week |
| 3 | Rival tender in Act 1 (MQ1.4 becomes a defend-from-patrols quest) | 0.5 week |
| 4 | Fourth to sixth cells per district | 2–3 weeks |
| 5 | VO for characters other than Amos (subtitles only) | 1 week |
| 6 | Harbour errands, paint shop cosmetics | 1 week |
| 7 | iOS at launch (ship later) | 1 week |
| 8 | Hard, Ironman, NG+ (post-launch patch) | 1 week |

---

## 15. Release & marketing plan

### 15.1 Timeline
| Date (target) | Step |
|---|---|
| Feb 2027 (after M1) | Steam "Coming Soon" page, announcement GIFs, press kit page |
| Apr 2027 (M3) | Web demo on itch.io + one portal (CrazyGames or Poki, verify their demo/link rules); Steam demo private playtest |
| Jun 2027 | **Steam Next Fest** with the Act 1 demo (verify event dates and sign-up deadline at submission); target ≥ 5,000 wishlists before launch |
| Jun 2027 | Google Play closed test (12+ testers, 14 days — new personal accounts, verify) |
| Jul 2027 | **Launch:** Steam + itch.io (PC) and Google Play together; 15% launch discount on Steam |
| Q4 2027 | iOS; first patch (Hard/Ironman/NG+ if cut); seasonal "Lantern Festival" cosmetic |

### 15.2 Store listing copy
- **Title:** Signal State: Campaign Trail
- **Short (≤ 80 chars):** `Run a pirate radio campaign across three island districts. Every voice counts.` (78 characters)
- **Steam short description:** *1948, a fictional island nation. Sail a pirate radio boat through three districts, win households with the right message, defend them from state radio, and outwit the Coast Guard on the way to election night.*
- **Long description:**
> The Halvern Isles are holding their first free election in twenty years, and only one party is allowed on the radio.
>
> You are Captain Wren, call sign LANTERN-7: a former navy radio operator with a patched fishing boat and an army-surplus transmitter. Sail an open archipelago, beam your candidate's message into kitchen radios and light the islands up one home at a time — while Commander Varro's Coast Guard hunts every illegal signal.
>
> • **Three open districts:** sunlit fishing villages, smoky shipyards and the searchlit capital
> • **Persuasion, not combat:** Fishermen, Workers, Veterans and Young families each respond to Peace, Jobs, Tradition or Reform — pick wrong and doors slam shut
> • **Hold your ground:** Hale's state-radio boat flips homes back; drown it out before the polls close
> • **Readable stealth:** searchlight cones, alert states and gadgets — Decoy Buoys, Jammers and Flare Bursts
> • **Upgrade your boat:** engine, fuel tank, transmitter, signal strength, quiet hull and more, all visible on the model
> • **Your choices matter:** tell the truth or broadcast a lie, rescue your brother, and earn one of four endings
> • **Play your way:** save anywhere, Story to Ironman difficulty, full gamepad and Steam Deck support
>
> A fictional story about free speech, hard choices and what winning is worth.
- **Mobile addition:** "Act 1 is free. Unlock the full campaign once — no ads, no timers, no paid upgrades."
- **Tags (Steam):** Adventure, Stealth, Narrative, Choices Matter, Boats, Strategy, Stylized, Singleplayer.

### 15.3 Screenshot list (1920×1080, High tier, caption banners)
1. Election-night fly-over of lit lanterns across Capital Harbour — "Light up the Isles"
2. Message wheel open over a Foundry street, chance popups — "Say the right thing"
3. Searchlight cones closing on the boat at the prison pier — "They control the sea"
4. Signal clash with *Steadfast* — "Hold your ground"
5. Dialogue with Calder and the Truth/Lie choice — "What is winning worth?"
6. Workshop with the upgraded boat — "Build your broadcaster"
7. Map with district vote percentages — "Three districts, one election"
8. Varro's cutter in the reeds at golden hour — "Outrun the Commander"

### 15.4 Trailer beat sheet (75 s)
| Time | Beat |
|---|---|
| 0–5 s | Black; static; Amos: "They own the sea, Captain. But nobody owns the air." |
| 5–15 s | Prologue panels (smashed radio, Tobias), cut to the boat leaving the Lighthouse |
| 15–30 s | Sway montage: houses lighting up in all three districts, message wheel snaps |
| 30–42 s | Stealth: searchlight sweep, ? → !, Decoy Buoy save, reeds escape |
| 42–52 s | *Steadfast* flipping homes, Signal clash win |
| 52–62 s | Calder's envelope ("It isn't true, but it will win."), Varro at the pier |
| 62–70 s | Election-night lantern fly-over, music peak |
| 70–75 s | Logo, "Wishlist now" / platforms, rating badge |

A 15-s vertical cut of beats 15–30 s + 62–70 s for Shorts/Reels/TikTok (Publishing Bible §9).

### 15.5 Steam wishlist / Next Fest plan
- Coming Soon page 5 months before launch; devlog every 2 weeks (art overhaul before/after, AI patrol GIFs).
- Demo = Act 1 (`SS_DEMO`), ending on the First Contact boss + "Wishlist" card; demo saves carry over into the full game.
- During Next Fest: 2 livestreams (dev plays Act 1, Q&A), daily social clip, discount/launch date announcement on the final day.
- Outreach: 50 small/mid streamers who play stealth and narrative indies; press kit with key art and GIFs.
- Checkpoint: if < 2,000 wishlists by Next Fest start, move launch by one month and run a second demo update.

---

## 16. Launch checklist (concept-specific)

Shared items (consent, privacy policy, ads test mode, IAP sandbox, ratings, asset audit, store assets) are in [Publishing Bible §12](00_Publishing_Bible.md).

- [ ] Every main quest completable on PC keyboard, gamepad (Steam Deck), Android touch and web mouse/touch
- [ ] All 4 endings + variants reachable; ending condition matrix tested (win/lose × Truth/Lie × Tobias × 0–3 Log pages)
- [ ] Vote tally matches the sum of Swayed/Secured house weights + quest bonuses at polls close
- [ ] Rival tenders never flip houses outside the player's district; Hale's Address respects Rep ≥ 50
- [ ] Save/load round-trip in every district, during each quest step; save migration from demo to full game (web/Steam demo → full, mobile Act 1 → unlock)
- [ ] Autosave never fires during Chase, boss or dialogue; Ironman slot can't be duplicated
- [ ] Mobile: `full_campaign` purchase, Restore Purchases, and "all ads stop after unlock" verified; Foundry/Capital asset packs download and resume after interruption
- [ ] Web demo: ≤ 40 MB download (target 32 MB), Act 1 only, portal ad calls pause audio and gameplay, no breaks during dialogue
- [ ] Steam: demo and full app IDs separate; achievements, Cloud and Deck checks pass; AI disclosure in the Content Survey
- [ ] Patrol AI: no self-destruct, no stuck patrols across cell boundaries, Lost always returns to Patrol
- [ ] VO: every voiced line has subtitles; all clip licences recorded; `HuggingFaceTextToSpeech.cs` absent from the build
- [ ] Store copy and screenshots describe a fictional nation only; no real parties, people or elections
- [ ] Difficulty switch mid-game works; Story mode values match the Publishing Bible Relaxed-mode rule
- [ ] Performance: 60 fps PC, 60 fps mid-range Android (Medium), 30 fps low-end, WebGL 60 fps in desktop Chrome in Fisher's Reach with all lanterns lit
