using System.Collections.Generic;
using Ink.Runtime;
using NUnit.Framework;
using SignalState.Narrative;
using UnityEditor;
using UnityEngine;

namespace SignalState.Tests
{
    /// <summary>Purpose: the compiled Ink story keeps the contract (Docs/Narrative/INK_CONTRACT.md): every entry knot exists and plays to the end without runtime errors, whichever choices are made; the beat scheduler picks the right scenes.</summary>
    public class StoryTests
    {
        private static readonly string[] Knots =
        {
            "prologue", "act1_day1", "rosa_cafe", "ibbot", "doran", "lighthouse_point", "pell_recruit", "gambit_clues", "tea_duel",
            "lena_recruit", "fog_chase", "refit_one", "sunday_paper_1", "sunday_paper_2", "stinger_fact_desk", "act1_ending",
            "talk_influencer", "custody_day", "shaken_recovery",
        };

        private static Story Load()
        {
            var json = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Game/Narrative/Ink/SignalState.json");
            Assert.IsNotNull(json, "Compile the story first (Tools > Signal State > Compile Story)");
            var s = new Story(json.text) { allowExternalFunctionFallbacks = false };
            s.BindExternalFunction("voice", () => 60, true);
            s.BindExternalFunction("spend_voice", (int n) => true);
            s.BindExternalFunction("integrity", () => 70, true);
            s.BindExternalFunction("change_integrity", (int n) => { });
            s.BindExternalFunction("evidence", (string k) => 1, true);
            s.BindExternalFunction("gain_evidence", (string k) => { });
            s.BindExternalFunction("discover_issue", (string seat) => "The harbour tax");
            s.BindExternalFunction("win_influencer", (string seat) => true);
            s.BindExternalFunction("support", (string seat) => 5, true);
            s.BindExternalFunction("day", () => 7, true);
            s.BindExternalFunction("awareness", () => 30, true);
            s.BindExternalFunction("add_crew", (string n) => { });
            s.BindExternalFunction("unlock_gadget", (string n) => { });
            s.BindExternalFunction("gain_parts", (int n) => { });
            s.BindExternalFunction("gain_tea", () => { });
            s.BindExternalFunction("refit", (int n) => { });
            s.BindExternalFunction("latest_quote", () => "The Lantern says the nets will burn", true);
            s.BindExternalFunction("correct_quote", () => true);
            s.BindExternalFunction("custody_note", () => { });
            s.BindExternalFunction("custody_escape", () => { });
            s.BindExternalFunction("custody_wait", () => { });
            s.BindExternalFunction("custody_days", () => 2, true);
            s.BindExternalFunction("recover", () => { });
            return s;
        }

        [Test]
        public void EveryKnot_PlaysToTheEnd_WithFirstAndLastChoices([Values(false, true)] bool pickLast)
        {
            foreach (var knot in Knots)
            {
                var s = Load();
                var errors = new List<string>();
                s.onError += (msg, type) => { if (type == Ink.ErrorType.Error) errors.Add(msg); };
                s.variablesState["current_influencer"] = "Gull Haven";
                s.ChoosePathString(knot);
                int steps = 0;
                while (steps++ < 3000)
                {
                    while (s.canContinue) s.Continue();
                    if (s.currentChoices.Count == 0) break;
                    s.ChooseChoiceIndex(pickLast ? s.currentChoices.Count - 1 : 0);
                }
                Assert.Less(steps, 3000, $"{knot} never ends (pickLast={pickLast})");
                Assert.IsEmpty(errors, $"{knot}: " + string.Join(" | ", errors));
            }
        }

        [Test]
        public void Story_CountsKnotVisits()
        {
            // StoryDirector decides what has played from visit counts; the story must be compiled with countAllVisits.
            var s = Load();
            s.ChoosePathString("rosa_cafe");
            while (s.canContinue || s.currentChoices.Count > 0) { while (s.canContinue) s.Continue(); if (s.currentChoices.Count > 0) s.ChooseChoiceIndex(0); }
            Assert.Greater(s.state.VisitCountAtPathString("rosa_cafe"), 0);
        }

