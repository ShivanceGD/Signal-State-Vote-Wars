using System;
using System.Collections.Generic;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: runs the campaign in play: owns the <see cref="Simulation.Campaign"/>, the day clock (06:00–21:00), the night, custody skips and dawn autosaves.</summary>
    /// <remarks>Usage: one in the Core scene, linked to the GameSession asset. Gameplay and UI call <see cref="Broadcast"/>, <see cref="Capture"/>, <see cref="BeginNight"/> and <see cref="EndNight"/> and listen to the events.
    /// Notes: all rules live in the simulation; this class only adds real time and events. Saves: dawn autosave in <see cref="EndNight"/>, and <see cref="SaveNow"/> when the player quits part-way through a day.</remarks>
    public class CampaignRunner : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private SimConfigAsset configAsset;
        [SerializeField] private long seed = 1948;
        [Tooltip("Continue from the autosave if there is one.")]
        [SerializeField] private bool loadAutosave;
        [SerializeField] private string autosaveSlot = "autosave";

        private GameplayTuning.DayTuning Day => _day ??= (session != null ? session.Tuning : ScriptableObject.CreateInstance<GameplayTuning>()).day;
        private GameplayTuning.DayTuning _day;

        public Campaign Campaign { get; private set; }
        public float Hour { get; private set; }
        public bool IsNight { get; private set; }
        /// <summary>True while anything holds the clock (War Room, dialogue, menus, focus loss). See <see cref="Hold"/>.</summary>
        public bool Paused => _holds.Count > 0;
        /// <summary>Hour shown by the lighting; a story scene can override it (e.g. the night Prologue).</summary>
        public float DisplayHour => IsNight ? 23f : HourOverride >= 0f ? HourOverride : Hour;
        /// <summary>−1 = follow the clock. Set by the story for scenes at another time of day.</summary>
        public float HourOverride { get; set; } = -1f;
        /// <summary>Fog end distance forced by a set piece (the fog chase), or −1 for the normal fog.</summary>
        public float FogOverride { get; set; } = -1f;
        /// <summary>True on a day Wren spends in custody (GDD §10.6): the boat is idle and the day is played in the cell.</summary>
        public bool CustodyDay => Campaign != null && Campaign.InCustody && !IsNight;
        private readonly HashSet<object> _holds = new HashSet<object>();
        public bool SliceFinished => Campaign != null && Campaign.State.day > Day.lastPlayableDay;
        /// <summary>The last day this build can play; the HUD shows it once the slice has ended.</summary>
        public int LastPlayableDay => Day.lastPlayableDay;
        public NightReport LastNight { get; private set; }
        /// <summary>The simulation district the Lantern is in (set by the district scene's boat), or −1. Heat cools more slowly there (GDD §6.5).</summary>
        public int PresentDistrict { get; set; } = -1;
        private float _heatNotice;

        /// <summary>Raised after any change to the campaign state (houses, HUD and lens refresh on it).</summary>
        public event Action Changed;
        public event Action<BroadcastResult, Vector3, int> Broadcasted;
        public event Action NightStarted;
        public event Action<NightReport> Dawned;
        public event Action<int> Captured;
        /// <summary>Raised at dawn of each custody day, after <see cref="Dawned"/>.</summary>
        public event Action CustodyDawn;

        /// <summary>Purpose: stop the clock and the boat until <see cref="Release"/> is called with the same key.</summary>
        /// <remarks>Notes: several holders can pause at once (the War Room and a dialogue, say); the clock runs again when all have released.</remarks>
        public void Hold(object key) { if (key != null) _holds.Add(key); }
        public void Release(object key) { if (key != null) _holds.Remove(key); }

        private void OnApplicationFocus(bool focused)
        {
            // GDD §15: the game pauses when the window loses focus (players only; the Editor keeps running for tools).
            if (Application.isEditor || session == null || !session.Settings.pauseOnFocusLoss) return;
            if (focused) Release(_focusKey); else Hold(_focusKey);
        }

        private readonly object _focusKey = new object();

        private void Awake()
        {
            var config = configAsset != null ? configAsset.CreateRuntimeCopy() : SimConfig.CreateDefault();
            if ((loadAutosave || (session != null && session.ContinueRequested)) && SaveSystem.TryLoad(autosaveSlot, out var state)) Campaign = new Campaign(config, state);
            else Campaign = Campaign.New(config, (ulong)seed);
            // A save made part-way through a day resumes at its hour; a save made at night resumes at curfew, so the night starts again at once.
            Hour = Campaign.State.clockHour >= Day.dayStartHour ? Mathf.Min(Campaign.State.clockHour, Day.curfewHour) : Day.dayStartHour;
            if (session != null) session.Register(this);
        }

        private void OnDestroy()
        {
            if (session != null) session.Unregister(this);
        }

        private void Update()
        {
            if (IsNight || Paused || SliceFinished) return;
            Hour += Time.deltaTime * (Day.curfewHour - Day.dayStartHour) / (Day.realMinutesPerDay * 60f);
            Campaign.CoolHeat(Time.deltaTime, PresentDistrict);
            // The HUD's Heat reading follows the cooling about once a second, not every frame.
            if ((_heatNotice += Time.deltaTime) >= 1f) { _heatNotice = 0f; if (AnyHeat()) Changed?.Invoke(); }
            if (Hour >= Day.curfewHour) BeginNight();
        }

        private bool AnyHeat()
        {
            foreach (var d in Campaign.State.districts) if (d.heat > 0f) return true;
            return false;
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
            if (IsNight || Campaign.InCustody) return;
            int days = Campaign.Capture();
            Captured?.Invoke(days);
            BeginNight();
        }

        /// <summary>Raised when the hull gives out and the Lantern is towed home (GDD §7.1).</summary>
        public event Action Towed;

        /// <summary>Purpose: the hull is at 0 (GDD §7.1): the boat does not sink; it is towed home, which costs the rest of the day.</summary>
        public void TowHome()
        {
            if (IsNight || Campaign.InCustody) return;
            Campaign.State.log.Add("The Lantern's hull gave out. A fishing boat towed her home; the day was lost.");
            Towed?.Invoke();
            BeginNight();
        }

        /// <summary>Purpose: curfew: the day phase ends and the War Room opens.</summary>
        public void BeginNight()
        {
            if (IsNight) return;
            IsNight = true;
            Hour = Day.curfewHour;
            NightStarted?.Invoke();
            Changed?.Invoke();
        }

        /// <summary>Purpose: after the War Room: the regime turn, the overnight simulation and dawn.</summary>
        /// <remarks>Notes: on a custody day the day is played in the cell (<see cref="CustodyDawn"/>); call <see cref="BeginNight"/> when that scene ends.</remarks>
        public NightReport EndNight()
        {
            var report = Campaign.EndDay();
            LastNight = report;
            IsNight = false;
            Hour = Day.dayStartHour;
            Campaign.State.clockHour = -1f;       // a dawn save: the day starts at its normal hour, at the safehouse
            Campaign.State.hasBoatPose = false;
            SaveSystem.Save(Campaign.State, autosaveSlot);
            Dawned?.Invoke(report);
            Changed?.Invoke();
            if (CustodyDay && !SliceFinished) CustodyDawn?.Invoke();
            return report;
        }

        /// <summary>Purpose: save part-way through a day (quit to title): the hour and where the Lantern is go into the save, so Continue resumes there.</summary>
        /// <remarks>Notes: at night the hour is curfew, so Continue reopens the War Room with the orders already given. After the slice has ended nothing about the day is stored.</remarks>
        public void SaveNow()
        {
            var s = Campaign.State;
            bool midDay = !SliceFinished;
            s.clockHour = midDay ? (IsNight ? Day.curfewHour : Hour) : -1f;
            var boat = session != null ? session.PlayerBoat : null;
            s.hasBoatPose = midDay && boat != null && !CustodyDay;
            if (s.hasBoatPose)
            {
                s.boatX = boat.transform.position.x;
                s.boatZ = boat.transform.position.z;
                s.boatHeading = boat.transform.eulerAngles.y;
            }
            if (session != null && session.Story != null) session.Story.WriteSave();
            SaveSystem.Save(s, autosaveSlot);
        }

        /// <summary>Purpose: tell listeners the campaign changed outside a broadcast (War Room orders, influencers).</summary>
        public void NotifyChanged() => Changed?.Invoke();
    }
}
