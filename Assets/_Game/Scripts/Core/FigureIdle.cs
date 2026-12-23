using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: gives a still figure a little life until characters are rigged: a slow breathing sway, and a turn to face the Lantern when it comes close.</summary>
    /// <remarks>Usage: on a figure prefab root (the named cast, islanders). Needs nothing else in the scene; without a session it only sways.
    /// Notes: it moves the whole figure, not limbs: the figures are single meshes with no skeleton. With Reduced motion on it stands still (GDD §15).</remarks>
    public class FigureIdle : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [Tooltip("Degrees of side-to-side lean and the seconds one sway takes.")]
        [SerializeField] private float swayDegrees = 1.6f;
        [SerializeField] private float swaySeconds = 4.5f;
        [Tooltip("The figure turns to the Lantern inside this distance (m); 0 = never.")]
        [SerializeField] private float noticeDistance = 28f;
        [SerializeField] private float turnDegreesPerSecond = 70f;

        private Quaternion _home;
        private float _yaw, _phase;

        public void Configure(GameSession s) => session = s;

        private void Awake()
        {
            _home = transform.rotation;
            // Each figure starts at its own point of the sway, so a group never moves in step.
            _phase = Mathf.Abs(transform.position.x * 0.37f + transform.position.z * 0.61f) % 1f;
        }

        private void Update()
        {
            if (session != null && session.Settings.reducedMotion)
            {
                if (transform.rotation != _home) transform.rotation = _home;
                return;
            }
            float want = 0f;
            var boat = session != null ? session.PlayerBoat : null;
            if (boat != null && noticeDistance > 0f)
            {
                Vector3 to = boat.transform.position - transform.position;
                to.y = 0f;
                if (to.sqrMagnitude < noticeDistance * noticeDistance && to.sqrMagnitude > 0.01f)
                    want = Mathf.DeltaAngle(_home.eulerAngles.y, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
            }
            _yaw = Mathf.MoveTowards(_yaw, want, turnDegreesPerSecond * Time.deltaTime);
            _phase += Time.deltaTime / Mathf.Max(swaySeconds, 0.1f);
            float lean = Mathf.Sin(_phase * Mathf.PI * 2f) * swayDegrees;
            transform.rotation = _home * Quaternion.Euler(0f, _yaw, 0f) * Quaternion.Euler(lean * 0.35f, 0f, lean);
        }
    }
}
