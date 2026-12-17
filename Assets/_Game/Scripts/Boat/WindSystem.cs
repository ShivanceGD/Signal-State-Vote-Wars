using UnityEngine;

namespace SignalState.Boat
{
    /// <summary>Purpose: the district's wind: direction and strength drifting slowly over time (GDD §7.1 sail, §7.2 weather).</summary>
    /// <remarks>Usage: one per district scene; the boat's sail and the mast pennant read it. Deterministic from <see cref="seed"/>.</remarks>
    public class WindSystem : MonoBehaviour
    {
        [SerializeField] private float baseDirectionDegrees = 45f;
        [SerializeField] private float directionWander = 40f;
        [SerializeField, Range(0f, 1f)] private float baseStrength = 0.6f;
        [SerializeField] private float changeSpeed = 0.02f;
        [SerializeField] private int seed = 7;
        [SerializeField] private Transform pennant;

        /// <summary>World direction the wind blows toward (flat).</summary>
        public Vector3 Direction { get; private set; } = Vector3.forward;
        public float Strength { get; private set; }

        private void Update()
        {
            float t = Time.time * changeSpeed;
            float angle = baseDirectionDegrees + (Mathf.PerlinNoise(seed, t) - 0.5f) * 2f * directionWander;
            Direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            Strength = Mathf.Clamp01(baseStrength + (Mathf.PerlinNoise(t, seed) - 0.5f) * 0.5f);
            if (pennant != null) pennant.rotation = Quaternion.LookRotation(Direction);
        }

        /// <summary>Purpose: how well a boat heading this way can sail (0 in the no-go zone into the wind).</summary>
        /// <param name="noGoDegrees">60, or 45 with the Racing Rig (GDD §7.1).</param>
        public float SailFactor(Vector3 heading, float noGoDegrees)
        {
            float offWind = Vector3.Angle(heading, -Direction);
            if (offWind < noGoDegrees) return 0f;
            float reach = Mathf.InverseLerp(noGoDegrees, 110f, offWind);
            return offWind > 150f ? 0.8f * Strength : Mathf.Clamp01(reach) * Strength;
        }
    }
}
