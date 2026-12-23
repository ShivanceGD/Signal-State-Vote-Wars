using System.Collections.Generic;
using System.Text;
using SignalState.Broadcast;
using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: the radio desk: a strip at the bottom of the screen for picking issue, tone, length, evidence and voice cards, then going on air live while the boat keeps sailing (GDD §6.1).</summary>
    /// <remarks>Usage: B opens the desk, B again (or the button) goes on air; Q repeats the last broadcast without opening the desk; Esc closes. The clock never pauses.
    /// Notes: while the desk is open, houses in range glow (<see cref="BroadcastStation.ShowReach"/>). Card buttons are authored in GameUI.uxml; only discovered local issues and recorded voices are added at runtime.</remarks>
    public class ComposerPanel : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private GameSession session;
        [SerializeField] private HudPanel hud;
        [SerializeField] private InputActionAsset actions;

        private VisualElement _panel, _cards, _foot, _onAir, _onAirFill, _local, _voices, _voiceRow, _corrections, _correctRow;
        private Label _preview, _status, _onAirText;
        private readonly Dictionary<Issue, Button> _issueCards = new Dictionary<Issue, Button>();
        private readonly Dictionary<Tone, Button> _toneCards = new Dictionary<Tone, Button>();
        private readonly Button[] _lengthCards = new Button[3];
        private readonly Button[] _evidenceCards = new Button[4];
        private InputAction _broadcast, _repeat, _back;
        private BroadcastStation _station;
        private BroadcastPlan _plan = new BroadcastPlan();
        private float _nextPreview;

        /// <summary>True while the radio desk is open.</summary>
        public bool IsOpen => _panel != null && !_panel.ClassListContains("hidden");
        /// <summary>Frame on which the desk was last closed (so the same Esc press doesn't also open the pause menu).</summary>
        public int ClosedFrame { get; private set; } = -1;

        private void OnEnable()
        {
            var root = document.rootVisualElement;
            _panel = root.Q("composer");
            _cards = root.Q("cmp-cards");
            _foot = _panel.Q(className: "desk-foot");
            _onAir = root.Q("cmp-onair");
            _onAirFill = root.Q("cmp-onair-fill");
            _onAirText = root.Q<Label>("cmp-onair-text");
            _local = root.Q("cmp-local");
            _voices = root.Q("cmp-voices");
            _voiceRow = root.Q("voice-row");
            _corrections = root.Q("cmp-corrections");
            _correctRow = root.Q("correct-row");
            _preview = root.Q<Label>("cmp-preview");
            _status = root.Q<Label>("cmp-status");
            foreach (Issue i in System.Enum.GetValues(typeof(Issue)))
            {
                var b = root.Q<Button>("iss-" + i); var k = i;
                _issueCards[i] = b; b.clicked += () => { _plan.issue = k; _plan.localIssue = -1; Refresh(); };
            }
            foreach (Tone t in System.Enum.GetValues(typeof(Tone)))
            {
                var b = root.Q<Button>("tone-" + t); var k = t;
                _toneCards[t] = b; b.clicked += () => { _plan.tone = k; Refresh(); };
            }
            for (int i = 0; i < 3; i++)
            {
                var k = (BroadcastLength)i;
                _lengthCards[i] = root.Q<Button>("len-" + i);
                _lengthCards[i].clicked += () => { _plan.length = k; Refresh(); };
            }
            for (int i = 0; i < 4; i++)
            {
                var k = (EvidenceKind)i;
                _evidenceCards[i] = root.Q<Button>("ev-" + i);
                _evidenceCards[i].clicked += () => ToggleEvidence(k);
            }
            root.Q<Button>("cmp-air").clicked += Air;
            root.Q<Button>("cmp-cancel").clicked += Close;

            var map = actions.FindActionMap("Lantern", true);
            map.Enable();
            _broadcast = map.FindAction("Broadcast", true);
            _repeat = map.FindAction("RepeatBroadcast", true);
            _back = map.FindAction("Back", true);
        }

        private void OnDisable()
        {
            if (_station == null) return;
            _station.AirStarted -= OnAirStarted;
            _station.AirEnded -= OnAirEnded;
            _station.AirCancelled -= OnAirCancelled;
        }

        private bool FindStation()
        {
            if (_station != null) return true;
            if (session.PlayerBoat == null) return false;
            _station = session.PlayerBoat.GetComponent<BroadcastStation>();
            if (_station == null) return false;
            _station.AirStarted += OnAirStarted;
            _station.AirEnded += OnAirEnded;
            _station.AirCancelled += OnAirCancelled;
            return true;
        }

        private void Update()
        {
            var runner = session.Runner;
            if (runner == null || !FindStation()) return;
            bool canAct = !runner.IsNight && !runner.Paused && !runner.SliceFinished;
            if (canAct && _broadcast.WasPressedThisFrame())
            {
                if (_station.OnAir) hud.ShowMessage("Already on air.", 2f);
                else if (IsOpen) Air();
                else Open();
            }
            if (canAct && _repeat.WasPressedThisFrame()) Repeat();
            if (IsOpen && !_station.OnAir && _back.WasPressedThisFrame()) Close();
            if (runner.IsNight && IsOpen) Close();

            if (_station.OnAir)
            {
                _onAirFill.style.width = Length.Percent(_station.AirProgress * 100f);
                return;
            }
            if (IsOpen && Time.time >= _nextPreview) { _nextPreview = Time.time + 0.3f; UpdatePreview(); }
        }

        public void Open()
        {
            if (!FindStation() || _station.OnAir) return;
            var s = session.Runner.Campaign.State;
            _local.Clear();
            foreach (var li in s.localIssues)
            {
                if (!li.discovered || li.district != _station.DistrictIndex) continue;
                var id = li.id;
                var b = new Button(() => { _plan.localIssue = id; Refresh(); }) { text = li.name, name = "loc-" + id };
                b.AddToClassList("card"); b.AddToClassList("card-local");
                _local.Add(b);
            }
            _voices.Clear();
            int voices = 0;
            var wren = new Button(() => { _plan.voice = VoiceSource.Wren; _plan.influencer = -1; Refresh(); }) { text = "Wren", name = "voice-wren" };
            wren.AddToClassList("card"); _voices.Add(wren);
            foreach (var inf in s.influencers)
            {
                if (!inf.won || inf.arrested) continue;
                var id = inf.id;
                var b = new Button(() => { _plan.voice = VoiceSource.LocalInfluencer; _plan.influencer = id; Refresh(); }) { text = "Recorded: " + inf.name, name = "voice-" + id };
                b.AddToClassList("card"); _voices.Add(b);
                voices++;
            }
            // The Correction card for each claim still in the Fact Desk's file (GDD §6.4).
            _corrections.Clear();
            bool stillThere = false;
            foreach (var claim in s.claims)
            {
                if (!FactDesk.InFile(claim)) continue;
                int id = claim.id;
                if (id == _plan.correctionOf) stillThere = true;
                var b = new Button(() => { _plan.correctionOf = _plan.correctionOf == id ? -1 : id; Refresh(); })
                    { text = $"Retract the {claim.kind.ToString().ToLowerInvariant()} of day {claim.dayAired}", name = "fix-" + id };
                b.AddToClassList("card"); b.AddToClassList("card-local");
                _corrections.Add(b);
            }
            if (!stillThere) _plan.correctionOf = -1;
            _correctRow.EnableInClassList("hidden", _corrections.childCount == 0);
            _voiceRow.EnableInClassList("hidden", voices == 0);
            if (voices == 0) { _plan.voice = VoiceSource.Wren; _plan.influencer = -1; }
            _panel.RemoveFromClassList("hidden");
            ShowCards(true);
            _station.ShowReach = true;
            Refresh();
        }

        public void Close()
        {
            if (IsOpen) ClosedFrame = Time.frameCount;
            _panel.AddToClassList("hidden");
            if (_station != null) _station.ShowReach = false;
        }

        private void ToggleEvidence(EvidenceKind kind)
        {
            if (_plan.evidence.Contains(kind)) _plan.evidence.Remove(kind);
            else if (_plan.evidence.Count < 2) _plan.evidence.Add(kind);
            Refresh();
        }

        /// <summary>Purpose: redraw which cards are selected or available.</summary>
        private void Refresh()
        {
            var s = session.Runner.Campaign.State;
            // A correction is a Short broadcast that carries nothing else.
            if (_plan.correctionOf >= 0) { _plan.length = BroadcastLength.Short; _plan.evidence.Clear(); }
            foreach (var b in _corrections.Children()) b.EnableInClassList("card-on", b.name == "fix-" + _plan.correctionOf);
            foreach (var kv in _issueCards) kv.Value.EnableInClassList("card-on", _plan.localIssue < 0 && _plan.issue == kv.Key);
            foreach (var b in _local.Children()) b.EnableInClassList("card-on", b.name == "loc-" + _plan.localIssue);
            foreach (var kv in _toneCards) kv.Value.EnableInClassList("card-on", _plan.tone == kv.Key);
            for (int i = 0; i < 3; i++) _lengthCards[i].EnableInClassList("card-on", (int)_plan.length == i);
            string[] names = { "Fact", "Testimony", "Rumour", "Fabrication" };
            for (int i = 0; i < 4; i++)
            {
                int have = s.resources.evidence[i];
                var kind = (EvidenceKind)i;
                if (have == 0) _plan.evidence.Remove(kind);
                _evidenceCards[i].text = $"{names[i]} ×{have}";
                _evidenceCards[i].SetEnabled(have > 0);
                _evidenceCards[i].EnableInClassList("card-on", _plan.evidence.Contains(kind));
            }
            foreach (var b in _voices.Children())
                b.EnableInClassList("card-on", b.name == (_plan.influencer < 0 ? "voice-wren" : "voice-" + _plan.influencer));
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            if (_station == null || session.Runner == null) return;
            var c = session.Runner.Campaign;
            var s = c.State;
            string reason = c.CanBroadcast(_plan, _station.DistrictIndex);
            var b = c.Config.broadcast;
            _status.text = reason.Length > 0 ? reason : _plan.correctionOf >= 0 ? "Correction: the claim leaves the Fact Desk's file. Homes in range give back what it won; Integrity rises."
                : (_plan.OnlyTrueClaims ? "" : "Unverified claims: the Fact Desk may check them.");
            var reach = _station.CurrentReach();
            var preview = _station.Preview(_plan);
            var sb = new StringBuilder();
            sb.Append(reach.Count == 0 ? "No houses in range: sail closer to a town. " : $"Reaches {reach.Count} homes. ");
            for (int i = 0; i < preview.Length; i++)
            {
                if (preview[i].max <= 0.05f && preview[i].min >= -0.05f) continue;
                sb.Append($"{s.constituencies[i].name} {preview[i].min:+0.0;-0.0} to {preview[i].max:+0.0;-0.0} · ");
            }
            sb.Append($"Costs {b.voiceCost[(int)_plan.length]:0} Voice, +{b.heat[(int)_plan.length]:0} Heat.");
            _preview.text = sb.ToString();
        }

        private static BroadcastPlan Copy(BroadcastPlan p) => new BroadcastPlan
        {
            issue = p.issue, localIssue = p.localIssue, tone = p.tone, evidence = new List<EvidenceKind>(p.evidence),
            voice = p.voice, influencer = p.influencer, length = p.length, correctionOf = p.correctionOf,
        };

        private void Air()
        {
            if (_station == null) return;
            var plan = Copy(_plan);
            plan.text = plan.correctionOf >= 0 ? "a correction" : $"{plan.tone} words on {(plan.localIssue >= 0 ? "a local issue" : plan.issue.ToString())}";
            string reason = _station.StartAir(plan);
            if (reason.Length > 0) { _status.text = reason; return; }
        }

        private void Repeat()
        {
            if (_station.OnAir) { hud.ShowMessage("Already on air.", 2f); return; }
            if (_station.LastPlan == null) { hud.ShowMessage("Nothing to repeat yet: press B to open the radio desk.", 3f); return; }
            string reason = _station.StartAir(Copy(_station.LastPlan));
            if (reason.Length > 0) hud.ShowMessage("Can't repeat: " + reason, 4f);
        }

        private void ShowCards(bool show)
        {
            _cards.EnableInClassList("hidden", !show);
            _foot.EnableInClassList("hidden", !show);
            _onAir.EnableInClassList("hidden", show);
        }

        private void OnAirStarted(BroadcastPlan plan)
        {
            _panel.RemoveFromClassList("hidden");
            ShowCards(false);
            _status.text = "";
            _onAirText.text = plan.correctionOf >= 0 ? "ON AIR · A correction. Keep the homes that heard the claim inside the ring until it ends." : $"ON AIR · {plan.tone} · {(plan.localIssue >= 0 ? "local issue" : plan.issue.ToString())} · {plan.length}. Keep houses inside the ring until it ends.";
        }

        private void OnAirEnded(BroadcastResult result, List<HouseDelta> deltas) => Close();

        private void OnAirCancelled(string why)
        {
            Close();
            hud.ShowMessage(why, 5f);
        }
    }
}
