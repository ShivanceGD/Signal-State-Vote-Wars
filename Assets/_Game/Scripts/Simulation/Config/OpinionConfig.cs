using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: tuning for households and overnight changes (GDD §4.3, §5).</summary>
    /// <remarks>Notes: defaults mirror the GDD; values marked "proposed" are not in the GDD yet and need review.</remarks>
    [Serializable]
    public class OpinionConfig
    {
        public float wordOfMouthRate = 0.10f;
        /// <summary>proposed: link weight = base + trust/100 when averaging neighbours.</summary>
        public float trustWeightBase = 0.5f;
        public float influencerWinBonus = 15f;
        public float influencerNightly = 2f;
        public float influencerArrestFear = 10f;
        /// <summary>proposed: households in an influencer's network.</summary>
        public int influencerNetworkSize = 12;
        public int rumourNights = 3;
        public float rumourMutationChance = 0.15f;
        /// <summary>proposed: Support each rumour step gives the households it reaches.</summary>
        public float rumourSupportPerStep = 2f;
        public float rationsSupport = 10f;
        public int rationsNights = 3;
        public float fearDecayPerNight = 2f;
        public float localIssueWeight = 1.6f;
        public float issueFitMin = 0.3f;
        public float issueFitMax = 1.6f;
        public float shutterFear = 60f;
        public float lanternSupport = 30f;
        public float startRegistered = 0.9f;
        public int minVoters = 1;
        public int maxVoters = 5;
        public int minLinks = 3;
        public int maxLinks = 8;
        /// <summary>proposed: chance a link goes to another constituency of the same district.</summary>
        public float crossConstituencyLinkChance = 0.2f;
        /// <summary>proposed: spread of starting Support around the district lean.</summary>
        public float supportSpread = 20f;
        /// <summary>proposed: starting Interest and Trust (mean, spread).</summary>
        public float startInterest = 30f;
        public float startInterestSpread = 15f;
        public float startTrust = 30f;
        public float startTrustSpread = 10f;
        public float startFearSpread = 10f;
        /// <summary>Headroom: positive broadcast effects shrink as Support nears +100: ΔSupport × ((100 − Support) / 200) ^ exponent (GDD §6.1). 0 = off.</summary>
        public float persuasionHeadroomExponent = 1f;
        /// <summary>State radio's nightly pull toward the Iron Tide, reduced by Trust: −pull × (1 − Trust/200) (GDD §5.3). 0 = off.</summary>
        public float stateRadioPull = 1.5f;
    }
}
