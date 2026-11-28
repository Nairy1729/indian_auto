using UnityEngine;

namespace AutoSim.World
{
    [System.Serializable]
    public struct FestivalWindow
    {
        public string Id;
        public int StartMonth;
        public int StartDay;
        public int EndMonth;
        public int EndDay;
        public FestivalDecorationSet Set;

        public bool Contains(System.DateTime date)
        {
            int day = date.Month * 100 + date.Day;
            int start = StartMonth * 100 + StartDay;
            int end = EndMonth * 100 + EndDay;
            if (start <= end)
                return day >= start && day <= end;
            return day >= start || day <= end;
        }
    }

    [CreateAssetMenu(menuName = "AutoSim/World/World Settings", fileName = "SO_World_Settings")]
    public sealed class WorldSettings : ScriptableObject
    {
        [Tooltip("Real seconds for a full 24-hour cycle. Default 20 minutes.")]
        public float DayLengthSeconds = 1200f;

        [Range(0f, 24f)] public float StartHour = 8f;

        [Header("Sun (the single directional light)")]
        public Gradient SunColour = DefaultSun();
        public AnimationCurve SunIntensity = DefaultIntensity();
        public Gradient AmbientColour = DefaultAmbient();

        [Header("Fog")]
        public Gradient FogColour = DefaultFog();
        public AnimationCurve FogDensity = DefaultFogDensity();

        [Header("Sky")]
        public Material DaySkybox;
        public Material NightSkybox;
        [Tooltip("Applied to a runtime skybox instance. Does not edit the source material asset.")]
        public AnimationCurve SkyExposure = AnimationCurve.Linear(0f, 0.35f, 1f, 1.15f);
        public string SkyExposureProperty = "_Exposure";

        [Header("Volumes")]
        [Range(0.05f, 2f)] public float VolumeBlendSeconds = 0.75f;

        [Header("Festivals")]
        public FestivalWindow[] Festivals;

        static Gradient DefaultSun()
        {
            var g = new Gradient();
            g.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.25f, 0.3f, 0.55f), 0f),
                    new GradientColorKey(new Color(1f, 0.55f, 0.35f), 0.25f),
                    new GradientColorKey(new Color(1f, 0.96f, 0.9f), 0.5f),
                    new GradientColorKey(new Color(1f, 0.45f, 0.25f), 0.75f),
                    new GradientColorKey(new Color(0.2f, 0.25f, 0.45f), 1f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }

        static Gradient DefaultAmbient()
        {
            var g = new Gradient();
            g.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.05f, 0.06f, 0.1f), 0f),
                    new GradientColorKey(new Color(0.45f, 0.4f, 0.35f), 0.3f),
                    new GradientColorKey(new Color(0.55f, 0.58f, 0.62f), 0.5f),
                    new GradientColorKey(new Color(0.4f, 0.28f, 0.22f), 0.75f),
                    new GradientColorKey(new Color(0.04f, 0.05f, 0.08f), 1f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }

        static Gradient DefaultFog()
        {
            var g = new Gradient();
            g.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.08f, 0.09f, 0.12f), 0f),
                    new GradientColorKey(new Color(0.75f, 0.7f, 0.65f), 0.5f),
                    new GradientColorKey(new Color(0.08f, 0.09f, 0.12f), 1f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }

        static AnimationCurve DefaultIntensity() =>
            new AnimationCurve(
                new Keyframe(0f, 0.05f),
                new Keyframe(0.22f, 0.35f),
                new Keyframe(0.5f, 1.15f),
                new Keyframe(0.78f, 0.35f),
                new Keyframe(1f, 0.05f));

        static AnimationCurve DefaultFogDensity() =>
            new AnimationCurve(
                new Keyframe(0f, 0.012f),
                new Keyframe(0.5f, 0.004f),
                new Keyframe(1f, 0.014f));
    }
}
