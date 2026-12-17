namespace SignalState.Simulation
{
    /// <summary>Purpose: how the balance bot abstracts the real-time day it cannot play (proposed model, not GDD rules).</summary>
    public class BotOptions
    {
        public Difficulty difficulty = Difficulty.Campaign;
        /// <summary>Days lost to gambits, spread over the campaign (GDD §10.4: 6–12 typical; must stay winnable at 15).</summary>
        public int daysLostToGambits = 9;
        /// <summary>Chance per broadcast of being seized once Heat reaches the two-DF-boat level.</summary>
        public float captureChanceAtHighHeat = 0.12f;
        public float captureChancePerPatrolLevel = 0.04f;
        public float scoutedCaptureReduction = 0.06f;
        /// <summary>Chances per day of finding evidence on foot.</summary>
        public float testimonyPerDay = 0.5f;
        public float rumourPerDay = 0.4f;
        public float factPerDay = 0.15f;
        /// <summary>A local issue is discovered every this many days in a district.</summary>
        public int daysPerLocalIssue = 3;
    }
}
