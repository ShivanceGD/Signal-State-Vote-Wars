# Template: Admiral Hale's state-radio addresses

> **Status:** P0 template, aligned with GDD v2.0 (2026-12-21). To be implemented in Ink (`hale_addresses.ink`), per `DIALOGUE_TOOL_DECISION.md`.
> **Sources:** Bible §4.4 (Hale's addresses answer Wren directly), §10.2 rule 5 (addresses respond to the player's day), rule 2 (every gambit gets clues); GDD §17.5 (how many and when), §10.5 (gambits), §10.6 (prison radio hints the next gambit), §12, §19.2 (systems).
> **Numbers:** how often addresses air, poll thresholds and gambit triggers all live in the GDD. This file only names the slots.

## 1. What an address is
- A short state-radio speech **in Hale's voice**. The voice is really **the Anthem**, the actor (secret, Bible §4.4). Hale himself never speaks on air (until the Silent Tower, Bible §6.8).
- **When:** at dawn, after the night's regime turn (GDD §17.5). It is built after the War Room and the regime turn, so it can report that night's arrests and curfews. The order of a night is: War Room → regime turn → overnight simulation → dawn → address.
- **Not every night.** Hale speaks only on the mornings after a night when something changed: about every second night, about 30 addresses in a campaign (GDD §17.5). On the other mornings state radio plays music.
- It is heard on every radio set, including the prison radio during custody.
- **The First Minister.** Hale has held the office for twenty years without a vote (GDD §4.1), so the announcer's "The First Minister" is correct from Day 0. The office is not new; the election decides who holds it next.
- **Job in play:** (1) react to what the player did in the day just ended, so the world feels like it is listening; (2) report the regime's side of the numbers; (3) carry the **clue** for a queued gambit, so a careful listener can see it coming.
- **Length:** speakable in well under two minutes. Short sentences. 1948 public-address register: formal, paternal, certain.

## 2. Voice rules
| Do | Don't |
|---|---|
| Speak as a father to a nervous household: calm, sure, a little weary | Shout, threaten violence, or name weapons |
| Call Wren "the pirate", "a voice in the fog", "a certain broadcaster"; never "Wren" until Act IV | Use gendered words for Wren (they/them in all regime text too: "the pirate and their friends") |
| Use regime language: cold, official (Bible §10.3): *routine questioning*, *the Act*, *licensed*, *order* | Use Lantern words (*light*, *lantern*, *voice*) except to mock them |
| Make every claim sound reasonable on its own | Lie in a way the player can't check; regime lies should be catchable by Lena / the Fact Desk logic |
| Close with the slogan *"Order. Safety. Strength."* | Repeat the same body line within a campaign (Ink `{stopping}` / once-only) |

**Tone by act:** I *dismissive* · II *irritated* · III *menacing* · IV *desperate, with the mask slipping*.

## 3. Structure (eight blocks, in order)
| # | Block | Required? | Fills from | Notes |
|---|---|---|---|---|
| 1 | **Ident** | always | `CampaignClock` (day, act) | Station sting, announcer: *"The State Radio of the Isles. The First Minister."* |
| 2 | **Greeting** | always | act, weather | *"Good morning, citizens of the Isles."* + one line of weather or season |
| 3 | **Answer to the day** | always | the top player event of the day just ended (§4) | The heart of rule 5: one to three lines reacting to what Wren did |
| 4 | **The numbers** | if available | `ElectionSystem` polls; Sunday paper days | The regime's spin on the latest poll |
| 5 | **Exposed lie** | if any last night | `FactDesk` / `IntegrityLedger` | Mockery of a Lantern lie the Fact Desk caught. Never invents an exposure. Never before the Fact Desk opens (the night of Day 14, GDD §6.4) |
| 6 | **Arrests and order** | if any last night | `CustodyController`, `RegimeAI` moves | "Routine questioning", curfews, checkpoints, new notices from the regime turn just finished |
| 7 | **Hint** | when a gambit is queued | `GambitDirector` (queued gambit, its clue text) | One sentence, phrased as policy or reassurance. Must be fair: noticeable on a second listen |
| 8 | **Close** | always | — | Slogan. In Act IV, optionally the **cough tell** (§6) |

## 4. Slot catalogue
### Block 3: the day's top player event (pick the highest-priority one)
"Today" in this table means the day just ended: the address airs the next dawn, so Hale says "yesterday".
| Priority | Event (source) | Slot variables |
|---|---|---|
| 1 | A Chorus duel ended today (`DuelFramework`) | `{duel}`, `{duel_result}` |
| 2 | Wren released from custody (`CustodyController`) | `{days_held}` |
| 3 | A Long broadcast aired in a district for the first time (`BroadcastHistory`) | `{district}`, `{issue}`, `{tone}` |
| 4 | A rally or strike (`WarRoom`, story flags such as `a2_strike`) | `{place}` |
| 5 | A district's support swung sharply (`OpinionSim` night delta) | `{district}`, `{direction}` |
| 6 | A quotable line from today's broadcast (`QuoteEcho`) | `{quote}` (possibly misquoted, by design) |
| 7 | Nothing notable | generic order line from the act's pool |

