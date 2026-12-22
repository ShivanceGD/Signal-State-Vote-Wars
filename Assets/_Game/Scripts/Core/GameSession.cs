using System;
using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: the shared handle that lets objects in different additive scenes (district, UI) reach the live <see cref="CampaignRunner"/> in the Core scene.</summary>
    /// <remarks>Usage: reference the single GameSession asset (Assets/_Game/Data/GameSession.asset) in a serialized field; use <see cref="Runner"/> or subscribe to <see cref="RunnerReady"/>.
    /// Notes: holds runtime-only references ([NonSerialized]); nothing is saved in the asset. Replaces static singletons (AGENTS.md §7).</remarks>
    [CreateAssetMenu(menuName = "Signal State/Game Session", fileName = "GameSession")]
    public class GameSession : ScriptableObject
    {
        [NonSerialized] private CampaignRunner _runner;
        [NonSerialized] private LensMode _lens;
        [NonSerialized] private GameObject _playerBoat;
        [NonSerialized] private readonly System.Collections.Generic.List<WorldLabel> _labels = new System.Collections.Generic.List<WorldLabel>();

        [Tooltip("Real-time tuning (day clock, boat, patrols, gadgets, air times). Linked once, on this asset.")]
        [SerializeField] private GameplayTuning tuning;
        [NonSerialized] private GameplayTuning _defaultTuning;
        /// <summary>The real-time tuning asset; the code defaults if none is linked (test scenes).</summary>
        public GameplayTuning Tuning => tuning != null ? tuning : _defaultTuning != null ? _defaultTuning : (_defaultTuning = CreateInstance<GameplayTuning>());

        public CampaignRunner Runner => _runner;
        public LensMode Lens => _lens;
        /// <summary>The player's boat (district scene), for the UI in another scene.</summary>
        public GameObject PlayerBoat => _playerBoat;

        /// <summary>Raised when the Core scene's runner has created or loaded the campaign.</summary>
        public event Action<CampaignRunner> RunnerReady;
        public event Action<LensMode> LensChanged;

        public void Register(CampaignRunner runner)
        {
            _runner = runner;
            RunnerReady?.Invoke(runner);
        }

        public void Unregister(CampaignRunner runner)
        {
            if (_runner == runner) _runner = null;
        }

        public void RegisterPlayerBoat(GameObject boat) => _playerBoat = boat;

        [NonSerialized] private GameSettings _settings;
        /// <summary>Player preferences, loaded from disk on first use.</summary>
        public GameSettings Settings => _settings ??= GameSettings.Load();
        public event Action<GameSettings> SettingsChanged;
        /// <summary>Purpose: write the settings to disk and tell listeners (UI scale, outlines, palettes, bindings).</summary>
        public void SaveSettings() { Settings.Save(); SettingsChanged?.Invoke(Settings); }

        /// <summary>Set by the title screen: continue the autosaved campaign instead of starting a new one.</summary>
        [NonSerialized] public bool ContinueRequested;

        [NonSerialized] private IStoryPlayer _story;
        /// <summary>The story player in the Core scene (Ink), or null in test scenes.</summary>
        public IStoryPlayer Story => _story;
        public void RegisterStory(IStoryPlayer story) => _story = story;

        /// <summary>World labels (seat names, influencer flags) currently in loaded scenes, for the UI overlay.</summary>
        public System.Collections.Generic.IReadOnlyList<WorldLabel> Labels => _labels;
        public event Action LabelsChanged;
        public void RegisterLabel(WorldLabel label) { if (!_labels.Contains(label)) { _labels.Add(label); LabelsChanged?.Invoke(); } }
        public void UnregisterLabel(WorldLabel label) { if (_labels.Remove(label)) LabelsChanged?.Invoke(); }

        public void SetLens(LensMode mode)
        {
            _lens = mode;
            LensChanged?.Invoke(mode);
        }

        /// <summary>Purpose: call <paramref name="action"/> now if the runner exists, otherwise when it arrives.</summary>
        public void WhenReady(Action<CampaignRunner> action)
        {
            if (_runner != null) action(_runner);
            else RunnerReady += action;
        }

        private void OnEnable() { _runner = null; _lens = LensMode.Off; _playerBoat = null; _labels.Clear(); }
    }
}
