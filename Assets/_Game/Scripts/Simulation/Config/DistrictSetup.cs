using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: how the generator builds one district (GDD §4.2, §5.2).</summary>
    [Serializable]
    public class DistrictSetup
    {
        public string name = "";
        public string[] constituencies = Array.Empty<string>();
        public int households;
        /// <summary>Average starting Support.</summary>
        public float startLean;
        /// <summary>Relative share of each voter type, indexed by <see cref="VoterType"/>.</summary>
        public float[] voterTypeMix = new float[6];
        public string[] localIssues = Array.Empty<string>();
        /// <summary>Story names of each constituency's influencer, in constituency order; empty or missing entries fall back to a generic name.</summary>
        public string[] influencerNames = Array.Empty<string>();
        /// <summary>First campaign day of this district's act.</summary>
        public int actStartDay;
    }
}
