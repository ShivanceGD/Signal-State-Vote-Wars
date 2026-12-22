using NUnit.Framework;
using SignalState.Core;
using SignalState.Simulation;

namespace SignalState.Tests
{
    /// <summary>Purpose: whole-campaign properties: save round trip, determinism, and the balance bot's exit-gate claim (Production Roadmap P0).</summary>
    public class CampaignTests
    {
        [Test]
        public void SaveRoundTrip_ReplaysTheSameFuture()
        {
            var a = SimTestUtil.NewCampaign(21);
            for (int i = 0; i < 5; i++)
            {
                a.Broadcast(new BroadcastPlan(), ReachModel.ForConstituency(a.State, i % 4), 0);
                a.EndDay();
            }
            string json = SaveSystem.ToJson(a.State);
            var b = new Campaign(a.Config, SaveSystem.FromJson(json));
            for (int i = 0; i < 5; i++) { a.EndDay(); b.EndDay(); }
            Assert.AreEqual(a.State.day, b.State.day);
            Assert.AreEqual(a.State.awareness, b.State.awareness, 0.0001f);
            for (int i = 0; i < a.State.households.Count; i++)
                Assert.AreEqual(a.State.households[i].support, b.State.households[i].support, 0.0001f);
        }

        [Test]
        public void Save_KeepsTheHourAndBoatPoseOfAMidDaySave()
        {
            var s = SimTestUtil.NewCampaign().State;
            s.clockHour = 13.5f; s.hasBoatPose = true; s.boatX = 42f; s.boatZ = -17f; s.boatHeading = 270f;
            var loaded = SaveSystem.FromJson(SaveSystem.ToJson(s));
            Assert.AreEqual(13.5f, loaded.clockHour, 0.0001f);
            Assert.IsTrue(loaded.hasBoatPose);
            Assert.AreEqual(42f, loaded.boatX, 0.0001f);
            Assert.AreEqual(-17f, loaded.boatZ, 0.0001f);
            Assert.AreEqual(270f, loaded.boatHeading, 0.0001f);
        }

        [Test]
        public void Save_WithoutMidDayFields_LoadsAsADawnSave()
        {
            // A save written before the mid-day fields existed has neither of them.
            string json = SaveSystem.ToJson(SimTestUtil.NewCampaign().State);
            StringAssert.Contains("\"clockHour\":-1.0,", json);
            StringAssert.Contains("\"hasBoatPose\":false,", json);
            json = json.Replace("\"clockHour\":-1.0,", "").Replace("\"hasBoatPose\":false,", "");
            var loaded = SaveSystem.FromJson(json);
            Assert.Less(loaded.clockHour, 0f);
            Assert.IsFalse(loaded.hasBoatPose);
        }

        [Test]
        public void Save_FromANewerVersion_IsRefused()
        {
            var s = SimTestUtil.NewCampaign().State;
            s.version = CampaignState.CurrentVersion + 1;
            Assert.Throws<System.IO.InvalidDataException>(() => SaveSystem.FromJson(SaveSystem.ToJson(s)));
        }

        [Test]
        public void WholeCampaign_IsDeterministic()
        {
            var a = BalanceBot.Run(new BalancedStrategy(), 5, new BotOptions());
            var b = BalanceBot.Run(new BalancedStrategy(), 5, new BotOptions());
            Assert.AreEqual(a.seats, b.seats);
            Assert.AreEqual(a.nationalShare, b.nationalShare, 0.00001f);
        }

        [Test]
        public void BalanceBot_SeatsAreWinnableAndLosable()
        {
            var opt = new BotOptions();
            int balancedWins = 0, passiveWins = 0;
            for (ulong seed = 100; seed < 104; seed++)
            {
                if (BalanceBot.Run(new BalancedStrategy(), seed, opt).seats >= 11) balancedWins++;
                if (BalanceBot.Run(new PassiveStrategy(), seed, opt).seats >= 11) passiveWins++;
            }
            Assert.GreaterOrEqual(balancedWins, 3, "good play should usually win");
            Assert.AreEqual(0, passiveWins, "doing nothing must lose");
        }

        [Test]
        public void Winnable_AfterLosingFifteenDays()
        {
            var r = BalanceBot.Run(new BalancedStrategy(), 77, new BotOptions { daysLostToGambits = 15 });
            Assert.GreaterOrEqual(r.seats, 11, "GDD §10.4: stays winnable after losing 15 days");
        }
    }
}
