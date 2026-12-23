using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Boat
{
    /// <summary>Purpose: a hidden reef: running over it stops the boat hard and costs fuel for the repair. Pell spots it from the lookout (GDD §7.7).</summary>
    /// <remarks>Usage: placed in district scenes over shallow water with a trigger collider. The warning marker shows only while Pell is aboard and the boat is near.</remarks>
    [RequireComponent(typeof(Collider))]
    public class ReefHazard : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private GameObject warningMarker;

        private float _next;

        /// <summary>Raised when the Lantern scrapes a reef (HUD message).</summary>
        public static event System.Action Scraped;

        public void Configure(GameSession s, GameObject marker) { session = s; warningMarker = marker; }

        private void Update()
        {
            if (warningMarker == null || session == null || session.Runner == null || session.PlayerBoat == null) return;
            Vector3 d = session.PlayerBoat.transform.position - transform.position; d.y = 0f;
            bool show = session.Runner.Campaign.IsAboard(CrewMember.Pell) && d.magnitude <= SalvagePickup.LookoutRange;
            if (warningMarker.activeSelf != show) warningMarker.SetActive(show);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (Time.time < _next || session == null || session.Runner == null) return;
            var boat = other.attachedRigidbody != null ? other.attachedRigidbody.GetComponent<LanternBoatController>() : null;
            if (boat == null) return;
            _next = Time.time + session.Tuning.boat.reefCooldown;
            var rb = boat.GetComponent<Rigidbody>();
            rb.linearVelocity *= 0.1f;
            var res = session.Runner.Campaign.State.resources;
            res.fuel = Mathf.Max(0f, res.fuel - session.Tuning.boat.reefFuelCost);
            var campaign = session.Runner.Campaign;
            bool tow = campaign.DamageHull(campaign.Config.boat.reefHullDamage);
            Scraped?.Invoke();
            if (tow) session.Runner.TowHome();
        }
    }
}
