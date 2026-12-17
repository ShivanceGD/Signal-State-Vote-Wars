namespace SignalState.Narrative
{
    /// <summary>Purpose: parse Ink tags of the form "key:value" or "key" (Ink contract, "Tags").</summary>
    public static class StoryTags
    {
        public static (string key, string value) Split(string tag)
        {
            if (string.IsNullOrEmpty(tag)) return ("", "");
            tag = tag.Trim();
            int i = tag.IndexOf(':');
            return i < 0 ? (tag.ToLowerInvariant(), "") : (tag.Substring(0, i).Trim().ToLowerInvariant(), tag.Substring(i + 1).Trim());
        }
    }
}
