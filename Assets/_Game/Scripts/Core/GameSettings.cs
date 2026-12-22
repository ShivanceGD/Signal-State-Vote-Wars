using System;
using System.IO;
using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: player preferences: accessibility (GDD §15), audio levels and control rebinding. Saved as JSON next to the save files, never inside a campaign save.</summary>
    /// <remarks>Usage: read and change through <see cref="GameSession.Settings"/>, then call <see cref="GameSession.SaveSettings"/>; listeners refresh on <see cref="GameSession.SettingsChanged"/>.</remarks>
    [Serializable]
    public class GameSettings
    {
        public const string FileName = "settings.json";

        [Header("Text")]
        public bool subtitles = true;
        public bool speakerNames = true;
        [Range(0.75f, 2f)] public float textScale = 1f;
        public bool dyslexiaFont;
        public bool highContrast;
        [Header("Visuals")]
        [Tooltip("Graphics tier (GDD §19.4).")]
        public GraphicsQuality graphics = GraphicsQuality.High;
        public ColourBlindMode colourBlind = ColourBlindMode.Off;
        [Tooltip("Ink outline width multiplier (0 = no outlines).")]
        [Range(0f, 2f)] public float outlineWidth = 1f;
        public bool reducedMotion;
        public bool cameraShake = true;
        [Header("Play")]
        public bool pauseOnFocusLoss = true;
        [Tooltip("Hold-to-press alternatives: toggles instead of holds (e.g. drive ahead stays on).")]
        public bool toggleInsteadOfHold;
        [Header("Audio")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float musicVolume = 0.8f;
        [Range(0f, 1f)] public float effectsVolume = 1f;
        [Range(0f, 1f)] public float voiceVolume = 1f;
        [Header("Controls")]
        [Tooltip("Input System binding overrides (InputActionAsset.SaveBindingOverridesAsJson).")]
        public string bindingOverrides = "";

        public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        public static GameSettings Load()
        {
            try
            {
                if (File.Exists(FilePath)) return JsonUtility.FromJson<GameSettings>(File.ReadAllText(FilePath)) ?? new GameSettings();
            }
            catch (Exception e) { Debug.LogWarning($"[Settings] Could not read {FilePath}: {e.Message}"); }
            return new GameSettings();
        }

        public void Save()
        {
            try { File.WriteAllText(FilePath, JsonUtility.ToJson(this, true)); }
            catch (Exception e) { Debug.LogWarning($"[Settings] Could not write {FilePath}: {e.Message}"); }
        }
    }
}
