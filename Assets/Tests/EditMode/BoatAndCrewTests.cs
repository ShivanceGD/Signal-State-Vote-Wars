using NUnit.Framework;
using SignalState.Simulation;

namespace SignalState.Tests
{
    /// <summary>Purpose: P1 rules for the boat, gadgets, crew stations, custody choices and quote corrections (GDD §6.2, §6.7, §7.1a, §7.5–7.7, §10.6).</summary>
    public class BoatAndCrewTests
    {
        [Test]
        public void Modules_CostParts_AndStopAtTheRefitCap()
        {
            var c = SimTestUtil.NewCampaign();
            c.State.resources.parts = 1000;
            Assert.AreEqual("", c.UpgradeModule(BoatModule.Engine));
            Assert.AreEqual("", c.UpgradeModule(BoatModule.Engine));
            Assert.AreEqual(1000 - 40 - 80, c.State.resources.parts);
            Assert.AreEqual("Needs the next refit.", c.UpgradeModule(BoatModule.Engine), "The Marigold caps modules at level 2");
            c.Refit(1);
            Assert.AreEqual("", c.UpgradeModule(BoatModule.Engine));
            Assert.AreEqual(3, c.ModuleLevel(BoatModule.Engine));
            Assert.AreEqual(1.24f, c.SpeedMultiplier(false), 0.001f);
        }

        [Test]
        public void Modules_NeedEnoughParts()
        {
            var c = SimTestUtil.NewCampaign();
            c.State.resources.parts = 10;
            Assert.AreNotEqual("", c.UpgradeModule(BoatModule.Antenna));
            Assert.AreEqual(0, c.ModuleLevel(BoatModule.Antenna));
        }

        [Test]
        public void Antenna_LowersBroadcastHeat()
        {
            var a = SimTestUtil.NewCampaign(3);
            var b = SimTestUtil.NewCampaign(3);
            b.State.resources.parts = 500;
            b.UpgradeModule(BoatModule.Antenna); b.UpgradeModule(BoatModule.Antenna);
            var ha = a.Broadcast(new BroadcastPlan(), ReachModel.ForConstituency(a.State, 0), 0).heatAfter;
            var hb = b.Broadcast(new BroadcastPlan(), ReachModel.ForConstituency(b.State, 0), 0).heatAfter;
            Assert.AreEqual(ha * 0.84f, hb, 0.01f);
        }

        [Test]
        public void Gadgets_HaveDailyUses_AndRechargeAtDawn()
        {
            var c = SimTestUtil.NewCampaign();
            Assert.IsFalse(c.UseGadget(Gadget.DecoyBuoy), "Locked gadgets can't be used");
            c.UnlockGadget(Gadget.DecoyBuoy);
            Assert.IsTrue(c.UseGadget(Gadget.DecoyBuoy));
            Assert.IsTrue(c.UseGadget(Gadget.DecoyBuoy));
            Assert.IsFalse(c.UseGadget(Gadget.DecoyBuoy));
            c.EndDay();
            Assert.AreEqual(2, c.GadgetUses(Gadget.DecoyBuoy));
        }

        [Test]
        public void Crew_AtMostTwoAboard_AndLenaCountsAsCrew()
        {
            var c = SimTestUtil.NewCampaign();
            c.AddCrew(CrewMember.Pell);
            c.AddCrew(CrewMember.Lena);
            c.AddCrew(CrewMember.Amos);
            Assert.IsTrue(c.State.lenaInCrew);
            Assert.AreEqual(2, c.State.boat.aboard.Count);
            Assert.IsFalse(c.IsAboard(CrewMember.Amos));
            Assert.AreNotEqual("", c.SetAboard(CrewMember.Amos, true));
            c.SetAboard(CrewMember.Pell, false);
            Assert.AreEqual("", c.SetAboard(CrewMember.Amos, true));
        }

        [Test]
        public void LenaAtTheRecorder_LowersExposureRisk()
        {
            var c = SimTestUtil.NewCampaign();
            var claim = new AiredClaim { kind = EvidenceKind.Fabrication, dayAired = c.State.day };
            float without = FactDesk.ExposureChance(c.State, c.Config, claim);
            claim.lenaRecorded = true;
            Assert.AreEqual(without - 0.10f, FactDesk.ExposureChance(c.State, c.Config, claim), 0.0001f);
        }

