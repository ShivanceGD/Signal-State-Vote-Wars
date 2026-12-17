using SignalState.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SignalState.UI
{
    /// <summary>Purpose: applies player settings that live outside the UI: ink outline width (shader global), saved key bindings and master volume.</summary>
    /// <remarks>Usage: one in the UI scene. Runs on enable and whenever <see cref="GameSession.SettingsChanged"/> fires.</remarks>
    public class SettingsApplier : MonoBehaviour
    {
        private static readonly int OutlineReduceId = Shader.PropertyToID("_SS_OutlineReduce");

        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset actions;

        private void OnEnable()
        {
            session.SettingsChanged += Apply;
            Apply(session.Settings);
        }

        private void OnDisable()
        {
            session.SettingsChanged -= Apply;
            Shader.SetGlobalFloat(OutlineReduceId, 0f);
        }

        private void Apply(GameSettings s)
        {
            Shader.SetGlobalFloat(OutlineReduceId, 1f - s.outlineWidth);
            AudioListener.volume = s.masterVolume;
            if (actions == null) return;
            actions.RemoveAllBindingOverrides();
            if (!string.IsNullOrEmpty(s.bindingOverrides)) actions.LoadBindingOverridesFromJson(s.bindingOverrides);
        }
    }
}
