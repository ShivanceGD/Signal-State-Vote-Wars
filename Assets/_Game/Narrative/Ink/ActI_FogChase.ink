// Act I: Varro in the fog · Day 10. Source: Script_Prologue_ActI.md §1.9.
// GAMEPLAY: stealth chase in fog. The player cannot outrun Varro and isn't meant to.
// Order used here: the chase (#sail:fog_escape) runs first; when the game raises escaped_fog,
// the searchlight finds the Lantern anyway and Varro lets it go. The player should believe it was luck (revealed in Act IV).

=== fog_chase ===
// PROPOSAL: needs sign-off. Amos's morning warning is not in the draft.
Amos: The fishermen say there's a new grey boat out. Bigger than the patrols, and faster. #sfx:radio_crackle
Amos: If the fog comes in tonight, stay inside it, and stay quiet.
Night. The fog rolls in over the Reach. #fog:on #music:fog_chase
A searchlight sweeps the water. A bigger, faster boat than the usual patrols. Commander Ines Varro is on her bridge.
Keep to the fog and lose her. #objective:Lose the grey boat in the fog #sail:fog_escape
The fog closes around the Lantern. #wait:escaped_fog
Then the searchlight finds the Lantern. And holds.
Varro: Unregistered vessel. Heave to. #sfx:loudhailer
* [Say nothing.]
    ~ a1_varro_hail = "silent"
    Wren keeps their hand off the microphone.
* ["This is Lantern Radio. I'm not armed. I'm not going to run."]
    ~ a1_varro_hail = "honest"
    Wren: This is Lantern Radio. I'm not armed. I'm not going to run.
* ["You'll have to catch me, Commander."]
    ~ a1_varro_hail = "defiant"
    Wren: You'll have to catch me, Commander.
- A long beat.
The searchlight swings away, one degree at a time, as if by accident.
Varro: Lost them in the fog. Bring her about. #sfx:loudhailer
{pell_aboard():
    Pell: She had us. She had us cold.
    Wren: Then why are we still here?
- else:
    Wren: She had us. So why are we still here?
}
The grey boat's light fades into the fog. #fog:off #objective:Sail back to the lighthouse
-> DONE
