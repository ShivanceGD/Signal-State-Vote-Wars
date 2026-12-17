using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: an aired line, kept for the Echo effect, the newspaper and Marr's duel (GDD §6.7).</summary>
    [Serializable]
    public class Quote
    {
        public int id;
        public int day;
        public string text = "";
        public int mutations;
        public bool corrected;
    }
}
