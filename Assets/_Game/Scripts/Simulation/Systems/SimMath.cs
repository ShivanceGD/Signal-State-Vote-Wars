using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: small math helpers shared by the simulation (clamps and seeded Gaussian noise).</summary>
    public static class SimMath
    {
        public static float Clamp(float v, float min, float max) => v < min ? min : v > max ? max : v;
        public static float ClampSupport(float v) => Clamp(v, -100f, 100f);
        public static float Clamp100(float v) => Clamp(v, 0f, 100f);

        /// <summary>Purpose: normally distributed noise (Box-Muller) from the seeded generator.</summary>
        public static float Gaussian(SimRandom rng, float mean, float spread)
        {
            double u1 = 1.0 - rng.NextDouble();
            double u2 = rng.NextDouble();
            double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
            return (float)(mean + z * spread);
        }

        /// <returns>A uniform float in [min, max).</returns>
        public static float Uniform(SimRandom rng, float min, float max) => (float)(min + rng.NextDouble() * (max - min));
    }
}
