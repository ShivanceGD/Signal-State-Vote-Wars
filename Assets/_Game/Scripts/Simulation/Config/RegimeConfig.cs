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
        /// <summary>Awareness falls every night by this share of its value, and by at least <see cref="nightlyAwarenessDecayMin"/> (GDD §10.1). Both 0 = off.</summary>
        public float nightlyAwarenessDecayShare = 0.10f;
        public float nightlyAwarenessDecayMin = 2f;
        /// <summary>The nightly fall is multiplied by this after a quiet day.</summary>
        public float quietDayDecayFactor = 2f;
        /// <summary>A Lie Low day drops Awareness by this, or to the top of the stance below if that is lower.</summary>
        public float lieLowAwareness = 8f;
        /// <summary>A broadcast adds the area's Heat after it, divided by this and rounded down.</summary>
        public float broadcastAwarenessHeatDivisor = 25f;
        public float lockdownAwareness = 5f;
        public float leafletAwareness = 2f;
        public float rallyAwareness = 6f;
        public float escapeAwareness = 15f;
        /// <summary>proposed</summary>
        public float captureAwareness = 10f;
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
