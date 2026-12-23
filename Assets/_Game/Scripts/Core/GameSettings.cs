using System;
using System.IO;
using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: player preferences: display, graphics, camera, controls, audio and accessibility (GDD §15, §18.3). Saved as JSON next to the save files, never inside a campaign save.</summary>
    /// <remarks>Usage: read and change through <see cref="GameSession.Settings"/>, then call <see cref="GameSession.SaveSettings"/>; listeners refresh on <see cref="GameSession.SettingsChanged"/>.</remarks>
    [Serializable]
    public class GameSettings
    {
        public const string FileName = "settings.json";

        [Header("Display (GDD §18.3)")]
        public WindowMode windowMode = WindowMode.Borderless;
        [Tooltip("0 = the monitor's own resolution.")]
        public int resolutionWidth;
        public int resolutionHeight;
        public bool vSync = true;
        [Tooltip("Frames per second when V-Sync is off; 0 = unlimited.")]
        public int frameLimit = 60;
        [Tooltip("Exposure offset in stops.")]
        [Range(-1f, 1f)] public float brightness;
        [Header("Graphics")]
        [Tooltip("Graphics tier (GDD §19.4): the base the rows below start from.")]
        public GraphicsQuality graphics = GraphicsQuality.High;
        [Tooltip("True when the player changed a row after choosing the preset.")]
        public bool graphicsCustom;
        [Range(0.5f, 1f)] public float renderScale = 1f;
        public AntiAliasingMode antiAliasing = AntiAliasingMode.SMAA;
        public ShadowLevel shadows = ShadowLevel.Full;
        public bool postProcessing = true;
        [Header("Camera")]
        [Range(40f, 80f)] public float fieldOfView = 50f;
        [Range(0.7f, 1.5f)] public float cameraDistance = 1f;
        [Range(0.2f, 3f)] public float mouseSensitivity = 1f;
        [Range(0.2f, 3f)] public float stickSensitivity = 1f;
        public bool invertLookY;
        public bool invertLookX;
        public bool cameraShake = true;
        public bool reducedMotion;
        [Header("Controls")]
        [Tooltip("Input System binding overrides (InputActionAsset.SaveBindingOverridesAsJson).")]
        public string bindingOverrides = "";
        [Range(0.05f, 0.4f)] public float stickDeadZone = 0.15f;
        [Tooltip("Hold-to-press alternatives: toggles instead of holds (e.g. drive ahead stays on).")]
        public bool toggleInsteadOfHold;
        [Header("Audio")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float musicVolume = 0.8f;
        [Range(0f, 1f)] public float effectsVolume = 1f;
        [Range(0f, 1f)] public float voiceVolume = 1f;
        [Header("Accessibility (GDD §15)")]
        public bool subtitles = true;
        public bool speakerNames = true;
        [Range(0.75f, 2f)] public float textScale = 1f;
        public bool dyslexiaFont;
        public bool highContrast;
        public ColourBlindMode colourBlind = ColourBlindMode.Off;
        [Tooltip("Ink outline width multiplier (0 = no outlines).")]
        [Range(0f, 2f)] public float outlineWidth = 1f;
        [Tooltip("Timed scenes (the tea timer, duel clocks) wait while the player is choosing.")]
        public bool relaxedTimers;
        [Header("Game")]
        public bool pauseOnFocusLoss = true;

        /// <summary>Purpose: put one tab of the settings screen back to its defaults (GDD §18.3), leaving the other tabs alone.</summary>
        public void ResetTab(SettingsTab tab)
        {
            var d = new GameSettings();
            switch (tab)
            {
                case SettingsTab.Display:
                    windowMode = d.windowMode; resolutionWidth = d.resolutionWidth; resolutionHeight = d.resolutionHeight;
                    vSync = d.vSync; frameLimit = d.frameLimit; brightness = d.brightness; break;
                case SettingsTab.Graphics:
                    graphics = d.graphics; graphicsCustom = false; GraphicsQualityLevels.ApplyPreset(this); postProcessing = d.postProcessing; break;
                case SettingsTab.Camera:
                    fieldOfView = d.fieldOfView; cameraDistance = d.cameraDistance; mouseSensitivity = d.mouseSensitivity; stickSensitivity = d.stickSensitivity;
                    invertLookY = d.invertLookY; invertLookX = d.invertLookX; cameraShake = d.cameraShake; reducedMotion = d.reducedMotion; break;
                case SettingsTab.Controls:
                    bindingOverrides = d.bindingOverrides; stickDeadZone = d.stickDeadZone; toggleInsteadOfHold = d.toggleInsteadOfHold; break;
                case SettingsTab.Audio:
                    masterVolume = d.masterVolume; musicVolume = d.musicVolume; effectsVolume = d.effectsVolume; voiceVolume = d.voiceVolume; break;
                case SettingsTab.Accessibility:
                    subtitles = d.subtitles; speakerNames = d.speakerNames; textScale = d.textScale; dyslexiaFont = d.dyslexiaFont; highContrast = d.highContrast;
                    colourBlind = d.colourBlind; outlineWidth = d.outlineWidth; relaxedTimers = d.relaxedTimers; break;
                case SettingsTab.Game:
                    pauseOnFocusLoss = d.pauseOnFocusLoss; break;
            }
        }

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
