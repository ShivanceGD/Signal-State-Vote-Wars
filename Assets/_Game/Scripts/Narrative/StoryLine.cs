using System.Collections.Generic;

namespace SignalState.Narrative
{
    /// <summary>Purpose: one line of the story as the UI shows it: speaker (empty for narration), text and tags.</summary>
    public readonly struct StoryLine
    {
        public readonly string speaker;
        public readonly string text;
        public readonly IReadOnlyList<string> tags;

        public StoryLine(string speaker, string text, IReadOnlyList<string> tags) { this.speaker = speaker; this.text = text; this.tags = tags; }

        public bool IsNarration => string.IsNullOrEmpty(speaker);

        /// <summary>Purpose: split "Name: text" into speaker and text (Ink contract, "Lines").</summary>
        public static StoryLine Parse(string raw, IReadOnlyList<string> tags)
        {
            string text = (raw ?? "").Trim();
            int colon = text.IndexOf(": ", System.StringComparison.Ordinal);
            // A speaker is a short capitalised name (at most three words) before the first ": ".
            if (colon > 0 && colon <= 24 && char.IsUpper(text[0]) && text.Substring(0, colon).Split(' ').Length <= 3)
                return new StoryLine(text.Substring(0, colon), text.Substring(colon + 2), tags);
            return new StoryLine("", text, tags);
        }
    }
}
