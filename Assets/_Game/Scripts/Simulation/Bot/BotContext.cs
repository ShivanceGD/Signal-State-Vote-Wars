using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: what a bot strategy can see and do on a given day: the campaign, a decision generator, and helpers.</summary>
    public class BotContext
    {
        public Campaign Campaign { get; }
        public BotOptions Options { get; }
        /// <summary>Separate from the campaign's generator, so bot choices never shift simulation rolls.</summary>
        public SimRandom Rng { get; }
        public bool CapturedToday { get; private set; }
        public int Exposures { get; set; }

        public BotContext(Campaign campaign, BotOptions options, ulong seed)
        {
            Campaign = campaign;
            Options = options;
            Rng = new SimRandom(seed ^ 0xB07B07UL);
        }

        public CampaignState S => Campaign.State;
        public SimConfig C => Campaign.Config;
        public int District => Campaign.ActDistrict;

        public void NewDay() => CapturedToday = false;

        /// <summary>Purpose: broadcast at a constituency with the abstract reach, then roll the bot's capture model.</summary>
        public BroadcastResult Broadcast(int constituency, BroadcastPlan plan)
        {
            if (CapturedToday) return BroadcastResult.Fail("Captured.");
            int district = S.constituencies[constituency].district;
            var r = Campaign.Broadcast(plan, ReachModel.ForConstituency(S, constituency), district);
            if (!r.success) return r;
            if (r.dfBoats >= 2)
            {
                var d = S.districts[district];
                float chance = Options.captureChanceAtHighHeat + Options.captureChancePerPatrolLevel * d.patrolLevel - (d.scouted ? Options.scoutedCaptureReduction : 0f);
                if (Rng.Chance(chance)) { Campaign.Capture(); CapturedToday = true; }
            }
            return r;
        }

        /// <returns>Constituency ids of a district.</returns>
        public IEnumerable<int> Seats(int district)
        {
            var d = S.districts[district];
            for (int c = d.firstConstituency; c < d.firstConstituency + d.constituencyCount; c++) yield return c;
        }

        /// <summary>Purpose: the seat in a district that is closest to flipping (lowest average Support that is still below the win line, else the weakest).</summary>
        public int SwingSeat(int district, float winLine = 15f)
        {
            int best = -1; float bestSup = float.MaxValue;
            foreach (int c in Seats(district))
            {
                float sup = Campaign.AverageSupport(c);
                float key = sup < winLine ? winLine - sup : 1000f + sup;
                if (key < bestSup) { bestSup = key; best = c; }
            }
            return best;
        }

        /// <summary>Purpose: an honest plan that fits the seat's most common voter type.</summary>
        public BroadcastPlan HonestPlan(int constituency, BroadcastLength length)
        {
            var plan = new BroadcastPlan { length = length };
            var type = MainType(constituency);
            var profile = C.voterTypes[(int)type];
            plan.tone = profile.likedTones.Length > 0 && (profile.likedTones[0] == Tone.Hopeful || profile.likedTones[0] == Tone.Solemn) ? profile.likedTones[0] : Tone.Hopeful;
            plan.issue = (Issue)ArgMax(profile.values);
            int local = S.localIssues.FindIndex(li => li.discovered && System.Array.IndexOf(li.affectedConstituencies, constituency) >= 0);
            if (local >= 0) plan.localIssue = local;
            AddEvidence(plan, EvidenceKind.Fact);
            AddEvidence(plan, EvidenceKind.Testimony);
            return plan;
        }

        public void AddEvidence(BroadcastPlan plan, EvidenceKind kind)
        {
            int inPlan = 0;
            foreach (var e in plan.evidence) if (e == kind) inPlan++;
            if (plan.evidence.Count < C.broadcast.maxEvidence && S.resources.evidence[(int)kind] > inPlan) plan.evidence.Add(kind);
        }

        public VoterType MainType(int constituency)
        {
            var con = S.constituencies[constituency];
            var counts = new int[6];
            for (int i = con.firstHousehold; i < con.firstHousehold + con.householdCount; i++) counts[(int)S.households[i].voterType]++;
            int best = 0;
            for (int i = 1; i < 6; i++) if (counts[i] > counts[best]) best = i;
            return (VoterType)best;
        }

        /// <summary>Purpose: try to win the district's most persuadable influencer (one conversation a day).</summary>
        public void TalkToInfluencer(int district)
        {
            foreach (int c in Seats(district))
            {
                var inf = S.influencers[c];
                if (!inf.won && !inf.arrested && Campaign.TryWinInfluencer(inf.id, out _)) return;
            }
        }

        /// <summary>Purpose: try a War Room order; ignores failures.</summary>
        public bool Try(WarRoomActionKind kind, int constituency = -1, int district = -1, int influencer = -1)
            => Campaign.Order(new WarRoomOrder { kind = kind, constituency = constituency, district = district, influencer = influencer }).success;

        /// <summary>Purpose: put 2 Poll Watchers on the closest races until they run out.</summary>
        public ElectionDayPlan WatchersOnClosestRaces(bool gotvEverywhere)
        {
            var plan = new ElectionDayPlan();
            var order = new List<int>();
            for (int i = 0; i < S.constituencies.Count; i++) order.Add(i);
            order.Sort((a, b) => System.Math.Abs(ElectionSystem.ExpectedShare(S, C, a) - 50f).CompareTo(System.Math.Abs(ElectionSystem.ExpectedShare(S, C, b) - 50f)));
            int left = S.resources.pollWatchersUnassigned;
            foreach (int c in order)
            {
                if (left < C.election.watchersToStopFraud) break;
                plan.watchers[c] = C.election.watchersToStopFraud;
                left -= C.election.watchersToStopFraud;
            }
            // GOTV: Wren can reach about one district on Election Day; pick the one with most close seats.
            if (gotvEverywhere)
            {
                int bestD = 0, bestClose = -1;
                for (int d = 0; d < S.districts.Count; d++)
                {
                    int close = 0;
                    foreach (int c in Seats(d)) if (System.Math.Abs(ElectionSystem.ExpectedShare(S, C, c) - 50f) < 8f) close++;
                    if (close > bestClose) { bestClose = close; bestD = d; }
                }
                foreach (int c in Seats(bestD)) plan.gotv.Add(c);
            }
            foreach (int c in order) if (S.households[S.constituencies[c].firstHousehold].island) plan.ferried.Add(c);
            return plan;
        }

        private static int ArgMax(float[] v)
        {
            int b = 0;
            for (int i = 1; i < v.Length; i++) if (v[i] > v[b]) b = i;
            return b;
        }
    }
}
