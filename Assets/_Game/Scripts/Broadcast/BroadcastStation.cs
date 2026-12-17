using System;
using System.Collections.Generic;
using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Broadcast
{
    /// <summary>Purpose: the Lantern's radio studio: works out who can hear Wren from the boat's position and airs live broadcasts while the boat keeps sailing (GDD §6.1).</summary>
    /// <remarks>Usage: on the player boat. The radio-desk UI calls <see cref="Preview"/>, <see cref="StartAir"/> and <see cref="CancelAir"/>.
    /// Notes: a broadcast runs for <c>airSeconds</c> of real time; its effect lands when it ends, using the boat's position at that moment (stay in range!). Seizure or nightfall cuts it off with no effect.
    /// Range grows with relay towers in the district (proposed ×1.5). Draws the range ring and highlights houses in range.</remarks>
    public class BroadcastStation : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private HouseRegistry registry;
        [SerializeField] private DistrictInfo district;
        [Tooltip("Broadcast range in metres (grey-box value).")]
        [SerializeField] private float range = 90f;
        [SerializeField] private ParticleSystem waveRings;
        [Tooltip("Real seconds on air for Short / Standard / Long (pacing, not a GDD rule).")]
        [SerializeField] private float[] airSeconds = { 4f, 7f, 11f };
        [Header("Range ring")]
        [SerializeField] private LineRenderer rangeRing;
        [SerializeField] private Color ringColour = new Color(1f, 0.72f, 0.3f, 1f);
        [SerializeField, Range(0f, 1f)] private float idleRingAlpha = 0.18f;

        private readonly List<HouseView> _lit = new List<HouseView>();
        private float _nextHighlight, _airTimer, _airDuration;
        private CampaignRunner _runner;

        /// <summary>True while a broadcast is on air.</summary>
        public bool OnAir { get; private set; }
        /// <summary>0..1 through the current broadcast.</summary>
        public float AirProgress => OnAir && _airDuration > 0f ? Mathf.Clamp01(_airTimer / _airDuration) : 0f;
        public BroadcastPlan CurrentPlan { get; private set; }
        /// <summary>The last broadcast that went on air (for "repeat last").</summary>
        public BroadcastPlan LastPlan { get; private set; }
        /// <summary>Set by the radio desk while it is open: houses in range glow so the player sees who will hear.</summary>
        public bool ShowReach { get; set; }

        public event Action<BroadcastPlan> AirStarted;
        public event Action<BroadcastResult, List<HouseDelta>> AirEnded;
        public event Action<string> AirCancelled;

        public float Range
        {
            get
            {
                var runner = session != null ? session.Runner : null;
                bool relay = runner != null && district != null && runner.Campaign.State.districts[district.DistrictIndex].relays > 0;
                float r = relay ? range * 1.5f : range;
                // Transmitter module: +range per level (GDD §7.6).
                return runner != null ? r * runner.Campaign.RangeMultiplier : r;
            }
        }

        public int DistrictIndex => district != null ? district.DistrictIndex : 0;

        public void Configure(GameSession s, HouseRegistry r, DistrictInfo d) { session = s; registry = r; district = d; }

        private void OnEnable() { if (session != null) session.WhenReady(Bind); }

        private void OnDisable()
        {
            if (session != null) session.RunnerReady -= Bind;
            if (_runner != null) { _runner.Captured -= OnCaptured; _runner.NightStarted -= OnNight; }
            SetHighlights(null);
        }

        private void Bind(CampaignRunner runner)
        {
            _runner = runner;
            _runner.Captured += OnCaptured;
            _runner.NightStarted += OnNight;
        }

        private void OnCaptured(int _) => CancelAir("The broadcast was cut off: Wren was seized.");
        private void OnNight() => CancelAir("Curfew: the broadcast was cut off.");

        /// <summary>Purpose: the closest house within a distance (for talking to the people who live there).</summary>
        public HouseView NearestHouse(float maxDistance, Predicate<HouseView> filter = null)
        {
            HouseView best = null;
            float bestD = maxDistance * maxDistance;
            if (registry == null) return null;
            foreach (var h in registry.Houses)
            {
                if (h == null || (filter != null && !filter(h))) continue;
                float d = (h.transform.position - transform.position).sqrMagnitude;
                if (d < bestD) { bestD = d; best = h; }
            }
            return best;
        }

        public List<ReachEntry> CurrentReach() => registry != null ? registry.Reach(transform.position, Range) : new List<ReachEntry>();

        public (float min, float max)[] Preview(BroadcastPlan plan)
            => session.Runner.Campaign.Preview(plan, CurrentReach(), DistrictIndex);

        /// <summary>Purpose: go on air. The effect lands when the broadcast ends.</summary>
        /// <returns>An empty string if it started, otherwise why not (no Voice, lockdown, missing evidence…).</returns>
        public string StartAir(BroadcastPlan plan)
        {
            if (OnAir) return "Already on air.";
            if (session == null || session.Runner == null) return "No campaign running.";
            string reason = session.Runner.Campaign.CanBroadcast(plan, DistrictIndex);
            if (reason.Length > 0) return reason;
            CurrentPlan = plan;
            OnAir = true;
            _airTimer = 0f;
            _airDuration = airSeconds[Mathf.Clamp((int)plan.length, 0, airSeconds.Length - 1)];
            if (waveRings != null) { var main = waveRings.main; main.loop = true; waveRings.Play(); }
            AirStarted?.Invoke(plan);
            return "";
        }

        /// <summary>Purpose: stop the broadcast early with no effect (seizure, curfew, or the player pulls the plug).</summary>
        public void CancelAir(string why)
        {
            if (!OnAir) return;
            OnAir = false;
            StopRings();
            AirCancelled?.Invoke(why);
        }

        private void FinishAir()
        {
            OnAir = false;
            StopRings();
            var reach = CurrentReach();
            var households = session.Runner.Campaign.State.households;
            var before = new Dictionary<int, float>(reach.Count);
            foreach (var r in reach) before[r.household] = households[r.household].support;
            var result = session.Runner.Broadcast(CurrentPlan, reach, DistrictIndex, transform.position);
            var deltas = new List<HouseDelta>();
            if (result.success)
            {
                LastPlan = CurrentPlan;
                foreach (var house in registry.Houses)
                    if (house != null && before.TryGetValue(house.HouseholdId, out float b))
                        deltas.Add(new HouseDelta(house, households[house.HouseholdId].support - b));
            }
            AirEnded?.Invoke(result, deltas);
        }

        private void StopRings()
        {
            if (waveRings == null) return;
            var main = waveRings.main;
            main.loop = false;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (OnAir)
            {
                var runner = session.Runner;
                if (runner == null || runner.IsNight) CancelAir("Curfew: the broadcast was cut off.");
                else if (!runner.Paused)
                {
                    _airTimer += dt;
                    if (_airTimer >= _airDuration) FinishAir();
                }
            }
            DrawRing();
            if (Time.time >= _nextHighlight)
            {
                _nextHighlight = Time.time + 0.25f;
                SetHighlights(ShowReach || OnAir ? CurrentReach() : null);
            }
        }

        private void DrawRing()
        {
            if (rangeRing == null) return;
            bool show = session != null && session.Runner != null && !session.Runner.IsNight;
            rangeRing.enabled = show;
            if (!show) return;
            const int points = 72;
            if (rangeRing.positionCount != points) rangeRing.positionCount = points;
            float r = Range;
            for (int i = 0; i < points; i++)
            {
                float a = i / (float)points * Mathf.PI * 2f;
                rangeRing.SetPosition(i, new Vector3(Mathf.Cos(a) * r, 0.3f, Mathf.Sin(a) * r));
            }
            float alpha = OnAir ? 0.55f + 0.45f * Mathf.Sin(Time.time * 6f) : ShowReach ? 0.6f : idleRingAlpha;
            var c = ringColour; c.a = alpha;
            rangeRing.startColor = rangeRing.endColor = c;
            rangeRing.widthMultiplier = OnAir ? 1.2f : 0.6f;
        }

        private void SetHighlights(List<ReachEntry> reach)
        {
            foreach (var h in _lit) if (h != null) h.SetHighlight(0f);
            _lit.Clear();
            if (reach == null || registry == null) return;
            var clarity = new Dictionary<int, float>(reach.Count);
            foreach (var r in reach) clarity[r.household] = r.clarity;
            foreach (var h in registry.Houses)
            {
                if (h == null || !clarity.TryGetValue(h.HouseholdId, out float c)) continue;
                h.SetHighlight(c);
                _lit.Add(h);
            }
        }
    }
}
