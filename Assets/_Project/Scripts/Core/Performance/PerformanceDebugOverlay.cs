#if AUTOSIM_LOGS
using UnityEngine;
using UnityEngine.Profiling;

namespace AutoSim.Core.Performance
{
    /// <summary>Development-build overlay. Stripped when AUTOSIM_LOGS is off.</summary>
    public sealed class PerformanceDebugOverlay : MonoBehaviour
    {
        float _fps = 60f;

        void Update()
        {
            float instant = Time.unscaledDeltaTime > 0.0001f ? 1f / Time.unscaledDeltaTime : 0f;
            _fps = Mathf.Lerp(_fps, instant, 0.1f);
        }

        void OnGUI()
        {
            float ms = Time.unscaledDeltaTime * 1000f;
            long bytes = Profiler.GetTotalAllocatedMemoryLong();
            var service = GetComponent<PerformanceService>();
            float scale = RenderScaleRouter.Current;
            string text =
                "FPS " + _fps.ToString("0") +
                "  ms " + ms.ToString("0.0") +
                "  scale " + scale.ToString("0.00") +
                "\ntraffic " + SimCounters.TrafficActive +
                "  peds " + SimCounters.PedestriansActive +
                "  pool " + PoolStats.Active + "/" + PoolStats.Inactive +
                "\nmem " + (bytes / (1024 * 1024)) + " MB" +
                (service != null ? "  therm " + service.ThermalStatus : "");
            GUI.Box(new Rect(8f, 8f, 360f, 72f), text);
        }
    }
}
#endif
