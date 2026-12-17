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
        public float integrityChange;

        public static BroadcastResult Fail(string reason) => new BroadcastResult { success = false, failReason = reason };
    }
}
