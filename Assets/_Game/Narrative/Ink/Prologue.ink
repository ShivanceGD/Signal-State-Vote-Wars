// Prologue: "Static" · Episode 0 · Day 0. Source: Docs/Narrative/Script_Prologue_ActI.md §P.1–P.8.

=== prologue ===
// P.1 · ARCHIVE, 2008 · night
Black. A tape machine's motor. Hands lift a reel from a crate marked LIGHTHOUSE, WALL CAVITY, EAST. #scene:archive #sfx:tape_motor
Dust. A strip of masking tape on the box. "L.R. 1948 — keep".
Archivist: Reel one. #vo:p1_archivist_reel_one
The reel turns. Hiss. Then bells. #sfx:tape_hiss
Day 0. The Lighthouse. #card:Episode 0: Static

// P.2 · GULL HAVEN HARBOUR · 1945 · morning (comic panels)
1945. The war is over. #panel:p2_harbour_1945 #music:bells_1945
Hale: …and the blockade is broken. You held. The Isles held. #sfx:radio_crackle #vo:p2_hale_blockade
Hale: Go home to your families. Order has returned.
A boy on the quay waves a flag of the Isles. People cheer. Bells from every steeple. #panel:p2_quay_boy

// P.3 · GULL HAVEN · 1948 · evening
1948. #panel:p3_harbour_1948
Coast Guard notices on every wall. MARITIME SECURITY ACT. ALL TRANSMITTERS MUST BE LICENSED. #panel:p3_notices
In every window, the same voice.
Hale: Citizens of the Isles. Our lenders abroad have asked for an election, and I have agreed, because I have nothing to fear from you. #vo:p3_hale_election
Hale: In sixty days you will choose. Choose order. Choose safety. Choose strength.
Wren walks up the quay with a kitbag, back from naval service. A dockhand knows them. #panel:p3_wren_quay
Dockhand: Captain? Thought the navy kept you.
Wren: It let me go. Is my brother home?
The dockhand glances at a grey boat at the end of the pier.
Dockhand: …You'd best hurry.

// P.4 · GULL HAVEN, END OF THE PIER · night
Torches. Two Coast Guard officers hold Tobias by the arms, firmly, not roughly. A third holds a small home-built radio set. #panel:p4_pier_arrest
Officer: Unlicensed receiver-transmitter. Under the Act.
Tobias: It's a receiver. It only listens.
Officer: Then it's listened enough.
He drops the set onto the boards and puts his boot through the speaker. Valves pop. Quiet. #panel:p4_radio_broken #sfx:valves_pop
Wren arrives, out of breath. #panel:p4_wren_arrives
Wren: He's nineteen. Whatever he did, I'll answer for it.
Officer: Nobody answers for anybody, Captain. That's the point of papers.
Officer: Routine questioning.
Tobias: Wren, the frequency's still on the dial. Somebody should use it. #panel:p4_grey_boat
The grey boat leaves. Wren picks up a broken valve from the boards. #panel:p4_valve
// No effect on numbers; shapes Wren's first-broadcast lines (P.7).
* [Pocket the valve.]
    ~ a0_keepsake = "valve"
    Wren closes their hand around the valve and puts it in their pocket.
* [Throw it into the sea.]
    ~ a0_keepsake = "none"
    The valve makes almost no sound when it hits the water.
* [Read the dial before you go.]
    ~ a0_keepsake = "frequency"
    Wren kneels by the broken set and reads the dial. They will not forget the number.
- The pier is empty. #panel:end

// P.5 · THE LIGHTHOUSE, LIGHTHOUSE POINT · night
A cluttered radio workshop under the lamp room. Wires, valves, tea tins. Morse the cat asleep on a warm chassis. #scene:lighthouse #music:lighthouse_night
Amos Brandt solders by lamplight and doesn't look up.
Amos: They took Tobias.
Wren: You heard.
Amos: Everybody heard. That's what it was for.
He sets down the iron.
Amos: Come and see something.
A spiral stair down into a sea cave under the lighthouse. Lamplight on water.
An old fishing boat with peeling paint. MARIGOLD. Bolted to her deck, a transmitter the size of a wardrobe.
Amos: Built it out of three wrecks and one bad decision.
Amos: She'll make a signal from anywhere on the water, and nobody can knock on a boat's door.
Wren: You want me to go on the air.
Amos: I want somebody to. They have the guns, the boats and the towers, Captain. You have a voice.
Amos: It's the only weapon they can't confiscate.
Wren: They took Tobias for a receiver.
Amos: They did. And tomorrow every house in the Reach will know it, and nobody will say it out loud.
// Theme line, use 1 of 3 (Bible §10.2 rule 6). Do not use it again in Act I.
Amos: A voice outlives the speaker. That's the trouble with them, and the hope. #vo:p5_amos_theme
Morse jumps aboard and settles on the transmitter.
Amos: She's decided. That's one of us.
// No numbers change. a0_reason colours Amos's Day 1 line and one line in the Last Frequency.
* ["For Tobias."]
    ~ a0_reason = "tobias"
    Wren: For Tobias.
