// Act I: The Friendly Questioning, the Tea Duel (scripted gambit, GDD §10.5 #1 and §10.7).
// Source: Script_Prologue_ActI.md §1.6a–d. Days 5–9, first guarded port (Gull Haven harbour office).
// Duel rules (INK_CONTRACT): the game adds 1 to `pressure` each time the tea cools a step;
// the story ends the duel when pressure >= DUEL_PRESSURE_MAX or composure <= 0.
// The game sets `pressure` and `composure` before calling this knot (defaults 0 and 10).
// PROPOSAL: needs sign-off. All Pressure / Composure changes per answer type below are first-pass tuning:
//   truthful (he knows it) pressure -1 · evasive pressure +1 · defiant pressure +2, composure +1
//   lie caught pressure +2, composure -3 · lie holds composure -1 · prepared composure +2
// This knot has no stitches on purpose: the temp `turned` must live through the whole duel.

=== tea_duel ===
~ temp ep = day()
~ temp turned = false

// 1.6a · The papers check
Gull Haven harbour office. A papers check. #card:Episode {ep}: Tea With a Stranger
A young officer at the desk. Nervous.
Officer: Papers, please.
He reads.
Officer: Wren. Master of the… "Lantern"? Unusual name.
Wren: My mother's idea.
Officer: Right.
He glances at a door.
Officer: There's… someone would like a word, Captain. It's just routine. There's tea.
{a1_clue_teapot or a1_clue_notice:
    Wren: (Refreshments provided.)
}

// 1.6b · The Tea Duel
A small warm office. Lace on the table. Rain on the window. #scene:interrogation #music:tea_duel
A grey-haired man pours two cups. The steam is the timer. As the tea cools, the pressure rises. #duel:start
Whisper: Sit, please. Milk? I never know with sailors. Some of you take it like engine oil.
Wren: However it comes.
Whisper: A cooperative answer. We'll get on.
He pours.
Whisper: You were a navy operator. Very good marks. Then you came home and your brother was taken.
Whisper: I'm sorry about that. Truly. He's well, by the way. He's eating.

