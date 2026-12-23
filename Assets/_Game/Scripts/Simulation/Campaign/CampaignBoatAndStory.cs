using System;

namespace SignalState.Simulation
{
    // P1 additions to the Campaign facade: the boat (refits, modules, gadgets), crew stations,
    // custody choices, items and quote corrections. Same type as Campaign.cs (partial class).
    public partial class Campaign
    {
        // ───────────────────────── Boat: refits and modules (GDD §7.5–7.6) ─────────────────────────

        public int ModuleLevel(BoatModule m) => State.boat.moduleLevels[(int)m];

        /// <summary>Highest module level the current refit allows.</summary>
        public int LevelCap => Config.boat.levelCapByRefit[Math.Min(State.boat.refit, Config.boat.levelCapByRefit.Length - 1)];

        /// <returns>Parts needed for the next level, or −1 at level 5.</returns>
        public int NextModuleCost(BoatModule m)
        {
            int level = ModuleLevel(m);
            return level >= Config.boat.moduleCost.Length ? -1 : Config.boat.moduleCost[level];
        }

        /// <summary>Purpose: why a module can't be upgraded now, or "" if it can.</summary>
        public string CanUpgrade(BoatModule m)
        {
            int level = ModuleLevel(m);
            if (level >= Config.boat.moduleCost.Length) return "Already at the top level.";
            if (level >= LevelCap) return "Needs the next refit.";
            if (level >= 3) return "Needs a salvage item."; // Levels 4–5 (GDD §7.6); salvage arrives with the wrecks in P3.
            if (State.resources.parts < NextModuleCost(m)) return $"Needs {NextModuleCost(m)} Parts.";
            return "";
        }

        /// <summary>Purpose: buy the next level of a module with Parts (Amos's workshop).</summary>
        /// <returns>"" on success, otherwise the reason.</returns>
        public string UpgradeModule(BoatModule m)
        {
            string why = CanUpgrade(m);
            if (why.Length > 0) return why;
            State.resources.parts -= NextModuleCost(m);
            State.boat.moduleLevels[(int)m]++;
            if (m == BoatModule.FuelTanks) State.resources.fuel += Config.boat.fuelPerLevel;
            return "";
        }

        /// <summary>Purpose: a story refit raises the module level cap (GDD §7.5).</summary>
        /// <summary>Purpose: pick up a piece of salvage (GDD §11.3): adds Parts once per id.</summary>
        /// <returns>False if it was already taken.</returns>
        public bool TakeSalvage(string id, int parts)
        {
            if (State.salvageTaken.Contains(id)) return false;
            State.salvageTaken.Add(id);
            State.resources.parts += parts;
            return true;
        }

        public bool SalvageTaken(string id) => State.salvageTaken.Contains(id);

        public void Refit(int stage) => State.boat.refit = Math.Max(State.boat.refit, stage);

        /// <summary>Speed multiplier from the Engine (engine) or Sail &amp; Rigging (sail) modules, cut while the hull leaks (GDD §7.1).</summary>
        public float SpeedMultiplier(bool sail) => (1f + ModuleLevel(sail ? BoatModule.SailRigging : BoatModule.Engine) * (sail ? Config.boat.sailSpeedPerLevel : Config.boat.engineSpeedPerLevel)) * (Leaking ? Config.boat.hullLeakSpeedFactor : 1f);

        /// <summary>True while the hull is below the leak line (GDD §7.1): speed is cut.</summary>
        public bool Leaking => State.boat.hull < Config.boat.hullLeakBelow;

