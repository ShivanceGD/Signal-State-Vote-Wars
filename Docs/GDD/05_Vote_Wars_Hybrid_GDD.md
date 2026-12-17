# Signal State: Vote Wars — Flagship GDD (Hybrid: Rush + Campaign)

> **The recommended version to ship.** It combines concept #1 (*Signal Rush*, short arcade missions) with concept #3 (*Campaign Trail*, story, upgrades and messages), designed to rate ★★★ on Web, Mobile and PC.
>
> Shared documents: [Story](../Story.md) · [Art Bible](00_Art_Bible.md) · [Publishing Bible](00_Publishing_Bible.md) · earlier summary: [HybridDesign.md](../HybridDesign.md) (this GDD replaces it where they differ).

---

## 1. Overview

| | |
|---|---|
| **Title** | Signal State: Vote Wars |
| **Logline** | Sail a pirate radio boat through a 1948 island nation, beam your message into village homes, and outrun the Coast Guard to win the first free election in twenty years. |
| **Genre** | Arcade stealth-strategy with light RPG progression ("hybrid-casual") |
| **Perspective** | 3D, angled top-down (Art Bible §8) |
| **Platforms** | Web (WebGL), Android, iOS, Windows PC (Steam, itch.io) |
| **Audience** | 13+ store audience (content suitable for 12+); casual-to-midcore players who like short sessions with some depth |
| **Expected rating** | PEGI 7 / ESRB E10+ / IARC 7+ (verify at submission) |
| **Session length** | 2–4 minutes per mission; 10–60 minutes per sitting |
| **Content at launch** | 27 campaign missions + 4 side missions + endless Rush mode + daily run; 4 endings; New Game+ |
| **Business model** | Mobile: free, with rewarded ads and gentle interstitials + IAP. Web: free demo + ads. PC: premium $6.99 |

### Platform fit
| Platform | Rating | Why |
|---|---|---|
| Mobile | ★★★ | One-thumb steering, missions under 4 minutes, plays offline, rewarded ads only where the player wants them |
| Web | ★★★ | Playable in under 15 seconds; first download under 20–40 MB; keyboard, mouse and touch all detected; free District 1 + Rush mode built for portals |
| PC | ★★★ | 4–6 hour story with a moral choice and 4 endings, an upgrade tree, gamepad support, Steam achievements, no ads |

### Unique selling points
1. **Light is the score.** Every voter you win lights a lantern, and by the end the whole map glows (Art Bible §5).
2. **Persuasion over combat:** pick the right message for the right voter while staying out of the searchlights.
3. **Short missions, long story:** easy to pick up, with a story worth finishing.
4. **One game everywhere:** the same saves, missions and look on phone, browser and PC.

### Design pillars
1. **Readable tension:** you always see what the patrols see (searchlight cones, ? and ! icons, seize meter).
2. **Every run moves you forward:** even a failed mission pays some Parts.
3. **Fair luck:** the chance of a yes is always shown, and players can influence it.
4. **Respect the player:** no energy timers, no pay-to-win, no forced ads.

---

## 2. Story and setting

The game follows [Story.md](../Story.md) in full: the Halvern Isles in 1948, Wren (they/them), Old Amos, Senator Calder, Admiral Hale, Commander Varro, Pell, Mags and Tobias.

| Story beat | Where it happens in the game |
|---|---|
| Prologue "Static" | 6 comic panels before the first mission (skippable) |
| Act 1: The First Lantern | District 1 missions 1-1 to 1-8, boss 1-B *First Contact* |
| Act 2: Iron and Smoke | District 2, boss 2-B *Dockyard Lockdown* |
| Act 3: Election Night | District 3, the Truth or Lie choice before 3-6, boss 3-B *Election Night* |
| Endings | Decided by total votes across all districts + the Truth or Lie choice + side mission *Varro's Log* (needed for the best ending) |
| Story delivery | Telegram briefings (one line each), 2–4 comic panels between acts, portrait dialogue in the Lighthouse hub (at most 3 lines per visit) |

**The Truth or Lie choice in gameplay:**
- **Truth:** normal chances, and *Varro's Log* stays available.
- **Lie:** +10% yes chance on every house for the rest of Act 3, but the best ending is locked and the *Hollow Victory* ending plays if you win.

**Ending conditions** (votes = total campaign votes ÷ total possible votes):
| Ending | Condition |
|---|---|
| The Lantern Shines | Truth + 3-B won + *Varro's Log* complete + votes ≥ 60% |
| Hollow Victory | Lie + 3-B won |
| Static Again | 3-B won but votes < 45% (any choice) |
| *(Truth, 45–59%, or log missing)* | "The Lantern Shines" without the Varro epilogue: a lighter good ending |
| Seized | Mission failure (retry, not a campaign ending) |

---

## 3. Core gameplay

### 3.1 Moment to moment (every 30 seconds)
**Steer → keep houses inside the broadcast circle → choose the right message → the house decides → keep moving before the patrols see you.**

