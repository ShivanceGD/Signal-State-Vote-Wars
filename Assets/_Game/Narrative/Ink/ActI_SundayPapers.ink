// Act I: Sunday papers (Day 7 and Day 14) and the end-of-week stinger.
// Source: Script_Prologue_ActI.md §1.11 and the "End-of-week stinger". The newspaper itself is templated by the game (GDD §3.1);
// these knots are only a few reaction lines before it.
// Note: the draft places the Fact Desk stinger at the end of Act I; INK_CONTRACT runs it after the Day 7 paper.

// ---------------------------------------------------------------
// Day 7
// ---------------------------------------------------------------
=== sunday_paper_1 ===
// PROPOSAL: needs sign-off. All reaction lines in this knot are invented.
Sunday. The first paper of the campaign. Amos reads it at the bench. #scene:lighthouse
Amos: Herring catch on the front. Weather on page four. And page nine.
Amos: "Unlicensed signals reported off Fisher's Reach. Coast Guard investigating." Nine words, Captain. They gave you nine words.
Wren: Is that good?
Amos: Last month they gave the Reach none at all.
{pell_aboard():
    Pell: My dad reads this paper. He'll be reading page nine all week.
}
{a1_lena_recruit == "pleaded" and evidence("Fact") > 0:
    -> lena_returns ->
}
-> DONE

// ---------------------------------------------------------------
// Day 14
// ---------------------------------------------------------------
=== sunday_paper_2 ===
Sunday. Day 14. The paper is on the bench before Amos has made the tea. #scene:lighthouse
Amos: Front page this time. "Reach calm as Coast Guard dismisses 'pirate signals'."
// PROPOSAL: needs sign-off. Invented reaction lines.
Amos: Nobody dismisses a thing on the front page unless they're worried about it.
{pell_aboard():
    Pell: Pirate. I like that. Can I have a hat?
}
{a1_lena_recruit == "pleaded" and evidence("Fact") > 0:
    -> lena_returns ->
}
{lena_aboard():
    Lena turns to page six and taps a small advert. "Nets mended. Truth by appointment."
    Lena: Don't look at me like that. Somebody had to buy an advert.
}
-> DONE

// ---------------------------------------------------------------
// End-of-week stinger · FACT DESK, CAPITAL HARBOUR · night (after the Day 7 paper)
// ---------------------------------------------------------------
=== stinger_fact_desk ===
Capital Harbour. Night. A large office, empty desks still being unpacked. #panel:stinger_fact_desk_office #music:fact_desk
Dr. Ilse Marr pins a typed transcript to the wall. Wren's first broadcast. #panel:stinger_fact_desk_transcript
One line is underlined in red. "{first_words_text()}" #panel:stinger_fact_desk_underline
Marr: Every word they say. Every night. Typed, dated, filed.
Clerk: To check whether it's true, Doctor?
Marr: To check whether it's theirs.
A beat.
Marr: I don't need them to confess. I only need them to keep talking. #vo:stinger_marr_keep_talking
She switches off the lamp. On the wall above the transcript, an old faded poster. LANTERN RADIO, 1946. #panel:stinger_fact_desk_poster
// Nobody comments on the poster (Act IV payoff).
The office is dark. #panel:end
-> DONE
