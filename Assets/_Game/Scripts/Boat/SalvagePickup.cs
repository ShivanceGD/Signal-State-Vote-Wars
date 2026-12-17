using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Boat
{
    /// <summary>Purpose: floating salvage (crates, a drifting buoy, a wreck's tackle) that gives Parts when the Lantern comes alongside (GDD §11.3).</summary>
    /// <remarks>Usage: placed in district scenes (by hand or the scene builder) with a unique id. Hides itself once taken, also after a load.
    /// Notes: with Pell aboard as lookout, a beacon shows on salvage within <see cref="LookoutRange"/> (GDD §7.7).</remarks>
    public class SalvagePickup : MonoBehaviour
    {
        public const float LookoutRange = 40f;

        [SerializeField] private GameSession session;
        [SerializeField] private string id = "salvage";
        [SerializeField] private int parts = 15;
        [SerializeField] private float pickupRadius = 5f;
        [Tooltip("Shown while Pell is aboard and the boat is within lookout range.")]
        [SerializeField] private GameObject lookoutBeacon;
        [SerializeField] private GameObject visual;

        /// <summary>Raised on pickup with the Parts gained (HUD message).</summary>
        public static event System.Action<int> Taken;

        public void Configure(GameSession s, string salvageId, int amount, GameObject beacon, GameObject body)
        { session = s; id = salvageId; parts = amount; lookoutBeacon = beacon; visual = body; }

        private void Update()
        {
            var runner = session != null ? session.Runner : null;
            if (runner == null || session.PlayerBoat == null) return;
            var camp = runner.Campaign;
            if (camp.SalvageTaken(id)) { Show(false, false); return; }
            Vector3 d = session.PlayerBoat.transform.position - transform.position; d.y = 0f;
            float dist = d.magnitude;
            Show(true, camp.IsAboard(CrewMember.Pell) && dist <= LookoutRange);
            if (dist <= pickupRadius && !runner.Paused && camp.TakeSalvage(id, parts)) Taken?.Invoke(parts);
        }

        private void Show(bool body, bool beacon)
        {
            if (visual != null && visual.activeSelf != body) visual.SetActive(body);
            if (lookoutBeacon != null && lookoutBeacon.activeSelf != beacon) lookoutBeacon.SetActive(beacon);
        }
    }
}
