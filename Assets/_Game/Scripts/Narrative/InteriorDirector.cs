using System.Collections.Generic;
using SignalState.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SignalState.Narrative
{
    /// <summary>Purpose: shows interiors behind the story and the War Room: the lighthouse at night, the cell in custody, the interrogation room, the 2008 archive, and the town landmarks (meeting hall, windmill, net loft).</summary>
    /// <remarks>Usage: one in the Core scene. Interior scenes are authored in the Editor (Assets/_Game/Scenes/Int_*.unity) and loaded additively the first time they are needed; switching is done with Cinemachine camera priorities.
    /// Notes: reacts to <c>#scene:</c> story tags, the end of a daytime scene (back to the boat), nightfall (lighthouse War Room) and dawn (back to the boat).</remarks>
    public class InteriorDirector : MonoBehaviour
    {
        [System.Serializable]
        public struct Mapping { public string id; public string scene; }

        [SerializeField] private GameSession session;
        [SerializeField] private StoryDirector story;
        [SerializeField] private Mapping[] interiors =
        {
            new Mapping { id = "lighthouse", scene = "Int_Lighthouse" },
            new Mapping { id = "interrogation", scene = "Int_InterrogationRoom" },
            new Mapping { id = "cell", scene = "Int_InterrogationRoom" },
            new Mapping { id = "archive", scene = "Int_Archive" },
            new Mapping { id = "hall", scene = "Int_Landmarks" },
            new Mapping { id = "mill", scene = "Int_Landmarks" },
            new Mapping { id = "loft", scene = "Int_Landmarks" },
        };

        private readonly Dictionary<string, InteriorSet> _loaded = new Dictionary<string, InteriorSet>();
        private readonly HashSet<string> _loading = new HashSet<string>();
        private static readonly int IndoorId = Shader.PropertyToID("_SS_Indoor");
        private string _wanted = "";

        /// <summary>The interior spot on screen, or "" for the world.</summary>
        public string Current => _wanted;

        private void OnEnable()
        {
            story.TagRaised += OnTag;
            story.SceneEnded += OnSceneEnded;
            session.WhenReady(r => { r.NightStarted += OnNight; r.Dawned += OnDawn; r.CustodyDawn += OnCustody; });
        }

        private void OnDisable()
        {
            Shader.SetGlobalFloat(IndoorId, 0f);
            story.TagRaised -= OnTag;
            story.SceneEnded -= OnSceneEnded;
            if (session.Runner == null) return;
            session.Runner.NightStarted -= OnNight;
            session.Runner.Dawned -= OnDawn;
            session.Runner.CustodyDawn -= OnCustody;
        }

        private void OnTag(string key, string value)
        {
            if (key == "scene") Show(value == "none" ? "" : value);
            else if (key == "sail" || key == "wait") Show(""); // sailing objectives need the world view
        }
        /// <summary>A daytime scene that went indoors hands the view back to the boat when it ends; at night and in custody the room stays.</summary>
        private void OnSceneEnded(string knot)
        {
            var runner = session.Runner;
            if (runner != null && !runner.IsNight && !runner.CustodyDay && _wanted.Length > 0) Show("");
        }

        private void OnNight() => Show(session.Runner.Campaign.InCustody ? "cell" : "lighthouse");
        private void OnDawn(Simulation.NightReport _) => Show("");
        private void OnCustody() => Show("cell");

        /// <summary>Purpose: show an interior spot ("" = back to the boat). Loads its scene first if needed.</summary>
        public void Show(string id)
        {
            _wanted = id;
            Shader.SetGlobalFloat(IndoorId, id.Length != 0 && SceneFor(id) != null ? 1f : 0f); // the toon shader lights rooms by their own lamps only
            foreach (var set in _loaded.Values) set.Show("");
            if (id.Length == 0) return;
            string scene = SceneFor(id);
            if (scene == null) { Debug.LogWarning($"[Interior] No interior for '{id}'."); return; }
            if (_loaded.TryGetValue(scene, out var loaded)) { loaded.Show(id); return; }
            if (_loading.Contains(scene)) return;
            _loading.Add(scene);
            var op = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
            if (op == null) { _loading.Remove(scene); Debug.LogWarning($"[Interior] Scene '{scene}' is not in Build Settings."); return; }
            op.completed += _ =>
            {
                _loading.Remove(scene);
                var s = SceneManager.GetSceneByName(scene);
                foreach (var root in s.GetRootGameObjects())
                {
                    var set = root.GetComponentInChildren<InteriorSet>(true);
                    if (set == null) continue;
                    _loaded[scene] = set;
                    set.Show(SceneFor(_wanted) == scene ? _wanted : "");
                    break;
                }
            };
        }

        private string SceneFor(string id)
        {
            foreach (var m in interiors) if (m.id == id) return m.scene;
            return null;
        }
    }
}
