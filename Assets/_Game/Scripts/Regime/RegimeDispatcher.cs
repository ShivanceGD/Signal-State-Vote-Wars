using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Regime
{
    /// <summary>Purpose: the district's regime radio room: turns Heat into movement (GDD §6.5). At Heat 70 the nearest patrol cutter heads for the broadcast and the searchlight towers turn to it; in Lockdown every boat takes a post on the district's exits and is on alert; a tower that spots the Lantern calls the nearest cutter.</summary>
    /// <remarks>Usage: one per district scene, on the Regime root, with the district's boats, towers and exit posts linked. DF boats answer Heat by themselves (<see cref="DFBoat"/>).
    /// Notes: it holds no rules of its own: Heat, Lockdown and Awareness are decided by the simulation; this only moves boats. Lockdown ends at dawn.</remarks>
    public class RegimeDispatcher : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private int district;
        [Tooltip("Patrol cutters (they can seize). Sent to broadcasts at Heat 70 and to tower sightings.")]
        [SerializeField] private PatrolAI[] cutters;
        [Tooltip("Every regime boat of the district, DF boats included: in Lockdown each takes the nearest free post.")]
        [SerializeField] private PatrolAI[] boats;
        [SerializeField] private SearchlightTower[] towers;
        [Tooltip("Where boats sit during a Lockdown: the sea exits of the district.")]
        [SerializeField] private Transform[] lockdownPosts;

        private CampaignRunner _runner;
        private bool _locked;

        public bool Locked => _locked;

        private void OnEnable()
        {
            if (session != null) session.WhenReady(Bind);
            foreach (var tower in towers) if (tower != null) tower.Spotted += OnSpotted;
        }

        private void OnDisable()
        {
            if (session != null) session.RunnerReady -= Bind;
            foreach (var tower in towers) if (tower != null) tower.Spotted -= OnSpotted;
            if (_runner == null) return;
            _runner.Broadcasted -= OnBroadcast;
            _runner.Dawned -= OnDawn;
        }

        private void Bind(CampaignRunner runner)
        {
            _runner = runner;
            _runner.Broadcasted += OnBroadcast;
            _runner.Dawned += OnDawn;
            // A tape continued in the middle of a locked-down day.
            if (runner.Campaign.State.districts[district].lockdown) StartLockdown();
        }

        private void OnBroadcast(BroadcastResult result, Vector3 from, int d)
        {
            if (d != district) return;
            if (result.dfBoats >= 2)
            {
                var nearest = Nearest(from);
                if (nearest != null) nearest.Investigate(from);
                foreach (var tower in towers) if (tower != null) tower.TurnToward(from, session.Tuning.tower.turnSeconds);
            }
            if (result.lockdown && !_locked) StartLockdown();
        }

        private void OnDawn(NightReport report)
        {
            if (!_locked) return;
            _locked = false;
            foreach (var boat in boats)
            {
                if (boat == null) continue;
                boat.LockdownAlert = false;
                boat.ReleasePost();
            }
        }

        private void StartLockdown()
        {
            _locked = true;
            var taken = new bool[lockdownPosts.Length];
            foreach (var boat in boats)
            {
                if (boat == null) continue;
                boat.LockdownAlert = true;
                int best = -1;
                float bestDistance = float.MaxValue;
                for (int i = 0; i < lockdownPosts.Length; i++)
                {
                    if (taken[i] || lockdownPosts[i] == null) continue;
                    float distance = (lockdownPosts[i].position - boat.transform.position).sqrMagnitude;
                    if (distance < bestDistance) { bestDistance = distance; best = i; }
                }
                if (best < 0) continue;
                taken[best] = true;
                boat.HoldPost(lockdownPosts[best].position);
            }
        }

        private void OnSpotted(SearchlightTower tower, Vector3 position)
        {
            // One cutter answers a tower: while any cutter is already suspicious, chasing or searching, a new sighting sends nobody else.
            foreach (var cutter in cutters) if (cutter != null && cutter.isActiveAndEnabled && cutter.State != PatrolState.Patrol) return;
            var nearest = Nearest(position);
            if (nearest != null) nearest.Investigate(position);
        }

        /// <returns>The closest cutter that is not already chasing or searching, or null.</returns>
        private PatrolAI Nearest(Vector3 position)
        {
            PatrolAI best = null;
            float bestDistance = float.MaxValue;
            foreach (var cutter in cutters)
            {
                if (cutter == null || !cutter.isActiveAndEnabled || cutter.State != PatrolState.Patrol) continue;
                float distance = (cutter.transform.position - position).sqrMagnitude;
                if (distance < bestDistance) { bestDistance = distance; best = cutter; }
            }
            return best;
        }
    }
}
