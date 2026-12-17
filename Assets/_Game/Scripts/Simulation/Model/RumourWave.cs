using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: a rumour spreading along household links for a few nights (GDD §5.3 step 3, §6.7).</summary>
    [Serializable]
    public class RumourWave
    {
        public int quoteId;
        public int nightsLeft;
        public float supportPerStep;
        public int[] frontier = Array.Empty<int>();
        public bool mutated;
    }
}
