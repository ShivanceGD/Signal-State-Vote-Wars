using SignalState.Core;
using UnityEngine;

namespace SignalState.Narrative
{
    /// <summary>Purpose: a place the story sends the boat to (the bay in the Prologue, the cave in the fog chase, the reeds fuel dump). Reaching it raises a story event.</summary>
    /// <remarks>Usage: placed in the district scene by the scene builder. <see cref="SetPieceDirector"/> shows its marker while the story waits for <see cref="EventName"/>.</remarks>
    public class StoryGoal : MonoBehaviour
    {
        [Tooltip("The story event raised on arrival (matches a #wait: tag).")]
        [SerializeField] private string eventName = "arrived_bay";
        [SerializeField] private float radius = 14f;
        [Tooltip("Only counts if the boat has (nearly) stopped, i.e. docked.")]
        [SerializeField] private bool mustStop;
        [Tooltip("Shown while the goal is active (beacon, buoy light).")]
        [SerializeField] private GameObject marker;

        public string EventName => eventName;

        public void Configure(string evt, float r, bool stop, GameObject markerObject) { eventName = evt; radius = r; mustStop = stop; marker = markerObject; }

        public void SetActive(bool active) { if (marker != null) marker.SetActive(active); }

        /// <summary>True when the boat is inside the goal (and stopped if required).</summary>
        public bool Reached(Vector3 boat, float speed)
        {
            Vector3 d = boat - transform.position; d.y = 0f;
            return d.magnitude <= radius && (!mustStop || Mathf.Abs(speed) < 0.8f);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.7f, 0.3f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
