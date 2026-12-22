using UnityEngine;
using UnityEngine.Rendering;

namespace SignalState.Core
{
    /// <summary>Purpose: dawn / day / dusk / night lighting from the campaign hour (Art Bible §6): sun colour and angle, ambient, fog, sky bands, clouds, sea tones, night emissives and the night post-processing blend.</summary>
    /// <remarks>Usage: one per district (and the style test). Uses the runner's hour when a campaign runs, otherwise <see cref="previewHour"/> (set it in the Inspector to preview a time in Edit Mode).
    /// Notes: every colour here is authored in sRGB, like the Art Bible palette; shader globals are converted to linear before they are set (Shader.SetGlobalColor does not convert).</remarks>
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
        [Tooltip("Sky bands (Art Bible §5): top and middle; the horizon band uses the fog colour.")]
        [SerializeField] private Gradient skyTop;
        [SerializeField] private Gradient skyMid;
        [SerializeField] private Gradient seaColour;
        [Tooltip("Lit colour of the flat clouds; their shaded side is mixed with the middle sky band.")]
        [SerializeField] private Gradient cloudColour;
        [Tooltip("Colour of the sun disc (the moon disc at night).")]
        [SerializeField] private Gradient sunDiscColour;
        [Tooltip("Fog start and end (m) by day and at night. The sea and the ink lines fade out over this range.")]
        [SerializeField] private Vector2 dayFog = new Vector2(200f, 850f);
        [SerializeField] private Vector2 nightFog = new Vector2(50f, 320f);
        [Tooltip("Optional: a global Volume with the night look (vignette, cooler grade). Its weight follows the night amount.")]
        [SerializeField] private Volume nightVolume;

        private static readonly int NightId = Shader.PropertyToID("_SS_Night");
        private static readonly int SkyTopId = Shader.PropertyToID("_SS_SkyTop");
        private static readonly int SkyMidId = Shader.PropertyToID("_SS_SkyMid");
        private static readonly int SkyHorizonId = Shader.PropertyToID("_SS_SkyHorizon");
        private static readonly int CloudId = Shader.PropertyToID("_SS_Cloud");
        private static readonly int SunDiscId = Shader.PropertyToID("_SS_SunDisc");
        private static readonly int SeaDayId = Shader.PropertyToID("_SS_SeaDay");
        private static readonly int SeaDeepId = Shader.PropertyToID("_SS_SeaDeep");
        private static readonly int SeaNightId = Shader.PropertyToID("_SS_SeaNight");
        [SerializeField] private Camera targetCamera;

        public float PreviewHour { get => previewHour; set => previewHour = value; }

        /// <summary>The Volume whose weight follows the night amount (set by the scene builder).</summary>
        public Volume NightVolume { get => nightVolume; set => nightVolume = value; }

        private float _lastHour = -1f;

        private void Reset() => UseDefaultPalette();

