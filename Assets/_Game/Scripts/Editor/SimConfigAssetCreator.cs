using SignalState.Core;
using SignalState.Simulation;
using UnityEditor;

namespace SignalState.Editor
{
    /// <summary>Purpose: creates one SimConfig asset per difficulty with the GDD defaults.</summary>
    /// <remarks>Usage: Tools > Signal State > Create Sim Config Assets. Existing assets are left alone (they may hold tuning); <see cref="ResetAll"/> overwrites them.</remarks>
    public static class SimConfigAssetCreator
    {
        public const string Folder = "Assets/_Game/Data/Config";

        [MenuItem("Tools/Signal State/Create Sim Config Assets")]
        public static void CreateAll()
        {
            System.IO.Directory.CreateDirectory(Folder);
            AssetDatabase.Refresh();
            foreach (Difficulty d in System.Enum.GetValues(typeof(Difficulty)))
            {
                string path = $"{Folder}/SimConfig_{d}.asset";
                if (AssetDatabase.LoadAssetAtPath<SimConfigAsset>(path) != null) continue;
                var asset = UnityEngine.ScriptableObject.CreateInstance<SimConfigAsset>();
                asset.ResetTo(d);
                AssetDatabase.CreateAsset(asset, path);
            }
            AssetDatabase.SaveAssets();
        }

        public const string TuningPath = Folder + "/GameplayTuning.asset";

        /// <summary>Purpose: make sure the real-time tuning asset exists and the session asset points at it.</summary>
        /// <remarks>Usage: called by the scene builders. An existing asset keeps its values.</remarks>
        public static GameplayTuning LinkTuning(GameSession session)
        {
            System.IO.Directory.CreateDirectory(Folder);
            var tuning = AssetDatabase.LoadAssetAtPath<GameplayTuning>(TuningPath);
            if (tuning == null)
            {
                tuning = UnityEngine.ScriptableObject.CreateInstance<GameplayTuning>();
                AssetDatabase.CreateAsset(tuning, TuningPath);
            }
            if (session != null)
            {
                var so = new SerializedObject(session);
                var p = so.FindProperty("tuning");
                if (p.objectReferenceValue != tuning) { p.objectReferenceValue = tuning; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(session); }
            }
            return tuning;
        }

        /// <summary>Purpose: write the C# defaults (the GDD's numbers) into every SimConfig asset, discarding any tuning in them.</summary>
        /// <remarks>Usage: Tools > Signal State > Reset Sim Config Assets to GDD Defaults, after a rule change in <see cref="SimConfig"/>. The EditMode test ConfigAssets_MatchTheCodeDefaults fails until the two agree.</remarks>
        [MenuItem("Tools/Signal State/Reset Sim Config Assets to GDD Defaults")]
        public static void ResetAll()
        {
            CreateAll();
            foreach (Difficulty d in System.Enum.GetValues(typeof(Difficulty)))
            {
                var asset = AssetDatabase.LoadAssetAtPath<SimConfigAsset>($"{Folder}/SimConfig_{d}.asset");
                if (asset == null) continue;
                asset.ResetTo(d);
                EditorUtility.SetDirty(asset);
            }
            AssetDatabase.SaveAssets();
        }
    }
}
