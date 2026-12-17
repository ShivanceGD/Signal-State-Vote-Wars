using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SignalState.Narrative;
using UnityEditor;
using UnityEngine;

namespace SignalState.Editor
{
    /// <summary>Purpose: links generated or recorded audio files to the game: cue clips by file name into AudioCues.asset, voice lines by key into VoiceLines.asset, and sets import settings per kind.</summary>
    /// <remarks>Usage: Tools > Signal State > Audio > Link Audio after adding files. Music/SFX/Ambience: the file name is the cue id (e.g. Music/tea_duel.mp3 → "tea_duel"). Voice: VO/&lt;Voice&gt;/VO_&lt;Voice&gt;_&lt;key&gt;.mp3 (key from Tools/audio/vo_manifest.json).
    /// Notes: keeps entries whose files are missing; only fills or replaces clips. Scenes are not touched (components look clips up in these assets).</remarks>
    public static class AudioLinker
    {
        public const string AudioRoot = "Assets/_Game/Audio";
        public const string CuesPath = "Assets/_Game/Data/Story/AudioCues.asset";
        public const string VoicesPath = "Assets/_Game/Data/Story/VoiceLines.asset";
        private static readonly Regex VoFile = new Regex(@"^VO_(?<voice>[A-Za-z]+)_(?<key>[0-9a-f]{12})$");

        [MenuItem("Tools/Signal State/Audio/Link Audio")]
        public static string LinkAll()
        {
            AssetDatabase.Refresh();
            int cues = LinkCues(), lines = LinkVoices();
            AssetDatabase.SaveAssets();
            string msg = $"[Audio] Linked {cues} cue clips and {lines} voice lines.";
            Debug.Log(msg);
            return msg;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a != null) return a;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            a = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(a, path);
            return a;
        }

        private static IEnumerable<string> AudioFiles(string folder)
        {
            if (!AssetDatabase.IsValidFolder(folder)) yield break;
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { folder }))
                yield return AssetDatabase.GUIDToAssetPath(guid);
        }

        private static void Import(string path, AudioClipLoadType load, bool stream)
        {
            var imp = AssetImporter.GetAtPath(path) as AudioImporter;
            if (imp == null) return;
            var s = imp.defaultSampleSettings;
            if (s.loadType == load && imp.forceToMono == !stream) return;
            s.loadType = load;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = stream ? 0.7f : 0.6f;
            imp.defaultSampleSettings = s;
            imp.forceToMono = !stream; // voice and effects are mono; music and ambience keep stereo
            imp.SaveAndReimport();
        }

        private static int LinkCues()
        {
            var lib = LoadOrCreate<AudioCueLibrary>(CuesPath);
            var so = new SerializedObject(lib);
            var arr = so.FindProperty("cues");
            int linked = 0;
            foreach (var (folder, volume, load, stream) in new[]
            {
                ("Music", 0.8f, AudioClipLoadType.Streaming, true),
                ("Ambience", 0.7f, AudioClipLoadType.CompressedInMemory, true),
                ("SFX", 1f, AudioClipLoadType.DecompressOnLoad, false),
            })
            {
                foreach (var path in AudioFiles($"{AudioRoot}/{folder}"))
                {
                    Import(path, load, stream);
                    string id = Path.GetFileNameWithoutExtension(path);
                    var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                    SerializedProperty e = null;
                    for (int i = 0; i < arr.arraySize; i++)
                        if (arr.GetArrayElementAtIndex(i).FindPropertyRelative("id").stringValue == id) { e = arr.GetArrayElementAtIndex(i); break; }
                    if (e == null)
                    {
                        arr.arraySize++;
                        e = arr.GetArrayElementAtIndex(arr.arraySize - 1);
                        e.FindPropertyRelative("id").stringValue = id;
                        e.FindPropertyRelative("volume").floatValue = volume;
                    }
                    if (e.FindPropertyRelative("volume").floatValue <= 0f) e.FindPropertyRelative("volume").floatValue = volume;
                    e.FindPropertyRelative("clip").objectReferenceValue = clip;
                    linked++;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(lib);
            return linked;
        }

        private static int LinkVoices()
        {
            var lib = LoadOrCreate<VoiceLibrary>(VoicesPath);
            var lines = new List<VoiceLibrary.Line>();
            foreach (var path in AudioFiles($"{AudioRoot}/VO"))
            {
                var m = VoFile.Match(Path.GetFileNameWithoutExtension(path));
                if (!m.Success) continue; // e.g. the voice design samples
                Import(path, AudioClipLoadType.CompressedInMemory, false);
                lines.Add(new VoiceLibrary.Line { key = m.Groups["key"].Value, voice = m.Groups["voice"].Value, clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path) });
            }
            lines.Sort((a, b) => string.CompareOrdinal(a.voice + a.key, b.voice + b.key));
            lib.SetLines(lines.ToArray());
            EditorUtility.SetDirty(lib);
            return lines.Count;
        }
    }
}