        /// <summary>Purpose: the hull strikes a reef or a mine (GDD §7.1). The Hull module takes a share off; Ironwood Planking halves what is left.</summary>
        /// <param name="amount">Raw damage (<see cref="BoatConfig.reefHullDamage"/> or <see cref="BoatConfig.mineHullDamage"/>).</param>
        /// <returns>True if the hull is now at 0: the boat cannot go on and must be towed home (the caller ends the day).</returns>
        public bool DamageHull(float amount)
        {
            int level = ModuleLevel(BoatModule.Hull);
            if (level >= 1) amount *= 1f - Config.boat.hullModuleResistance;
            if (level >= 3) amount *= Config.boat.ironwoodDamageFactor;
            State.boat.hull = Math.Max(0f, State.boat.hull - amount);
            return State.boat.hull <= 0f;
        }

        /// <summary>Purpose: the night at the Lighthouse (GDD §7.1): with Parts the hull is repaired in full; without them a towed boat is only patched up to the leak line.</summary>
        /// <returns>A line for the night report, or "" when nothing was done.</returns>
        private string RepairHullOvernight()
        {
            var b = Config.boat;
            var boat = State.boat;
            if (boat.hull >= b.hullMax) return "";
            if (State.resources.parts >= b.hullRepairParts)
            {
                State.resources.parts -= b.hullRepairParts;
                boat.hull = b.hullMax;
                return $"Amos repaired the hull overnight ({b.hullRepairParts} Parts).";
            }
            if (boat.hull < b.hullTowPatch) { boat.hull = b.hullTowPatch; return "No Parts for a proper repair: the hull is patched and still leaks."; }
            return "";
        }
        public float RangeMultiplier => 1f + ModuleLevel(BoatModule.Transmitter) * Config.boat.transmitterRangePerLevel;
        public float HeatMultiplier => Math.Max(0f, 1f - ModuleLevel(BoatModule.Antenna) * Config.boat.antennaHeatPerLevel);
        public float NoiseMultiplier => Math.Max(0f, 1f - ModuleLevel(BoatModule.SilentGear) * Config.boat.silentNoisePerLevel);
        public float FuelUseMultiplier => Math.Max(0f, 1f - ModuleLevel(BoatModule.FuelTanks) * Config.boat.fuelUsePerLevel);
        public float NightVisibilityMultiplier => Math.Max(0f, 1f - ModuleLevel(BoatModule.LightsSignals) * Config.boat.lightsVisibilityPerLevel);

        // ───────────────────────── Gadgets (GDD §7.7) ─────────────────────────

        public int GadgetMounts => State.boat.refit >= 2 ? Config.boat.mountsLate : Config.boat.mountsEarly;
        public bool GadgetUnlocked(Gadget g) => State.boat.gadgetUnlocked[(int)g];
        public int GadgetUses(Gadget g) => State.boat.gadgetUsesLeft[(int)g];

        public void UnlockGadget(Gadget g)
        {
            State.boat.gadgetUnlocked[(int)g] = true;
            State.boat.gadgetUsesLeft[(int)g] = Config.boat.gadgetUsesPerDay[(int)g];
        }

        /// <summary>Purpose: spend one use of a gadget today.</summary>
        /// <returns>False if locked or used up.</returns>
        public bool UseGadget(Gadget g)
        {
            if (!GadgetUnlocked(g) || State.boat.gadgetUsesLeft[(int)g] <= 0) return false;
            State.boat.gadgetUsesLeft[(int)g]--;
            return true;
        }

        private void RechargeGadgets()
        {
            for (int i = 0; i < State.boat.gadgetUsesLeft.Length; i++)
                State.boat.gadgetUsesLeft[i] = State.boat.gadgetUnlocked[i] ? Config.boat.gadgetUsesPerDay[i] : 0;
        }

        // ───────────────────────── Crew (GDD §7.1a, §11.2) ─────────────────────────

        public bool HasJoined(CrewMember c) => State.boat.joined.Contains(c);
        public bool IsAboard(CrewMember c) => State.boat.aboard.Contains(c);