        [Test]
        public void VoiceKeys_MatchTheManifest()
        {
            // Tools/audio/vo_manifest.py and VoiceKey must agree, or no voice clip is ever found.
            string path = System.IO.Path.Combine(Application.dataPath, "..", "Tools", "audio", "vo_manifest.json");
            Assume.That(System.IO.File.Exists(path), "Run Tools/audio/vo_manifest.py first");
            var list = JsonUtility.FromJson<Manifest>("{\"items\":" + System.IO.File.ReadAllText(path) + "}");
            Assert.Greater(list.items.Length, 100);
            foreach (var line in list.items)
                Assert.AreEqual(line.key, VoiceKey.For(line.speaker, line.text), line.text);
        }

        [System.Serializable] private class ManifestLine { public string key, speaker, text; }
        [System.Serializable] private class Manifest { public ManifestLine[] items; }

        [Test]
        public void Lines_ParseSpeakers()
        {
            Assert.AreEqual("Wren", StoryLine.Parse("Wren: The tide's turning.", null).speaker);
            Assert.AreEqual("The tide's turning.", StoryLine.Parse("Wren: The tide's turning.", null).text);
            Assert.IsTrue(StoryLine.Parse("rain on the glass", null).IsNarration);
        }

        [Test]
        public void Beats_FollowTheContract()
        {
            var none = new System.Func<string, int>(_ => 0);
            CollectionAssert.AreEqual(new[] { "prologue", "act1_day1" }, ActOneBeats.Pick(StoryTrigger.NewGame, 1, none));
            CollectionAssert.AreEqual(new[] { "pell_recruit" }, ActOneBeats.Pick(StoryTrigger.Morning, 2, none));
            CollectionAssert.AreEqual(new[] { "tea_duel" }, ActOneBeats.Pick(StoryTrigger.Capture, 6, none, captures: 1));
            CollectionAssert.IsEmpty(ActOneBeats.Pick(StoryTrigger.Capture, 6, none, captures: 2));
            CollectionAssert.AreEqual(new[] { "rosa_cafe" }, ActOneBeats.Pick(StoryTrigger.Talk, 3, none, talkConstituency: "Gull Haven"));
            CollectionAssert.AreEqual(new[] { "talk_influencer" }, ActOneBeats.Pick(StoryTrigger.Talk, 3, none, talkConstituency: "Kettle Isle"));
            System.Func<string, int> playedAll = k => 1;
            CollectionAssert.AreEqual(new[] { "talk_influencer" }, ActOneBeats.Pick(StoryTrigger.Talk, 9, playedAll, talkConstituency: "Kettle Isle"));
            var night12 = ActOneBeats.Pick(StoryTrigger.Night, 12, k => k == "gambit_clues" ? 1 : 0);
            CollectionAssert.AreEqual(new[] { "refit_one" }, night12);
        }

        [Test]
        public void LaterTalks_OpenTheIslandsLandmarkRoom_AndCloseItAgain()
        {
            var rooms = new Dictionary<string, string> { { "Gull Haven", "hall" }, { "Netmakers' Row", "loft" }, { "Kettle Isle", "mill" }, { "Lighthouse Point", "none" } };
            foreach (var kv in rooms)
            {
                var s = Load();
                s.variablesState["current_influencer"] = kv.Key;
                s.ChoosePathString("talk_influencer");
                var sceneTags = new List<string>();
                int guard = 0;
                while (guard++ < 200)
                {
                    while (s.canContinue)
                    {
                        s.Continue();
                        foreach (var t in s.currentTags) if (t.StartsWith("scene:")) sceneTags.Add(t.Substring(6).Trim());
                    }
                    if (s.currentChoices.Count == 0) break;
                    s.ChooseChoiceIndex(s.currentChoices.Count - 1); // "Leave."
                }
                Assert.AreEqual(2, sceneTags.Count, kv.Key);
                Assert.AreEqual(kv.Value, sceneTags[0], kv.Key);
                Assert.AreEqual("none", sceneTags[1], kv.Key + ": the talk must end back outside");
            }
        }
    }
}
