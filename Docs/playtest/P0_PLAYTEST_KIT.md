# Playtest kit: the loop in Fisher's Reach (Days 1 to 14)

Version 2.0 · 2026-12-21 (written for the old P0 gate; file name kept so links still work)

> **This kit describes the current build.** It will be reused for the **R1 gate** (the user plays Days 1–7 by hand) and, with the [slice kit](P1_PLAYTEST_KIT.md), for the **R3 gate** ([PRODUCTION_ROADMAP.md](../PRODUCTION_ROADMAP.md), GDD §21). R1 changes the controls and screens; update this page when it does.
> **The old P0 gate was never run.** It asked for 5+ outside playtesters. P0 was closed on a script-driven run. Hands-on play by the user is now the R1 gate; outside players are added at R3 (GDD §24).
> No player build is needed: play in the Unity Editor (or share your screen and have the tester say what to press).

## 1. Setup (5 minutes, before each session)
1. Open the project in Unity 6000.3.5f2.
2. Open `Assets/_Game/Scenes/Boot.unity`.
3. Game view: set the size to **1920×1080** (or Free Aspect, full screen with Shift+Space).
4. Press **Play**. Click once inside the Game view so it gets the keyboard. Choose **New tape** for a fresh campaign. The game autosaves each dawn to `%USERPROFILE%\AppData\LocalLow\Shivance Games\Signal State\autosave.lantern`. (Known bug until R0 is done: a new tape overwrites the only save without asking.)
5. Start a timer. Take notes. With an outside tester, don't explain anything unless they are stuck for more than 2 minutes.

## 2. Controls card (the current build)
The last column shows where the build differs from **GDD §16**. R1 brings the build in line; until then, use the keys in the first two columns.
| Action | Keyboard | Gamepad | Against GDD §16 |
|---|---|---|---|
| Drive ahead (hold) / brake, then reverse (hold) | W / S | Right / left trigger | Same |
| Speed notch: Slow, Cruise, Full | R / F | Right / left bumper | Same |
| Steer | A / D | Left stick | Same |
| Sail up / down | Space | West button (X / ☐) | Same |
| Radio desk; press again to go on air | B | North button (Y / △) | Same |
| Repeat the last broadcast | Q | D-pad up | Same |
| Talk to the people in a flag house (prompt appears when close) | E | South button (A / ✕) | Same |
| Opinion lens (houses coloured by Support / Fear / Registration) | Tab or M | Select / View | **Differs.** GDD: L, or click the right stick; M opens the map |
| End the day (go to the War Room) | N | Start | **Not in the GDD.** There is no "end day" key: the day ends by sailing to a safehouse under curfew, or by Lie Low or Travel on the map (GDD §3.2). Start is Pause |
| Debug overlay | F1 | Right stick press | Development only; the right stick click is the lens in the GDD |
| Back / close the desk | Esc | East button (B / ○) | Esc is also Pause |

Not in the build yet (GDD §16): house inspection by hovering, the map and journal screen, gadget 3, walking and photographing on foot.

**What an outside tester is told (only this):** "You are Wren, a pirate radio voice. Win people over in Fisher's Reach before Day 14. Grey houses don't trust you yet; colour comes back when they do. Patrol boats will arrest you if they catch you."

## 3. Session script
One in-game day takes roughly a quarter of an hour of real time (the clock: GDD §3.2), so a short session covers the first two or three days. Reaching the first Sunday newspaper takes more than one session. The whole of Act I is about 3–4 hours (GDD §22).

**First session (30–45 minutes)**
| Time | What should happen | Watch for |
|---|---|---|
| 0–5 min | Sails out from the boathouse; finds the wind and the sail | Does hold-to-drive feel natural? Do they find the speed notches and the sail? |
| 5–10 min | First live broadcast at a seat; houses glow, then change colour with floating numbers | Do they keep sailing while on air? Do they use the range ring and the repeat key? Does airing break the flow? |
| 10–15 min | Talks to an influencer (flag house on a shore); first War Room night | Do they find the flag houses? Do War Room orders make sense? |
| 15–30 min | Heat rises; DF boats or cutters chase; maybe a seizure and custody | Do they see Heat as a risk? Do they feel the lost days? |
| 30–45 min | A second and third day | Do they change what they do after seeing the night's results? |

**Later sessions (for the R1 gate: Days 1–7 in three sessions)**
| What should happen | Watch for |
|---|---|
| The first Sunday newspaper (Day 7) | Do they react to the projected seats? |
| A moment when the player is behind | Were they tempted to lie? Did they? |
| The end of Day 7 | Do they want to play Day 8? |

The **Fact Desk does not appear in these days.** It opens on the night of Day 14 (GDD §6.4, §18.2). Before then a lie is never checked, and that is intended.

If they reach the **Day 14 summary**, note the seats leaning Lantern and their reaction.

## 4. Questions (straight after)
**The four gate questions (GDD §24). Ask them at every gate, in these words, and write down the answers.**
1. **Could you explain why you won or lost that seat?** (Pass = they name a cause the game shows: a broadcast, word of mouth, rations, a regime move, fear.)
2. **Was the lie tempting?**
3. **Did the gambit feel fair?** (In these days: the Friendly Questioning, if it happened.)
4. **Did Count Night move you?** (Not in the build until R2. Write "not yet in the build" until then.)

**Extra questions for this kit**
5. Was it fun? 1–10, and what was the best moment?
6. What confused you?
7. Did you want to play another day? (yes / no / maybe)
8. Was getting caught fair? (yes / no, why)
9. One thing you'd change.

## 5. Results table (fill in)
| # | Player (the user, or a first name or ID) | Date | Fun 1–10 | Explained a seat? | Tempted to lie? | Reached Day | Captures | Notes |
|---|---|---|---|---|---|---|---|---|
| 1 | | | | | | | | |
| 2 | | | | | | | | |
| 3 | | | | | | | | |
| 4 | | | | | | | | |
| 5 | | | | | | | | |

**The R1 gate passes when** the user has played Days 1–7 by hand and (a) can say why a seat moved, (b) was tempted to lie at least once, (c) wants to play Day 8; and the balance bot meets its targets (GDD §14.4). Details: [PRODUCTION_ROADMAP.md](../PRODUCTION_ROADMAP.md), R1.

## 6. Privacy
Record only a first name or an ID. No audio or video recording unless the tester agrees in writing first. The game itself sends nothing (GDD §24).
