using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: tuning for broadcasts, Voice, Integrity, the Fact Desk, Heat and silence (GDD §6.1–6.6).</summary>
    /// <remarks>Notes: arrays are indexed by <see cref="BroadcastLength"/> or <see cref="EvidenceKind"/>. Values marked "proposed" are not in the GDD yet.</remarks>
    [Serializable]
    public class BroadcastConfig
    {
        public float[] baseImpact = { 4f, 8f, 14f };
        public float[] voiceCost = { 8f, 15f, 30f };
        public float[] heat = { 10f, 25f, 45f };
        public float[] evidenceBonus = { 8f, 6f, 10f, 16f };
        public float[] evidenceIntegrityCost = { 0f, 0f, 3f, 10f };
        public int maxEvidence = 2;
        /// <summary>proposed: evidence bonus is scaled by Clarity so distant houses don't get the full bonus.</summary>
        public bool evidenceScalesWithClarity = true;
        public float fearfulToneFear = 6f;
        public float hopefulToneFear = -4f;
        public float interestPerBroadcast = 5f;
        public float trustPerTrueBroadcast = 1f;
        public float voiceTrustMin = 0.6f;
        public float localVoiceMultiplier = 1.3f;
        /// <summary>proposed: tone fit for liked / other tones, plus a bonus when tone and mood match.</summary>
        public float toneLiked = 1.2f;
        public float toneOther = 0.8f;
        public float toneMoodMatch = 0.1f;
        public float toneMin = 0.5f;
        public float toneMax = 1.3f;

        public float voiceMax = 100f;
        public float voiceSleep = 60f;
        public float voiceSleepAboard = 40f;
        public float hoarseBelow = 40f;
        public float hoarseMultiplier = 0.8f;
        public float longNeedsVoice = 15f;
        public float anticipationMultiplier = 1.3f;
        public int anticipationMinDays = 1;
        public int anticipationMaxDays = 2;
        public int rumoursOfCaptureDays = 3;
        public float rumoursOfCaptureFear = 5f;

        public float integrityStart = 70f;
        public float integrityExposed = 10f;
        public float influencersRefuseBelow = 40f;

        public float factDeskBase = 0.20f;
        public float factDeskPerDay = 0.05f;
        public float factDeskNoLena = 0.15f;
        public float factDeskMax = 0.95f;
        public float factDeskRumourFactor = 0.5f;
        /// <summary>Days after which a claim stops being checked; −1 = never (Hardline).</summary>
        public int factDeskStopAfterDays = 14;
        public float exposureBacklash = 1.5f;

        public float heatDfBoat = 40f;
        public float heatTwoDfBoats = 70f;
        public float heatLockdown = 100f;
        public float heatDecayPerMinute = 2f;
        /// <summary>proposed: share of Heat that stays local when the district has a relay tower.</summary>
        public float relayHeatShare = 0.6f;
    }
}
