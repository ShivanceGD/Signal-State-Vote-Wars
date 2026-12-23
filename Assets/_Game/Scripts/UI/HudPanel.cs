using SignalState.Boat;
using SignalState.Broadcast;
using SignalState.Core;
using SignalState.Regime;
using SignalState.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: the day HUD (day, time, Voice, Integrity, Heat, Awareness, fuel, boat state), the talk prompt, and the day-phase keys: talk (E) and end the day (N).</summary>
    /// <remarks>Usage: on the UI scene's UIDocument object, next to the other panels. Labels refresh 5 times a second, not every frame.</remarks>
    public class HudPanel : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset actions;

        private Label _day, _time, _act, _voice, _integrity, _heat, _awareness, _fuel, _boat, _message, _prompt, _objective;
        private InputAction _open, _endDay, _tea;
        private GadgetLauncher _gadgets;
        private float _nextRefresh, _messageUntil;
        private LanternBoatController _boatCtl;
        private BroadcastStation _station;
        private readonly System.Collections.Generic.Dictionary<int, int> _talkedDay = new System.Collections.Generic.Dictionary<int, int>();

        private void OnEnable()
        {
            var root = document.rootVisualElement;
            _day = root.Q<Label>("hud-day"); _time = root.Q<Label>("hud-time"); _act = root.Q<Label>("hud-act");
            _voice = root.Q<Label>("hud-voice"); _integrity = root.Q<Label>("hud-integrity"); _heat = root.Q<Label>("hud-heat");
            _awareness = root.Q<Label>("hud-awareness"); _fuel = root.Q<Label>("hud-fuel"); _boat = root.Q<Label>("hud-boat");
            _message = root.Q<Label>("hud-message");
            _prompt = root.Q<Label>("talk-prompt");
            _objective = root.Q<Label>("hud-objective");
            var map = actions.FindActionMap("Lantern", true);
            map.Enable();
            _open = map.FindAction("Interact", true);
            _endDay = map.FindAction("EndDay", true);
            _tea = map.FindAction("UseTea", true);
            session.WhenReady(r => { r.Captured += OnCaptured; r.Broadcasted += OnBroadcast; r.Towed += OnTowed; });
        }

        private void OnSalvage(int parts) => ShowMessage($"Salvage hauled aboard: +{parts} Parts.", 3.5f);
        private void OnReef() => ShowMessage("Scraped a reef! The Lantern lurches; the hull takes it and fuel is spent on repairs.", 4f);
        private void OnMine() => ShowMessage("A mine! The blast throws the Lantern back and opens her seams.", 5f);
        private void OnTowed() => ShowMessage("The hull has given out. A fishing boat takes the Lantern in tow; the day is lost.", 8f);

        private void OnDisable()
        {
            SignalState.Boat.SalvagePickup.Taken -= OnSalvage;
            SignalState.Boat.ReefHazard.Scraped -= OnReef;
            SignalState.Boat.SeaMine.Struck -= OnMine;
            if (session.Runner != null) { session.Runner.Captured -= OnCaptured; session.Runner.Broadcasted -= OnBroadcast; session.Runner.Towed -= OnTowed; }
        }

        public void ShowMessage(string text, float seconds = 6f)
        {
            _message.text = text;
            _messageUntil = Time.time + seconds;
        }

        private void OnCaptured(int days) => ShowMessage($"SEIZED. Wren is taken into custody for {days} day(s). The crew runs the War Room at 60%.", 10f);

        private void OnBroadcast(BroadcastResult r, Vector3 from, int district)
        {
            string df = r.lockdown ? " LOCKDOWN: the area is sealed for the day." : r.dfBoats == 2 ? " Two DF boats are coming." : r.dfBoats == 1 ? " A DF boat is heading this way." : "";
            string what = r.retracted ? $"Correction aired: the claim is out of the Fact Desk's file; {r.householdsReached} households heard it."
                : $"On air: {r.householdsReached} households heard it." + (r.claimsBuried > 0 ? $" Buried {r.claimsBuried} older claim(s) under the facts." : "");
            ShowMessage($"{what} Heat {r.heatAfter:0}.{df}");
        }

        private void FindBoat()
        {
            if (_boatCtl != null || session.PlayerBoat == null) return;
            _boatCtl = session.PlayerBoat.GetComponent<LanternBoatController>();
            _station = session.PlayerBoat.GetComponent<BroadcastStation>();
            _gadgets = session.PlayerBoat.GetComponent<GadgetLauncher>();
            if (_gadgets != null) _gadgets.Fired += msg => ShowMessage(msg, 4f);
            SignalState.Boat.SalvagePickup.Taken += OnSalvage;
            SignalState.Boat.ReefHazard.Scraped += OnReef;
            SignalState.Boat.SeaMine.Struck += OnMine;
        }

        private VisualElement _hudRoot;

        private void Update()
        {
            var runner = session.Runner;
            if (runner == null) return;
            FindBoat();
            var story = session.Story;
            bool storyBusy = story != null && (story.IsPlaying || story.EndedFrame == Time.frameCount);
            // Story scenes are full-screen moments: the HUD steps back while one plays.
            _hudRoot ??= document.rootVisualElement.Q("hud");
            if (_hudRoot != null) _hudRoot.style.display = story != null && story.IsPlaying ? DisplayStyle.None : DisplayStyle.Flex;
            if (!runner.IsNight && !runner.Paused && !runner.SliceFinished && !runner.CustodyDay && !storyBusy)
            {
                if (_open.WasPressedThisFrame()) Talk(runner);
                if (_endDay.WasPressedThisFrame()) runner.BeginNight();
                if (_tea.WasPressedThisFrame())
                    ShowMessage(runner.Campaign.UseTea() ? "Tea with honey: Voice +15." : "No Tea with honey left.", 3f);
            }
            if (Time.time >= _messageUntil) _message.text = "";
            if (Time.time < _nextRefresh) return;
            _nextRefresh = Time.time + 0.2f;
            Refresh(runner);
        }

        /// <summary>Purpose: the influencer whose flag house is within talking distance, if any.</summary>
        private Influencer NearbyInfluencer(Campaign camp)
        {
            if (_station == null) return null;
            var house = _station.NearestHouse(session.Tuning.boat.talkDistance, h => camp.State.influencers.Exists(i => i.household == h.HouseholdId));
            return house != null ? camp.State.influencers.Find(i => i.household == house.HouseholdId) : null;
        }

        private void Talk(CampaignRunner runner)
        {
            var camp = runner.Campaign;
            var inf = NearbyInfluencer(camp);
            if (inf == null) { ShowMessage("Nobody to talk to here. Sail up to a house with an amber flag.", 4f); return; }
            if (_talkedDay.TryGetValue(inf.id, out int day) && day == camp.State.day) { ShowMessage($"You already spoke with {inf.name} today.", 4f); return; }
            _talkedDay[inf.id] = camp.State.day;
            if (session.Story != null) { session.Story.TalkToInfluencer(inf.id); return; }
            // Grey-box stand-in for on-foot conversations (GDD §8): learn a local issue and a testimony, and try to win them over.
            var issue = camp.State.localIssues.Find(li => li.district == camp.State.households[inf.household].district && !li.discovered);
            if (issue != null) camp.DiscoverLocalIssue(issue.id);
            camp.GainEvidence(EvidenceKind.Testimony);
            bool won = camp.TryWinInfluencer(inf.id, out string why);
            runner.NotifyChanged();
            ShowMessage($"You talk with {inf.name}. " + (issue != null ? $"They tell you about {issue.name.ToLowerInvariant()} (new Issue card). " : "") + "You get a Testimony card. "
                        + (won ? "They'll speak up for Lantern Radio!" : inf.won ? "They're already with you." : why), 9f);
        }

        private void Refresh(CampaignRunner runner)
        {
            var near = runner.IsNight ? null : NearbyInfluencer(runner.Campaign);
            _prompt.EnableInClassList("hidden", near == null);
            if (near != null) _prompt.text = $"E: talk to {near.name}" + (near.won ? " (with you)" : "");
            var s = runner.Campaign.State;
            float hour = runner.DisplayHour;
            int h = Mathf.FloorToInt(hour), m = Mathf.FloorToInt((hour - h) * 60f);
            _objective.text = string.IsNullOrEmpty(s.objective) ? "" : "► " + s.objective;
            if (runner.SliceFinished)
            {
                // The build stops after its last playable day: don't announce a day and an act that can't be played.
                int last = runner.LastPlayableDay;
                _day.text = $"DAY {last}";
                _time.text = "END";
                _act.text = $"Act {Roman(CampaignClock.ActDistrict(runner.Campaign.Config, last) + 1)} is over · this build ends here";
            }
            else
            {
                _day.text = $"DAY {s.day}";
                _time.text = runner.IsNight ? "NIGHT" : $"{h:00}:{m:00}";
                _act.text = $"Act {Roman(runner.Campaign.Act)} · {s.districts[runner.Campaign.ActDistrict].name} · {s.electionDay - s.day} days to the vote";
            }
            _voice.text = $"Voice {s.voice:0}" + (runner.Campaign.Hoarse ? " (hoarse)" : "") + (s.shaken ? " (shaken)" : "") + (s.resources.teaWithHoney > 0 ? $" · tea ×{s.resources.teaWithHoney} (H)" : "");
            _integrity.text = $"Integrity {s.integrity:0}";
            int d = _station != null ? _station.DistrictIndex : 0;
            float anticipation = runner.Campaign.Anticipation(d);
            _heat.text = $"Heat {s.districts[d].heat:0}" + (s.districts[d].lockdown ? " LOCKDOWN" : "") + (anticipation > 1f ? $" · Anticipation ×{anticipation:0.0}" : "") + (s.wantedDays > 0 ? $" · WANTED {s.wantedDays}d" : "");
            _awareness.text = $"Awareness {s.awareness:0} ({runner.Campaign.Stance})";
            // Hull shows only when it matters (GDD §7.1).
            var boatConfig = runner.Campaign.Config.boat;
            _fuel.text = $"Fuel {s.resources.fuel:0}" + (s.boat.hull < boatConfig.hullMax ? $" · Hull {s.boat.hull:0}" + (runner.Campaign.Leaking ? " LEAKING" : "") : "");
            if (_boatCtl != null)
                _boat.text = $"{_boatCtl.DriveName} · sail {(_boatCtl.SailUp ? $"up ({_boatCtl.SailEfficiency * 100f:0}% wind)" : "down")} · speed {_boatCtl.Speed:0.0} · noise {_boatCtl.NoiseRadius:0} m"
                             + (s.custodyDaysLeft > 0 ? $" · in custody {s.custodyDaysLeft} day(s)" : "")
                             + (s.boat.aboard.Count > 0 ? " · crew: " + string.Join(", ", s.boat.aboard) : "")
                             + GadgetText();
        }

        private string GadgetText()
        {
            if (_gadgets == null || session.Runner == null) return "";
            var camp = session.Runner.Campaign;
            string text = "";
            for (int slot = 0; slot < 2; slot++)
            {
                var g = _gadgets.InSlot(slot);
                if (g != null) text += $" · [{slot + 1}] {GadgetLauncher.Name(g.Value)} ×{camp.GadgetUses(g.Value)}";
            }
            return text;
        }

        private static string Roman(int act) => act switch { 0 => "0", 1 => "I", 2 => "II", 3 => "III", 4 => "IV", _ => "V" };
    }
}
