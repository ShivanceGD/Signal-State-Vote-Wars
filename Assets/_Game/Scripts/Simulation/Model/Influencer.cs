using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: a named islander whose network listens to them (GDD §5.1, §5.3 step 2).</summary>
    [Serializable]
    public class Influencer
    {
        public int id;
        public string name;
        public int household;
        public int constituency;
        public bool won;
        public bool arrested;
        public bool protectedTonight;
        public int[] network = Array.Empty<int>();
    }
}
