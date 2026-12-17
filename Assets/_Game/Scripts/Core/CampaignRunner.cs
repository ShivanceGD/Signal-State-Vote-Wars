using System;
using System.Collections.Generic;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: runs the campaign in play: owns the <see cref="Simulation.Campaign"/>, the day clock (06:00–21:00), the night, custody skips and dawn autosaves.</summary>
    /// <remarks>Usage: one in the Core scene, linked to the GameSession asset. Gameplay and UI call <see cref="Broadcast"/>, <see cref="Capture"/>, <see cref="BeginNight"/> and <see cref="EndNight"/> and listen to the events.
    /// Notes: all rules live in the simulation; this class only adds real time and events.</remarks>
    public class CampaignRunner : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private SimConfigAsset configAsset;
        [SerializeField] private long seed = 1948;
        [Tooltip("Continue from the autosave if there is one.")]
        [SerializeField] private bool loadAutosave;
        [Tooltip("Real minutes for one in-game day (06:00–21:00). GDD §3.2: 10–15.")]
        [SerializeField] private float realMinutesPerDay = 12f;
        [SerializeField] private float dayStartHour = 6f;
        [SerializeField] private float curfewHour = 21f;
        [SerializeField] private string autosaveSlot = "autosave";
        [Tooltip("Grey-box slice: the last day that can be played (Act I ends on Day 14).")]
        [SerializeField] private int lastPlayableDay = 14;

        public Campaign Campaign { get; private set; }
        public float Hour { get; private set; }
        public bool IsNight { get; private set; }
        /// <summary>True while a full-screen panel (Composer, War Room) holds the clock.</summary>
        public bool Paused { get; set; }
        public bool SliceFinished => Campaign != null && Campaign.State.day > lastPlayableDay;
        public NightReport LastNight { get; private set; }

        /// <summary>Raised after any change to the campaign state (houses, HUD and lens refresh on it).</summary>
        public event Action Changed;
        public event Action<BroadcastResult, Vector3, int> Broadcasted;
        public event Action NightStarted;
        public event Action<NightReport> Dawned;
        public event Action<int> Captured;

        private void Awake()
        {
            var config = configAsset != null ? configAsset.CreateRuntimeCopy() : SimConfig.CreateDefault();
            if (loadAutosave && SaveSystem.TryLoad(autosaveSlot, out var state)) Campaign = new Campaign(config, state);
            else Campaign = Campaign.New(config, (ulong)seed);
            Hour = dayStartHour;
            if (session != null) session.Register(this);
        }

        private void OnDestroy()
        {
            if (session != null) session.Unregister(this);
        }

        private void Update()
        {
            if (IsNight || Paused || SliceFinished) return;
            Hour += Time.deltaTime * (curfewHour - dayStartHour) / (realMinutesPerDay * 60f);
            if (Hour >= curfewHour) BeginNight();
        }

        /// <summary>Purpose: air a broadcast from a world position and raise events (Heat makes DF boats react).</summary>
        public BroadcastResult Broadcast(BroadcastPlan plan, IReadOnlyList<ReachEntry> reach, int district, Vector3 from)
        {
            var result = Campaign.Broadcast(plan, reach, district);
            if (result.success)
            {
                Broadcasted?.Invoke(result, from, district);
                Changed?.Invoke();
            }
            return result;
        }

        /// <summary>Purpose: a patrol seized the Lantern: custody starts and the day ends (GDD §7.3, §10.6).</summary>
        public void Capture()
        {
            if (IsNight) return;
            int days = Campaign.Capture();
            Captured?.Invoke(days);
            BeginNight();
        }

        /// <summary>Purpose: curfew: the day phase ends and the War Room opens.</summary>
        public void BeginNight()
        {
            if (IsNight) return;
            IsNight = true;
            Hour = curfewHour;
            NightStarted?.Invoke();
            Changed?.Invoke();
        }

        /// <summary>Purpose: after the War Room: the regime turn, the overnight simulation and dawn. Skips custody days (P0: custody is not playable yet).</summary>
        public NightReport EndNight()
        {
            var report = Campaign.EndDay();
            while (Campaign.InCustody && !SliceFinished)
            {
                var more = Campaign.EndDay();
                report.telegrams.AddRange(more.telegrams);
                report.regimeMoves.AddRange(more.regimeMoves);
                report.claimsExposed += more.claimsExposed;
                if (more.newspaper != null) { report.newspaper = more.newspaper; report.newspaperSeats = more.newspaperSeats; }
            }
            LastNight = report;
            IsNight = false;
            Hour = dayStartHour;
            SaveSystem.Save(Campaign.State, autosaveSlot);
            Dawned?.Invoke(report);
            Changed?.Invoke();
            return report;
        }

        /// <summary>Purpose: tell listeners the campaign changed outside a broadcast (War Room orders, influencers).</summary>
        public void NotifyChanged() => Changed?.Invoke();
    }
}
