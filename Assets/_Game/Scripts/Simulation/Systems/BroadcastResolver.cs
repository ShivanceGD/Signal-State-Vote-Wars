using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: the broadcast effect formula for one household (GDD §6.1).</summary>
    /// <remarks>Notes: pure functions with no side effects, so the Composer preview and the real broadcast use the same maths.</remarks>
    public static class BroadcastResolver
    {
        /// <summary>Purpose: ΔSupport for one household.</summary>
        /// <param name="voiceCondition">1, or the hoarse multiplier.</param>
        /// <param name="anticipation">1, or the Anticipation multiplier for this district.</param>
        public static float SupportDelta(CampaignState s, SimConfig c, Household h, BroadcastPlan plan, float clarity, float voiceCondition, float anticipation)
        {
            var b = c.broadcast;
            float core = b.baseImpact[(int)plan.length]
                         * IssueFit(s, c, h, plan)
                         * ToneFit(c, h, plan.tone)
                         * VoiceTrust(s, c, h, plan)
                         * clarity * voiceCondition * anticipation;
            float bonus = 0f;
            foreach (var e in plan.evidence) bonus += b.evidenceBonus[(int)e];
            if (b.evidenceScalesWithClarity) bonus *= clarity;
            float delta = core + bonus;
            if (delta > 0f && c.opinion.persuasionHeadroomExponent > 0f)
                delta *= (float)System.Math.Pow((100f - h.support) / 200f, c.opinion.persuasionHeadroomExponent);
            return delta;
        }

        public static float IssueFit(CampaignState s, SimConfig c, Household h, BroadcastPlan plan)
        {
            var o = c.opinion;
            if (plan.localIssue >= 0)
                return Array.IndexOf(s.localIssues[plan.localIssue].affectedConstituencies, h.constituency) >= 0 ? o.localIssueWeight : o.issueFitMin;
            return SimMath.Clamp(h.values[(int)plan.issue], o.issueFitMin, o.issueFitMax);
        }

        public static float ToneFit(SimConfig c, Household h, Tone tone)
        {
            var b = c.broadcast;
            var profile = c.voterTypes[(int)h.voterType];
            float fit = Array.IndexOf(profile.likedTones, tone) >= 0 ? b.toneLiked : b.toneOther;
            bool match = (h.mood == Mood.Hopeful && (tone == Tone.Hopeful || tone == Tone.Humorous))
                         || (h.mood == Mood.Angry && tone == Tone.Angry)
                         || (h.mood == Mood.Afraid && tone == Tone.Solemn)
                         || (h.mood == Mood.Proud && tone == Tone.Solemn);
            if (match) fit += b.toneMoodMatch;
            if (h.mood == Mood.Afraid && tone == Tone.Fearful) fit -= b.toneMoodMatch;
            return SimMath.Clamp(fit, b.toneMin, b.toneMax);
        }

        public static float VoiceTrust(CampaignState s, SimConfig c, Household h, BroadcastPlan plan)
        {
            float t = c.broadcast.voiceTrustMin + h.trust / 100f;
            if (plan.voice == VoiceSource.LocalInfluencer && plan.influencer >= 0 && s.influencers[plan.influencer].constituency == h.constituency)
                t *= c.broadcast.localVoiceMultiplier;
            if (s.shaken) t *= 0.9f;
            return t;
        }

        /// <summary>Purpose: ΔFear from the tone (GDD §6.1).</summary>
        public static float FearDelta(SimConfig c, Tone tone)
            => tone == Tone.Fearful ? c.broadcast.fearfulToneFear : tone == Tone.Hopeful ? c.broadcast.hopefulToneFear : 0f;
    }
}
