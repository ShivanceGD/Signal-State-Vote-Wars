using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: one household of the opinion simulation; maps 1:1 to a house in the world (GDD §5.1).</summary>
    /// <remarks>Notes: a plain serializable data record (public fields so JsonUtility can save it). Only <see cref="OpinionSim"/> and the campaign systems should change it.</remarks>
    [Serializable]
    public class Household
    {
        public int id;
        public int constituency;
        public int district;
        public VoterType voterType;
        public Mood mood;
        /// <summary>−100 (fully Iron Tide) … +100 (fully Lantern).</summary>
        public float support;
        public float fear;
        public float interest;
        public float trust;
        /// <summary>Weight per national issue, indexed by <see cref="Issue"/>.</summary>
        public float[] values = new float[4];
        public int[] links = Array.Empty<int>();
        /// <summary>Index into CampaignState.influencers, or −1.</summary>
        public int influencer = -1;
        public bool registered;
        public int voters;
        /// <summary>Lives on a small island with no polling station (GDD §4.9).</summary>
        public bool island;
        /// <summary>The regime added fear here tonight, so fear does not decay (GDD §5.3).</summary>
        public bool fearAddedTonight;
        /// <summary>Why it last changed, for the house inspection panel (GDD §5.4).</summary>
        public string lastReason = "";
        public int lastBroadcastDay = -1;
    }
}
