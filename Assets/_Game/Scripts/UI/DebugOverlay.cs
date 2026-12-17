using System.Text;
using SignalState.Core;
using SignalState.Regime;
using SignalState.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: the P0 debug overlay: opinion lens on houses (L cycles Support / Fear / Registration) and live readouts of Heat, Awareness, patrols and seats (F1).</summary>
    /// <remarks>Notes: patrols are found once when the overlay opens, never per frame.</remarks>
    public class DebugOverlay : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset actions;

        private VisualElement _panel;
        private Label _text;
        private InputAction _toggle, _lens;
        private PatrolAI[] _patrols = new PatrolAI[0];
        private float _next;

        private void OnEnable()
        {
            _panel = document.rootVisualElement.Q("debug");
            _text = document.rootVisualElement.Q<Label>("debug-text");
            var map = actions.FindActionMap("Lantern", true);
            map.Enable();
            _toggle = map.FindAction("ToggleDebug", true);
            _lens = map.FindAction("ToggleLens", true);
        }

        private void Update()
        {
            if (_toggle.WasPressedThisFrame())
            {
                bool show = _panel.ClassListContains("hidden");
                _panel.EnableInClassList("hidden", !show);
                if (show) _patrols = FindObjectsByType<PatrolAI>(FindObjectsSortMode.None);
            }
            if (_lens.WasPressedThisFrame()) session.SetLens((LensMode)(((int)session.Lens + 1) % 4));
            if (_panel.ClassListContains("hidden") || session.Runner == null || Time.time < _next) return;
            _next = Time.time + 0.25f;

            var c = session.Runner.Campaign;
            var s = c.State;
            var sb = new StringBuilder();
            sb.AppendLine($"Lens: {session.Lens} (L)");
            sb.AppendLine($"Day {s.day} · Awareness {s.awareness:0} → {c.Stance} · captures {s.captures}");
            foreach (var d in s.districts) sb.AppendLine($"Heat {d.name}: {d.heat:0}{(d.lockdown ? " LOCKDOWN" : "")} · relays {d.relays} · patrol lvl {d.patrolLevel}");
            sb.AppendLine("Seats (Fisher's Reach):");
            foreach (var con in s.constituencies)
                if (con.district == c.ActDistrict)
                    sb.AppendLine($"  {con.name}: support {c.AverageSupport(con.id):+0;-0}, share {ElectionSystem.ExpectedShare(s, c.Config, con.id):0}%, registered {ElectionSystem.RegisteredShare(s, con.id) * 100f:0}%");
            sb.AppendLine("Patrols:");
            foreach (var p in _patrols) if (p != null) sb.AppendLine($"  {p.name}: {p.State} ?{p.Suspicion:0.0} seize {p.SeizeProgress:0.0}");
            if (session.Runner.LastNight != null)
            {
                sb.AppendLine("Last regime turn:");
                foreach (var m in session.Runner.LastNight.regimeMoves) sb.AppendLine($"  {m.kind}{(m.blocked ? " (blocked)" : "")}");
            }
            _text.text = sb.ToString();
        }
    }
}