### Variables (all text, never raw numbers unless the GDD shows the poll as a number to players)
| Variable | Meaning | Source |
|---|---|---|
| `{day}`, `{days_left}`, `{act}` | Calendar | `CampaignClock` |
| `{weather}` | This morning's weather | weather system |
| `{district}`, `{constituency}` | Place names | data |
| `{issue}`, `{tone}` | Today's broadcast cards | `BroadcastComposer` / `BroadcastHistory` |
| `{quote}` | A line Wren aired (may be mutated) | `QuoteEcho` |
| `{poll_it}`, `{poll_lp}`, `{poll_district}` | Latest published poll, as the regime spins it | `ElectionSystem` |
| `{poll_spin}` | Spin phrase chosen by trend: *steady* / *misled minority* / *temporary noise* | derived |
| `{lie_claim}` | The exposed claim, paraphrased | `FactDesk` |
| `{arrest_count_word}` | "a handful", "several", "a number of" | `CustodyController` (word, not number) |
| `{arrested_name}` | An influencer or companion in custody (Show Trial setup) | `CustodyController` |
| `{new_measure}` | Curfew, checkpoint, licence rule | `RegimeAI` |
| `{gambit_hint}` | One clue line for the queued gambit | `GambitDirector` → clue table |

### Block 7: hint lines per gambit (examples; each gambit needs one or two, Bible §10.2 rule 2)
| Gambit (GDD §10.5) | Hint line (policy-sounding) |
|---|---|
| False Arrest | *"Smuggling in the {district} has gone on too long. The Coast Guard has its lists."* |
| Planted Evidence | *"Masters of vessels who moor in licensed ports may expect their boats to be inspected for their own safety."* |
| The Double | *"There will be more pirate voices, citizens. Not all of them will say what you expect."* |
| Curfew Week | *"I have asked the Coast Guard to consider how much daylight a nervous town really needs."* |
| The Quarantine | *"The Ministry of Health has received reports of fever in {constituency}. Avoid unnecessary travel."* |
| Radio Blackout | *"The airwaves are a public road. Roads are sometimes closed for repairs."* |
| Register Purge | *"The register will be cleaned of errors, the dead, and the departed. A clean list is a fair list."* |
| Snap Election | *"Why should a nation wait to be sure of itself?"* |
| Postponement | *"No responsible government holds a vote in a burning house."* |
| Ferry Cancellation | *"Ferry services on Election Day will run as weather and safety allow."* |
| Ballot Box Swap | *"The counting of ballots is a matter for officials, not for volunteers with notebooks."* |
| Show Trial | *"{arrested_name} will have a fair hearing. You will hear every word of it."* |
| The Amnesty Offer | *"Even a pirate has a family. My door is not shut."* |

## 5. Selection logic (for the Ink implementation)
0. **Is there an address this dawn?** Only if something changed in the day and night just ended (GDD §17.5): block 3 has an event of priority 1–6, or any of blocks 4–7 has something to say. If not, there is no address. The exact rule is tuned so a campaign has about 30.
1. Pick block 3's event by priority; fall back to the act's generic pool.
2. Include blocks 4–7 only if their source has something from the night just ended. Maximum: block 3 + two optional blocks + hint (keeps it short). If over budget, drop block 4 first, then 6. **Never drop block 7** when a gambit is queued.
3. Every body line is once-only per campaign (Ink `{once}` or `{stopping}` sequences).
4. Tone pool = act. In Act IV, each line has a variant that is a little more personal ("the pirate" → "Captain").
5. Custody variant (prison radio, GDD §10.6): same address, but block 7 is **always** present and spoken a beat slower (the player is told the hint matters).
6. **Seed:** the Ink story seed is the campaign seed, so the same save produces the same address.

### Ink sketch (shape only; P1 will finalise)
```ink
=== hale_address ===
{ident()}
Good morning, citizens of the Isles. {weather_line()}
-> answer_to_the_day ->
{ has_new_poll():   -> the_numbers -> }
{ has_exposed_lie(): -> exposed_lie -> }
{ has_arrests():    -> arrests -> }
{ gambit_queued() != "": {gambit_hint(gambit_queued())} }
Order. Safety. Strength. {act() == 4 && knows_anthem_secret: <i>(a dry cough, quickly covered)</i>}
-> DONE
```
`ident`, `weather_line`, `has_*`, `gambit_queued`, `gambit_hint` are `EXTERNAL` functions bound by `StoryFlagBridge`, each with an Ink fallback for Inky testing. Every line carries a `#id:` tag (added by the tagger).

## 6. The Anthem's tell (Act IV)
- From the Live Debate on, about one address in three includes a small, quickly covered cough or a breath in the wrong place (proposal; frequency tuned in a ScriptableObject).
- Before the Live Debate: none. The cough is the clue the player only notices once Wren does.

---

