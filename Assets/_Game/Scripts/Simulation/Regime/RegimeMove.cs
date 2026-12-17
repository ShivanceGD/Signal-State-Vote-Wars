namespace SignalState.Simulation
{
    /// <summary>Purpose: one regime move chosen tonight and its target (GDD §10.2).</summary>
    public class RegimeMove
    {
        public RegimeMoveKind kind;
        public int constituency = -1;
        public int district = -1;
        public int influencer = -1;
        public float score;
        /// <summary>The telegram line shown in the War Room.</summary>
        public string telegram = "";
        public bool blocked;
    }
}
