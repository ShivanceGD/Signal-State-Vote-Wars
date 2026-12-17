namespace SignalState.Simulation
{
    /// <summary>Purpose: one honest broadcast a day; every spare night goes to registration and Poll Watchers.</summary>
    public class WatchersFirstStrategy : HonestStrategy
    {
        public override string Name => "Watchers first";
        public override string Description => "1 honest broadcast a day; nights on Registration Drives (until Day 50) and Poll Watchers.";

        public override void PlayDay(BotContext ctx)
        {
            ctx.TalkToInfluencer(ctx.District);
            int seat = ctx.SwingSeat(ctx.District);
            ctx.Broadcast(seat, ctx.HonestPlan(seat, BroadcastLength.Standard));
        }

        public override void PlayNight(BotContext ctx)
        {
            int seat = ctx.SwingSeat(ctx.District);
            ctx.Try(WarRoomActionKind.RegistrationDrive, seat);
            while (ctx.Try(WarRoomActionKind.TrainPollWatchers)) { }
        }

        public override ElectionDayPlan PlanElection(BotContext ctx) => ctx.WatchersOnClosestRaces(true);
    }
}
