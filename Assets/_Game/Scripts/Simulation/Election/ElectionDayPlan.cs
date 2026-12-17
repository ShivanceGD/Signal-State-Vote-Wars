using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: the player's Election Day choices (GDD §4.8, §4.9).</summary>
    public class ElectionDayPlan
    {
        /// <summary>Poll Watchers per constituency id.</summary>
        public Dictionary<int, int> watchers = new Dictionary<int, int>();
        /// <summary>Constituencies that heard a get-out-the-vote broadcast.</summary>
        public HashSet<int> gotv = new HashSet<int>();
        /// <summary>Island constituencies whose voters Wren ferried.</summary>
        public HashSet<int> ferried = new HashSet<int>();
        public bool ferriesCancelled;
    }
}
