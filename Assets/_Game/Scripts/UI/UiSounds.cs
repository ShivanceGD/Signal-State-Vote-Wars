using SignalState.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: typewriter clicks for every button in a UI document (AUDIO_DIRECTION §8).</summary>
    /// <remarks>Usage: next to a UIDocument with an AudioSource. Listens to clicks on the whole tree, so new buttons need no wiring.</remarks>
    [RequireComponent(typeof(AudioSource))]
    public class UiSounds : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private GameSession session;
        [SerializeField] private SignalState.Narrative.AudioCueLibrary cues;
        [SerializeField] private string click = "ui_click";
        [SerializeField] private string confirm = "ui_confirm";

        private AudioSource _source;

        private void OnEnable()
        {
            _source = GetComponent<AudioSource>();
            document.rootVisualElement.RegisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);
        }

        private void OnDisable() => document.rootVisualElement?.UnregisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);

        private void OnClick(ClickEvent e)
        {
            if (!(e.target is VisualElement ve)) return;
            var button = ve as Button ?? ve.GetFirstAncestorOfType<Button>();
            if (button == null || !button.enabledInHierarchy) return;
            if (cues == null) return;
            string id = button.ClassListContains("btn-primary") ? confirm : click;
            if (!cues.TryGet(id, out var cue) && !cues.TryGet(click, out cue)) return;
            var clip = cue.clip;
            if (clip != null) _source.PlayOneShot(clip, session != null ? session.Settings.effectsVolume : 1f);
        }
    }
}
