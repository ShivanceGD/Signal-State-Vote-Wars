using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace SignalState.Editor
{
    /// <summary>Purpose: writes Docs/ai/CODEMAP.md, a one-page map of every game script (types, public members, their doc summaries), so AIs don't have to open every file.</summary>
    /// <remarks>Usage: runs automatically after every script compile (domain reload); manual run via Tools > Signal State > Generate Code Map.
    /// Notes: source-text based (regex), so it also covers the jam scripts in Assembly-CSharp; only rewrites the file when its content changes (keeps git diffs clean); never edit CODEMAP.md by hand (AGENTS.md §8).</remarks>
    public static class CodeMapGenerator
    {
        private const string OutputRelative = "Docs/ai/CODEMAP.md";

        /// <summary>Purpose: folders and files scanned, relative to the project root. Third-party code is deliberately excluded.</summary>
        private static readonly string[] Roots =
        {
            "Assets/_Game/Scripts",
            "Assets/Scripts",
            "Assets/GameManager.cs",
            "Assets/Prefabs",
            "Assets/Tests",
        };

        private static readonly Regex TypeDecl = new Regex(
            @"^\s*(?:\[[^\]]*\]\s*)*(?<mods>(?:(?:public|internal|private|protected|static|abstract|sealed|partial|readonly)\s+)*)(?<kind>class|struct|interface|enum|record)\s+(?<name>\w+)(?<generic><[^>]+>)?(?:\s*:\s*(?<bases>[^{\r\n]+))?",
            RegexOptions.Compiled);

        private static readonly Regex PublicMember = new Regex(
            @"^\s*public\s+(?!class\b|struct\b|interface\b|enum\b|record\b)(?<sig>[^=;{]+?(?:\([^)]*\))?)\s*(?:\{|=>|;|=|$)",
            RegexOptions.Compiled);

        private static readonly Regex Namespace = new Regex(@"^\s*namespace\s+(?<ns>[\w.]+)", RegexOptions.Compiled);
        private static readonly Regex XmlTag = new Regex(@"<[^>]+>", RegexOptions.Compiled);

        /// <summary>Purpose: automatic run after every script compile and domain reload.</summary>
        /// <remarks>Notes: uses DidReloadScripts rather than EditorApplication.delayCall, which may not run while the Editor window is in the background. The output is outside Assets/, so writing it never triggers a reimport.</remarks>
        [UnityEditor.Callbacks.DidReloadScripts]
        private static void OnScriptsReloaded() => Generate(false);

        /// <summary>Purpose: manual trigger from the menu; logs the result.</summary>
        [MenuItem("Tools/Signal State/Generate Code Map")]
        public static void GenerateFromMenu() => Generate(true);

        /// <summary>Purpose: build the markdown and write it if it changed.</summary>
        /// <param name="log">Log a message even when nothing changed.</param>
        public static void Generate(bool log)
        {
            try
            {
                string projectRoot = Directory.GetParent(Application.dataPath).FullName;
                string content = Build(projectRoot);
                string outPath = Path.Combine(projectRoot, OutputRelative);
                Directory.CreateDirectory(Path.GetDirectoryName(outPath));

                string existing = File.Exists(outPath) ? File.ReadAllText(outPath) : null;
                if (existing == content)
                {
                    if (log) Debug.Log("[CodeMap] Up to date: " + OutputRelative);
                    return;
                }
                File.WriteAllText(outPath, content, new UTF8Encoding(false));
                Debug.Log("[CodeMap] Updated " + OutputRelative);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[CodeMap] Generation failed: " + e.Message);
            }
        }

        private static string Build(string projectRoot)
        {
            var files = new List<string>();
            foreach (string root in Roots)
            {
                string full = Path.Combine(projectRoot, root);
                if (File.Exists(full) && full.EndsWith(".cs")) files.Add(full);
                else if (Directory.Exists(full)) files.AddRange(Directory.GetFiles(full, "*.cs", SearchOption.AllDirectories));
            }

            var sb = new StringBuilder();
            sb.AppendLine("# Code map");
            sb.AppendLine();
            sb.AppendLine("> **Generated** by `CodeMapGenerator` after every compile. **Do not edit by hand.** Summaries come from `/// <summary>` comments (rules: AGENTS.md §7). Architecture and intent: [ARCHITECTURE.md](ARCHITECTURE.md).");
            sb.AppendLine();

            var grouped = files
                .Select(f => ToRelative(projectRoot, f))
                .OrderBy(p => p, StringComparer.Ordinal)
                .GroupBy(p => Path.GetDirectoryName(p).Replace('\\', '/'));

            int typeCount = 0;
            var body = new StringBuilder();
            foreach (var group in grouped)
            {
                body.AppendLine("## `" + group.Key + "/`");
                body.AppendLine();
                foreach (string rel in group)
                    typeCount += DescribeFile(Path.Combine(projectRoot, rel), rel, body);
            }

            sb.AppendLine($"{files.Count} files, {typeCount} types.");
            sb.AppendLine();
            sb.Append(body);
            return sb.ToString().Replace("\r\n", "\n");
        }

        private static int DescribeFile(string fullPath, string rel, StringBuilder sb)
        {
            string[] lines = File.ReadAllLines(fullPath);
            string ns = null;
            var pendingDoc = new List<string>();
            int braceDepth = 0;
            int typeDepth = -1;
            int types = 0;
            bool wroteFileHeader = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                string trimmed = line.Trim();

                if (trimmed.StartsWith("///"))
                {
                    pendingDoc.Add(trimmed.Substring(3).Trim());
                    continue;
                }

                var nsMatch = Namespace.Match(line);
                if (nsMatch.Success) ns = nsMatch.Groups["ns"].Value;

                var typeMatch = TypeDecl.Match(line);
                if (typeMatch.Success && !trimmed.StartsWith("//"))
                {
                    if (!wroteFileHeader)
                    {
                        sb.AppendLine("**" + Path.GetFileName(rel) + "**");
                        wroteFileHeader = true;
                    }
                    string kind = typeMatch.Groups["kind"].Value;
                    string name = typeMatch.Groups["name"].Value + typeMatch.Groups["generic"].Value;
                    string bases = typeMatch.Groups["bases"].Value.Trim().TrimEnd('{').Trim();
                    string fq = string.IsNullOrEmpty(ns) ? name : ns + "." + name;
                    string header = $"- `{kind} {fq}`" + (bases.Length > 0 ? $" : `{bases}`" : "");
                    string summary = Summarize(pendingDoc);
                    sb.AppendLine(summary.Length > 0 ? header + ": " + summary : header);
                    types++;
                    typeDepth = braceDepth;
                    pendingDoc.Clear();
                }
                else if (typeDepth >= 0 && braceDepth == typeDepth + 1)
                {
                    var member = PublicMember.Match(line);
                    if (member.Success && !trimmed.StartsWith("//"))
                    {
                        string sig = Regex.Replace(member.Groups["sig"].Value.Trim(), @"\s+", " ");
                        string summary = Summarize(pendingDoc);
                        sb.AppendLine("  - `" + sig + "`" + (summary.Length > 0 ? ": " + summary : ""));
                    }
                }

                if (!trimmed.StartsWith("[")) pendingDoc.Clear();
                braceDepth += Count(line, '{') - Count(line, '}');
            }

            if (wroteFileHeader) sb.AppendLine();
            return types;
        }

        /// <summary>Purpose: turn the collected /// lines into one short line (summary first, then a remarks "Usage:" if present).</summary>
        private static string Summarize(List<string> doc)
        {
            if (doc.Count == 0) return "";
            string joined = string.Join(" ", doc);
            string summary = ExtractTag(joined, "summary");
            if (summary.Length == 0) summary = ExtractTag(joined, "returns");
            summary = summary.Replace("Purpose:", "").Trim();
            if (summary.Length > 220) summary = summary.Substring(0, 217) + "...";
            return summary;
        }

        private static string ExtractTag(string text, string tag)
        {
            var m = Regex.Match(text, $"<{tag}[^>]*>(?<v>.*?)</{tag}>");
            if (!m.Success) return "";
            string v = XmlTag.Replace(m.Groups["v"].Value, "");
            return Regex.Replace(v, @"\s+", " ").Trim();
        }

        private static int Count(string s, char c)
        {
            int n = 0;
            bool inString = false;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '"' && (i == 0 || s[i - 1] != '\\')) inString = !inString;
                else if (!inString && s[i] == '\'')
                {
                    // Skip a char literal such as '{' or '\''.
                    int close = s.IndexOf('\'', i + (i + 1 < s.Length && s[i + 1] == '\\' ? 3 : 2));
                    if (close > i) i = close;
                }
                else if (!inString && s[i] == '/' && i + 1 < s.Length && s[i + 1] == '/') break;
                else if (!inString && s[i] == c) n++;
            }
            return n;
        }

        private static string ToRelative(string root, string full)
        {
            string rel = full.Substring(root.Length).TrimStart('\\', '/');
            return rel.Replace('\\', '/');
        }
    }
}
