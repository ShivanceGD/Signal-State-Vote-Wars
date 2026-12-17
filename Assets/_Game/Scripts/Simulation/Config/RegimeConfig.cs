using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: tuning for Awareness, the regime turn and custody (GDD §10.1, §10.2, §10.6).</summary>
    /// <remarks>Notes: values marked "proposed" are not in the GDD yet.</remarks>
    [Serializable]
    public class RegimeConfig
    {
        public float concernedAt = 25f;
        public float huntingAt = 50f;
        public float crackdownAt = 75f;
        /// <summary>Moves per night, indexed by <see cref="RegimeStance"/>.</summary>
        public int[] movesPerStance = { 2, 3, 3, 4 };
        public float quietDayDecay = 3f;
        /// <summary>Awareness falls this much every night, on top of the quiet-day decay (GDD §10.1). 0 = off.</summary>
        public float nightlyAwarenessDecay = 2f;
        public float leafletAwareness = 2f;
        public float rallyAwareness = 6f;
        public float escapeAwareness = 15f;
        /// <summary>proposed</summary>
        public float captureAwareness = 10f;
        /// <summary>proposed: Awareness from a broadcast that pushes Heat to the two-DF-boat level.</summary>
        public float highHeatAwareness = 3f;
        /// <summary>proposed: Awareness from any broadcast.</summary>
        public float broadcastAwareness = 1f;
        /// <summary>proposed</summary>
        public float counterBroadcastSupport = 6f;
        /// <summary>proposed</summary>
        public float intimidateFear = 10f;
        /// <summary>proposed</summary>
        public float curfewFear = 5f;
        /// <summary>proposed</summary>
        public float emergencyFear = 5f;
        /// <summary>proposed: chance a move targets a random place instead of the best one.</summary>
        public float moveNoise = 0.15f;
        public int custodyMinDays = 2;
        public int custodyMaxDays = 6;
        public float custodySupportLossPerNight = 1f;
        public float custodyAutopilotEfficiency = 0.6f;
    }
}
