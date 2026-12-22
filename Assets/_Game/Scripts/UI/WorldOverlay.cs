using System.Collections.Generic;
using SignalState.Broadcast;
using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: draws world-anchored UI: seat names with their current lean over each island, and floating +/− Support numbers over houses when a broadcast lands.</summary>
    /// <remarks>Usage: on the UI scene's UIDocument object. Labels come from <see cref="GameSession.Labels"/>; numbers from <see cref="BroadcastStation.AirEnded"/>.
    /// Notes: label and number elements are pooled pop-ups created once (AGENTS.md §6 rule 10); positions are updated every frame from the main camera.</remarks>
    public class WorldOverlay : MonoBehaviour
    {
        private const int MaxFloaters = 40;

        [SerializeField] private UIDocument document;
        [SerializeField] private GameSession session;
        [SerializeField] private float floaterSeconds = 2.2f;
        [SerializeField] private float floaterRise = 6f;
        [Tooltip("Smallest Support change that gets a floating number.")]
        [SerializeField] private float minShownDelta = 0.5f;

        private struct Floater { public Label label; public Vector3 world; public float age; public bool live; }

        private VisualElement _layer;
        private readonly Dictionary<WorldLabel, Label> _labels = new Dictionary<WorldLabel, Label>();
        private readonly Floater[] _floaters = new Floater[MaxFloaters];
        private BroadcastStation _station;
        private Camera _camera;
        private float _nextText;

        private void OnEnable()
        {
            _layer = document.rootVisualElement.Q("world-layer");
            for (int i = 0; i < MaxFloaters; i++)
            {
                var l = new Label { pickingMode = PickingMode.Ignore };
                l.AddToClassList("floater");
                l.style.display = DisplayStyle.None;
                _layer.Add(l);
                _floaters[i].label = l;
            }
            session.LabelsChanged += SyncLabels;
            SyncLabels();
        }

        private void OnDisable()
        {
            session.LabelsChanged -= SyncLabels;
            if (_station != null) _station.AirEnded -= OnAirEnded;
        }

        private void SyncLabels()
        {
            var live = new HashSet<WorldLabel>(session.Labels);
            var gone = new List<WorldLabel>();
            foreach (var kv in _labels) if (!live.Contains(kv.Key)) gone.Add(kv.Key);
            foreach (var g in gone) { _labels[g].RemoveFromHierarchy(); _labels.Remove(g); }
            foreach (var w in session.Labels)
            {
                if (_labels.ContainsKey(w)) continue;
                var l = new Label(w.Text) { pickingMode = PickingMode.Ignore };
                l.AddToClassList("seat-label");
                if (w.LabelKind == WorldLabel.Kind.Influencer) l.AddToClassList("seat-sub");
                _layer.Insert(0, l);
                _labels[w] = l;
            }
        }

        private void OnAirEnded(BroadcastResult result, List<HouseDelta> deltas)
        {
            if (!result.success) return;
            deltas.Sort((a, b) => Mathf.Abs(b.delta).CompareTo(Mathf.Abs(a.delta)));
            int slot = 0;
            foreach (var d in deltas)
            {
                if (slot >= MaxFloaters || Mathf.Abs(d.delta) < minShownDelta || d.house == null) continue;
                ref var f = ref _floaters[slot++];
                f.world = d.house.transform.position + Vector3.up * 5f;
                f.age = 0f;
                f.live = true;
                f.label.text = Mathf.Abs(d.delta) < 3f ? d.delta.ToString("+0.0;-0.0") : d.delta.ToString("+0;-0");
                f.label.EnableInClassList("floater-up", d.delta > 0f);
                f.label.EnableInClassList("floater-down", d.delta < 0f);
            }
            for (int i = slot; i < MaxFloaters; i++) { _floaters[i].live = false; _floaters[i].label.style.display = DisplayStyle.None; }
        }

        private bool Place(VisualElement element, Vector3 world, float maxDistance)
        {
            Vector3 sp = _camera.WorldToScreenPoint(world);
            if (sp.z <= 0f || sp.z > maxDistance) { element.style.display = DisplayStyle.None; return false; }
            var p = RuntimePanelUtils.ScreenToPanel(_layer.panel, new Vector2(sp.x, Screen.height - sp.y));
            var size = _layer.layout.size;
            // Off screen by more than a margin: hide it (clamping every far label to the edge piles them up in the corners).
            const float margin = 48f;
            if (float.IsNaN(size.x) || size.x < 1f || p.x < -margin || p.x > size.x + margin || p.y < -margin || p.y > size.y + margin)
            { element.style.display = DisplayStyle.None; return false; }
            element.style.display = DisplayStyle.Flex;
            float w = element.resolvedStyle.width, h = element.resolvedStyle.height;
            if (float.IsNaN(w)) w = 0f;
            if (float.IsNaN(h)) h = 0f;
            // Nudge labels that are only just off the edge back on screen.
            element.style.left = Mathf.Clamp(p.x - w * 0.5f, 4f, Mathf.Max(4f, size.x - w - 4f));
            element.style.top = Mathf.Clamp(p.y - h, 4f, Mathf.Max(4f, size.y - h - 4f));
            return true;
        }

        private void LateUpdate()
        {
            if (_camera == null) _camera = Camera.main;
            if (_camera == null || _layer.panel == null) return;
            if (_station == null && session.PlayerBoat != null)
            {
                _station = session.PlayerBoat.GetComponent<BroadcastStation>();
                if (_station != null) _station.AirEnded += OnAirEnded;
            }
            var runner = session.Runner;
            bool night = runner == null || runner.IsNight;
            bool updateText = runner != null && Time.time >= _nextText;
            if (updateText) _nextText = Time.time + 0.5f;
            foreach (var kv in _labels)
            {
                if (night) { kv.Value.style.display = DisplayStyle.None; continue; }
                if (!Place(kv.Value, kv.Key.Anchor, kv.Key.MaxDistance) || !updateText || kv.Key.Constituency < 0) continue;
                float support = runner.Campaign.AverageSupport(kv.Key.Constituency);
                kv.Value.text = $"{kv.Key.Text}\nSupport {support:+0;-0;0}";
            }
            for (int i = 0; i < MaxFloaters; i++)
            {
                ref var f = ref _floaters[i];
                if (!f.live) continue;
                f.age += Time.deltaTime;
                if (f.age >= floaterSeconds) { f.live = false; f.label.style.display = DisplayStyle.None; continue; }
                float t = f.age / floaterSeconds;
                if (Place(f.label, f.world + Vector3.up * (floaterRise * t), 400f)) f.label.style.opacity = 1f - t * t;
            }
        }
    }
}
