using SignalState.Core;
using SignalState.Simulation;
using UnityEditor;

namespace SignalState.Editor
{
    /// <summary>Purpose: creates one SimConfig asset per difficulty with the GDD defaults.</summary>
    /// <remarks>Usage: Tools > Signal State > Create Sim Config Assets. Existing assets are left alone (they may hold tuning).</remarks>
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
    }
}