#### Boat (rebuild of `BoatController`)
| Setting | Base value | Notes |
|---|---|---|
| Forward thrust | 10 (force) → top speed ≈ 7 m/s | Engine upgrade: +8% per level |
| Reverse | 50% of forward | Fixes the current bug where reverse pushes forward |
| Turn rate | Scales with speed (current lerp kept); at least 30% turning when stopped | So players can turn on the spot on a phone |
| Drift factor | 0.8 (kept) | |
| Fuel | 100 units; 0.1 per metre travelled (kept) | Fuel Tank upgrade: +20 per level, −5% burn per level |
| Out of fuel | The boat drifts at 15% speed; a "Call Pell" button appears | Never a soft-lock |
| Speed boost pickup | +50% thrust for 3 s + a forward push | Kept from the current game |

#### Broadcast and houses (rebuild of `HouseManager`)
- **Broadcast radius:** 6 m base, **+0.8 m per Transmitter level**.
- **Listen meter:** a house inside the circle fills its meter over **3.0 s** (base), **−8% per Signal Strength level**. Leaving the circle pauses the meter; after 4 s outside it drains.
- **Chance of a yes** (shown on the house as it fills):

```
chance = clamp( 0.50
              + messageMod          // +0.25 if the message matches the voter, −0.25 if it clashes, 0 otherwise
              + 0.04 × SignalLevel  // 0 … +0.20
              + 0.10 × LieChoice    // Act 3 only, if the player chose Lie
              + districtMod,        // D1 +0.05, D2 0, D3 −0.05
              0.10, 0.95 )
```
- **Swayed:** the lantern lights and you get +1 vote, +Support score and combo +1.
- **Refused:** the shutters slam. That house is locked for this mission, and the combo is kept but not increased.
- **Combo:** each sway within **6 s** of the previous one adds +1, up to ×5. The combo multiplies the **Support score** (used for stars) and adds +2 Parts per level of combo at the results screen.

#### Messages (new: `MessageWheel`)
| Voter | Likes | Dislikes | Icon |
|---|---|---|---|
| Fishermen | Peace | Reform | Net / fish |
| Workers | Jobs | Tradition | Cog |
| Veterans | Tradition | Peace | Medal |
| Young families | Reform | Jobs | Book |
- Switching messages takes **0.4 s** (the antenna re-tunes with a radio "zip"); no other cost.
- District 1 offers Peace and Tradition; District 2 adds Jobs; District 3 adds Reform.
- **Auto-tune assist** (setting, on by default on mobile): when exactly one voter type is inside your circle, the matching message is chosen automatically. Purists can turn it off for +10% Support score.

#### Patrols (rebuild of `EnemyMover`)
| State | Trigger | Behaviour | Display |
|---|---|---|---|
| Patrol | Default | Follows patrol points in a loop (**never self-destructs**) | Searchlight sweeping ±35° |
| Suspicious | Player inside the vision cone for less than 0.75 s, or a broadcast heard within 4 m of the cone | Moves to the last seen point at 70% speed | Yellow ? |
| Chase | Player inside the cone for 0.75 s or more | Chases at **1.15× the player's base top speed** | Red ! + siren |
| Lost | Out of sight for 3 s | Searches the area for 4 s, then returns to Patrol | Grey … |
- **Vision cone:** 70° wide, **10 m** range (**−0.8 m per Quiet Hull level**); island geometry blocks the view.
- **Seize meter:** fills while a chasing patrol is within **2.5 m**, taking **2.0 s** to fill; drains at 1 per second otherwise. When full: **SEIZED** (mission fail).
- **Scaling per district:** D1 2–3 patrols; D2 3–5 with speed ×1.05; D3 4–6 with speed ×1.10, plus static **harbour searchlights**.

#### Gadgets (story unlocks; one button each)
| Gadget | Unlocked | Effect | Cooldown |
|---|---|---|---|
| Decoy Buoy (from Pell) | after 1-4 | Drops a buoy that broadcasts static; patrols within 15 m investigate it for 5 s | 25 s |
| Jammer (from Amos) | after 2-3 | Freezes the nearest patrol within 12 m for 3 s and turns its searchlight off (uses the existing `Scramble()` idea) | 30 s |
| Flare Burst (from Mags) | after 3-2 | Pushes back every patrol within 8 m and empties your seize meter | 45 s |
- You carry **two gadget slots**, chosen in the Workshop.

### 3.2 Mission loop (2–4 minutes)
1. **Telegram briefing** (one line from Amos, skippable) showing the vote target and timer.
2. **Play:** reach the vote target before the polls close.
3. **Extraction:** once the target is reached, an extraction buoy appears 40–80 m away and **every patrol is set to Suspicious**. Reach the buoy to win. Extra votes on the way still count for stars.
4. **Results:** a stamp ("DISTRICT WON" / "SEIZED" / "POLLS CLOSED"), stars, Parts, Coins and a **rewarded ad offer for double Parts** (mobile/web).

**Stars:**
- ★ Mission complete
- ★★ Support score ≥ the mission's 2-star threshold
- ★★★ Support score ≥ the 3-star threshold **and** never seized/caught (Continue used counts as caught)

**How a mission can fail:**
- Seized by a patrol
- Polls close before the target is reached
- Out of fuel and the timer runs out while drifting

A failed mission still pays **25% of its Parts** (pillar 2).

