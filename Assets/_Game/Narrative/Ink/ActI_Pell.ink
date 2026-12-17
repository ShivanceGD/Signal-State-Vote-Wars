// Act I: recruiting Pell · Days 2–6 (can be found again until Day 8). Source: Script_Prologue_ActI.md §1.4.

=== pell_recruit ===
{a1_pell_recruit == "not_yet": -> again}
// PROPOSAL: needs sign-off. The radio message that starts the scene is not in the draft.
Amos: Captain. Somebody's been helping themselves to the Coast Guard's fuel dump in the reeds past Gull Haven. #sfx:radio_crackle
Amos: Brave or daft. Either way, worth a look.
Sail to the fuel dump in the reeds. #objective:Find the fuel thief in the reeds near Gull Haven #wait:docked
-> meet

= meet
A fuel dump in the reeds. A boy of sixteen is siphoning fuel from a Coast Guard drum into jerry cans. He freezes when the Lantern drifts in.
Pell: This isn't what it looks like.
Wren: It looks like the Coast Guard's fuel.
Pell: Then it's exactly what it looks like. What do you want?
Wren: Someone who knows every reef between here and Foundry Bay.
Pell: Lots of people know the reefs.
Wren: Someone who knows the minefields.
Pell: …That's a shorter list.
He grins.
-> offer

= again
Back to the reeds. #objective:Find Pell in the reeds near Gull Haven #wait:docked
Pell is filling cans again, as if nothing had happened.
// PROPOSAL: needs sign-off. Invented return line.
Pell: You again. Still after someone who knows the minefields?
-> offer

= offer
+ [Honest offer. "I can't pay much. I can pay something, and I'll never lie to you about the risk."]
    ~ a1_pell_recruit = "honest"
    Wren: I can't pay much. I can pay something, and I'll never lie to you about the risk.
    Pell: Something's more than Quill pays.
    A beat.
    Pell: Forget I said that name.
    -> joins
+ [Blackmail. "Or I mention to the harbour office whose cans these are."]
    ~ a1_pell_recruit = "blackmail"
    Wren: Or I mention to the harbour office whose cans these are.
    Pell: Right. So it's like that.
    He loads the cans aboard.
    Pell: Fine, Captain. I'll show you the reefs.
    -> joins
+ [Leave him to it.]
    ~ a1_pell_recruit = "not_yet"
    // PROPOSAL: needs sign-off. Invented line.
    Pell: Suit yourself. You know where the reeds are.
    -> DONE

= joins
~ add_crew("Pell")
~ unlock_gadget("DecoyBuoy")
// PROPOSAL: needs sign-off. Invented lines introducing the Decoy Buoy (GDD §7.7: a buoy that plays static and draws patrols).
Pell: One more thing. I rigged a buoy that hisses like a wireless. Drop it, and the grey boats go and look at it instead of you.
Pell: Was saving it for my own trouble. Yours is bigger.
Pell joins the crew. The Decoy Buoy is ready on deck. #objective:Keep listening around the Reach
-> DONE
