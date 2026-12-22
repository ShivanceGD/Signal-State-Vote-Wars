using NUnit.Framework;
using SignalState.Simulation;

namespace SignalState.Tests
{
    /// <summary>Purpose: turnout, fraud, Poll Watchers, registration and the count (GDD §4).</summary>
    public class ElectionTests
    {
        [Test]
        public void Turnout_FollowsTheGddFormula()
        {
            var c = SimConfig.CreateDefault();
            var h = new Household { interest = 50, fear = 50 };
            Assert.AreEqual(0.55f + 0.15f - 0.20f, ElectionSystem.Turnout(c, h, 0, false, false, false), 0.0001f);
            Assert.AreEqual(0.55f + 0.15f - 0.10f + 0.10f, ElectionSystem.Turnout(c, h, 2, true, false, false), 0.0001f);
            Assert.AreEqual(0.55f + 0.15f - 0.15f, ElectionSystem.Turnout(c, h, 1, false, false, false), 0.0001f, "one Poll Watcher: Fear weighs three quarters");
            h.island = true;
            Assert.AreEqual(0.05f, ElectionSystem.Turnout(c, new Household { island = true, fear = 100 }, 0, false, true, false), 0.0001f);
            Assert.AreEqual(0.55f + 0.15f - 0.20f, ElectionSystem.Turnout(c, h, 0, false, true, true), 0.0001f, "ferried islanders vote normally");
        }

        [Test]
        public void FullSupport_WinsEverySeat_EvenWithFraud()
        {
            var camp = SimTestUtil.NewCampaign();
            foreach (var h in camp.State.households) { h.support = 100; h.registered = true; }
            var result = camp.HoldElection(new ElectionDayPlan());
            Assert.AreEqual(21, result.lanternSeats);
            Assert.AreEqual(ElectionBand.Landslide, result.band);
        }

        [Test]
        public void Fraud_OnlyWithoutTwoWatchers()
        {
            var camp = SimTestUtil.NewCampaign();
            var plan = new ElectionDayPlan();
            plan.watchers[0] = 2;
            var result = camp.HoldElection(plan);
            Assert.AreEqual(0, result.constituencies[0].fraudVotes);
            Assert.Greater(result.constituencies[1].fraudVotes, 0);
        }

        [Test]
        public void OneWatcher_HalvesTheFraud()
        {
            var camp = SimTestUtil.NewCampaign();
            var plan = new ElectionDayPlan();
            plan.watchers[0] = 1;
            var r = camp.HoldElection(plan).constituencies[0];
            Assert.AreEqual((int)System.Math.Round(r.turnoutVoters * camp.Config.election.fraudRate * 0.5f), r.fraudVotes);
            Assert.Greater(r.fraudVotes, 0);
        }

        [Test]
        public void Tie_GoesToTheIronTide()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            foreach (var h in s.households) h.registered = false;
            var plan = new ElectionDayPlan();
            for (int i = 0; i < 21; i++) plan.watchers[i] = 2;
            var result = camp.HoldElection(plan);
            Assert.IsTrue(result.constituencies[0].recount);
            Assert.AreEqual(0, result.lanternSeats);
        }

        [Test]
        public void RegistrationDrive_StopsWhenTheRegisterCloses()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            foreach (var h in s.households) h.registered = false;
            Assert.Greater(ElectionSystem.RegistrationDrive(s, camp.Config, 0), 0);
            s.day = 50;
            Assert.AreEqual(0, ElectionSystem.RegistrationDrive(s, camp.Config, 0));
        }

        [Test]
        public void Clock_KnowsTheCalendar()
        {
            var c = SimConfig.CreateDefault();
            Assert.IsTrue(CampaignClock.IsSunday(c, 7));
            Assert.IsFalse(CampaignClock.IsSunday(c, 8));
            Assert.AreEqual(0, CampaignClock.ActDistrict(c, 14));
            Assert.AreEqual(1, CampaignClock.ActDistrict(c, 15));
            Assert.AreEqual(3, CampaignClock.ActDistrict(c, 59));
            Assert.IsFalse(CampaignClock.RegisterOpen(c, 50));
        }

        [Test]
        public void Newspaper_ComesOutOnSundays()
        {
            var camp = SimTestUtil.NewCampaign();
            NightReport sunday = null;
            for (int i = 0; i < 6; i++) sunday = camp.EndDay();
            Assert.AreEqual(7, camp.State.day);
            Assert.IsNotNull(sunday.newspaper);
            Assert.AreEqual(21, sunday.newspaper.Count);
        }
    }
}
