using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: a Rumour or Fabrication that went on air; checked nightly by the Fact Desk (GDD §6.4).</summary>
    /// <remarks>Notes: stores the Support each household got, so exposure can take it back.</remarks>
    [Serializable]
    public class AiredClaim
    {
        public int id;
        public EvidenceKind kind;
        public int dayAired;
        public bool exposed;
        public bool verified;
        /// <summary>Out of the file for good: it survived its check, was dropped as true, or was never reached in time.</summary>
        public bool cold;
        /// <summary>A Rumour that happens to be true: the Fact Desk can find nothing against it.</summary>
        public bool isTrue;
        public int[] households = Array.Empty<int>();
        public float[] supportGiven = Array.Empty<float>();
        public string text = "";
        /// <summary>Aired with Lena at the Recorder station (lower exposure risk, GDD §7.1a).</summary>
        public bool lenaRecorded;
        /// <summary>The issue it was aired on (an <see cref="Issue"/> value), and the local issue id or −1: Facts on the same issue bury it (GDD §6.4).</summary>
        public int issue;
        public int localIssue = -1;
        /// <summary>How many Fact broadcasts on the same issue to the same constituency have buried it.</summary>
        public int buried;
        /// <summary>Withdrawn on air with a Correction: out of the file.</summary>
        public bool retracted;
        /// <summary>Hardline: it survived one roll and was kept in the file for a second.</summary>
        public bool reopened;
        /// <summary>The day of its last roll, so one night never rolls a claim twice.</summary>
        public int lastCheckedDay = -1;
    }
}
