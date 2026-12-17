// SIGNAL STATE: master Ink file.
// Contract: Docs/Narrative/INK_CONTRACT.md. This file only declares globals and includes the parts.
// The Ink package compiles it to SignalState.json. The game calls entry knots by name; there is no top-level story.

INCLUDE Prologue.ink
INCLUDE ActI_Day1.ink
INCLUDE ActI_Influencers.ink
INCLUDE ActI_Pell.ink
INCLUDE ActI_GambitClues.ink
INCLUDE ActI_TeaDuel.ink
INCLUDE ActI_Lena.ink
INCLUDE ActI_FogChase.ink
INCLUDE ActI_Refit.ink
INCLUDE ActI_SundayPapers.ink
INCLUDE ActI_Ending.ink
INCLUDE Systems.ink

// ---------------------------------------------------------------
// External functions (C#, SignalState.Narrative). Signatures per INK_CONTRACT.
// ---------------------------------------------------------------
EXTERNAL voice()
EXTERNAL spend_voice(n)
EXTERNAL integrity()
EXTERNAL change_integrity(n)
EXTERNAL evidence(kind)
EXTERNAL gain_evidence(kind)
EXTERNAL discover_issue(constituency)
EXTERNAL win_influencer(name)
EXTERNAL support(constituency)
EXTERNAL day()
EXTERNAL awareness()
EXTERNAL add_crew(name)
EXTERNAL unlock_gadget(name)
EXTERNAL gain_parts(n)
EXTERNAL gain_tea()
EXTERNAL refit(stage)
EXTERNAL latest_quote()
EXTERNAL correct_quote()
EXTERNAL custody_note()
EXTERNAL custody_escape()
EXTERNAL custody_wait()
EXTERNAL custody_days()
EXTERNAL recover()

// ---------------------------------------------------------------
// Story flags (Script_Prologue_ActI.md, "Flags set in this draft"). "" = not set yet.
// ---------------------------------------------------------------
VAR a0_keepsake = ""          // valve / none / frequency
VAR a0_reason = ""            // tobias / islands / duty
VAR a0_first_tone = ""        // Hopeful / Angry / Solemn (the game sets it from the Composer before raising first_broadcast)
VAR a0_first_words = ""       // slogan / microphone / light
VAR lore_l3_seen = false
VAR a1_pell_recruit = ""      // honest / blackmail / not_yet
VAR a1_clue_teapot = false
VAR a1_clue_notice = false
VAR a1_tea_outcome = ""       // won / lost / leaked
VAR a1_tea_leak = "none"      // none / confession / name / safehouse / relay
VAR a1_informant = false
VAR a1_knows_fact_desk = false
VAR a1_lena_recruit = ""      // proved / pleaded / not_yet
VAR a1_doran_respect = ""     // earned / challenged / asked
VAR a1_varro_hail = ""        // silent / honest / defiant

// PROPOSAL: needs sign-off. Not in the draft's flag list; set when Wren asks Father Ibbot about his son
// (unlocks the influencer thread "The Priest's Son", Script 1.3).
VAR a1_priests_son = false

// ---------------------------------------------------------------
// Game-facing globals (INK_CONTRACT "Globals the game reads or writes")
// ---------------------------------------------------------------
VAR pressure = 0              // duel: the game adds 1 each time the tea cools a step
VAR composure = 10            // duel: Wren's Composure
VAR current_influencer = ""   // set by the game before -> talk_influencer (constituency name)

// ---------------------------------------------------------------
// Story-side constants
// ---------------------------------------------------------------
CONST DUEL_PRESSURE_MAX = 10  // INK_CONTRACT: the duel ends when pressure reaches this
CONST TURN_COMPOSURE = 6      // PROPOSAL: needs sign-off. Composure needed to turn the conversation (GDD §10.7 "threshold")
CONST CONVICTION_COST = 10    // PROPOSAL: needs sign-off. Voice cost of an influencer Conviction pitch (GDD §8.4)
CONST CAMPAIGN_DAYS = 60      // GDD §3 calendar length, used only for the "days to the vote" calendar line

-> DONE
