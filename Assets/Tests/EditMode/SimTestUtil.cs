using SignalState.Simulation;

namespace SignalState.Tests
{
    /// <summary>Purpose: shared helpers for simulation tests.</summary>
    public static class SimTestUtil
    {
        public static Campaign NewCampaign(ulong seed = 7, Difficulty difficulty = Difficulty.Campaign)
            => Campaign.New(SimConfig.CreateDefault(difficulty), seed);

        /// <summary>Purpose: a config with the balance levers (headroom, state radio, nightly Awareness decay) switched off, so each formula can be tested on its own.</summary>
        public static SimConfig GddConfig()
        {
            var c = SimConfig.CreateDefault();
            c.opinion.persuasionHeadroomExponent = 0f;
            c.opinion.stateRadioPull = 0f;
            c.regime.nightlyAwarenessDecayShare = 0f;
            c.regime.nightlyAwarenessDecayMin = 0f;
            return c;
        }

        public static Household FirstOfType(CampaignState s, VoterType t) => s.households.Find(h => h.voterType == t);
    }
}
