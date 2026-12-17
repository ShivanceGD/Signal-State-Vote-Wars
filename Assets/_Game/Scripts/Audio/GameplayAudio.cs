using System.Collections.Generic;
using SignalState.Boat;
using SignalState.Broadcast;
using SignalState.Core;
using SignalState.Narrative;
using SignalState.Regime;
using UnityEngine;

namespace SignalState.Audio
{
    /// <summary>Purpose: the sound of play between story scenes: adaptive music (day sailing, patrol chase, night, cell), sea ambience by time of day, the Lantern's engine, and event sounds (on air, sign-off, salvage, reef, gadgets, patrol alert).</summary>
    /// <remarks>Usage: one in the Core scene (placed by the P1 builder). Finds the boat and patrols through <see cref="GameSession"/> once the district loads. Stays quiet while <see cref="StoryAudio"/> plays a story music cue.
    /// Notes: levels follow <see cref="GameSettings"/> volumes; AUDIO_DIRECTION §3.3 (music by act), §6 (sea), §7.3 (threat audio).</remarks>
    public class GameplayAudio : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private StoryAudio storyAudio;
        [Tooltip("Clips are looked up here by id, so re-linking audio never touches the scene.")]
        [SerializeField] private AudioCueLibrary cues;
        [Header("Cue ids")]
        [SerializeField] private string exploreDay = "explore_day";
        [SerializeField] private string patrolChase = "patrol_chase";
        [SerializeField] private string night = "lighthouse_night";
        [SerializeField] private string cell = "cell_night";
        [SerializeField] private string seaDay = "sea_day";
        [SerializeField] private string seaNight = "sea_night";
        [SerializeField] private string engineLoop = "boat_engine";
        [SerializeField] private string onAir = "mic_key", airEnd = "air_end", salvage = "salvage_pickup", reef = "reef_scrape", decoy = "decoy_deploy", jammer = "jammer", patrolAlert = "patrol_alert";
        [Header("Mix")]
        [SerializeField] private float musicLevel = 0.6f;
        [SerializeField] private float ambienceLevel = 0.5f;
        [SerializeField] private float engineLevel = 0.35f;
        [SerializeField] private float fadeSeconds = 2.5f;

        private AudioSource _musicA, _musicB, _seaA, _seaB, _engine, _fx;
        private bool _musicFlip, _seaFlip;
        private AudioClip _musicWanted, _seaWanted;
        private LanternBoatController _boat;
        private BroadcastStation _station;
        private GadgetLauncher _gadgets;
        private readonly List<PatrolAI> _patrols = new List<PatrolAI>();
        private bool _wasChased;

        private void Awake()
        {
            _musicA = Source(true); _musicB = Source(true);
            _seaA = Source(true); _seaB = Source(true);
            _engine = Source(true);
            _fx = Source(false);
        }

        // Audio sources are runtime plumbing for this component, not scene layout.
        private AudioSource Source(bool loop)
        {
            var a = gameObject.AddComponent<AudioSource>();
            a.playOnAwake = false; a.loop = loop; a.spatialBlend = 0f; a.volume = 0f;
            return a;
        }

        private void OnEnable()
        {
            SalvagePickup.Taken += OnSalvage;
            ReefHazard.Scraped += OnReef;
        }

        private void OnDisable()
        {
            SalvagePickup.Taken -= OnSalvage;
            ReefHazard.Scraped -= OnReef;
            if (_station != null) { _station.AirStarted -= OnAirStarted; _station.AirEnded -= OnAirEnded; }
            if (_gadgets != null) _gadgets.Fired -= OnGadget;
        }

        private void Bind()
        {
            _boat = session.PlayerBoat.GetComponent<LanternBoatController>();
            _station = session.PlayerBoat.GetComponent<BroadcastStation>();
            _gadgets = session.PlayerBoat.GetComponent<GadgetLauncher>();
            if (_station != null) { _station.AirStarted += OnAirStarted; _station.AirEnded += OnAirEnded; }
            if (_gadgets != null) _gadgets.Fired += OnGadget;
            _patrols.Clear();
            _patrols.AddRange(FindObjectsByType<PatrolAI>(FindObjectsInactive.Include, FindObjectsSortMode.None));
            var engine = Clip(engineLoop);
            if (engine != null) { _engine.clip = engine; _engine.Play(); }
        }

