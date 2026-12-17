using System;
using System.Collections.Generic;
using UnityEngine;

namespace SignalState.Narrative
{
    /// <summary>Purpose: voice clips for story lines, by <see cref="VoiceKey"/>.</summary>
    /// <remarks>Usage: one asset (Assets/_Game/Data/Story/VoiceLines.asset), filled by Tools > Signal State > Audio > Link Audio from the files in Assets/_Game/Audio/VO (named VO_&lt;Voice&gt;_&lt;key&gt;). Lines without a clip play silently.</remarks>
    [CreateAssetMenu(menuName = "Signal State/Voice Library", fileName = "VoiceLines")]
    public class VoiceLibrary : ScriptableObject
    {
        [Serializable]
        public struct Line { public string key; public string voice; public AudioClip clip; }

        [SerializeField] private Line[] lines = Array.Empty<Line>();
        private Dictionary<string, AudioClip> _map;

        public int Count => lines.Length;

        public void SetLines(Line[] l) { lines = l; _map = null; }

        public AudioClip Find(string key)
        {
            if (_map == null)
            {
                _map = new Dictionary<string, AudioClip>();
                foreach (var l in lines) if (l.clip != null && !string.IsNullOrEmpty(l.key)) _map[l.key] = l.clip;
            }
            return _map.TryGetValue(key, out var c) ? c : null;
        }
    }
}
