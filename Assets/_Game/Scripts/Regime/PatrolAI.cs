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
        [SerializeField] private LayerMask sightBlockers = ~0;

        private GameplayTuning.PatrolTuning T => _tuning ??= (session != null ? session.Tuning : ScriptableObject.CreateInstance<GameplayTuning>()).patrol;
        private GameplayTuning.PatrolTuning _tuning;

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
        /// <summary>Set by the dispatcher during a Lockdown: sight alone starts a patrol well on the way to a chase (GDD §6.5).</summary>
        public bool LockdownAlert { get; set; }

        private Vector3 _post;
        private bool _holdingPost;

        /// <summary>Purpose: leave the route and sit at a position (a district exit during a Lockdown) until <see cref="ReleasePost"/>.</summary>
        /// <remarks>Notes: sighting, chasing and searching still work from the post; the patrol goes back to it afterwards.</remarks>
        public void HoldPost(Vector3 position)
        {
            _post = position;
            _holdingPost = true;
            if (State == PatrolState.Patrol && _agent.isOnNavMesh) _agent.SetDestination(position);
        }

        /// <summary>Purpose: go back to the route after <see cref="HoldPost"/>.</summary>
        public void ReleasePost()
        {
            if (!_holdingPost) return;
            _holdingPost = false;
            if (State == PatrolState.Patrol && waypoints != null && waypoints.Length > 0 && _agent.isOnNavMesh) _agent.SetDestination(waypoints[_waypoint].position);
        }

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
            if (_agent.isOnNavMesh) { _agent.speed = T.chaseSpeed * 0.8f; _agent.SetDestination(position); }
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
                bool night = runner != null && runner.DisplayHour >= T.duskHour;
                float range = (night ? T.nightRange : T.dayRange) * (_target != null ? _target.Visibility : 1f);
                if (runner != null && night) range *= runner.Campaign.NightVisibilityMultiplier;
                // Wanted after an escape: patrols look harder (proposed, GDD §10.6).
                if (runner != null && runner.Campaign.State.wantedDays > 0) range *= T.wantedSightFactor;
                // Fog cuts everyone's sight (GDD §7.2).
                if (runner != null && runner.FogOverride >= 0f) range *= T.fogSightFactor;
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
            if (Vector3.Angle(transform.forward, to) > T.coneDegrees * 0.5f && dist > T.seizeDistance * 2f) return false;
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
            // On a custody day the Lantern is impounded and Wren is in the cell: the sea game stands still (GDD §10.6).
            bool frozen = runner == null || runner.Paused || runner.IsNight || runner.SliceFinished || runner.CustodyDay;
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
                    _agent.speed = T.patrolSpeed;
                    if (_holdingPost)
                    {
                        if (_agent.isOnNavMesh && !_agent.pathPending && (_agent.destination - _post).sqrMagnitude > 9f) _agent.SetDestination(_post);
                    }
                    else if (waypoints != null && waypoints.Length > 0 && _agent.isOnNavMesh && !_agent.pathPending && _agent.remainingDistance < 2f)
                    {
                        _waypoint = (_waypoint + 1) % waypoints.Length;
                        _agent.SetDestination(waypoints[_waypoint].position);
                    }
                    _suspicion = Mathf.Max(0f, _suspicion - dt * 0.3f);
                    if (see || hear)
                    {
                        State = PatrolState.Suspicious;
                        if (hear && !see) _lastKnown = _target.Position;
                        if (see && LockdownAlert) _suspicion = Mathf.Max(_suspicion, T.lockdownSuspicionStart);
                    }
                    break;
                case PatrolState.Suspicious:
                    _agent.speed = T.patrolSpeed * 0.5f;
                    if (_agent.isOnNavMesh) _agent.SetDestination(_lastKnown);
                    _suspicion += dt / T.suspicionSeconds * (see ? 1f : hear ? 0.4f : -0.5f);
                    if (_suspicion >= 1f) { _suspicion = 1f; State = PatrolState.Chase; }
                    else if (_suspicion <= 0f) { _suspicion = 0f; State = PatrolState.Patrol; }
                    break;
                case PatrolState.Chase:
                    _agent.speed = T.chaseSpeed;
                    if (_agent.isOnNavMesh) _agent.SetDestination(_lastKnown);
                    if (_sinceSeen > T.loseAfterSeconds && !hear) { State = PatrolState.Lost; _lostTimer = 6f; }
                    break;
                case PatrolState.Lost:
                    // Search only once at the last known position; travelling there doesn't use up the search time.
                    if (!_agent.isOnNavMesh || (!_agent.pathPending && _agent.remainingDistance < 8f)) _lostTimer -= dt;
                    if (see) State = PatrolState.Chase;
                    else if (_lostTimer <= 0f) { State = PatrolState.Patrol; _suspicion = 0.3f; if (waypoints != null && waypoints.Length > 0 && _agent.isOnNavMesh) _agent.SetDestination(waypoints[_waypoint].position); }
                    break;
            }

            // Seize meter: a patrol that stays alongside long enough takes Wren into custody (GDD §7.3).
            bool close = _target != null && State != PatrolState.Patrol && HullDistance() < T.seizeDistance;
            _seize = Mathf.Clamp01(_seize + (close ? dt / T.seizeSeconds : -dt / T.seizeSeconds));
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
                ? transform.rotation * Quaternion.Euler(10f, Mathf.Sin(Time.time * 0.8f) * T.coneDegrees * 0.5f, 0f)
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
                if (to.sqrMagnitude < range * range && Vector3.Angle(searchlight.forward, to) < T.coneDegrees * 0.25f) house.DrainColour();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, T.dayRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, T.seizeDistance);
        }
    }
}