        private void Update()
        {
            var runner = session.Runner;
            if (runner == null) return;
            if (_boat == null && session.PlayerBoat != null) Bind();
            var s = session.Settings;
            float step = Time.unscaledDeltaTime / Mathf.Max(0.05f, fadeSeconds);

            bool chased = false;
            foreach (var p in _patrols) if (p != null && p.isActiveAndEnabled && p.State == PatrolState.Chase) { chased = true; break; }
            if (chased && !_wasChased) Play(Clip(patrolAlert), 0.8f);
            _wasChased = chased;

            bool storyMusic = storyAudio != null && storyAudio.MusicActive;
            AudioClip want = storyMusic ? null
                : runner.Campaign.InCustody ? Clip(cell)
                : chased ? Clip(patrolChase)
                : runner.IsNight ? Clip(night)
                : runner.SliceFinished ? null
                : Clip(exploreDay);
            Crossfade(ref _musicFlip, ref _musicWanted, _musicA, _musicB, want, musicLevel * s.musicVolume, step);

            bool dark = runner.DisplayHour >= 20.5f || runner.DisplayHour < 5.5f;
            AudioClip sea = runner.IsNight && !runner.Campaign.InCustody ? null : Clip(dark ? seaNight : seaDay); // the War Room is indoors
            Crossfade(ref _seaFlip, ref _seaWanted, _seaA, _seaB, sea, ambienceLevel * s.effectsVolume, step);

            float speed = _boat != null ? Mathf.Abs(_boat.Speed) : 0f;
            bool engineOn = _boat != null && !runner.IsNight && !runner.Paused;
            _engine.volume = Mathf.MoveTowards(_engine.volume, engineOn ? engineLevel * s.effectsVolume * Mathf.Lerp(0.35f, 1f, Mathf.Clamp01(speed / 8f)) : 0f, step);
            _engine.pitch = Mathf.Lerp(0.85f, 1.3f, Mathf.Clamp01(speed / 10f));
        }

        private static void Crossfade(ref bool flip, ref AudioClip wanted, AudioSource a, AudioSource b, AudioClip clip, float level, float step)
        {
            var on = flip ? b : a; var off = flip ? a : b;
            if (clip != wanted)
            {
                wanted = clip;
                if (clip != null && on.clip != clip)
                {
                    flip = !flip; (on, off) = (off, on);
                    on.clip = clip; on.volume = 0f; on.Play();
                }
                else if (clip != null && !on.isPlaying) on.Play(); // same track coming back after it faded out
            }
            on.volume = Mathf.MoveTowards(on.volume, clip != null ? level : 0f, step);
            off.volume = Mathf.MoveTowards(off.volume, 0f, step);
            if (off.isPlaying && off.volume <= 0f) off.Stop();
            if (clip == null && on.isPlaying && on.volume <= 0f) on.Stop();
        }

        private AudioClip Clip(string id) => cues != null && cues.TryGet(id, out var c) ? c.clip : null;

        private void Play(AudioClip clip, float level = 1f)
        {
            if (clip != null) _fx.PlayOneShot(clip, level * session.Settings.effectsVolume);
        }

        private void OnAirStarted(SignalState.Simulation.BroadcastPlan _) => Play(Clip(onAir));
        private void OnAirEnded(SignalState.Simulation.BroadcastResult r, List<HouseDelta> d) => Play(Clip(airEnd), 0.8f);
        private void OnSalvage(int _) => Play(Clip(salvage));
        private void OnReef() => Play(Clip(reef));

        // Only a gadget that actually fired makes a sound (not "no uses left").
        private void OnGadget(string message)
        {
            if (message.StartsWith("Decoy Buoy dropped")) Play(Clip(decoy));
            else if (message.StartsWith("Jammer: the nearest")) Play(Clip(jammer));
        }
    }
}
