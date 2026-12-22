using SignalState.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SignalState.UI
{
    /// <summary>Purpose: applies player settings that live outside the UI: the graphics tier (quality level), ink outline width (shader global), saved key bindings and master volume.</summary>
    /// <remarks>Usage: one in the UI scene. Runs on enable and whenever <see cref="GameSession.SettingsChanged"/> fires.
    /// Notes: in the Editor the quality level is put back on disable, so playing does not change the project's current level.</remarks>
    public class SettingsApplier : MonoBehaviour
    {
        private static readonly int OutlineReduceId = Shader.PropertyToID("_SS_OutlineReduce");

        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset actions;

        private int _levelBefore = -1;

        private void OnEnable()
        {
            _levelBefore = QualitySettings.GetQualityLevel();
            session.SettingsChanged += Apply;
            Apply(session.Settings);
        }

        private void OnDisable()
        {
            session.SettingsChanged -= Apply;
            Shader.SetGlobalFloat(OutlineReduceId, 0f);
            if (Application.isEditor && _levelBefore >= 0 && QualitySettings.GetQualityLevel() != _levelBefore) QualitySettings.SetQualityLevel(_levelBefore, true);
        }

        private void Apply(GameSettings s)
        {
            int level = GraphicsQualityLevels.IndexOf(s.graphics);
            if (level >= 0 && level != QualitySettings.GetQualityLevel()) QualitySettings.SetQualityLevel(level, true);
            Shader.SetGlobalFloat(OutlineReduceId, 1f - s.outlineWidth);
            AudioListener.volume = s.masterVolume;
            if (actions == null) return;
            actions.RemoveAllBindingOverrides();
            if (!string.IsNullOrEmpty(s.bindingOverrides)) actions.LoadBindingOverridesFromJson(s.bindingOverrides);
        }
    }
}
