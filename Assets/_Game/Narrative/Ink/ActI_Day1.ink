// Act I: The First Lantern · Day 1. Source: Script_Prologue_ActI.md §1.1.

=== act1_day1 ===
// 1.1 · THE LIGHTHOUSE · Day 1 · morning · Episode 1: "Easier to See"
Day 1. Morning at the lighthouse. #card:Episode 1: Easier to See #scene:lighthouse
Previously on Lantern Radio…
The Coast Guard took Tobias from the Gull Haven pier for owning a radio.
That night a new station went on the air, {tone_word()}.
It signed off with "{first_words_text()}"
Amos pours two mugs of tea and pushes one across the bench.
{
- a0_reason == "tobias":
    Amos: We'll get word of him. Prisons are leakier than boats.
- a0_reason == "islands":
    Amos: Then you'll need to know who's afraid of what. Go and listen first.
- else:
    Amos: Nobody else will. I've been saying that to myself for four years. Took you one night.
}
Amos: Rule one: you can't persuade people you've never met.
Amos: Rule two: the grey boats can hear you as well as the fishermen can.
Amos: Every time you go on air they get a little closer to where you are.
// TUTORIAL (game): Heat and DF boats, GDD §6 / Bible §7.10.
Amos: And Captain: if they ever offer you tea, be careful what you say. #objective:Go ashore in Lighthouse Point and Gull Haven and listen to people
-> DONE
