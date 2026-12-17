// Act I: the two clues for The Friendly Questioning (Bible §10.2 rule 2). Night of Day 4.
// Source: Script_Prologue_ActI.md §1.5. Each clue the player notices unlocks a prepared answer in tea_duel.

=== gambit_clues ===
Night at the lighthouse. Wren goes over the day. #scene:lighthouse
Earlier, at Rosa's café.
Rosa: There's a new officer at the Gull Haven harbour office. Grey hair, lovely manners.
* [Ask about him.]
    Wren: What else?
    Rosa: Brings his own teapot.
    A beat.
    Rosa: Nobody brings their own teapot to a harbour office.
    ~ a1_clue_teapot = true
* [Let it go.]
    Wren lets it pass. Rosa goes back to the till.
-
Later, on the harbour office wall, a fresh notice.
* [Read the notice.]
    Notice: BY ORDER. Routine papers checks at all licensed harbours. Masters of vessels will present themselves. Refreshments provided.
    ~ a1_clue_notice = true
    {pell_aboard():
        Pell reads over Wren's shoulder.
        Pell: "Refreshments." That's never good.
    }
* [Walk past.]
    Wren walks past without reading it.
-
The lamp burns low. Morse is asleep on the transmitter. #objective:Plan tonight's work in the War Room
-> DONE
