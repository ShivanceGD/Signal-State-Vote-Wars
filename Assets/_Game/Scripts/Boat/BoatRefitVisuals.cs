using SignalState.Core;
using UnityEngine;

namespace SignalState.Boat
{
    /// <summary>Purpose: shows the parts each refit adds to the Lantern (GDD §7.5): the boat looks like its refit stage.</summary>
    /// <remarks>Usage: on the boat prefab root; the parts are children that already exist in the prefab, and this only switches them on and off.
    /// Notes: look only, no rules. A part is on when the campaign's refit stage has reached its stage, so every later stage keeps the earlier parts.</remarks>
    public class BoatRefitVisuals : MonoBehaviour
    {
        /// <summary>One switchable part of the boat and the refit that brings it.</summary>
        [System.Serializable]
        public struct Part
        {
            public GameObject target;
            [Tooltip("The refit stage that adds this part (1 = Refit I, 2 = Dockyard Refit, 3 = Last Transmitter).")]
            public int fromStage;
        }

        [SerializeField] private GameSession session;
        [SerializeField] private Part[] parts = System.Array.Empty<Part>();

        private CampaignRunner _runner;
        private int _shown = -1;

        public void Configure(GameSession gameSession, Part[] refitParts) { session = gameSession; parts = refitParts; }

        private void OnEnable()
        {
            Show(0);
            if (session != null) session.WhenReady(Bind);
        }

        private void OnDisable()
        {
            if (session != null) session.RunnerReady -= Bind;
            if (_runner != null) _runner.Changed -= Refresh;
            _runner = null;
        }

        private void Bind(CampaignRunner runner)
        {
            if (!isActiveAndEnabled) return;
            _runner = runner;
            runner.Changed += Refresh;
            Refresh();
        }

        private void Refresh() => Show(_runner.Campaign.State.boat.refit);

        /// <summary>Purpose: show the boat as it looks at a refit stage (also used by Editor previews).</summary>
        public void Show(int stage)
        {
            if (stage == _shown && Application.isPlaying) return;
            _shown = stage;
            foreach (var p in parts) if (p.target != null) p.target.SetActive(stage >= p.fromStage);
        }
    }
}
