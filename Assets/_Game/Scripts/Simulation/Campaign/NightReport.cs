using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: what happened overnight, for the War Room telegrams, the newspaper and the bot.</summary>
    public class NightReport
    {
        public int dayEnded;
        public List<RegimeMove> regimeMoves = new List<RegimeMove>();
        public List<string> telegrams = new List<string>();
        public int claimsExposed;
        /// <summary>The Sunday newspaper poll (GDD §9.3), or null on other days.</summary>
        public List<PollRow> newspaper;
        public int newspaperSeats;
    }
}
