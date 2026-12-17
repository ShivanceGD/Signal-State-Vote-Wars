using System;
using System.IO;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: versioned JSON saves of the campaign (GDD §19.1–19.2).</summary>
    /// <remarks>Usage: <see cref="ToJson"/>/<see cref="FromJson"/> for tests and Steam Cloud later; <see cref="Save"/>/<see cref="Load"/> write to Application.persistentDataPath.
    /// Notes: autosave happens at dawn (CampaignRunner). A save from a newer version is refused rather than half-loaded.</remarks>
    public static class SaveSystem
    {
        public const string Extension = ".lantern";

        public static string ToJson(CampaignState state) => JsonUtility.ToJson(state);

        /// <exception cref="InvalidDataException">If the save is empty or from a newer, unknown version.</exception>
        public static CampaignState FromJson(string json)
        {
            var state = JsonUtility.FromJson<CampaignState>(json);
            if (state == null || state.households == null || state.households.Count == 0)
                throw new InvalidDataException("The save file is empty or damaged.");
            if (state.version > CampaignState.CurrentVersion)
                throw new InvalidDataException($"The save is from a newer version ({state.version}).");
            return state;
        }

        public static string PathFor(string slot) => Path.Combine(Application.persistentDataPath, slot + Extension);

        public static void Save(CampaignState state, string slot)
        {
            string path = PathFor(slot);
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, ToJson(state));
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path); // write-then-rename, so a crash never leaves half a save
        }

        public static bool TryLoad(string slot, out CampaignState state)
        {
            state = null;
            string path = PathFor(slot);
            if (!File.Exists(path)) return false;
            try { state = FromJson(File.ReadAllText(path)); return true; }
            catch (Exception e) { Debug.LogWarning($"[Save] Could not load {slot}: {e.Message}"); return false; }
        }
    }
}
