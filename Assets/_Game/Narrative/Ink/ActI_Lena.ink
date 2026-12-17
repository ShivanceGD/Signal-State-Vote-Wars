// Act I: recruiting Lena · Days 6–11, first morning after the Tea Duel. Source: Script_Prologue_ActI.md §1.7.
// PROPOSAL: needs sign-off. The investigation is the draft's proposal: the wartime fishing compensation
// ("The Unpaid Fleet"). Proof = three Gull Haven families, Doran on Kettle Isle, and the 1945 promise in Lena's archive.
// The contract has no way to ask for one named Fact card, so the proof check uses evidence("Fact") > 0.

=== lena_recruit ===
{a1_lena_recruit != "": -> back}
A back room in Gull Haven. Every wall is stacked with banned newspapers. Lena Oduya, once editor of the Reach Gazette, mends a net.
Lena: I heard your little broadcast. Very moving. Was any of it true?
Wren: All of it.
Lena: That's what Hale says too.
She sets down the net.
Lena: Bring me something I can check, Captain. Then we'll talk.
-> answer

- (back)
Lena looks up from the net.
// PROPOSAL: needs sign-off. Invented return line.
Lena: Well, Captain? Something I can check?

- (answer)
+ [Bring the proof. \[Evidence: The Unpaid Fleet\]]
    {evidence("Fact") > 0:
        -> proved
    - else:
        // PROPOSAL: needs sign-off. Invented line for trying without the proof.
        Lena: That's a story, Captain. I asked for paper.
        -> answer
    }
+ ["There isn't time to prove everything."]
    ~ a1_lena_recruit = "pleaded"
    Wren: There isn't time to prove everything.
    // PROPOSAL: needs sign-off. Invented refusal line. She returns at the next Sunday paper if the proof arrives.
    Lena: There's always time to be right. Come back with paper, Captain.
    -> investigate
+ [Air it first, prove it after.]
    ~ a1_lena_recruit = "not_yet"
    Wren: I'll put it on the air now, and prove it after.
    // Airing it as a Rumour costs Integrity (Bible §7.9); the game applies that when it is broadcast.
    // PROPOSAL: needs sign-off. Invented reply.
    Lena: Then you're a rumour with a transmitter. Come back when you're more than that.
    -> investigate
+ {a1_lena_recruit != ""} [Leave for now.]
    -> investigate

- (proved)
Lena reads the 1945 page twice.
Lena: My own paper. I printed that promise.
A beat.
Lena: Fine. I'll check everything you say before you say it. Everything.
Lena: If you lie to them, you lie to me, and I'll go.
~ a1_lena_recruit = "proved"
~ add_crew("Lena")
Lena joins the crew. #objective:Keep the Reach listening
-> DONE

- (investigate)
// PROPOSAL: needs sign-off (see the header).
The fishermen lent their boats to the blockade runs and were promised payment after the war. #objective:Find proof of the unpaid fleet: Gull Haven families, Captain Doran, Lena's 1945 papers
-> DONE

// Lena comes back at a Sunday paper when she was "pleaded" and the proof has since arrived (Script 1.7).
// Tunnel, called from sunday_paper_1 / sunday_paper_2. Not an entry knot.
=== lena_returns ===
Lena comes aboard with a folded paper under her arm.
// PROPOSAL: needs sign-off. Invented line.
Lena: I hear you found the 1945 promise. Show me.
Lena reads the page twice.
Lena: My own paper. I printed that promise.
Lena: Fine. I'll check everything you say before you say it. Everything. If you lie to them, you lie to me, and I'll go.
~ a1_lena_recruit = "proved"
~ add_crew("Lena")
Lena joins the crew.
->->
