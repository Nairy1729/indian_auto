using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Core.Performance
{
    /// <summary>
    /// 5 s frame-time windows. Steps quality down after 10 s over target, back after 30 s of headroom.
    /// Does not change driving, missions, or AI.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public sealed class PerformanceService : MonoBehaviour
    {
        const float WindowSeconds = 5f;
        const float PressureSeconds = 10f;
        const float HeadroomSeconds = 30f;
        const float PressureFactor = 1.2f;
        const float ScaleStep = 0.05f;
        const float ScaleFloor = 0.7f;
        const float ShadowFloor = 20f;
        const float ShadowStep = 10f;

        float _windowTime;
        float _windowMs;
        int _windowFrames;
        float _pressure;
        float _headroom;
        float _renderScale = 1f;
        float _shadowDistance = 50f;
        float _shadowBaseline = 50f;
        int _savedFps = 60;
        bool _mirrorsCut;
        bool _minimapCut;
        bool _thermal;
        float _thermalTimer;
        int _thermalStatus;

        public float AverageFrameMs { get; private set; }
        public int ThermalStatus => _thermalStatus;
        public DeviceTier Tier { get; private set; }

        void Awake()
        {
            DeviceTierDetector.ApplyIfNeeded();
            Tier = (DeviceTier)Mathf.Clamp(ReadTier(), 0, 2);
            _shadowBaseline = Mathf.Min(50f, QualitySettings.shadowDistance > 1f ? QualitySettings.shadowDistance : 50f);
            _shadowDistance = _shadowBaseline;
            QualitySettings.shadowDistance = _shadowDistance;
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                _savedFps = save.Data.Settings.TargetFps == 30 ? 30 : 60;
            RenderScaleRouter.Set(_renderScale);
        }

        void OnDestroy()
        {
            QualitySettings.shadowDistance = _shadowBaseline;
            RenderScaleRouter.Set(1f);
            PerformanceGuards.MirrorsEnabled = true;
            PerformanceGuards.MinimapEnabled = true;
        }

        void Update()
        {
            float ms = Time.unscaledDeltaTime * 1000f;
            _windowMs += ms;
            _windowFrames++;
            _windowTime += Time.unscaledDeltaTime;
            if (_windowTime >= WindowSeconds)
                CloseWindow();

            _thermalTimer += Time.unscaledDeltaTime;
            if (_thermalTimer >= 2f)
            {
                _thermalTimer = 0f;
                ApplyThermal(AndroidThermalStatus.Read());
            }
        }

        void CloseWindow()
        {
            AverageFrameMs = _windowFrames > 0 ? _windowMs / _windowFrames : 0f;
            float target = _savedFps <= 30 ? 33.4f : 16.7f;
            if (_thermal)
                target = 33.4f;

            if (AverageFrameMs > target * PressureFactor)
            {
                _pressure += _windowTime;
                _headroom = 0f;
                if (_pressure >= PressureSeconds)
                {
                    _pressure = 0f;
                    StepDown();
                }
            }
            else if (AverageFrameMs <= target && AverageFrameMs > 0.01f)
            {
                _headroom += _windowTime;
                _pressure = 0f;
                if (_headroom >= HeadroomSeconds)
                {
                    _headroom = 0f;
                    StepUp();
                }
            }
            else
            {
                _pressure = 0f;
            }

            _windowTime = 0f;
            _windowMs = 0f;
            _windowFrames = 0;
        }

        void StepDown()
        {
            if (Tier == DeviceTier.Low)
            {
                if (_shadowDistance > ShadowFloor + 0.5f)
                {
                    _shadowDistance = Mathf.Max(ShadowFloor, _shadowDistance - ShadowStep);
                    QualitySettings.shadowDistance = _shadowDistance;
                    return;
                }

                if (!_mirrorsCut)
                {
                    _mirrorsCut = true;
                    PerformanceGuards.MirrorsEnabled = false;
                    return;
                }

                if (!_minimapCut)
                {
                    _minimapCut = true;
                    PerformanceGuards.MinimapEnabled = false;
                    return;
                }
            }

            if (_renderScale > ScaleFloor + 0.001f)
            {
                _renderScale = Mathf.Max(ScaleFloor, _renderScale - ScaleStep);
                RenderScaleRouter.Set(_renderScale);
            }
        }

        void StepUp()
        {
            if (_renderScale < 0.999f)
            {
                _renderScale = Mathf.Min(1f, _renderScale + ScaleStep);
                RenderScaleRouter.Set(_renderScale);
                return;
            }

            if (Tier != DeviceTier.Low)
                return;

            if (_minimapCut)
            {
                _minimapCut = false;
                PerformanceGuards.MinimapEnabled = true;
                return;
            }

            if (_mirrorsCut && !_thermal)
            {
                _mirrorsCut = false;
                PerformanceGuards.MirrorsEnabled = true;
                return;
            }

            if (_shadowDistance < _shadowBaseline - 0.5f)
            {
                _shadowDistance = Mathf.Min(_shadowBaseline, _shadowDistance + ShadowStep);
                QualitySettings.shadowDistance = _shadowDistance;
            }
        }

        void ApplyThermal(int status)
        {
            _thermalStatus = status;
            bool severe = status >= AndroidThermalStatus.Severe;
            if (severe && !_thermal)
            {
                _thermal = true;
                Application.targetFrameRate = 30;
                PerformanceGuards.MirrorsEnabled = false;
            }
            else if (!severe && _thermal)
            {
                _thermal = false;
                Application.targetFrameRate = _savedFps;
                PerformanceGuards.MirrorsEnabled = !_mirrorsCut;
            }
        }

        static int ReadTier()
        {
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                return save.Data.Settings.DetectedDeviceTier;
            return (int)DeviceTier.Medium;
        }
    }
}