### 3.3 Long-term loop
```
Lighthouse hub ──► District map ──► Mission ──► Results ──► Workshop (upgrades) ──┐
      ▲                                                                           │
      └───────────────────── story panels / dialogue ◄────────────────────────────┘
```
- **Campaign:** 3 districts × (8 missions + 1 boss), plus 4 side missions.
- **Rush mode** (unlocks after 1-3): an endless run on a random island layout; patrols ramp up every 30 s; score = Support; pays Coins + a few Parts.
- **Daily Run:** a Rush seed shared by everyone each day; one rewarded or ranked attempt plus unlimited practice runs; local or online leaderboard.
- **New Game+:** after any ending. Patrols ×1.15 speed, vision +1.5 m, and a *Golden Antenna* skin. Upgrades carry over.

---

## 4. Controls

| Action | Mobile (touch) | Web | PC |
|---|---|---|---|
| Steer | **Floating joystick** (left 50% of the screen); drag direction = heading, distance = throttle | WASD / arrows **or** hold the left mouse button to steer toward the cursor; touch detected automatically | WASD / arrows; gamepad left stick + right trigger for throttle (option) |
| Reverse | Pull the joystick back | S / ↓ | S / ↓ / left trigger |
| Next / previous message | Tap the message wheel; swipe on it | E / Q, mouse wheel | E / Q, gamepad RB / LB |
| Gadget 1 / 2 | Two buttons on the right | Space / Shift | Space / Shift; gamepad A / X |
| Call Pell (refuel) | Pops up when fuel is empty | F | F / gamepad Y |
| Pause | Top-left icon; also when the app loses focus | Esc; also on tab blur | Esc / Start |
- All actions live in `InputSystem_Actions.inputactions` (it already exists in `Assets/`); `BoatController` reads `Move` instead of `Input.GetKey`.
- PC: full key rebinding (Input System rebinding UI); button prompts switch automatically between keyboard, Xbox and PlayStation glyphs.
- Mobile: left-handed layout option; joystick size and opacity settings.

---

## 5. Content and level design

### 5.1 Missions from existing scenes
Each mission is a **`MissionData` ScriptableObject** pointing at one of the existing scenes (`Level 1/2/3` become **District 1/2/3**) and setting:
- `activeArea` (bounding volume)
- `houseIds[]`
- `patrolSetups[]` (route, speed, count)
- `allowedMessages`
- `voteTarget`
- `timeLimit`
- `pickupRates`
- `extractionPoints[]`
- `starThresholds`
- `briefingKey`
- `rewards`

Unused houses in a mission are dimmed scenery. One district scene therefore hosts **8 missions + 1 boss + side content**.

### 5.2 Mission list
| ID | Name | New element taught | Houses active | Target | Timer | Patrols |
|---|---|---|---|---|---|---|
| 1-1 | First Light | Steering, broadcast circle | 5 | 3 | 180 s | 0 |
| 1-2 | Kitchen Radios | Listen meter, chance display | 8 | 5 | 180 s | 1 (slow) |
| 1-3 | Grey Boats | Patrols, vision cone, ? and ! | 10 | 6 | 180 s | 2 |
| 1-4 | Pell's Barrels | Fuel, Call Pell, Decoy Buoy | 12 | 7 | 200 s | 2 |
| 1-5 | Two Voices | Messages: Peace / Tradition | 12 | 7 | 200 s | 2 |
| 1-6 | Lantern Chain | Combos | 14 | 9 | 200 s | 3 |
| 1-7 | Fog Bank | Reduced visibility (patrols and player) | 14 | 9 | 220 s | 3 |
| 1-8 | The Reach Votes | District test | 18 | 11 | 240 s | 3 |
| 1-B | First Contact | Boss: escape Varro's cutter to the lighthouse | — | Survive 90 s + reach the exit | — | Varro + 2 |
| 2-1 | Smoke Stacks | Jobs message | 12 | 7 | 200 s | 3 |
| 2-2 | Night Shift | Night lighting; Suspicious state focus | 14 | 8 | 200 s | 3 |
| 2-3 | Jam the Line | Jammer | 14 | 9 | 210 s | 4 |
| 2-4 | Crane Shadows | Hiding in the shadows of cranes and ships | 16 | 10 | 220 s | 4 |
| 2-5 | Rival Signal | **Iron Tide broadcast buoys** turn houses back unless switched off by sailing past | 16 | 10 | 220 s | 4 |
| 2-6 | Union Hall | Vote block: 5 houses that sway together | 18 | 11 | 230 s | 4 |
| 2-7 | Oil Slick | Slippery water zones (drift ×1.5) | 18 | 11 | 230 s | 5 |
| 2-8 | The Bay Votes | District test | 22 | 13 | 240 s | 5 |
| 2-B | Dockyard Lockdown | Boss: defend Mags's dock area for 90 s against waves of patrols | — | Hold 90 s | — | Waves |
| 3-1 | Capital Lights | Reform message, harbour searchlights | 14 | 8 | 210 s | 4 + 2 lights |
| 3-2 | Flare Up | Flare Burst | 16 | 9 | 220 s | 5 |
| 3-3 | Embassy Row | All 4 voter types mixed | 18 | 11 | 230 s | 5 |
| 3-4 | Curfew | Timed curfew sirens: patrols are fast for 10 s every 40 s | 18 | 11 | 230 s | 5 |
| 3-5 | The Prison Pier | Rescue Tobias (escort: he follows your boat) | 10 | 6 | 240 s | 6 |
| — | *Truth or Lie choice* | Story panel | | | | |
| 3-6 | Last Broadcast | Combined test | 22 | 13 | 240 s | 6 |
| 3-7 | Rival Boat | The Iron Tide broadcast **boat** turns houses back: chase it off with the Jammer | 20 | 12 | 240 s | 5 + rival |
| 3-8 | Midnight | Final district test | 26 | 15 | 270 s | 6 + 2 lights |
| 3-B | Election Night | Boss: Varro's final chase through the harbour, then the vote-count cutscene | — | Escape | — | Varro + 4 |

