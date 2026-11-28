using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using AutoSim.Core.Services;
using AutoSim.Core.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace AutoSim.World
{
    /// <summary>
    /// 24-hour clock driving the scene's single directional light, fog, skybox instance, and day/night volume weights.
    /// Never creates or enables a second realtime light.
    /// </summary>
    public sealed class TimeOfDayService : MonoBehaviour, ITimeOfDayService
    {
        [SerializeField] WorldSettings _settings;
        [SerializeField] Light _sun;
        [SerializeField] FloatEventChannel _hourChannel;
        [SerializeField] DayPhaseEventChannel _phaseChannel;
        [SerializeField] Volume _dayVolume;
        [SerializeField] Volume _nightVolume;

        float _hour;
        DayPhase _phase;
        float _hourNotifyTimer;
        Material _skyInstance;
        bool _usingNightSky;
        float _nightWeight;

        public float Hour => _hour;
        public DayPhase Phase => _phase;
        public float NormalizedDay => _hour / 24f;

        public void Configure(
            WorldSettings settings,
            Light sun,
            FloatEventChannel hourChannel,
            DayPhaseEventChannel phaseChannel,
            Volume dayVolume,
            Volume nightVolume)
        {
            _settings = settings;
            _sun = sun;
            _hourChannel = hourChannel;
            _phaseChannel = phaseChannel;
            if (dayVolume != null)
                _dayVolume = dayVolume;
            if (nightVolume != null)
                _nightVolume = nightVolume;
        }

        void OnEnable()
        {
            if (_settings != null)
                _hour = Mathf.Repeat(_settings.StartHour, 24f);
            _phase = PhaseForHour(_hour);
            GameServices.RegisterTimeOfDay(this);
            EnsureSkyInstance();
            ApplyVisuals(force: true);
            _hourChannel?.Raise(_hour);
            _phaseChannel?.Raise(_phase);
        }

        void OnDisable()
        {
            if (GameServices.TimeOfDay == (ITimeOfDayService)this)
                GameServices.RegisterTimeOfDay(null);
        }

        void Update()
        {
            if (_settings == null)
                return;

            float length = Mathf.Max(60f, _settings.DayLengthSeconds);
            _hour = Mathf.Repeat(_hour + (24f / length) * Time.deltaTime, 24f);

            DayPhase next = PhaseForHour(_hour);
            if (next != _phase)
            {
                _phase = next;
                _phaseChannel?.Raise(_phase);
            }

            _hourNotifyTimer += Time.deltaTime;
            if (_hourNotifyTimer >= 0.25f)
            {
                _hourNotifyTimer = 0f;
                _hourChannel?.Raise(_hour);
            }

            ApplyVisuals(force: false);
        }

        public static DayPhase PhaseForHour(float hour)
        {
            if (hour >= 5f && hour < 7f) return DayPhase.Dawn;
            if (hour >= 7f && hour < 17f) return DayPhase.Day;
            if (hour >= 17f && hour < 19.5f) return DayPhase.Dusk;
            return DayPhase.Night;
        }

        void EnsureSkyInstance()
        {
            if (_skyInstance != null || _settings == null)
                return;

            Material source = _settings.DaySkybox != null ? _settings.DaySkybox : RenderSettings.skybox;
            if (source == null)
                return;

            _skyInstance = new Material(source);
            RenderSettings.skybox = _skyInstance;
        }

        void ApplyVisuals(bool force)
        {
            float n = NormalizedDay;
            bool night = _phase == DayPhase.Night;

            if (_sun != null)
            {
                if (_sun.type != LightType.Directional)
                    Log.Warn("World", "TimeOfDay sun is not directional — refusing to add lights. Assign the scene directional.");

                float yaw = n * 360f;
                float pitch = Mathf.Lerp(-10f, 170f, n);
                _sun.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
                if (_settings.SunColour != null)
                    _sun.color = _settings.SunColour.Evaluate(n);
                if (_settings.SunIntensity != null)
                    _sun.intensity = _settings.SunIntensity.Evaluate(n);
                _sun.shadows = LightShadows.Soft;
            }

            if (_settings.AmbientColour != null)
            {
                RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = _settings.AmbientColour.Evaluate(n);
            }

            RenderSettings.fog = true;
            if (_settings.FogColour != null)
                RenderSettings.fogColor = _settings.FogColour.Evaluate(n);
            if (_settings.FogDensity != null)
            {
                RenderSettings.fogMode = FogMode.Exponential;
                RenderSettings.fogDensity = _settings.FogDensity.Evaluate(n);
            }

            SwapSky(night);
            if (_skyInstance != null && _settings.SkyExposure != null &&
                !string.IsNullOrEmpty(_settings.SkyExposureProperty) &&
                _skyInstance.HasProperty(_settings.SkyExposureProperty))
            {
                _skyInstance.SetFloat(_settings.SkyExposureProperty, _settings.SkyExposure.Evaluate(n));
            }

            float targetNight = night || _phase == DayPhase.Dusk ? (_phase == DayPhase.Night ? 1f : 0.45f) : 0f;
            if (_phase == DayPhase.Dawn)
                targetNight = 0.35f;
            float blend = _settings.VolumeBlendSeconds > 0.01f
                ? Time.deltaTime / _settings.VolumeBlendSeconds
                : 1f;
            if (force)
                _nightWeight = targetNight;
            else
                _nightWeight = Mathf.MoveTowards(_nightWeight, targetNight, blend);

            if (_dayVolume != null)
                _dayVolume.weight = 1f - _nightWeight;
            if (_nightVolume != null)
                _nightVolume.weight = _nightWeight;
        }

        void SwapSky(bool night)
        {
            if (_settings == null || _skyInstance == null)
                return;
            if (night == _usingNightSky)
                return;

            Material source = night ? _settings.NightSkybox : _settings.DaySkybox;
            if (source == null)
                return;

            _skyInstance.shader = source.shader;
            _skyInstance.CopyPropertiesFromMaterial(source);
            _usingNightSky = night;
        }
    }
}
