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
        public float watcherFearFactor = 0.5f;
        public float gotvBonus = 0.10f;
        public float ferryPenalty = 0.50f;
        public float turnoutMin = 0.05f;
        public float turnoutMax = 0.98f;
        public float choiceNoise = 10f;
        public float fraudRate = 0.08f;
        public int watchersToStopFraud = 2;
        public float pollMargin = 5f;
        public float canvassMargin = 2f;
        public int registerCloseDay = 50;
        public float registrationDrive = 0.15f;
        public string[] islandConstituencies = { "Kettle Isle", "Reedcutters' Stilts", "Prison Island", "Quill's Harbour", "Ferry Landing", "Monastery Reach" };
    }
}
