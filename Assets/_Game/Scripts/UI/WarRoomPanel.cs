using System.Collections.Generic;
using System.Text;
using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: the grey-box War Room night: spend Action Points on crew orders, end the night, read the regime's telegrams, then the Sunday newspaper and the Day 14 summary (GDD §9, §10.2).</summary>
    /// <remarks>Usage: opens itself when the runner's night starts. Buttons are authored in GameUI.uxml and named "wr-&lt;WarRoomActionKind&gt;".</remarks>
    public class WarRoomPanel : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private GameSession session;

        private VisualElement _panel, _paper;
        private Label _title, _ap, _log, _telegrams, _paperTitle, _paperBody;
        private DropdownField _seat;
        private Button _end;
        private bool _dawnShown;
        private NightReport _report;
        private readonly StringBuilder _crew = new StringBuilder();
        private WorkshopSection _workshop;

        private void OnEnable()
        {
            var root = document.rootVisualElement;
            _panel = root.Q("warroom"); _paper = root.Q("paper");
            _title = root.Q<Label>("wr-title"); _ap = root.Q<Label>("wr-ap"); _log = root.Q<Label>("wr-log"); _telegrams = root.Q<Label>("wr-telegrams");
            _paperTitle = root.Q<Label>("paper-title"); _paperBody = root.Q<Label>("paper-body");
            _seat = root.Q<DropdownField>("wr-seat");
            _end = root.Q<Button>("wr-end");
            _end.clicked += EndOrDawn;
            root.Q<Button>("paper-close").clicked += ClosePaper;
            foreach (WarRoomActionKind kind in System.Enum.GetValues(typeof(WarRoomActionKind)))
            {
                var button = root.Q<Button>("wr-" + kind);
                if (button == null) continue;
                var k = kind;
                button.clicked += () => Order(k);
            }
            _workshop = new WorkshopSection(root, session, UpdateAp);
            session.WhenReady(r =>
            {
                r.NightStarted += RequestOpen;
                // Continue from a save made after the last playable day: no night will come to open the summary, so show it now.
                if (r.SliceFinished) _summaryPending = true;
            });
        }

        private void OnDisable()
        {
            if (session.Runner != null) session.Runner.NightStarted -= RequestOpen;
        }

        private Campaign Camp => session.Runner.Campaign;

        private bool _openPending;
        private bool _summaryPending;

        // Night story scenes (gambit clues, the refit, the Act I ending) play first; the War Room opens once they end.
        private void RequestOpen() => _openPending = true;

        private void Update()
        {
            if (!_openPending && !_summaryPending) return;
            var story = session.Story;
            if (story != null && (story.IsPlaying || story.EndedFrame == Time.frameCount)) return;
            if (_summaryPending)
            {
                _summaryPending = false;
                if (session.Runner != null && session.Runner.SliceFinished) ShowSummary();
            }
            if (!_openPending) return;
            _openPending = false;
            if (session.Runner != null && session.Runner.IsNight) Open();
        }

        private void Open()
        {
            var s = Camp.State;
            var seats = new List<string>();
            int district = Camp.ActDistrict;
            foreach (var c in s.constituencies) if (c.district == district) seats.Add(c.name);
            _seat.choices = seats;
            if (_seat.index < 0 || _seat.index >= seats.Count) _seat.index = 0;
            _crew.Clear();
            _telegrams.text = "";
            _title.text = $"THE WAR ROOM · NIGHT OF DAY {s.day}" + (Camp.InCustody ? " · WREN IN CUSTODY (crew on autopilot)" : "");
            _end.text = "END THE NIGHT";
            _dawnShown = false;
            _log.text = "";
            UpdateAp();
            _workshop.Refresh();
            _panel.RemoveFromClassList("hidden");
        }

        private int SeatId
        {
            get
            {
                string name = _seat.value;
                return Camp.State.constituencies.FindIndex(c => c.name == name);
            }
        }

        private void Order(WarRoomActionKind kind)
        {
            if (_dawnShown) return;
            int seat = SeatId;
            var s = Camp.State;
            var order = new WarRoomOrder { kind = kind, constituency = seat, district = seat >= 0 ? s.constituencies[seat].district : Camp.ActDistrict };
            if (kind == WarRoomActionKind.ProtectInfluencer || kind == WarRoomActionKind.FreePrisoner)
            {
                var inf = s.influencers.Find(i => i.constituency == seat);
                order.influencer = inf != null ? inf.id : -1;
                if (kind == WarRoomActionKind.FreePrisoner && (inf == null || !inf.arrested)) order.influencer = -1;
            }
            var outcome = Camp.Order(order);
            _crew.AppendLine((outcome.success ? "• " : "✗ ") + outcome.message);
            _log.text = _crew.ToString();
            session.Runner.NotifyChanged();
            UpdateAp();
        }

        private void UpdateAp()
        {
            var r = Camp.State.resources;
            _ap.text = $"Action Points: {Camp.ActionPoints}   Paper {r.paper} · Parts {r.parts} · Funds {r.funds} · Volunteers {r.volunteers} · Watchers {r.pollWatchersUnassigned}";
        }

        private void EndOrDawn()
        {
            if (!_dawnShown)
            {
                _report = session.Runner.EndNight();
                var sb = new StringBuilder();
                foreach (var t in _report.telegrams) sb.AppendLine("▪ " + t);
                if (_report.claimsExposed > 0) sb.AppendLine($"▪ {_report.claimsExposed} Lantern claim(s) exposed. Integrity falls.");
                _telegrams.text = sb.ToString();
                _end.text = "DAWN";
                _dawnShown = true;
                return;
            }
            _panel.AddToClassList("hidden");
            if (session.Runner.SliceFinished) ShowSummary();
            else if (_report != null && _report.newspaper != null) ShowNewspaper(_report);
        }

        private void ShowNewspaper(NightReport report)
        {
            var s = Camp.State;
            var sb = new StringBuilder();
            sb.AppendLine($"SUNDAY, DAY {s.day}. Projected Lantern seats: {report.newspaperSeats} of {s.constituencies.Count} (±{Camp.Config.election.pollMargin:0} points)");
            sb.AppendLine();
            foreach (var row in report.newspaper)
                sb.AppendLine($"{s.constituencies[row.constituency].name,-22} Lantern {row.lanternShare,3:0}%  {(row.LanternAhead ? "LANTERN AHEAD" : "Iron Tide")}");
            sb.AppendLine();
            foreach (var t in report.telegrams) if (t.StartsWith("FACT DESK")) sb.AppendLine("HEADLINE: " + t.Substring(11));
            // Quote Echo (GDD §6.7): what the island thinks the Lantern said, mutations and all.
            int shown = 0;
            for (int i = s.quotes.Count - 1; i >= 0 && shown < 3; i--, shown++)
            {
                var q = s.quotes[i];
                if (shown == 0) { sb.AppendLine(); sb.AppendLine("OVERHEARD ON THE QUAYS"); }
                sb.AppendLine($"\"{q.text}\"" + (q.corrected ? "  (corrected on air)" : q.mutations > 0 ? "  (garbled in the retelling)" : ""));
            }
            _paperTitle.text = "THE ISLES GAZETTE";
            _paperBody.text = sb.ToString();
            _paper.RemoveFromClassList("hidden");
            session.Runner.Hold(this);
        }

        private void ShowSummary()
        {
            var c = Camp;
            var s = c.State;
            var sb = new StringBuilder();
            sb.AppendLine("Act I is over. This is where this build ends.");
            sb.AppendLine();
            // The district the act was played in, taken from the campaign (not fixed to the first district).
            int district = Mathf.Clamp(CampaignClock.ActDistrict(c.Config, session.Runner.LastPlayableDay), 0, s.districts.Count - 1); // the act that just ended, not the one the calendar has moved on to
            int seats = 0, total = 0;
            foreach (var con in s.constituencies)
            {
                if (con.district != district) continue;
                total++;
                float share = ElectionSystem.ExpectedShare(s, c.Config, con.id);
                if (share > 50f) seats++;
                var inf = s.influencers[con.id];
                sb.AppendLine($"{con.name,-18} expected Lantern share {share:0}% · avg Support {c.AverageSupport(con.id):+0;-0} · influencer {(inf.won ? (inf.arrested ? "won, arrested" : "won") : "not won")}");
            }
            sb.AppendLine();
            sb.AppendLine($"{s.districts[district].name} seats leaning Lantern: {seats} of {total}.");
            sb.AppendLine($"Integrity {s.integrity:0} · Awareness {s.awareness:0} ({c.Stance}) · captures {s.captures} · Fuel {s.resources.fuel:0}");
            sb.AppendLine();
            sb.AppendLine("Playtest questions: was the broadcast and War Room loop fun? Can you explain why a seat moved?");
            _paperTitle.text = "DAY 14 · END OF ACT I";
            _paperBody.text = sb.ToString();
            _paper.RemoveFromClassList("hidden");
        }

        private void ClosePaper()
        {
            _paper.AddToClassList("hidden");
            if (!session.Runner.SliceFinished) session.Runner.Release(this);
        }
    }
}
