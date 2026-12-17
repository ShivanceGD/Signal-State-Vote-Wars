namespace SignalState.Simulation
{
    /// <summary>Purpose: calendar rules: acts, Sundays, register close, Election Eve and Day (GDD §3.1).</summary>
    public static class CampaignClock
    {
        public static bool IsSunday(SimConfig c, int day) => day > 0 && day % c.sundayEvery == 0;
        public static bool RegisterOpen(SimConfig c, int day) => day < c.election.registerCloseDay;
        public static bool IsElectionEve(CampaignState s) => s.day == s.electionDay - 1;
        public static bool IsElectionDay(CampaignState s) => s.day >= s.electionDay;

        /// <returns>The district index whose act contains this day (0 for the Prologue).</returns>
        public static int ActDistrict(SimConfig c, int day)
        {
            int act = 0;
            for (int i = 0; i < c.districts.Length; i++) if (day >= c.districts[i].actStartDay) act = i;
            return act;
        }

        /// <returns>The act number: 0 = Prologue, 1–4 = Acts I–IV, 5 = Election Day.</returns>
        public static int Act(SimConfig c, CampaignState s)
            => s.day <= 0 ? 0 : IsElectionDay(s) ? 5 : ActDistrict(c, s.day) + 1;
    }
}