## 7. Example addresses
### Example A · dawn after Day 14 · end of Act I · tone: *dismissive*
*Inputs:* top event = Lantern Long broadcast in Fisher's Reach for the first time (`{district}` = Fisher's Reach, `{issue}` = the unpaid fishing compensation); Sunday paper yesterday, Lantern rising in the Reach; no exposed lie (the Fact Desk only opened last night); `a1_tea_outcome` = won; `{new_measure}` = the Fact Desk, opened last night (a story beat, not a gambit); queued gambit = none in Act I.

> [STING: three falling notes on a brass band.]
> ANNOUNCER: The State Radio of the Isles. The First Minister.
>
> HALE: Good morning, citizens of the Isles. The herring are late this year, and so is the rain. Both will come.
>
> I am told there have been rumours of pirate signals in Fisher's Reach. Someone with a borrowed transmitter has been talking to you about money owed to fishermen. Money owed. As if this government, which fed you through the blockade, needed reminding of what the fleet gave.
>
> Yesterday's newspaper says some of you are listening. Of course you are. People listen to a dog barking in the night. It doesn't mean they let the dog in.
>
> Last night a new office opened in the capital to check what is said on the air. It has kept every word the pirate has spoken since the first night. If the pirate tells the truth, they have nothing to fear from it.
>
> Order. Safety. Strength.

*Slots used:* block 3 (`{district}`, `{issue}`), block 4 (`{poll_spin}` = misled minority, phrased without a number), block 6 (`{new_measure}` = the Fact Desk opening, with Act I's claims already in its file, GDD §6.4), block 7 skipped (no gambit queued).

### Example B · dawn after Day 24 · Act II, Foundry Bay · tone: *irritated*
*Inputs:* top event = rally at the shipyard (`a2_strike` = backed); a lie exposed last night (`{lie_claim}` = "the shipyard company has sold the docks to foreign lenders", aired as a Rumour); arrests = "several" dockers held; queued gambit = **The Quarantine** (Censor; Foundry Bay swinging fast).

> [STING.]
> ANNOUNCER: The State Radio of the Isles. The First Minister.
>
> HALE: Good morning, citizens of the Isles. Yesterday was a loud day in Foundry Bay.
>
> A crowd stood at the shipyard gates in the afternoon and was told that work is beneath them. I built half those slipways with my own crews. I know what a day's work is. I also know what a day's idleness costs: your wages, not the pirate's.
>
> Some days ago that same voice told you the docks had been sold to foreign lenders. The Fact Desk has the deeds. They are here, in the Registry, in the name of the Isles, where they have always been. A lie told loudly is still a lie, and you deserve better than to be used as its echo.
>
> Several men were invited for routine questioning last night. They will be home soon, and wiser.
>
> And a word of care: the Ministry of Health has received reports of fever in the Tenements. Avoid unnecessary travel to the crowded quarters, for your children's sake.
>
> Order. Safety. Strength.

*Slots used:* block 3 (`{place}` = the shipyard gates), block 5 (`{lie_claim}`), block 6 (`{arrest_count_word}` = several), block 7 (Quarantine hint, `{constituency}` = The Tenements). Block 4 dropped for length.
*Fairness:* Lena's line next morning: *"Fever? I was in the Tenements yesterday. Nobody's sick except of the Coast Guard."*

### Example C · dawn after Day 53 · Act IV, Capital Harbour · tone: *desperate* · after the Live Debate
*Inputs:* top event = Live Debate yesterday, `{duel_result}` = Lantern won; `knows_anthem_secret` = true; poll = Lantern leading nationally; `{new_measure}` = state of emergency extended; queued gambit = **Postponement** (Anthem).

> [STING, slightly off-tempo: the band record has a scratch.]
> ANNOUNCER: The State Radio of the Isles. The First Minister.
>
> HALE: Good morning, citizens of the Isles. Yesterday a thief broke into your radio station and spoke to you in my place. You heard a great deal of cleverness.
>
> Cleverness did not break the blockade, Captain. Ships did. Men did. *(a breath in the wrong place)* I did.
>
> The newspapers say the pirate's party leads. The newspapers said the blockade would starve us, too.
>
> The state of emergency continues. Curfew in the capital begins at dusk. Checkpoints remain on every bridge.
>
> I will say only this, plainly. No responsible government holds a vote in a burning house. Ask yourselves whether your house is burning.
>
> Order. Safety. *(a dry cough, quickly covered)* Strength.

*Slots used:* block 3 (`{duel}` = the Live Debate), block 4 (`{poll_spin}` = temporary noise), block 6 (`{new_measure}`), block 7 (Postponement hint), §6 cough tell. Note the Act IV variant: "the pirate" becomes "Captain".

---

## 8. Checklist for every new address line
- [ ] Wren is never gendered; "the pirate" / "Captain" / "they".
- [ ] No violence, no weapons, no real-world names or events.
- [ ] No numbers hard-coded: polls and counts come from slots, in words where possible.
- [ ] If a gambit is queued, block 7 is present and the hint is fair.
- [ ] The line responds to something the player can remember doing.
- [ ] Has a `#id:` tag (added by the tagger in P1).
