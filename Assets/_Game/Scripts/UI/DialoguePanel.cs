using System.Collections.Generic;
using SignalState.Core;
using SignalState.Narrative;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: shows the story: subtitles with speaker names, choices (Voice costs shown, unaffordable ones greyed), the interrogation duel bars, episode and title cards, comic panels and the opening credits.</summary>
    /// <remarks>Usage: on the UI scene's UIDocument object; listens to the <see cref="StoryDirector"/>. Input from the "Dialogue" action map: Next, Navigate, Choose1–4 (and mouse clicks).
    /// Notes: cards block input until they fade, so a key press can't skip a line unseen. Subtitles and speaker names follow <see cref="GameSettings"/> (GDD §15).</remarks>
    public class DialoguePanel : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private GameSession session;
        [SerializeField] private StoryDirector director;
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private ComicPanelLibrary comics;
        [SerializeField] private float cardSeconds = 3.2f;
        [SerializeField] private float titleSeconds = 4.5f;
        [SerializeField] private float creditSeconds = 3.5f;
        [Tooltip("Opening credits shown over the first sail (GDD §17.1). Fill in real names before release.")]
        [SerializeField] private string[] credits =
        {
            "Lantern Radio presents",
            "SIGNAL STATE",
            "A game about one voice and sixty days",
            "Written and designed by the Signal State team",
            "Recorded from the Lantern Tapes, 1948",
        };

        private VisualElement _story, _choices, _duel, _pressure, _composure, _card, _comic, _comicFrame;
        private Label _speaker, _text, _hint, _tea, _cardText, _cardReel, _comicCaption, _comicId, _credits;
        private InputAction _next, _navigate, _choose1, _choose2, _choose3, _choose4;
        private readonly List<Button> _choiceButtons = new List<Button>();
        private readonly List<StoryChoice> _shown = new List<StoryChoice>();
        private int _focus;
        private float _cardUntil, _creditTimer, _navCooldown;
        private int _creditIndex = -1;
        private bool _comicOpen;

        private void OnEnable()
        {
            var root = document.rootVisualElement;
            _story = root.Q("story"); _choices = root.Q("story-choices");
            _speaker = root.Q<Label>("story-speaker"); _text = root.Q<Label>("story-text"); _hint = root.Q<Label>("story-hint");
            _duel = root.Q("duel"); _pressure = root.Q("duel-pressure"); _composure = root.Q("duel-composure"); _tea = root.Q<Label>("duel-tea");
            _card = root.Q("card"); _cardText = root.Q<Label>("card-text"); _cardReel = root.Q<Label>("card-reel");
            _comic = root.Q("comic"); _comicFrame = root.Q("comic-frame"); _comicCaption = root.Q<Label>("comic-caption"); _comicId = root.Q<Label>("comic-id");
            _credits = root.Q<Label>("credits");
            _story.RegisterCallback<ClickEvent>(_ => { if (_shown.Count == 0) Next(); });

            var map = actions.FindActionMap("Dialogue", true);
            map.Enable();
            _next = map.FindAction("Next", true); _navigate = map.FindAction("Navigate", true);
            _choose1 = map.FindAction("Choose1", true); _choose2 = map.FindAction("Choose2", true);
            _choose3 = map.FindAction("Choose3", true); _choose4 = map.FindAction("Choose4", true);

            if (director != null) Bind(director);
            session.SettingsChanged += ApplySettings;
            ApplySettings(session.Settings);
        }

        private void OnDisable()
        {
            Unbind();
            session.SettingsChanged -= ApplySettings;
        }

        private StoryDirector _bound;

        // The director lives in the Core scene, so it is normally found through the session (no cross-scene references).
        private void Bind(StoryDirector d)
        {
            _bound = director = d;
            d.LineShown += OnLine;
            d.ChoicesShown += OnChoices;
            d.TagRaised += OnTag;
            d.Hidden += OnHidden;
        }

        private void Unbind()
        {
            if (_bound == null) return;
            _bound.LineShown -= OnLine;
            _bound.ChoicesShown -= OnChoices;
            _bound.TagRaised -= OnTag;
            _bound.Hidden -= OnHidden;
            _bound = null;
        }

        private void ApplySettings(GameSettings s)
        {
            var root = document.rootVisualElement;
            root.style.fontSize = 14f * s.textScale;
            _text.style.fontSize = 19f * s.textScale;
            root.EnableInClassList("high-contrast", s.highContrast);
            _speaker.EnableInClassList("hidden", !s.speakerNames);
        }

        private bool CardShowing => Time.unscaledTime < _cardUntil;

        private void OnLine(StoryLine line)
        {
            _shown.Clear();
            _choices.Clear();
            _choiceButtons.Clear();
            if (_comicOpen)
            {
                // Inside comic panels the line is the caption (a spoken line keeps its speaker).
                _comicCaption.text = line.IsNarration ? line.text : $"{line.speaker}: {line.text}";
                _story.AddToClassList("hidden");
                return;
            }
            _story.EnableInClassList("hidden", !session.Settings.subtitles && !line.IsNarration);
            _speaker.text = line.speaker;
            _speaker.EnableInClassList("hidden", line.IsNarration || !session.Settings.speakerNames);
            _text.text = line.text;
            _text.EnableInClassList("story-narration", line.IsNarration);
            _hint.text = "E / Space / click: continue";
        }

        private void OnChoices(IReadOnlyList<StoryChoice> choices)
        {
            _story.RemoveFromClassList("hidden");
            _choices.Clear();
            _choiceButtons.Clear();
            _shown.Clear();
            _shown.AddRange(choices);
            for (int i = 0; i < choices.Count; i++)
            {
                var c = choices[i];
                int index = c.index;
                string cost = c.voiceCost > 0 ? $"  [Voice {c.voiceCost}]" : "";
                var b = new Button(() => director.Choose(index)) { text = $"{i + 1}. {c.text}{cost}" };
                b.AddToClassList("story-choice");
                b.SetEnabled(c.enabled);
                _choices.Add(b);
                _choiceButtons.Add(b);
            }
            _focus = Mathf.Max(0, _shown.FindIndex(c => c.enabled));
            Highlight();
            _hint.text = "1–4 or W/S + E: choose";
        }

        private void Highlight()
        {
            for (int i = 0; i < _choiceButtons.Count; i++) _choiceButtons[i].EnableInClassList("story-choice-focus", i == _focus);
        }

        private void OnHidden()
        {
            _story.AddToClassList("hidden");
            _shown.Clear();
            _choices.Clear();
        }

        private void OnTag(string key, string value)
        {
            switch (key)
            {
                case "card": ShowCard(value, false); break;
                case "title": ShowCard("SIGNAL STATE", true); break;
                case "panel":
                    if (value == "end") { _comicOpen = false; _comic.AddToClassList("hidden"); break; }
                    _comicOpen = true;
                    _comic.RemoveFromClassList("hidden");
                    var tex = comics != null ? comics.Find(value) : null;
                    _comicFrame.style.backgroundImage = tex != null ? new StyleBackground(tex) : new StyleBackground(StyleKeyword.None);
                    _comicId.text = tex != null ? "" : $"[panel: {value}]";
                    break;
                case "credits":
                    if (value == "end") { _creditIndex = -1; _credits.AddToClassList("hidden"); }
                    else { _creditIndex = 0; _creditTimer = 0f; _credits.text = credits.Length > 0 ? credits[0] : ""; _credits.RemoveFromClassList("hidden"); }
                    break;
                case "duel":
                    _duel.EnableInClassList("hidden", value == "end");
                    break;
            }
        }

        private void ShowCard(string text, bool title)
        {
            var camp = session.Runner != null ? session.Runner.Campaign : null;
            _cardReel.text = camp != null ? $"REEL {camp.State.day + 1} · THE LANTERN TAPES" : "THE LANTERN TAPES";
            _cardText.text = text;
            _card.EnableInClassList("card-title", title);
            _card.RemoveFromClassList("hidden");
            _cardUntil = Time.unscaledTime + (title ? titleSeconds : cardSeconds);
        }

        private void Next()
        {
            if (CardShowing) return;
            if (_shown.Count > 0) { if (_focus < _shown.Count && _shown[_focus].enabled) director.Choose(_shown[_focus].index); return; }
            director.Advance();
        }

        private void Update()
        {
            if (_bound == null) { if (session.Story is StoryDirector d) Bind(d); else return; }
            if (!CardShowing && !_card.ClassListContains("hidden")) _card.AddToClassList("hidden");
            UpdateCredits();
            UpdateDuel();
            if (!director.IsPlaying || CardShowing) return;
            if (_next.WasPressedThisFrame()) { Next(); return; }
            if (_shown.Count == 0) return;
            var picks = new[] { _choose1, _choose2, _choose3, _choose4 };
            for (int i = 0; i < picks.Length && i < _shown.Count; i++)
                if (picks[i].WasPressedThisFrame()) { director.Choose(_shown[i].index); return; }
            float nav = _navigate.ReadValue<float>();
            _navCooldown -= Time.unscaledDeltaTime;
            if (Mathf.Abs(nav) > 0.5f && _navCooldown <= 0f)
            {
                _navCooldown = 0.22f;
                _focus = (int)Mathf.Repeat(_focus + (nav > 0 ? -1 : 1), _shown.Count);
                Highlight();
            }
            else if (Mathf.Abs(nav) <= 0.5f) _navCooldown = 0f;
        }

        private void UpdateCredits()
        {
            if (_creditIndex < 0 || credits.Length == 0) return;
            _creditTimer += Time.unscaledDeltaTime;
            if (_creditTimer < creditSeconds) return;
            _creditTimer = 0f;
            _creditIndex++;
            if (_creditIndex >= credits.Length) { _creditIndex = -1; _credits.AddToClassList("hidden"); return; }
            _credits.text = credits[_creditIndex];
        }

        private void UpdateDuel()
        {
            if (_duel.ClassListContains("hidden")) return;
            _pressure.style.width = Length.Percent(Mathf.Clamp01(director.Pressure / 10f) * 100f);
            _composure.style.width = Length.Percent(Mathf.Clamp01(director.Composure / 10f) * 100f);
            float cool = director.TeaCooling;
            _tea.text = cool < 0.33f ? "The tea is hot." : cool < 0.66f ? "The tea is cooling." : "The tea is nearly cold.";
        }
    }
}
