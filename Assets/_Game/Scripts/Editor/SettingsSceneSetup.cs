using SignalState.Boat;
using SignalState.Core;
using SignalState.UI;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace SignalState.Editor
{
    /// <summary>Purpose: adds the objects the settings screen needs (GDD §18.3) to authored scenes: the title's settings panel (Boot), the brightness volume (UI) and the chase camera control (district).</summary>
    /// <remarks>Usage: the scene builders call <see cref="Boot"/>, <see cref="UI"/> and <see cref="District"/> on the scene they have open; Tools > Signal State > Set Up Settings Objects runs all three on the saved scenes without rebuilding them.
    /// Notes: every step is safe to repeat: it finds what is already there and only fills in what is missing. Results are saved into the scenes (AGENTS.md §6 rule 9).</remarks>
    public static class SettingsSceneSetup
    {
        private const string Scenes = "Assets/_Game/Scenes";
        private const string ProfilePath = "Assets/_Game/Art/PostFX/PP_Settings.asset";
        private const string VolumeName = "SettingsVolume";

        private static GameSession Session => AssetDatabase.LoadAssetAtPath<GameSession>(HouseholdAuthoring.SessionPath);
        private static InputActionAsset Actions => AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");

        [MenuItem("Tools/Signal State/Set Up Settings Objects")]
        public static void RunOnSavedScenes()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string previous = SceneManager.GetActiveScene().path;
            foreach (string name in new[] { "Boot", "UI", "District_FishersReach" })
            {
                var scene = EditorSceneManager.OpenScene($"{Scenes}/{name}.unity", OpenSceneMode.Single);
                if (name == "Boot") Boot(); else if (name == "UI") UI(); else District();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
        }

        /// <summary>Purpose: the title screen gets its own settings panel and a display-only applier.</summary>
        public static void Boot()
        {
            var title = Object.FindFirstObjectByType<TitleMenu>();
            if (title == null) { Debug.LogError("[Settings] No TitleMenu in the open scene"); return; }
            var go = title.gameObject;
            var panel = go.GetComponent<SettingsPanel>();
            if (panel == null) panel = go.AddComponent<SettingsPanel>();
            Set(panel, "document", go.GetComponent<UIDocument>()); Set(panel, "session", Session); Set(panel, "actions", Actions); Set(panel, "inGame", false);
            var applier = go.GetComponent<SettingsApplier>();
            if (applier == null) applier = go.AddComponent<SettingsApplier>();
            Set(applier, "session", Session); Set(applier, "actions", Actions); Set(applier, "applyGraphics", false);
            Set(title, "settings", panel);
        }

        /// <summary>Purpose: a global volume whose post exposure is the Brightness setting, linked on the UI scene's applier.</summary>
        public static void UI()
        {
            var applier = Object.FindFirstObjectByType<SettingsApplier>();
            if (applier == null) { Debug.LogError("[Settings] No SettingsApplier in the open scene"); return; }
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
                var colour = profile.Add<ColorAdjustments>(false);
                colour.postExposure.Override(0f);
                AssetDatabase.AddObjectToAsset(colour, profile);
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
            }
            var go = GameObject.Find(VolumeName);
            if (go == null) go = new GameObject(VolumeName);
            var volume = go.GetComponent<Volume>();
            if (volume == null) volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 100f;
            volume.sharedProfile = profile;
            Set(applier, "brightnessVolume", volume);
        }

        /// <summary>Purpose: the sea chase camera gets the control that applies field of view, distance and free look.</summary>
        public static void District()
        {
            var chase = GameObject.Find("CM_Chase");
            if (chase == null) { Debug.LogError("[Settings] No CM_Chase in the open scene"); return; }
            var control = chase.GetComponent<ChaseCameraControl>();
            if (control == null) control = chase.AddComponent<ChaseCameraControl>();
            Set(control, "session", Session); Set(control, "actions", Actions);
            Set(control, "chaseCamera", chase.GetComponent<CinemachineCamera>()); Set(control, "follow", chase.GetComponent<CinemachineFollow>());
        }

        private static void Set(Object target, string field, object value)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            if (p == null) { Debug.LogError($"[Settings] {target.GetType().Name}.{field} not found"); return; }
            if (value is Object o) p.objectReferenceValue = o; else if (value is bool b) p.boolValue = b;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
