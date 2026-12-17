using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: War Room costs and effects, and nightly resource income (GDD §9, §11.3).</summary>
    /// <remarks>Notes: cost arrays are indexed by <see cref="WarRoomActionKind"/>. Values marked "proposed" are not in the GDD yet.</remarks>
    [Serializable]
    public class WarRoomConfig
    {
        public int[] apCost = { 1, 2, 1, 1, 1, 2, 1, 1, 1, 1, 2, 2 };
        public int[] paperCost = { 20, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        public int[] partsCost = { 0, 50, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        public int[] fundsCost = { 0, 0, 0, 0, 0, 0, 0, 0, 10, 10, 20, 0 };
        public float leafletSupport = 5f;
        public float rallySupport = 12f;
        public float rallyInterest = 10f;
        public float canvassInterest = 5f;
        public int watchersPerTraining = 3;
        public int volunteersPerAp = 20;
        public int maxVolunteerAp = 3;
        /// <summary>proposed: AP from the crew in Act I (Wren's crew grows later).</summary>
        public int crewAp = 3;
        /// <summary>proposed: Smuggle supplies gives this much of each.</summary>
        public int smuggleFuel = 30;
        public int smugglePaper = 20;
        public int smuggleParts = 25;
        /// <summary>proposed: nightly income per constituency the Lantern leads.</summary>
        public int fundsPerLedSeat = 3;
        public int volunteersPerLedSeat = 2;
        /// <summary>proposed: starting resources.</summary>
        public float startFuel = 100f;
        public int startPaper = 40;
        public int startParts = 50;
        public int startFunds = 30;
        public int startVolunteers = 10;
        public int startFacts = 1;
        public int sabotageDays = 2;
    }
}
