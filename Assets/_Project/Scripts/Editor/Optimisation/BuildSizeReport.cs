using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AutoSim.Editor.Optimisation
{
    public sealed class BuildSizeReport : IPostprocessBuildWithReport
    {
        public int callbackOrder => 80;

        public void OnPostprocessBuild(BuildReport report)
        {
            var body = new StringBuilder();
            body.AppendLine("# AutoSim build report");
            body.AppendLine();
            body.AppendLine("UNVERIFIED until the human checks the player build.");
            body.AppendLine();
            if (report != null)
            {
                BuildSummary summary = report.summary;
                body.AppendLine("| Field | Value |");
                body.AppendLine("|---|---|");
                body.AppendLine("| Result | " + summary.result + " |");
                body.AppendLine("| Output | " + summary.outputPath + " |");
                body.AppendLine("| Total bytes | " + summary.totalSize + " |");
                body.AppendLine("| Platform | " + summary.platform + " |");
                body.AppendLine();
            }

            body.AppendLine("## Editor.log");
            body.AppendLine();
            body.AppendLine(ReadLogTail());

            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "../docs/build_report.md"));
            File.WriteAllText(path, body.ToString());
            Debug.Log("[AutoSim] docs/build_report.md written (UNVERIFIED).");
        }

        static string ReadLogTail()
        {
            string log = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Unity", "Editor", "Editor.log");
            if (!File.Exists(log))
                return "_Editor.log not found at " + log + "_";

            string text;
            using (var stream = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                long start = Math.Max(0, stream.Length - 200000);
                stream.Seek(start, SeekOrigin.Begin);
                using var reader = new StreamReader(stream);
                text = reader.ReadToEnd();
            }

            int index = text.LastIndexOf("Build Report", StringComparison.Ordinal);
            if (index < 0)
                index = text.LastIndexOf("Used Assets and files", StringComparison.Ordinal);
            if (index < 0)
                return "_No Build Report section in the last 200 KB of Editor.log._";
            return "```\n" + text.Substring(index) + "\n```";
        }
    }
}
