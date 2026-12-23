using SignalState.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SignalState.Boat
{
    /// <summary>Purpose: sails the Lantern: hold-to-drive engine with three speed notches (Slow, Cruise, Full), brake and reverse, a silent fuel-free sail, steering, fuel and engine noise (GDD §7.1, controls §16).</summary>
    /// <remarks>Usage: on the player boat with a Rigidbody; input from the "Lantern" action map (Throttle = hold W/S or triggers, GearUp/GearDown = R/F or bumpers). Patrols read <see cref="NoiseRadius"/>.
    /// Notes: releasing the throttle coasts (Drift). Holding back brakes first, then reverses. Steering flips when moving backwards, like a car.</remarks>
    [RequireComponent(typeof(Rigidbody))]
    public class LanternBoatController : MonoBehaviour, IStealthTarget
    {
        /// <summary>Engine state shown on the HUD.</summary>
        public enum Drive { Drift, Ahead, Braking, Reverse }

        public static readonly string[] GearNames = { "Slow", "Cruise", "Full" };

        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private WindSystem wind;
        [SerializeField] private DistrictInfo district;
        [SerializeField] private Transform sailVisual;

        private GameplayTuning.BoatTuning T => _tuning ??= (session != null ? session.Tuning : ScriptableObject.CreateInstance<GameplayTuning>()).boat;
        private GameplayTuning.BoatTuning _tuning;

        private Rigidbody _rb;
        private InputAction _steer, _throttle, _sail, _gearUp, _gearDown;
        private bool _latched;
        private float _lastHeld;

        /// <summary>Speed notch: 0 Slow, 1 Cruise, 2 Full.</summary>
        public int Gear { get; private set; } = 1;
        public Drive State { get; private set; } = Drive.Drift;
        public bool SailUp { get; private set; }
        public float Speed => _rb != null ? Vector3.Dot(_rb.linearVelocity, transform.forward) : 0f;
        public Vector3 Position => transform.position;
        /// <summary>A raised sail is easier to see by day (GDD §7.1).</summary>
        public float Visibility => SailUp ? 1.15f : 1f;
        public float SailEfficiency => SailUp && wind != null ? wind.SailFactor(transform.forward, T.noGoDegrees) : 0f;

        /// <summary>How far patrols can hear the engine (the faint ring on the HUD).</summary>
        public float NoiseRadius
        {
            get
            {
                if (!HasFuel) return 0f;
                switch (State)
                {
                    case Drive.Ahead: return T.gearNoise[Gear] * NoiseModule;
                    case Drive.Reverse: return T.reverseNoise * NoiseModule;
                    default: return 0f;
                }
            }
        }

        /// <summary>HUD text: e.g. "Ahead, Cruise", "Drift (Cruise)", "Reverse".</summary>
        public string DriveName
        {
            get
            {
                switch (State)
                {
                    case Drive.Ahead: return $"Ahead · {GearNames[Gear]}";
                    case Drive.Braking: return "Braking";
                    case Drive.Reverse: return "Reverse";
                    default: return $"Drift · next: {GearNames[Gear]}";
                }
            }
        }

        private CampaignRunner Runner => session != null ? session.Runner : null;
        /// <summary>Silent Gear lowers engine noise at Slow and Cruise (GDD §7.6).</summary>
        private float NoiseModule => Runner != null && (State == Drive.Reverse || Gear < 2) ? Runner.Campaign.NoiseMultiplier : 1f;
        private bool HasFuel => Runner == null || Runner.Campaign.State.resources.fuel > 0f;
        private bool Frozen => Runner != null && (Runner.Paused || Runner.IsNight || Runner.SliceFinished || Runner.CustodyDay);

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            if (actions == null) return;
            var map = actions.FindActionMap("Lantern", true);
            _steer = map.FindAction("Steer", true);
            _throttle = map.FindAction("Throttle", true);
            _sail = map.FindAction("ToggleSail", true);
            _gearUp = map.FindAction("GearUp", true);
            _gearDown = map.FindAction("GearDown", true);
        }

        private void OnEnable()
        {
            actions?.FindActionMap("Lantern")?.Enable();
            if (session != null) { session.RegisterPlayerBoat(gameObject); session.WhenReady(Bind); }
        }

        private void OnDisable()
        {
            if (session != null) session.RunnerReady -= Bind;
            if (Runner != null) Runner.Dawned -= OnDawn;
        }

        private void Bind(CampaignRunner runner)
        {
            runner.Dawned += OnDawn;
            runner.PresentDistrict = district != null ? district.DistrictIndex : -1;
            // Continue from a save made part-way through a day: put the boat back where it was (CampaignRunner.SaveNow).
            var s = runner.Campaign.State;
            if (!s.hasBoatPose) return;
            var pos = new Vector3(s.boatX, transform.position.y, s.boatZ);
            var rot = Quaternion.Euler(0f, s.boatHeading, 0f);
            transform.SetPositionAndRotation(pos, rot);
            _rb.position = pos; _rb.rotation = rot;
            s.hasBoatPose = false;   // used once; a later scene reload must not move the boat again
        }

        private void OnDawn(Simulation.NightReport _)
        {
            if (district == null || district.Safehouse == null) return;
            _rb.position = district.Safehouse.position;
            _rb.rotation = district.Safehouse.rotation;
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            State = Drive.Drift;
        }

        private void Update()
        {
            if (Frozen || _throttle == null) return;
            if (_gearUp.WasPressedThisFrame()) Gear = Mathf.Min(Gear + 1, GearNames.Length - 1);
            if (_gearDown.WasPressedThisFrame()) Gear = Mathf.Max(Gear - 1, 0);
            if (_sail.WasPressedThisFrame()) SailUp = !SailUp;
            if (sailVisual != null) sailVisual.gameObject.SetActive(SailUp);
            // Toggle instead of hold (GDD §15): a press of "drive ahead" latches it; braking or a second press lets go.
            float held = _throttle.ReadValue<float>();
            bool toggle = session != null && session.Settings.toggleInsteadOfHold;
            if (!toggle || held < -0.2f) _latched = false;
            else if (held > 0.5f && _lastHeld <= 0.5f) _latched = !_latched;
            _lastHeld = held;
        }

        private void FixedUpdate()
        {
            if (Frozen)
            {
                _rb.linearVelocity = Vector3.Lerp(_rb.linearVelocity, Vector3.zero, 0.1f);
                return;
            }
            float input = _throttle != null ? _throttle.ReadValue<float>() : 0f;
            float steer = _steer != null ? _steer.ReadValue<float>() : 0f;
            float dead = session != null ? session.Settings.stickDeadZone : 0f;
            if (Mathf.Abs(steer) < dead) steer = 0f;
            if (_latched && input > -0.2f) input = 1f;
            Step(input, steer, Time.fixedDeltaTime);
        }

        /// <summary>Purpose: one physics step of the engine, sail and rudder.</summary>
        /// <remarks>Usage: called from FixedUpdate with the player's input; tests and tools may call it directly.</remarks>
        /// <param name="input">Throttle −1..1: positive drives ahead at the current notch; negative brakes, then reverses.</param>
        /// <param name="steer">Rudder −1..1 (positive = starboard).</param>
        public void Step(float input, float steer, float dt)
        {
            float forward = Speed;
            float sailPush = SailEfficiency * T.sailMaxSpeed * (Runner != null ? Runner.Campaign.SpeedMultiplier(true) : 1f);
            float engine = Runner != null ? Runner.Campaign.SpeedMultiplier(false) : 1f;

            // Pick the engine state from the held input.
            if (input > 0.2f && HasFuel) State = Drive.Ahead;
            else if (input < -0.2f) State = forward > 0.5f ? Drive.Braking : (HasFuel ? Drive.Reverse : Drive.Drift);
            else State = Drive.Drift;

            float target, accel;
            switch (State)
            {
                case Drive.Ahead: target = Mathf.Max(T.gearSpeed[Gear] * engine * Mathf.Clamp01(input), sailPush); accel = T.acceleration; break;
                case Drive.Braking: target = 0f; accel = T.brakeAcceleration; break;
                case Drive.Reverse: target = -T.reverseSpeed * Mathf.Clamp01(-input); accel = T.acceleration; break;
                default: target = sailPush; accel = sailPush > forward ? T.acceleration : T.coastDrag; break;
            }
            _rb.AddForce(transform.forward * (target - forward) * accel, ForceMode.Acceleration);

            // Kill most sideways drift, keep a little for the jam's "slide" feel.
            Vector3 lateral = Vector3.Project(_rb.linearVelocity, transform.right);
            _rb.AddForce(-lateral * T.lateralGrip, ForceMode.Acceleration);

            float direction = forward < -0.3f ? -1f : 1f;
            float speedFactor = Mathf.Clamp(Mathf.Abs(forward) / 6f, 0.3f, 1f) * direction;
            _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, steer * T.turnDegreesPerSecond * speedFactor * dt, 0f));

            if (Runner != null && (State == Drive.Ahead || State == Drive.Reverse))
            {
                var res = Runner.Campaign.State.resources;
                float burn = (State == Drive.Ahead ? T.gearFuelPerSecond[Gear] * Mathf.Clamp01(input) : T.reverseFuelPerSecond) * Runner.Campaign.FuelUseMultiplier;
                res.fuel = Mathf.Max(0f, res.fuel - burn * dt);
            }
        }
    }
}
