namespace SignalState.Simulation
{
    /// <summary>Purpose: one household a broadcast reaches, with the signal Clarity there (0..1).</summary>
    /// <remarks>Usage: the world computes it from distance, relays and the transmitter; the balance bot uses <see cref="ReachModel"/>.</remarks>
    public readonly struct ReachEntry
    {
        public readonly int household;
        public readonly float clarity;
        public ReachEntry(int household, float clarity) { this.household = household; this.clarity = clarity; }
    }
}
