using NUnit.Framework;
using SignalState.Simulation;

namespace SignalState.Tests
{
    /// <summary>Purpose: island generation and overnight changes (GDD §4.2, §5.1, §5.3).</summary>
    public class OpinionSimTests
    {
        [Test]
        public void Generator_BuildsTheGddIsland()
        {
            var s = SimTestUtil.NewCampaign().State;
            Assert.AreEqual(4, s.districts.Count);
            Assert.AreEqual(21, s.constituencies.Count);
            Assert.AreEqual(640, s.households.Count);
            int links = 0;
            foreach (var h in s.households)
            {
                Assert.That(h.voters, Is.InRange(1, 5));
                Assert.That(h.links.Length, Is.GreaterThanOrEqualTo(1));
                links += h.links.Length;
            }
            Assert.That(links / 2, Is.InRange(1500, 4500), "about 3,000 links");
        }

        [Test]
        public void Generator_IsDeterministic()
        {
            var a = SimTestUtil.NewCampaign(99).State;
            var b = SimTestUtil.NewCampaign(99).State;
            for (int i = 0; i < a.households.Count; i++)
            {
                Assert.AreEqual(a.households[i].support, b.households[i].support);
                CollectionAssert.AreEqual(a.households[i].links, b.households[i].links);
            }
        }

        [Test]
        public void WordOfMouth_MovesTenPercentTowardLinks()
        {
            var c = SimTestUtil.GddConfig();
            var s = Campaign.New(c, 1).State;
            foreach (var h in s.households) { h.support = 0; h.trust = 50; }
            var target = s.households[0];
            target.support = 50;
            OpinionSim.WordOfMouth(s, c);
            Assert.AreEqual(45f, target.support, 0.01f);
        }

        [Test]
        public void Fear_DecaysUnlessTheRegimeAddedFear()
        {
            var c = SimTestUtil.GddConfig();
            var camp = Campaign.New(c, 1);
            var s = camp.State;
            var calm = s.households[0];
            var scared = s.households[1];
            calm.fear = 50; scared.fear = 50;
            OpinionSim.AddRegimeFear(scared, 10, "test");
            OpinionSim.RunNight(s, c, new SimRandom(1));
            Assert.AreEqual(48f, calm.fear, 0.01f);
            Assert.AreEqual(60f, scared.fear, 0.01f);
        }

        [Test]
        public void WinningAnInfluencer_BoostsTheirNetwork()
        {
            var camp = SimTestUtil.NewCampaign();
            var inf = camp.State.influencers[0];
            camp.State.households[inf.household].support = 10;
            float before = camp.State.households[inf.network[0]].support;
            Assert.IsTrue(camp.TryWinInfluencer(inf.id, out _));
            Assert.AreEqual(System.Math.Min(100f, before + 15f), camp.State.households[inf.network[0]].support, 0.01f);
        }

        [Test]
        public void NightUpdate_IsUnderFiftyMilliseconds()
        {
            var camp = SimTestUtil.NewCampaign();
            for (int i = 0; i < 3; i++) camp.EndDay(); // warm up
            var times = new long[15];
            for (int i = 0; i < times.Length; i++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                camp.EndDay();
                times[i] = sw.ElapsedTicks;
            }
            System.Array.Sort(times);
            double medianMs = times[times.Length / 2] * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            UnityEngine.Debug.Log($"[Perf] Night update median: {medianMs:0.00} ms (target < 50 ms, Production Roadmap P0)");
            Assert.Less(medianMs, 50.0);
        }

        [Test]
        public void HouseInspection_SaysWhoLivesThereAndWhyTheyChanged()
        {
            var camp = SimTestUtil.NewCampaign();
            var s = camp.State;
            var h = s.households[0];
            h.lastReason = "Heard about the unpaid wages";
            h.registered = true;
            Assert.AreEqual(HouseInspection.FamilyName(s, 0), HouseInspection.FamilyName(s, 0), "a family keeps its name");
            StringAssert.Contains(s.constituencies[h.constituency].name, HouseInspection.Title(s, 0));
            string body = HouseInspection.Body(s, 0);
            StringAssert.Contains("Registered to vote", body);
            StringAssert.Contains("Heard about the unpaid wages", body);
            StringAssert.Contains("Has not heard Lantern Radio yet", body);
        }
    }
}
