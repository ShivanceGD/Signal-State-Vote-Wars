// Act I ending · Day 14 night, before the Act I poll · Episode 14: "Rumours of Pirate Signals".
// Source: Script_Prologue_ActI.md §1.12. Hale's address follows Hale_Address_Template.md Example A (tone: dismissive).

=== act1_ending ===
Night over Fisher's Reach. #card:Episode 14: Rumours of Pirate Signals #scene:none #music:act1_lanterns
Wherever a household has come round, a lantern lights in a window, and the house gets its colour back.
Across Lighthouse Point bay, the child's window is lit. A drawing of a boat is taped to the glass.
Radio: The State Radio of the Isles. The First Minister. #sfx:brass_sting
Hale: Good evening, citizens of the Isles. The herring are late this year, and so is the rain. Both will come.
Hale: I am told there have been rumours of pirate signals in Fisher's Reach.
{lena_aboard():
    Hale: Someone with a borrowed transmitter has been talking to you about money owed to fishermen. Money owed.
    Hale: As if this government, which fed you through the blockade, needed reminding of what the fleet gave.
- else:
    // PROPOSAL: needs sign-off. Generic variant when the Unpaid Fleet story was never proved.
    Hale: Someone with a borrowed transmitter has been telling you stories about your own island. As if you needed reminding.
}
Hale: This morning's newspaper says some of you are listening. Of course you are.
Hale: People listen to a dog barking in the night. It doesn't mean they let the dog in.
// Adapted from Example A ("Tomorrow a new office opens") because the Fact Desk stinger now plays after Day 7.
Hale: A new office in the capital now checks what is said on the air. If the pirate tells the truth, they have nothing to fear from it.
Hale: Order. Safety. Strength.
Aboard the Lantern, the crew listens. Morse is asleep on the transmitter.
Amos: He said "rumours". Four years he's not had to say anything about anyone.
{lena_aboard():
    Lena: When a government denies something nobody asked about, print it on the front page.
}
{pell_aboard():
    // PROPOSAL: needs sign-off. Invented line; the draft only lists Pell as present.
    Pell: So we're a rumour now. That's a step up from nothing.
}
Wren: Then we keep going.
End of Act I. Day 14, Fisher's Reach. #objective:Keep the Reach listening
-> DONE
