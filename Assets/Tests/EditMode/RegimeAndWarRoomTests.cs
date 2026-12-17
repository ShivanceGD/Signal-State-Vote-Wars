using NUnit.Framework;
using SignalState.Simulation;

namespace SignalState.Tests
{
    /// <summary>Purpose: Awareness, the regime turn, the Fact Desk, custody and War Room costs (GDD §6.4, §9, §10).</summary>
    public class RegimeAndWarRoomTests
    {
        [Test]
        public void Stance_FollowsAwareness()
        {
            var c = SimConfig.CreateDefault();
            Assert.AreEqual(RegimeStance.Dismissive, RegimeAI.Stance(c, 10));
            Assert.AreEqual(RegimeStance.Concerned, RegimeAI.Stance(c, 25));
            Assert.AreEqual(RegimeStance.Hunting, RegimeAI.Stance(c, 50));
            Assert.AreEqual(RegimeStance.Crackdown, RegimeAI.Stance(c, 75));
        }

        [Test]
        public void RegimeMakesMoreMovesWhenAware()
        {
            var camp = SimTestUtil.NewCampaign();
            camp.State.awareness = 0;
            Assert.AreEqual(2, RegimeAI.ChooseMoves(camp.State, camp.Config, new SimRandom(1)).Count);
            camp.State.awareness = 90;
            Assert.AreEqual(4, RegimeAI.ChooseMoves(camp.State, camp.Config, new SimRandom(1)).Count);
        }

        [Test]
        public void FactDesk_ChanceGrowsWithAge_AndHalvesForRumours()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            s.day = 3;
            var fab = new AiredClaim { kind = EvidenceKind.Fabrication, dayAired = 1 };
            var rum = new AiredClaim { kind = EvidenceKind.Rumour, dayAired = 1 };
            Assert.AreEqual(0.20f + 0.10f + 0.15f, FactDesk.ExposureChance(s, camp.Config, fab), 0.0001f);
            Assert.AreEqual(0.225f, FactDesk.ExposureChance(s, camp.Config, rum), 0.0001f);
            s.day = 30;
            Assert.AreEqual(0f, FactDesk.ExposureChance(s, camp.Config, fab), "Campaign stops checking after 14 days");
        }

        [Test]
        public void Exposure_ReversesAtOneHundredFiftyPercent()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            s.households[0].support = 20;
            var claim = new AiredClaim { kind = EvidenceKind.Fabrication, households = new[] { 0 }, supportGiven = new[] { 10f } };
            FactDesk.Expose(s, camp.Config, claim);
            Assert.AreEqual(5f, s.households[0].support, 0.01f);
            Assert.AreEqual(60f, s.integrity, 0.01f);
        }

        [Test]
        public void FactDesk_RollsAreSeeded()
        {
            int Run()
            {
                var camp = SimTestUtil.NewCampaign(11);
                camp.GainEvidence(EvidenceKind.Fabrication, 5);
                for (int d = 0; d < 5; d++)
                {
                    var p = new BroadcastPlan(); p.evidence.Add(EvidenceKind.Fabrication);
                    camp.Broadcast(p, ReachModel.ForConstituency(camp.State, 0), 0);
                    camp.EndDay();
                }
                return camp.State.claims.FindAll(c => c.exposed).Count;
            }
            Assert.AreEqual(Run(), Run());
        }

        [Test]
        public void Custody_LastsTwoToSixDays_AndCutsActionPoints()
        {
            var camp = SimTestUtil.NewCampaign();
            int apFree = camp.ActionPoints;
            camp.State.awareness = 0;
            Assert.AreEqual(2, camp.Capture());
            Assert.Less(camp.ActionPoints, apFree);
            camp.State.custodyDaysLeft = 0;
            camp.State.awareness = 100;
            Assert.AreEqual(6, camp.Capture());
        }

        [Test]
        public void WarRoom_ChargesCosts_AndRefusesWithoutResources()
        {
            var camp = SimTestUtil.NewCampaign();
            var r = camp.State.resources;
            int paper = r.paper;
            Assert.IsTrue(camp.Order(new WarRoomOrder { kind = WarRoomActionKind.PrintLeaflets, constituency = 0 }).success);
            Assert.AreEqual(paper - 20, r.paper);
            r.paper = 0;
            Assert.IsFalse(camp.Order(new WarRoomOrder { kind = WarRoomActionKind.PrintLeaflets, constituency = 0 }).success);
            r.parts = 0;
            Assert.IsFalse(camp.Order(new WarRoomOrder { kind = WarRoomActionKind.BuildRelay, district = 0 }).success);
        }

        [Test]
        public void Leaflets_LandAtDawn()
        {
            var camp = SimTestUtil.NewCampaign();
            camp.Config.opinion.stateRadioPull = 0;
            var s = camp.State;
            camp.Order(new WarRoomOrder { kind = WarRoomActionKind.PrintLeaflets, constituency = 0 });
            float before = camp.AverageSupport(0);
            camp.EndDay();
            Assert.Greater(camp.AverageSupport(0), before + 2f);
        }

        [Test]
        public void PollWatchers_ComeFromVolunteers()
        {
            var camp = SimTestUtil.NewCampaign();
            var r = camp.State.resources;
            int vol = r.volunteers;
            Assert.IsTrue(camp.Order(new WarRoomOrder { kind = WarRoomActionKind.TrainPollWatchers }).success);
            Assert.AreEqual(3, r.pollWatchersUnassigned);
            Assert.AreEqual(vol - 3, r.volunteers);
        }
    }
}
