using SignalState.Core;
using UnityEngine;

namespace SignalState.Narrative
{
    /// <summary>Purpose: plays story audio: music cues (cross-faded), effects, and the voice of each spoken line, at the player's volume settings.</summary>
    /// <remarks>Usage: one in the Core scene with four AudioSources (music A/B, effects, voice). Voice comes from <see cref="VoiceLibrary"/> by line key; a <c>#vo:</c> cue in <see cref="AudioCueLibrary"/> is the fallback. Music ducks under speech and fades out when a scene ends, handing back to gameplay music.
    /// Notes: missing clips are skipped silently, so the story can name cues before they exist.</remarks>
    public class StoryAudio : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private StoryDirector story;
        [SerializeField] private AudioCueLibrary library;
        [SerializeField] private VoiceLibrary voices;
        [SerializeField] private AudioSource musicA, musicB, effects, voice;
        [SerializeField] private float musicFade = 2f;
        [Tooltip("Music level while someone speaks (0..1 of the normal level).")]
        [SerializeField] private float duckLevel = 0.45f;

        private AudioSource _musicOn, _musicOff;
        private float _musicTarget;
        private AudioClip _pendingVoCue;

        /// <summary>True while a story music cue is playing (gameplay music stays quiet).</summary>
        public bool MusicActive => _musicTarget > 0f && _musicOn != null && _musicOn.isPlaying;

        private void OnEnable()
        {
            story.TagRaised += OnTag;
            story.LineShown += OnLine;
            story.SceneEnded += OnSceneEnded;
            story.Hidden += StopVoice;
            _musicOn = musicA; _musicOff = musicB;
        }

        private void OnDisable()
        {
            story.TagRaised -= OnTag;
            story.LineShown -= OnLine;
            story.SceneEnded -= OnSceneEnded;
            story.Hidden -= StopVoice;
        }

        private void OnTag(string key, string id)
        {
            if (library == null || (key != "music" && key != "sfx" && key != "vo")) return;
            if (!library.TryGet(id, out var cue)) return;
            var s = session.Settings;
            switch (key)
            {
                case "music":
                    if (_musicOn.clip == cue.clip && _musicOn.isPlaying) { _musicTarget = Level(cue); break; }
                    (_musicOn, _musicOff) = (_musicOff, _musicOn);
                    _musicOn.clip = cue.clip;
                    _musicOn.volume = 0f;
                    _musicTarget = Level(cue);
                    _musicOn.Play();
                    break;
                case "sfx": effects.PlayOneShot(cue.clip, Level(cue) * s.effectsVolume); break;
                case "vo": _pendingVoCue = cue.clip; break; // played with its line (OnLine), unless the line has its own clip
            }
        }

        private static float Level(AudioCueLibrary.Cue cue) => cue.volume <= 0f ? 1f : cue.volume;

        private void OnLine(StoryLine line)
        {
            AudioClip clip = null;
            if (voices != null && line.speaker.Length > 0) clip = voices.Find(VoiceKey.For(line.speaker, line.text));
            if (clip == null) clip = _pendingVoCue;
            _pendingVoCue = null;
            voice.Stop();
            if (clip == null) return;
            voice.clip = clip;
            voice.volume = session.Settings.voiceVolume;
            voice.Play();
        }

        private void StopVoice() => voice.Stop();

        private void OnSceneEnded(string _)
        {
            StopVoice();
            _musicTarget = 0f; // fade out; gameplay music takes over
        }

        private void Update()
        {
            if (_musicOn == null) return;
            var s = session.Settings;
            float duck = voice.isPlaying ? duckLevel : 1f;
            float step = Time.unscaledDeltaTime / Mathf.Max(0.01f, musicFade);
            _musicOn.volume = Mathf.MoveTowards(_musicOn.volume, _musicTarget * duck * s.musicVolume, step);
            _musicOff.volume = Mathf.MoveTowards(_musicOff.volume, 0f, step);
            if (_musicOff.isPlaying && _musicOff.volume <= 0f) _musicOff.Stop();
            if (_musicTarget <= 0f && _musicOn.isPlaying && _musicOn.volume <= 0f) _musicOn.Stop();
        }
    }
}
