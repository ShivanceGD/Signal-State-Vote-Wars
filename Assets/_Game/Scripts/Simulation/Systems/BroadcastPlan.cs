using System;
using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: the cards the player put together in the Broadcast Composer (GDD §6.1).</summary>
    [Serializable]
    public class BroadcastPlan
    {
        public Issue issue = Issue.Peace;
        /// <summary>A discovered local issue id, or −1 to use <see cref="issue"/>.</summary>
        public int localIssue = -1;
        public Tone tone = Tone.Hopeful;
        public List<EvidenceKind> evidence = new List<EvidenceKind>();
        public VoiceSource voice = VoiceSource.Wren;
        /// <summary>The influencer whose recorded voice is used, when <see cref="voice"/> is LocalInfluencer.</summary>
        public int influencer = -1;
        public BroadcastLength length = BroadcastLength.Standard;
        public string text = "";
        /// <summary>The id of an aired claim this broadcast retracts (the Correction card, GDD §6.4), or −1 for a normal broadcast.</summary>
        public int correctionOf = -1;

        /// <summary>Purpose: true if every evidence card is true (Fact or Testimony); earns Trust.</summary>
        public bool OnlyTrueClaims => !evidence.Contains(EvidenceKind.Rumour) && !evidence.Contains(EvidenceKind.Fabrication);
    }
}
