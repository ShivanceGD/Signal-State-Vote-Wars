namespace SignalState.Simulation
{
    /// <summary>Purpose: like the honest broadcaster but airs Calder's Fabrications and every Rumour it can (GDD §6.3–6.4 risk test).</summary>
    public class FabricatorStrategy : HonestStrategy
    {
        public override string Name => "Fabricator";
        public override string Description => "Same as Honest, but uses Fabrications (one a day from Calder) and Rumours.";

        public override void PlayDay(BotContext ctx)
        {
            ctx.Campaign.GainEvidence(EvidenceKind.Fabrication);
            ctx.TalkToInfluencer(ctx.District);
            for (int i = 0; i < 2; i++)
            {
                int seat = ctx.SwingSeat(ctx.District);
                var plan = ctx.HonestPlan(seat, BroadcastLength.Standard);
                plan.evidence.Clear();
                ctx.AddEvidence(plan, EvidenceKind.Fabrication);
                ctx.AddEvidence(plan, EvidenceKind.Rumour);
                ctx.AddEvidence(plan, EvidenceKind.Fact);
                ctx.Broadcast(seat, plan);
            }
        }
    }
}
