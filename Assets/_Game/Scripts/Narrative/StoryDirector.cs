using System;
using System.Collections.Generic;
using Ink.Runtime;
using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Narrative
{
    /// <summary>Purpose: plays the Ink story: picks scenes for campaign moments (<see cref="ActOneBeats"/>), steps through lines and choices, runs the external functions and raises presentation tags.</summary>
    /// <remarks>Usage: one in the Core scene, with the compiled story (SignalState.json). The dialogue UI listens to <see cref="LineShown"/>, <see cref="ChoicesShown"/>, <see cref="TagRaised"/> and calls <see cref="Advance"/> / <see cref="Choose"/>; world set pieces listen to <see cref="TagRaised"/>.
    /// Notes: the clock is held while a scene plays and released while the story waits for the player (<c>#wait:</c>). The story state is written into the campaign state after every scene, whenever it starts waiting, and on a mid-day save (<see cref="WriteSave"/>), so a scene that was open at the save carries on from there. Follows Docs/Narrative/INK_CONTRACT.md.</remarks>
    public class StoryDirector : MonoBehaviour, IStoryPlayer
    {
        [SerializeField] private GameSession session;
        [SerializeField] private TextAsset storyJson;
        [Tooltip("Play the Prologue when a new campaign starts.")]
        [SerializeField] private bool playPrologue = true;

        private float TeaStepSeconds => session != null ? session.Tuning.air.teaStepSeconds : 7f;

        private Story _story;
        private CampaignRunner _runner;
        private readonly Queue<string> _queue = new Queue<string>();
        private string _knot = "";
        private string _waitFor = "";
        private bool _suspended, _choosing, _duel, _resumePending;
        private float _teaTimer;
        private string _lineRaw = "";
        private readonly List<string> _lineTags = new List<string>();
        /// <summary>Tags that stay in force until the scene changes them (fog, sail, scene, duel): saved, and replayed after a load.</summary>
        private readonly Dictionary<string, string> _sticky = new Dictionary<string, string>();
        private static readonly string[] StickyKeys = { "fog", "sail", "scene", "duel" };

        /// <summary>Tags still in force in the open scene, for listeners that start after the story does (district set pieces).</summary>
        public IReadOnlyDictionary<string, string> StickyTags => _sticky;

        public bool IsPlaying => _knot.Length > 0 && !_suspended;
        public int EndedFrame { get; private set; } = -1;
        public bool Waiting => _suspended;
        public string CurrentKnot => _knot;
        /// <summary>The event the story is waiting for while suspended (e.g. "arrived_bay"), or "".</summary>
        public string WaitingFor => _suspended ? _waitFor : "";
        public bool DuelActive => _duel;
        /// <summary>0..1 how cold the tea is within the current step (for the tea timer UI).</summary>
        public float TeaCooling => _duel && _choosing ? Mathf.Clamp01(_teaTimer / TeaStepSeconds) : 0f;
        public int Pressure => GetInt("pressure");
        public int Composure => GetInt("composure");

        public event Action<string> SceneStarted;
        public event Action<StoryLine> LineShown;
        public event Action<IReadOnlyList<StoryChoice>> ChoicesShown;
        /// <summary>Presentation tags (key, value): card, title, panel, scene, sail, fog, credits, duel, sfx, music, vo, objective.</summary>
        public event Action<string, string> TagRaised;
        /// <summary>The story paused for the player (sailing objective) or finished: hide the dialogue.</summary>
        public event Action Hidden;
        public event Action<string> SceneEnded;

        private Campaign Camp => _runner.Campaign;

        private void OnEnable()
        {
            if (session == null) return;
            session.RegisterStory(this);
            session.WhenReady(Bind);
        }

        private void OnDisable()
        {
            if (session == null) return;
            session.RunnerReady -= Bind;
            if (session.Story == (IStoryPlayer)this) session.RegisterStory(null);
            if (_runner == null) return;
            _runner.Dawned -= OnDawn;
            _runner.NightStarted -= OnNight;
            _runner.Captured -= OnCaptured;
            _runner.CustodyDawn -= OnCustodyDawn;
        }

        private void Bind(CampaignRunner runner)
        {
            _runner = runner;
            if (storyJson == null) { Debug.LogWarning("[Story] No compiled story assigned."); return; }
            _story = new Story(storyJson.text);
            _story.onError += (msg, type) => { if (type == Ink.ErrorType.Error) Debug.LogError("[Story] " + msg); else Debug.LogWarning("[Story] " + msg); };
            BindExternals();
            if (!string.IsNullOrEmpty(Camp.State.storyState))
            {
                try { _story.state.LoadJson(Camp.State.storyState); }
                catch (Exception e) { Debug.LogWarning("[Story] Saved story state could not be loaded: " + e.Message); Camp.State.storyKnot = ""; }
                RestoreOpenScene();
            }
            _runner.Dawned += OnDawn;
            _runner.NightStarted += OnNight;
            _runner.Captured += OnCaptured;
            _runner.CustodyDawn += OnCustodyDawn;
            if (playPrologue)
            {
                // Not the scenes a loaded save already has open or queued.
                var opening = ActOneBeats.Pick(StoryTrigger.NewGame, Camp.State.day, Played);
                opening.RemoveAll(k => k == _knot || _queue.Contains(k));
                Enqueue(opening);
            }
        }

        // ───────────────────────── Save and resume ─────────────────────────

        /// <summary>Purpose: put the open scene (if any) into the campaign state, so a save made now resumes it.</summary>
        /// <remarks>Usage: called when the story starts waiting, when a scene ends, and by <see cref="CampaignRunner.SaveNow"/>.
        /// Notes: a save in the middle of dialogue resumes at the line after the one on screen.</remarks>
        public void WriteSave()
        {
            if (_story == null || _runner == null) return;
            var s = Camp.State;
            s.storyState = _story.state.ToJson();
            s.storyKnot = _knot;
            s.storyWaitFor = _knot.Length > 0 ? _waitFor : "";
            s.storyQueue.Clear();
            s.storyQueue.AddRange(_queue);
            s.storyTags.Clear();
            if (_knot.Length > 0)
                foreach (var kv in _sticky) s.storyTags.Add(kv.Key + ":" + kv.Value);
            bool lineOpen = _knot.Length > 0 && !_suspended;
            s.storyLine = lineOpen ? _lineRaw : "";
            s.storyLineTags.Clear();
            if (lineOpen) s.storyLineTags.AddRange(_lineTags);
        }

        private void RestoreOpenScene()
        {
            var s = Camp.State;
            foreach (var k in s.storyQueue) _queue.Enqueue(k);
            if (string.IsNullOrEmpty(s.storyKnot)) return;
            _knot = s.storyKnot;
            _waitFor = s.storyWaitFor ?? "";
            _suspended = _waitFor.Length > 0;
            _lineRaw = s.storyLine ?? "";
            _lineTags.Clear();
            _lineTags.AddRange(s.storyLineTags);
            foreach (var t in s.storyTags)
            {
                int i = t.IndexOf(':');
                if (i > 0) _sticky[t.Substring(0, i)] = t.Substring(i + 1);
            }
            if (_sticky.TryGetValue("duel", out var duel)) _duel = duel != "end";
            if (_knot == "prologue") _runner.HourOverride = 22f;
            if (!_suspended) _runner.Hold(this);
            _resumePending = true; // the UI scene may load after Core: carry on once something is listening
        }

        private void Resume()
        {
            _resumePending = false;
            SceneStarted?.Invoke(_knot);
            foreach (var kv in new List<KeyValuePair<string, string>>(_sticky)) TagRaised?.Invoke(kv.Key, kv.Value);
            if (_suspended) { Hidden?.Invoke(); return; }
            // The line that was on screen comes back first: its tags are shown to the UI and audio only, never run again.
            if (_lineRaw.Length > 0) LineShown?.Invoke(StoryLine.Parse(_lineRaw, _lineTags.ToArray()));
            if (_story.currentChoices.Count > 0 && !_story.canContinue) ShowChoices();
            else if (_lineRaw.Length == 0) Step();
        }

        // ───────────────────────── Triggers ─────────────────────────

        private int Played(string knot)
        {
            try { return _story.state.VisitCountAtPathString(knot); }
            catch { return 0; }
        }

        private void OnDawn(NightReport report)
        {
            if (report.newspaper != null) Enqueue(ActOneBeats.Pick(StoryTrigger.Newspaper, Camp.State.day, Played));
            if (!_runner.CustodyDay) Enqueue(ActOneBeats.Pick(StoryTrigger.Morning, Camp.State.day, Played));
        }

        private void OnNight() => Enqueue(ActOneBeats.Pick(StoryTrigger.Night, Camp.State.day, Played, Camp.State.shaken));

        private void OnCaptured(int days)
        {
            // A seizure cuts any sailing objective short.
            if (_suspended) { _queue.Clear(); EndScene(); }
            Enqueue(ActOneBeats.Pick(StoryTrigger.Capture, Camp.State.day, Played, captures: Camp.State.captures));
        }

        private void OnCustodyDawn() => Enqueue(new List<string> { "custody_day" });

        /// <summary>Purpose: talk to an influencer: their first scene, or the general conversation.</summary>
        public void TalkToInfluencer(int influencerId)
        {
            if (_story == null || IsPlaying) return;
            var inf = Camp.State.influencers[influencerId];
            string seat = Camp.State.constituencies[inf.constituency].name;
            _story.variablesState["current_influencer"] = seat;
            Enqueue(ActOneBeats.Pick(StoryTrigger.Talk, Camp.State.day, Played, talkConstituency: seat));
        }

        /// <summary>Purpose: the world tells the story something happened; resumes a matching <c>#wait:</c>.</summary>
        public void RaiseEvent(string name)
        {
            if (!_suspended || !string.Equals(name, _waitFor, StringComparison.OrdinalIgnoreCase)) return;
            _waitFor = "";
            _suspended = false;
            _runner.Hold(this);
            Step();
        }

        // ───────────────────────── Playback ─────────────────────────

        /// <summary>Purpose: play a knot now, or after the current scene.</summary>
        public void Play(string knot) => Enqueue(new List<string> { knot });

        private void Enqueue(List<string> knots)
        {
            if (_story == null) return;
            foreach (var k in knots) _queue.Enqueue(k);
            // The dialogue panel lives in the UI scene, which may load after Core: wait until something is listening.
            if (_knot.Length == 0 && LineShown != null) PlayNext();
        }

        private void PlayNext()
        {
            while (_queue.Count > 0)
            {
                string knot = _queue.Dequeue();
                try { _story.ChoosePathString(knot); }
                catch (Exception e) { Debug.LogWarning($"[Story] Knot '{knot}' is missing: {e.Message}"); continue; }
                _knot = knot;
                _runner.Hold(this);
                if (knot == "prologue") _runner.HourOverride = 22f;
                if (knot == "tea_duel") { _story.variablesState["pressure"] = 0; _story.variablesState["composure"] = 10; }
                SceneStarted?.Invoke(knot);
                Step();
                return;
            }
        }

        /// <summary>Purpose: the player moves on from the current line.</summary>
        public void Advance()
        {
            if (!IsPlaying || _choosing) return;
            if (_waitFor.Length > 0) { Suspend(); return; }
            Step();
        }

        /// <summary>Purpose: pick a choice (ignored if it costs more Voice than Wren has).</summary>
        public void Choose(int index)
        {
            if (!_choosing || index < 0 || index >= _story.currentChoices.Count) return;
            var c = StoryChoice.From(index, _story.currentChoices[index].text, _story.currentChoices[index].tags, Camp.State.voice);
            if (!c.enabled) return;
            _choosing = false;
            _teaTimer = 0f;
            _story.ChooseChoiceIndex(index);
            Step();
        }

        private void Step()
        {
            while (_story.canContinue)
            {
                string raw = _story.Continue();
                var tags = _story.currentTags;
                foreach (var t in tags) HandleTag(t);
                var line = StoryLine.Parse(raw, tags);
                if (line.text.Length == 0 && _waitFor.Length == 0) continue;
                if (line.text.Length == 0) { Suspend(); return; }
                _lineRaw = raw;
                _lineTags.Clear();
                _lineTags.AddRange(tags);
                LineShown?.Invoke(line);
                if (!_story.canContinue && _story.currentChoices.Count > 0) ShowChoices();
                return;
            }
            if (_story.currentChoices.Count > 0) { ShowChoices(); return; }
            EndScene();
        }

        private void ShowChoices()
        {
            _choosing = true;
            _teaTimer = 0f;
            var list = new List<StoryChoice>();
            for (int i = 0; i < _story.currentChoices.Count; i++)
                list.Add(StoryChoice.From(i, _story.currentChoices[i].text, _story.currentChoices[i].tags, Camp.State.voice));
            ChoicesShown?.Invoke(list);
        }

        private void Suspend()
        {
            _suspended = true;
            WriteSave();
            EndedFrame = Time.frameCount;
            _runner.Release(this);
            Hidden?.Invoke();
        }

        private void EndScene()
        {
            string ended = _knot;
            _knot = "";
            _lineRaw = "";
            _lineTags.Clear();
            _suspended = false;
            _choosing = false;
            _waitFor = "";
            if (_duel) { _duel = false; TagRaised?.Invoke("duel", "end"); }
            if (ended == "prologue") _runner.HourOverride = -1f;
            _sticky.Clear();
            WriteSave();
            _runner.Release(this);
            _runner.NotifyChanged();
            EndedFrame = Time.frameCount;
            Hidden?.Invoke();
            SceneEnded?.Invoke(ended);
            if (_queue.Count > 0) { PlayNext(); return; }
            // A custody day ends when its scene does (GDD §10.6); an escape frees Wren for the rest of the day.
            if (ended == "custody_day" && _runner.CustodyDay) _runner.BeginNight();
        }

        private void HandleTag(string tag)
        {
            var (key, value) = StoryTags.Split(tag);
            switch (key)
            {
                case "wait": _waitFor = value; return;
                case "objective": Camp.State.objective = value; _runner.NotifyChanged(); break;
                case "duel": _duel = value != "end"; _teaTimer = 0f; break;
            }
            if (Array.IndexOf(StickyKeys, key) >= 0) _sticky[key] = value;
            TagRaised?.Invoke(key, value);
        }

        private void Update()
        {
            if (_resumePending && LineShown != null) Resume();
            if (_knot.Length == 0 && _queue.Count > 0 && LineShown != null) PlayNext();
            if (!_duel || !_choosing || _story == null) return;
            // Relaxed timers (GDD §15): the tea does not cool while the player is choosing.
            if (session != null && session.Settings.relaxedTimers) return;
            _teaTimer += Time.deltaTime;
            if (_teaTimer < TeaStepSeconds) return;
            _teaTimer = 0f;
            // The tea cools: Pressure rises (GDD §10.7). The story checks the bars after each answer.
            _story.variablesState["pressure"] = Pressure + 1;
            TagRaised?.Invoke("duel", "tick");
        }

        private int GetInt(string variable)
        {
            if (_story == null) return 0;
            var v = _story.variablesState[variable];
            return v is int i ? i : v is float f ? (int)f : 0;
        }

        // ───────────────────────── External functions (Ink contract) ─────────────────────────

        private void BindExternals()
        {
            _story.BindExternalFunction("voice", () => (int)Camp.State.voice, true);
            _story.BindExternalFunction("spend_voice", (int n) => Changed(Camp.SpendVoice(n)));
            _story.BindExternalFunction("integrity", () => (int)Camp.State.integrity, true);
            _story.BindExternalFunction("change_integrity", (int n) => { Camp.ChangeIntegrity(n); _runner.NotifyChanged(); });
            _story.BindExternalFunction("evidence", (string kind) => Camp.State.resources.evidence[(int)ParseEvidence(kind)], true);
            _story.BindExternalFunction("gain_evidence", (string kind) => { Camp.GainEvidence(ParseEvidence(kind)); _runner.NotifyChanged(); });
            _story.BindExternalFunction("discover_issue", (string seat) => Changed(DiscoverIssue(seat)));
            _story.BindExternalFunction("win_influencer", (string seat) => Changed(WinInfluencer(seat)));
            _story.BindExternalFunction("support", (string seat) => { int c = Seat(seat); return c < 0 ? 0 : Mathf.RoundToInt(Camp.AverageSupport(c)); }, true);
            _story.BindExternalFunction("day", () => Camp.State.day, true);
            _story.BindExternalFunction("awareness", () => (int)Camp.State.awareness, true);
            _story.BindExternalFunction("add_crew", (string name) => { if (Enum.TryParse(name, true, out CrewMember m)) Camp.AddCrew(m); _runner.NotifyChanged(); });
            _story.BindExternalFunction("unlock_gadget", (string name) => { if (Enum.TryParse(name, true, out Gadget g)) Camp.UnlockGadget(g); _runner.NotifyChanged(); });
            _story.BindExternalFunction("gain_parts", (int n) => { Camp.State.resources.parts += n; _runner.NotifyChanged(); });
            _story.BindExternalFunction("gain_tea", () => { Camp.State.resources.teaWithHoney++; _runner.NotifyChanged(); });
            _story.BindExternalFunction("refit", (int stage) => { Camp.Refit(stage); _runner.NotifyChanged(); });
            _story.BindExternalFunction("latest_quote", () => Camp.LatestMutatedQuote()?.text ?? "", true);
            _story.BindExternalFunction("correct_quote", () => Changed(Camp.CorrectLatestQuote(Camp.ActDistrict)));
            _story.BindExternalFunction("custody_note", () => { Camp.CustodyNote(); _runner.NotifyChanged(); });
            _story.BindExternalFunction("custody_escape", () => { Camp.CustodyEscape(); _runner.NotifyChanged(); });
            _story.BindExternalFunction("custody_wait", () => { Camp.CustodyWait(); _runner.NotifyChanged(); });
            _story.BindExternalFunction("custody_days", () => Camp.State.custodyDaysLeft, true);
            _story.BindExternalFunction("recover", () => { Camp.Recover(); _runner.NotifyChanged(); });
        }

        private T Changed<T>(T value) { _runner.NotifyChanged(); return value; }

        private static EvidenceKind ParseEvidence(string kind) => Enum.TryParse(kind, true, out EvidenceKind k) ? k : EvidenceKind.Testimony;

        private int Seat(string name) => Camp.State.constituencies.FindIndex(c => string.Equals(c.name, name, StringComparison.OrdinalIgnoreCase));

        private string DiscoverIssue(string seat)
        {
            int con = Seat(seat);
            int district = con >= 0 ? Camp.State.constituencies[con].district : Camp.ActDistrict;
            var issue = Camp.State.localIssues.Find(li => !li.discovered && li.district == district && con >= 0 && Array.IndexOf(li.affectedConstituencies, con) >= 0)
                        ?? Camp.State.localIssues.Find(li => !li.discovered && li.district == district);
            if (issue == null) return "";
            Camp.DiscoverLocalIssue(issue.id);
            return issue.name;
        }

        private bool WinInfluencer(string seat)
        {
            int con = Seat(seat);
            var inf = Camp.State.influencers.Find(i => i.constituency == con);
            return inf != null && (inf.won || Camp.TryWinInfluencer(inf.id, out _));
        }
    }
}
