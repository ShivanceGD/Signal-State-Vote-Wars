using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: deterministic, seedable random numbers for every simulation roll (Fact Desk exposure, rumour mutation, vote noise).</summary>
    /// <remarks>Usage: create one per system from the campaign seed; save <see cref="State"/> with the game and restore it on load so reloading never changes an outcome (GDD §6.4: rolls are seeded).
    /// Notes: xorshift64* algorithm; identical results on every platform; not thread-safe; never use UnityEngine.Random inside the simulation.</remarks>
    public sealed class SimRandom
    {
        private ulong _state;

        /// <summary>Purpose: create a generator from a seed.</summary>
        /// <param name="seed">Any value; 0 is remapped to a fixed non-zero constant because xorshift cannot start from 0.</param>
        public SimRandom(ulong seed)
        {
            _state = seed == 0 ? 0x9E3779B97F4A7C15UL : seed;
        }

        /// <summary>Purpose: the internal state, for save files.</summary>
        /// <remarks>Usage: write it when saving; assign it after loading to continue the exact same sequence.</remarks>
        public ulong State
        {
            get => _state;
            set => _state = value == 0 ? 0x9E3779B97F4A7C15UL : value;
        }

        /// <summary>Purpose: next raw 64-bit value; the base of every other method.</summary>
        public ulong NextULong()
        {
            _state ^= _state >> 12;
            _state ^= _state << 25;
            _state ^= _state >> 27;
            return _state * 0x2545F4914F6CDD1DUL;
        }

        /// <summary>Purpose: uniform double in [0, 1).</summary>
        public double NextDouble() => (NextULong() >> 11) * (1.0 / (1UL << 53));

        /// <returns>An integer in [minInclusive, maxExclusive).</returns>
        /// <exception cref="ArgumentOutOfRangeException">If maxExclusive is not greater than minInclusive.</exception>
        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), "maxExclusive must be greater than minInclusive.");
            ulong span = (ulong)((long)maxExclusive - minInclusive);
            return (int)((long)minInclusive + (long)(NextULong() % span));
        }

        /// <summary>Purpose: true with the given probability (e.g. a 0.35 exposure chance).</summary>
        /// <param name="probability">0..1; values outside are clamped.</param>
        public bool Chance(double probability) => NextDouble() < Math.Max(0.0, Math.Min(1.0, probability));
    }
}
