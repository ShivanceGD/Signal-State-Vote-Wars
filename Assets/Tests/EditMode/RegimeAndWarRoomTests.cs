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
        public void FactDesk_Chances_ByKindLenaAndDifficulty()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            var fab = new AiredClaim { kind = EvidenceKind.Fabrication, dayAired = 1 };
            var falseRumour = new AiredClaim { kind = EvidenceKind.Rumour, dayAired = 1 };
            var trueRumour = new AiredClaim { kind = EvidenceKind.Rumour, dayAired = 1, isTrue = true };
            Assert.AreEqual(0.60f, FactDesk.ExposureChance(s, camp.Config, fab), 0.0001f);
            Assert.AreEqual(0.40f, FactDesk.ExposureChance(s, camp.Config, falseRumour), 0.0001f);
            Assert.AreEqual(0f, FactDesk.ExposureChance(s, camp.Config, trueRumour), "a true Rumour cannot be exposed");
            s.lenaInCrew = true;
            Assert.AreEqual(0.45f, FactDesk.ExposureChance(s, camp.Config, fab), 0.0001f);
            var story = SimTestUtil.NewCampaign(7, Difficulty.Story);
            Assert.AreEqual(0.30f, FactDesk.ExposureChance(story.State, story.Config, fab), 0.0001f);
            story.State.lenaInCrew = true; falseRumour.lenaRecorded = true;
            Assert.AreEqual(0.10f, FactDesk.ExposureChance(story.State, story.Config, falseRumour), 0.0001f, "never below the floor");
        }

        [Test]
        public void FactDesk_IsShutBeforeItsOpeningNight()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            s.claims.Add(new AiredClaim { id = 0, kind = EvidenceKind.Fabrication, dayAired = 1, households = new[] { 0 }, supportGiven = new[] { 5f } });
            camp.Config.broadcast.factDeskFabricationChance = 1f;
            s.day = 13;
            Assert.AreEqual(0, FactDesk.RunChecks(s, camp.Config, new SimRandom(1)));
            Assert.IsTrue(FactDesk.InFile(s.claims[0]), "claims aired in Act I wait in the file");
            s.day = 14;
            Assert.AreEqual(1, FactDesk.RunChecks(s, camp.Config, new SimRandom(1)));
        }

        [Test]
        public void FactDesk_ChecksOneClaimANight_TheMostHeardFirst()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            s.day = 20;
            camp.Config.broadcast.factDeskFabricationChance = 1f;
            s.claims.Add(new AiredClaim { id = 0, kind = EvidenceKind.Fabrication, dayAired = 19, households = new[] { 0 }, supportGiven = new[] { 5f } });
            s.claims.Add(new AiredClaim { id = 1, kind = EvidenceKind.Fabrication, dayAired = 19, households = new[] { 1, 2, 3 }, supportGiven = new[] { 5f, 5f, 5f } });
            s.claims.Add(new AiredClaim { id = 2, kind = EvidenceKind.Fabrication, dayAired = 19, households = new[] { 4 }, supportGiven = new[] { 5f } });
            Assert.AreEqual(1, FactDesk.RunChecks(s, camp.Config, new SimRandom(1)));
            Assert.IsTrue(s.claims[1].exposed);
            Assert.IsFalse(s.claims[0].exposed || s.claims[2].exposed);
            Assert.AreEqual(2, FactDesk.RunChecks(s, camp.Config, new SimRandom(1), 2), "pressing the Fact Desk adds checks");
        }

        [Test]
        public void FactDesk_ASurvivorGoesCold_AndSoDoesAClaimNobodyReached()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            s.day = 20;
            camp.Config.broadcast.factDeskMinChance = 0f;
            camp.Config.broadcast.factDeskFabricationChance = 0f;
            s.claims.Add(new AiredClaim { id = 0, kind = EvidenceKind.Fabrication, dayAired = 20, households = new[] { 0, 1 }, supportGiven = new[] { 5f, 5f } });
            s.claims.Add(new AiredClaim { id = 1, kind = EvidenceKind.Fabrication, dayAired = 20, households = new[] { 2 }, supportGiven = new[] { 5f } });
            camp.Config.broadcast.factDeskChecksPerNight = 1;
            FactDesk.RunChecks(s, camp.Config, new SimRandom(1));
            Assert.IsTrue(s.claims[0].cold, "it survived its one roll");
            Assert.IsFalse(s.claims[1].cold);
            camp.Config.broadcast.factDeskChecksPerNight = 0;
            s.day = 28; FactDesk.RunChecks(s, camp.Config, new SimRandom(1));
            Assert.IsFalse(s.claims[1].cold);
            s.day = 29; FactDesk.RunChecks(s, camp.Config, new SimRandom(1));
            Assert.IsTrue(s.claims[1].cold, "ten nights in the file without a check");
        }

        [Test]
        public void Retract_TakesTheClaimOutOfTheFile_AndOnlyTakesBackWhatItGave()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            var reach = ReachModel.ForConstituency(s, 0);
            s.resources.evidence[(int)EvidenceKind.Fabrication] = 1;
            var lie = new BroadcastPlan { length = BroadcastLength.Standard };
            lie.evidence.Add(EvidenceKind.Fabrication);
            Assert.IsTrue(camp.Broadcast(lie, reach, 0).success);
            var claim = s.claims[s.claims.Count - 1];
            int heard = claim.households[0];
            float given = claim.supportGiven[0];
            float support = s.households[heard].support, trust = s.households[heard].trust, integrity = s.integrity;

            var fix = new BroadcastPlan { length = BroadcastLength.Standard, correctionOf = claim.id };
            Assert.AreNotEqual("", camp.CanBroadcast(fix, 0), "a correction must be Short");
            fix.length = BroadcastLength.Short;
            var result = camp.Broadcast(fix, reach, 0);
            Assert.IsTrue(result.success && result.retracted);
            Assert.IsFalse(FactDesk.InFile(claim));
            Assert.AreEqual(SimMath.ClampSupport(support - given), s.households[heard].support, 0.01f, "it loses what the claim gave, no more");
            Assert.AreEqual(trust + camp.Config.broadcast.retractTrust, s.households[heard].trust, 0.01f);
            Assert.AreEqual(integrity + 3f, s.integrity, 0.01f, "GDD §6.3: +3");
            Assert.AreNotEqual("", camp.CanBroadcast(fix, 0), "a claim can be retracted once");
            s.day = 20;
            Assert.AreEqual(0, FactDesk.RunChecks(s, camp.Config, new SimRandom(1)), "a retracted claim is never checked");
        }

        [Test]
        public void Bury_FactsOnTheSameIssue_LowerTheChanceTenPointsEach()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            var reach = ReachModel.ForConstituency(s, 0);
            s.resources.evidence[(int)EvidenceKind.Fabrication] = 1;
            s.resources.evidence[(int)EvidenceKind.Fact] = 3;
            var lie = new BroadcastPlan { issue = Issue.Jobs, length = BroadcastLength.Short };
            lie.evidence.Add(EvidenceKind.Fabrication);
            camp.Broadcast(lie, reach, 0);
            var claim = s.claims[s.claims.Count - 1];
            Assert.AreEqual(0.60f, FactDesk.ExposureChance(s, camp.Config, claim), 0.0001f);

            var otherIssue = new BroadcastPlan { issue = Issue.Peace, length = BroadcastLength.Short };
            otherIssue.evidence.Add(EvidenceKind.Fact);
            Assert.AreEqual(0, camp.Broadcast(otherIssue, reach, 0).claimsBuried, "another issue buries nothing");

            var elsewhere = new BroadcastPlan { issue = Issue.Jobs, length = BroadcastLength.Short };
            elsewhere.evidence.Add(EvidenceKind.Fact);
            int far = s.districts[1].firstConstituency;
            Assert.AreEqual(0, camp.Broadcast(elsewhere, ReachModel.ForConstituency(s, far), 1).claimsBuried, "homes that never heard the claim's constituency bury nothing");

            var same = new BroadcastPlan { issue = Issue.Jobs, length = BroadcastLength.Short };
            same.evidence.Add(EvidenceKind.Fact);
            s.voice = 100f;
            Assert.AreEqual(1, camp.Broadcast(same, reach, 0).claimsBuried);
            Assert.AreEqual(0.50f, FactDesk.ExposureChance(s, camp.Config, claim), 0.0001f);
            claim.buried = 9;
            Assert.AreEqual(0.10f, FactDesk.ExposureChance(s, camp.Config, claim), 0.0001f, "never below the floor");
        }

        [Test]
        public void Hardline_ASurvivorIsReopenedOnce_ThenGoesCold()
        {
            var camp = SimTestUtil.NewCampaign(7, Difficulty.Hardline);
            var s = camp.State;
            Assert.IsTrue(camp.Config.broadcast.factDeskReopenSurvivors);
            s.day = 20;
            camp.Config.broadcast.factDeskMinChance = 0.0001f;
            camp.Config.broadcast.factDeskFabricationChance = 0.0001f;
            s.claims.Add(new AiredClaim { id = 0, kind = EvidenceKind.Fabrication, dayAired = 20, households = new[] { 0 }, supportGiven = new[] { 5f } });
            FactDesk.RunChecks(s, camp.Config, new SimRandom(1), 2);
            Assert.IsTrue(FactDesk.InFile(s.claims[0]) && s.claims[0].reopened, "it survived and stays for one more roll, but not on the same night");
            s.day = 21;
            FactDesk.RunChecks(s, camp.Config, new SimRandom(1));
            Assert.IsTrue(s.claims[0].cold, "the second survival closes the file");

            var normal = SimTestUtil.NewCampaign();
            Assert.IsFalse(normal.Config.broadcast.factDeskReopenSurvivors);
        }

        [Test]
        public void Exposure_TakesBackTheSupport_AndCostsTrustAndIntegrity()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            s.households[0].support = 20; s.households[0].trust = 50;
            var claim = new AiredClaim { kind = EvidenceKind.Fabrication, households = new[] { 0 }, supportGiven = new[] { 10f } };
            FactDesk.Expose(s, camp.Config, claim);
            Assert.AreEqual(10f, s.households[0].support, 0.01f);
            Assert.AreEqual(40f, s.households[0].trust, 0.01f);
            Assert.AreEqual(60f, s.integrity, 0.01f);
        }

        [Test]
        public void Awareness_FromABroadcast_IsTheHeatOverTwentyFive()
        {
            var camp = Campaign.New(SimTestUtil.GddConfig(), 7);
            var s = camp.State;
            var reach = ReachModel.ForConstituency(s, 0);
            camp.Broadcast(new BroadcastPlan { length = BroadcastLength.Short }, reach, 0);
            Assert.AreEqual(0f, s.awareness, 0.001f, "a Short broadcast into a cool area adds nothing");
            s.districts[0].heat = 60f; s.voice = 100f;
            camp.Broadcast(new BroadcastPlan { length = BroadcastLength.Long }, reach, 0);
            Assert.AreEqual(100f, s.districts[0].heat, 0.001f, "Heat stops at its maximum");
            Assert.AreEqual(4f + 5f, s.awareness, 0.001f, "Heat 100 adds 4, and the Lockdown adds 5");
        }

        [Test]
        public void Awareness_FallsEachNight_TwiceAsFastAfterAQuietDay()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            s.awareness = 60f;
            RegimeAI.NightlyDecay(s, camp.Config, false);
            Assert.AreEqual(54f, s.awareness, 0.001f);
            s.awareness = 60f;
            RegimeAI.NightlyDecay(s, camp.Config, true);
            Assert.AreEqual(48f, s.awareness, 0.001f);
            s.awareness = 10f;
            RegimeAI.NightlyDecay(s, camp.Config, false);
            Assert.AreEqual(8f, s.awareness, 0.001f, "at least the floor");
        }

        [Test]
        public void LieLow_DropsToTheStanceBelow()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            foreach (var pair in new[] { new[] { 62f, 49f }, new[] { 40f, 24f }, new[] { 26f, 18f }, new[] { 20f, 12f } })
            {
                s.awareness = pair[0];
                RegimeAI.LieLow(s, camp.Config);
                Assert.AreEqual(pair[1], s.awareness, 0.001f, "from " + pair[0]);
            }
        }

        [Test]
        public void Heat_CoolsInRealTime_FasterOnceWrenHasLeft()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            s.districts[0].heat = 50f; s.districts[1].heat = 50f;
            camp.CoolHeat(60f, 0);
            Assert.AreEqual(42f, s.districts[0].heat, 0.001f);
            Assert.AreEqual(34f, s.districts[1].heat, 0.001f);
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