        /// <summary>Purpose: a companion joins; they take a free station if there is one.</summary>
        public void AddCrew(CrewMember c)
        {
            if (!HasJoined(c)) State.boat.joined.Add(c);
            if (c == CrewMember.Lena) State.lenaInCrew = true;
            if (!IsAboard(c) && State.boat.aboard.Count < Config.boat.maxCrewAboard) State.boat.aboard.Add(c);
        }

        /// <summary>Purpose: put a joined companion at their station, or send them ashore.</summary>
        /// <returns>"" on success, otherwise the reason.</returns>
        public string SetAboard(CrewMember c, bool aboard)
        {
            if (!HasJoined(c)) return $"{c} hasn't joined yet.";
            if (!aboard) { State.boat.aboard.Remove(c); return ""; }
            if (IsAboard(c)) return "";
            if (State.boat.aboard.Count >= Config.boat.maxCrewAboard) return "Only two companions fit at the stations.";
            State.boat.aboard.Add(c);
            return "";
        }

        // ───────────────────────── Items, quotes, recovery (GDD §6.2, §6.7) ─────────────────────────

        /// <summary>Purpose: drink a Tea with honey: +Voice.</summary>
        public bool UseTea()
        {
            if (State.resources.teaWithHoney <= 0) return false;
            State.resources.teaWithHoney--;
            State.voice = SimMath.Clamp(State.voice + Config.boat.teaVoice, 0f, Config.broadcast.voiceMax);
            return true;
        }

        /// <summary>Purpose: spend Voice on a Conviction option in dialogue (GDD §8.4).</summary>
        public bool SpendVoice(float amount)
        {
            if (State.voice < amount) return false;
            State.voice -= amount;
            return true;
        }

        public void ChangeIntegrity(float amount) => State.integrity = SimMath.Clamp100(State.integrity + amount);

        /// <summary>The newest mutated, uncorrected quote, or null.</summary>
        public Quote LatestMutatedQuote()
        {
            for (int i = State.quotes.Count - 1; i >= 0; i--)
                if (State.quotes[i].mutations > 0 && !State.quotes[i].corrected) return State.quotes[i];
            return null;
        }

        /// <summary>Purpose: Wren corrects a misquote in conversation: +Integrity, a little Trust in the district (GDD §6.7).</summary>
        public bool CorrectLatestQuote(int district)
        {
            var q = LatestMutatedQuote();
            if (q == null) return false;
            q.corrected = true;
            ChangeIntegrity(Config.boat.correctionIntegrity);
            ForDistrict(district, h => h.trust = SimMath.Clamp100(h.trust + Config.boat.correctionTrust));
            return true;
        }

        /// <summary>Purpose: a recovery scene clears Shaken (GDD §6.2).</summary>
        public void Recover() => State.shaken = false;

        /// <summary>Purpose: an interrogation leaves Wren Shaken for the day (GDD §6.2).</summary>
        public void Interrogated() => State.shaken = true;

        // ───────────────────────── Custody choices (GDD §10.6) ─────────────────────────

        /// <summary>A note smuggled to the crew through a guard: +1 War Room action tonight.</summary>
        public void CustodyNote() { if (InCustody) State.extraApTonight++; }

        /// <summary>Escape: custody ends now; Awareness rises and Wren is wanted for a few days.</summary>
        public void CustodyEscape()
        {
            if (!InCustody) return;
            State.custodyDaysLeft = 0;
            State.wantedDays = Config.boat.wantedDays;
            RegimeAI.AddAwareness(State, Config, Config.boat.escapeAwareness);
            State.log.Add("THE PIRATE VOICE HAS ESCAPED. PATROLS DOUBLED.");
        }

        /// <summary>Wait it out: Integrity stays clean and towns that know Lantern Radio trust it more (Prisoner of Conscience).</summary>
        public void CustodyWait()
        {
            if (!InCustody) return;
            foreach (var d in State.districts)
                if (d.knowsLantern) ForDistrict(d.id, h => h.trust = SimMath.Clamp100(h.trust + Config.boat.conscienceTrust));
        }
    }
}
