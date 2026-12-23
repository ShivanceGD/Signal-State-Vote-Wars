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
        /// <summary>Integrity gained when an aired Rumour is investigated and proves true (GDD §6.4).</summary>
        public float integrityVerified = 3f;
        public float influencersRefuseBelow = 40f;

        // Fact Desk (GDD §6.4).
        /// <summary>The night the Fact Desk opens; nothing is checked before it.</summary>
        public int factDeskOpensDay = 14;
        public int factDeskChecksPerNight = 1;
        /// <summary>Extra checks on a night the regime presses the Fact Desk (GDD §10.2).</summary>
        public int factDeskPressExtraChecks = 2;
        public float factDeskFabricationChance = 0.60f;
        /// <summary>For a Rumour that is false; a true Rumour is never exposed.</summary>
        public float factDeskRumourChance = 0.40f;
        public float factDeskLenaCut = 0.15f;
        /// <summary>Floor of the chance after every reduction.</summary>
        public float factDeskMinChance = 0.10f;
        /// <summary>Multiplier on every exposure chance, set by the difficulty (GDD §14.1).</summary>
        public float factDeskChanceFactor = 1f;
        /// <summary>Nights in the file after which an unchecked claim goes cold; −1 = never (Hardline).</summary>
        public int factDeskColdAfterNights = 10;
        /// <summary>Points off a claim's exposure chance for each Fact broadcast that buries it (GDD §6.4).</summary>
        public float factDeskBuryCut = 0.10f;
        /// <summary>Hardline: a claim that survives its roll stays in the file for one more (GDD §14.1).</summary>
        public bool factDeskReopenSurvivors;
        /// <summary>Integrity gained and Trust given to each household in range when a lie is retracted on air (GDD §6.3, §6.4).</summary>
        public float integrityRetracted = 3f;
        public float retractTrust = 1f;
        /// <summary>Share of the Support a claim gave that exposure takes back.</summary>
        public float exposureBacklash = 1f;
        public float exposureTrustLoss = 10f;
        /// <summary>proposed: chance that a Rumour card is true (the GDD gives the rule, not the odds).</summary>
        public float rumourTrueChance = 0.5f;

        public float heatDfBoat = 40f;
        public float heatTwoDfBoats = 70f;
        public float heatLockdown = 100f;
        public float heatMax = 100f;
        /// <summary>Heat lost per real minute while Wren is in the area, and once Wren has left it (GDD §6.5).</summary>
        public float heatDecayPerMinute = 8f;
        public float heatDecayAwayPerMinute = 16f;
        /// <summary>proposed: share of Heat that stays local when the district has a relay tower.</summary>
        public float relayHeatShare = 0.6f;
    }
}
