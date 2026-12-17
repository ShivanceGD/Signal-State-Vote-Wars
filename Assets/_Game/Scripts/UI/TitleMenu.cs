using SignalState.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: the title screen in the Boot scene (Lantern Tapes framing, GDD §17.1): continue the autosaved tape, start a new one, or quit.</summary>
    /// <remarks>Usage: on the Boot scene's UIDocument (Title.uxml), next to <see cref="GameBootstrap"/>. Hides itself once the game scenes have loaded.</remarks>
    public class TitleMenu : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private GameBootstrap bootstrap;
        [SerializeField] private string autosaveSlot = "autosave";
        [SerializeField] private GameSession session;
        [SerializeField] private SignalState.Narrative.AudioCueLibrary cues;
        [SerializeField] private AudioSource music;
        [SerializeField] private string musicCue = "title_theme";

        private bool _fading;

        private void OnEnable()
        {
            var root = document.rootVisualElement;
            var cont = root.Q<Button>("title-continue");
            bool hasSave = SaveSystem.TryLoad(autosaveSlot, out var state);
            cont.SetEnabled(hasSave);
            // Saves are reels of tape: "Reel 8: Day 7, Fisher's Reach" (GDD §17.1).
            if (hasSave) cont.text = $"Continue tape · Reel {state.day + 1}: Day {state.day}" + (state.districts.Count > 0 ? $", {state.districts[0].name}" : "");
            cont.clicked += () => Begin(true);
            root.Q<Button>("title-new").clicked += () => Begin(false);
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
