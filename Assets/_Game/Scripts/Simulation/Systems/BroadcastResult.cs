namespace SignalState.Simulation
{
    /// <summary>Purpose: what a broadcast did, for the HUD, the preview and the bot.</summary>
    public class BroadcastResult
    {
        public bool success;
        public string failReason = "";
        public int householdsReached;
        /// <summary>Average Support change per constituency (0 where not reached).</summary>
        public float[] supportByConstituency;
        public float heatAfter;
        /// <summary>0, 1 or 2 DF boats sent (GDD §6.5).</summary>
        public int dfBoats;
        public bool lockdown;
        /// <summary>Older claims this broadcast buried a step (GDD §6.4).</summary>
        public int claimsBuried;
        /// <summary>True for a Correction that withdrew a claim.</summary>
        public bool retracted;
        public float integrityChange;

        public static BroadcastResult Fail(string reason) => new BroadcastResult { success = false, failReason = reason };
    }
}
