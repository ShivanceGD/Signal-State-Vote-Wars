using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: Awareness, the regime's stance, and its nightly utility-AI moves (GDD §10.1–10.2).</summary>
    /// <remarks>Notes: scoring weights are proposed (not in the GDD) and are tuned with the balance bot.</remarks>
    public static class RegimeAI
    {
        public static RegimeStance Stance(SimConfig c, float awareness)
        {
            var r = c.regime;
            return awareness >= r.crackdownAt ? RegimeStance.Crackdown
                 : awareness >= r.huntingAt ? RegimeStance.Hunting
                 : awareness >= r.concernedAt ? RegimeStance.Concerned
                 : RegimeStance.Dismissive;
        }

        /// <summary>Purpose: raise Awareness, scaled by the difficulty's growth (GDD §14.1).</summary>
        public static void AddAwareness(CampaignState s, SimConfig c, float amount)
            => s.awareness = SimMath.Clamp100(s.awareness + (amount > 0 ? amount * c.AwarenessGrowth : amount));

        /// <summary>Purpose: pick tonight's moves, best utility first, one of each kind.</summary>
        public static List<RegimeMove> ChooseMoves(CampaignState s, SimConfig c, SimRandom rng)
        {
            var stance = Stance(c, s.awareness);
            int count = c.regime.movesPerStance[(int)stance];
            var shares = new float[s.constituencies.Count];
            for (int i = 0; i < shares.Length; i++) shares[i] = ElectionSystem.ExpectedShare(s, c, i);

            int strongest = ArgMax(shares, x => x);
            int swing = ArgMax(shares, x => -System.Math.Abs(x - 50f));
            int hotDistrict = MostActiveDistrict(s);
            var options = new List<RegimeMove>
            {
                new RegimeMove { kind = RegimeMoveKind.CounterBroadcast, constituency = strongest, score = (shares[strongest] - 35f) / 10f },
                new RegimeMove { kind = RegimeMoveKind.Rations, constituency = swing, score = 1.2f - System.Math.Abs(shares[swing] - 50f) / 25f },
                new RegimeMove { kind = RegimeMoveKind.IntimidateVoters, constituency = swing, score = 1f - System.Math.Abs(shares[swing] - 50f) / 25f + s.awareness / 100f },
                new RegimeMove { kind = RegimeMoveKind.AddPatrols, district = hotDistrict, score = 0.6f + (s.day - s.districts[hotDistrict].lastBroadcastDay <= 1 ? 0.6f : 0f) },
            };
            if (stance >= RegimeStance.Concerned)
            {
                var target = s.influencers.Find(i => i.won && !i.arrested);
                if (target != null) options.Add(new RegimeMove { kind = RegimeMoveKind.ArrestInfluencer, influencer = target.id, constituency = target.constituency, score = 2f + s.awareness / 50f });
                int relayDistrict = s.districts.FindIndex(d => d.relays > 0);
                if (relayDistrict >= 0) options.Add(new RegimeMove { kind = RegimeMoveKind.RaidRelay, district = relayDistrict, score = 1.5f });
                int open = FactDesk.IsOpen(s, c) ? s.claims.FindAll(FactDesk.InFile).Count : 0;
                if (open > 0) options.Add(new RegimeMove { kind = RegimeMoveKind.ExposeClaim, score = 0.8f * open });
            }
            if (stance >= RegimeStance.Hunting)
                options.Add(new RegimeMove { kind = RegimeMoveKind.CurfewTown, district = hotDistrict, constituency = strongest, score = 1f + s.awareness / 100f });
            if (stance == RegimeStance.Crackdown && s.day >= c.districts[c.districts.Length - 1].actStartDay)
                options.Add(new RegimeMove { kind = RegimeMoveKind.StateOfEmergency, score = 3f });

            foreach (var o in options)
            {
                o.score += SimMath.Uniform(rng, 0f, 0.5f);
                if (rng.Chance(c.regime.moveNoise) && o.constituency >= 0) o.constituency = rng.Range(0, s.constituencies.Count);
            }
            options.Sort((a, b) => b.score.CompareTo(a.score));
            return options.GetRange(0, System.Math.Min(count, options.Count));
        }

        /// <summary>Purpose: carry out one move; sets its telegram text.</summary>
        /// <returns>Extra Fact Desk checks requested by the move.</returns>
        public static int Apply(CampaignState s, SimConfig c, RegimeMove m)
        {
            var r = c.regime;
            string place = m.constituency >= 0 ? s.constituencies[m.constituency].name : m.district >= 0 ? s.districts[m.district].name : "the Isles";
            switch (m.kind)
            {
                case RegimeMoveKind.ArrestInfluencer:
                    var inf = s.influencers[m.influencer];
                    if (inf.protectedTonight) { m.blocked = true; m.telegram = $"ARREST ATTEMPT IN {place.ToUpperInvariant()} FAILED. THE CREW HID {inf.name.ToUpperInvariant()}."; break; }
                    inf.arrested = true;
                    foreach (int hh in inf.network) OpinionSim.AddRegimeFear(s.households[hh], c.opinion.influencerArrestFear, $"{inf.name} was arrested");
                    m.telegram = $"{inf.name.ToUpperInvariant()} DETAINED FOR QUESTIONING. {place.ToUpperInvariant()} GOES QUIET.";
                    break;
                case RegimeMoveKind.CurfewTown:
                    s.constituencies[m.constituency].curfewTomorrow = true;
                    ForEach(s, m.constituency, h => OpinionSim.AddRegimeFear(h, r.curfewFear, "A curfew was declared"));
                    m.telegram = $"CURFEW DECLARED IN {place.ToUpperInvariant()}. LAMPS OUT AT DUSK.";
                    break;
                case RegimeMoveKind.RaidRelay:
                    s.districts[m.district].relays--;
                    m.telegram = $"RELAY TOWER IN {place.ToUpperInvariant()} FOUND AND TORN DOWN.";
                    break;
                case RegimeMoveKind.CounterBroadcast:
                    ForEach(s, m.constituency, h => { h.support = SimMath.ClampSupport(h.support - r.counterBroadcastSupport * (1f - h.trust / 200f)); h.lastReason = "State radio counter-broadcast"; });
                    m.telegram = $"STATE RADIO ANSWERS LANTERN RADIO IN {place.ToUpperInvariant()}.";
                    break;
                case RegimeMoveKind.Rations:
                    var con = s.constituencies[m.constituency];
                    ForEach(s, m.constituency, h => { h.support = SimMath.ClampSupport(h.support - c.opinion.rationsSupport); h.lastReason = "The regime handed out rations"; });
                    con.rationsRemaining += c.opinion.rationsSupport;
                    con.rationsNights = c.opinion.rationsNights;
                    m.telegram = $"RATION TRUCKS ARRIVE IN {place.ToUpperInvariant()}. FLOUR AND A PORTRAIT OF HALE.";
                    break;
                case RegimeMoveKind.AddPatrols:
                    var d = s.districts[m.district];
                    d.patrolLevel = System.Math.Min(d.patrolLevel + 1, 3);
                    m.telegram = $"MORE CUTTERS ORDERED TO {place.ToUpperInvariant()}.";
                    break;
                case RegimeMoveKind.ExposeClaim:
                    m.telegram = "THE FACT DESK WORKS LATE TONIGHT.";
                    return c.broadcast.factDeskPressExtraChecks;
                case RegimeMoveKind.IntimidateVoters:
                    ForEach(s, m.constituency, h => OpinionSim.AddRegimeFear(h, r.intimidateFear, "Soldiers knocked on doors"));
                    m.telegram = $"SOLDIERS GO DOOR TO DOOR IN {place.ToUpperInvariant()}.";
                    break;
                case RegimeMoveKind.StateOfEmergency:
                    foreach (var h in s.households) OpinionSim.AddRegimeFear(h, r.emergencyFear, "A state of emergency was declared");
                    m.telegram = "STATE OF EMERGENCY. THE ADMIRAL WILL ADDRESS THE NATION.";
                    break;
            }
            return 0;
        }

        /// <summary>Purpose: the nightly fall of Awareness: a share of its value with a floor, doubled after a quiet day (GDD §10.1).</summary>
        public static void NightlyDecay(CampaignState s, SimConfig c, bool quietDay)
        {
            var r = c.regime;
            float fall = System.Math.Max(s.awareness * r.nightlyAwarenessDecayShare, r.nightlyAwarenessDecayMin);
            if (quietDay) fall *= r.quietDayDecayFactor;
            s.awareness = SimMath.Clamp100(s.awareness - fall);
        }

        /// <summary>Purpose: a Lie Low day: Awareness drops by a fixed amount, or to the top of the stance below if that is lower (GDD §10.1).</summary>
        public static void LieLow(CampaignState s, SimConfig c)
        {
            var r = c.regime;
            float target = s.awareness - r.lieLowAwareness;
            float floorOfStance = s.awareness >= r.crackdownAt ? r.crackdownAt : s.awareness >= r.huntingAt ? r.huntingAt : s.awareness >= r.concernedAt ? r.concernedAt : 0f;
            if (floorOfStance > 0f) target = System.Math.Min(target, floorOfStance - 1f);
            s.awareness = SimMath.Clamp100(target);
        }

        /// <returns>Custody length in days, from Awareness and the difficulty's range (GDD §10.6).</returns>
        public static int CustodyDays(CampaignState s, SimConfig c)
        {
            var r = c.regime;
            return r.custodyMinDays + (int)System.Math.Round((r.custodyMaxDays - r.custodyMinDays) * s.awareness / 100f);
        }

        private static void ForEach(CampaignState s, int constituency, System.Action<Household> act)
        {
            var con = s.constituencies[constituency];
            for (int i = con.firstHousehold; i < con.firstHousehold + con.householdCount; i++) act(s.households[i]);
        }

        private static int ArgMax(float[] values, System.Func<float, float> key)
        {
            int best = 0;
            for (int i = 1; i < values.Length; i++) if (key(values[i]) > key(values[best])) best = i;
            return best;
        }

        private static int MostActiveDistrict(CampaignState s)
        {
            int best = 0;
            for (int i = 1; i < s.districts.Count; i++) if (s.districts[i].lastBroadcastDay > s.districts[best].lastBroadcastDay) best = i;
            return best;
        }
    }
}
