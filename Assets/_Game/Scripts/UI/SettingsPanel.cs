using System;
using System.Collections.Generic;
using SignalState.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: the pause menu with all player settings (GDD §15: subtitles, text size, high contrast, colour-blind palettes, outline width, reduced motion, focus pause, audio, full keyboard rebinding).</summary>
    /// <remarks>Usage: on the UI scene's UIDocument object. Esc (Back) opens it when nothing else uses Esc; it holds the clock while open. Controls are authored in GameUI.uxml; rebinding rows are named <c>bind-&lt;Action&gt;[-&lt;part&gt;]</c>.
    /// Notes: changes are saved to settings.json at once and applied through <see cref="GameSession.SettingsChanged"/>.</remarks>
    public class SettingsPanel : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private ComposerPanel composer;
        [Tooltip("Optional dyslexia-friendly font (e.g. OpenDyslexic, SIL OFL). Register it in ASSET_LICENSES.md before adding.")]
        [SerializeField] private Font dyslexiaFont;
        [SerializeField] private string titleScene = "Boot";

        private VisualElement _panel;
        private InputAction _back;
        private readonly Dictionary<Button, (InputAction action, int index)> _bindButtons = new Dictionary<Button, (InputAction, int)>();
        private InputActionRebindingExtensions.RebindingOperation _rebind;

        public bool IsOpen => _panel != null && !_panel.ClassListContains("hidden");

        private void OnEnable()
        {
            var root = document.rootVisualElement;
            _panel = root.Q("settings");
            var s = session.Settings;
            BindToggle("set-subtitles", s.subtitles, v => s.subtitles = v);
            BindToggle("set-speakers", s.speakerNames, v => s.speakerNames = v);
            BindSlider("set-textscale", s.textScale, v => s.textScale = v);
            BindToggle("set-dyslexia", s.dyslexiaFont, v => s.dyslexiaFont = v);
            BindToggle("set-contrast", s.highContrast, v => s.highContrast = v);
            BindSlider("set-outline", s.outlineWidth, v => s.outlineWidth = v);
            BindToggle("set-motion", s.reducedMotion, v => s.reducedMotion = v);
            BindToggle("set-shake", s.cameraShake, v => s.cameraShake = v);
            BindToggle("set-focus", s.pauseOnFocusLoss, v => s.pauseOnFocusLoss = v);
            BindToggle("set-toggle", s.toggleInsteadOfHold, v => s.toggleInsteadOfHold = v);
            BindSlider("set-master", s.masterVolume, v => s.masterVolume = v);
            BindSlider("set-music", s.musicVolume, v => s.musicVolume = v);
            BindSlider("set-effects", s.effectsVolume, v => s.effectsVolume = v);
            BindSlider("set-voice", s.voiceVolume, v => s.voiceVolume = v);
            var cb = root.Q<DropdownField>("set-colourblind");
            cb.choices = new List<string>(Enum.GetNames(typeof(ColourBlindMode)));
            cb.index = (int)s.colourBlind;
            cb.RegisterValueChangedCallback(_ => { s.colourBlind = (ColourBlindMode)cb.index; Changed(); });
            var quality = root.Q<DropdownField>("set-quality");
            quality.choices = new List<string>(Enum.GetNames(typeof(GraphicsQuality)));
            quality.index = (int)s.graphics;
            quality.RegisterValueChangedCallback(_ => { s.graphics = (GraphicsQuality)quality.index; Changed(); });
            root.Q<Button>("set-resume").clicked += Close;
            root.Q<Button>("set-quit").clicked += QuitToTitle;
            root.Q<Button>("set-resetbinds").clicked += () => { actions.RemoveAllBindingOverrides(); s.bindingOverrides = ""; Changed(); RefreshBindings(); };
            root.Query<Button>(className: "set-bind").ForEach(SetUpBindButton);
            _back = actions.FindActionMap("Lantern", true).FindAction("Back", true);
            session.SettingsChanged += ApplyFont;
            ApplyFont(s);
        }

        private void OnDisable()
        {
            session.SettingsChanged -= ApplyFont;
            _rebind?.Cancel();
        }

        private void BindToggle(string name, bool value, Action<bool> set)
        {
            var t = document.rootVisualElement.Q<Toggle>(name);
            t.value = value;
            t.RegisterValueChangedCallback(e => { set(e.newValue); Changed(); });
        }

        private void BindSlider(string name, float value, Action<float> set)
        {
            var sl = document.rootVisualElement.Q<Slider>(name);
            sl.value = value;
            sl.RegisterValueChangedCallback(e => { set(e.newValue); Changed(); });
        }

        private void Changed() => session.SaveSettings();

        private void ApplyFont(GameSettings s)
        {
            if (dyslexiaFont == null) return;
            document.rootVisualElement.style.unityFontDefinition = s.dyslexiaFont ? FontDefinition.FromFont(dyslexiaFont) : new StyleFontDefinition(StyleKeyword.Null);
        }

        private void SetUpBindButton(Button b)
        {
            // Name: bind-<Action> or bind-<Action>-<part> (part of a composite, e.g. Throttle-positive).
            string[] parts = b.name.Split('-');
            var action = actions.FindAction(parts[1]);
            if (action == null) { b.SetEnabled(false); return; }
            string part = parts.Length > 2 ? parts[2] : "";
            for (int i = 0; i < action.bindings.Count; i++)
            {
                var binding = action.bindings[i];
                if (binding.isComposite || binding.groups == null || !binding.groups.Contains("Keyboard")) continue;
                if (part.Length > 0 && binding.name != part) continue;
                _bindButtons[b] = (action, i);
                b.clicked += () => StartRebind(b);
                break;
            }
            RefreshBindings();
        }

        private void RefreshBindings()
        {
            foreach (var kv in _bindButtons)
                kv.Key.text = kv.Value.action.GetBindingDisplayString(kv.Value.index);
        }

        private void StartRebind(Button b)
        {
            if (_rebind != null) return;
            var (action, index) = _bindButtons[b];
            b.text = "Press a key… (Esc cancels)";
            bool wasEnabled = action.enabled;
            action.Disable();
            _rebind = action.PerformInteractiveRebinding(index)
                .WithControlsHavingToMatchPath("<Keyboard>")
                .WithCancelingThrough("<Keyboard>/escape")
                .OnComplete(op => FinishRebind(action, wasEnabled, true))
                .OnCancel(op => FinishRebind(action, wasEnabled, false))
                .Start();
        }

        private void FinishRebind(InputAction action, bool wasEnabled, bool saved)
        {
            _rebind.Dispose();
            _rebind = null;
            if (wasEnabled) action.Enable();
            if (saved) { session.Settings.bindingOverrides = actions.SaveBindingOverridesAsJson(); Changed(); }
            RefreshBindings();
        }

        private void Update()
        {
            if (_back == null || session.Runner == null || _rebind != null || !_back.WasPressedThisFrame()) return;
            if (IsOpen) { Close(); return; }
            var story = session.Story;
            if (composer != null && (composer.IsOpen || composer.ClosedFrame == Time.frameCount)) return;
            if (story != null && story.IsPlaying) return;
            Open();
        }

        public void Open()
        {
            _panel.RemoveFromClassList("hidden");
            RefreshBindings();
            session.Runner?.Hold(this);
        }

        public void Close()
        {
            _panel.AddToClassList("hidden");
            session.Runner?.Release(this);
        }

        private void QuitToTitle()
        {
            if (session.Runner != null) session.Runner.SaveNow();
            session.Runner?.Release(this);
            SceneManager.LoadScene(titleScene, LoadSceneMode.Single);
        }
    }
}
