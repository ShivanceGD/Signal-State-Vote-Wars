using SignalState.Broadcast;
using SignalState.Core;
using UnityEngine;
using UnityEngine.AI;

namespace SignalState.Regime
{
    /// <summary>Purpose: a regime patrol cutter: NavMesh route, vision cone, hearing, alert states and the Seize meter (GDD §7.3).</summary>
    /// <remarks>Usage: on a cutter with a NavMeshAgent; waypoints and the target are set by the district scene. DF boats reuse it through <see cref="Investigate"/>.
    /// Notes: built from the jam EnemyMover's NavMesh approach; patrols no longer delete themselves, and catching Wren starts custody instead of ending the game.</remarks>
    [RequireComponent(typeof(NavMeshAgent))]
    public class PatrolAI : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private MonoBehaviour targetBehaviour;
        [SerializeField] private HouseRegistry houses;
        [SerializeField] private Transform searchlight;
        [Header("Senses (GDD §7.3)")]
        [SerializeField] private float coneDegrees = 60f;
        [SerializeField] private float dayRange = 18f;
        [SerializeField] private float nightRange = 24f;
        [SerializeField] private float duskHour = 19f;
        [SerializeField] private LayerMask sightBlockers = ~0;
        [Header("Behaviour")]
        [SerializeField] private float patrolSpeed = 4f;
        [SerializeField] private float chaseSpeed = 8.5f;
        [SerializeField] private float suspicionSeconds = 1.2f;
        [SerializeField] private float loseAfterSeconds = 4f;
        [SerializeField] private float seizeDistance = 2.5f;
        [SerializeField] private float seizeSeconds = 2f;

        private NavMeshAgent _agent;
        private Collider _ownHull, _targetHull;
        private IStealthTarget _target;
        private int _waypoint;
        private float _suspicion, _seize, _sinceSeen, _lostTimer, _drainTimer, _jamTimer, _distractTimer;
        private Vector3 _lastKnown;

        public PatrolState State { get; private set; }
        /// <summary>0..1, for the "?" / "!" icon and the Seize meter UI.</summary>
        public float Suspicion => _suspicion;
        public float SeizeProgress => _seize;