        [Test]
        public void Custody_NoteEscapeAndWait()
        {
            var c = SimTestUtil.NewCampaign();
            int ap = c.ActionPoints;
            c.CustodyNote();
            Assert.AreEqual(ap, c.ActionPoints, "No note without custody");
            c.Capture();
            int apIn = c.ActionPoints;
            c.CustodyNote();
            Assert.AreEqual(apIn + 1, c.ActionPoints);
            float aw = c.State.awareness;
            c.CustodyEscape();
            Assert.IsFalse(c.InCustody);
            Assert.AreEqual(3, c.State.wantedDays);
            Assert.Greater(c.State.awareness, aw);
        }

        [Test]
        public void CustodyWait_RaisesTrustWhereLanternIsKnown()
        {
            var c = SimTestUtil.NewCampaign();
            c.Broadcast(new BroadcastPlan(), ReachModel.ForConstituency(c.State, 0), 0);
            c.Capture();
            var h = c.State.households.Find(x => x.district == 0);
            float before = h.trust;
            c.CustodyWait();
            Assert.Greater(h.trust, before);
        }

        [Test]
        public void Tea_RestoresVoice_AndCorrectionRaisesIntegrity()
        {
            var c = SimTestUtil.NewCampaign();
            c.State.voice = 50f;
            Assert.IsFalse(c.UseTea());
            c.State.resources.teaWithHoney = 1;
            Assert.IsTrue(c.UseTea());
            Assert.AreEqual(65f, c.State.voice, 0.001f);

            Assert.IsFalse(c.CorrectLatestQuote(0));
            c.State.quotes.Add(new Quote { id = 9, text = "x", mutations = 1 });
            float integrity = c.State.integrity;
            Assert.IsTrue(c.CorrectLatestQuote(0));
            Assert.AreEqual(integrity + 2f, c.State.integrity, 0.001f);
            Assert.IsNull(c.LatestMutatedQuote());
        }

        [Test]
        public void Hull_MinesAndReefsDamageIt_ItLeaksBelow30_AndIsRepairedOvernightWithParts()
        {
            var c = SimTestUtil.NewCampaign();
            var boat = c.Config.boat;
            float full = c.SpeedMultiplier(false);
            Assert.IsFalse(c.DamageHull(boat.mineHullDamage));
            Assert.AreEqual(60f, c.State.boat.hull, 0.01f);
            Assert.IsFalse(c.Leaking);
            Assert.IsFalse(c.DamageHull(boat.mineHullDamage));
            Assert.IsTrue(c.Leaking, "below 30 the hull leaks");
            Assert.AreEqual(full * 0.7f, c.SpeedMultiplier(false), 0.001f, "GDD §7.1: speed −30%");
            Assert.IsTrue(c.DamageHull(boat.mineHullDamage), "at 0 the boat must be towed");
            Assert.AreEqual(0f, c.State.boat.hull, 0.01f);

            c.State.resources.parts = 0;
            c.EndDay();
            Assert.AreEqual(boat.hullTowPatch, c.State.boat.hull, 0.01f, "no Parts: patched to the leak line");
            c.State.resources.parts = boat.hullRepairParts;
            c.EndDay();
            Assert.AreEqual(boat.hullMax, c.State.boat.hull, 0.01f);
            Assert.AreEqual(0, c.State.resources.parts);
        }

        [Test]
        public void Hull_TheHullModuleAndIronwoodTakeDamageOff()
        {
            var c = SimTestUtil.NewCampaign();
            c.State.boat.moduleLevels[(int)BoatModule.Hull] = 1;
            c.DamageHull(40f);
            Assert.AreEqual(100f - 32f, c.State.boat.hull, 0.01f, "+20% resistance");
            c.State.boat.hull = 100f;
            c.State.boat.moduleLevels[(int)BoatModule.Hull] = 3;
            c.DamageHull(40f);
            Assert.AreEqual(100f - 16f, c.State.boat.hull, 0.01f, "Ironwood Planking halves what is left");
        }
    }
}
