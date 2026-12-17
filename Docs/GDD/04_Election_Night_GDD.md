# Signal State: Election Night — Game Design Document (Concept #4, Roguelite Strategy)

> **Shared documents (source of truth, not repeated here):**
> [Story Bible](../Story.md) · [Art Bible](00_Art_Bible.md) · [Publishing Bible](00_Publishing_Bible.md) · [Hybrid Design](../HybridDesign.md) (names for voter types, messages, gadgets, patrol states, Parts/Coins).
> This GDD adds only what is specific to the roguelite. Store-policy facts may change: anything marked **(verify at submission)** must be checked against the official docs on the day you submit.

---

## 1. Overview

| | |
|---|---|
| **Title** | *Signal State: Election Night* |
| **Logline** | One night, five districts, one pirate radio boat. Every run is a different "what if" of the Halvern Isles' first free election. Draft perk cards, gamble on a 50/50 electorate and outrun Commander Varro before the polls close. |
| **Genre** | Roguelite strategy / real-time stealth (run-based, deck-of-perks) |
| **Engine** | Unity 6000.3, URP, fully 3D |
| **Run length** | 5 districts × ~3.5 min + 4 stopovers ≈ **17–20 min** |
| **Audience** | 13+ (content suitable for 12+), strategy-curious mobile players, PC roguelite players who like short runs |
| **Expected rating** | PEGI 7 / ESRB E10+ / IARC 7+ (see Publishing Bible §5.3) **(verify at submission)** |

### Platform fit

| Platform | Fit | Reasoning |
|---|---|---|
| **PC (Steam, itch.io)** | ★★★ | Run-based games with unlocks and difficulty ladders are a core PC audience; premium price, no ads; daily seed + Steam leaderboards; Steam Deck friendly (gamepad, 1280×800). |
| **Mobile (Android, iOS)** | ★★★ | Each district is a 3.5-min self-contained round with an auto-save before it, so a run can be split over a commute. One-thumb steering + tap-to-message. Rewarded ads fit naturally as optional run helpers. |
| **Web (portals, itch.io)** | ★★☆ | Instant play and short rounds suit portals, but a 20-min run is long for portal sessions and IndexedDB saves can be wiped. Shipped as a **demo** (limited candidates/cards) that funnels to PC/mobile. |

### Unique selling points
1. **The dice are the voters.** The original jam rule (a house says yes 50% of the time) stays. Strategy is about *managing* that risk: cards, messages and route choices shift the odds you can see on every house.
2. **Every run is an election-night "what if".** Story cards, events and candidates come from the Story Bible cast, so runs produce small stories (Pell's cache saved you, Hale's gaffe won Foundry Bay).
3. **Stealth rounds, not menus.** Each map node is a real-time 3D round (steer, broadcast, dodge searchlights), not an abstract battle screen.
4. **Same seed for everyone, every day.** The Daily Election ranks all players on one seed.

### Design pillars
1. **Visible odds, honest risk.** Every chance is shown as a number before the house decides. No hidden rolls.
2. **Short and splittable.** Never more than ~4 min between save points.
3. **Choices with a story.** Every card, event and candidate is a named piece of the Halvern Isles.
4. **Earned, never bought, power.** Anything that changes win rates is unlocked by playing.

---

## 2. Story & Setting integration

Full world, cast and tone: [Story.md](../Story.md). Roguelite framing follows Story.md §6.4.

