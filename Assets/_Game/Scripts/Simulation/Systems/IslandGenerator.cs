using System;
using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: build a new campaign's island (districts, constituencies, households, links, influencers) from the config and a seed.</summary>
    /// <remarks>Usage: <c>IslandGenerator.Create(config, seed)</c>. Deterministic: the same seed and config always give the same island.
    /// Notes: households are numbered district by district, constituency by constituency, so a district scene can map its houses to a contiguous index range.</remarks>
    public static class IslandGenerator
    {
        public static CampaignState Create(SimConfig config, ulong seed)
        {
            var rng = new SimRandom(seed);
            var o = config.opinion;
            var s = new CampaignState { seed = (long)seed, electionDay = config.campaignDays };
            s.integrity = config.broadcast.integrityStart;
            s.voice = config.broadcast.voiceMax;
            var w = config.warRoom;
            s.resources = new CampaignResources
            {
                fuel = w.startFuel, paper = w.startPaper, parts = w.startParts, funds = w.startFunds, volunteers = w.startVolunteers
            };
            s.resources.evidence[(int)EvidenceKind.Fact] = w.startFacts;
            var islands = new HashSet<string>(config.election.islandConstituencies);

            for (int d = 0; d < config.districts.Length; d++)
            {
                var setup = config.districts[d];
                var district = new District { id = d, name = setup.name, firstConstituency = s.constituencies.Count, constituencyCount = setup.constituencies.Length };
                s.districts.Add(district);
                int seats = setup.constituencies.Length;
                for (int c = 0; c < seats; c++)
                {
                    int count = setup.households / seats + (c < setup.households % seats ? 1 : 0);
                    var con = new Constituency { id = s.constituencies.Count, name = setup.constituencies[c], district = d, firstHousehold = s.households.Count, householdCount = count };
                    s.constituencies.Add(con);
                    float seatLean = setup.startLean + SimMath.Gaussian(rng, 0f, 8f);
                    bool island = islands.Contains(con.name);
                    for (int h = 0; h < count; h++)
                        s.households.Add(CreateHousehold(config, rng, s.households.Count, con.id, d, seatLean, setup.voterTypeMix, island));
                }
                for (int i = 0; i < setup.localIssues.Length; i++)
                {
                    // proposed: each local issue affects about half of the district's constituencies.
                    var affected = new List<int>();
                    for (int c = 0; c < seats; c++)
                        if ((c + i) % 2 == 0 || seats == 1) affected.Add(district.firstConstituency + c);
                    s.localIssues.Add(new LocalIssue { id = s.localIssues.Count, name = setup.localIssues[i], district = d, affectedConstituencies = affected.ToArray() });
                }
            }

            BuildLinks(s, config, rng);
            BuildInfluencers(s, config, rng);
            s.rngState = (long)rng.State;
            return s;
        }

        private static Household CreateHousehold(SimConfig config, SimRandom rng, int id, int constituency, int district, float lean, float[] mix, bool island)
        {
            var o = config.opinion;
            var type = PickType(rng, mix);
            var profile = config.voterTypes[(int)type];
            var h = new Household
            {
                id = id, constituency = constituency, district = district, voterType = type, island = island,
                mood = (Mood)rng.Range(0, 4),
                support = SimMath.ClampSupport(SimMath.Gaussian(rng, lean, o.supportSpread)),
                fear = SimMath.Clamp100(SimMath.Gaussian(rng, profile.startFear, o.startFearSpread)),
                interest = SimMath.Clamp100(SimMath.Gaussian(rng, o.startInterest, o.startInterestSpread)),
                trust = SimMath.Clamp100(SimMath.Gaussian(rng, o.startTrust, o.startTrustSpread)),
                registered = rng.Chance(o.startRegistered),
                voters = rng.Range(o.minVoters, o.maxVoters + 1),
            };
            for (int i = 0; i < 4; i++)
                h.values[i] = SimMath.Clamp(profile.values[i] + SimMath.Uniform(rng, -0.1f, 0.1f), o.issueFitMin, 1.5f);
            return h;
        }

        private static VoterType PickType(SimRandom rng, float[] mix)
        {
            float total = 0f;
            foreach (float m in mix) total += m;
            double roll = rng.NextDouble() * total;
            for (int i = 0; i < mix.Length; i++)
            {
                roll -= mix[i];
                if (roll < 0) return (VoterType)i;
            }
            return VoterType.Veterans;
        }

        private static void BuildLinks(CampaignState s, SimConfig config, SimRandom rng)
        {
            var o = config.opinion;
            var sets = new List<HashSet<int>>(s.households.Count);
            for (int i = 0; i < s.households.Count; i++) sets.Add(new HashSet<int>());
            foreach (var h in s.households)
            {
                int want = rng.Range(o.minLinks, o.maxLinks + 1);
                var con = s.constituencies[h.constituency];
                var dist = s.districts[h.district];
                int guard = 0;
                while (sets[h.id].Count < want && guard++ < 50)
                {
                    int other;
                    if (rng.Chance(o.crossConstituencyLinkChance) && dist.constituencyCount > 1)
                    {
                        var oc = s.constituencies[dist.firstConstituency + rng.Range(0, dist.constituencyCount)];
                        other = oc.firstHousehold + rng.Range(0, oc.householdCount);
                    }
                    else other = con.firstHousehold + rng.Range(0, con.householdCount);
                    if (other == h.id || sets[other].Count >= o.maxLinks + 2) continue;
                    sets[h.id].Add(other);
                    sets[other].Add(h.id);
                }
            }
            for (int i = 0; i < s.households.Count; i++)
            {
                var arr = new int[sets[i].Count];
                sets[i].CopyTo(arr);
                Array.Sort(arr); // HashSet order is not guaranteed; sort for determinism.
                s.households[i].links = arr;
            }
        }

        private static string InfluencerName(SimConfig config, CampaignState s, Constituency con)
        {
            var setup = config.districts[con.district];
            int local = con.id - s.districts[con.district].firstConstituency;
            return local < setup.influencerNames.Length && !string.IsNullOrEmpty(setup.influencerNames[local])
                ? setup.influencerNames[local]
                : "Influencer of " + con.name;
        }

        private static void BuildInfluencers(CampaignState s, SimConfig config, SimRandom rng)
        {
            foreach (var con in s.constituencies)
            {
                int home = con.firstHousehold + rng.Range(0, con.householdCount);
                var network = new List<int>();
                int size = Math.Min(config.opinion.influencerNetworkSize, con.householdCount - 1);
                int start = rng.Range(0, con.householdCount);
                for (int k = 0; network.Count < size && k < con.householdCount; k++)
                {
                    int hh = con.firstHousehold + (start + k) % con.householdCount;
                    if (hh != home) network.Add(hh);
                }
                var inf = new Influencer { id = s.influencers.Count, name = InfluencerName(config, s, con), household = home, constituency = con.id, network = network.ToArray() };
                s.influencers.Add(inf);
                foreach (int hh in inf.network) s.households[hh].influencer = inf.id;
            }
        }
    }
}
