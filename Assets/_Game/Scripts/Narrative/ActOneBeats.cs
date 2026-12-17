using System;
using System.Collections.Generic;

namespace SignalState.Narrative
{
    /// <summary>Purpose: decides which Ink knots play for a trigger in the Prologue and Act I (Docs/Narrative/INK_CONTRACT.md).</summary>
    /// <remarks>Usage: <see cref="StoryDirector"/> calls <see cref="Pick"/> at each trigger and plays the returned knots in order.
    /// Notes: pure C# (no Unity) so it can be unit-tested; "already played" comes from Ink's visit counts, which are saved with the story.</remarks>
    public static class ActOneBeats
    {
        /// <summary>First-meeting knot for each Fisher's Reach constituency's influencer.</summary>
        public static readonly Dictionary<string, string> FirstMeeting = new Dictionary<string, string>
        {
            { "Lighthouse Point", "lighthouse_point" },
            { "Gull Haven", "rosa_cafe" },
            { "Netmakers' Row", "ibbot" },
            { "Kettle Isle", "doran" },
        };

        /// <summary>Purpose: the knots to play now.</summary>
        /// <param name="trigger">What just happened.</param>
        /// <param name="day">Campaign day (after dawn for Morning).</param>
        /// <param name="played">Visit count of a knot (0 = never played).</param>
        /// <param name="shaken">Wren is Shaken after an interrogation.</param>
        /// <param name="captures">Total captures so far (including this one on Capture).</param>
        /// <param name="talkConstituency">Constituency name for <see cref="StoryTrigger.Talk"/>.</param>
        public static List<string> Pick(StoryTrigger trigger, int day, Func<string, int> played, bool shaken = false, int captures = 0, string talkConstituency = "")
        {
            var knots = new List<string>();
            bool Fresh(string k) => played(k) == 0;
            switch (trigger)
            {
                case StoryTrigger.NewGame:
                    if (Fresh("prologue")) knots.Add("prologue");
                    if (day == 1 && Fresh("act1_day1")) knots.Add("act1_day1");
                    break;
                case StoryTrigger.Morning:
                    if (day == 1 && Fresh("act1_day1")) knots.Add("act1_day1");
                    else if (day >= 2 && day <= 6 && Fresh("pell_recruit")) knots.Add("pell_recruit");
                    else if (day == 9 && Fresh("tea_duel")) knots.Add("tea_duel");
                    else if (!Fresh("tea_duel") && Fresh("lena_recruit") && day <= 11) knots.Add("lena_recruit");
                    else if (day >= 10 && day <= 13 && Fresh("fog_chase")) knots.Add("fog_chase");
                    break;
                case StoryTrigger.Newspaper:
                    if (day >= 7 && Fresh("sunday_paper_1")) { knots.Add("sunday_paper_1"); knots.Add("stinger_fact_desk"); }
                    else if (day >= 14 && Fresh("sunday_paper_2")) knots.Add("sunday_paper_2");
                    break;
                case StoryTrigger.Night:
                    if (shaken) knots.Add("shaken_recovery");
                    if (day >= 4 && Fresh("gambit_clues")) knots.Add("gambit_clues");
                    if (day >= 12 && Fresh("refit_one")) knots.Add("refit_one");
                    if (day >= 14 && Fresh("act1_ending")) knots.Add("act1_ending");
                    break;
                case StoryTrigger.Capture:
                    if (captures == 1 && day >= 5 && day <= 9 && Fresh("tea_duel")) knots.Add("tea_duel");
                    break;
                case StoryTrigger.Talk:
                    if (FirstMeeting.TryGetValue(talkConstituency, out var first) && Fresh(first) && (first != "doran" || day >= 8)) knots.Add(first);
                    else knots.Add("talk_influencer");
                    break;
            }
            return knots;
        }
    }
}
