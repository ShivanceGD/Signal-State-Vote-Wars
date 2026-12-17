namespace SignalState.Simulation
{
    /// <summary>Purpose: never broadcasts or organises. Should always lose (the regime wins by default).</summary>
    public class PassiveStrategy : IBotStrategy
    {
        public string Name => "Passive";
        public string Description => "Does nothing: no broadcasts, no War Room.";
        public void PlayDay(BotContext ctx) { }
        public void PlayNight(BotContext ctx) { }
        public ElectionDayPlan PlanElection(BotContext ctx) => new ElectionDayPlan();
    }
}
