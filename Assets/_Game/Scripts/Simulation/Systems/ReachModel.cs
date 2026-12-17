using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: an abstract broadcast reach for when there is no 3D world (balance bot, tests, War Room previews).</summary>
    /// <remarks>Notes: proposed model. The target constituency hears it clearly; the rest of the district faintly (more with a relay tower).</remarks>
    public static class ReachModel
    {
        public const float TargetClarity = 1f;
        public const float NeighbourClarity = 0.35f;
        public const float NeighbourClarityWithRelay = 0.7f;

        public static List<ReachEntry> ForConstituency(CampaignState s, int constituency)
        {
            var list = new List<ReachEntry>();
            var con = s.constituencies[constituency];
            var dist = s.districts[con.district];
            float neighbour = dist.relays > 0 ? NeighbourClarityWithRelay : NeighbourClarity;
            for (int c = dist.firstConstituency; c < dist.firstConstituency + dist.constituencyCount; c++)
            {
                var other = s.constituencies[c];
                float clarity = c == constituency ? TargetClarity : neighbour;
                for (int h = other.firstHousehold; h < other.firstHousehold + other.householdCount; h++)
                    list.Add(new ReachEntry(h, clarity));
            }
            return list;
        }
    }
}
