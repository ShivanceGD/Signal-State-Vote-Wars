using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: a Rumour or Fabrication that went on air; checked nightly by the Fact Desk (GDD §6.4).</summary>
    /// <remarks>Notes: stores the Support each household got, so exposure can reverse it at 150%.</remarks>
    [Serializable]
    public class AiredClaim
    {
        public int id;
        public EvidenceKind kind;
        public int dayAired;
        public bool exposed;
        public bool verified;
        public int[] households = Array.Empty<int>();
        public float[] supportGiven = Array.Empty<float>();
        public string text = "";
        /// <summary>Aired with Lena at the Recorder station (lower exposure risk, GDD §7.1a).</summary>
        public bool lenaRecorded;
    }
}