        public void Configure(GameSession s, Transform[] route, MonoBehaviour target, HouseRegistry registry, Transform light)
        {
            session = s; waypoints = route; targetBehaviour = target; houses = registry; searchlight = light;
        }

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _target = targetBehaviour as IStealthTarget;
            _ownHull = GetComponent<Collider>();
            _targetHull = targetBehaviour != null ? targetBehaviour.GetComponent<Collider>() : null;
        }

        /// <summary>Purpose: hull-to-hull distance to the target (the Seize range is measured between hulls, not centres).</summary>
        private float HullDistance()
        {
            if (_ownHull == null || _targetHull == null) return Vector3.Distance(transform.position, _target.Position);
            Vector3 a = _ownHull.ClosestPoint(_targetHull.bounds.center);
            Vector3 b = _targetHull.ClosestPoint(a);
            return Vector3.Distance(a, b);
        }

        /// <summary>Purpose: go and search a position (DF boat triangulation, noise).</summary>
        public void Investigate(Vector3 position) => Investigate(position, 12f);

        /// <summary>Purpose: search a position for a given time once there.</summary>
        public void Investigate(Vector3 position, float searchSeconds)
        {
            _lastKnown = position;
            State = PatrolState.Lost;
            _lostTimer = searchSeconds;
            if (_agent.isOnNavMesh) { _agent.speed = chaseSpeed * 0.8f; _agent.SetDestination(position); }
        }

        /// <summary>True while a Jammer has this patrol's searchlight and radio dark (GDD §7.7).</summary>
        public bool Jammed => _jamTimer > 0f;

        /// <summary>Purpose: a Decoy Buoy: the patrol goes to look at it and ignores Wren while it does (GDD §7.7).</summary>
        public void Distract(Vector3 position, float seconds)
        {
            if (State == PatrolState.Chase && _sinceSeen < 1f) return; // A patrol with Wren in sight won't fall for it.
            _distractTimer = seconds + 6f;
            Investigate(position, seconds);
        }

        /// <summary>Purpose: a Jammer: searchlight and radio dark for a few seconds (GDD §7.7).</summary>
        public void Jam(float seconds)
        {
            _jamTimer = seconds;
            if (searchlight != null) searchlight.gameObject.SetActive(false);
        }

        private float SightRange
        {
            get
            {
                var runner = session != null ? session.Runner : null;
                bool night = runner != null && runner.DisplayHour >= duskHour;
                float range = (night ? nightRange : dayRange) * (_target != null ? _target.Visibility : 1f);
                if (runner != null && night) range *= runner.Campaign.NightVisibilityMultiplier;
                // Wanted after an escape: patrols look harder (proposed ×1.25, GDD §10.6).
                if (runner != null && runner.Campaign.State.wantedDays > 0) range *= 1.25f;
                return range;
            }
        }

        private bool CanSee()
        {
            if (_target == null || Jammed || _distractTimer > 0f) return false;
            Vector3 to = _target.Position - transform.position;
            to.y = 0f;
            float dist = to.magnitude;
            if (dist > SightRange) return false;
            if (Vector3.Angle(transform.forward, to) > coneDegrees * 0.5f && dist > seizeDistance * 2f) return false;
            Vector3 eye = transform.position + Vector3.up * 2f;
            Vector3 aim = _target.Position + Vector3.up * 1f;
            if (Physics.Linecast(eye, aim, out var hit, sightBlockers, QueryTriggerInteraction.Ignore))
                return hit.transform.root == ((Component)_target).transform.root;
            return true;
        }

        private bool CanHear() => _target != null && Vector3.Distance(transform.position, _target.Position) < _target.NoiseRadius;

        private void Update()
        {
            var runner = session != null ? session.Runner : null;
            bool frozen = runner == null || runner.Paused || runner.IsNight || runner.SliceFinished;
            if (_agent.isOnNavMesh) _agent.isStopped = frozen;
            if (frozen) return;

            float dt = Time.deltaTime;
            if (_jamTimer > 0f && (_jamTimer -= dt) <= 0f && searchlight != null) searchlight.gameObject.SetActive(true);
            if (_distractTimer > 0f) _distractTimer -= dt;
            bool see = CanSee();
            bool hear = _distractTimer <= 0f && CanHear();
            if (see) { _lastKnown = _target.Position; _sinceSeen = 0f; } else _sinceSeen += dt;

            switch (State)
            {
                case PatrolState.Patrol:
                    _agent.speed = patrolSpeed;
                    if (waypoints != null && waypoints.Length > 0 && _agent.isOnNavMesh && !_agent.pathPending && _agent.remainingDistance < 2f)
                    {
                        _waypoint = (_waypoint + 1) % waypoints.Length;
                        _agent.SetDestination(waypoints[_waypoint].position);
                    }
                    if (see || hear) { State = PatrolState.Suspicious; if (hear && !see) _lastKnown = _target.Position; }
                    _suspicion = Mathf.Max(0f, _suspicion - dt * 0.3f);
                    break;
                case PatrolState.Suspicious:
                    _agent.speed = patrolSpeed * 0.5f;
                    if (_agent.isOnNavMesh) _agent.SetDestination(_lastKnown);
                    _suspicion += dt / suspicionSeconds * (see ? 1f : hear ? 0.4f : -0.5f);
                    if (_suspicion >= 1f) { _suspicion = 1f; State = PatrolState.Chase; }
                    else if (_suspicion <= 0f) { _suspicion = 0f; State = PatrolState.Patrol; }
                    break;
                case PatrolState.Chase:
                    _agent.speed = chaseSpeed;
                    if (_agent.isOnNavMesh) _agent.SetDestination(_lastKnown);
                    if (_sinceSeen > loseAfterSeconds && !hear) { State = PatrolState.Lost; _lostTimer = 6f; }
                    break;
                case PatrolState.Lost:
                    // Search only once at the last known position; travelling there doesn't use up the search time.
                    if (!_agent.isOnNavMesh || (!_agent.pathPending && _agent.remainingDistance < 8f)) _lostTimer -= dt;
                    if (see) State = PatrolState.Chase;
                    else if (_lostTimer <= 0f) { State = PatrolState.Patrol; _suspicion = 0.3f; if (waypoints != null && waypoints.Length > 0 && _agent.isOnNavMesh) _agent.SetDestination(waypoints[_waypoint].position); }
                    break;
            }

            // Seize meter: a patrol within 2.5 m for 2 s takes Wren into custody (GDD §7.3).
            bool close = _target != null && State != PatrolState.Patrol && HullDistance() < seizeDistance;
            _seize = Mathf.Clamp01(_seize + (close ? dt / seizeSeconds : -dt / seizeSeconds));
            if (_seize >= 1f)
            {
                _seize = 0f; _suspicion = 0f; State = PatrolState.Patrol;
                runner.Capture();
            }

            AimSearchlight(dt);
        }

        private void AimSearchlight(float dt)
        {
            if (searchlight == null) return;
            Quaternion want = State == PatrolState.Patrol
                ? transform.rotation * Quaternion.Euler(10f, Mathf.Sin(Time.time * 0.8f) * coneDegrees * 0.5f, 0f)
                : Quaternion.LookRotation((_lastKnown - searchlight.position).normalized);
            searchlight.rotation = Quaternion.Slerp(searchlight.rotation, want, dt * 3f);

            _drainTimer -= dt;
            if (_drainTimer > 0f || houses == null) return;
            _drainTimer = 0.25f;
            float range = SightRange * 1.5f;
            foreach (var house in houses.Houses)
            {
                if (house == null) continue;
                Vector3 to = house.transform.position - searchlight.position;
                if (to.sqrMagnitude < range * range && Vector3.Angle(searchlight.forward, to) < coneDegrees * 0.25f) house.DrainColour();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, dayRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, seizeDistance);
        }
    }
}
