using System;

namespace AutoSim.Core.Performance
{
    /// <summary>Runtime switches read by the mirror and minimap. Default on.</summary>
    public static class PerformanceGuards
    {
        public static bool MirrorsEnabled = true;
        public static bool MinimapEnabled = true;
    }

    /// <summary>World applies this to the URP asset so Core does not reference the pipeline package.</summary>
    public static class RenderScaleRouter
    {
        public static float Current = 1f;
        public static Action<float> Apply;

        public static void Set(float scale)
        {
            Current = scale;
            Apply?.Invoke(scale);
        }
    }
}
