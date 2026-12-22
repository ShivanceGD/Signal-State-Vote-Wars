// Reusable knots the game calls at any time (INK_CONTRACT "Knots the game calls"), plus small helper functions.
// talk_influencer · custody_day · shaken_recovery

// ---------------------------------------------------------------
// Any later talk with an influencer. The game sets current_influencer (constituency name) first.
// Once per talk: ask about a local issue, a Conviction pitch, correct a misquote, one Testimony.
// ---------------------------------------------------------------
=== talk_influencer ===
~ temp who = influencer_speaker()
~ temp got_testimony = false
~ temp asked_issue = false
~ temp pitched = false
~ temp corrected = false
{who}: Captain. Back again. #scene:{influencer_room()}
- (opts)
+ {not asked_issue} [Ask what's worrying {current_influencer}.]
    ~ asked_issue = true
    ~ temp issue = discover_issue(current_influencer)
    {issue == "":
        {who}: You know everything I know, Captain. Go and do something about it.
    - else:
        {who}: Since you ask. {issue}. Nobody in the capital cares, and everybody here does.
        You learned a local issue in {current_influencer} ({issue}).
    }
    -> opts
// Conviction option (GDD §8.4): the game greys it out if Wren has less Voice.
// Keep the #cost tag equal to CONVICTION_COST (literal, so the tag is static).
+ {not pitched} [Ask for their support, with conviction. \[Voice {CONVICTION_COST}\] #cost:10]
    ~ pitched = true
    {spend_voice(CONVICTION_COST):
        Wren: You know what's happening here better than I do. People listen to you. Tell them you're listening to me.
        {win_influencer(current_influencer):
            {who}: …All right, Captain. I'll tell them.
        - else:
            {who}: Not yet. Show me it's more than talk.
        }
    - else:
        Wren's voice cracks. Not today.
    }
    -> opts
+ {not corrected and latest_quote() != ""} [Correct the misquote going round. "{latest_quote()}"]
    ~ corrected = true
    {correct_quote():
        Wren: That's not what I said. Here's what I said, word for word.
        {who}: Huh. Fair enough. I'll tell the others.
    - else:
        {who}: Nobody's repeating that any more, Captain.
    }
    -> opts
+ {not got_testimony} [Ask what they've seen with their own eyes.]
    ~ got_testimony = true
    ~ gain_evidence("Testimony")
    {who}: I'll tell you what I saw. You can say somebody saw it. Not who.
    You gained Testimony.
    -> opts
+ [Leave.]
- {who}: Mind how you go, Captain. #scene:none
-> DONE

// ---------------------------------------------------------------
// Each morning in custody (GDD §10.6).
// ---------------------------------------------------------------
=== custody_day ===
~ temp talked = false
~ temp noted = false
~ temp listened = false
Morning in the cell. {custody_days() == 1:One day left.|{custody_days()} days left.} #scene:cell #objective:Get through the day in custody
- (opts)
+ {not talked} [Talk to your cellmate.]
    ~ talked = true
    {shuffle:
    - Cellmate: They took me for a leaflet. One leaflet. I didn't even write it.
    - Cellmate: You're the one on the wireless. Don't tell me. I don't want to know enough to say.
    - Cellmate: The guard on the night shift hums when he's bored. Hums the old songs, from before.
    }
    -> opts
+ {not noted} [Smuggle a note to the crew through the guard.]
    ~ noted = true
    ~ custody_note()
    Guard: I never saw this. I can't read, anyway.
    The note goes out folded inside a tin cup. The crew gets one more order tonight.
    -> opts
+ {not listened} [Listen to the prison radio.]
    ~ listened = true
    // Hale's address hints at the next gambit (GDD §10.6). PROPOSAL: needs sign-off. Placeholder lines until the address system feeds this.
    {shuffle:
    - Hale: Some of you have been listening to voices in the night. Ask yourselves who pays for their batteries. #sfx:radio_crackle
    - Hale: Order is a habit, citizens. It is easiest to keep when everyone keeps it together. #sfx:radio_crackle
    - Hale: Our harbours are calm. Our papers are in order. Let us keep it that way. #sfx:radio_crackle
    }
    -> opts
+ [Plan an escape. (Ends custody now. The regime will hunt you.)]
    ~ custody_escape()
    Wren watches the guard's keys all morning. By evening, the door is open and the harbour is dark.
    -> DONE
+ [Wait it out.]
    ~ custody_wait()
    Wren sits on the cot and waits. Word gets out that the Captain is still inside and still not talking.
    -> DONE

// ---------------------------------------------------------------
// Night after an interrogation, if Wren is Shaken. Alternates Amos and Morse.
// ---------------------------------------------------------------
=== shaken_recovery ===
Night at the lighthouse. Wren's hands won't keep still on the dial. #scene:lighthouse
{shaken_recovery % 2 == 1:
    Amos puts a mug in Wren's hands. Not tea. Cocoa.
    Amos: Tea's spoiled for you for a while, I expect.
    Wren: They never touched me.
    Amos: They don't need to. That's the trick of it.
    Amos: It wears off. It does. Drink that.
- else:
    Morse climbs into Wren's lap, turns round twice, and goes to sleep.
    The purring is louder than the sea. After a while, Wren's hands are still.
}
~ recover()
Wren sleeps. #objective:Back to work at dawn
-> DONE

// ---------------------------------------------------------------
// Helper functions
// ---------------------------------------------------------------
=== function pell_met() ===
~ return a1_pell_recruit != ""

=== function pell_aboard() ===
~ return a1_pell_recruit == "honest" or a1_pell_recruit == "blackmail"

=== function lena_aboard() ===
~ return a1_lena_recruit == "proved"

// Wren's sign-off from the first broadcast (a0_first_words).
=== function first_words_text() ===
{
- a0_first_words == "microphone":
    ~ return "I don't have a gun. I have a microphone, and you have a vote."
- a0_first_words == "light":
    ~ return "Leave a light on if you heard me."
- else:
    ~ return "Every voice, every island."
}

// The first broadcast's tone as an adverb, for the Day 1 recap.
=== function tone_word() ===
{
- a0_first_tone == "Angry":
    ~ return "angry"
- a0_first_tone == "Solemn":
    ~ return "solemn and quiet"
- else:
    ~ return "full of hope"
}

// Subtitle speaker for current_influencer. PROPOSAL: needs sign-off ("Finch" is the invented Lighthouse Point barber).
=== function influencer_speaker() ===
{
- current_influencer == "Gull Haven":
    ~ return "Rosa"
- current_influencer == "Netmakers' Row":
    ~ return "Ibbot"
- current_influencer == "Kettle Isle":
    ~ return "Doran"
- current_influencer == "Lighthouse Point":
    ~ return "Finch"
- else:
    ~ return current_influencer
}

// Where a later talk is staged: the landmark room of the influencer's island ("none" = outside, by the boat).
// PROPOSAL: needs sign-off. The script does not say where later talks happen; these rooms are the built landmark interiors.
=== function influencer_room() ===
{
- current_influencer == "Gull Haven":
    ~ return "hall"
- current_influencer == "Netmakers' Row":
    ~ return "loft"
- current_influencer == "Kettle Isle":
    ~ return "mill"
- else:
    ~ return "none"
}

// Tea Duel round 3: the name the Whisper asks for (Pell, or Rosa if Wren hasn't met Pell yet).
=== function leak_name() ===
{pell_met():
    ~ return "Pell"
- else:
    ~ return "Rosa Vell"
}

=== function leak_pronoun() ===
{pell_met():
    ~ return "him"
- else:
    ~ return "her"
}

=== function leak_pronoun_possessive() ===
{pell_met():
    ~ return "his"
- else:
    ~ return "her"
}

=== function round3_evasive() ===
{pell_met():
    ~ return "Boys sell fuel all over the Reach."
- else:
    ~ return "Half of Gull Haven drinks her coffee."
}
