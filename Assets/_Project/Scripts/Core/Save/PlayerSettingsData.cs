using System;

namespace AutoSim.Core.Save
{
    [Serializable]
    public sealed class PlayerSettingsData
    {
        /// <summary>0 = Low, 1 = Medium, 2 = High (maps to QualitySettings levels when available).</summary>
        public int GraphicsQuality = 1;

        /// <summary>30 or 60.</summary>
        public int TargetFps = 60;

        /// <summary>0 = Buttons, 1 = Wheel, 2 = Tilt.</summary>
        public int ControlScheme;

        public float SteeringSensitivity = 1f;
        public float MusicVolume = 1f;
        public float SfxVolume = 1f;

        /// <summary>0 = Chase, 1 = Hood, 2 = Orbit.</summary>
        public int CameraDefault;

        public bool HapticsEnabled = true;
        public int RadioStationIndex;
        public int HornVariantIndex;
        public float DriverRating = 3.5f;
        public int DeclineStreak;

        /// <summary>0 = English, 1 = Hindi.</summary>
        public int Locale;

        [UnityEngine.Range(0f, 1f)] public float SteeringAssist;
        public float TiltDeadZone = 0.12f;
        public float TiltSensitivity = 1.6f;
        public float TiltCalibration;
        public float UiScale = 1f;
        public bool DeviceTierApplied;
        public int DetectedDeviceTier = 1;
        public bool QualityOverridden;

        public bool ColourBlindSafe;
        public bool SubtitlesEnabled = true;

        public bool ConsentCompleted;
        public bool AnalyticsEnabled;
        public bool PersonalisedAds;
        public bool AgeConfirmed;
        public bool RemoveAds;
        public bool RepairWaitWaived;

        public float PaintR = 0.85f;
        public float PaintG = 0.72f;
        public float PaintB = 0.15f;
        public int DecalSetIndex;

        public ControlLayoutEntry[] LayoutButtons = System.Array.Empty<ControlLayoutEntry>();
        public ControlLayoutEntry[] LayoutWheel = System.Array.Empty<ControlLayoutEntry>();
        public ControlLayoutEntry[] LayoutTilt = System.Array.Empty<ControlLayoutEntry>();

        public PlayerSettingsData Clone()
        {
            return new PlayerSettingsData
            {
                GraphicsQuality = GraphicsQuality,
                TargetFps = TargetFps,
                ControlScheme = ControlScheme,
                SteeringSensitivity = SteeringSensitivity,
                MusicVolume = MusicVolume,
                SfxVolume = SfxVolume,
                CameraDefault = CameraDefault,
                HapticsEnabled = HapticsEnabled,
                RadioStationIndex = RadioStationIndex,
                HornVariantIndex = HornVariantIndex,
                DriverRating = DriverRating < 1f ? 3.5f : DriverRating,
                DeclineStreak = DeclineStreak,
                Locale = Locale,
                SteeringAssist = SteeringAssist,
                TiltDeadZone = TiltDeadZone < 0.01f ? 0.12f : TiltDeadZone,
                TiltSensitivity = TiltSensitivity < 0.1f ? 1.6f : TiltSensitivity,
                TiltCalibration = TiltCalibration,
                UiScale = UiScale < 0.5f ? 1f : UiScale,
                DeviceTierApplied = DeviceTierApplied,
                DetectedDeviceTier = DetectedDeviceTier,
                QualityOverridden = QualityOverridden,
                ColourBlindSafe = ColourBlindSafe,
                SubtitlesEnabled = SubtitlesEnabled,
                ConsentCompleted = ConsentCompleted,
                AnalyticsEnabled = AnalyticsEnabled,
                PersonalisedAds = PersonalisedAds,
                AgeConfirmed = AgeConfirmed,
                RemoveAds = RemoveAds,
                RepairWaitWaived = RepairWaitWaived,
                PaintR = PaintR,
                PaintG = PaintG,
                PaintB = PaintB,
                DecalSetIndex = DecalSetIndex,
                LayoutButtons = LayoutButtons,
                LayoutWheel = LayoutWheel,
                LayoutTilt = LayoutTilt
            };
        }
    }

    [System.Serializable]
    public sealed class ControlLayoutEntry
    {
        public string Id;
        public float AnchoredX;
        public float AnchoredY;
        public float Scale = 1f;
    }
}
