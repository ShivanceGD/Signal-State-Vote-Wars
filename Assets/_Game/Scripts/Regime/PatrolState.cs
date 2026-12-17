namespace SignalState.Regime
{
    /// <summary>Purpose: a patrol's alert state (GDD §7.3): Patrol → Suspicious (?) → Chase (!) → Lost (…).</summary>
    public enum PatrolState { Patrol = 0, Suspicious = 1, Chase = 2, Lost = 3 }
}
