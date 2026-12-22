using UnityEngine;

namespace SignalState.Boat
{
    /// <summary>Purpose: a boat's foam: the wake behind it and the spray at its bow (Art Bible §11: flat shapes that shrink away, no soft particles).</summary>
    /// <remarks>Usage: on a boat prefab, with its two child particle systems assigned (placed by the art tools: FishersReachArt.AddBoatFoam). Works for any boat: it reads only how fast its own transform moves.
    /// Notes: the wake emits by distance travelled, so it needs no speed; this script only widens it with speed and switches the spray on above <see cref="sprayFromSpeed"/>. Look only: no game rule reads it.</remarks>
    public class BoatFoam : MonoBehaviour
    {
        [SerializeField] private ParticleSystem wake;
        [SerializeField] private ParticleSystem spray;
        [Tooltip("Speed (m/s) from which the bow throws spray.")]
        [SerializeField] private float sprayFromSpeed = 5f;
        [Tooltip("Speed (m/s) at which the wake patches reach full size.")]
        [SerializeField] private float fullWakeSpeed = 9f;
        [Tooltip("Wake patch size (m) when barely moving and at full speed.")]
        [SerializeField] private Vector2 wakeSize = new Vector2(0.5f, 1.5f);

        private Vector3 _last;
        private float _speed;

        /// <summary>Purpose: set by the art tool when it adds the particle systems to a boat prefab.</summary>
        public void Configure(ParticleSystem wakeSystem, ParticleSystem spraySystem) { wake = wakeSystem; spray = spraySystem; }

        private void OnEnable() => _last = transform.position;

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;                                   // paused: keep the foam as it is
            var p = transform.position;
            float now = new Vector2(p.x - _last.x, p.z - _last.z).magnitude / dt;
            _last = p;
            if (now > 60f) { _speed = 0f; return; }                 // moved by a teleport (dawn at the safehouse, a loaded save), not by sailing
            _speed = Mathf.Lerp(_speed, now, 1f - Mathf.Exp(-6f * dt));
            if (wake != null)
            {
                var main = wake.main;
                float size = Mathf.Lerp(wakeSize.x, wakeSize.y, Mathf.Clamp01(_speed / fullWakeSpeed));
                main.startSize = new ParticleSystem.MinMaxCurve(size * 0.7f, size);
            }
            if (spray != null)
            {
                var emission = spray.emission;
                emission.enabled = _speed >= sprayFromSpeed;
            }
        }
    }
}
