using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: dawn / day / dusk / night lighting from the campaign hour (Art Bible §6): sun colour and angle, ambient, fog, and night emissives.</summary>
    /// <remarks>Usage: one per district (and the style test). Uses the runner's hour when a campaign runs, otherwise <see cref="previewHour"/> (set it in the Inspector to preview a time in Edit Mode).</remarks>
    [ExecuteAlways]
    public class TimeOfDayLighting : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private Light sun;
        [SerializeField, Range(5f, 24f)] private float previewHour = 12f;
        [SerializeField] private Gradient sunColour;
        [SerializeField] private Gradient ambientColour;
        [SerializeField] private Gradient fogColour;
        [SerializeField] private AnimationCurve sunIntensity = AnimationCurve.Linear(0f, 1f, 1f, 1f);
        [SerializeField] private Camera targetCamera;

        public float PreviewHour { get => previewHour; set => previewHour = value; }

        private float _lastHour = -1f;

        private void Reset() => UseDefaultPalette();

        /// <summary>Purpose: fill the gradients with the Art Bible palette (also used by the scene builder).</summary>
        public void UseDefaultPalette()
        {
            // Art Bible §3/§6 palette: paper dawn, clear day, amber dusk, night navy.
            sunColour = Make(new Color(0.95f, 0.85f, 0.75f), new Color(1f, 0.97f, 0.9f), new Color(1f, 0.62f, 0.3f), new Color(0.35f, 0.42f, 0.65f));
            ambientColour = Make(new Color(0.55f, 0.55f, 0.58f), new Color(0.62f, 0.64f, 0.66f), new Color(0.45f, 0.36f, 0.35f), new Color(0.07f, 0.09f, 0.16f));
            fogColour = Make(new Color(0.85f, 0.83f, 0.78f), new Color(0.78f, 0.82f, 0.85f), new Color(0.75f, 0.5f, 0.35f), new Color(0.05f, 0.07f, 0.13f));
            sunIntensity = new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.35f, 1.2f), new Keyframe(0.75f, 0.8f), new Keyframe(1f, 0.15f));
        }

        private static Gradient Make(Color dawn, Color day, Color dusk, Color night)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(dawn, 0f), new GradientColorKey(day, 0.3f), new GradientColorKey(day, 0.65f), new GradientColorKey(dusk, 0.8f), new GradientColorKey(night, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }

        private void Update()
        {
            float hour = session != null && session.Runner != null ? session.Runner.DisplayHour : previewHour;
            if (!Application.isPlaying && Mathf.Approximately(hour, _lastHour)) return; // don't dirty the scene every Edit Mode frame
            _lastHour = hour;
            Apply(hour);
        }

        /// <summary>Purpose: light the scene for an hour of the day (06:00 = 0, 21:00+ = night).</summary>
        public void Apply(float hour)
        {
            float t = Mathf.InverseLerp(6f, 21.5f, hour);
            if (sun != null)
            {
                sun.color = sunColour.Evaluate(t);
                sun.intensity = sunIntensity.Evaluate(t);
                float elevation = hour >= 21f ? 35f : 12f + Mathf.Sin(t * Mathf.PI) * 48f;
                sun.transform.rotation = Quaternion.Euler(elevation, Mathf.Lerp(-60f, 240f, t), 0f);
            }
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambientColour.Evaluate(t);
            var probe = new UnityEngine.Rendering.SphericalHarmonicsL2();
            probe.AddAmbientLight(ambientColour.Evaluate(t)); // the toon shader samples SH; keep it in step with the flat ambient
            RenderSettings.ambientProbe = probe;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = fogColour.Evaluate(t);
            RenderSettings.fogStartDistance = hour >= 21f ? 40f : 180f;
            RenderSettings.fogEndDistance = hour >= 21f ? 220f : 650f;
            float fogOverride = session != null && session.Runner != null ? session.Runner.FogOverride : -1f;
            if (fogOverride > 0f)
            {
                // A fog bank (fog chase set piece): thick, close fog in the sky colour.
                RenderSettings.fogStartDistance = 4f;
                RenderSettings.fogEndDistance = fogOverride;
                RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, new Color(0.62f, 0.64f, 0.66f) * (hour >= 21f ? 0.3f : 1f), 0.7f); // night fog stays dark
            }
            if (targetCamera != null) { targetCamera.clearFlags = CameraClearFlags.SolidColor; targetCamera.backgroundColor = fogColour.Evaluate(t); }
        }
    }
}
