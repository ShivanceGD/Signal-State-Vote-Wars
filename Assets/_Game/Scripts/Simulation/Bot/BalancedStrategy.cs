namespace SignalState.Simulation
{
    /// <summary>Purpose: what a good player does: honest broadcasts sized to Heat, influencers, relays, rallies, registration, Watchers, and revisiting weak districts in Act IV.</summary>
    public class BalancedStrategy : HonestStrategy
    {
        public override string Name => "Balanced";
        public override string Description => "Honest broadcasts kept under the 2-DF-boat Heat level; influencers, relays, rallies, registration, Watchers; revisits weak districts late.";

        public override void PlayDay(BotContext ctx)
        {
            int district = ctx.District;
            // Act IV: every third day, go back to the weakest earlier district.
            if (district == ctx.S.districts.Count - 1 && ctx.S.day % 3 == 0)
            {
                float worst = float.MaxValue;
                for (int d = 0; d < district; d++)
                    foreach (int c in ctx.Seats(d))
                    {
                        float sup = ctx.Campaign.AverageSupport(c);
                        if (sup < worst) { worst = sup; district = d; }
                    }
            }
            ctx.TalkToInfluencer(district);
            var b = ctx.C.broadcast;
            for (int i = 0; i < 3; i++)
            {
                int seat = ctx.SwingSeat(district);
                var length = ctx.S.voice >= 60 ? BroadcastLength.Long : BroadcastLength.Standard;
                float share = ctx.S.districts[district].relays > 0 ? b.relayHeatShare : 1f;
                if (ctx.S.districts[district].heat + b.heat[(int)length] * share >= b.heatTwoDfBoats) length = BroadcastLength.Short;
                if (ctx.S.districts[district].heat + b.heat[(int)length] * share >= b.heatTwoDfBoats) break;
                if (!ctx.Broadcast(seat, ctx.HonestPlan(seat, length)).success) break;
            }
        }

        public override void PlayNight(BotContext ctx)
        {
            var s = ctx.S;
            int district = ctx.District;
            int seat = ctx.SwingSeat(district);
            var won = s.influencers.Find(i => i.won && !i.arrested);
            if (won != null && s.awareness >= ctx.C.regime.concernedAt) ctx.Try(WarRoomActionKind.ProtectInfluencer, influencer: won.id);
            if (s.districts[district].relays == 0) ctx.Try(WarRoomActionKind.BuildRelay, district: district);
            if (s.awareness < ctx.C.regime.huntingAt) ctx.Try(WarRoomActionKind.OrganiseRally, seat);
            ctx.Try(WarRoomActionKind.ScoutPatrols, district: district);
            if (CampaignClock.RegisterOpen(ctx.C, s.day) && ElectionSystem.RegisteredShare(s, seat) < 0.95f) ctx.Try(WarRoomActionKind.RegistrationDrive, seat);
            if (s.resources.evidence[(int)EvidenceKind.Rumour] > 0) ctx.Try(WarRoomActionKind.Investigate);
            if (s.day >= 40) while (ctx.Try(WarRoomActionKind.TrainPollWatchers)) { }
            ctx.Try(WarRoomActionKind.PrintLeaflets, seat);
            ctx.Try(WarRoomActionKind.SmuggleSupplies);
        }

        public override ElectionDayPlan PlanElection(BotContext ctx) => ctx.WatchersOnClosestRaces(true);
    }
}
