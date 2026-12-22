# Playtest kit: the vertical slice (Prologue + Act I)

Version 2.0 · 2026-12-21 (written for the old P1 gate; file name kept so links still work)

> **This kit describes the current build.** It will be reused for the **R3 gate**, where the slice is signed off by the user and played by as many outside players as can be found (target: GDD §21), and parts of it for the **R1 gate** ([PRODUCTION_ROADMAP.md](../PRODUCTION_ROADMAP.md)). Update it when R1 and R3 change the controls and screens.
> **The old P1 gate was never run.** It asked for an outside playtest score; P1 was closed on a script-driven run.
> The setup, controls card and note-taking rules are the same as the [loop kit](P0_PLAYTEST_KIT.md); this page lists what is different.

## 1. Setup
1. Open `Assets/_Game/Scenes/Boot.unity`, press Play, click the Game view, choose **New tape**.
2. Only if the scenes are missing or broken: run **Tools > Signal State > P1 > Build Vertical Slice Scenes**. **Warning:** until the R0 work on the scene builders is done, this rebuilds every scene from empty and wipes hand edits.
3. A full run of the slice (the Prologue and all of Act I, ending on Day 14) is about **3–4 hours** (GDD §22). Plan it as several sessions; the game autosaves each dawn. A short session can stop at the title card, which appears after the first broadcast, about **25 minutes** in (GDD §17.1).

## 2. Extra controls (the current build)
| Action | Keyboard | Gamepad | Against GDD §16 |
|---|---|---|---|
| Next line / pick the highlighted answer | E, Enter or Space | South button (A / ✕) | Same (Interact, talk) |
| Move between answers | W / S or arrows | D-pad / left stick | Not defined in the GDD |
| Pick answer 1–4 | 1–4 | none | Not defined in the GDD |
| Gadget 1 / Gadget 2 (Decoy Buoy, Jammer) | 1 / 2 | D-pad left / right | Same. Gadget 3 (key 3, D-pad down) is not in the build |
| Tea with honey (+Voice) | H | D-pad down | **Not in the GDD's table**, and D-pad down is gadget 3 there. To be settled in R1 |
| Pause and settings (subtitles, text size, colour-blind palette, outlines, volumes, keys) | Esc | none yet | GDD: Start / Options |

## 3. Script (watch for these moments)
1. **Cold open and Prologue (Day 0):** do they follow the archive frame and the arrest on the pier? Do they find the bay "past the second buoy"?
2. **First broadcast and title card:** do they understand the radio desk without help? Do they notice the kitchen window lighting up?
3. **Days 1–8:** talking to Rosa / Ibbot / Doran / Finch; Pell's fuel dump in the reeds; the first Sunday newspaper (Day 7) with its polls. **The Fact Desk is not in these days:** it opens on the night of Day 14 (GDD §6.4). A lie aired now is not checked yet. Watch whether the player tries one.
4. **Tea Duel (the Friendly Questioning, a fixed scene on Days 5–9; GDD §10.5):** do they feel the pressure of the cooling tea? Do they understand the answer types?
5. **Lena joins (about Day 10)** and the **fog chase (Day 11):** can they lose Varro and reach the cave?
6. **Refit I (the night of Day 12):** do they find Amos's workshop in the War Room and buy a module? Do they notice the Jammer? Do they put Pell or Lena at a station?
7. **Act I ending (Day 14):** Marr opens the Fact Desk. Does the player understand that the claims they aired in Act I are now in its file?

## 4. Questions after the session
**The four gate questions (GDD §24). Ask them at every gate, in these words, and write down the answers.**
1. **Could you explain why you won or lost that seat?**
2. **Was the lie tempting?**
3. **Did the gambit feel fair?** (In the slice: the Friendly Questioning.)
4. **Did Count Night move you?** (Not in the slice. Write "not in this build".)

**Extra questions for the slice**
5. "I want to keep playing": 1–10.
6. Which moment was best? Which was confusing or slow?
7. Did the story choices feel like they mattered? Was any line out of character?
8. Any problems reading text, colours or outlines? (Note their settings.)

## 5. Known gaps to tell testers (state on 2026-12-21)
- **Art** is a first pass: procedural buildings, islands and boats. There are no character models, and all talking happens from the boat. Towns on foot come in R2 and R3.
- **Voice and music are in,** and they are AI-made (they ship: GDD §22). Scripted story lines are voiced; narration and text built at run time are not (GDD §2). Wren's hoarse and shaken takes are not made yet.
- **Comic panels** may show their ids instead of images.
- **Not in the build yet:** house inspection, the map and morning list, curfew sailing, Lie Low and Travel (all R1).
- Known bugs are listed in the design audit, section 3.4, and are fixed in R0.
