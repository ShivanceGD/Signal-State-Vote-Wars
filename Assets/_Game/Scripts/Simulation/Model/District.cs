using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: one of the four districts (GDD §3.1, §4.2); holds the per-district day state.</summary>
    [Serializable]
    public class District
    {
        public int id;
        public string name;
        public int firstConstituency;
        public int constituencyCount;
        /// <summary>Heat from broadcasts today (GDD §6.5).</summary>
        public float heat;
        public bool lockdown;
        public int relays;
        public int patrolLevel;
        public bool scouted;
        /// <summary>Has ever heard Lantern Radio (for Rumours of Capture, GDD §6.6).</summary>
        public bool knowsLantern;
        public int lastBroadcastDay = -100;
        /// <summary>Strongest broadcast impact here, to decide if silence builds Anticipation.</summary>
        public bool strongBroadcastRecently;
        public int sabotagedUntilDay = -1;
    }
}
