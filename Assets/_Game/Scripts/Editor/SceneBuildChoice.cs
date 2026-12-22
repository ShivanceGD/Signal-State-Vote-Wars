using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace SignalState.Editor
{
    /// <summary>Purpose: decides which generated scenes a builder run may write, so a rebuild never wipes hand edits by accident.</summary>
    /// <remarks>Usage: the scene builders call <see cref="Ask"/> from their menu items, and <see cref="Missing"/> or <see cref="All"/> from scripts (no dialog).
    /// Notes: a generated scene is replaced whole when it is rebuilt; anything edited by hand in it is lost. Scenes left out of the set are not opened or changed.</remarks>
    public static class SceneBuildChoice
    {
        public const string Scenes = "Assets/_Game/Scenes";

        public static bool Exists(string scene) => File.Exists($"{Scenes}/{scene}.unity");

        /// <returns>The scenes of the list that are not on disk yet.</returns>
        public static HashSet<string> Missing(IEnumerable<string> scenes)
        {
            var set = new HashSet<string>();
            foreach (string s in scenes) if (!Exists(s)) set.Add(s);
            return set;
        }

        public static HashSet<string> All(IEnumerable<string> scenes) => new HashSet<string>(scenes);

        /// <summary>Purpose: ask the user what a full build may write.</summary>
        /// <param name="build">The scenes to build: the missing ones, or all of them.</param>
        /// <param name="rebuildPrefabs">True when generated prefabs and materials may be overwritten too.</param>
        /// <returns>False if the user cancelled.</returns>
        public static bool Ask(IReadOnlyList<string> scenes, out HashSet<string> build, out bool rebuildPrefabs)
        {
            build = Missing(scenes);
            rebuildPrefabs = build.Count == scenes.Count;
            if (rebuildPrefabs) return true; // a fresh project: nothing to lose
            int choice = EditorUtility.DisplayDialogComplex("Build scenes",
                build.Count == 0
                    ? "Every generated scene already exists.\n\nRebuilding replaces the scenes, prefabs and materials with freshly generated ones. Anything edited by hand in them is lost."
                    : $"{build.Count} scene(s) are missing: {string.Join(", ", build)}.\n\nBuild only those, or rebuild everything? Rebuilding everything replaces the existing scenes, prefabs and materials; anything edited by hand in them is lost.",
                build.Count == 0 ? "Do nothing" : "Build the missing ones", "Cancel", "Rebuild everything");
            if (choice == 1) return false;
            if (choice == 2) { build = All(scenes); rebuildPrefabs = true; }
            return true;
        }

        /// <returns>True if the user agreed to replace one scene.</returns>
        public static bool ConfirmOne(string scene) =>
            !Exists(scene) || EditorUtility.DisplayDialog("Rebuild " + scene, $"This replaces {scene} with a freshly generated scene. Anything edited by hand in it is lost.", "Rebuild", "Cancel");
    }
}
