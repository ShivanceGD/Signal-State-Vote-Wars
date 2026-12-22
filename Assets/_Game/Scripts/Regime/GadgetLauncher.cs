using System;
using SignalState.Core;
using SignalState.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SignalState.Regime
{
    /// <summary>Purpose: fires the Lantern's deck gadgets: the Decoy Buoy and the Jammer (GDD §7.7). Uses per day come from the campaign.</summary>
    /// <remarks>Usage: on the player boat. Gadget1 / Gadget2 actions fire the unlocked gadgets in mount order. The buoy is a pooled pop-up from a prefab (AGENTS.md §6 rule 10).
    /// Notes: patrols are found through the scene's <see cref="PatrolAI"/> list cached on enable (inactive ones included), never per frame.</remarks>
    public class GadgetLauncher : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private GameObject decoyBuoyPrefab;

        private GameplayTuning.GadgetTuning T => _tuning ??= (session != null ? session.Tuning : ScriptableObject.CreateInstance<GameplayTuning>()).gadgets;
        private GameplayTuning.GadgetTuning _tuning;

        private InputAction _g1, _g2;
        private PatrolAI[] _patrols = Array.Empty<PatrolAI>();
        private GameObject _buoy;
        private float _buoyUntil;

        /// <summary>Raised with a short message for the HUD ("Decoy Buoy dropped", "No uses left today").</summary>
        public event Action<string> Fired;

        private void OnEnable()
        {
            // Inactive ones too: set-piece boats (Varro's cutter in the fog chase) are switched on later.
            _patrols = FindObjectsByType<PatrolAI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (actions == null) return;
            var map = actions.FindActionMap("Lantern", true);
            _g1 = map.FindAction("Gadget1", true);
            _g2 = map.FindAction("Gadget2", true);
        }

        /// <summary>The unlocked gadget in a mount slot (0-based), or null.</summary>
        public Gadget? InSlot(int slot)
        {
            var camp = session != null && session.Runner != null ? session.Runner.Campaign : null;
            if (camp == null) return null;
            int seen = 0;
            foreach (Gadget g in Enum.GetValues(typeof(Gadget)))
            {
                if (!camp.GadgetUnlocked(g)) continue;
                if (seen == slot) return seen < camp.GadgetMounts ? g : (Gadget?)null;
                seen++;
            }
            return null;
        }

        private void Update()
        {
            if (_buoy != null && _buoy.activeSelf && Time.time > _buoyUntil) _buoy.SetActive(false);
            var runner = session != null ? session.Runner : null;
            if (runner == null || runner.Paused || runner.IsNight || runner.CustodyDay || _g1 == null) return;
            if (_g1.WasPressedThisFrame()) Fire(0);
            if (_g2.WasPressedThisFrame()) Fire(1);
        }

        /// <summary>Purpose: fire the gadget in a mount slot.</summary>
        public void Fire(int slot)
        {
            var g = InSlot(slot);
            if (g == null) { Fired?.Invoke("No gadget in that mount yet."); return; }
            var camp = session.Runner.Campaign;
            if (!camp.UseGadget(g.Value)) { Fired?.Invoke($"{Name(g.Value)}: no uses left today."); return; }
            switch (g.Value)
            {
                case Gadget.DecoyBuoy: DropBuoy(); break;
                case Gadget.Jammer: Jam(); break;
            }
            session.Runner.NotifyChanged();
        }

        public static string Name(Gadget g) => g == Gadget.DecoyBuoy ? "Decoy Buoy" : g == Gadget.Jammer ? "Jammer" : g.ToString();

        private void DropBuoy()
        {
            Vector3 at = transform.position - transform.forward * 4f;
            if (decoyBuoyPrefab != null)
            {
                if (_buoy == null) _buoy = Instantiate(decoyBuoyPrefab);
                _buoy.transform.SetPositionAndRotation(at, Quaternion.identity);
                _buoy.SetActive(true);
                _buoyUntil = Time.time + T.decoyLifetime;
            }
            int drawn = 0;
            foreach (var p in _patrols)
            {
                if (p == null || !p.isActiveAndEnabled) continue;
                float d = Vector3.Distance(p.transform.position, at);
                if (d <= T.decoyRadius) { p.Distract(at, T.decoySeconds); drawn++; }
            }
            Fired?.Invoke(drawn > 0 ? $"Decoy Buoy dropped: {drawn} patrol(s) turn toward the static." : "Decoy Buoy dropped. Nobody is close enough to hear it.");
        }

        private void Jam()
        {
            PatrolAI nearest = null;
            float best = T.jamRange;
            foreach (var p in _patrols)
            {
                if (p == null || !p.isActiveAndEnabled) continue;
                float d = Vector3.Distance(p.transform.position, transform.position);
                if (d < best) { best = d; nearest = p; }
            }
            if (nearest == null) { Fired?.Invoke("Jammer: no patrol in range. The charge is spent."); return; }
            nearest.Jam(T.jamSeconds);
            Fired?.Invoke("Jammer: the nearest patrol's searchlight goes dark.");
        }
    }
}
