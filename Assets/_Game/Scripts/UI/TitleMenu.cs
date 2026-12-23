using SignalState.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: the title screen in the Boot scene (Lantern Tapes framing, GDD §17.1): continue the autosaved tape, start a new one, open the settings, or quit.</summary>
    /// <remarks>Usage: on the Boot scene's UIDocument (Title.uxml), next to <see cref="GameBootstrap"/>. Hides itself once the game scenes have loaded.
    /// Notes: there is one save slot, and a new tape overwrites it at its first dawn, so New tape asks once before it starts when a save exists.</remarks>
    public class TitleMenu : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private GameBootstrap bootstrap;
        [SerializeField] private string autosaveSlot = "autosave";
        [SerializeField] private GameSession session;
        [SerializeField] private SignalState.Narrative.AudioCueLibrary cues;
        [SerializeField] private AudioSource music;
        [SerializeField] private string musicCue = "title_theme";
        [Tooltip("The settings screen on this same document (GDD §18.3).")]
        [SerializeField] private SettingsPanel settings;

        private bool _fading;
        private bool _hasSave;
        private bool _newConfirmed;
        private Button _new;

        private void OnEnable()
        {
            var root = document.rootVisualElement;
            var cont = root.Q<Button>("title-continue");
            bool hasSave = _hasSave = SaveSystem.TryLoad(autosaveSlot, out var state);
            cont.SetEnabled(hasSave);
            // Saves are reels of tape: "Reel 8: Day 7, Fisher's Reach" (GDD §17.1).
            if (hasSave)
            {
                int last = session != null ? session.Tuning.day.lastPlayableDay : int.MaxValue;
                string where = state.districts.Count > 0 ? $", {state.districts[0].name}" : "";
                // A tape that has played past the last day of this build shows where it ended, not a day that cannot be played.
                cont.text = state.day > last ? $"Continue tape · Reel {last}: Day {last}{where} (complete)" : $"Continue tape · Reel {state.day + 1}: Day {state.day}{where}";
            }
            cont.clicked += () => Begin(true);
            _new = root.Q<Button>("title-new");
            _new.clicked += NewTape;
            var settingsButton = root.Q<Button>("title-settings");
            if (settings != null) settingsButton.clicked += settings.Open; else settingsButton.SetEnabled(false);
            root.Q<Button>("title-quit").clicked += Application.Quit;
            bootstrap.Loaded += Hide;
            if (music != null && cues != null && cues.TryGet(musicCue, out var cue))
            {
                music.clip = cue.clip;
                music.loop = true;
                music.volume = (session != null ? session.Settings.musicVolume : 1f) * (cue.volume > 0f ? cue.volume : 1f);
                music.Play();
            }
        }

        private void Update()
        {
            if (_fading && music != null && music.isPlaying)
            {
                music.volume = Mathf.MoveTowards(music.volume, 0f, Time.unscaledDeltaTime * 0.5f);
                if (music.volume <= 0f) music.Stop();
            }
        }

        private void OnDisable() => bootstrap.Loaded -= Hide;

        private void NewTape()
        {
            if (_hasSave && !_newConfirmed)
            {
                _newConfirmed = true;
                _new.text = "Record over the saved tape";
                document.rootVisualElement.Q<Label>("title-status").text = "A new tape records over the saved one. Press again to start, or choose Continue.";
                return;
            }
            Begin(false);
        }

        private void Begin(bool continueTape)
        {
            document.rootVisualElement.Q<Label>("title-status").text = "Threading the tape…";
            document.rootVisualElement.Q(className: "title-buttons").SetEnabled(false);
            bootstrap.Begin(continueTape);
            _fading = true;
        }

        private void Hide() => document.rootVisualElement.style.display = DisplayStyle.None;
    }
}
