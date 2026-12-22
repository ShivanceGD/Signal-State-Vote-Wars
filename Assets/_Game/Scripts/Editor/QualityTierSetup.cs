using SignalState.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SignalState.Editor
{
    /// <summary>Purpose: makes the Low and Medium graphics tiers (GDD §19.4): a render pipeline asset for each, copied from the PC one, and a quality level that uses it.</summary>
    /// <remarks>Usage: Tools > Signal State > Art > Set Up Quality Tiers. Safe to run again: existing assets and levels are kept and only their tier values are rewritten.
    /// Notes: every tier uses the PC renderer, so the ink edges and the toon look stay; tiers differ in render scale, anti-aliasing and shadows only. High is the existing "PC" level, untouched. The numbers are tech-art values that live in the assets; retune them there or here once the Minimum-spec machine has been measured.</remarks>
    public static class QualityTierSetup
    {
        private const string Folder = "Assets/Settings";
        private const string Source = Folder + "/PC_RPAsset.asset";

        private struct Tier { public string name; public float scale; public int msaa; public float shadowDistance; public int cascades; public int shadowRes; public int extraLights; public bool softShadows; }

        private static readonly Tier[] Tiers =
        {
            new Tier { name = "Low", scale = 0.8f, msaa = 1, shadowDistance = 90f, cascades = 2, shadowRes = 1024, extraLights = 2, softShadows = false },
            new Tier { name = "Medium", scale = 1f, msaa = 2, shadowDistance = 140f, cascades = 3, shadowRes = 2048, extraLights = 4, softShadows = true },
        };

        [MenuItem("Tools/Signal State/Art/Set Up Quality Tiers")]
        public static void SetUp()
        {
            var quality = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
            var levels = quality.FindProperty("m_QualitySettings");
            int pc = Find(levels, GraphicsQualityLevels.Names[(int)GraphicsQuality.High]);
            if (pc < 0) { Debug.LogError("[Quality] No quality level named PC."); return; }

            foreach (var tier in Tiers)
            {
                string path = $"{Folder}/PC_{tier.name}_RPAsset.asset";
                if (AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path) == null) AssetDatabase.CopyAsset(Source, path);
                var rp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
                rp.renderScale = tier.scale;
                rp.msaaSampleCount = tier.msaa;
                rp.shadowDistance = tier.shadowDistance;
                rp.shadowCascadeCount = tier.cascades;
                rp.maxAdditionalLightsCount = tier.extraLights;
                var so = new SerializedObject(rp);
                so.FindProperty("m_MainLightShadowmapResolution").intValue = tier.shadowRes;
                so.FindProperty("m_SoftShadowsSupported").boolValue = tier.softShadows;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(rp);

                int index = Find(levels, tier.name);
                if (index < 0)
                {
                    // A copy of the PC level, placed just before it so the list reads Low, Medium, PC.
                    pc = Find(levels, GraphicsQualityLevels.Names[(int)GraphicsQuality.High]);
                    levels.InsertArrayElementAtIndex(pc);                       // duplicates PC at pc and pc + 1
                    index = pc;
                    levels.GetArrayElementAtIndex(index).FindPropertyRelative("name").stringValue = tier.name;
                }
                levels.GetArrayElementAtIndex(index).FindPropertyRelative("customRenderPipeline").objectReferenceValue = rp;
            }
            // Inserting levels moved PC: keep it the level the Editor and every platform start on.
            pc = Find(levels, GraphicsQualityLevels.Names[(int)GraphicsQuality.High]);
            quality.FindProperty("m_CurrentQuality").intValue = pc;
            var perPlatform = quality.FindProperty("m_PerPlatformDefaultQuality");
            if (perPlatform != null)
                for (int i = 0; i < perPlatform.arraySize; i++)
                {
                    var entry = perPlatform.GetArrayElementAtIndex(i);
                    if (entry.FindPropertyRelative("first").stringValue == "Standalone") entry.FindPropertyRelative("second").intValue = pc;
                }
            quality.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            Debug.Log("[Quality] Tiers ready: " + string.Join(", ", QualitySettings.names));
        }

        private static int Find(SerializedProperty levels, string name)
        {
            for (int i = 0; i < levels.arraySize; i++)
                if (levels.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == name) return i;
            return -1;
        }
    }
}
