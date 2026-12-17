namespace SignalState.Simulation
{
    /// <summary>Purpose: one constituency's count on Count Night (GDD §4.4, §4.10).</summary>
    public class ConstituencyResult
    {
        public int constituency;
        public int lanternVotes;
        public int ironTideVotes;
        public int fraudVotes;
        public int turnoutVoters;
        public int eligibleVoters;
        public bool lanternWins;
        public bool recount;
    }
}
