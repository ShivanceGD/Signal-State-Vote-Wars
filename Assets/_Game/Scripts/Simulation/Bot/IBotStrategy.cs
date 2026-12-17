namespace SignalState.Simulation
{
    /// <summary>Purpose: one way of playing the campaign, for the balance bot.</summary>
    /// <remarks>Usage: implement the day (broadcasts and talks), the night (War Room orders) and the Election Day plan; <see cref="BalanceBot"/> runs the calendar.</remarks>
    public interface IBotStrategy
    {
        string Name { get; }
        string Description { get; }
        void PlayDay(BotContext ctx);
        void PlayNight(BotContext ctx);
        ElectionDayPlan PlanElection(BotContext ctx);
    }
}
