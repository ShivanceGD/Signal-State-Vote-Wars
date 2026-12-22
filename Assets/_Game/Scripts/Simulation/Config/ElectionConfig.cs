using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: tuning for registration, polls, Poll Watchers and Election Day (GDD §4).</summary>
    [Serializable]
    public class ElectionConfig
    {
        public int seatsToWin = 11;
        public int landslideSeats = 15;
        public int clearWinSeats = 13;
        public float turnoutBase = 0.55f;
        public float turnoutInterest = 0.30f;
        public float turnoutFear = 0.40f;
        /// <summary>Fear's weight on turnout with two or more Poll Watchers, and with exactly one (GDD §4.4).</summary>
        public float watcherFearFactor = 0.5f;
        public float oneWatcherFearFactor = 0.75f;
        public float gotvBonus = 0.10f;
        public float ferryPenalty = 0.50f;
        public float turnoutMin = 0.05f;
        public float turnoutMax = 0.98f;
        public float choiceNoise = 10f;
        public float fraudRate = 0.08f;
        public int watchersToStopFraud = 2;
        /// <summary>Share of the fraud that still gets through with fewer watchers than that, but at least one.</summary>
        public float oneWatcherFraudFactor = 0.5f;
        public float pollMargin = 5f;
        public float canvassMargin = 2f;
        public int registerCloseDay = 50;
        public float registrationDrive = 0.15f;
        public string[] islandConstituencies = { "Kettle Isle", "Reedcutters' Stilts", "Prison Island", "Quill's Harbour", "Ferry Landing", "Monastery Reach" };
    }
}
