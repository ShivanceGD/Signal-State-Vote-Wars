// Act I: first talks with the four Fisher's Reach influencers.
// Source: Script_Prologue_ActI.md §1.2 (Rosa), §1.3 (Ibbot), §1.8 (Doran). Lighthouse Point is not in the draft.
// Later talks with any influencer use talk_influencer (Systems.ink).

// ---------------------------------------------------------------
// 1.2 · GULL HAVEN · ROSA VELL'S CAFÉ · Day 1–3
// ---------------------------------------------------------------
=== rosa_cafe ===
~ temp card_looks = 0
Rosa Vell's café, Gull Haven. Steamy and crowded. A radio behind the counter plays Hale, turned low.
Rosa: You're Tobias's sibling. You've got his ears.
Wren: What are people saying?
Rosa: About him? Nothing. About last night's radio?
She wipes the counter.
Rosa: Nothing very loudly.
Wren: And quietly?
Rosa: Quietly, Mrs. Hallam on Net Lane left her lamp burning till morning. She says she forgot.
- (opts)
// TUTORIAL (game): local issues, Bible §7.7. Talking to Rosa unlocks Gull Haven's first issue (Fish prices).
* [Ask what's worrying Gull Haven.]
    ~ temp rosa_issue = discover_issue("Gull Haven")
    // PROPOSAL: needs sign-off. The draft only says Rosa unlocks "Fish prices"; these two lines are new.
    Rosa: The buyers on the quay pay what they like, and the harbour office takes its cut before the boats are tied up.
    Rosa: Ask anyone what a crate of herring fetched before the war. Then stand back.
    {rosa_issue != "":
        You learned a local issue in Gull Haven ({rosa_issue}).
    }
    -> opts
// LANTERN-3 lore: never mentioned unless the player examines the card twice.
+ {card_looks < 2} [Look at the card behind the till.]
    ~ card_looks = card_looks + 1
    {card_looks == 1:
        Behind the till, half-hidden, a card with a call sign on it. Mostly ash.
    - else:
        Rosa: Some fires you leave in the grate, Captain. Order something or go.
        ~ lore_l3_seen = true
        Rosa doesn't turn around.
    }
    -> opts
+ [Leave.]
- Rosa goes back to her customers. #objective:Keep listening around the Reach
-> DONE

// ---------------------------------------------------------------
// 1.3 · NETMAKERS' ROW · FATHER IBBOT · Day 2–4
// ---------------------------------------------------------------
=== ibbot ===
Netmakers' Row. Nets drying on poles. Father Ibbot stands at the church door.
Ibbot: Render unto Caesar, Captain. The Admiral kept us fed when the sea was full of mines.
- (opts)
* [Ask what Netmakers' Row needs.]
    ~ temp row_issue = discover_issue("Netmakers' Row")
    // PROPOSAL: needs sign-off. Invented line; the draft has no local issue for the Row.
    Ibbot: Patience, mostly. And fair work. Pray for both, Captain. I do.
    {row_issue != "":
        You learned a local issue in Netmakers' Row ({row_issue}).
    }
    -> opts
* ["And your son?"]
    Wren: And your son?
    A long pause.
    Ibbot: …My son was impatient. Good day.
    ~ a1_priests_son = true
    // Unlocks the influencer thread "The Priest's Son" (Act I–II side quest; not scripted here).
- He closes the church door. #objective:Keep listening around the Reach
-> DONE

// ---------------------------------------------------------------
// 1.8 · KETTLE ISLE · CAPTAIN DORAN · Days 8–12
// ---------------------------------------------------------------
=== doran ===
Kettle Isle, the veterans' island. A memorial to the blockade runners. Captain Doran, retired, feeds the gulls.
Doran: I sailed with Corvan Hale. He saved this country.
Wren: I know. My father ran the blockade too.
Doran: Then you know what it cost. And you go on the air calling him a tyrant.
* ["I never called him that. I called the Act what it is."]
    ~ a1_doran_respect = "earned"
    Wren: I never called him that. I called the Act what it is.
* ["A hero can become a tyrant. It's happened before."]
    ~ a1_doran_respect = "challenged"
    Wren: A hero can become a tyrant. It's happened before.
    // PROPOSAL: needs sign-off. Invented reply for the "challenged" branch.
    Doran: Not this one. Not on this island. Good day, Captain.
* ["You'd know better than me what he's become."]
    ~ a1_doran_respect = "asked"
    Wren: You'd know better than me what he's become.
-
{a1_doran_respect != "challenged":
    Doran: …There's no polling station on this island, you know. Never was.
    Doran: If anybody wants our vote, they'll have to come and fetch us.
    // Seeds the Election Day ferry run.
}
// PROPOSAL: needs sign-off. Ties Doran into Lena's investigation (the unpaid wartime fishing compensation, Script 1.7).
* {a1_doran_respect != "challenged"} [Ask about the boats the fleet lent to the blockade runs.]
    Doran: Lent? We gave them. Every trawler on this island ran the blockade at least once.
    Doran: There was a promise in '45. Compensation, once the lenders paid up. We're still waiting.
    ~ gain_evidence("Testimony")
    You gained Testimony from Captain Doran.
* [Leave him to the gulls.]
- Doran goes back to feeding the gulls. #objective:Keep listening around the Reach
-> DONE

// ---------------------------------------------------------------
// LIGHTHOUSE POINT · THE BARBER · first talk (not in the draft)
// ---------------------------------------------------------------
// PROPOSAL: needs sign-off. The influencer is "the barber of Lighthouse Point" (Bible §4.5).
// The name Abel Finch and every line in this knot are invented.
=== lighthouse_point ===
The barber's shop at Lighthouse Point. One chair, one mirror, and every rumour on the point.
Finch: Captain. Sit, sit. You look like somebody who's been up all night.
Finch: Funny. So does half the point. Something on the wireless kept them awake.
- (opts)
* [Ask what's worrying Lighthouse Point.]
    ~ temp point_issue = discover_issue("Lighthouse Point")
    Finch: Same as ever. Too few boats, too many forms. Ask me again after a shave.
    {point_issue != "":
        You learned a local issue in Lighthouse Point ({point_issue}).
    }
    -> opts
* [Ask what people are saying about the broadcast.]
    Finch: Nobody's saying anything. Which, on this point, is the loudest thing I've ever heard.
    -> opts
+ [Leave.]
- Finch flicks the towel at the empty chair.
Finch: If they ever take you in, Captain, come here first when they let you out. Nobody else on this coast can shave a face after a cell. #objective:Keep listening around the Reach
-> DONE
