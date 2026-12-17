using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SignalState.Core
{
    /// <summary>Purpose: the Boot scene's job: wait for the title screen, then load the authored scenes additively in order (Core → UI → district).</summary>
    /// <remarks>Usage: the title menu calls <see cref="Begin"/>. With <c>waitForTitle</c> off it starts at once (tests, quick play).
    /// Notes: loads scenes, never creates world objects (AGENTS.md §6 rule 7). Scenes must be in Build Settings.</remarks>
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private string[] scenesInOrder = { "Core", "UI", "District_FishersReach" };
        [SerializeField] private string activeScene = "District_FishersReach";
        [SerializeField] private GameSession session;
        [SerializeField] private bool waitForTitle = true;

        private bool _begun;

        /// <summary>Raised when the game scenes have loaded (the title hides).</summary>
        public event System.Action Loaded;

        /// <summary>Purpose: start loading the game: a new tape (campaign) or the autosaved one.</summary>
        public void Begin(bool continueTape)
        {
            if (session != null) session.ContinueRequested = continueTape;
            _begun = true;
        }

        private IEnumerator Start()
        {
            if (waitForTitle) yield return new WaitUntil(() => _begun);
            foreach (string scene in scenesInOrder)
            {
                if (SceneManager.GetSceneByName(scene).isLoaded) continue;
                yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
            }
            var active = SceneManager.GetSceneByName(activeScene);
            if (active.IsValid()) SceneManager.SetActiveScene(active);
            Loaded?.Invoke();
        }
    }
}
