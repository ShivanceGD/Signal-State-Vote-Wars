using System;
using System.Collections.Generic;
using SignalState.Core;
using SignalState.Simulation;
using UnityEngine.UIElements;

namespace SignalState.UI
{
    /// <summary>Purpose: the War Room's workshop and crew column: buy module levels with Parts (GDD §7.5) and choose who is aboard tomorrow (GDD §7.7).</summary>
    /// <remarks>Usage: owned by <see cref="WarRoomPanel"/>; call <see cref="Refresh"/> when the night opens. Rows are authored in GameUI.uxml as "ws-&lt;BoatModule&gt;" buttons and "crew-&lt;CrewMember&gt;" toggles.</remarks>
    public sealed class WorkshopSection
    {
        private readonly GameSession _session;
        private readonly Label _info, _crewInfo;
        private readonly Dictionary<BoatModule, Button> _modules = new Dictionary<BoatModule, Button>();
        private readonly Dictionary<CrewMember, Toggle> _crew = new Dictionary<CrewMember, Toggle>();
        private readonly Action _changed;
        private bool _refreshing;

        /// <param name="changed">Called after a purchase or crew change (e.g. to refresh resource labels).</param>
        public WorkshopSection(VisualElement root, GameSession session, Action changed)
        {
            _session = session;
            _changed = changed;
            _info = root.Q<Label>("ws-info");
            _crewInfo = root.Q<Label>("crew-info");
            foreach (BoatModule m in Enum.GetValues(typeof(BoatModule)))
            {
                var b = root.Q<Button>("ws-" + m);
                if (b == null) continue;
                var module = m;
                b.userData = b.text;
                b.clicked += () => Upgrade(module);
                _modules[m] = b;
            }
            foreach (CrewMember c in Enum.GetValues(typeof(CrewMember)))
            {
                var t = root.Q<Toggle>("crew-" + c);
                if (t == null) continue;
                var member = c;
                t.RegisterValueChangedCallback(e => SetAboard(member, e.newValue));
                _crew[c] = t;
            }
        }

        private Campaign Camp => _session.Runner.Campaign;

        public void Refresh()
        {
            _refreshing = true;
            var camp = Camp;
            _info.text = $"Parts: {camp.State.resources.parts}   Refit {camp.State.boat.refit}: modules up to level {camp.LevelCap}";
            foreach (var kv in _modules)
            {
                int level = camp.ModuleLevel(kv.Key);
                string why = camp.CanUpgrade(kv.Key);
                int cost = camp.NextModuleCost(kv.Key);
                kv.Value.text = $"{kv.Value.userData}   Lv {level}" + (cost < 0 ? "   (max)" : why.Length == 0 ? $"   → upgrade ({cost} Parts)" : $"   ({why})");
                kv.Value.SetEnabled(why.Length == 0 && !camp.InCustody);
            }
            int aboard = 0;
            foreach (var kv in _crew)
            {
                bool joined = camp.HasJoined(kv.Key);
                kv.Value.style.display = joined ? DisplayStyle.Flex : DisplayStyle.None;
                kv.Value.SetValueWithoutNotify(camp.IsAboard(kv.Key));
                kv.Value.label = $"{kv.Key}: {Station(kv.Key)}";
                if (camp.IsAboard(kv.Key)) aboard++;
            }
            _crewInfo.text = _crew.Count == 0 || aboard == 0 && !AnyJoined() ? "Nobody has joined yet." : $"{aboard} of {camp.Config.boat.maxCrewAboard} stations filled.";
            _refreshing = false;
        }

        private bool AnyJoined()
        {
            foreach (var c in _crew.Keys) if (Camp.HasJoined(c)) return true;
            return false;
        }

        /// <summary>What a crew member does at their station (GDD §7.7).</summary>
        private static string Station(CrewMember c)
        {
            switch (c)
            {
                case CrewMember.Pell: return "lookout (reefs and salvage nearby)";
                case CrewMember.Lena: return "records broadcasts (fewer exposures)";
                case CrewMember.Amos: return "engine (repairs)";
                default: return "station";
            }
        }

        private void Upgrade(BoatModule m)
        {
            string why = Camp.UpgradeModule(m);
            if (why.Length > 0) _info.text = why;
            Refresh();
            _changed?.Invoke();
        }

        private void SetAboard(CrewMember c, bool aboard)
        {
            if (_refreshing) return;
            string why = Camp.SetAboard(c, aboard);
            Refresh();
            if (why.Length > 0) _crewInfo.text = why;
            _changed?.Invoke();
        }
    }
}
