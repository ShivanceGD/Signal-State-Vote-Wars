namespace SignalState.Simulation
{
    /// <summary>Purpose: one constituency's line in a poll (GDD §4.7).</summary>
    [System.Serializable]
    public class PollRow
    {
        public int constituency;
        /// <summary>Estimated Lantern vote share in percent, with the margin's noise applied.</summary>
        public float lanternShare;
        public float margin;
        public bool LanternAhead => lanternShare > 50f;
    }
}
