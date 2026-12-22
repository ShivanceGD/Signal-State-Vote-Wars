using SignalState.Broadcast;
using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: house inspection (GDD §5.4): point at a house to read who lives there, what they care about and why they last changed.</summary>
    /// <remarks>Usage: on the UI scene's UIDocument object, next to the other panels; the card is the <c>house-card</c> element of GameUI.uxml.
    /// Notes: the pointed-at house is found from the pointer ray and the house positions (no physics, so trees and walls do not block it), and the card sits beside the pointer. With no mouse in use, the house nearest the boat is shown instead, with the card docked at the right edge. Checked a few times a second, not every frame.</remarks>
    public class HouseInspectPanel : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private GameSession session;
        [Tooltip("How far from the pointer ray a house may be and still count as pointed at (metres).")]
        [SerializeField] private float pickRadius = 3.2f;
        [Tooltip("Without a mouse: the nearest house within this distance of the boat is shown (metres).")]
        [SerializeField] private float nearBoatRange = 16f;
        [Tooltip("Seconds without mouse movement after which the card follows the boat instead of the pointer.")]
        [SerializeField] private float mouseIdleSeconds = 4f;
        [SerializeField] private float checkInterval = 0.1f;

        private VisualElement _card;
        private Label _title, _body;
        private HouseView[] _houses = System.Array.Empty<HouseView>();
        private Camera _camera;
        private float _nextCheck, _nextSearch, _mouseMovedAt = -100f;
        private Vector2 _lastPointer;
        private int _shown = -1;

        private void OnEnable()
        {
            var root = document.rootVisualElement;
            _card = root.Q("house-card");
            _title = root.Q<Label>("house-card-title");
            _body = root.Q<Label>("house-card-body");
            session.WhenReady(Bind);
        }

        private void OnDisable()
        {
            session.RunnerReady -= Bind;
            if (session.Runner != null) session.Runner.Changed -= Redraw;
        }

        private void Bind(CampaignRunner runner) => runner.Changed += Redraw;

        private void Redraw()
        {
            if (_shown >= 0) Fill(_shown);
        }

        private void Update()
        {
            if (_card == null || Time.unscaledTime < _nextCheck) return;
            _nextCheck = Time.unscaledTime + checkInterval;
            var runner = session.Runner;
            var story = session.Story;
            if (runner == null || runner.IsNight || runner.Paused || runner.CustodyDay || (story != null && story.IsPlaying)) { Hide(); return; }
            if (Time.unscaledTime >= _nextSearch && (_houses.Length == 0 || _camera == null))
            {
                // Houses and the camera live in the district scene, which loads after this one.
                _nextSearch = Time.unscaledTime + 1f;
                _houses = FindObjectsByType<HouseView>(FindObjectsSortMode.None);
                _camera = Camera.main;
            }
            if (_camera == null || _houses.Length == 0) { Hide(); return; }

            var mouse = Mouse.current;
            Vector2 pointer = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
            if (mouse != null && (pointer - _lastPointer).sqrMagnitude > 4f) { _mouseMovedAt = Time.unscaledTime; _lastPointer = pointer; }
            bool byPointer = mouse != null && Time.unscaledTime - _mouseMovedAt < mouseIdleSeconds;

            HouseView pick = byPointer ? UnderPointer(pointer) : NearBoat();
            if (pick == null || pick.HouseholdId < 0 || pick.HouseholdId >= runner.Campaign.State.households.Count) { Hide(); return; }
            if (_shown != pick.HouseholdId) Fill(pick.HouseholdId);
            if (byPointer) PlaceAt(pointer); else Dock();
        }

        private HouseView UnderPointer(Vector2 pointer)
        {
            var ray = _camera.ScreenPointToRay(pointer);
            HouseView best = null;
            float bestAlong = float.MaxValue;
            foreach (var h in _houses)
            {
                if (h == null) continue;
                Vector3 to = h.transform.position + Vector3.up * 2f - ray.origin;
                float along = Vector3.Dot(to, ray.direction);
                if (along <= 0f || along >= bestAlong) continue;
                if ((to - ray.direction * along).sqrMagnitude > pickRadius * pickRadius) continue;
                best = h; bestAlong = along;
            }
            return best;
        }

        private HouseView NearBoat()
        {
            if (session.PlayerBoat == null) return null;
            Vector3 boat = session.PlayerBoat.transform.position;
            HouseView best = null;
            float bestSqr = nearBoatRange * nearBoatRange;
            foreach (var h in _houses)
            {
                if (h == null) continue;
                float d = (h.transform.position - boat).sqrMagnitude;
                if (d < bestSqr) { best = h; bestSqr = d; }
            }
            return best;
        }

        private void Fill(int household)
        {
            var state = session.Runner.Campaign.State;
            _shown = household;
            _title.text = HouseInspection.Title(state, household);
            _body.text = HouseInspection.Body(state, household);
            _card.RemoveFromClassList("hidden");
        }

        /// <summary>No pointer in use: the card sits at the right edge, clear of the HUD and the radio desk.</summary>
        private void Dock()
        {
            if (_card.panel == null) return;
            float width = _card.panel.visualTree.resolvedStyle.width, w = _card.resolvedStyle.width;
            if (float.IsNaN(width) || float.IsNaN(w)) return;
            _card.style.left = width - w - 16f;
            _card.style.top = 120f;
        }

        private void PlaceAt(Vector2 screen)
        {
            if (_card.panel == null) return;
            Vector2 p = RuntimePanelUtils.ScreenToPanel(_card.panel, new Vector2(screen.x, Screen.height - screen.y));
            float width = _card.panel.visualTree.resolvedStyle.width, height = _card.panel.visualTree.resolvedStyle.height;
            float w = _card.resolvedStyle.width, h = _card.resolvedStyle.height;
            // Beside the pointer, flipped to the other side near the right and bottom edges so it stays on screen.
            float x = p.x + 18f, y = p.y + 18f;
            if (!float.IsNaN(w) && x + w > width - 8f) x = p.x - 18f - w;
            if (!float.IsNaN(h) && y + h > height - 8f) y = p.y - 18f - h;
            _card.style.left = Mathf.Max(8f, x);
            _card.style.top = Mathf.Max(8f, y);
        }

        private void Hide()
        {
            if (_shown < 0) return;
            _shown = -1;
            _card.AddToClassList("hidden");
        }
    }
}
