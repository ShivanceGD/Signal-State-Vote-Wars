using System.Text;

namespace SignalState.Simulation
{
    /// <summary>Purpose: what the player reads when inspecting a house: family name, voter type, values, mood, Trust, registration, the last broadcast heard and why it last changed (GDD §5.4).</summary>
    /// <remarks>Usage: the house card in the HUD calls <see cref="Title"/> and <see cref="Body"/>. Pure C#, no Unity.
    /// Notes: family names are made from the campaign seed and the household id, so they are the same in every session of one campaign and are not stored in the save.</remarks>
    public static class HouseInspection
    {
        // Invented island surnames (fictional setting, Bible Part 10).
        private static readonly string[] Surnames =
        {
            "Vell", "Finch", "Doran", "Ibbot", "Marrow", "Kettle", "Hale", "Tarn", "Orrin", "Pell", "Quill", "Sable", "Wick", "Garrow", "Lune", "Brine",
            "Corry", "Dunmore", "Eller", "Fenn", "Gant", "Harrow", "Isley", "Joss", "Kemble", "Larch", "Mossop", "Nettle", "Oakes", "Penhale", "Rook", "Skerry",
            "Thrush", "Umber", "Varley", "Wren-Hollow", "Yarrow", "Ashby", "Bolt", "Cray", "Drift", "Eddow", "Fathom", "Gull", "Holm", "Inch", "Jetty", "Keel",
        };

        private static readonly string[] VoterTypeNames = { "Fishermen", "Dockworkers", "Farmers", "Veterans", "Students and young families", "Civil servants" };

        /// <returns>The household's family name.</returns>
        public static string FamilyName(CampaignState s, int household)
        {
            ulong x = (ulong)s.seed * 0x9E3779B97F4A7C15UL + (ulong)(household + 1) * 0xD6E8FEB86659FD93UL;
            x ^= x >> 32; x *= 0xD6E8FEB86659FD93UL; x ^= x >> 32;
            return Surnames[(int)(x % (ulong)Surnames.Length)];
        }

        /// <returns>The card's heading: the family and where they live.</returns>
        public static string Title(CampaignState s, int household)
        {
            var h = s.households[household];
            return $"The {FamilyName(s, household)} house · {s.constituencies[h.constituency].name}";
        }

        /// <returns>The card's lines, one fact per line.</returns>
        public static string Body(CampaignState s, int household)
        {
            var h = s.households[household];
            var sb = new StringBuilder();
            sb.Append($"{VoterTypeNames[(int)h.voterType]} · mood: {h.mood}").Append('\n');
            // The two values that weigh most with this household.
            int first = 0, second = -1;
            for (int i = 1; i < h.values.Length; i++) if (h.values[i] > h.values[first]) first = i;
            for (int i = 0; i < h.values.Length; i++) if (i != first && (second < 0 || h.values[i] > h.values[second])) second = i;
            sb.Append($"Cares most about {(Issue)first}, then {(Issue)second}").Append('\n');
            sb.Append($"Trust in Lantern Radio: {h.trust:0}").Append('\n');
            sb.Append(h.registered ? "Registered to vote" : "Not registered to vote").Append('\n');
            sb.Append(h.lastBroadcastDay > 0 ? $"Last heard Lantern Radio on Day {h.lastBroadcastDay}" : "Has not heard Lantern Radio yet").Append('\n');
            if (h.influencer >= 0) sb.Append($"Listens to {s.influencers[h.influencer].name}").Append('\n');
            sb.Append(string.IsNullOrEmpty(h.lastReason) ? "Nothing has changed their mind yet." : "Last change: " + h.lastReason);
            return sb.ToString();
        }
    }
}
