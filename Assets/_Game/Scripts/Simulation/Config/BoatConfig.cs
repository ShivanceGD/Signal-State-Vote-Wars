using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: boat upgrades, gadgets, crew and P1 custody numbers (GDD §6.2, §7.1a, §7.5–7.7, §10.6).</summary>
    /// <remarks>Notes: per-level effects are fractions per module level. Values marked "proposed" are not in the GDD yet.</remarks>
    [Serializable]
    public class BoatConfig
    {
        /// <summary>Parts for levels 1..5 (GDD §7.6).</summary>
        public int[] moduleCost = { 40, 80, 140, 220, 320 };
        /// <summary>Module level cap by refit stage (GDD §7.5).</summary>
        public int[] levelCapByRefit = { 2, 3, 4, 5 };
        public float engineSpeedPerLevel = 0.08f;
        public float sailSpeedPerLevel = 0.10f;
        public float fuelPerLevel = 20f;
        public float fuelUsePerLevel = 0.05f;
        public float transmitterRangePerLevel = 0.15f;
        public float antennaHeatPerLevel = 0.08f;
        public float silentNoisePerLevel = 0.10f;
        public float lightsVisibilityPerLevel = 0.08f;
        /// <summary>Uses per day, indexed by <see cref="Gadget"/> (GDD §7.7).</summary>
        public int[] gadgetUsesPerDay = { 2, 2, 1, 1, 2, 1 };
        /// <summary>Gadget mounts before / from Refit II (GDD §7.7).</summary>
        public int mountsEarly = 2, mountsLate = 3;
        public int maxCrewAboard = 2;
        /// <summary>Voice from a Tea with honey (GDD §6.2).</summary>
        public float teaVoice = 15f;
        /// <summary>Lena at the Recorder station: exposure risk cut for claims aired that day (GDD §7.1a).</summary>
        public float lenaStationExposureCut = 0.10f;
        /// <summary>Escape from custody: Awareness gain and days wanted (GDD §10.6).</summary>
        public float escapeAwareness = 15f;
        public int wantedDays = 3;
        /// <summary>Waiting custody out: Trust gained in districts that know Lantern Radio (proposed).</summary>
        public float conscienceTrust = 5f;
        /// <summary>Correcting a misquote (GDD §6.7): Integrity gain, and Trust gain in that district (proposed).</summary>
        public float correctionIntegrity = 2f;
        public float correctionTrust = 2f;

        // Hull (GDD §7.1 Condition, §7.5).
        public float hullMax = 100f;
        /// <summary>Below this the hull leaks and the boat is slower.</summary>
        public float hullLeakBelow = 30f;
        public float hullLeakSpeedFactor = 0.7f;
        /// <summary>Hull lost to a reef and to a mine (proposed: the GDD names the causes, not the amounts).</summary>
        public float reefHullDamage = 15f;
        public float mineHullDamage = 40f;
        /// <summary>Hull module level 1: share of reef and mine damage it takes off (GDD §7.5: +20% resistance).</summary>
        public float hullModuleResistance = 0.2f;
        /// <summary>Ironwood Planking (Hull module level 3): mine and reef damage factor (GDD §7.5: −50%).</summary>
        public float ironwoodDamageFactor = 0.5f;
        /// <summary>Parts for a night's hull repair at the Lighthouse (proposed).</summary>
        public int hullRepairParts = 10;
        /// <summary>What the yard patches a towed boat up to when there are no Parts for a repair (proposed: the leak line, so the boat can sail but stays slow).</summary>
        public float hullTowPatch = 30f;
    }
}