        /// <summary>Purpose: fill the gradients with the Art Bible palette (also used by the scene builder).</summary>
        public void UseDefaultPalette()
        {
            // Art Bible §3/§6 palette, in sRGB: paper dawn, clear day, amber dusk, night navy.
            sunColour = Make(new Color(1f, 0.82f, 0.66f), new Color(1f, 0.96f, 0.86f), new Color(1f, 0.6f, 0.3f), new Color(0.5f, 0.62f, 0.95f));
            ambientColour = Make(new Color(0.7f, 0.68f, 0.76f), new Color(0.72f, 0.77f, 0.87f), new Color(0.6f, 0.5f, 0.64f), new Color(0.27f, 0.33f, 0.52f));
            fogColour = Make(new Color(0.95f, 0.87f, 0.77f), new Color(0.7f, 0.87f, 0.96f), new Color(0.98f, 0.68f, 0.44f), new Color(0.11f, 0.155f, 0.24f));
            skyTop = Make(new Color(0.42f, 0.6f, 0.82f), new Color(0.2f, 0.5f, 0.84f), new Color(0.25f, 0.27f, 0.52f), new Color(0.055f, 0.08f, 0.14f));
            skyMid = Make(new Color(0.97f, 0.78f, 0.66f), new Color(0.42f, 0.69f, 0.93f), new Color(0.92f, 0.47f, 0.36f), new Color(0.085f, 0.12f, 0.19f));
            seaColour = Make(new Color(0.36f, 0.56f, 0.7f), new Color(0.29f, 0.53f, 0.71f), new Color(0.36f, 0.34f, 0.54f), new Color(0.106f, 0.149f, 0.22f));
            cloudColour = Make(new Color(1f, 0.9f, 0.82f), new Color(0.97f, 0.95f, 0.88f), new Color(1f, 0.74f, 0.52f), new Color(0.15f, 0.19f, 0.29f));
            sunDiscColour = Make(new Color(1f, 0.92f, 0.75f), new Color(1f, 0.98f, 0.9f), new Color(1f, 0.72f, 0.36f), new Color(0.9f, 0.92f, 0.86f));
            sunIntensity = new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.35f, 0.74f), new Keyframe(0.8f, 0.72f), new Keyframe(1f, 0.5f));
            dayFog = new Vector2(200f, 850f);
            nightFog = new Vector2(50f, 320f);
        }

        private static Gradient Make(Color dawn, Color day, Color dusk, Color night)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(dawn, 0f), new GradientColorKey(day, 0.25f), new GradientColorKey(day, 0.68f), new GradientColorKey(dusk, 0.83f), new GradientColorKey(night, 1f) },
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
            if (cloudColour == null || cloudColour.colorKeys.Length < 3 || sunDiscColour == null || sunDiscColour.colorKeys.Length < 3) UseDefaultPalette(); // scenes saved before these fields existed
            float t = Mathf.InverseLerp(6f, 21.5f, hour);
            // 0 = day, 1 = full night (Art Bible §6: windows and lamps glow at dusk and night).
            float night = hour >= 18f ? Mathf.InverseLerp(18f, 21f, hour) : Mathf.InverseLerp(7f, 5.5f, hour);
            if (sun != null)
            {
                sun.color = sunColour.Evaluate(t);
                sun.intensity = sunIntensity.Evaluate(t);
                // After dark the same light is the moon: high enough to throw long, readable shadows.
                float elevation = hour >= 21f ? 38f : 10f + Mathf.Sin(t * Mathf.PI) * 50f;
                sun.transform.rotation = Quaternion.Euler(elevation, Mathf.Lerp(-60f, 240f, t), 0f);
            }
            Color ambient = ambientColour.Evaluate(t);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;
            var probe = new SphericalHarmonicsL2();
            probe.AddAmbientLight(ambient.linear); // the toon shader samples SH (linear); keep it in step with the flat ambient
            RenderSettings.ambientProbe = probe;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = fogColour.Evaluate(t);
            RenderSettings.fogStartDistance = Mathf.Lerp(dayFog.x, nightFog.x, night);
            RenderSettings.fogEndDistance = Mathf.Lerp(dayFog.y, nightFog.y, night);
            float fogOverride = session != null && session.Runner != null ? session.Runner.FogOverride : -1f;
            if (fogOverride > 0f)
            {
                // A fog bank (fog chase set piece): thick, close fog in the sky colour.
                RenderSettings.fogStartDistance = 4f;
                RenderSettings.fogEndDistance = fogOverride;
                RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, new Color(0.62f, 0.64f, 0.66f) * (hour >= 21f ? 0.3f : 1f), 0.7f); // night fog stays dark
            }
            if (targetCamera != null) { targetCamera.clearFlags = CameraClearFlags.SolidColor; targetCamera.backgroundColor = RenderSettings.fogColor; }
            if (nightVolume != null) nightVolume.weight = night;

            // Globals for the toon, sea and sky shaders (Art Bible §6): night glow, sky bands, clouds, sea tones.
            float bank = fogOverride > 0f ? 0.8f : 0f;
            Color horizon = RenderSettings.fogColor;
            Shader.SetGlobalFloat(NightId, night);
            Shader.SetGlobalColor(SkyHorizonId, horizon.linear);
            Shader.SetGlobalColor(SkyTopId, Color.Lerp(skyTop.Evaluate(t), horizon, bank).linear);
            Shader.SetGlobalColor(SkyMidId, Color.Lerp(skyMid.Evaluate(t), horizon, bank).linear);
            Shader.SetGlobalColor(CloudId, Color.Lerp(cloudColour.Evaluate(t), horizon, bank).linear);
            Shader.SetGlobalColor(SunDiscId, Color.Lerp(sunDiscColour.Evaluate(t), horizon, bank).linear);
            Color sea = seaColour.Evaluate(t);
            Shader.SetGlobalColor(SeaDayId, sea.linear);
            Shader.SetGlobalColor(SeaDeepId, Color.Lerp(sea, new Color(0.1f, 0.2f, 0.4f), 0.28f).linear);
            Shader.SetGlobalColor(SeaNightId, seaColour.Evaluate(1f).linear);
        }
    }
}
