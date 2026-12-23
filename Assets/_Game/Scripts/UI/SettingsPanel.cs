using System;
using System.Collections.Generic;
using SignalState.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: the settings screen (GDD §18.3): seven tabs (Display, Graphics, Camera, Controls, Audio, Accessibility, Game), keyboard and gamepad rebinding, and "Restore defaults" per tab. In the game it is also the pause menu.</summary>
    /// <remarks>Usage: on a UIDocument whose tree holds an instance of SettingsMenu.uxml: the UI scene (<c>inGame</c> on: Esc / Back opens it and it holds the clock) and the Boot scene's title (<c>inGame</c> off: the title's Settings button calls <see cref="Open"/>).
    /// Controls are authored in SettingsMenu.uxml; binding buttons are named <c>bind-&lt;Action&gt;[-part]</c> (keyboard / mouse) and <c>pad-&lt;Action&gt;[-part]</c> (gamepad).
    /// Notes: every change is saved to settings.json at once and applied through <see cref="GameSession.SettingsChanged"/>. A display mode or resolution change must be confirmed within <see cref="confirmSeconds"/> or it is undone.</remarks>
    public class SettingsPanel : MonoBehaviour
    {
        private static readonly int[] FrameLimits = { 30, 60, 120, 144, 240, 0 };
        private static readonly List<string> FrameLimitNames = new List<string> { "30", "60", "120", "144", "240", "Unlimited" };
        private const int TabCount = 7;

        [SerializeField] private UIDocument document;
        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private ComposerPanel composer;
        [Tooltip("Optional dyslexia-friendly font (e.g. OpenDyslexic, SIL OFL). Register it in ASSET_LICENSES.md before adding.")]
        [SerializeField] private Font dyslexiaFont;
        [SerializeField] private string titleScene = "Boot";
        [Tooltip("On in the UI scene (pause menu: Esc opens it, the clock is held, Save and quit is shown); off on the title screen.")]
        [SerializeField] private bool inGame = true;
        [Tooltip("Seconds to confirm a display mode or resolution change before it is undone.")]
        [SerializeField] private float confirmSeconds = 15f;

        private struct Binding { public InputAction action; public int index; public bool gamepad; }

        private VisualElement _panel, _confirm;
        private Label _confirmText;
        private DropdownField _preset;
        private InputAction _back;
        private readonly Dictionary<Button, Binding> _bindButtons = new Dictionary<Button, Binding>();
        private readonly List<Action> _refresh = new List<Action>();
        private readonly List<Vector2Int> _resolutions = new List<Vector2Int>();
        private readonly Button[] _tabs = new Button[TabCount];
        private readonly VisualElement[] _pages = new VisualElement[TabCount];
        private InputActionRebindingExtensions.RebindingOperation _rebind;
        private int _tab;
        private float _confirmUntil;
        private WindowMode _modeBefore;
        private Vector2Int _resolutionBefore;

        public bool IsOpen => _panel != null && !_panel.ClassListContains("hidden");

        private GameSettings S => session.Settings;
        private VisualElement Root => document.rootVisualElement;

        private void OnEnable()
        {
            _panel = Root.Q("settings");
            _refresh.Clear();
            _bindButtons.Clear();
            for (int i = 0; i < TabCount; i++)
            {
                int tab = i;
                _tabs[i] = Root.Q<Button>("tab-" + i);
                _pages[i] = Root.Q("page-" + i);
                _tabs[i].clicked += () => ShowTab(tab);
            }

            // Display
            BindChoice("set-windowmode", new List<string> { "Borderless full screen", "Exclusive full screen", "Windowed" }, () => (int)S.windowMode,
                v => { RememberDisplay(); S.windowMode = (WindowMode)v; AskToKeep(); });
            BuildResolutions();
            BindChoice("set-resolution", ResolutionNames(), ResolutionIndex,
                v => { RememberDisplay(); S.resolutionWidth = v == 0 ? 0 : _resolutions[v - 1].x; S.resolutionHeight = v == 0 ? 0 : _resolutions[v - 1].y; AskToKeep(); });
            BindToggle("set-vsync", () => S.vSync, v => S.vSync = v);
            BindChoice("set-framelimit", FrameLimitNames, () => Mathf.Max(0, Array.IndexOf(FrameLimits, S.frameLimit)), v => S.frameLimit = FrameLimits[v]);
            BindSlider("set-brightness", () => S.brightness, v => S.brightness = v);
            _confirm = Root.Q("set-confirm");
            _confirmText = Root.Q<Label>("set-confirm-text");
            Root.Q<Button>("set-confirm-keep").clicked += () => EndConfirm(true);
            Root.Q<Button>("set-confirm-revert").clicked += () => EndConfirm(false);

            // Graphics: a preset fills the rows below it; changing a row makes the preset "Custom".
            _preset = BindChoice("set-quality", new List<string> { "Low", "Medium", "High", "Custom" }, () => S.graphicsCustom ? 3 : (int)S.graphics, v =>
            {
                S.graphicsCustom = v == 3;
                if (v < 3) { S.graphics = (GraphicsQuality)v; GraphicsQualityLevels.ApplyPreset(S); }
            }, refreshAll: true);
            BindSlider("set-renderscale", () => S.renderScale, v => { S.renderScale = v; MarkCustom(); });
            BindChoice("set-antialiasing", new List<string>(Enum.GetNames(typeof(AntiAliasingMode))), () => (int)S.antiAliasing, v => { S.antiAliasing = (AntiAliasingMode)v; MarkCustom(); });
            BindChoice("set-shadows", new List<string>(Enum.GetNames(typeof(ShadowLevel))), () => (int)S.shadows, v => { S.shadows = (ShadowLevel)v; MarkCustom(); });
            BindToggle("set-postfx", () => S.postProcessing, v => S.postProcessing = v);

            // Camera
            BindSlider("set-fov", () => S.fieldOfView, v => S.fieldOfView = v);
            BindSlider("set-camdistance", () => S.cameraDistance, v => S.cameraDistance = v);
            BindSlider("set-mousesens", () => S.mouseSensitivity, v => S.mouseSensitivity = v);
            BindSlider("set-sticksens", () => S.stickSensitivity, v => S.stickSensitivity = v);
            BindToggle("set-inverty", () => S.invertLookY, v => S.invertLookY = v);
            BindToggle("set-invertx", () => S.invertLookX, v => S.invertLookX = v);
            BindToggle("set-shake", () => S.cameraShake, v => S.cameraShake = v);
            BindToggle("set-motion", () => S.reducedMotion, v => S.reducedMotion = v);

            // Controls
            Root.Query<Button>(className: "set-bind").ForEach(SetUpBindButton);
            BindSlider("set-deadzone", () => S.stickDeadZone, v => S.stickDeadZone = v);
            BindToggle("set-toggle", () => S.toggleInsteadOfHold, v => S.toggleInsteadOfHold = v);

            // Audio
            BindSlider("set-master", () => S.masterVolume, v => S.masterVolume = v);
            BindSlider("set-music", () => S.musicVolume, v => S.musicVolume = v);
            BindSlider("set-effects", () => S.effectsVolume, v => S.effectsVolume = v);
            BindSlider("set-voice", () => S.voiceVolume, v => S.voiceVolume = v);

            // Accessibility
            BindToggle("set-subtitles", () => S.subtitles, v => S.subtitles = v);
            BindToggle("set-speakers", () => S.speakerNames, v => S.speakerNames = v);
            BindSlider("set-textscale", () => S.textScale, v => S.textScale = v);
            BindToggle("set-dyslexia", () => S.dyslexiaFont, v => S.dyslexiaFont = v);
            BindToggle("set-contrast", () => S.highContrast, v => S.highContrast = v);
            BindChoice("set-colourblind", new List<string>(Enum.GetNames(typeof(ColourBlindMode))), () => (int)S.colourBlind, v => S.colourBlind = (ColourBlindMode)v);
            BindSlider("set-outline", () => S.outlineWidth, v => S.outlineWidth = v);
            BindToggle("set-relaxed", () => S.relaxedTimers, v => S.relaxedTimers = v);

            // Game
            BindToggle("set-focus", () => S.pauseOnFocusLoss, v => S.pauseOnFocusLoss = v);

            var resume = Root.Q<Button>("set-resume");
            resume.clicked += Close;
            var quit = Root.Q<Button>("set-quit");
            quit.clicked += QuitToTitle;
            if (!inGame)
            {
                quit.AddToClassList("hidden");
                resume.text = "Back (Esc)";
                Root.Q<Label>("set-title").text = "SETTINGS";
            }
            Root.Q<Button>("set-defaults").clicked += RestoreDefaults;

            _back = actions.FindActionMap("Lantern", true).FindAction("Back", true);
            if (!inGame) _back.Enable();
            session.SettingsChanged += ApplyFont;
            ApplyFont(S);
            RefreshAll();
            ShowTab(0);
        }

        private void OnDisable()
        {
            session.SettingsChanged -= ApplyFont;
            _rebind?.Cancel();
            if (_confirmUntil > 0f)
            {
                // Closed with the question still open: the unconfirmed display change must not be the one on disk.
                _confirmUntil = 0f;
                S.windowMode = _modeBefore; S.resolutionWidth = _resolutionBefore.x; S.resolutionHeight = _resolutionBefore.y;
                S.Save();
            }
        }

        // ---------- generic controls ----------

        private void BindToggle(string name, Func<bool> get, Action<bool> set)
        {
            var t = Root.Q<Toggle>(name);
            _refresh.Add(() => t.SetValueWithoutNotify(get()));
            t.RegisterValueChangedCallback(e => { set(e.newValue); Changed(); });
        }

        private void BindSlider(string name, Func<float> get, Action<float> set)
        {
            var sl = Root.Q<Slider>(name);
            _refresh.Add(() => sl.SetValueWithoutNotify(get()));
            sl.RegisterValueChangedCallback(e => { set(e.newValue); Changed(); });
        }

        private DropdownField BindChoice(string name, List<string> choices, Func<int> get, Action<int> set, bool refreshAll = false)
        {
            var d = Root.Q<DropdownField>(name);
            d.choices = choices;
            _refresh.Add(() => d.SetValueWithoutNotify(choices[Mathf.Clamp(get(), 0, choices.Count - 1)]));
            d.RegisterValueChangedCallback(e =>
            {
                int i = choices.IndexOf(e.newValue);
                if (i < 0) return;
                set(i);
                Changed();
                if (refreshAll) RefreshAll();
            });
            return d;
        }

        private void RefreshAll()
        {
            foreach (var r in _refresh) r();
            RefreshBindings();
        }

        private void Changed() => session.SaveSettings();

        private void MarkCustom()
        {
            S.graphicsCustom = true;
            _preset.SetValueWithoutNotify("Custom");
        }

        private void ShowTab(int tab)
        {
            _tab = tab;
            for (int i = 0; i < TabCount; i++)
            {
                _pages[i].EnableInClassList("hidden", i != tab);
                _tabs[i].EnableInClassList("set-tab-on", i == tab);
            }
        }

        private void RestoreDefaults()
        {
            if (_rebind != null) return;
            var tab = (SettingsTab)_tab;
            if (tab == SettingsTab.Display) HideConfirm();
            S.ResetTab(tab);
            if (tab == SettingsTab.Controls) actions.RemoveAllBindingOverrides();
            Changed();
            RefreshAll();
        }

        private void ApplyFont(GameSettings s)
        {
            if (dyslexiaFont == null) return;
            Root.style.unityFontDefinition = s.dyslexiaFont ? FontDefinition.FromFont(dyslexiaFont) : new StyleFontDefinition(StyleKeyword.Null);
        }

        // ---------- display mode and resolution ----------

        private void BuildResolutions()
        {
            _resolutions.Clear();
            foreach (var r in Screen.resolutions)
            {
                var size = new Vector2Int(r.width, r.height);
                if (!_resolutions.Contains(size)) _resolutions.Add(size);
            }
        }

        private List<string> ResolutionNames()
        {
            var names = new List<string> { "Native" };
            foreach (var r in _resolutions) names.Add($"{r.x} × {r.y}");
            return names;
        }

        private int ResolutionIndex()
        {
            if (S.resolutionWidth <= 0) return 0;
            return _resolutions.IndexOf(new Vector2Int(S.resolutionWidth, S.resolutionHeight)) + 1;
        }

        private void RememberDisplay()
        {
            if (_confirmUntil > 0f) return; // keep the last confirmed values while a question is open
            _modeBefore = S.windowMode;
            _resolutionBefore = new Vector2Int(S.resolutionWidth, S.resolutionHeight);
        }

        private void AskToKeep()
        {
            _confirmUntil = Time.unscaledTime + confirmSeconds;
            _confirm.RemoveFromClassList("hidden");
        }

        private void EndConfirm(bool keep)
        {
            if (!keep)
            {
                S.windowMode = _modeBefore;
                S.resolutionWidth = _resolutionBefore.x;
                S.resolutionHeight = _resolutionBefore.y;
                Changed();
                RefreshAll();
            }
            HideConfirm();
        }

        private void HideConfirm()
        {
            _confirmUntil = 0f;
            _confirm.AddToClassList("hidden");
        }

        // ---------- rebinding ----------

        private void SetUpBindButton(Button b)
        {
            // Name: bind-<Action>[-part] (keyboard / mouse) or pad-<Action>[-part] (gamepad); part = a side of a composite, e.g. Throttle-positive.
            string[] parts = b.name.Split('-');
            bool gamepad = parts[0] == "pad";
            var action = actions.FindActionMap("Lantern", true).FindAction(parts[1]);
            if (action == null) { b.SetEnabled(false); return; }
            string part = parts.Length > 2 ? parts[2] : "";
            string group = gamepad ? "Gamepad" : "Keyboard";
            for (int i = 0; i < action.bindings.Count; i++)
            {
                var binding = action.bindings[i];
                if (binding.isComposite || binding.groups == null || !binding.groups.Contains(group)) continue;
                if (part.Length > 0 && binding.name != part) continue;
                _bindButtons[b] = new Binding { action = action, index = i, gamepad = gamepad };
                b.clicked += () => StartRebind(b);
                return;
            }
            b.SetEnabled(false);
        }

        private void RefreshBindings()
        {
            foreach (var kv in _bindButtons)
                kv.Key.text = kv.Value.action.GetBindingDisplayString(kv.Value.index);
        }

        private void StartRebind(Button b)
        {
            if (_rebind != null) return;
            var binding = _bindButtons[b];
            var action = binding.action;
            string pathBefore = action.bindings[binding.index].effectivePath;
            b.text = binding.gamepad ? "Press a button… (Esc cancels)" : "Press a key… (Esc cancels)";
            bool wasEnabled = action.enabled;
            action.Disable();
            var op = action.PerformInteractiveRebinding(binding.index).WithCancelingThrough("<Keyboard>/escape");
            if (binding.gamepad) op.WithControlsHavingToMatchPath("<Gamepad>");
            else
            {
                // Keys and mouse buttons; never the left button (it clicked this row) or pointer movement.
                op.WithControlsHavingToMatchPath("<Keyboard>").WithControlsHavingToMatchPath("<Mouse>")
                    .WithControlsExcluding("<Mouse>/leftButton").WithControlsExcluding("<Mouse>/press")
                    .WithControlsExcluding("<Mouse>/position").WithControlsExcluding("<Mouse>/delta").WithControlsExcluding("<Mouse>/scroll");
            }
            _rebind = op.OnComplete(_ => FinishRebind(binding, pathBefore, wasEnabled, true))
                .OnCancel(_ => FinishRebind(binding, pathBefore, wasEnabled, false))
                .Start();
        }

        private void FinishRebind(Binding changed, string pathBefore, bool wasEnabled, bool saved)
        {
            _rebind.Dispose();
            _rebind = null;
            if (wasEnabled) changed.action.Enable();
            if (saved)
            {
                // A binding already in use is swapped: the other action gets the path this one had.
                string pathNow = changed.action.bindings[changed.index].effectivePath;
                foreach (var kv in _bindButtons)
                {
                    var other = kv.Value;
                    if (other.gamepad != changed.gamepad || (other.action == changed.action && other.index == changed.index)) continue;
                    if (other.action.bindings[other.index].effectivePath == pathNow) other.action.ApplyBindingOverride(other.index, pathBefore);
                }
                S.bindingOverrides = actions.SaveBindingOverridesAsJson();
                Changed();
            }
            RefreshBindings();
        }

        // ---------- open and close ----------

        private void Update()
        {
            if (_confirmUntil > 0f)
            {
                float left = _confirmUntil - Time.unscaledTime;
                if (left <= 0f) EndConfirm(false);
                else _confirmText.text = $"Keep these display settings? Going back in {Mathf.CeilToInt(left)} s.";
            }
            if (_back == null || _rebind != null || !_back.WasPressedThisFrame()) return;
            if (IsOpen) { Close(); return; }
            if (!inGame || session.Runner == null) return;
            var story = session.Story;
            if (composer != null && (composer.IsOpen || composer.ClosedFrame == Time.frameCount)) return;
            if (story != null && story.IsPlaying) return;
            Open();
        }

        public void Open()
        {
            _panel.RemoveFromClassList("hidden");
            RefreshAll();
            if (inGame) session.Runner?.Hold(this);
        }

        public void Close()
        {
            if (_confirmUntil > 0f) EndConfirm(false);
            _panel.AddToClassList("hidden");
            if (inGame) session.Runner?.Release(this);
        }

        private void QuitToTitle()
        {
            if (session.Runner != null) session.Runner.SaveNow();
            session.Runner?.Release(this);
            SceneManager.LoadScene(titleScene, LoadSceneMode.Single);
        }
    }
}
