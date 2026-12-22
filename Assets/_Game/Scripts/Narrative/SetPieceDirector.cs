using SignalState.Boat;
using SignalState.Broadcast;
using SignalState.Core;
using SignalState.Regime;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Narrative
{
    /// <summary>Purpose: the district side of story set pieces: sailing objectives (<see cref="StoryGoal"/>), the Prologue's night start at the cave, the fog chase with Varro's cutter, and the first-broadcast event.</summary>
    /// <remarks>Usage: one per district scene, placed by the scene builder. Listens to the <see cref="StoryDirector"/> (found through <see cref="GameSession.Story"/>).
    /// Notes: Varro's cutter is a disabled scene object that is switched on for the chase; it hunts the boat until it is lost in the fog at the cave.</remarks>
    public class SetPieceDirector : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private StoryGoal[] goals = new StoryGoal[0];
        [Tooltip("Where the Lantern starts the Prologue (the cave mouth under the lighthouse).")]
        [SerializeField] private Transform prologueStart;
        [SerializeField] private PatrolAI varroCutter;

        public void Configure(GameSession s, StoryGoal[] storyGoals, Transform start, PatrolAI varro) { session = s; goals = storyGoals; prologueStart = start; varroCutter = varro; }
        [SerializeField] private Transform varroStart;
        [Tooltip("Fog end distance during the fog chase (metres).")]
        [SerializeField] private float fogEnd = 45f;
        [SerializeField] private float huntInterval = 2f;
        [SerializeField] private float nightHour = 22f;
        [Tooltip("How far astern of the Lantern Varro appears when no start point is set.")]
        [SerializeField] private float varroAstern = 70f;

        private StoryDirector _story;
        private BroadcastStation _station;
        private LanternBoatController _boat;
        private string _activeEvent = "";
        private float _nextHunt;

        private void Update()
        {
            if (_story == null && !Bind()) return;
            string waiting = _story.WaitingFor;
            if (waiting != _activeEvent)
            {
                _activeEvent = waiting;
                foreach (var g in goals) if (g != null) g.SetActive(g.EventName == waiting);
            }
            if (_boat == null) return;
            if (waiting.Length > 0)
                foreach (var g in goals)
                    if (g != null && g.EventName == waiting && g.Reached(_boat.transform.position, _boat.Speed)) { _story.RaiseEvent(waiting); break; }
            if (varroCutter != null && varroCutter.gameObject.activeSelf && Time.time >= _nextHunt)
            {
                _nextHunt = Time.time + huntInterval;
                varroCutter.Investigate(_boat.transform.position, 3f);
            }
        }

        private bool Bind()
        {
            _story = session != null ? session.Story as StoryDirector : null;
            if (_story == null || session.PlayerBoat == null) { _story = null; return false; }
            _boat = session.PlayerBoat.GetComponent<LanternBoatController>();
            _station = session.PlayerBoat.GetComponent<BroadcastStation>();
            _story.TagRaised += OnTag;
            _story.SceneStarted += OnSceneStarted;
            if (_station != null) _station.AirEnded += OnAired;
            foreach (var g in goals) if (g != null) g.SetActive(false);
            if (varroCutter != null) varroCutter.gameObject.SetActive(false);
            // A scene that was already open when this district loaded (a loaded save): take up its fog and chase where they stood.
            if (_story.Waiting)
                foreach (var kv in new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, string>>(_story.StickyTags)) OnTag(kv.Key, kv.Value);
            else if (_story.CurrentKnot == "prologue") OnSceneStarted("prologue");
            return true;
        }

        private void OnDestroy()
        {
            if (_story != null) { _story.TagRaised -= OnTag; _story.SceneStarted -= OnSceneStarted; }
            if (_station != null) _station.AirEnded -= OnAired;
            if (session != null && session.Runner != null) session.Runner.FogOverride = -1f;
        }

        private void OnSceneStarted(string knot)
        {
            if (knot != "prologue" || prologueStart == null || _boat == null) return;
            var rb = _boat.GetComponent<Rigidbody>();
            rb.position = prologueStart.position;
            rb.rotation = prologueStart.rotation;
            rb.linearVelocity = Vector3.zero;
            _boat.transform.SetPositionAndRotation(prologueStart.position, prologueStart.rotation);
        }

        private void OnAired(BroadcastResult result, System.Collections.Generic.List<HouseDelta> deltas)
        {
            if (result.success) _story.RaiseEvent("first_broadcast");
        }

        private void OnTag(string key, string value)
        {
            var runner = session.Runner;
            switch (key)
            {
                case "fog":
                    bool on = value != "off";
                    runner.FogOverride = on ? fogEnd : -1f;
                    runner.HourOverride = on ? nightHour : -1f; // the fog chase happens after dark
                    if (!on && varroCutter != null) varroCutter.gameObject.SetActive(false);
                    break;
                case "sail":
                    if (value == "fog_escape" && varroCutter != null)
                    {
                        // Varro comes out of the dark astern of the Lantern (or from an authored start point).
                        Vector3 start = varroStart != null ? varroStart.position : _boat.transform.position - _boat.transform.forward * varroAstern;
                        if (UnityEngine.AI.NavMesh.SamplePosition(start, out var hit, 60f, UnityEngine.AI.NavMesh.AllAreas)) start = hit.position;
                        varroCutter.transform.SetPositionAndRotation(start, Quaternion.LookRotation(_boat.transform.position - start, Vector3.up));
                        varroCutter.gameObject.SetActive(true);
                        var agent = varroCutter.GetComponent<UnityEngine.AI.NavMeshAgent>();
                        if (agent != null) agent.Warp(start);
                    }
                    break;
            }
        }
    }
}
