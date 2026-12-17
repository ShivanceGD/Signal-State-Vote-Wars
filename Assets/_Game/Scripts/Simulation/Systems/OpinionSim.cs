using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: the overnight opinion update for all households (GDD §5.3).</summary>
    /// <remarks>Usage: <see cref="Campaign"/> calls <see cref="RunNight"/> after the regime turn.
    /// Notes: word of mouth reads a snapshot taken before any change, so the result does not depend on household order. Deterministic for a given SimRandom state.</remarks>
    public static class OpinionSim
    {
        public static void RunNight(CampaignState s, SimConfig c, SimRandom rng)
        {
            WordOfMouth(s, c);
            Influencers(s, c);
            Rumours(s, c, rng);
            RationsFade(s);
            FearDecay(s, c);
            StateRadio(s, c);
        }

        /// <summary>Purpose: the regime's everyday propaganda pulls Support back each night (GDD §5.3).</summary>
        private static void StateRadio(CampaignState s, SimConfig c)
        {
            float pull = c.opinion.stateRadioPull;
            if (pull <= 0f) return;
            foreach (var h in s.households) h.support = SimMath.ClampSupport(h.support - pull * (1f - h.trust / 200f));
        }

        /// <summary>Purpose: each household moves toward the trust-weighted average Support of its links.</summary>
        public static void WordOfMouth(CampaignState s, SimConfig c)
        {
            var hs = s.households;
            var snapshot = new float[hs.Count];
            for (int i = 0; i < hs.Count; i++) snapshot[i] = hs[i].support;
            float rate = c.opinion.wordOfMouthRate, baseW = c.opinion.trustWeightBase;
            for (int i = 0; i < hs.Count; i++)
            {
                var h = hs[i];
                if (h.links.Length == 0) continue;
                float sum = 0f, wsum = 0f;
                foreach (int l in h.links)
                {
                    float w = baseW + hs[l].trust / 100f;
                    sum += snapshot[l] * w;
                    wsum += w;
                }
                h.support = SimMath.ClampSupport(snapshot[i] + rate * (sum / wsum - snapshot[i]));
            }
        }

        private static void Influencers(CampaignState s, SimConfig c)
        {
            foreach (var inf in s.influencers)
            {
                if (!inf.won || inf.arrested) continue;
                foreach (int hh in inf.network)
                    s.households[hh].support = SimMath.ClampSupport(s.households[hh].support + c.opinion.influencerNightly);
            }
        }

        private static void Rumours(CampaignState s, SimConfig c, SimRandom rng)
        {
            for (int r = s.rumours.Count - 1; r >= 0; r--)
            {
                var wave = s.rumours[r];
                if (rng.Chance(c.opinion.rumourMutationChance))
                {
                    wave.mutated = true;
                    var q = s.quotes.Find(x => x.id == wave.quoteId);
                    if (q != null) q.mutations++;
                }
                var next = new List<int>();
                var seen = new HashSet<int>(wave.frontier);
                foreach (int hh in wave.frontier)
                    foreach (int l in s.households[hh].links)
                    {
                        if (!seen.Add(l)) continue;
                        var h = s.households[l];
                        // A mutated quote helps less: people heard a distorted version (GDD §6.7).
                        float step = wave.mutated ? wave.supportPerStep * 0.5f : wave.supportPerStep;
                        h.support = SimMath.ClampSupport(h.support + step);
                        h.lastReason = wave.mutated ? "Heard a garbled version of a Lantern rumour" : "Heard a Lantern rumour from a neighbour";
                        if (next.Count < 60) next.Add(l);
                    }
                next.Sort();
                wave.frontier = next.ToArray();
                if (--wave.nightsLeft <= 0 || wave.frontier.Length == 0) s.rumours.RemoveAt(r);
            }
        }

        private static void RationsFade(CampaignState s)
        {
            foreach (var con in s.constituencies)
            {
                if (con.rationsNights <= 0) continue;
                float back = con.rationsRemaining / con.rationsNights;
                for (int h = con.firstHousehold; h < con.firstHousehold + con.householdCount; h++)
                    s.households[h].support = SimMath.ClampSupport(s.households[h].support + back);
                con.rationsRemaining -= back;
                con.rationsNights--;
            }
        }

        private static void FearDecay(CampaignState s, SimConfig c)
        {
            foreach (var h in s.households)
            {
                if (!h.fearAddedTonight) h.fear = SimMath.Clamp100(h.fear - c.opinion.fearDecayPerNight);
                h.fearAddedTonight = false;
            }
        }

        /// <summary>Purpose: add Fear from a regime move and stop tonight's decay there.</summary>
        public static void AddRegimeFear(Household h, float amount, string reason)
        {
            h.fear = SimMath.Clamp100(h.fear + amount);
            h.fearAddedTonight = true;
            h.lastReason = reason;
        }
    }
}
