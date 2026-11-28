using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Core.Performance
{
    /// <summary>First-launch quality pick from RAM, GPU name, and core count. A Settings change sticks.</summary>
    public static class DeviceTierDetector
    {
        public static DeviceTier Detect()
        {
            int ram = SystemInfo.systemMemorySize;
            int cores = SystemInfo.processorCount;
            string gpu = (SystemInfo.graphicsDeviceName ?? string.Empty).ToLowerInvariant();

            bool lowGpu = Contains(gpu, "mali-4") || Contains(gpu, "mali-t") || Contains(gpu, "mali-g31")
                || Contains(gpu, "mali-g51") || Contains(gpu, "mali-g52") || Contains(gpu, "powervr")
                || Contains(gpu, "adreno (tm) 5") || Contains(gpu, "adreno 5") || Contains(gpu, "adreno (tm) 61")
                || Contains(gpu, "adreno 61");
            bool highGpu = Contains(gpu, "adreno (tm) 7") || Contains(gpu, "adreno 7") || Contains(gpu, "adreno 8")
                || Contains(gpu, "mali-g7") || Contains(gpu, "mali-g710") || Contains(gpu, "immortalis")
                || Contains(gpu, "xclipse");

            if (lowGpu || ram <= 2800 || cores <= 4)
                return DeviceTier.Low;
            if (highGpu && ram >= 5500 && cores >= 6)
                return DeviceTier.High;
            if (ram >= 7500 && cores >= 8)
                return DeviceTier.High;
            return DeviceTier.Medium;
        }

        public static void ApplyIfNeeded()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;

            PlayerSettingsData settings = save.Data.Settings;
            int detected = (int)Detect();
            bool changed = settings.DetectedDeviceTier != detected;
            settings.DetectedDeviceTier = detected;
            if (!settings.DeviceTierApplied && !settings.QualityOverridden)
            {
                settings.GraphicsQuality = detected;
                settings.DeviceTierApplied = true;
                changed = true;
            }

            if (changed)
                save.Save();
        }

        static bool Contains(string haystack, string needle) =>
            haystack.IndexOf(needle, System.StringComparison.Ordinal) >= 0;
    }
}