// Round 1 · Where were you on the night of Day 0?
Whisper: You went up to the lighthouse that night. Old Brandt's. Visiting?
* ["Amos is an old family friend. I needed somewhere to sleep." #answer:truthful]
    Wren: Amos is an old family friend. I needed somewhere to sleep.
    ~ pressure = pressure - 1
    He nods. He already knew.
* ["I walked. I needed air." #answer:evasive]
    Wren: I walked. I needed air.
    ~ pressure = pressure + 1
* ["I was where my brother should have been. At home." #answer:defiant]
    Wren: I was where my brother should have been. At home.
    ~ pressure = pressure + 2
    ~ composure = composure + 1
* ["I didn't go near the lighthouse." #answer:lie]
    Wren: I didn't go near the lighthouse.
    ~ pressure = pressure + 2
    ~ composure = composure - 3
    Whisper: Ah. Well. The lighthouse keeper's cat says otherwise.
    He smiles.
    Whisper: I'm joking. Cats don't talk. People do.
-
{pressure >= DUEL_PRESSURE_MAX or composure <= 0: -> cold}

// Round 2 · The broadcast
Whisper: Somebody spoke on the air that night. "Lantern Radio." A nice phrase.
He sips.
Whisper: You'd have the skills.
* ["I did." #answer:truthful]
    Wren: I did.
    ~ pressure = pressure - 2
    He sets his cup down, surprised.
    // Awareness rises that night (GDD §10.6–10.7): the game reads a1_tea_leak.
    {a1_tea_leak == "none":
        ~ a1_tea_leak = "confession"
    }
* ["Lots of navy operators came home." #answer:evasive]
    Wren: Lots of navy operators came home.
    ~ pressure = pressure + 1
* ["If I had, would it have been wrong?" #answer:defiant]
    Wren: If I had, would it have been wrong?
    ~ pressure = pressure + 2
    ~ composure = composure + 1
* ["I don't own a transmitter." #answer:lie]
    Wren: I don't own a transmitter.
    // He doesn't know about the Lantern's transmitter: the lie holds, but it costs Wren.
    ~ composure = composure - 1
    He lets it pass.
// Prepared answer: only with a clue from gambit_clues. Tagged evasive (the draft lists "prepared" as its own kind).
* {a1_clue_teapot or a1_clue_notice} [\[Prepared\] "Your notice said refreshments. It didn't say questions." #answer:evasive]
    Wren: Your notice said refreshments. It didn't say questions.
    ~ composure = composure + 2
    The Whisper laughs. A real laugh.
-
{pressure >= DUEL_PRESSURE_MAX or composure <= 0: -> cold}

// Round 3 · The name (the risk round)
{pell_met():
    Whisper: You've made friends quickly. A café. A boy with fuel cans.
    He sets down his cup.
    Whisper: What's the boy's name?
- else:
    // PROPOSAL: needs sign-off. Variant for players who have not met Pell yet: the Whisper asks about Rosa.
    Whisper: You've made friends quickly. A café. An old man in a lighthouse.
    He sets down his cup.
    Whisper: The woman at the café. What's her name?
}
* ["{leak_name()}." #answer:truthful]
    Wren: {leak_name()}.
    ~ a1_tea_leak = "name"
    He writes it down, slowly, in very neat letters.
    // The regime acts on the name that night (GDD §10.7 risk).
* ["{round3_evasive()}" #answer:evasive]
    Wren: {round3_evasive()}
    ~ pressure = pressure + 1
* ["Ask {leak_pronoun()} yourself." #answer:defiant]
    Wren: Ask {leak_pronoun()} yourself.
    ~ pressure = pressure + 2
    ~ composure = composure + 1
// Turn the conversation (GDD §10.7 reward). Requirement shown in the text; checked here.
* ["You know {leak_pronoun_possessive()} name already. Why does it matter to you?" \[Composure {TURN_COMPOSURE}\] #answer:defiant]
    Wren: You know {leak_pronoun_possessive()} name already. You want to see if I'll give it. Why does that matter to you?
    {composure >= TURN_COMPOSURE:
        ~ turned = true
        Whisper: …You're good at this.
        He lowers his voice.
        Whisper: It matters because the people above me think fear works best when you do the work for them. I think tea works better.
        A beat.
        Whisper: There's a man at the Fact Desk who'll read everything you say on air from now on.
        Whisper: A woman, actually. Be careful with numbers. She loves numbers.
        ~ a1_knows_fact_desk = true
    - else:
        // PROPOSAL: needs sign-off. Invented line for a failed turn.
        Whisper: Nicely done. Nearly. Your hands gave you away, Captain.
        ~ pressure = pressure + 2
    }

// Ending the duel (rounds 1 and 2 divert here early if the bars break)
- (cold)
The tea goes cold.
Whisper: More tea? Take your time. We have all the days in the world. You don't. #duel:end #vo:tea_whisper_more_tea
{
- a1_tea_leak == "name":
    ~ a1_tea_outcome = "leaked"
- turned and composure > 0:
    ~ a1_tea_outcome = "won"
- else:
    ~ a1_tea_outcome = "lost"
}

// 1.6c · Cell · night
A whitewashed room, a cot, a barred window onto the harbour. #scene:cell #music:cell_night
{a1_tea_outcome == "won":
    The Whisper has gone. The young officer from the desk brings a blanket and doesn't look at Wren.
    Officer: Day after tomorrow, the patrol goes round Kettle Isle the long way.
    ~ a1_informant = true
}
Far off, through the bars, a lamp burns in a kitchen window.
Wren: One light. Still on.

// 1.6d · Released at dawn
Dawn. An officer unlocks the door without a word. Wren steps out into fog. #scene:none
Released at dawn. One day gone. {CAMPAIGN_DAYS - day()} days to the vote.
Amos: There you are. Did they give you tea? #sfx:radio_crackle
{
- a1_tea_outcome == "won":
    Wren: I gave him some back.
    Amos: …Good. Don't make a habit of it.
- a1_tea_outcome == "leaked":
    Wren: I said a name.
    A long pause on the radio.
    {pell_met():
        Amos: Then we'd best get to Pell before they do.
    - else:
        // PROPOSAL: needs sign-off. Variant for the Rosa leak.
        Amos: Then we'd best get word to Rosa before they do.
    }
- else:
    Wren: I drank it.
    Amos: Everyone does, the first time.
}
// TUTORIAL (game): the War Room shows what the crew did without Wren (GDD §10.6 crew autopilot).
Amos: Come home. The War Room will show you what we managed without you. #objective:Sail back to the lighthouse
-> DONE
