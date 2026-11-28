using System.IO;
using System.Text;
using AutoSim.Core.Performance;
using AutoSim.World;
using UnityEditor;
using UnityEngine;

namespace AutoSim.Editor.Optimisation
{
    public static class M10AuditMenu
    {
        [MenuItem("Tools/AutoSim/Optimisation/Add Performance Service To Open Scene", priority = 39)]
        public static void AddService()
        {
            if (Object.FindAnyObjectByType<PerformanceService>() == null)
            {
                var go = new GameObject("PerformanceService");
                go.AddComponent<PerformanceService>();
#if AUTOSIM_LOGS
                go.AddComponent<PerformanceDebugOverlay>();
#endif
            }

            if (Object.FindAnyObjectByType<UrpRenderScaleApplier>() == null)
                new GameObject("UrpRenderScale").AddComponent<UrpRenderScaleApplier>();

            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
            Debug.Log("[AutoSim] PerformanceService + URP scale applier ensured (UNVERIFIED). Save the scene.");
        }

        [MenuItem("Tools/AutoSim/Optimisation/Audit M10", priority = 50)]
        public static void Audit()
        {
            var report = new StringBuilder();
            report.AppendLine("[AutoSim] M10 static self-audit");
            int issues = 0;
            string[] required =
            {
                "Assets/_Project/Scripts/Core/Performance/PerformanceService.cs",
                "Assets/_Project/Scripts/Core/Performance/DeviceTierDetector.cs",
                "Assets/_Project/Scripts/Core/Performance/AndroidThermalStatus.cs",
                "Assets/_Project/Scripts/Editor/Optimisation/BudgetValidator.cs",
                "Assets/_Project/Scripts/Editor/Optimisation/ImportAudits.cs",
                "Assets/_Project/Scripts/Editor/Optimisation/BuildSizeReport.cs"
            };
            for (int i = 0; i < required.Length; i++)
            {
                if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), required[i])))
                {
                    report.AppendLine("Missing " + required[i]);
                    issues++;
                }
            }

            string scripts = Path.Combine(Directory.GetCurrentDirectory(), "Assets/_Project/Scripts");
            bool sawTraffic = false, sawPeds = false, sawVehicle = false, sawHud = false, sawSave = false;
            foreach (string file in Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories))
            {
                string text = File.ReadAllText(file);
                if (text.Contains("AutoSim.Traffic.Think")) sawTraffic = true;
                if (text.Contains("AutoSim.Pedestrians.Think")) sawPeds = true;
                if (text.Contains("AutoSim.Vehicle.FixedUpdate")) sawVehicle = true;
                if (text.Contains("AutoSim.UI.HudBinder")) sawHud = true;
                if (text.Contains("AutoSim.Save")) sawSave = true;
                if (file.Contains("PerformanceService.cs") && text.Contains("new ") && text.Contains("void Update()"))
                {
                    report.AppendLine("PerformanceService.Update should stay allocation-free.");
                    issues++;
                }
            }

            if (!sawTraffic || !sawPeds || !sawVehicle || !sawHud || !sawSave)
            {
                report.AppendLine("ProfilerMarker missing on a hot path.");
                issues++;
            }

            report.AppendLine(issues == 0 ? "Markers, thermal wrapper, and audit menus are present." : issues + " issue(s).");
            Debug.Log(report.ToString());
        }
    }
}
