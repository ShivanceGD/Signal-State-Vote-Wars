using SignalState.Core;
using UnityEngine;

namespace SignalState.Narrative
{
    /// <summary>Purpose: the 3D map on the War Room table (GDD §9.1): one flag per seat of the district, coloured by the last published newspaper poll.</summary>
    /// <remarks>Usage: on the map table in the lighthouse interior; the scene tool links one flag renderer per seat.
    /// Notes: it shows only what Wren has read (the Sunday poll, GDD §9.3), never the simulation's hidden support. Before the first poll every flag is plain paper. Tints with a MaterialPropertyBlock, so no material is copied.</remarks>
    public class WarRoomTable : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private GameSession session;
        [Tooltip("One flag per seat, in the same order as the seat ids below.")]
        [SerializeField] private Renderer[] flags = System.Array.Empty<Renderer>();
        [SerializeField] private int[] constituencies = System.Array.Empty<int>();
        [SerializeField] private Color lanternAhead = new Color(1f, 0.66f, 0.2f);
        [SerializeField] private Color regimeAhead = new Color(0.78f, 0.2f, 0.17f);
        [SerializeField] private Color noPoll = new Color(0.9f, 0.87f, 0.78f);

        private CampaignRunner _runner;
        private MaterialPropertyBlock _block;

        public void Configure(GameSession gameSession, Renderer[] seatFlags, int[] seatIds) { session = gameSession; flags = seatFlags; constituencies = seatIds; }

        private void OnEnable()
        {
            if (session != null) session.WhenReady(Bind);
        }

        private void OnDisable()
        {
            if (session != null) session.RunnerReady -= Bind;
            if (_runner != null) { _runner.Changed -= Refresh; _runner.Dawned -= OnDawn; }
            _runner = null;
        }

        private void Bind(CampaignRunner runner)
        {
            if (!isActiveAndEnabled) return;
            _runner = runner;
            runner.Changed += Refresh;
            runner.Dawned += OnDawn;
            Refresh();
        }

        private void OnDawn(Simulation.NightReport _) => Refresh();

        private void Refresh()
        {
            var poll = _runner.Campaign.State.lastNewspaper;
            _block ??= new MaterialPropertyBlock();
            for (int i = 0; i < flags.Length && i < constituencies.Length; i++)
            {
                if (flags[i] == null) continue;
                Color colour = noPoll;
                if (poll != null)
                    foreach (var row in poll)
                        if (row.constituency == constituencies[i]) { colour = row.LanternAhead ? lanternAhead : regimeAhead; break; }
                flags[i].GetPropertyBlock(_block);
                _block.SetColor(BaseColorId, colour);
                flags[i].SetPropertyBlock(_block);
            }
        }
    }
}
