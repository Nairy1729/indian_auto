using AutoSim.Core.Events;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Vehicle
{
    /// <summary>
    /// Engine loop + one-shots (horn, brake squeak, suspension thump).
    /// Uses at most <see cref="MaxSources"/> AudioSources (1 dedicated engine + pooled one-shots).
    /// </summary>
    public sealed class VehicleAudio : MonoBehaviour
    {
        public const int MaxSources = 4;

        [SerializeField] VehicleTelemetry _telemetry;
        [SerializeField] VehicleSpec _spec;
        [SerializeField] VoidEventChannel _hornChannel;
        [SerializeField] WheelCollider _frontWheel;
        [SerializeField] WheelCollider _rearLeftWheel;
        [SerializeField] WheelCollider _rearRightWheel;

        [Header("Clips (optional — silent if missing)")]
        [SerializeField] AudioClip _engineLoop;
        [SerializeField] AudioClip _idleLoop;
        [SerializeField] AudioClip _hornOneShot;
        [SerializeField] AudioClip _brakeSqueak;
        [SerializeField] AudioClip _suspensionThump;

        [Header("Engine mapping")]
        [SerializeField] float _enginePitchIdle = 0.75f;
        [SerializeField] float _enginePitchMax = 1.45f;
        [SerializeField] float _engineVolumeIdle = 0.25f;
        [SerializeField] float _engineVolumeMax = 0.7f;

        [Header("One-shot thresholds")]
        [SerializeField] float _brakeSqueakMinSpeedKmh = 8f;
        [SerializeField] float _brakeSqueakMinBrake = 0.35f;
        [SerializeField] float _brakeSqueakCooldown = 0.6f;
        [SerializeField] float _suspensionThumpTravelDelta = 0.12f;
        [SerializeField] float _suspensionThumpCooldown = 0.25f;

        AudioSource _engineSource;
        readonly AudioSource[] _oneshotPool = new AudioSource[MaxSources - 1];
        float _brakeCooldown;
        float _thumpCooldown;
        float _prevTravelF = 1f;
        float _prevTravelL = 1f;
        float _prevTravelR = 1f;
        bool _useIdleClip;

        public void Configure(
            VehicleTelemetry telemetry,
            VehicleSpec spec,
            VoidEventChannel hornChannel,
            WheelCollider front,
            WheelCollider rearLeft,
            WheelCollider rearRight,
            AudioClip engineLoop = null,
            AudioClip idleLoop = null,
            AudioClip horn = null,
            AudioClip brake = null,
            AudioClip thump = null)
        {
            _telemetry = telemetry;
            _spec = spec;
            _hornChannel = hornChannel;
            _frontWheel = front;
            _rearLeftWheel = rearLeft;
            _rearRightWheel = rearRight;
            if (engineLoop != null) _engineLoop = engineLoop;
            if (idleLoop != null) _idleLoop = idleLoop;
            if (horn != null) _hornOneShot = horn;
            if (brake != null) _brakeSqueak = brake;
            if (thump != null) _suspensionThump = thump;
            EnsureSources();
        }

        void Awake() => EnsureSources();

        void OnEnable()
        {
            if (_hornChannel != null)
                _hornChannel.Raised += OnHorn;
        }

        void OnDisable()
        {
            if (_hornChannel != null)
                _hornChannel.Raised -= OnHorn;
        }

        void EnsureSources()
        {
            if (_engineSource == null)
                _engineSource = GetOrCreateSource("Audio_Engine", true);

            for (int i = 0; i < _oneshotPool.Length; i++)
            {
                if (_oneshotPool[i] == null)
                    _oneshotPool[i] = GetOrCreateSource($"Audio_OneShot_{i}", false);
            }
        }

        AudioSource GetOrCreateSource(string name, bool loop)
        {
            Transform existing = transform.Find(name);
            AudioSource src = existing != null
                ? existing.GetComponent<AudioSource>()
                : null;

            if (src == null)
            {
                var go = existing != null ? existing.gameObject : new GameObject(name);
                go.transform.SetParent(transform, false);
                go.name = name;
                src = go.GetComponent<AudioSource>() ?? go.AddComponent<AudioSource>();
            }

            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = 1f;
            src.rolloffMode = AudioRolloffMode.Linear;
            src.minDistance = 5f;
            src.maxDistance = 60f;
            src.dopplerLevel = 0f;
            return src;
        }

        void Update()
        {
            if (_telemetry == null)
                return;

            EnsureSources();
            UpdateEngine();
            UpdateBrakeSqueak();
            UpdateSuspensionThumps();

            _brakeCooldown = Mathf.Max(0f, _brakeCooldown - Time.deltaTime);
            _thumpCooldown = Mathf.Max(0f, _thumpCooldown - Time.deltaTime);
        }

        void UpdateEngine()
        {
            float idleRpm = _spec != null ? _spec.IdleEngineRpm : 900f;
            float maxRpm = _spec != null ? _spec.MaxEngineRpm : 4500f;
            float t = Mathf.InverseLerp(idleRpm, maxRpm, _telemetry.RpmEstimate);

            bool idle = _telemetry.SpeedKmh < 1.5f && _telemetry.Gear == VehicleGear.Neutral
                        || _telemetry.RpmEstimate <= idleRpm + 50f;

            AudioClip desired = idle && _idleLoop != null ? _idleLoop : _engineLoop;
            if (desired == null)
            {
                if (_engineSource.isPlaying)
                    _engineSource.Stop();
                return;
            }

            if (_engineSource.clip != desired || (!_engineSource.isPlaying))
            {
                _engineSource.clip = desired;
                _engineSource.loop = true;
                _engineSource.Play();
                _useIdleClip = desired == _idleLoop;
            }

            _engineSource.pitch = Mathf.Lerp(_enginePitchIdle, _enginePitchMax, t);
            _engineSource.volume = Mathf.Lerp(_engineVolumeIdle, _engineVolumeMax, idle && _useIdleClip ? 0.35f : t);
        }

        void UpdateBrakeSqueak()
        {
            if (_brakeSqueak == null || _brakeCooldown > 0f)
                return;

            if (_telemetry.BrakeAmount >= _brakeSqueakMinBrake &&
                _telemetry.SpeedKmh >= _brakeSqueakMinSpeedKmh)
            {
                PlayOneShot(_brakeSqueak, 0.55f);
                _brakeCooldown = _brakeSqueakCooldown;
            }
        }

        void UpdateSuspensionThumps()
        {
            if (_suspensionThump == null || _thumpCooldown > 0f)
                return;

            if (CheckThump(_frontWheel, ref _prevTravelF) ||
                CheckThump(_rearLeftWheel, ref _prevTravelL) ||
                CheckThump(_rearRightWheel, ref _prevTravelR))
            {
                PlayOneShot(_suspensionThump, 0.7f);
                _thumpCooldown = _suspensionThumpCooldown;
            }
        }

        bool CheckThump(WheelCollider wheel, ref float prevTravel)
        {
            if (wheel == null)
                return false;

            float travel = 1f;
            if (wheel.GetGroundHit(out WheelHit hit))
            {
                travel = (-wheel.transform.InverseTransformPoint(hit.point).y - wheel.radius) /
                         Mathf.Max(0.01f, wheel.suspensionDistance);
            }

            float delta = prevTravel - travel; // positive = compression spike
            prevTravel = travel;
            return delta >= _suspensionThumpTravelDelta;
        }

        void OnHorn()
        {
            AudioClip clip = _hornOneShot;
            if (_spec != null && GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
            {
                AudioClip variant = _spec.HornVariant(save.Data.Settings.HornVariantIndex);
                if (variant != null)
                    clip = variant;
            }

            if (clip != null)
                PlayOneShot(clip, 1f);
            GameServices.Radio?.Duck(0.6f);
        }

        void PlayOneShot(AudioClip clip, float volume)
        {
            if (clip == null)
                return;

            AudioSource src = GetFreeOneShot();
            if (src == null)
                return;

            src.pitch = 1f;
            src.volume = volume;
            src.PlayOneShot(clip, volume);
        }

        AudioSource GetFreeOneShot()
        {
            for (int i = 0; i < _oneshotPool.Length; i++)
            {
                if (_oneshotPool[i] != null && !_oneshotPool[i].isPlaying)
                    return _oneshotPool[i];
            }

            // Steal oldest pool slot if all busy (still capped at MaxSources total).
            return _oneshotPool.Length > 0 ? _oneshotPool[0] : null;
        }
    }
}
