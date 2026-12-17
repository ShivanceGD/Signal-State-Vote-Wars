using System.Collections.Generic;

namespace SignalState.Narrative
{
    /// <summary>Purpose: a choice as the UI shows it, with its Voice cost and duel answer type from choice tags (Ink contract).</summary>
    public readonly struct StoryChoice
    {
        public readonly int index;
        public readonly string text;
        public readonly int voiceCost;
        /// <summary>"truthful", "evasive", "defiant", "lie" or "" (GDD §10.7).</summary>
        public readonly string answer;
        public readonly bool enabled;

        public StoryChoice(int index, string text, int voiceCost, string answer, bool enabled)
        {
            this.index = index; this.text = text; this.voiceCost = voiceCost; this.answer = answer; this.enabled = enabled;
        }

        public static StoryChoice From(int index, string text, IReadOnlyList<string> tags, float voice)
        {
            int cost = 0; string answer = "";
            if (tags != null)
                foreach (var t in tags)
                {
                    var (k, v) = StoryTags.Split(t);
                    if (k == "cost") int.TryParse(v, out cost);
                    else if (k == "answer") answer = v;
                }
            return new StoryChoice(index, text, cost, answer, voice >= cost);
        }
    }
}
