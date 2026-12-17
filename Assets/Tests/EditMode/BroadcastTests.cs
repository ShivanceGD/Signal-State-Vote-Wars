using NUnit.Framework;
using SignalState.Simulation;

namespace SignalState.Tests
{
    /// <summary>Purpose: the broadcast formula, Voice, Heat and Integrity rules (GDD §6.1–6.5).</summary>
    public class BroadcastTests
    {
        [Test]
        public void SupportDelta_MatchesGddFormula()
        {
            var c = SimTestUtil.GddConfig();
            var camp = Campaign.New(c, 3);
            var h = SimTestUtil.FirstOfType(camp.State, VoterType.Fishermen);
            h.trust = 40; h.mood = Mood.Proud;
            var plan = new BroadcastPlan { issue = Issue.Peace, tone = Tone.Hopeful, length = BroadcastLength.Standard };
            plan.evidence.Add(EvidenceKind.Fact);
            float expected = 8f * SimMath.Clamp(h.values[0], 0.3f, 1.6f) * 1.2f * (0.6f + 0.4f) * 1f + 8f;
            Assert.AreEqual(expected, BroadcastResolver.SupportDelta(camp.State, c, h, plan, 1f, 1f, 1f), 0.001f);
        }

        [Test]
        public void ToneFit_StaysInGddRange()
        {
            var c = SimConfig.CreateDefault();
            var camp = Campaign.New(c, 3);
            foreach (var h in camp.State.households)
                foreach (Tone t in System.Enum.GetValues(typeof(Tone)))
                    Assert.That(BroadcastResolver.ToneFit(c, h, t), Is.InRange(0.5f, 1.3f));
        }

        [Test]
        public void Headroom_ShrinksGainsNearFullSupport()
        {
            var c = SimConfig.CreateDefault();
            var camp = Campaign.New(c, 3);
            var h = camp.State.households[0];
            var plan = new BroadcastPlan();
            h.support = -50; float low = BroadcastResolver.SupportDelta(camp.State, c, h, plan, 1f, 1f, 1f);
            h.support = 80; float high = BroadcastResolver.SupportDelta(camp.State, c, h, plan, 1f, 1f, 1f);
            Assert.Greater(low, high * 3f);
        }

        [Test]
        public void Broadcast_SpendsVoice_AddsHeat_AndSendsDfBoats()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            var reach = ReachModel.ForConstituency(s, 0);
            var r1 = camp.Broadcast(new BroadcastPlan { length = BroadcastLength.Standard }, reach, 0);
            Assert.IsTrue(r1.success);
            Assert.AreEqual(85f, s.voice, 0.01f);
            Assert.AreEqual(25f, s.districts[0].heat, 0.01f);
            Assert.AreEqual(0, r1.dfBoats);
            var r2 = camp.Broadcast(new BroadcastPlan { length = BroadcastLength.Standard }, reach, 0);
            Assert.AreEqual(1, r2.dfBoats);
            var r3 = camp.Broadcast(new BroadcastPlan { length = BroadcastLength.Standard }, reach, 0);
            Assert.AreEqual(2, r3.dfBoats);
            var r4 = camp.Broadcast(new BroadcastPlan { length = BroadcastLength.Long }, reach, 0);
            Assert.IsTrue(r4.lockdown);
            Assert.IsFalse(camp.Broadcast(new BroadcastPlan { length = BroadcastLength.Short }, reach, 0).success, "lockdown blocks broadcasts");
        }

        [Test]
        public void Hoarse_BelowForty_CutsImpact()
        {
            var camp = SimTestUtil.NewCampaign();
            camp.State.voice = 39f;
            Assert.IsTrue(camp.Hoarse);
            camp.State.voice = 10f;
            var reason = camp.CanBroadcast(new BroadcastPlan { length = BroadcastLength.Long }, 0);
            Assert.IsNotEmpty(reason);
        }

        [Test]
        public void Fabrication_CostsIntegrity_AndIsRecordedForTheFactDesk()
        {
            var camp = SimTestUtil.NewCampaign();
            camp.GainEvidence(EvidenceKind.Fabrication);
            var plan = new BroadcastPlan();
            plan.evidence.Add(EvidenceKind.Fabrication);
            camp.Broadcast(plan, ReachModel.ForConstituency(camp.State, 0), 0);
            Assert.AreEqual(60f, camp.State.integrity, 0.01f);
            Assert.AreEqual(1, camp.State.claims.Count);
            Assert.AreEqual(0, camp.State.resources.evidence[(int)EvidenceKind.Fabrication]);
        }

        [Test]
        public void Broadcast_WithoutTheCard_IsRefused()
        {
            var camp = SimTestUtil.NewCampaign();
            var plan = new BroadcastPlan();
            plan.evidence.Add(EvidenceKind.Testimony);
            Assert.IsFalse(camp.Broadcast(plan, ReachModel.ForConstituency(camp.State, 0), 0).success);
        }

        [Test]
        public void Anticipation_AfterOneQuietDay()
        {
            var camp = SimTestUtil.NewCampaign();
            camp.Broadcast(new BroadcastPlan(), ReachModel.ForConstituency(camp.State, 0), 0);
            camp.EndDay();
            camp.EndDay();
            Assert.AreEqual(1.3f, camp.Anticipation(0), 0.001f);
            camp.EndDay(); camp.EndDay();
            Assert.AreEqual(1f, camp.Anticipation(0), 0.001f);
        }
    }
}