**Side missions** (shown on the district map after the listed mission):
| Side mission | Unlocks after | Goal | Reward |
|---|---|---|---|
| Pell's Missing Cargo | 1-6 | Collect 5 barrels in 120 s | +1 Fuel Tank level (free), 100 Parts |
| The Silent Village | 2-4 | Deliver radio parts to 4 houses, then sway 6 | 150 Parts, +5 campaign votes |
| Mags's Strike | 2-7 | Defend the dock for 60 s | "Tugboat" skin, 150 Parts |
| Varro's Log | 3-3 | Find 3 logbook pages hidden under searchlights | Required for the best ending; "Cutter" skin |

### 5.3 Difficulty
- **Modes** (changeable at any time):
  - **Relaxed:** timer +50%, patrols −25% speed
  - **Standard**
  - **Hard:** vision +2 m, seize time 1.5 s, star rewards +25%
- **Dynamic help:** after 3 failures on the same mission, offer "Amos's Tip" (a short GIF and hint); after 5, offer Relaxed for this mission only.

---

## 6. Progression and economy

### 6.1 Currencies
| Currency | Used for | Earned from | Can be bought? |
|---|---|---|---|
| **Parts** (brass gear) | Upgrades | Missions, side missions, Rush (a few), rewarded double | **No** (no pay-to-win) |
| **Coins** (gold) | Cosmetic skins, flags, antenna styles, lantern colours | Missions (small), Rush, Daily Run, daily crate, IAP | Yes (mobile only) |
| **Votes** | Story and endings | Swaying houses in campaign missions (best result per mission counts) | No |

### 6.2 Parts sources
| Source | Amount |
|---|---|
| Mission complete (first time) | 50 + 15 per star (65–95) |
| Mission replay | 50% of the first-time amount, best result only, once per day per mission |
| Combo bonus | +2 per combo level reached (max +10) |
| Failure | 25% of the base amount |
| Boss | 150 |
| Side mission | 100–150 |
| Rush | 1 per 200 Support score (cap 40 per run) |
| Rewarded "double Parts" | ×2 the mission payout (mobile/web; once per result screen) |

**Estimated Parts from a campaign without replays:** 24 × ~80 + 3 × 150 + 4 × 125 ≈ **2,870**.

### 6.3 Upgrades (5 levels each)
| Level | Cost (Parts) | Running total |
|---|---|---|
| 1 | 60 | 60 |
| 2 | 120 | 180 |
| 3 | 200 | 380 |
| 4 | 320 | 700 |
| 5 | 480 | 1,180 |

5 upgrades × 1,180 = **5,900 Parts to max everything**. A normal campaign reaches about **50%** of that (roughly level 3 in everything, or level 5 in a favourite two). Replays, Rush and New Game+ fill the rest: a long tail without paywalls.

| Upgrade | Per level | At max |
|---|---|---|
| Engine | +8% thrust and turning | +40% |
| Fuel Tank | +20 fuel, −5% burn | 200 fuel, −25% burn |
| Transmitter | +0.8 m radius | 10 m |
| Signal Strength | +4% chance, −8% listen time | +20%, 1.8 s |
| Quiet Hull | −0.8 m vision range against you | Patrol vision 6 m |

### 6.4 Coins and cosmetics
- Earned: mission complete 10, ★★★ +5, Rush 1 per 100 Support (cap 60), Daily Run 50 (+100 for the top 10%), **daily Lantern Crate**: 20–60 Coins free once a day.
- Prices:
  - boat skins 400–900
  - flags 150
  - antenna styles 250
  - lantern colours 200
- Example skins: Pell's Smuggler Skiff, Mags's Tugboat, Newsprint Hull, Parade Float, Night Owl, Golden Lantern (supporter), Cutter (story), Golden Antenna (NG+).

### 6.5 First 7 days (mobile, about 15 minutes a day)
| Day | Expected progress | Unlocks |
|---|---|---|
| 1 | Prologue, 1-1 to 1-5 | Decoy Buoy, first Engine and Transmitter levels, Rush mode |
| 2 | 1-6 to 1-B | Pell's Missing Cargo, first skin bought with Coins |
| 3 | 2-1 to 2-4 | Jammer, Daily Run habit |
| 4 | 2-5 to 2-8 | The Silent Village, Mags's Strike |
| 5 | 2-B, 3-1, 3-2 | Flare Burst |
| 6 | 3-3 to 3-6 + the choice | Varro's Log |
| 7 | 3-7 to 3-B, ending | New Game+ |
Mid-core players will finish faster; this pacing is for casual mobile players.

---

## 7. Monetization and ads

