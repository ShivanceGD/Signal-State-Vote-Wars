using System.Collections.Generic;
using SignalState.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace SignalState.UI
{
    /// <summary>Purpose: applies the player settings that live outside the UI (GDD §18.3): window and resolution, V-Sync and frame limit, the graphics preset and its detail rows, brightness, ink outline width, saved bindings and master volume.</summary>
    /// <remarks>Usage: one in the UI scene, and one in the Boot scene with <c>applyGraphics</c> off (so the title screen already runs at the chosen resolution). Runs on enable, when <see cref="GameSession.SettingsChanged"/> fires and when a scene loads (a new main camera).
    /// Notes: render scale and shadow distance are written into the active render pipeline asset; the asset's own values are remembered and put back on disable, and so are the quality level, V-Sync and frame limit, so playing in the Editor leaves the project as it was. Camera field of view and free look are applied by ChaseCameraControl.</remarks>
    public class SettingsApplier : MonoBehaviour
    {
        private static readonly int OutlineReduceId = Shader.PropertyToID("_SS_OutlineReduce");

        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset actions;
        [Tooltip("Optional global volume with a Colour Adjustments override; its post exposure is the Brightness setting.")]
        [SerializeField] private Volume brightnessVolume;
        [Tooltip("Off on the Boot scene's copy: it applies the window, bindings and volume only, and leaves the render pipeline to the UI scene's copy.")]
        [SerializeField] private bool applyGraphics = true;

        private struct PipelineValues { public float scale, shadowDistance; }
        private readonly Dictionary<UniversalRenderPipelineAsset, PipelineValues> _originals = new Dictionary<UniversalRenderPipelineAsset, PipelineValues>();
        private int _levelBefore = -1, _vSyncBefore, _frameRateBefore;
        private ColorAdjustments _exposure;

        private void OnEnable()
        {
            _levelBefore = QualitySettings.GetQualityLevel();
            _vSyncBefore = QualitySettings.vSyncCount;
            _frameRateBefore = Application.targetFrameRate;
            if (brightnessVolume != null) brightnessVolume.profile.TryGet(out _exposure);
            session.SettingsChanged += Apply;
            SceneManager.sceneLoaded += OnSceneLoaded;
            Apply(session.Settings);
        }

        private void OnDisable()
        {
            session.SettingsChanged -= Apply;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (applyGraphics) Shader.SetGlobalFloat(OutlineReduceId, 0f);
            foreach (var kv in _originals)
            {
                if (kv.Key == null) continue;
                kv.Key.renderScale = kv.Value.scale;
                kv.Key.shadowDistance = kv.Value.shadowDistance;
            }
            _originals.Clear();
            if (!Application.isEditor) return;
            if (_levelBefore >= 0 && QualitySettings.GetQualityLevel() != _levelBefore) QualitySettings.SetQualityLevel(_levelBefore, true);
            QualitySettings.vSyncCount = _vSyncBefore;
            Application.targetFrameRate = _frameRateBefore;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Apply(session.Settings);

        private void Apply(GameSettings s)
        {
            ApplyDisplay(s);
            if (applyGraphics)
            {
                ApplyGraphics(s);
                Shader.SetGlobalFloat(OutlineReduceId, 1f - s.outlineWidth);
            }
            else
            {
                QualitySettings.vSyncCount = s.vSync ? 1 : 0;
                Application.targetFrameRate = s.vSync || s.frameLimit <= 0 ? -1 : s.frameLimit;
            }
            AudioListener.volume = s.masterVolume;
            if (_exposure != null) _exposure.postExposure.Override(s.brightness);
            if (actions == null) return;
            actions.RemoveAllBindingOverrides();
            if (!string.IsNullOrEmpty(s.bindingOverrides)) actions.LoadBindingOverridesFromJson(s.bindingOverrides);
        }

        private static void ApplyDisplay(GameSettings s)
        {
            if (Application.isEditor) return;
            FullScreenMode mode = s.windowMode == WindowMode.Windowed ? FullScreenMode.Windowed
                : s.windowMode == WindowMode.Exclusive ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.FullScreenWindow;
            int width = s.resolutionWidth > 0 ? s.resolutionWidth : Display.main.systemWidth;
            int height = s.resolutionHeight > 0 ? s.resolutionHeight : Display.main.systemHeight;
            if (Screen.width != width || Screen.height != height || Screen.fullScreenMode != mode) Screen.SetResolution(width, height, mode);
        }

        private void ApplyGraphics(GameSettings s)
        {
            int level = GraphicsQualityLevels.IndexOf(s.graphics);
            if (level >= 0 && level != QualitySettings.GetQualityLevel()) QualitySettings.SetQualityLevel(level, true);
            // Changing the quality level resets V-Sync to the level's own value, so these come after it.
            QualitySettings.vSyncCount = s.vSync ? 1 : 0;
            Application.targetFrameRate = s.vSync || s.frameLimit <= 0 ? -1 : s.frameLimit;

            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline)
            {
                if (!_originals.TryGetValue(pipeline, out var own))
                {
                    own = new PipelineValues { scale = pipeline.renderScale, shadowDistance = pipeline.shadowDistance };
                    _originals[pipeline] = own;
                }
                pipeline.renderScale = s.renderScale;
                pipeline.shadowDistance = own.shadowDistance * GraphicsQualityLevels.ShadowShare(s.shadows);
            }

            var cam = Camera.main;
            if (cam == null) return;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = s.postProcessing;
            data.antialiasing = s.antiAliasing == AntiAliasingMode.SMAA ? AntialiasingMode.SubpixelMorphologicalAntiAliasing
                : s.antiAliasing == AntiAliasingMode.FXAA ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None;
        }
    }
}
