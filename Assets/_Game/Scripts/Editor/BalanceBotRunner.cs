using System.IO;
using System.Text;
using SignalState.Simulation;
using UnityEditor;
using UnityEngine;

namespace SignalState.Editor
{
    /// <summary>Purpose: runs the balance bot from the Editor and writes Docs/reports/BALANCE_REPORT.md.</summary>
    /// <remarks>Usage: Tools > Signal State > Run Balance Bot. Takes a minute or two (several hundred full campaigns).</remarks>
    public static class BalanceBotRunner
    {
        public const int RunsPerStrategy = 20;
        public const string ReportPath = "Docs/reports/BALANCE_REPORT.md";

        [MenuItem("Tools/Signal State/Run Balance Bot")]
        public static void RunFromMenu() => Run(RunsPerStrategy);

        /// <returns>The report text (also written to disk).</returns>
        public static string Run(int runs)
        {
            var strategies = BalanceBot.DefaultStrategies();
            var sb = new StringBuilder();
            sb.AppendLine("# Balance bot report");
            sb.AppendLine();
            sb.AppendLine("> **Generated** by Tools > Signal State > Run Balance Bot (`BalanceBot`). The bot abstracts the real-time day (reach, capture risk, evidence found on foot: see `BotOptions`), so this tests system balance, not player skill. Win = 11+ of 21 seats (GDD §4.1).");
            sb.AppendLine();
            var scenarios = new (Difficulty d, int lost, string title)[]
            {
                (Difficulty.Campaign, 9, "Campaign, typical gambit losses"),
                (Difficulty.Campaign, 15, "Campaign, heavy gambit losses (GDD §10.4: must stay winnable)"),
                (Difficulty.Story, 5, "Story"),
                (Difficulty.Hardline, 12, "Hardline"),
            };
            int i = 0;
            foreach (var sc in scenarios)
            {
                EditorUtility.DisplayProgressBar("Balance bot", sc.title, (float)i++ / scenarios.Length);
                var options = new BotOptions { difficulty = sc.d, daysLostToGambits = sc.lost };
                var all = BalanceBot.RunAll(strategies, runs, 1000, options);
                sb.Append(BalanceBot.ToMarkdown(strategies, all, options, sc.title));
            }
            EditorUtility.ClearProgressBar();
            string root = Directory.GetParent(Application.dataPath).FullName;
            string path = Path.Combine(root, ReportPath);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string text = sb.ToString().Replace("\r\n", "\n");
            File.WriteAllText(path, text, new UTF8Encoding(false));
            Debug.Log("[BalanceBot] Report written to " + ReportPath);
            return text;
        }
    }
}
