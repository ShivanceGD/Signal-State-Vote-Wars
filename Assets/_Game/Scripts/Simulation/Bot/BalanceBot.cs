using System;
using System.Collections.Generic;
using System.Text;

namespace SignalState.Simulation
{
    /// <summary>Purpose: plays whole 60-day campaigns with simple strategies and reports seat results (GDD §19.1, Production Roadmap P0).</summary>
    /// <remarks>Usage: <c>BalanceBot.Run(new BalancedStrategy(), seed, options)</c>, or <see cref="RunAll"/> + <see cref="ToMarkdown"/> for the report.
    /// Notes: the real-time day is abstracted (see <see cref="BotOptions"/>), so results test the systems' balance, not player skill.</remarks>
    public static class BalanceBot
    {
        public static IBotStrategy[] DefaultStrategies() => new IBotStrategy[]
        {
            new PassiveStrategy(), new HonestStrategy(), new FabricatorStrategy(), new LoudStrategy(), new WatchersFirstStrategy(), new BalancedStrategy()
        };

        public static BotRunResult Run(IBotStrategy strategy, ulong seed, BotOptions options, SimConfig config = null)
        {
            config = config ?? SimConfig.CreateDefault(options.difficulty);
            var campaign = Campaign.New(config, seed);
            var ctx = new BotContext(campaign, options, seed);
            var s = campaign.State;
            var lostDays = PickGambitDays(ctx, options.daysLostToGambits, s.electionDay);
            var papers = new List<int>();
            int exposed = 0;

            while (s.day < s.electionDay)
            {
                ctx.NewDay();
                if (!lostDays.Contains(s.day) && !campaign.InCustody)
                {
                    FindThingsOnFoot(ctx);
                    strategy.PlayDay(ctx);
                }
                else if (lostDays.Contains(s.day)) s.daysLostToGambits++;
                strategy.PlayNight(ctx);
                var night = campaign.EndDay();
                exposed += night.claimsExposed;
                if (night.newspaper != null) papers.Add(night.newspaperSeats);
            }

            var result = campaign.HoldElection(strategy.PlanElection(ctx));
            var byDistrict = new int[s.districts.Count];
            foreach (var r in result.constituencies) if (r.lanternWins) byDistrict[s.constituencies[r.constituency].district]++;
            return new BotRunResult
            {
                seed = seed, seats = result.lanternSeats, nationalShare = result.nationalShare, band = result.band,
                captures = s.captures, claimsExposed = exposed, finalIntegrity = s.integrity, finalAwareness = s.awareness,
                seatsByDistrict = byDistrict, newspaperSeats = papers.ToArray()
            };
        }

        /// <summary>Purpose: run every strategy over the same seeds.</summary>
        public static Dictionary<string, List<BotRunResult>> RunAll(IBotStrategy[] strategies, int runs, ulong firstSeed, BotOptions options)
        {
            var all = new Dictionary<string, List<BotRunResult>>();
            foreach (var strat in strategies)
            {
                var list = new List<BotRunResult>();
                for (int i = 0; i < runs; i++) list.Add(Run(strat, firstSeed + (ulong)i, options));
                all[strat.Name] = list;
            }
            return all;
        }

        /// <summary>Purpose: the Markdown report written to Docs/reports/BALANCE_REPORT.md.</summary>
        public static string ToMarkdown(IBotStrategy[] strategies, Dictionary<string, List<BotRunResult>> all, BotOptions options, string title)
        {
            var sb = new StringBuilder();
            sb.AppendLine("## " + title);
            sb.AppendLine();
            sb.AppendLine($"Difficulty **{options.difficulty}** · days lost to gambits **{options.daysLostToGambits}** · runs per strategy **{CountRuns(all)}**");
            sb.AppendLine();
            sb.AppendLine("| Strategy | Win rate | Seats: mean (min–max) | Reach / Foundry / Marsh / Capital (mean) | National share | Captures | Lies exposed | Final Integrity | Final Awareness |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|");
            foreach (var strat in strategies)
            {
                var list = all[strat.Name];
                int wins = 0, min = int.MaxValue, max = 0;
                float seats = 0, share = 0, caps = 0, exp = 0, integ = 0, aware = 0;
                var byD = new float[4];
                foreach (var r in list)
                {
                    if (r.band != ElectionBand.Loss) wins++;
                    seats += r.seats; min = Math.Min(min, r.seats); max = Math.Max(max, r.seats);
                    share += r.nationalShare; caps += r.captures; exp += r.claimsExposed; integ += r.finalIntegrity; aware += r.finalAwareness;
                    for (int d = 0; d < byD.Length && d < r.seatsByDistrict.Length; d++) byD[d] += r.seatsByDistrict[d];
                }
                int n = list.Count;
                sb.AppendLine($"| **{strat.Name}** | {100f * wins / n:0}% | {seats / n:0.0} ({min}–{max}) | {byD[0] / n:0.0} / {byD[1] / n:0.0} / {byD[2] / n:0.0} / {byD[3] / n:0.0} | {100f * share / n:0}% | {caps / n:0.0} | {exp / n:0.0} | {integ / n:0} | {aware / n:0} |");
            }
            sb.AppendLine();
            foreach (var strat in strategies) sb.AppendLine($"- **{strat.Name}:** {strat.Description}");
            sb.AppendLine();
            return sb.ToString();
        }

        private static int CountRuns(Dictionary<string, List<BotRunResult>> all)
        {
            foreach (var v in all.Values) return v.Count;
            return 0;
        }

        private static HashSet<int> PickGambitDays(BotContext ctx, int count, int electionDay)
        {
            var days = new HashSet<int>();
            int guard = 0;
            while (days.Count < count && guard++ < 500) days.Add(ctx.Rng.Range(5, electionDay - 1));
            return days;
        }

        private static void FindThingsOnFoot(BotContext ctx)
        {
            var o = ctx.Options;
            var c = ctx.Campaign;
            if (ctx.Rng.Chance(o.testimonyPerDay)) c.GainEvidence(EvidenceKind.Testimony);
            if (ctx.Rng.Chance(o.rumourPerDay)) c.GainEvidence(EvidenceKind.Rumour);
            if (ctx.Rng.Chance(o.factPerDay)) c.GainEvidence(EvidenceKind.Fact);
            int district = ctx.District;
            int start = ctx.C.districts[district].actStartDay;
            int found = (ctx.S.day - start) / Math.Max(1, o.daysPerLocalIssue) + 1;
            int n = 0;
            foreach (var li in ctx.S.localIssues)
                if (li.district == district && n++ < found) c.DiscoverLocalIssue(li.id);
        }
    }
}
