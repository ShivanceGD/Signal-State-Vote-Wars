namespace SignalState.Simulation
{
    /// <summary>Purpose: two Long broadcasts a day, ignoring Heat: tests capture, custody and Awareness pressure.</summary>
    public class LoudStrategy : HonestStrategy
    {
        public override string Name => "Long and loud";
        public override string Description => "2 Long honest broadcasts a day regardless of Heat; rallies at night.";

        public override void PlayDay(BotContext ctx)
        {
            ctx.TalkToInfluencer(ctx.District);
            for (int i = 0; i < 2; i++)
            {
                int seat = ctx.SwingSeat(ctx.District);
                var r = ctx.Broadcast(seat, ctx.HonestPlan(seat, BroadcastLength.Long));
                if (!r.success) ctx.Broadcast(seat, ctx.HonestPlan(seat, BroadcastLength.Standard));
            }
        }

        public override void PlayNight(BotContext ctx)
        {
            ctx.Try(WarRoomActionKind.OrganiseRally, ctx.SwingSeat(ctx.District));
            ctx.Try(WarRoomActionKind.SmuggleSupplies);
        }
    }
}
