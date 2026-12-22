# Scope decision, production schedule and marketing calendar

Version 2.0 · 2026-12-21 (replaces version 1.0 of 2026-12-19) · Phases R0–R7 ([PRODUCTION_ROADMAP.md](PRODUCTION_ROADMAP.md), GDD §21)

> **What changed in 2.0.** The old phase "P2 Announce" no longer exists. The plan is now R0–R7 (GDD §21). The fixed launch date and every dated beat have been **removed**: the launch date is **set at the R3 gate**, and the marketing beats are counted back from it (GDD §22).
> **Marketing is paused until the R3 gate** (user, 2026-12-19: "build the game first, then do the marketing"; GDD §22). The store page, media and trailer wait until then.
> The file keeps its old name so existing links still work.

## 1. Scope decision
**Decision (user, 2026-12-19):** keep the **whole GDD scope**. The game is built by AI agents under the user's direction.

What that covers (the GDD is the source of every number):
- All four districts and Acts I–IV, Election Day, Count Night and every headline ending (GDD §13).
- All companions, duels, gambits, side quests, influencers, boat modules, gadgets and cosmetics (GDD §7, §10, §11).
- Towns on foot (GDD §8), Microphone Mode (GDD §6.8), the fourth-wall touches (GDD §17.3), the ARG (GDD §22).
- AI-designed voices for every scripted line; narration and text built at run time are not voiced (GDD §2, AUDIO_DIRECTION §12).

**The cut list** stays in GDD §21 as an emergency brake. It is opened at one planned point: the **R2 scope review**, when one town on foot and one modelled character have been built and their cost is known (GDD §21, §23). It is used only if a part costs far more than it is worth; the user then picks cuts from the top of the list. The "never cut" list is never cut.

**What AI building changes.** Code, scenes, writing drafts, voice and music are produced by agents. The slow parts are the ones that need a person: playing each gate build, listening, reading, and the user's sign-offs. The schedule is therefore counted in the user's hours at each gate, not in team months.

## 2. Production schedule
There are **no calendar dates** in this plan yet. Each phase ends when its gate passes, and every gate is a play session by the user (GDD §21). The sizes below are the design audit's **estimates** ([DESIGN_AUDIT_AND_REPLAN.md](reports/DESIGN_AUDIT_AND_REPLAN.md), Part 6).

| Phase | Content (details: PRODUCTION_ROADMAP) | Agent work (estimate) | The user's time at the gate (estimate) |
|---|---|---|---|
| **F, P0, P1** | Foundation, grey-box simulation, first pass at Prologue + Act I | done | Closed on script-driven runs; their open gates move into R0, R1 and R3 |
| **R0** Truth pass | Documents agree with GDD v2.0; known bugs fixed; scene tools non-destructive; jam content removed | about 1 week | 1–2 hours of decisions |
| **R1** Prove the loop | Rebalance to GDD §14.4; readability; the day phase. Grey-box only | 2–3 weeks | three sessions of about 45 minutes |
| **R2** The whole campaign as a skeleton | Every system in grey-box, Day 0 to an ending; three more districts as blockouts; the cost test | 6–8 weeks | one full run, about 6–8 hours |
| **R3** Vertical slice | Prologue + Act I at final quality: the demo | 6–8 weeks | about 6 hours, plus outside players |
| **R4** Acts II–IV | One milestone per district, content only | three milestones of about 6–8 weeks each | one play of each act |
| **R5** Election Day, Count Night, endings, replay | **ALPHA:** feature lock; languages decided | about 6 weeks | not estimated |
| **R6** Alpha → Beta → release candidate | Polish, translation, accessibility, performance, QA | depends on translation and outside testing | one full play, plus sign-offs |
| **R7** Launch and support | Release on the Epic Games Store; fixes; the first free update | about 1 month, then support | launch-day decisions |

- **Estimate for R0–R5:** about 9–11 months of work, if the user's gates are met as they come up (audit 6.4).
- **Launch date: set at the R3 gate**, from the measured length of R0–R3. No date is published before then (GDD §21).
- Each gate ends with a git tag and a schedule review. After R3 the review compares the real milestone lengths with the launch date and moves the date if needed.

## 3. Marketing calendar (GDD §22, adapted to the Epic Games Store)
**Paused until the R3 gate.** Nothing in this section is worked on before then.

Launch date = **set at the R3 gate**. The beats are counted back from it. The offsets are in GDD §22 and are not repeated here.
| Order | Beat (timing: GDD §22) | Needs |
|---|---|---|
| 1 | **Store page live** on Epic with "Coming Soon"; wishlists open; first trailer from in-game slice footage. Done at the R3 gate | The signed-off R3 slice; the user's Epic Developer Portal account; the [store kit](store/EPIC_STORE_KIT.md) |
| 2 | Teaser | In-game shots only |
| 3 | ARG: in-world "Lantern Radio" weekly broadcasts on a web page | On the cut list (GDD §21) |
| 4 | **Reveal trailer**; store page refreshed with footage from the later acts | R4 footage |
| 5 | Festival submissions (each event's own rules and dates; pick showcases that fit a narrative, non-violent game) | The demo build |
| 6 | **Free demo** as an Epic demo offer: the Prologue and all of Act I, ending on Day 14 (length: GDD §22) | The R3 build, kept in step with later fixes |
| 7 | Press and creator preview builds; embargo date set | An R6 build |
| 8 | Launch trailer; store date set to "Specific" (needs the release build and a second review) | The release candidate |

- Epic has no "Next Fest"; the demo is a free **demo offer** on the store page. There is no Steam page.
- **Never reveal** in marketing: Marr = LANTERN-1, Hale's lost voice, the archivist's identity (GDD §22).
- **Open point for the R3 gate:** the first beats in GDD §22 sit well over a year before launch, while the build estimate for R4–R5 is shorter than that. When the date is set, the user either places launch late enough for all the beats, or shortens the early beats in GDD §22.

## 4. Status of the old P2 gate
The P2 phase was removed, so this gate is closed without passing. What became of each item:
- [x] Scope fixed (§1: full scope; the cut list is the emergency brake, opened at the R2 scope review).
- [ ] Store page live, wishlists collected: **moved to the R3 gate.** The kit is ready ([store/EPIC_STORE_KIT.md](store/EPIC_STORE_KIT.md)); it needs the user's Epic Developer Portal account, then upload and review.
- [ ] Final production schedule with dates: **replaced.** Dates are set at the R3 gate (§2).
