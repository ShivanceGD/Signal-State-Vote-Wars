# Balance bot report

> **Note added 2026-12-21 (historical record; the numbers below are unchanged).** This report records the balance at P0, under the old rules. It is the evidence behind the design audit ([DESIGN_AUDIT_AND_REPLAN.md](DESIGN_AUDIT_AND_REPLAN.md), Part 5): one strategy always wins, lying always loses, Awareness sits at its cap, and the capital does not decide the election.
> - **Balance targets now live in GDD §14.4.** This report was not measured against them.
> - **The rules have been redesigned** in GDD v2.0: the Fact Desk (GDD §6.4) and Awareness (GDD §10.1), among others (GDD §25). The numbers below do not describe the redesigned game.
> - **The numbers must be re-run in R1** ([PRODUCTION_ROADMAP.md](../PRODUCTION_ROADMAP.md)), after the new rules are in code, with the extra measures the R1 gate needs. Running the bot overwrites this file, so keep this note or the P0 figures elsewhere if they are still wanted.

> **Generated** by Tools > Signal State > Run Balance Bot (`BalanceBot`). The bot abstracts the real-time day (reach, capture risk, evidence found on foot: see `BotOptions`), so this tests system balance, not player skill. Win = 11+ of 21 seats (GDD §4.1).

## Campaign, typical gambit losses

Difficulty **Campaign** · days lost to gambits **9** · runs per strategy **20**

| Strategy | Win rate | Seats: mean (min–max) | Reach / Foundry / Marsh / Capital (mean) | National share | Captures | Lies exposed | Final Integrity | Final Awareness |
|---|---|---|---|---|---|---|---|---|
| **Passive** | 0% | 0.0 (0–0) | 0.0 / 0.0 / 0.0 / 0.0 | 0% | 0.0 | 0.0 | 70 | 0 |
| **Honest broadcaster** | 30% | 9.1 (7–11) | 0.0 / 2.3 / 3.0 / 3.9 | 46% | 0.0 | 0.0 | 70 | 98 |
| **Fabricator** | 0% | 0.0 (0–0) | 0.0 / 0.0 / 0.0 / 0.0 | 0% | 0.0 | 70.6 | 0 | 98 |
| **Long and loud** | 15% | 7.4 (3–12) | 0.0 / 0.9 / 2.7 / 3.9 | 37% | 5.6 | 0.0 | 70 | 98 |
| **Watchers first** | 0% | 0.9 (0–1) | 0.0 / 0.0 / 0.0 / 0.9 | 10% | 0.0 | 0.0 | 70 | 0 |
| **Balanced** | 100% | 16.2 (15–17) | 4.0 / 6.0 / 3.0 / 3.2 | 79% | 0.0 | 0.0 | 70 | 94 |

- **Passive:** Does nothing: no broadcasts, no War Room.
- **Honest broadcaster:** 2 true Standard broadcasts a day at the swing seat; leaflets; ignores registration and Watchers.
- **Fabricator:** Same as Honest, but uses Fabrications (one a day from Calder) and Rumours.
- **Long and loud:** 2 Long honest broadcasts a day regardless of Heat; rallies at night.
- **Watchers first:** 1 honest broadcast a day; nights on Registration Drives (until Day 50) and Poll Watchers.
- **Balanced:** Honest broadcasts kept under the 2-DF-boat Heat level; influencers, relays, rallies, registration, Watchers; revisits weak districts late.

## Campaign, heavy gambit losses (GDD §10.4: must stay winnable)

Difficulty **Campaign** · days lost to gambits **15** · runs per strategy **20**

| Strategy | Win rate | Seats: mean (min–max) | Reach / Foundry / Marsh / Capital (mean) | National share | Captures | Lies exposed | Final Integrity | Final Awareness |
|---|---|---|---|---|---|---|---|---|
| **Passive** | 0% | 0.0 (0–0) | 0.0 / 0.0 / 0.0 / 0.0 | 0% | 0.0 | 0.0 | 70 | 0 |
| **Honest broadcaster** | 5% | 7.1 (5–11) | 0.0 / 0.7 / 2.9 / 3.5 | 36% | 0.0 | 0.0 | 70 | 92 |
| **Fabricator** | 0% | 0.0 (0–0) | 0.0 / 0.0 / 0.0 / 0.0 | 0% | 0.0 | 61.6 | 0 | 92 |
| **Long and loud** | 5% | 7.2 (2–11) | 0.0 / 0.2 / 2.5 / 4.5 | 37% | 5.1 | 0.0 | 70 | 98 |
| **Watchers first** | 0% | 0.8 (0–1) | 0.0 / 0.0 / 0.0 / 0.8 | 6% | 0.0 | 0.0 | 70 | 0 |
| **Balanced** | 100% | 15.3 (14–16) | 4.0 / 6.0 / 3.0 / 2.3 | 75% | 0.0 | 0.0 | 70 | 85 |

