using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Regime
{
    /// <summary>Purpose: a direction-finding boat: cannot see Wren, but hears broadcasts and goes to the triangulated position (GDD §6.5, §7.3).</summary>
    /// <remarks>Usage: on a regime boat that also has a <see cref="PatrolAI"/> (with no route, parked at its station). <see cref="order"/> 1 answers Heat ≥ 40, order 2 answers Heat ≥ 70.</remarks>
    [RequireComponent(typeof(PatrolAI))]
    public class DFBoat : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private int district;
        [Tooltip("1 = first DF boat (Heat ≥ 40), 2 = second (Heat ≥ 70).")]
        [SerializeField] private int order = 1;
        [Tooltip("Triangulation error in metres.")]
        [SerializeField] private float error = 12f;

        private PatrolAI _patrol;
        private CampaignRunner _runner;

        public void Configure(GameSession s, int districtIndex, int dfOrder) { session = s; district = districtIndex; order = dfOrder; }

        private void Awake() => _patrol = GetComponent<PatrolAI>();

        private void OnEnable() { if (session != null) session.WhenReady(Bind); }

        private void OnDisable()
        {
            if (session != null) session.RunnerReady -= Bind;
            if (_runner != null) _runner.Broadcasted -= OnBroadcast;
        }

        private void Bind(CampaignRunner runner)
        {
            _runner = runner;
            _runner.Broadcasted += OnBroadcast;
        }

        private void OnBroadcast(BroadcastResult result, Vector3 from, int d)
        {
            if (d != district || result.dfBoats < order) return;
            Vector2 jitter = Random.insideUnitCircle * error; // visual-only error; simulation rolls stay seeded
            _patrol.Investigate(from + new Vector3(jitter.x, 0f, jitter.y));
        }
    }
}