* ["For everyone who's afraid to say it."]
    ~ a0_reason = "islands"
    Wren: For everyone who's afraid to say it.
* ["Because nobody else will."]
    ~ a0_reason = "duty"
    Wren: Because nobody else will.
- Amos nods, once.

// P.6 · THE CAVE MOUTH → OPEN WATER · night · COLD OPEN SAIL
// TUTORIAL (game): throttle, steering, the compass.
Amos: Easy. Keep the light on your stern. Lighthouse Point bay is past the second buoy. #objective:Sail to Lighthouse Point bay, past the second buoy
Amos: Patrols don't bother with it at night. Yet.
Wren takes the wheel. The Marigold noses out of the cave. #scene:none #credits:start #sail:cave_to_bay
Out on the water, the dark is very quiet. #wait:arrived_bay

// P.7 · LIGHTHOUSE POINT BAY · night · THE FIRST BROADCAST
Wren drops anchor. The transmitter warms with a hum. #credits:end #objective:Compose and air your first broadcast at the radio desk
// TUTORIAL (game): Broadcast Composer, GDD §6 / Bible §7.7. Limited slots this time:
// Issue = Tobias's arrest or Peace · Tone = Hopeful / Angry / Solemn · Evidence = Testimony "I saw it." · Voice = Wren · Length = Short.
Amos: Short. People are frightened. A frightened man will listen to thirty seconds. He'll switch off a sermon.
Amos: The preview shows you who might hear you. It isn't a promise. People are people.
Wren sits down at the radio desk. #wait:first_broadcast
// The game sets a0_first_tone from the Composer before raising first_broadcast.
// Fallback for testing (e.g. in Inky): ask for the tone here if it is still unset.
{a0_first_tone != "": -> on_air}
* [Hopeful]
    ~ a0_first_tone = "Hopeful"
* [Angry]
    ~ a0_first_tone = "Angry"
* [Solemn]
    ~ a0_first_tone = "Solemn"
- (on_air)
Wren keys the microphone. #sfx:mic_key
Wren: This is Lantern Radio. #vo:p7_wren_opening
{
- a0_first_tone == "Angry":
    Wren: Tonight the Coast Guard broke a radio on the Gull Haven pier and called it order. I call it fear.
- a0_first_tone == "Solemn":
    Wren: Tonight a boy named Tobias was taken for owning a radio. I was there. Remember his name.
- else:
    Wren: Tonight they took a boy for listening. So listen. You're not the only one awake.
    {a0_keepsake == "valve":
        Wren: I'm holding a piece of his radio. It still works, if you know how to hold it.
    }
}
// The free line: Wren's sign-off. It is quoted back on Day 59.
* ["Every voice, every island."]
    ~ a0_first_words = "slogan"
    Wren: Every voice, every island.
* ["I don't have a gun. I have a microphone, and you have a vote."]
    ~ a0_first_words = "microphone"
    Wren: I don't have a gun. I have a microphone, and you have a vote.
* ["Leave a light on if you heard me."]
    ~ a0_first_words = "light"
    Wren: Leave a light on if you heard me.
- Silence. Hiss. #sfx:hiss
Across the bay, one kitchen window lights up. A small figure in it, a child, holding the curtain.
// The listener: possibly the 2008 archivist (STORY_OUTLINE §0). PROPOSAL: needs sign-off
Amos: …There. You see that? #sfx:radio_quiet
SIGNAL STATE #title #music:title_theme

// P.8 · THE CAVE · before dawn
Before dawn, in the cave. Wren paints over MARIGOLD with a brush and a tin of amber. The letters show faintly through the first coat. #scene:lighthouse
Amos: Every boat that's been in trouble wants a new name.
Wren: The Lantern.
Amos: Hm. Easier to see than to catch. Let's hope.
On the workshop wall, a calendar. Amos tears off a page.
{CAMPAIGN_DAYS} days to the vote.
Dawn. Day 1. #scene:none
-> DONE
