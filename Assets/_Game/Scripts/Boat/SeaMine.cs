using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Boat
{
    /// <summary>Purpose: a sea mine (GDD §7.3): hard to see until the boat is close, or from further with Pell on lookout; touching it damages the hull and throws the boat back.</summary>
    /// <remarks>Usage: the Mine prefab, placed in the districts the GDD names (the Saltmarsh, later Capital Harbour) over open water, with a trigger collider. <c>visual</c> is the part that is hidden until the mine is seen.
    /// Notes: a struck mine is spent for the rest of the session (it is switched off, not destroyed). At hull 0 the runner tows the boat home. Nobody is hurt: the cost is hull, time and the day (AGENTS.md §9).</remarks>
    [RequireComponent(typeof(Collider))]
    public class SeaMine : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private GameObject visual;

        /// <summary>Raised when the Lantern strikes a mine (HUD message, sound).</summary>
        public static event System.Action Struck;

        public void Configure(GameSession s, GameObject shown) { session = s; visual = shown; }

        private void Update()
        {
            if (visual == null || session == null || session.Runner == null || session.PlayerBoat == null) return;
            var t = session.Tuning.mine;
            Vector3 d = session.PlayerBoat.transform.position - transform.position;
            d.y = 0f;
            float range = session.Runner.Campaign.IsAboard(CrewMember.Pell) ? t.lookoutRange : t.visibleRange;
            bool show = d.sqrMagnitude <= range * range;
            if (visual.activeSelf != show) visual.SetActive(show);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (session == null || session.Runner == null) return;
            var boat = other.attachedRigidbody != null ? other.attachedRigidbody.GetComponent<LanternBoatController>() : null;
            if (boat == null) return;
            var body = boat.GetComponent<Rigidbody>();
            Vector3 away = body.position - transform.position;
            away.y = 0f;
            body.linearVelocity = away.normalized * session.Tuning.mine.kick;
            var campaign = session.Runner.Campaign;
            bool tow = campaign.DamageHull(campaign.Config.boat.mineHullDamage);
            Struck?.Invoke();
            gameObject.SetActive(false);
            if (tow) session.Runner.TowHome();
        }
    }
}
