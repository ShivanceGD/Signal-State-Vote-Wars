namespace SignalState.Core
{
    /// <summary>Purpose: what gameplay code needs from the story player (Ink, in the Narrative assembly) without depending on it.</summary>
    /// <remarks>Usage: get it from <see cref="GameSession.Story"/>; it may be null in test scenes.</remarks>
    public interface IStoryPlayer
    {
        /// <summary>True while a dialogue or story sequence holds the screen (not during sailing objectives).</summary>
        bool IsPlaying { get; }
        /// <summary>Talk to the influencer of a constituency (first meeting plays their scene).</summary>
        void TalkToInfluencer(int influencerId);
        /// <summary>Tell the story that something happened (e.g. "first_broadcast", "arrived_bay"), releasing a <c>#wait:</c>.</summary>
        void RaiseEvent(string name);
        /// <summary>Frame on which the last scene ended (so the key that closed it does not also start something else).</summary>
        int EndedFrame { get; }
        /// <summary>Write where the story is (scene, line, what it waits for) into the campaign state, before a mid-day save.</summary>
        void WriteSave();
    }
}
