using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SignalState.Core
{
    /// <summary>Purpose: the Boot scene's only job: load the authored scenes additively in order (Core → UI → district).</summary>
    /// <remarks>Notes: loads scenes, never creates world objects (AGENTS.md §6 rule 7). Scenes must be in Build Settings.</remarks>
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private string[] scenesInOrder = { "Core", "UI", "District_FishersReach" };
        [SerializeField] private string activeScene = "District_FishersReach";

        private IEnumerator Start()
        {
            foreach (string scene in scenesInOrder)
            {
                if (SceneManager.GetSceneByName(scene).isLoaded) continue;
                yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
            }
            var active = SceneManager.GetSceneByName(activeScene);
            if (active.IsValid()) SceneManager.SetActiveScene(active);
        }
    }
}