> Shared rules, SDKs and consent: [Publishing Bible §3–5](00_Publishing_Bible.md).

### 7.1 Mobile (Android / iOS): free
**Rewarded ads (optional, always shown with their reward first):**
| Placement | Reward | Cap |
|---|---|---|
| Results: "Double Parts" | ×2 mission Parts | Once per result screen |
| Continue | Clears the seize meter, scatters patrols 20 m (as the `Scramble()` idea), +30 s | Once per mission; **disables ★★★** for that attempt |
| Call Pell | Full refuel | Once per mission (can also be bought for 40 Parts with no ad) |
| Lantern Crate extra | A second daily crate | Once per day |
| Amos's Tip | Hint video after 3 failures | Free (no ad); listed here so no one adds an ad to it |

**Interstitials:**
- Never before mission 1-5 has been completed, never in the first session, never right after a first failure, never in story panels.
- Only on the **results → map** transition, **at least 180 s** after the last ad of any kind, **and** at most once every 2 completed missions.
- Rush: only when returning to the menu, with the same 180 s gap.
- A rewarded ad watched resets the interstitial timer.

**IAP** (Unity IAP; SKUs as in the Publishing Bible):
| SKU | Price | Contents |
|---|---|---|
| `remove_ads` | $2.99 | No interstitials (rewarded ads stay optional) |
| `supporter_pack` | $4.99 | Remove Ads + Golden Lantern skin + 500 Coins + supporter badge |
| `skin_pack_harbour` | $1.99 | Night Owl, Newsprint Hull, Parade Float |
| `coins_small` / `_medium` / `_large` | $0.99 / $2.99 / $6.99 | 300 / 1,000 / 2,600 Coins |
- **Never sold:** Parts, upgrades, votes, story content, endings, difficulty.

### 7.2 Web: free demo
- **Content:** Prologue, all of District 1 (1-1 to 1-B), Rush mode, Daily Run. Save data stays in the browser.
- **Ads:** through the portal SDK (one build per portal):
  - `commercialBreak` / `midgameAd` on results → map, every 2 missions, at least 180 s apart
  - `rewardedBreak` / `rewardedAd` for Double Parts, Continue and Call Pell (same caps as mobile)
  - Call `gameplayStart/Stop` when entering or leaving missions and pause menus
- **Call to action:** after 1-B, an "Act 2 continues on Steam / Google Play" card, **only on portals that allow outbound links** (verify per portal). On itch.io: a link to the PC download page.
- No IAP on the web.

### 7.3 PC: premium
- **Steam:** $6.99 (−15% at launch); all content; no ads and no shop (the Coins shop only sells cosmetics for earned Coins).
- **Steam demo:** the same content as the web demo; saves carry over to the full game.
- **itch.io:** pay-what-you-want with a $5.99 minimum; DRM-free build; free web demo on the same page.
- **Steam extras:** 30 achievements (one per boss, each ending, every upgrade maxed, all ★★★, NG+), Steam Cloud save, Steam Deck Verified target.

### 7.4 Live operations
| Cadence | Content |
|---|---|
| Daily | Daily Run seed, Lantern Crate |
| Weekly | "Weekly Broadcast" Rush challenge with a fixed modifier (fog, double patrols, oil slicks) and a flag reward |
| Monthly | One cosmetic drop (2 skins) |
| Seasonal | *Lantern Festival* (winter): coloured lanterns, a festival skin, festive music layer |

---

## 8. Visual direction
The [Art Bible](00_Art_Bible.md) applies in full. Specific to this concept:
- **District map:** a **3D tabletop nautical chart** in the Lighthouse. Mission nodes are small paper flags; completed missions show a lit lantern; side missions use a red string-and-pin.
- **Lighthouse hub:** a cosy blue-hour 3D diorama (workshop bench, radio parts, Amos at the radio desk). The camera moves between stations: Map, Workshop, Wardrobe (skins) and Radio (Daily/Rush).
- **Visible upgrades:** each upgrade level adds a mesh part to the boat (Art Bible §6).
- **Mission-end shot:** the camera pulls up over every lit lantern, then the stamp and stars. This is the share-screenshot moment.
- **Boss presentation:** a letterboxed intro (2 s), Varro's portrait with one line, and a siren music stinger.
- **Rush mode look:** always dusk (warm and cool contrast), with the score stamped on the screen.

---

