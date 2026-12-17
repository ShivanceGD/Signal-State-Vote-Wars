using NUnit.Framework;
using SignalState.Simulation;

namespace SignalState.Tests
{
    /// <summary>Purpose: prove that simulation rolls are deterministic and saveable (GDD §6.4: seeded rolls; reloading must not change outcomes).</summary>
    public class SimRandomTests
    {
        [Test]
        public void SameSeed_GivesSameSequence()
        {
            var a = new SimRandom(42);
            var b = new SimRandom(42);
            for (int i = 0; i < 1000; i++)
                Assert.AreEqual(a.NextULong(), b.NextULong());
        }

        [Test]
        public void RestoredState_ContinuesExactSequence()
        {
            var original = new SimRandom(7);
            for (int i = 0; i < 50; i++) original.NextULong();
            ulong saved = original.State;
            ulong expected = original.NextULong();

            var restored = new SimRandom(1) { State = saved };
            Assert.AreEqual(expected, restored.NextULong());
        }

        [Test]
        public void Range_StaysInBounds()
        {
            var rng = new SimRandom(123);
            for (int i = 0; i < 10000; i++)
            {
                int v = rng.Range(-10, 11);
                Assert.That(v, Is.InRange(-10, 10));
            }
        }

        [Test]
        public void NextDouble_IsInUnitInterval()
        {
            var rng = new SimRandom(99);
            for (int i = 0; i < 10000; i++)
            {
                double d = rng.NextDouble();
                Assert.That(d, Is.GreaterThanOrEqualTo(0.0).And.LessThan(1.0));
            }
        }

        [Test]
        public void Chance_RespectsExtremes()
        {
            var rng = new SimRandom(5);
            for (int i = 0; i < 1000; i++)
            {
                Assert.IsFalse(rng.Chance(0.0));
                Assert.IsTrue(rng.Chance(1.0));
            }
        }

        [Test]
        public void ZeroSeed_IsValid()
        {
            var rng = new SimRandom(0);
            Assert.AreNotEqual(0UL, rng.NextULong());
        }
    }
}
