using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: a district's local issue, discovered in conversation (GDD §5.2); weighs heavily for the households it affects.</summary>
    [Serializable]
    public class LocalIssue
    {
        public int id;
        public string name = "";
        public int district;
        public int[] affectedConstituencies = Array.Empty<int>();
        public bool discovered;
    }
}
