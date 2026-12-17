using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SignalState.Editor
{
    /// <summary>Purpose: compiles the Ink story (SignalState.ink and its INCLUDEs) to SignalState.json, which the StoryDirector plays.</summary>
    /// <remarks>Usage: Tools > Signal State > Compile Story after editing any .ink file (the scene builder also runs it). Errors and warnings go to the console with file and line.
    /// Notes: uses the Ink compiler directly so it does not depend on the Ink package's auto-compile setting.</remarks>
    public static class StoryCompiler
    {
        public const string InkFolder = "Assets/_Game/Narrative/Ink";
        public const string MasterFile = "SignalState.ink";
        public const string JsonPath = InkFolder + "/SignalState.json";

        [MenuItem("Tools/Signal State/Compile Story")]
        public static bool Compile()
        {
            string dir = Path.GetFullPath(InkFolder);
            string cwd = Directory.GetCurrentDirectory();
            var errors = new List<string>();
            Ink.Runtime.Story story;
            try
            {
                // The Ink compiler resolves INCLUDEs against the working directory.
                Directory.SetCurrentDirectory(dir);
                var options = new Ink.Compiler.Options
                {
                    sourceFilename = MasterFile,
                    countAllVisits = true, // the beat scheduler reads knot visit counts to know what has played
                    errorHandler = (message, type) => { if (type != Ink.ErrorType.Author) errors.Add($"{type}: {message}"); },
                };
                story = new Ink.Compiler(File.ReadAllText(MasterFile), options).Compile();
            }
            finally { Directory.SetCurrentDirectory(cwd); }

            foreach (var e in errors) { if (e.StartsWith("Error")) Debug.LogError("[Ink] " + e); else Debug.LogWarning("[Ink] " + e); }
            if (story == null) { Debug.LogError("[Ink] The story did not compile; SignalState.json was not updated."); return false; }
            File.WriteAllText(Path.GetFullPath(JsonPath), story.ToJson());
            AssetDatabase.ImportAsset(JsonPath);
            Debug.Log($"[Ink] Compiled {MasterFile} → {JsonPath} ({errors.Count} warnings).");
            return true;
        }
    }
}
