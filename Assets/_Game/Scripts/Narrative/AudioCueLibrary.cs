using System;
using UnityEngine;

namespace SignalState.Narrative
{
    /// <summary>Purpose: audio clips for story cues (<c>#music:</c>, <c>#sfx:</c>, <c>#vo:</c> tags), by id.</summary>
    /// <remarks>Usage: one asset (Assets/_Game/Data/Story/AudioCues.asset). Cues without a clip are skipped silently, so the story can name cues before they are recorded (Docs/AUDIO_DIRECTION.md).</remarks>
    [CreateAssetMenu(menuName = "Signal State/Audio Cue Library", fileName = "AudioCues")]
    public class AudioCueLibrary : ScriptableObject
    {
        [Serializable]
        public struct Cue { public string id; public AudioClip clip; [Range(0f, 1f)] public float volume; }

        [SerializeField] private Cue[] cues = Array.Empty<Cue>();

        public bool TryGet(string id, out Cue cue)
        {
            foreach (var c in cues) if (c.id == id && c.clip != null) { cue = c; return true; }
            cue = default;
            return false;
        }
    }
}