- **Passive:** Does nothing: no broadcasts, no War Room.
- **Honest broadcaster:** 2 true Standard broadcasts a day at the swing seat; leaflets; ignores registration and Watchers.
- **Fabricator:** Same as Honest, but uses Fabrications (one a day from Calder) and Rumours.
- **Long and loud:** 2 Long honest broadcasts a day regardless of Heat; rallies at night.
- **Watchers first:** 1 honest broadcast a day; nights on Registration Drives (until Day 50) and Poll Watchers.
- **Balanced:** Honest broadcasts kept under the 2-DF-boat Heat level; influencers, relays, rallies, registration, Watchers; revisits weak districts late.

## Story

Difficulty **Story** · days lost to gambits **5** · runs per strategy **20**

| Strategy | Win rate | Seats: mean (min–max) | Reach / Foundry / Marsh / Capital (mean) | National share | Captures | Lies exposed | Final Integrity | Final Awareness |
|---|---|---|---|---|---|---|---|---|
| **Passive** | 0% | 0.0 (0–0) | 0.0 / 0.0 / 0.0 / 0.0 | 0% | 0.0 | 0.0 | 70 | 0 |
| **Honest broadcaster** | 100% | 14.1 (13–16) | 1.1 / 6.0 / 3.0 / 4.1 | 68% | 0.0 | 0.0 | 70 | 43 |
| **Fabricator** | 0% | 0.1 (0–1) | 0.0 / 0.0 / 0.0 / 0.1 | 0% | 0.0 | 72.7 | 0 | 43 |
| **Long and loud** | 100% | 17.8 (17–19) | 0.8 / 6.0 / 3.0 / 8.0 | 88% | 11.0 | 0.0 | 70 | 98 |
| **Watchers first** | 0% | 0.9 (0–1) | 0.0 / 0.0 / 0.0 / 0.9 | 13% | 0.0 | 0.0 | 70 | 0 |
| **Balanced** | 100% | 17.6 (16–21) | 4.0 / 6.0 / 3.0 / 4.6 | 85% | 0.0 | 0.0 | 70 | 73 |

- **Passive:** Does nothing: no broadcasts, no War Room.
- **Honest broadcaster:** 2 true Standard broadcasts a day at the swing seat; leaflets; ignores registration and Watchers.
- **Fabricator:** Same as Honest, but uses Fabrications (one a day from Calder) and Rumours.
- **Long and loud:** 2 Long honest broadcasts a day regardless of Heat; rallies at night.
- **Watchers first:** 1 honest broadcast a day; nights on Registration Drives (until Day 50) and Poll Watchers.
- **Balanced:** Honest broadcasts kept under the 2-DF-boat Heat level; influencers, relays, rallies, registration, Watchers; revisits weak districts late.

## Hardline

Difficulty **Hardline** · days lost to gambits **12** · runs per strategy **20**

| Strategy | Win rate | Seats: mean (min–max) | Reach / Foundry / Marsh / Capital (mean) | National share | Captures | Lies exposed | Final Integrity | Final Awareness |
|---|---|---|---|---|---|---|---|---|
| **Passive** | 0% | 0.0 (0–0) | 0.0 / 0.0 / 0.0 / 0.0 | 0% | 0.0 | 0.0 | 70 | 0 |
| **Honest broadcaster** | 0% | 7.2 (6–10) | 0.0 / 0.7 / 3.0 / 3.6 | 40% | 0.0 | 0.0 | 70 | 98 |
| **Fabricator** | 0% | 0.0 (0–0) | 0.0 / 0.0 / 0.0 / 0.0 | 0% | 0.0 | 66.4 | 0 | 98 |
| **Long and loud** | 5% | 6.9 (1–11) | 0.0 / 0.8 / 2.3 / 3.9 | 34% | 4.9 | 0.0 | 70 | 98 |
| **Watchers first** | 0% | 0.7 (0–1) | 0.0 / 0.0 / 0.0 / 0.7 | 7% | 0.0 | 0.0 | 70 | 0 |
| **Balanced** | 100% | 16.0 (15–17) | 4.0 / 6.0 / 3.0 / 3.0 | 77% | 0.0 | 0.0 | 70 | 98 |

- **Passive:** Does nothing: no broadcasts, no War Room.
- **Honest broadcaster:** 2 true Standard broadcasts a day at the swing seat; leaflets; ignores registration and Watchers.
- **Fabricator:** Same as Honest, but uses Fabrications (one a day from Calder) and Rumours.
- **Long and loud:** 2 Long honest broadcasts a day regardless of Heat; rallies at night.
- **Watchers first:** 1 honest broadcast a day; nights on Registration Drives (until Day 50) and Poll Watchers.
- **Balanced:** Honest broadcasts kept under the 2-DF-boat Heat level; influencers, relays, rallies, registration, Watchers; revisits weak districts late.

