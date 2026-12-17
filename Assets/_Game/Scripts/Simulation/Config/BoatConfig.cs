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
    }
}
