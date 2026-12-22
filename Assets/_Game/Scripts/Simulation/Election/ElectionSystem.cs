using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: registration, polls, Poll Watchers and the Election Day vote and count (GDD §4).</summary>
    public static class ElectionSystem
    {
        /// <returns>The chance this registered household goes to vote (GDD §4.4 step 1).</returns>
        /// <param name="watchers">Poll Watchers in the household's constituency: none, one, or two and more each count differently.</param>
        public static float Turnout(SimConfig c, Household h, int watchers, bool gotv, bool ferriesCancelled, bool ferried)
        {
            var e = c.election;
            float watcherFactor = watchers >= e.watchersToStopFraud ? e.watcherFearFactor : watchers >= 1 ? e.oneWatcherFearFactor : 1f;
            float t = e.turnoutBase + e.turnoutInterest * h.interest / 100f
                      - e.turnoutFear * h.fear / 100f * watcherFactor
                      + (gotv ? e.gotvBonus : 0f)
                      - (h.island && ferriesCancelled && !ferried ? e.ferryPenalty : 0f);
            return SimMath.Clamp(t, e.turnoutMin, e.turnoutMax);
        }

        /// <summary>Purpose: the expected Lantern share among likely voters (no randomness); basis for polls and the bot.</summary>
        public static float ExpectedShare(CampaignState s, SimConfig c, int constituency)
        {
            var con = s.constituencies[constituency];
            float lantern = 0f, total = 0f;
            float noise = c.election.choiceNoise;
            for (int i = con.firstHousehold; i < con.firstHousehold + con.householdCount; i++)
            {
                var h = s.households[i];
                if (!h.registered) continue;
                float votes = h.voters * Turnout(c, h, 0, false, false, false);
                // P(Support + U(−n, n) > 0)
                float p = SimMath.Clamp((h.support + noise) / (2f * noise), 0f, 1f);
                lantern += votes * p;
                total += votes;
            }
            return total > 0 ? 100f * lantern / total : 0f;
        }

        /// <summary>Purpose: a poll of every constituency with the given margin of error (GDD §4.7, §9.3).</summary>
        public static List<PollRow> Poll(CampaignState s, SimConfig c, SimRandom rng, float margin)
        {
            var rows = new List<PollRow>();
            foreach (var con in s.constituencies)
                rows.Add(PollOne(s, c, rng, con.id, margin));
            return rows;
        }

        public static PollRow PollOne(CampaignState s, SimConfig c, SimRandom rng, int constituency, float margin)
            => new PollRow { constituency = constituency, margin = margin, lanternShare = SimMath.Clamp(ExpectedShare(s, c, constituency) + SimMath.Uniform(rng, -margin, margin), 0f, 100f) };

        /// <returns>Projected Lantern seats from a poll.</returns>
        public static int ProjectedSeats(List<PollRow> poll)
        {
            int n = 0;
            foreach (var r in poll) if (r.LanternAhead) n++;
            return n;
        }

        /// <summary>Purpose: register more households in a constituency (Registration Drive, GDD §4.6). Does nothing after the register closes.</summary>
        /// <returns>Households newly registered.</returns>
        public static int RegistrationDrive(CampaignState s, SimConfig c, int constituency)
        {
            if (s.day >= c.election.registerCloseDay) return 0;
            var con = s.constituencies[constituency];
            int target = (int)System.Math.Ceiling(con.householdCount * c.election.registrationDrive);
            int added = 0;
            for (int i = con.firstHousehold; i < con.firstHousehold + con.householdCount && added < target; i++)
                if (!s.households[i].registered) { s.households[i].registered = true; added++; }
            return added;
        }

        public static float RegisteredShare(CampaignState s, int constituency)
        {
            var con = s.constituencies[constituency];
            int n = 0;
            for (int i = con.firstHousehold; i < con.firstHousehold + con.householdCount; i++) if (s.households[i].registered) n++;
            return (float)n / con.householdCount;
        }

        /// <summary>Purpose: hold the election: turnout, choice, fraud, count (GDD §4.4–4.5).</summary>
        /// <remarks>Notes: uses and advances the campaign's seeded generator; marks the campaign's election as held.</remarks>
        public static ElectionResult Hold(CampaignState s, SimConfig c, SimRandom rng, ElectionDayPlan plan)
        {
            var e = c.election;
            var result = new ElectionResult();
            int lanternTotal = 0, validTotal = 0;
            foreach (var con in s.constituencies)
            {
                plan.watchers.TryGetValue(con.id, out int watchers);
                var r = new ConstituencyResult { constituency = con.id };
                for (int i = con.firstHousehold; i < con.firstHousehold + con.householdCount; i++)
                {
                    var h = s.households[i];
                    r.eligibleVoters += h.voters;
                    if (!h.registered) continue;
                    float t = Turnout(c, h, watchers, plan.gotv.Contains(con.id), plan.ferriesCancelled, plan.ferried.Contains(con.id));
                    if (!rng.Chance(t)) continue;
                    r.turnoutVoters += h.voters;
                    if (h.support + SimMath.Uniform(rng, -e.choiceNoise, e.choiceNoise) > 0f) r.lanternVotes += h.voters;
                    else r.ironTideVotes += h.voters;
                }
                // One Poll Watcher halves the fraud; enough of them stop it (GDD §4.4 step 3).
                if (watchers < e.watchersToStopFraud) r.fraudVotes = (int)System.Math.Round(r.turnoutVoters * e.fraudRate * (watchers >= 1 ? e.oneWatcherFraudFactor : 1f));
                int it = r.ironTideVotes + r.fraudVotes;
                r.recount = r.lanternVotes == it;
                r.lanternWins = r.lanternVotes > it; // a tie goes to the regime's Speaker (GDD §4.4 step 4)
                if (r.lanternWins) result.lanternSeats++;
                lanternTotal += r.lanternVotes;
                validTotal += r.lanternVotes + r.ironTideVotes;
                result.constituencies.Add(r);
            }
            result.nationalShare = validTotal > 0 ? (float)lanternTotal / validTotal : 0f;
            result.band = result.lanternSeats >= e.landslideSeats ? ElectionBand.Landslide
                        : result.lanternSeats >= e.clearWinSeats ? ElectionBand.ClearWin
                        : result.lanternSeats >= e.seatsToWin ? ElectionBand.NarrowWin
                        : ElectionBand.Loss;
            s.electionHeld = true;
            return result;
        }
    }
}
