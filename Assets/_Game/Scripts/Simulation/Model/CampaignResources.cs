using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: the campaign's stock of resources (GDD §11.3).</summary>
    [Serializable]
    public class CampaignResources
    {
        public float fuel;
        public int paper;
        public int parts;
        public int funds;
        public int volunteers;
        public int pollWatchersUnassigned;
        public int teaWithHoney;
        /// <summary>Evidence cards in hand, indexed by <see cref="EvidenceKind"/>.</summary>
        public int[] evidence = new int[4];
    }
}
