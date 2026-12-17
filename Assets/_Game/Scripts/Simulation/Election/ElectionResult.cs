using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: the whole election's outcome (GDD §4.5).</summary>
    public class ElectionResult
    {
        public List<ConstituencyResult> constituencies = new List<ConstituencyResult>();
        public int lanternSeats;
        public float nationalShare;
        public ElectionBand band;
        public bool Won => band != ElectionBand.Loss;
    }
}
