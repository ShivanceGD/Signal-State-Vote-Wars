namespace SignalState.Simulation
{
    /// <summary>Purpose: two honest Standard broadcasts a day at the act's swing seat; leaflets at night; no registration or Poll Watchers.</summary>
    public class HonestStrategy : IBotStrategy
    {
        public virtual string Name => "Honest broadcaster";
        public virtual string Description => "2 true Standard broadcasts a day at the swing seat; leaflets; ignores registration and Watchers.";

        public virtual void PlayDay(BotContext ctx)
        {
            ctx.TalkToInfluencer(ctx.District);
            for (int i = 0; i < 2; i++)
            {
                int seat = ctx.SwingSeat(ctx.District);
                ctx.Broadcast(seat, ctx.HonestPlan(seat, BroadcastLength.Standard));
            }
        }

        public virtual void PlayNight(BotContext ctx)
        {
            int seat = ctx.SwingSeat(ctx.District);
            ctx.Try(WarRoomActionKind.PrintLeaflets, seat);
            ctx.Try(WarRoomActionKind.SmuggleSupplies);
            ctx.Try(WarRoomActionKind.PrintLeaflets, seat);
        }

        public virtual ElectionDayPlan PlanElection(BotContext ctx) => ctx.WatchersOnClosestRaces(false);
    }
}