- **Frame:** Old Amos, in the Lighthouse, spreads a sea chart on his table: *"Let's say it went differently, Captain. Let's say we started from the east."* Each run is one possible Election Night. Losing is **Static Again** ("Next time."); winning is **The Lantern Shines**, or **Hollow Victory** if the run took the Lie (event *Calder's Draft*, §5.3).
- **Districts:** the five run districts are regions of the Isles built from the three existing scenes (§5.4). District 5 is always **Capital Harbour** and the boss round is **Commander Ines Varro's** flagship.
- **Candidates:** you run the campaign *for* a candidate (Calder, Mags, Amos, Pell, Tobias, Varro). Wren (they/them) is always the captain at the helm; the candidate gives the boat its passive.
- **Lore unlocks:** after runs, **Letters** (intercepted notes between Hale, Varro, Calder, Tobias) and **comic panels** unlock in the Collection, telling the Story.md plot out of order. 36 letters + 12 panels at launch.
- **Tone guardrails:** fictional nation, 1948, no real parties; being caught is "Seized", never violence.

---

## 3. Core Gameplay

### 3.1 In-round loop (one district, the existing real-time core)

1. **Briefing telegram** (3 s, skippable): district name, quota, modifiers.
2. **Sail and broadcast:** the influence sphere is always on. Houses inside it fill a **listen meter** over 2–5 s (current `HouseManager` range). The house then rolls its yes chance (§3.4) and turns green (votes) or red.
3. **Pick a message** per house (Peace / Jobs / Tradition / Reform, as in HybridDesign §3.1). Districts 1–2 offer 2 messages, 3–4 offer 3, 5 offers all 4.
4. **Avoid patrols** (Patrol → Suspicious → Chase → Lost states; visible seize meter). Gadgets: Decoy Buoy, Jammer, Flare Burst (1 charge each unless cards add more; Decoy Buoy is the starting gadget, the others come from cards/candidates).
5. **Collect** fuel barrels and speed pickups (existing `PickupSpawner`).
6. **Polls close** after **3:30** (base). Or **Sign Off early** at the extraction buoy once the quota is met: +1 Fund per 5 s left (max +20).

| Tuning value | Base | Source |
|---|---|---|
| District timer | 210 s | was 300 s in the jam build |
| Listen time | U(2, 5) s | `minInfluenceTime` / `maxInfluenceTime` |
| Broadcast radius | 12 m | sphere collider, scaled by cards |
| Boat speed / boost | 10 / +5 m/s for 3 s | `BoatController` |
| Max fuel / burn | 100 / 0.1 per m | `BoatController` |
| Seize time | 2.0 s in range (D1) | `EnemyMover` hidden timer, now a visible meter |
| Fuel out | Boat drifts at 2 m/s; **Call Pell** (20 Funds, or 1 rewarded ad per run on mobile/web) | HybridDesign §3.4 |
| Seized | Run ends, unless you hold a **Bail** token (towed to start point, −15 s) | |

Votes carry over: the **Election Tally** is the sum of all district votes. Missing a quota does not end the run; it only puts you behind.

### 3.2 Run structure

```
 START (Lighthouse)                                          ELECTION COUNT
   │                                                               ▲
 [D1] ─► (stopover) ─► [D2] ─► (stopover) ─► [D3] ─► (stopover) ─► [D4] ─► (stopover) ─► [D5 BOSS]
  2 nodes   2–3 nodes    2–3     2–3 nodes    2–3     2–3 nodes    2–3     Shop + Event    Capital Harbour
```

- **District tiers (rounds):** 5. Each tier offers 2–3 district nodes on the chart; you sail one route.
- **Stopovers:** 4, between tiers. Choose one node: Shop, Event, Lighthouse Radio (rest), or Mystery.
- **After every district:** pick **1 of 3 perk cards** (or skip for +10 Funds).
- **Win:** Election Tally ≥ **Election Target** after D5. Target at Heat 0 = **50** (quotas 6 / 8 / 10 / 12 / 14).

### 3.3 Node types

| Node | Icon on chart | Content | Reward |
|---|---|---|---|
| **District (normal)** | Lantern pin | Standard round; 18/20/24/26/28 houses for D1–D5 | Card pick (C/U weighted), Funds from houses |
| **District (elite: "Iron Tide Stronghold")** | Red anchor stamp | +4 houses, quota +2, +1 patrol at +10% speed, 1 searchlight tower | Card pick with **1 guaranteed Rare**, +25 Funds, +3 Parts |
| **Shop ("Smugglers' Wharf")** | Crate | 3 cards, 2 consumables, card removal | — |
| **Event** | Telegram | One of 14 events (§5.3) | Varies |
| **Lighthouse Radio (rest)** | Lighthouse | Choose one: refill a Bail token if you have none (once per run) / **Polish** a card (+50% effect) / remove a card | — |
| **Mystery** | ? buoy | 50% Event, 30% Shop, 20% free Common card | — |
| **Boss: Capital Harbour** | Varro's pennant | Always D5 (§3.6) | Election count |

### 3.4 Vote math

Every house shows its final chance as a number on its pennant while it listens.

```
p_yes = clamp( (B + M + min(C + E, 0.30) + S) × K , 0.10 , 0.90 )
```

| Term | Meaning | Values |
|---|---|---|
| **B** | Base chance | **0.50** (the jam rule). Heat 6+: 0.45 |
| **M** | Message match | +0.25 liked, −0.25 disliked, 0 neutral. Message cards add on top (e.g. *Union Hall Banner* +0.10 on Workers) and are **not** capped by the 0.30 cap |
| **C** | Sum of additive card bonuses (pp) | e.g. *Kitchen Table Talk* +0.05, *Momentum* up to +0.15 |
| **E** | Event, curse and candidate terms | e.g. *Calder's Draft (Lie)* +0.10, curse *Hale's Propaganda* −0.05 |
| **min(C+E, 0.30)** | Positive non-message bonus cap | Negative values are not capped |
| **S** | **Sympathy** (anti-streak) | After 4 refusals in a row, the next house gets +0.15 (shown as a badge) |
| **K** | Product of multipliers | *Scandal Leak* ×0.80; *Ghost Signal* none; default 1.0 |
| **0.10 / 0.90** | Hard floor and ceiling | Risk never fully disappears; no house is hopeless |

**Votes per yes:** `v = 1 × candidate multiplier` (Mags: Workers ×2) + card bonuses (*Lantern Chain*, *Midnight Broadcast*). Elite districts: no change per house; they just have more houses.

**Listen time:** `t = U(2,5) × (1 − L)`, where `L` = sum of listen-speed bonuses (Calder 0.20, *Radio Tower* 0.30), capped at **0.50**.

**Worked example:** Workers house, Jobs message (+0.25), *Union Hall Banner* (+0.10), *Kitchen Table Talk* (+0.05), *Scandal Leak* (×0.80): `(0.50 + 0.35 + 0.05) × 0.80 = 0.72` → shown "72%".

**Expected vote check (Heat 0, no cards):** ~70% of houses reached × ~60% average chance ≈ 49 of 116 houses ≈ target 50. Cards and candidates are what push a run over the line.

### 3.5 Patrol scaling

Base values (Heat 0, normal node). Elite: +1 patrol, +10% speed. Player boat is 10 m/s.

| District | Patrols | Speed (m/s) | Detection range (m) | Seize time (s) | Extras |
|---|---|---|---|---|---|
| D1 | 2 | 7.0 | 10 | 2.0 | Patrol + Chase states only |
| D2 | 3 | 7.5 | 11 | 2.0 | Suspicious state on |
| D3 | 4 | 8.0 | 12 | 1.8 | 1 searchlight tower |
| D4 | 5 | 8.5 | 12 | 1.8 | 2 towers, rain (−10% visibility both ways) |
| D5 (boss) | 4 + Varro | 9.0 (Varro 10.5 in phase 3) | 14 (Varro 16) | 1.6 (Varro 1.4) | 3 phases (§3.6) |

Heat modifiers stack on top (§5.5). Patrols never self-destruct (fixes the jam bug where `EnemyMover` calls `Destroy` after its patrol count).

### 3.6 Boss round: Capital Harbour (Level 3)

28 houses, quota 14, all 4 messages, timer 210 s.

| Phase | Time | What happens |
|---|---|---|
| 1. Sweep | 0–90 s | 4 cutters patrol; Varro's flagship circles the harbour mouth with 2 sweeping searchlights |
| 2. Lockdown | 90–150 s | Harbour booms close 2 of 4 channels (chosen by seed); 2 searchlight towers switch on; houses near the naval base get +0.05 chance ("they're angry about the curfew") |
| 3. Pursuit | 150–210 s | Varro hunts you directly. Reaching the **Radio Mast buoy** before the polls close plays the **Final Speech**: +5 votes |

Being seized by Varro ends the run even with Bail unless the card *Varro's Doubt* is held (then Bail works as normal). Win or lose, the **Election Count** cutscene plays: lanterns across all 5 districts light up on the chart, tally vs target.

---

## 4. Controls per platform

Input System actions: `Move`, `MessageNext`, `MessagePrev`, `Gadget1`, `Gadget2`, `Gadget3`, `Interact` (sign off / select), `Pause`, `MapPan`.

| Action | Mobile (touch) | Web | PC (KB/M) | Gamepad (PC, Steam Deck) |
|---|---|---|---|---|
| Steer | Floating joystick, left half | WASD / arrows, hold-mouse to steer, or touch (auto-detected) | WASD / arrows | Left stick |
| Change message | Message wheel, bottom right (tap a slice) | Q / E, mouse wheel | Q / E, 1–4 direct | LB / RB |
| Gadgets | 3 round buttons, right | Space / Shift / F | Space / Shift / F | A / B / X |
| Sign off at buoy | Button pops up at buoy | Enter | Enter | Y |
| Choose node / card | Tap | Click | Click / 1–3 | D-pad + A |
| Inspect card | Long-press | Right-click | Right-click / Tab | Y |
| Pause | Top-left icon | Esc | Esc | Start |

Landscape only on mobile; PC has full rebinding; left-handed touch layout (Publishing Bible §11).

---

## 5. Content

### 5.1 Perk cards (46 at launch + 3 curses)

Rarity weights in a normal card pick: Common 60% / Uncommon 30% / Rare 10%; Scandal cards replace one slot 15% of the time. **Start** = unlocked from the first run (20 cards). Others unlock with Parts bundles or achievements (§6.3).

| # | Card | Rarity | Effect | Synergy tag | Unlock |
|---|---|---|---|---|---|
| 1 | Kitchen Table Talk | Common | +0.05 chance | CHANCE | Start |
| 2 | Longwire Antenna | Common | +15% broadcast radius | SIGNAL | Start |
| 3 | Pell's Hidden Cache | Common | +1 barrel spawn point per district; barrels give +25% fuel | FUEL | Start |
| 4 | Jerry Cans | Common | +30% max fuel | FUEL | Start |
| 5 | Fisherman's Almanac | Common | Peace gives extra +0.10 on Fishermen | MESSAGE | Start |
| 6 | Union Hall Banner | Common | Jobs gives extra +0.10 on Workers | MESSAGE | Start |
| 7 | Veterans' Bugle | Common | Tradition gives extra +0.10 on Veterans | MESSAGE | Start |
| 8 | School Board Letter | Common | Reform gives extra +0.10 on Young families | MESSAGE | Start |
| 9 | Quiet Hull Paint | Common | −20% patrol detection range | STEALTH | Start |
| 10 | Spare Decoy | Common | +1 Decoy Buoy charge per district | GADGET | Start |
| 11 | Collection Tin | Common | +1 Fund per swayed house | FUNDS | Start |
| 12 | Brass Band | Common | A sway gives undecided houses within 15 m +0.10 for 10 s | COMBO | Start |
| 13 | Seawall Shortcut | Common | Start each district in a sheltered cove; patrols activate 10 s late | STEALTH | Start |
| 14 | Calm Waters | Common | +20% turning, −10% fuel burn while turning | FUEL | Bundle 1 |
| 15 | Radio Tower | Uncommon | Listen meters fill 30% faster | SIGNAL | Start |
| 16 | Bribed Harbourmaster | Uncommon | Shop prices −25% | FUNDS | Start |
| 17 | Door-to-Door | Uncommon | Each refused house can be re-heard once at −0.15 | CHANCE | Start |
| 18 | Momentum | Uncommon | +0.03 per consecutive yes (max +0.15); resets on a refusal | COMBO | Start |
| 19 | Fog Machine | Uncommon | Once per district: 8 s fog bank, all patrols go to Lost | STEALTH | Start |
| 20 | Amos's Jammer Mk II | Uncommon | Gain Jammer; duration 3 → 5 s; +1 charge | GADGET | Start |
| 21 | Mags's Flares | Uncommon | Gain Flare Burst; +1 charge; radius +30% | GADGET | Bundle 1 |
| 22 | Sail Rig | Uncommon | No fuel burn below 40% speed | FUEL | Bundle 1 |
| 23 | Smuggler's Route | Uncommon | Speed pickups last 6 s instead of 3 s | FUEL | Bundle 2 |
| 24 | Party Dinner | Uncommon | +20 Funds now; +5 Funds at each stopover | FUNDS | Bundle 2 |
| 25 | Late Edition | Uncommon | Polls close 30 s later in every district | TIME | Bundle 2 |
| 26 | Hale's Curfew Leak | Uncommon | Patrol routes drawn on the water for the whole district | STEALTH | Bundle 3 |
| 27 | Searchlight Schedule | Uncommon | Searchlights (towers and cutters) go dark 3 s every 15 s | STEALTH | Bundle 3 |
| 28 | Calder's Speechbook | Uncommon | Liked messages give +0.35 instead of +0.25 | MESSAGE | Bundle 3 |
| 29 | Leaflet Gulls | Uncommon | Every 40 s, a random undecided house within 40 m starts listening at 50% | SIGNAL | Bundle 4 |
| 30 | Hale's Gaffe on Air | Rare | +0.15 chance during the first 60 s of each district | CHANCE | Start |
| 31 | Bribed Coast Guard | Rare | The first patrol to spot you each district ignores you for the rest of it | STEALTH | Start |
| 32 | Polyglot Script | Rare | Disliked messages give 0 instead of −0.25 | MESSAGE | Bundle 4 |
| 33 | Bandwagon | Rare | Once the district quota is met, remaining houses get +0.10 | COMBO | Bundle 4 |
| 34 | Echo Relay | Rare | Each swayed house emits a 5 m pulse for 5 s that also fills listen meters | SIGNAL | Bundle 5 |
| 35 | Gadget Belt | Rare | Used gadget charges recharge after 30 s | GADGET | Bundle 5 |
| 36 | War Chest | Rare | At each stopover gain 10% of held Funds (max 15) | FUNDS | Bundle 5 |
| 37 | Lantern Chain | Rare | 3 sways within 10 s give +1 bonus vote | COMBO | Bundle 6 |
| 38 | Tobias's Crystal Set | Rare | At district end, each refused house has a 20% chance to flip to yes | CHANCE | Bundle 6 |
| 39 | Bail Bondsman | Rare | +1 Bail token | STEALTH | Bundle 6 |
| 40 | The People's Recount | Rare | Once per run, after a district: re-roll all its refused houses at 0.50 | CHANCE | Bundle 7 |
| 41 | Varro's Doubt | Rare | Boss: Varro's seize meter fills 35% slower and Bail works against her | STEALTH | Find 3 Varro's Log pages |
| 42 | Scandal Leak | Scandal | Chance ×0.80; +50% max fuel; +2 Funds per swayed house | SCANDAL / FUEL | Start |
| 43 | Overcharged Engine | Scandal | +25% speed; +40% fuel burn | SCANDAL / FUEL | Bundle 7 |
| 44 | Rumour Mill | Scandal | +0.08 chance; every refusal makes the nearest patrol Suspicious | SCANDAL / CHANCE | Bundle 8 |
| 45 | Midnight Broadcast | Scandal | Polls close 30 s earlier; every 2nd sway counts 2 votes | SCANDAL / COMBO | Bundle 8 |
| 46 | Ghost Signal | Scandal | Broadcast radius −20%; patrol detection −40% | SCANDAL / STEALTH | Bundle 8 |

**Curses (Iron Tide cards; added by Heat or events, removable at Shop or Lighthouse Radio):**

| Curse | Effect |
|---|---|
| Hale's Propaganda | −0.05 chance |
| Curfew | Polls close 20 s earlier |
| Informant | One patrol starts each district in Chase toward your spawn |

**Synergy builds the tags support:** *Message specialist* (MESSAGE + Polyglot), *Ghost captain* (STEALTH + Ghost Signal + Seawall), *Speed sweeper* (SIGNAL + Radio Tower + Echo Relay), *Smuggler economy* (FUNDS + Bribed Harbourmaster + War Chest), *Momentum* (COMBO + Bandwagon + Lantern Chain).

### 5.2 Candidates

| Candidate | Passive | Drawback | Unlock |
|---|---|---|---|
| **Iris Calder** | Listen meters fill 20% faster | — | Start |
| **Old Amos Brandt** | +15% broadcast radius; starts with Jammer (1 charge) | Max fuel −10% | Complete 3 runs (any result) |
| **Marguerite "Mags" Okafor** | Workers houses count 2 votes | Fishermen −0.05 | Sway 6+ Workers houses in a single district |
| **Pell** | Barrels +30% fuel; Shop prices −15% | Starts with 0 Bail (others start with 1) | Collect 60 fuel barrels across runs |
| **Tobias** | Start with *Tobias's Crystal Set*; first card pick each run shows 4 cards | Broadcast radius −10% | Win one election |
| **Ines Varro** | Patrols ignore you for the first 30 s of each district | Card picks show 2 cards in D1–D2 | Win at Heat 2+ after finding all 3 Varro's Log pages (best-ending analogue) |

### 5.3 Events (stopovers and Mystery nodes)

| # | Event | Choices → outcomes |
|---|---|---|
| 1 | **Pell's Distress Flare** | Tow him: next district −20 s, gain *Pell's Hidden Cache* · Sell his location: +40 Funds, barrels −50% for the run · Ignore: nothing |
| 2 | **Calder's Draft** (once per run, D3+ only) | **Truth**: choose a Rare MESSAGE card · **Lie**: +0.10 chance for the rest of the run; a win becomes *Hollow Victory* (−25% Parts, unique letter) |
| 3 | **Mags at the Gates** | Accept her test: next district, sway 6 Workers → +5 votes and *Union Hall Banner*; fail → nothing · Decline: +15 Funds |
| 4 | **The Silent Village** | Bring radio parts (30 Funds): +5 votes now · Promise to return: Lore letter, nothing else |
| 5 | **Varro's Log Page** | Take it: next district +1 patrol; +1 log page (meta) · Leave it |
| 6 | **Hale's Radio Address** | Listen: reveal all node contents of the next two tiers · Jam it: +0.05 chance next district, but +1 patrol |
| 7 | **Smugglers' Market** | Trade a card for 50 Funds · Buy a random Rare for 70 Funds · Leave |
| 8 | **Storm Warning** | Sail through: skip the next stopover, +15 Funds, next district in rain · Wait it out: next district −20 s |
| 9 | **Informant on the Pier** | Pay 25 Funds: *Hale's Curfew Leak* for one district · Threaten him: 50% free effect, 50% gain *Informant* curse |
| 10 | **Tobias's Letter** | Reply by broadcast: next district −10 s, start it with 2 Momentum stacks, Lore letter · Keep it safe: Lore letter |
| 11 | **Amos's Bench** | Polish one card (+50% effect) · Remove one card · Take 1 Bail token for 40 Funds |
| 12 | **Printers' Strike** | Pay 40 Funds: gain *Leaflet Gulls* · Ask a favour: next card pick re-rolls once free |
| 13 | **Coast Guard Deserter** | Hide him: +1 Bail, next district +1 patrol · Turn him away: nothing |
| 14 | **Rival Broadcast** | Chase the Iron Tide copy-boat: next district has a marked buoy; reach it for +6 votes · Ignore |

### 5.4 Procedural map and district generation

**Chart generation (per run, from `runSeed`):**
1. 5 tiers; tier 1 has 2 nodes, tiers 2–4 have 2–3 nodes, tier 5 is the boss (1 node).
2. Each node links forward to 1–2 nodes in the next tier; no crossing lines; every node reachable.
3. Elite nodes: never in tier 1; at most 1 per tier; at least 1 per run (Heat 5+: at least 2).
4. Stopover tiers: 2–3 choices from {Shop, Event, Lighthouse Radio, Mystery}; at least one Shop among stopovers 2–3; Lighthouse Radio at most twice per run; stopover 4 (before the boss) always offers Shop + Event.
5. No two identical stopover types in one choice row.

**District arenas (built from the 3 existing scenes):** each scene is split into **3 sectors** (island clusters with their own houses, patrol points, spawn points and extraction buoy), giving **9 arenas**.

| Tier | Scene pool | District names (generated from pool) | Time of day / weather |
|---|---|---|---|
| 1 | Level 1 | Fisher's Reach, Gull Rock, Netmenders' Cove | Golden afternoon |
| 2 | Level 1 or 2 | Cinder Shoals, Foundry Bay | Late afternoon / smoky |
| 3 | Level 2 | Foundry Bay, Ropewalk Docks, Slag Point | Smoky dusk |
| 4 | Level 2 or 3 | Ropewalk Docks, Lamplight Quay | Rainy night |
| 5 | Level 3 (whole map) | Capital Harbour | Night, searchlights |

**Per-arena randomisation:** houses enabled from the sector's pool (target count ±2), voter-type mix by district (D1: 60% Fishermen / 40% Veterans; D3: 50% Workers; D5: even mix), patrol route chosen from 3 authored route sets per sector, pickup spawn points (existing spawner), start cove and extraction buoy from 3 candidates each. An arena never repeats in the same run.

### 5.5 Heat levels (difficulty ladder)

Heat N includes all effects of Heats 1…N. Heat N+1 unlocks by winning at Heat N with any candidate. Score multiplier: ×(1 + 0.15 × Heat).

| Heat | Name | Added effect |
|---|---|---|
| 0 | Quiet Night | Base game |
| 1 | Rumours | Election Target +10% (55) |
| 2 | Curfew Bells | Patrol speed +10% |
| 3 | Price Controls | Shop prices +20% |
| 4 | No Bail | Start with 0 Bail tokens |
| 5 | Stronghold | +1 patrol from D3; at least 2 elite nodes |
| 6 | Fearful Isles | Base chance B = 0.45 |
| 7 | Dry Docks | Fuel pickups −25% |
| 8 | Varro's Resolve | Boss phase 3 starts at 120 s; Varro seize time 1.2 s |
| 9 | Hale's Machine | Start each run with the *Hale's Propaganda* curse |
| 10 | Landslide or Nothing | Polls close 30 s earlier; Election Target +20% total (60) |

Relaxed mode (Publishing Bible §11) is allowed at any Heat; such runs get a small marker on leaderboards.

### 5.6 Daily Election

- One seed per UTC day; fixed candidate (rotates), Heat 2, fixed first card pick.
- One ranked attempt per day; replays are unranked.
- **No ads, continues or rerolls** in ranked daily runs.
- Score = `Votes × 100 + Funds left × 2 + Districts quota met × 250 + Final Speech 500`, × Heat multiplier.
- Leaderboards: Steam Leaderboards (PC), Google Play Games Services and Game Center (mobile) **(verify at submission)**, web: Unity Gaming Services Leaderboards or the portal's own (offline fallback: local best).

---

## 6. Progression & Economy

### 6.1 Currencies

| Currency | Scope | Earned | Spent on |
|---|---|---|---|
| **Funds** (the Lantern war chest, ƒ) | Run only, lost at run end | +3 per swayed house, +10 per quota met, +1 per 5 s early sign-off (max 20), +25 elite, events | Shop cards and consumables, Call Pell, removals |
| **Parts** (meta, gameplay) | Persistent | Per run (formula below) | Card bundles at Amos's Workshop, starting-loadout slots |
| **Coins** (meta, cosmetic) | Persistent | 5 per district cleared, +15 per win, daily first run +20 | Boat skins, card backs, chart styles, lantern colours |
| **Letters / Log pages** | Persistent collectibles | Events, milestones | Lore Collection; Varro unlock |

**Parts per run** = `4 × districts cleared + 2 × quotas met + 3 × elites won + 15 if election won`, × (1 + 0.15 × Heat), +10 on the first run ever. Typical: 14 (lose at D3) to 40 (win at Heat 0).

### 6.2 Shop prices (Heat 0)

| Item | Price (Funds) |
|---|---|
| Common / Uncommon / Rare card | 30 / 50 / 80 |
| Remove a card | 40 (+15 each further removal) |
| Gadget charge (Decoy / Jammer / Flare) | 20 / 30 / 30 |
| Bail token (max 2 held) | 75 |
| Full refuel for next district start | 15 |
| Re-roll shop | 10 |

Expected Funds per district: ~35–50, so one Common/Uncommon per shop plus one consumable.

### 6.3 Unlock schedule

**Amos's Workshop card bundles (Parts):** 8 bundles of 3 cards: 30, 40, 50, 60, 70, 80, 90, 100 (total 520 Parts ≈ 16–20 runs). Plus *Calm Waters* etc. per table §5.1. **Starting-loadout slots:** 1 slot at 60 Parts, 2nd at 150: start each run with one chosen Common card you have unlocked.

**Milestones:** first D5 reached → *Varro boss intro* comic panel; first win → Heat 1 + Tobias; every 3 runs → 1 Lore letter; each new Heat win → a cosmetic chart style.

### 6.4 First 10 runs (Heat 0, average player model)

| Run | Expected result | Parts earned | Balance after unlocks | Unlock / event |
|---|---|---|---|---|
| 0 | Rehearsal (FTUE, §10.3) | 0 | 0 | Tutorial |
| 1 | Seized in D2 | 18 (incl. first-run +10) | 18 | Letter 1 |
| 2 | Ends in D3 | 14 | 32 → buy Bundle 1 (30) → 2 | |
| 3 | Ends in D3 | 16 | 18 | **Amos** (3 runs); Letter 2 |
| 4 | Ends in D4 | 22 | 40 → Bundle 2 (40) → 0 | **Mags** likely (6 Workers in one district) |
| 5 | Reaches D5, loses count | 26 | 26 | Boss intro panel |
| 6 | Ends in D4 | 22 | 48 | Letter 3 |
| 7 | **First win** (~49% of players by run 7, target) | 40 | 88 → Bundle 3 (50) → 38 | **Heat 1**, **Tobias** |
| 8 | Loses D5 at Heat 1 | 30 | 68 → Loadout slot 1 (60) → 8 | |
| 9 | Ends in D4, Heat 1 | 25 | 33 | Letter 4; Pell ~60 barrels around here |
| 10 | Win at Heat 1 | 46 | 79 → Bundle 4 (60) → 19 | **Heat 2**, chart style |

Coins by run 10: ~400, enough for 1–2 cosmetics without paying.

---

## 7. Monetization & Ads

Shared rules, SDKs, consent and caps: [Publishing Bible §3–5](00_Publishing_Bible.md). Concept-specific decisions:

| | **PC (Steam / itch.io)** | **Mobile (Google Play / iOS)** | **Web (portals / itch.io)** |
|---|---|---|---|
| Model | **Premium $7.99** (launch −15%) **(verify at submission)** | **Free**, full game, all gameplay unlocks earnable | **Free demo** (`SS_DEMO`) |
| Content | Everything | Everything | Calder + Amos, 20 Start cards, Heat 0–2, Daily Election, 9 arenas |
| Ads | None | Rewarded (optional) + rare interstitial | Portal rewarded + `commercialBreak` |
| IAP | Optional cosmetic DLC "Lantern Liveries" $2.99; soundtrack $3.99 | See SKUs below | None; "Get the full game" links (where the portal allows) |

### 7.1 Ad placements (mobile and web)

| Placement | Type | Reward | Cap |
|---|---|---|---|
| **Call Pell** (fuel out) | Rewarded | Full refuel | 1 per run (else 20 Funds) |
| **Appeal the Seizure** | Rewarded | Revive at district start with seize reset, −30 s | 1 per run; not at Heat 6+; never in Daily |
| **Recount the Cards** | Rewarded | Re-roll a 3-card pick | 1 per run; never in Daily |
| **Double Parts** | Rewarded | ×2 Parts on the results screen | 1 per run |
| **Daily Coins** | Rewarded | +30 Coins (cosmetic) | 1 per day |
| **Run-end break** | Interstitial (mobile) / `commercialBreak` (web) | — | Only on the results screen; ≥ 8 min since the last ad; never in the first session or the first 3 runs; never after a run that ended in D1; max 1 per run |
| **Mid-run break (web only)** | `commercialBreak` | — | At the stopover after D3 only, if ≥ 3 min since last ad |

Hard cap: **3 rewarded ads per run, 10 per day.** Ad rewards in non-Daily runs set a `assisted` flag shown on the local run history only. `remove_ads` removes interstitials; rewarded stay optional.

### 7.2 IAP SKUs (mobile)

| SKU | Type | Price (USD) | Contents |
|---|---|---|---|
| `remove_ads` | Non-consumable | $2.99 | Removes interstitials |
| `supporter_pack` | Non-consumable | $4.99 | Remove Ads + Golden Lantern boat + 500 Coins + supporter badge + gold card back |
| `skin_pack_harbour` | Non-consumable | $1.99 | 3 boat skins |
| `skin_pack_candidates` (concept-specific) | Non-consumable | $2.99 | 6 candidate-themed boat liveries + 6 candidate card backs (**cosmetic only**) |
| `coins_small` / `coins_medium` / `coins_large` | Consumable | $0.99 / $2.99 / $6.99 | 300 / 1,000 / 2,600 Coins (cosmetics only) |

Use local price tiers, lower for emerging markets (Publishing Bible §4).

### 7.3 Decision: no paid candidate pack

Candidates change win rates by an estimated 5–15 percentage points and are used on the Daily leaderboard. Selling them would be pay-to-win and would split the leaderboard. They are **always earned**. The `skin_pack_candidates` SKU sells only their *look*. Premium-on-mobile was considered and rejected: a free download with earned content gives a wider funnel in emerging markets, and roguelite run-end placements give natural ad moments.

### 7.4 Never monetized
Cards, card bundles, candidates, Heat levels, Bail tokens, Funds, Parts, Daily attempts, lore letters, energy/stamina (there is none), and any randomised paid reward (no loot boxes).

---

## 8. Visual direction

Follows the [Art Bible](00_Art_Bible.md) entirely (3D tabletop diorama, `M_Palette_Lit`, `SG_ToonLit`, `SG_Water`, searchlight cones, 3-state houses). Concept-specific additions:

- **Run map = a 3D nautical chart on Amos's table.** Not a flat UI: a real-time 3D scene of a paper sea chart (depth soundings, compass rose, rhumb lines) lit by a desk lamp. Nodes are **brass pins** and painted tokens; the player's route is drawn in pencil as you go; your boat is a carved wooden token that slides along. Elite nodes carry a red Iron Tide wax stamp; the boss node holds Varro's pennant on a pin. The camera tilts down over the chart with tilt-shift on High tier.
- **Perk cards = 1940s printed cards.** Letterpress look on yellowed card stock; halftone portrait or object illustration; title in poster type; effect in typewriter type; rarity shown by **ink colour and border stamp** (Common: black ink; Uncommon: Lantern green; Rare: amber with gold foil edge; Scandal: purple "CONFIDENTIAL" stamp; Curse: red Iron Tide anchor stamp). Synergy tag as a small icon in the corner (shape-coded for colour-blind play). Card back: Lantern emblem (cosmetic backs from IAP/Coins).
- **Card pick moment:** 3 cards slap onto the chart table one by one (paper flutter); the picked card gets a rubber-stamp "FILED".
- **District variations:** tier = time of day (afternoon → dusk → smoky dusk → rainy night → night), plus per-sector colour grading LUT. Elite arenas add Iron Tide banners, a searchlight tower prop and a red tint in the LUT.
- **Election Count:** the camera pulls up from Capital Harbour to the chart, and each district's swayed houses become lit lanterns on the map; the share screenshot.
- **Collection:** letters as typed/handwritten paper props in a 3D drawer; comic panels per Art Bible §4.4.
- **New art assets:** chart table diorama (≤ 60k tris), 9 node token meshes, 49 card illustrations (2D, 512×720, painted over if AI-assisted), 6 candidate portraits (3 expressions each, shared with the story set), Varro flagship (Art Bible §6 boss variant), searchlight tower, harbour boom.

---

## 9. Audio

Base direction: Art Bible §12. Concept-specific:

| Cue | Description |
|---|---|
| Chart music | Quiet radio-jazz on a crackling desk radio; one stem added per tier reached |
| District music | Per-tier adaptive stems (accordion swing → brass/industrial → noir sax); chase layer on Suspicious/Chase |
| Boss | Varro's theme: low brass ostinato, siren motif, tempo rises each phase |
| Card deal / pick | Paper flick ×3, rubber stamp thud on pick, pencil scratch on route draw |
| Rarity reveal | Rare: short bell chime; Scandal: muted trumpet "wah"; Curse: foghorn sting |
| Shop | Creaking wharf, coin clink |
| Event | Teletype clatter while the telegram types out |
| Election Count | Vote tally clicks like a mechanical counter; win: full band swell; lose: radio tuning down to static |
| Daily Election | 3-note bulletin jingle on the title card |
| Voice | Amos one-liners per node type (~40 lines), Varro barks in boss (~12), Hale radio snippets in events (~10); all through the old-radio filter |

---

## 10. UI/UX

### 10.1 Screen flow

```
Boot → Consent (mobile/web, EEA etc.) → Title (Lighthouse diorama)
  ├─ New Run → Candidate Select → Heat Select → RUN MAP (chart)
  │     ├─ District node → Briefing telegram → ROUND (HUD) → District Results → CARD PICK → RUN MAP
  │     ├─ Shop node → SHOP → RUN MAP
  │     ├─ Event node → EVENT → RUN MAP
  │     ├─ Lighthouse Radio → REST → RUN MAP
  │     └─ Boss → ROUND (boss) → ELECTION COUNT → RUN RESULTS → (ad break rules) → Title
  ├─ Continue Run (if save exists) → RUN MAP
  ├─ Daily Election → Daily briefing → RUN MAP (seeded) → … → Leaderboard
  ├─ Workshop (Parts: bundles, loadout slots)
  ├─ Collection (cards, candidates, letters, panels, cosmetics)
  ├─ Shop (mobile: IAP + Coins cosmetics; hidden on PC/SS_PREMIUM)
  └─ Settings / Credits / Privacy
Pause (any time in a round): Resume · Deck · Settings · Abandon Run
```

### 10.2 Screens

| Screen | Key elements |
|---|---|
| **Run Map** | 3D chart; current tier highlighted; hover/tap node → tooltip (type, district name, modifiers if revealed); top bar: Election Tally vs Target (swing-o-meter), Funds, Bail tokens, gadget charges; Deck button |
| **Round HUD** | Art Bible §10 layout + quota bar `7/10`, district tier `D3/5`, Sympathy badge, active card icons (max 6 visible, rest in a "+3" chip) |
| **District Results** | Stamp "DISTRICT WON" / "BEHIND"; votes, quota, Funds earned; tally bar animates; Double Parts not here (run end only) |
| **Card Pick** | 3 cards on the chart; tap to inspect, tap again to pick; "Skip (+10ƒ)"; "Recount" rewarded button (mobile/web, if available); synergy highlight when a card matches a tag you hold ≥2 times |
| **Shop** | 3 cards + 2 consumables on a crate; prices in ƒ; removal service; re-roll |
| **Event** | Telegram text typed out, portrait, 2–3 ticket buttons, outcomes shown with exact numbers (and odds where random) |
| **Rest** | 3 lantern choices (Polish / Remove / Bail) |
| **Election Count / Run Results** | Lantern map reveal, ending title (Lantern Shines / Hollow Victory / Static Again / Seized), score, Parts, Coins, unlocks, Double Parts offer, share button (screenshot) |
| **Collection** | Tabs: Cards (with win rate per card, local stats), Candidates (unlock conditions + progress bars), Letters, Panels, Cosmetics |
| **Candidate Select** | 3D portrait card on a stand, passive and drawback, locked ones show condition and progress |

### 10.3 FTUE

1. **Rehearsal run (Run 0):** 2 short districts (2:30 each) in Fisher's Reach, Calder, scripted cards. Teaches (with Story.md §7 tutorial lines): steering, listen meter + visible chance, messages, a patrol and the seize meter, Decoy Buoy, picking a card (forced *Kitchen Table Talk* vs two greyed cards), one Shop visit, the tally.
2. **Run 1:** full run; Amos telegram explains the chart and Heat is hidden until the first win.
3. Tooltips first-time-only: elite node, event, Scandal card, Bail, Sympathy badge.
4. No ads before run 4 (see §7.1). Target: Rehearsal ≤ 7 min, ≥ 85% mobile completion.

---

## 11. Technical design

### 11.1 Systems

| System | Responsibility |
|---|---|
| `RunManager` (persistent singleton) | Owns `RunState`; advances nodes; loads scenes additively; ends run |
| `RunGenerator` | Builds the chart graph from `runSeed` using `MapGenRules` (§5.4) |
| `SeededRng` | xorshift128+ with **separate streams** derived from `runSeed`: `map`, `cards`, `shop`, `events`, `arena`, `houses`. House rolls use `hash(runSeed, tier, houseId)`, so restarting a district never re-rolls outcomes and Daily seeds stay identical regardless of player choices |
| `ArenaBuilder` | Activates a sector root in Level 1/2/3; enables houses, routes, pickups, start cove and buoy from `ArenaData` |
| `ModifierSystem` | Data-driven stats: `StatId` (VoteChanceAdd, VoteChanceMul, ListenSpeed, Radius, PatrolSpeed, DetectRange, SeizeTime, FuelMax, FuelBurn, Timer, ShopPrice, FundsPerSway…), `ModOp` (Add, Mul, Override), `Trigger` (Always, DistrictStart, FirstNSeconds, OnSway, OnRefuse, OnQuotaMet, OnSpotted, Stopover). `GetStat(id, context)` applies caps from §3.4 |
| `VoteResolver` | Computes `p_yes` (§3.4), shows it on the house, rolls from the `houses` stream |
| `CardEffect` | `[SerializeReference]` polymorphic effects for the ~10% of cards that need logic (Echo Relay, Leaflet Gulls, Recount); the rest are pure stat modifiers |
| `EventRunner` | Plays `EventData` (text keys, choices, effect lists, odds) |
| `MetaProgress` | Parts, Coins, unlocks, stats, Heat per candidate, letters |
| `LeaderboardService` | Through `PlatformServices` (Publishing Bible §2) |

### 11.2 Existing code: reuse / change / remove

| Current | Action |
|---|---|
| `BoatController` | **Change:** Input System; read speed/fuel/turn from `ModifierSystem`; fix reverse; drift on empty fuel instead of stop |
| `HouseManager` | **Change:** remove static `VoteCount` (moves to `RoundController`); add voter type, message, listen meter, chance pennant; call `VoteResolver` instead of `Random.value > 0.5f`; add 3 visual states; `Reset()` for re-hearing |
| `EnemyMover` | **Change:** alert states, seize meter, searchlight cone, stats from modifiers; **remove** the self-`Destroy` after N patrols; keep `Scramble()` for Jammer; add `VarroBoss` subclass with phases |
| `GameManager` | **Split** into `RoundController` (timer, quota, sign-off, seize/fuel outcomes, reports to `RunManager`) and `HUDController`; remove `Destroy(enemy)` on level complete and the `NextLevel` scene chain |
| `PickupSpawner` (`PickupSpwanner.cs`) | **Reuse** with spawn interval/fuel amounts from modifiers; rename file to match the class |
| `CameraFollow` | **Replace** with Cinemachine (Art Bible §8) |
| `MainMenu` | **Change** into Lighthouse title; hide Quit on WebGL |
| `ClampUIWithinSafeArea` (`Assets/Prefabs/UiClamp`) | **Reuse**; only update on screen-size change |
| `HuggingFaceTextToSpeech` | **Remove** (API key risk; Publishing Bible §6) |
| Scenes `Level 1/2/3` | **Reuse**; reorganise into 3 sector roots each + full-map root for Level 3 boss; author 3 patrol route sets per sector |
| Scene `MainMenu` | Becomes `Lighthouse`; new `Boot` and `RunMap` (chart diorama) scenes |

**New scripts:** `RunManager`, `RunGenerator`, `SeededRng`, `ArenaBuilder`, `RoundController`, `HUDController`, `VoteResolver`, `ModifierSystem`, `CardEffect` (+ ~6 subclasses), `CardPickUI`, `ShopUI`, `EventRunner`/`EventUI`, `RunMapView`, `ElectionCountView`, `MetaProgress`, `SaveSystem`, `DailyService`, `PlatformServices` (shared), `VarroBoss`, `MessageWheel`, `GadgetController`.

### 11.3 ScriptableObjects

| SO | Fields |
|---|---|
| `CardData` | id, nameKey, descKey, rarity, tags[], art, modifiers[] (StatId, ModOp, value, trigger, duration), effects[] (SerializeReference), unlockId, isCurse |
| `CandidateData` | id, portrait, passive modifiers[], drawback modifiers[], startCards[], startBail, unlockCondition |
| `ArenaData` | scene, sectorRootName, houseIds[], routeSets[3], startCoves[3], buoys[3], voterMix, tierRange |
| `DistrictTierData` | tier, timer, quota, houseTarget, patrols, speed, detect, seize, messages allowed, lut |
| `HeatData` | level, modifiers[], targetMultiplier, startCurses[] |
| `EventData` | id, tierRange, weight, textKey, choices[] (labelKey, costFunds, odds, effects[]) |
| `MapGenRules` | node counts per tier, elite rules, stopover weights |
| `UnlockBundleData` | id, cost, cardIds[3] |

### 11.4 Save schema (JSON via `PlayerPrefs`; Steam Cloud on PC)

Saved at **every node entry** (start of each district and stopover). Quitting mid-district resumes at that district's start with the same arena and house rolls.

```json
{
  "version": 3,
  "meta": { "parts": 19, "coins": 410, "unlocks": ["bundle_1","bundle_2","cand_amos"],
            "heatMax": { "calder": 2, "amos": 1 }, "barrelsTotal": 58, "logPages": 1,
            "letters": [1,2,3,4], "cardStats": { "radio_tower": { "runs": 6, "wins": 2 } },
            "cosmetics": { "boat": "pells_skiff", "cardBack": "default", "chart": "default" },
            "adsCounters": { "day": "2026-12-17", "rewardedToday": 2 } },
  "run": { "seed": 912773451, "daily": false, "candidate": "calder", "heat": 1,
           "tier": 3, "nodeId": "t3_n1", "path": ["t1_n0","s1_shop","t2_n2","s2_event"],
           "tally": 21, "quotasMet": 2, "funds": 64, "bail": 1,
           "gadgets": { "decoy": 1, "jammer": 1, "flare": 0 },
           "cards": [ { "id": "radio_tower", "polished": false }, { "id": "scandal_leak", "polished": false } ],
           "flags": { "lie": false, "assisted": false, "callPellUsed": false },
           "rngState": { "cards": "…", "shop": "…", "events": "…" } }
}
```

Migrations by `version`; unknown card ids are dropped with a Funds refund.

### 11.5 Platform notes
- **WebGL:** `RunMap` chart and Level 1 in the first download (< 30 MB); Level 2/3 via Addressables; save after every node (IndexedDB) and warn that clearing browser data deletes progress; demo content gated by `SS_DEMO`.
- **Mobile:** pause + save on `OnApplicationPause`; timer stops in background; 60 fps Medium tier; touch targets ≥ 9 mm on card pick.
- **PC:** Steam Cloud, achievements (24: per candidate win, Heat 5/10, all cards, each ending), Steam Deck layout at 1280×800, rebinding.
- **Determinism:** gameplay simulation stays physics-based (not lockstep); the Daily only needs identical *content* (map, arenas, offers, house rolls), which the separate RNG streams guarantee.

---

## 12. Analytics

Shared events and SDK: Publishing Bible §7. Concept-specific events:

| Event | Parameters |
|---|---|
| `run_start` | run_id, candidate, heat, daily, seed, loadout_card |
| `node_chosen` | run_id, tier, node_type, options_offered |
| `district_start` / `district_end` | run_id, tier, arena_id, elite, result (quota_met / behind / seized / signed_off), votes, quota, time_left, refusals_streak_max |
| `card_offered` | run_id, tier, card_ids[3], source (pick/shop/event) |
| `card_picked` / `card_skipped` | run_id, tier, card_id, deck_size, tags_held |
| `shop_purchase` | run_id, item, price, funds_before |
| `event_choice` | run_id, event_id, choice, outcome (for odds events) |
| `sympathy_triggered` | run_id, tier |
| `rewarded_used` | run_id, placement (call_pell / appeal / recount / double_parts) |
| `run_end` | run_id, result (win / hollow / lost_count / seized), run_end_district, tally, target, duration_s, cards[], assisted |
| `daily_submit` | date, score, rank_bucket |
| `unlock` | type (bundle/candidate/heat/letter), id, run_index |

**Derived metrics (dashboard):** `card_pick_rate` = picked / offered; `card_win_rate` = wins in runs holding the card / runs holding it (flag cards outside 35–65% of the average win rate at that Heat); candidate win rate per Heat; `run_end_district` distribution (expect a roughly even fall-off, not a wall at D3); refusal streak lengths.

**KPIs (concept targets):** Rehearsal completion ≥ 85% (mobile); first win by run 7 for ≥ 50% of players who reach run 7; median run 17–20 min; runs per DAU (mobile) ≥ 1.5; Daily participation ≥ 20% of DAU; D1/D7 per Publishing Bible §7; no card above 70% pick rate.

---

## 13. Production plan (7 weeks, solo programmer + part-time artist)

| Milestone | Weeks | Done when |
|---|---|---|
| **M0 Stabilise** | 1 | Jam bugs fixed (reverse, static VoteCount, patrol self-destroy, camera jitter); TTS script removed; Input System; `RoundController` split; sectors marked in the 3 scenes |
| **M1 Round core** | 2 | `ModifierSystem`, `VoteResolver` with visible chance, messages + voter types, patrol states + seize meter, sign-off buoy, Decoy/Jammer/Flare; one district playable on touch, KB and gamepad |
| **M2 Run layer** | 3 | Seeded `RunGenerator`, chart scene, card pick, shop, 6 events, rest, save at nodes, run results; a full 5-district run playable with 20 cards |
| **M3 Content** | 4–5 | All 46 cards + 3 curses, 6 candidates, 14 events, 9 arenas, Varro boss 3 phases, Heat 0–10, Daily seed + leaderboards, meta (Parts, bundles, Collection, letters); balance pass with an automated sim of `VoteResolver` (10k runs per card) |
| **M4 Art + platforms** | 5–6 | Art Bible style test locked, card art, chart diorama, district LUTs; `PlatformServices` with LevelPlay/AdMob + IAP + portal SDK behind flags; WebGL demo < 40 MB; Android `.aab`; Windows build; Steam page live |
| **M5 Polish + release** | 7 (+1 buffer) | FTUE, audio, juice, accessibility, localisation keys; analytics; store assets and trailer; Google Play closed test started (14 days, runs in parallel with web soft launch) |

**Roles:** designer/programmer (full time), 3D/2D artist (~50%, Art Bible plan overlaps M1–M5), audio (contract or licensed library, ~1 week total), 12+ closed testers (Play), 5–10 playtesters per week from M2.

**Cost:** store fees per Publishing Bible §13 (~$125 for Web + Android + Steam; iOS +$99/yr). Concept extras: card illustrations paint-over $0–400, Steam leaderboards free, UGS Leaderboards free tier **(verify at submission)**, trailer music $0–100. **Total extra: $0–500.**

---

## 14. Risks & mitigations

| Risk | Impact | Mitigation |
|---|---|---|
| 50% randomness feels unfair ("I did everything right and lost") | Churn, bad reviews | Visible chance on every house; 0.10 floor / 0.90 cap; **Sympathy** after 4 refusals; quotas are soft (behind ≠ dead); Recount/Crystal Set cards; post-run "luck report" (expected vs actual votes) |
| Snowballing stat stacks trivialise runs | Heat ladder meaningless | +0.30 cap on non-message bonuses; listen-speed cap 0.50; simulate builds offline; weekly balance patches from `card_win_rate` |
| Run too long for mobile/web | Abandonment | Saves at every node; 3.5-min districts; Late Edition-style timers tuned via analytics; web demo pitches the full game |
| Only 3 scenes → repetitive maps | Low replay | 9 sectors × 3 route sets × 3 starts × time-of-day/weather × house subsets; add 1 new sector per post-launch update |
| Scope creep (cards/events) | Miss 7–8 weeks | Data-driven SOs; 90% of cards are pure modifiers; events share one runner; cut list: Tobias candidate, Mystery node, chart styles |
| Daily seed desync across platforms | Leaderboard disputes | Separate RNG streams; content-only determinism; version the generator and tie each Daily to a generator version |
| Ad/IAP seen as pay-to-win | Reviews, policy | No gameplay purchases (§7.4); ad helpers disabled in Daily and Heat 6+; `assisted` flag |
| Political-theme ad filtering | Lower fill | Clearly fictional metadata; block sensitive categories (Publishing Bible §3.3) |
| Asset licences (jam assets) | Store removal | Publishing Bible §6 audit before M4 |

---

## 15. Release & marketing plan

Order (Publishing Bible §12): **Web demo soft launch** (weeks 7–9) → **Google Play** (closed test from week 7, production ~week 9–10) → **Steam** (page live in M4, Next Fest with the demo if timing fits, launch ~week 10+) → **iOS** after Android is stable.

### 15.1 Store listing copy

- **Title:** Signal State: Election Night
- **App Store subtitle (≤30):** `Pirate radio roguelite` (22)
- **Short description (≤80, Play):** `Roguelite pirate-radio runs: sway 5 island districts before the polls close.` (76)
- **Long description:**

> It is Election Night in the Halvern Isles, 1948: a fictional island nation's first free vote in twenty years. Only one party is allowed on the radio. You have a fishing boat, a transmitter and five districts to win before the polls close.
>
> Every run is a different Election Night. Chart a route across the islands, broadcast to every village you can reach and slip past the Coast Guard's searchlights. Every house shows its odds. Every choice changes them.
>
> • Real-time stealth rounds: steer, broadcast, pick the right message, dodge the grey boats
> • 46 perk cards from the islands' story: Pell's Hidden Cache, Hale's Gaffe on Air, Bribed Coast Guard…
> • 6 candidates with their own passives, all earned by playing
> • Elite strongholds, smugglers' wharves, telegram events and a final chase against Commander Varro
> • 10 Heat levels and a Daily Election where everyone plays the same seed
> • A hand-built 3D miniature world in 1940s poster style
>
> No real parties, no real elections: just lanterns, radios and a lot of open water. Every voice. Every island.

- **Steam tags:** Roguelite, Strategy, Stealth, Boats, Stylized, Singleplayer, Replay Value, Procedural Generation **(verify available tags at submission)**.

### 15.2 Screenshot list (6–8, High tier, poster caption banners)
1. Night harbour: boat slipping between two searchlight cones ("Outrun the grey boats").
2. House pennant showing "72%" with Jobs message selected ("Every house shows its odds").
3. Card pick: three printed cards on the chart table ("Draft perks from the islands' story").
4. 3D chart run map with route pencil line and elite stamp ("Chart your Election Night").
5. Foundry Bay dusk, combo of 3 houses lighting up ("Light up whole districts").
6. Varro's flagship boss phase 3 ("Survive Commander Varro").
7. Election Count lantern map reveal ("Win the count").
8. Collection: candidates + letters ("6 candidates, 36 secret letters").

### 15.3 Trailer beat sheet (45 s, 1080p60; 15 s vertical cut for Shorts)

| Time | Beat |
|---|---|
| 0–4 s | Black; radio static; Amos: *"Let's say it went differently, Captain."* |
| 4–9 s | Hook: searchlight sweeps, boat ducks behind a rock, seize meter nearly full, released |
| 9–16 s | Broadcast montage: chance numbers ticking, houses lighting green, one red slam |
| 16–23 s | Chart table: cards slapping down, "FILED" stamp, route pencil line |
| 23–30 s | Variety: Foundry smoke, rain at Lamplight Quay, event telegram, shop crate |
| 30–38 s | Varro boss: twin searchlights, siren, sprint to the Radio Mast buoy |
| 38–42 s | Election Count: the whole chart fills with lanterns |
| 42–45 s | Logo, "Every run, a new Election Night", platforms + wishlist/download |

### 15.4 Per-platform notes
- **Web:** portal thumbnails with the card-pick shot; Daily Election as the return hook; demo end screen links to Steam/Play where allowed.
- **Android/iOS:** feature graphic = boat between searchlights + three cards fanned; preview video uses the 15 s cut.
- **Steam:** capsule = key art (Art Bible §11) with three cards fanned in the corner; demo with Calder + Amos for Next Fest; launch discount 15%.

---

## 16. Launch checklist (concept-specific)

Shared items (legal audit, consent, ads test mode, IAP sandbox, performance, store assets): **[Publishing Bible §12](00_Publishing_Bible.md)**.

- [ ] All 46 cards + 3 curses have text keys, art, tags and pass the sim (no card outside 35–65% relative win-rate band at Heat 0)
- [ ] Vote formula unit tests: caps (0.10/0.90, +0.30, listen 0.50), Sympathy, multipliers, Mags vote doubling
- [ ] Same `runSeed` produces identical chart, arenas, offers and house rolls on WebGL, Android and Windows (golden-seed test)
- [ ] Resume from save at every node type; quitting mid-district does not re-roll houses
- [ ] Save migration from version 1 → current tested
- [ ] Daily: one ranked attempt, ads/continues/rerolls disabled, leaderboard submit on each platform, offline fallback
- [ ] Ad caps enforced (3/run, 10/day, none before run 4, none in Daily) and verified in logs
- [ ] `SS_DEMO` build exposes only Calder, Amos, 20 Start cards, Heat 0–2
- [ ] `SS_PREMIUM` (PC) contains no ad/IAP UI; Steam achievements and Cloud work
- [ ] Every candidate unlock condition reachable and tracked; Varro's Log pages appear in events
- [ ] All 4 run endings (Lantern Shines, Hollow Victory, Static Again, Seized) play and unlock their letters
- [ ] Rehearsal run completable with touch only, KB only and gamepad only; ≤ 7 min
- [ ] Card text readable at 1280×800 (Steam Deck) and on a 5.5" phone
- [ ] Store copy and screenshots contain no real parties, elections or candidates
- [ ] `skin_pack_candidates` contains cosmetics only; store description says so
