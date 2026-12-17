namespace SignalState.Simulation
{
    /// <summary>Purpose: one bot campaign's outcome.</summary>
    public class BotRunResult
    {
        public ulong seed;
        public int seats;
        public float nationalShare;
        public ElectionBand band;
        public int captures;
        public int claimsExposed;
        public float finalIntegrity;
        public float finalAwareness;
        /// <summary>Lantern seats by district, in district order.</summary>
        public int[] seatsByDistrict;
        /// <summary>Lantern-led seats in the Sunday newspapers, in order.</summary>
        public int[] newspaperSeats;
    }
}