## 9. Audio
- **Music:** adaptive stems per district (Art Bible §12): *explore* → *suspicious* (adds strings) → *chase* (adds brass and drums) → *extraction* (tempo up). Crossfade 1.5 s.
- **Your broadcast:** the voice line from the current message plays through an old-radio filter when a house starts listening (one at a time, 6 s cooldown, so it doesn't repeat endlessly).
- **Voice lines to (re)record:**
  - Amos: 27 briefings + 30 tutorial and tip lines
  - Calder: 4 messages × 3 variants
  - Varro: 10 boss and alert lines
  - Hale: 3 radio addresses
  - Houses: 10 reaction lines
  - Use the ElevenLabs workflow under a plan that allows commercial use (Publishing Bible §6).
- **SFX list:** engine (idle / cruise / boost), hull creak, wake, antenna retune zip, listen hum, lantern ignite, cheer, shutter slam, searchlight hum, siren, seize-meter heartbeat, gadget sounds (buoy splash, jammer zap, flare whoosh), UI typewriter, stamp thud, coin and gear clinks.

---

## 10. UI / UX

### 10.1 Screen flow
```
Splash/Consent ─► Title (Lighthouse) ─┬─► District Map ─► Briefing ─► Mission HUD ─┬─► Results ─► (Workshop) ─► Map
                                      │                                 │           └─► Seized/Polls closed ─► Retry/Map
                                      │                                 └─► Pause ─► Settings / Restart / Map
                                      ├─► Workshop (upgrades, gadget slots)
                                      ├─► Wardrobe (skins, flags, lanterns) ─► Shop (mobile only)
                                      ├─► Radio Desk ─► Rush / Daily Run / Leaderboard
                                      ├─► Archive (story panels, letters, endings, credits)
                                      └─► Settings (graphics, audio, controls, language, accessibility, privacy)
```

### 10.2 Screens
| Screen | Key elements |
|---|---|
| Splash / consent | Studio logo → (EEA/UK) CMP consent → (iOS) ATT explainer → title |
| Title | Live diorama, "Continue" (large), "Rush", settings gear; Quit only on PC |
| District map | 3D chart, mission flags with stars, side-mission pins, district vote progress bar |
| Briefing | Telegram typing out Amos's line; target, timer, patrol icons; Start button |
| HUD | Art Bible §10 layout: timer, votes bar, fuel, combo, message wheel, gadgets, joystick (touch only) |
| Results | Stamp, votes, Support score, stars, Parts and Coins counting up, "Double Parts (ad)", Next / Replay / Map |
| Workshop | Boat on a turntable; 5 upgrade cards with level pips, costs and before/after stats; 2 gadget slots |
| Wardrobe / shop | Skins grid (owned / price / locked + how to unlock); Coins shop on mobile; Restore Purchases (iOS) |
| Radio desk | Rush high score, Daily Run timer and leaderboard, Weekly Broadcast |
| Archive | Comic panels, letters, endings found (x/4), credits |
| Settings | Quality tier, frame-rate cap, volumes, vibration, controls / rebinding, joystick options, language, subtitles, text size, colour-blind mode, reduce motion, difficulty, privacy options, Restore Purchases, credits |

### 10.3 First-time experience (FTUE)
1. Prologue panels (skippable after 3 s) → straight into **1-1** with no menu in between.
2. 1-1: a ghost finger shows how to drag; Amos says *"Drag to steer. Gently, she's older than me."* Houses are pre-set to 90% chance, so the first three sways succeed.
3. 1-2: the chance number is highlighted; one house is forced to refuse, followed by *"Red means not ready. Move on."*
4. 1-3: a patrol drifts past along a fixed lane; its cone is highlighted; a ? appears when you are briefly seen; *"Stay out of the light."*
5. After 1-3: the hub opens; the Workshop is highlighted with **free Parts for the first upgrade**; Rush is unlocked.
6. 1-4: fuel deliberately runs low and Call Pell is free; the Decoy Buoy tutorial follows.
7. 1-5: message wheel tutorial with auto-tune shown and explained.
- **Target:** 85%+ of players finish 1-3; first interstitial is never before 1-5.

---

## 11. Technical design

### 11.1 Architecture
```
Boot (services, save, consent, quality tier)
 └─ GameRoot (persistent): SaveSystem · PlatformServices · AudioDirector · InputRouter · Localization
     ├─ Hub scene (Lighthouse): HubController, MapView, Workshop, Wardrobe
     └─ District scene (Level 1/2/3) + MissionController (loads MissionData)
         ├─ BoatController · Broadcaster · MessageWheel · GadgetSystem
         ├─ HouseManager ×N (VoterType, ListenMeter, state visuals)
         ├─ PatrolAI ×N (alert state machine, VisionCone, SeizeMeter)
         ├─ PickupSpawner · ExtractionPoint · RivalBroadcaster (D2/D3)
         └─ HUDController · ResultsController
```

### 11.2 Existing scripts
| Script | Action |
|---|---|
| `BoatController.cs` | **Change:** Input System `Move`, reverse bug fix, stats from `UpgradeData`, drift-on-empty, Call Pell; remove the `Speeches`/`canPlaySpeech` code |
| `HouseManager.cs` | **Change:** remove the static `VoteCount`; add `VoterType`, listen meter, chance formula, 4 visual states, events (`OnSwayed`, `OnRefused`) |
| `EnemyMover.cs` | **Replace with `PatrolAI.cs`:** NavMeshAgent kept; alert state machine, vision cone using raycasts, seize meter, no self-destroy; `Scramble()` reused for the Jammer and Continue |
| `GameManager.cs` | **Split** into `MissionController` (rules, timer, extraction, win/lose; no static state) and `HUDController` |
| `PickupSpwanner.cs` | **Rename** to `PickupSpawner.cs` (the class name is already this); rates from `MissionData`; add a Parts pickup |
| `CameraFollow.cs` | **Replace** with a Cinemachine camera (look-ahead, dynamic zoom) |
| `MainMenu.cs` | **Replace** with `HubController`; hide Quit except on PC |
| `ClampUIWithinSafeArea.cs` | **Change:** update only when the screen size or safe area changes |
| `HuggingFaceTextToSpeech.cs` | **Delete** |

### 11.3 New scripts and data
- **ScriptableObjects:** `MissionData`, `DistrictData`, `UpgradeData` (cost/effect table), `GadgetData`, `VoterTypeData`, `CosmeticData`, `StoryPanelData`, `RushConfig`.
- **Systems:** `SaveSystem`, `PlatformServices` (+ `AdsLevelPlay`, `AdsPoki`, `AdsCrazy`, `IapUnity`, `SteamServices`, `NullServices`), `Economy`, `MessageWheel`, `GadgetSystem`, `RushGenerator` (seeded), `DailySeed`, `StoryPanelPlayer`, `Localization` string tables, `QualityTierDetector`, `AnalyticsService`.

### 11.4 Save data (JSON, versioned)
```json
{
  "v": 1,
  "missions": { "1-1": { "stars": 3, "bestVotes": 5, "bestSupport": 4200 } },
  "campaignVotes": 0,
  "storyFlags": { "choice": "truth", "varrosLog": false, "tobiasRescued": false, "endingsSeen": [] },
  "parts": 0, "coins": 0,
  "upgrades": { "engine": 0, "fuel": 0, "transmitter": 0, "signal": 0, "quiet": 0 },
  "gadgets": { "unlocked": ["decoy"], "equipped": ["decoy", null] },
  "cosmetics": { "owned": [], "equipped": { "hull": "default", "flag": "lantern" } },
  "rush": { "best": 0, "dailyDate": "", "dailyBest": 0 },
  "settings": { "quality": "auto", "difficulty": "standard", "autoTune": true, "lang": "en" },
  "iap": { "removeAds": false, "supporter": false },
  "ngPlus": 0
}
```
- Saved after every mission result, purchase and settings change.
- On PC, mirrored to Steam Cloud.
- Old saves are upgraded step by step through each version (`v`).

### 11.5 Performance budgets
| | Mobile (Medium) | Web | PC |
|---|---|---|---|
| Draw calls (SRP batches) | ≤ 150 | ≤ 120 | ≤ 400 |
| Triangles on screen | ≤ 150k | ≤ 150k | ≤ 500k |
| Texture memory | ≤ 150 MB | ≤ 120 MB | ≤ 600 MB |
| Download size | ≤ 150 MB (.aab) | First load ≤ 20–40 MB | ≤ 500 MB |
| Frame time | 16.6 ms (60 fps) / 33 ms (Low) | 16.6 ms | 16.6 ms |

### 11.6 Platform notes
- **WebGL:** District 2 and 3 as Addressables groups downloaded after District 1 starts; audio begins only after the first input; tab blur pauses the game.
- **Android:** landscape only; `Application.focusChanged` pauses; back button opens Pause or goes back a screen.
- **iOS:** ATT, Restore Purchases, privacy manifests.
- **PC:** resolution, windowed/fullscreen, V-sync, frame cap, Steam overlay pauses the game.

---

## 12. Analytics
Shared events: [Publishing Bible §7](00_Publishing_Bible.md). Added for this concept:
| Event | Parameters |
|---|---|
| `message_switch` | mission_id, from, to, auto (bool) |
| `gadget_used` | gadget_id, mission_id, patrol_state_at_use |
| `extraction` | mission_id, success, time_to_extract |
| `seized` | mission_id, patrol_id, time_in_mission, had_gadget_ready |
| `call_pell` | mission_id, method (ad / parts / free) |
| `continue_used` | mission_id, method |
| `difficulty_changed` | from, to, mission_id |
| `rush_end` | score, duration, cause, daily (bool) |
| `ending_reached` | ending_id, campaign_votes_pct, choice |

**Funnel dashboards:** 1-1 → 1-3 → 1-5 → 1-B → 2-B → 3-B; percentage of missions failed per mission (anything over 40% gets reviewed); ad opt-in rate per placement.

---

## 13. Production plan
Solo developer (code and design) + an optional freelance 3D/UI artist. About **12–14 weeks**, with the art overhaul running alongside the code.

| Milestone | Weeks | Code | Art | Done when |
|---|---|---|---|---|
| **M0 Stabilise** | 1 | Bug fixes, delete TTS, Input System, remove static state | Asset/licence audit, remove clipart | The jam build plays cleanly on all 3 targets |
| **M1 Core feel** | 2 | Boat, Broadcaster, chance formula, MessageWheel, PatrolAI states, seize meter, extraction, results | **Style test scene** (Art Bible §13.1) | 1-1 to 1-5 playable with touch, keyboard and gamepad; look approved on a phone and in a browser |
| **M2 Meta** | 2 | Hub, map, Workshop, gadgets, Economy, SaveSystem | Palette conversion, hero boat + upgrade parts, Lighthouse | Full District 1 playable with upgrades and saves |
| **M3 Content** | 3 | `MissionData` for all 27 + side missions, bosses, rival broadcasters, story panels, endings | Districts 2–3 dressing, houses × 3 states, cutter/boss, comic panels | Campaign completable start to finish |
| **M4 Platforms** | 2 | PlatformServices (LevelPlay, IAP, Poki/Crazy, Steamworks), consent, Rush + Daily, analytics, localization tables | UI pass (all screens), icons | Builds: WebGL < 40 MB, .aab, Steam depot; ads/IAP in test mode |
| **M5 Polish + launch** | 2–3 | Balancing from playtests, performance pass, accessibility, bug fixing | Key art, store assets, trailer | Web soft launch live; Play closed test (12 testers × 14 days) started; Steam "Coming Soon" page live |

**Cost:** about $125 minimum in store fees (Publishing Bible §13), plus AI tool plans, plus optional freelance art (around $500–2,000 if hired).

---

## 14. Risks and mitigations
| Risk | Effect | Mitigation |
|---|---|---|
| Scope creep from the RPG side | Late launch | Fixed list of 27 missions; side missions and NG+ can be cut (ship them in an update) |
| 50/50 luck feels unfair | Players quit | Chance shown on houses, messages and upgrades raise it, a refusal never ends a mission, the target is set below the expected average |
| Touch steering feels poor | Mobile ratings | Floating joystick, minimum turn rate when stopped, auto-tune, tuning in M1 with real phones |
| WebGL build too large or slow | Portals reject it | Addressables, palette textures, audio streaming, Low tier, size checked at every milestone |
| Ad networks flag "political" content | Poor ad fill or policy problems | Clearly fictional metadata; block sensitive ad categories; no real-world references |
| Asset / AI licence problems | Store takedown | M0 audit, replace unknown assets, keep receipts, Steam AI disclosure |
| Play closed-test requirement delays the launch | Missed date | Start recruiting testers in M3; the web launch doesn't depend on it |
| Solo burnout | Stalled project | Web demo milestone as an early win; cut list ready |

---

## 15. Release and marketing

### 15.1 Store copy
- **Title:** Signal State: Vote Wars
- **Short description (≤ 80 characters):** `Sail a pirate radio boat, dodge patrols and win the islands' first free vote.`
- **Long description:** use [Story.md §8](../Story.md), plus a features list:
  - 27 missions across 3 districts, plus side missions and boss chases
  - Choose the right message for fishermen, workers, veterans and young families
  - Upgrade your boat: engine, fuel tank, transmitter, signal strength, quiet hull
  - Decoy buoys, jammers and flares to escape the Coast Guard
  - A story with a choice: truth or a winning lie, and 4 endings
  - Endless Rush mode and Daily Runs
  - Mobile listing adds: "Plays offline · Short missions · No energy timers"
  - Steam listing adds: "Full gamepad support · Steam Deck-friendly · No ads"

### 15.2 Screenshot list (in this order)
1. The lantern-lit map at the end of a mission (the hero shot), with the caption "Light up the islands"
2. A searchlight near-miss: "Stay out of the light"
3. Message wheel with voter icons: "Say the right thing to the right people"
4. Workshop with the upgraded boat: "Upgrade your pirate radio"
5. Varro boss chase at night: "Outrun the Coast Guard"
6. A comic story panel: "A story with a choice"
7. Rush leaderboard: "Daily Runs"
8. (PC) Gamepad prompts and graphics options

### 15.3 Trailer (45 s)
| Time | Shot |
|---|---|
| 0–3 s | Black screen, radio static, Hale's voice: *"There are no other voices."* |
| 3–8 s | The Lantern pushes out of the lighthouse cave as the antenna pulses |
| 8–18 s | Montage: houses lighting up, combo counter, leaflet bursts |
| 18–26 s | Searchlights sweep, ! icons appear, the chase music hits; Decoy Buoy, Jammer |
| 26–34 s | Story panels: Calder's choice ("It isn't true, but it will win.") |
| 34–40 s | Camera pulls up over the whole map glowing with lanterns |
| 40–45 s | Logo + platforms + "Wishlist / Play free" |

### 15.4 Launch schedule
| Week (after M5) | Web | Android | PC |
|---|---|---|---|
| −8 | — | — | Steam "Coming Soon" page + trailer |
| −4 | itch.io demo | Closed test starts (12+ testers) | — |
| 0 | Portal launch (Poki or CrazyGames) | — | Demo on Steam |
| +2 | Update from analytics | Open test | Steam Next Fest (if the date fits) |
| +4 | — | **Production rollout** 10% → 100% | — |
| +6 to +10 | Lantern Festival event | Event | **Steam launch** (−15%) |
| Later | — | **iOS** launch | Console research (optional) |

---

## 16. Launch checklist (concept-specific)
Everything in [Publishing Bible §12](00_Publishing_Bible.md), plus:
- [ ] All 27 `MissionData` assets validated (target reachable with base upgrades on Standard difficulty, checked by an automated bot playthrough or manual QA)
- [ ] Ending conditions tested for all 4 outcomes, plus the "without Varro epilogue" variant
- [ ] Truth or Lie choice saved and respected after reload
- [ ] Interstitial rules checked with a debug overlay (timer and counters visible in development builds)
- [ ] Continue removes ★★★ for that attempt; Double Parts limited to once per result screen
- [ ] Web demo stops cleanly after 1-B; no Act 2 content in the web build (size and spoilers)
- [ ] Steam demo save carries over to the full game
- [ ] Daily Run seed identical across platforms on the same date (UTC)
- [ ] Auto-tune assist on by default on mobile and off on PC (players can change it)
- [ ] Credits list every asset author, font and AI tool, as the licences require
