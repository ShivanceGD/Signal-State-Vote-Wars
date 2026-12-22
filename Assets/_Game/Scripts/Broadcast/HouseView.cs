using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Broadcast
{
    /// <summary>Purpose: shows one household's opinion on its house: Returning Colour, the porch lantern and shutters (GDD §5.4, Art Bible §4).</summary>
    /// <remarks>Usage: placed by HouseholdAuthoring with its household id; refreshes when the campaign changes. <see cref="DrainColour"/> is called by searchlights.
    /// Notes: uses a MaterialPropertyBlock, never instanced materials. If the material has <c>_Saturation</c> (toon shader) that is driven; otherwise <c>_BaseColor</c> is blended toward grey.</remarks>
    [ExecuteAlways]
    public class HouseView : MonoBehaviour
    {
        private static readonly int SaturationId = Shader.PropertyToID("_Saturation");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private GameSession session;
        [SerializeField] private int householdId;
        [SerializeField] private Renderer body;
        [SerializeField] private Renderer lantern;
        [SerializeField] private GameObject shutters;
        [SerializeField] private Color houseColour = new Color(0.85f, 0.45f, 0.3f);
        [SerializeField] private Color lanternColour = new Color(1f, 0.72f, 0.3f);
        [Tooltip("Saturation units per second for the colour-flow animation (Art Bible §4.1).")]
        [SerializeField] private float flowSpeed = 0.5f;
        [Tooltip("Colour shown in Edit Mode and before a campaign runs (the authoring tool stores the Day 1 value). −1 = grey.")]
        [SerializeField, Range(-1f, 1f)] private float previewSaturation = -1f;
        [SerializeField] private bool previewLantern;
        [Tooltip("Parts that appear as colour returns (Art Bible §4.2), lowest stage first: laundry line; flowers and chalk; bunting and open shutters.")]
        [SerializeField] private GameObject[] colourDetails = System.Array.Empty<GameObject>();
        [Tooltip("The saturation from which each part of Colour Details shows (Art Bible §4.2).")]
        [SerializeField] private float[] colourDetailFrom = { 0.25f, 0.5f, 0.75f };

        private MaterialPropertyBlock _mpb;
        private float _highlight;
        private float _saturation = 0.15f;
        private float _target = 0.15f;
        private float _drainUntil;
        private CampaignRunner _runner;

        public int HouseholdId => householdId;

        /// <summary>Purpose: set by the authoring tool when the house is placed.</summary>
        public void Configure(GameSession gameSession, int id, Renderer bodyRenderer, Renderer lanternRenderer, GameObject shutterObject, Color colour)
        {
            session = gameSession; householdId = id; body = bodyRenderer; lantern = lanternRenderer; shutters = shutterObject; houseColour = colour;
        }

        /// <summary>Purpose: store the Edit Mode look (authoring tool: Day 1 Support and Fear).</summary>
        public void SetPreview(float saturation, bool lanternLit, bool shuttersClosed)
        {
            previewSaturation = saturation; previewLantern = lanternLit;
            if (shutters != null) shutters.SetActive(shuttersClosed);
            _saturation = _target = Mathf.Max(0.15f, saturation);
            Apply();
        }

        /// <summary>Purpose: the Art Bible §4.1 rule from Support and Fear to saturation.</summary>
        public static float SaturationFor(float support, float fear)
        {
            float t = Mathf.InverseLerp(-20f, 30f, support);
            float sat = Mathf.Lerp(0.15f, 1f, t);
            return fear > 60f ? Mathf.Min(sat, 0.5f) : sat;
        }

        private static readonly Color HighlightColour = new Color(1f, 0.72f, 0.3f);

        /// <summary>Purpose: glow while the house is inside the broadcast range (radio desk open or on air).</summary>
        /// <param name="clarity">0 = off; otherwise the signal clarity at the house (brighter = clearer signal).</param>
        public void SetHighlight(float clarity)
        {
            float v = clarity <= 0f ? 0f : 0.35f + 0.65f * Mathf.Clamp01(clarity);
            if (Mathf.Approximately(v, _highlight)) return;
            _highlight = v;
            Apply();
        }

        /// <summary>Purpose: drive the colour without a campaign (style test, previews). The campaign overrides it on its next refresh.</summary>
        public void SetTargetSaturation(float saturation) => _target = Mathf.Clamp01(saturation);

        /// <summary>Purpose: set the shown colour immediately (Edit Mode previews and screenshots).</summary>
        public void SetSaturationNow(float saturation)
        {
            _target = _saturation = Mathf.Clamp01(saturation);
            Apply();
        }

        /// <summary>Purpose: a searchlight passes: colour drops by half for 1.5 s (Art Bible §4.3).</summary>
        public void DrainColour(float seconds = 1.5f) => _drainUntil = Time.time + seconds;

        private void OnEnable()
        {
            _mpb ??= new MaterialPropertyBlock();
            if (previewSaturation >= 0f) _saturation = _target = previewSaturation;
            if (!Application.isPlaying || session == null) { Apply(); return; }
            session.WhenReady(Bind);
            session.LensChanged += OnLens; session.SettingsChanged += OnSettings;
        }

        private void OnDisable()
        {
            if (session != null) { session.RunnerReady -= Bind; session.LensChanged -= OnLens; session.SettingsChanged -= OnSettings; }
            if (_runner != null) _runner.Changed -= Refresh;
        }

        private void Bind(CampaignRunner runner)
        {
            if (_runner != null) _runner.Changed -= Refresh;
            _runner = runner;
            _runner.Changed += Refresh;
            Refresh();
            _saturation = _target;
            Apply();
        }

        private void OnLens(LensMode _) => Apply();
        private void OnSettings(GameSettings _) => Apply();

        private void Refresh()
        {
            var h = Household;
            if (h == null) return;
            _target = SaturationFor(h.support, h.fear);
            if (shutters != null) shutters.SetActive(h.fear > 60f);
            Apply();
        }

        private Household Household
        {
            get
            {
                if (_runner == null) return null;
                var list = _runner.Campaign.State.households;
                return householdId >= 0 && householdId < list.Count ? list[householdId] : null;
            }
        }

        private void Update()
        {
            if (!Application.isPlaying) return;
            float target = Time.time < _drainUntil ? _target * 0.5f : _target;
            if (Mathf.Abs(_saturation - target) < 0.005f) return;
            _saturation = Mathf.MoveTowards(_saturation, target, flowSpeed * Time.deltaTime * (Time.time < _drainUntil ? 4f : 1f));
            Apply();
        }

        private void Apply()
        {
            if (body == null) return;
            _mpb ??= new MaterialPropertyBlock();
            var h = Household;
            var lens = session != null ? session.Lens : LensMode.Off;
            body.GetPropertyBlock(_mpb);
            if (lens != LensMode.Off && h != null)
            {
                _mpb.SetColor(BaseColorId, LensColour(lens, h, session.Settings.colourBlind));
                _mpb.SetFloat(SaturationId, 1f);
            }
            else if (body.sharedMaterial != null && body.sharedMaterial.HasProperty(SaturationId))
            {
                _mpb.SetColor(BaseColorId, houseColour);
                _mpb.SetFloat(SaturationId, _saturation);
            }
            else
            {
                float grey = houseColour.grayscale;
                _mpb.SetColor(BaseColorId, Color.Lerp(new Color(grey, grey, grey), houseColour, _saturation));
            }
            _mpb.SetColor(EmissionId, HighlightColour * (0.9f * _highlight));
            body.SetPropertyBlock(_mpb);

            for (int i = 0; i < colourDetails.Length; i++)
            {
                var detail = colourDetails[i];
                if (detail == null) continue;
                bool show = _saturation >= (i < colourDetailFrom.Length ? colourDetailFrom[i] : 1f);
                if (detail.activeSelf != show) detail.SetActive(show);
            }

            if (lantern != null)
            {
                float support = h != null ? h.support : (previewLantern ? 60f : 0f);
                bool lit = support > 30f;
                lantern.enabled = lit;
                if (lit)
                {
                    lantern.GetPropertyBlock(_mpb);
                    _mpb.SetColor(EmissionId, lanternColour * Mathf.Lerp(1.1f, 1.6f, Mathf.InverseLerp(30f, 100f, support)));
                    _mpb.SetColor(BaseColorId, lanternColour);
                    lantern.SetPropertyBlock(_mpb);
                }
            }
        }

        private static Color LensColour(LensMode lens, Household h, ColourBlindMode mode)
        {
            var (pos, neg) = LensPalette.Pair(mode);
            switch (lens)
            {
                case LensMode.Support:
                    return h.support >= 0 ? Color.Lerp(Color.white, pos, h.support / 100f) : Color.Lerp(Color.white, neg, -h.support / 100f);
                case LensMode.Fear:
                    return Color.Lerp(Color.white, new Color(0.15f, 0.1f, 0.35f), h.fear / 100f);
                case LensMode.Registration:
                    return h.registered ? pos : neg;
                default:
                    return Color.white;
            }
        }
    }
}
