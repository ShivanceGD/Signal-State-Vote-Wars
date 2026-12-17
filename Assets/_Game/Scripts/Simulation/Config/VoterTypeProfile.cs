using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: what a voter type cares about and which tones it likes (GDD §5.2).</summary>
    [Serializable]
    public class VoterTypeProfile
    {
        public VoterType type;
        /// <summary>Weight per national issue, indexed by <see cref="Issue"/>.</summary>
        public float[] values = new float[4];
        public Tone[] likedTones = Array.Empty<Tone>();
        public float startFear;
    }
}
