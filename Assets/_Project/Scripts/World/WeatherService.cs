using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using AutoSim.Core.Services;
using AutoSim.Core.World;
using UnityEngine;

namespace AutoSim.World
{
    /// <summary>Clear / Overcast / Rain. One pooled rain system follows a camera transform. Sets global _Wetness.</summary>
    public sealed class WeatherService : MonoBehaviour, IWeatherReadout
    {
        public static readonly int WetnessId = Shader.PropertyToID("_Wetness");

        [SerializeField] WeatherSettings _settings;
        [SerializeField] FloatEventChannel _wetnessChannel;
        [SerializeField] ParticleSystem _rain;
        [SerializeField] AudioSource _rainAudio;
        [SerializeField] Transform _follow;

        WeatherState _state = WeatherState.Clear;
        WeatherState _pending = WeatherState.Clear;
        float _wetness;
        float _targetWetness;
        float _stateTimer;
        bool _loggedMissingFollow;

        public WeatherState State => _state;
        public float Wetness => _wetness;
        public string ConditionKey => _state switch
        {
            WeatherState.Rain => "weather_rain",
            WeatherState.Overcast => "weather_overcast",
            _ => "weather_clear"
        };
        public float Wetness01 => Mathf.Clamp01(_wetness);

        public void Configure(
            WeatherSettings settings,
            FloatEventChannel wetnessChannel,
            ParticleSystem rain,
            AudioSource rainAudio,
            Transform follow)
        {
            _settings = settings;
            _wetnessChannel = wetnessChannel;
            _rain = rain;
            _rainAudio = rainAudio;
            _follow = follow;
        }

        public void SetFollow(Transform follow) => _follow = follow;

        void OnEnable()
        {
            GameServices.RegisterWeather(this);
            RollNextState(immediate: true);
        }

        void OnDisable()
        {
            if (GameServices.Weather == (IWeatherReadout)this)
                GameServices.RegisterWeather(null);
        }

        void Update()
        {
            if (_settings == null)
                return;

            _stateTimer -= Time.deltaTime;
            if (_stateTimer <= 0f)
                RollNextState(immediate: false);

            float speed = _settings.TransitionSeconds > 0.05f
                ? Time.deltaTime / _settings.TransitionSeconds
                : 1f;
            float previous = _wetness;
            _wetness = Mathf.MoveTowards(_wetness, _targetWetness, speed);
            Shader.SetGlobalFloat(WetnessId, _wetness);

            if (!Mathf.Approximately(previous, _wetness))
                _wetnessChannel?.Raise(_wetness);

            bool raining = _wetness > 0.35f;
            if (_rain != null)
            {
                if (raining && !_rain.isPlaying)
                    _rain.Play();
                if (!raining && _rain.isPlaying && _wetness < 0.05f)
                    _rain.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }

            if (_rainAudio != null)
            {
                _rainAudio.volume = Mathf.Clamp01(_wetness) * 0.55f;
                if (_wetness > 0.02f && !_rainAudio.isPlaying && _rainAudio.clip != null)
                    _rainAudio.Play();
                if (_wetness <= 0.02f && _rainAudio.isPlaying)
                    _rainAudio.Stop();
            }
        }

        void LateUpdate()
        {
            if (_follow == null)
            {
                if (!_loggedMissingFollow)
                {
                    _loggedMissingFollow = true;
                    Log.Warn("World", "WeatherService has no follow transform. Assign the gameplay camera.");
                }
                return;
            }

            if (_rain != null)
                _rain.transform.position = _follow.position + Vector3.up * 8f;
        }

        void RollNextState(bool immediate)
        {
            DayPhase phase = DayPhase.Day;
            if (GameServices.TryGetTimeOfDay(out ITimeOfDayService time))
                phase = time.Phase;

            Vector3 weights = _settings.WeightsFor(phase);
            _pending = Pick(weights);
            _state = _pending;
            _targetWetness = WetnessFor(_pending);
            if (immediate)
                _wetness = _targetWetness;

            float min = Mathf.Max(5f, _settings.MinDurationSeconds);
            float max = Mathf.Max(min, _settings.MaxDurationSeconds);
            _stateTimer = Random.Range(min, max);
        }

        float WetnessFor(WeatherState state)
        {
            switch (state)
            {
                case WeatherState.Overcast: return _settings.OvercastWetness;
                case WeatherState.Rain: return _settings.RainWetness;
                default: return _settings.ClearWetness;
            }
        }

        static WeatherState Pick(Vector3 rainOvercastClear)
        {
            float rain = Mathf.Max(0f, rainOvercastClear.x);
            float over = Mathf.Max(0f, rainOvercastClear.y);
            float clear = Mathf.Max(0f, rainOvercastClear.z);
            float sum = rain + over + clear;
            if (sum < 0.001f)
                return WeatherState.Clear;
            float roll = Random.value * sum;
            if (roll < rain)
                return WeatherState.Rain;
            if (roll < rain + over)
                return WeatherState.Overcast;
            return WeatherState.Clear;
        }
    }
}
