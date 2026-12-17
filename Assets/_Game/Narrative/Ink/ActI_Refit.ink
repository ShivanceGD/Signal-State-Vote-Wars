// Act I: Refit I at the lighthouse · night of Day 12. Source: Script_Prologue_ActI.md §1.10.
// Note: GDD §7.7 lists the Jammer as Amos's Act II gadget; INK_CONTRACT unlocks it here at Refit I.

=== refit_one ===
Night at the lighthouse. {pell_aboard():Amos and Pell|Amos and Wren} raise a tall mast. A small radio studio takes shape in the wheelhouse. #scene:lighthouse #sfx:hammering
~ refit(1)
Amos: Now they'll hear you on Kettle Isle without you having to row there.
// TUTORIAL (game): refits and range, GDD §7.
// PROPOSAL: needs sign-off. Invented lines introducing the Jammer (GDD §7.7: one patrol's searchlight and radio go dark for a moment).
Amos: And one more thing. Switch this on, and the nearest grey boat's searchlight and wireless go dark for a breath or two.
Amos: Don't ask me where I learned to build it.
~ unlock_gadget("Jammer")
The Lantern has a tall mast, a wheelhouse studio, and a jammer. #objective:Broadcast to the whole Reach before the Sunday paper
-> DONE
