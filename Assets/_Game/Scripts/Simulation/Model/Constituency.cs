using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: one of the 21 seats (GDD §4.2); a group of households.</summary>
    [Serializable]
    public class Constituency
    {
        public int id;
        public string name;
        public int district;
        public int firstHousehold;
        public int householdCount;
        public int pollWatchers;
        /// <summary>Regime rations: Support offset still to fade back, and nights left (GDD §5.3 step 4).</summary>
        public float rationsRemaining;
        public int rationsNights;
        /// <summary>Leaflets or a rally planned for tomorrow (GDD §9.2).</summary>
        public float pendingSupport;
        public float pendingInterest;
        public bool curfewTomorrow;
    }
}
