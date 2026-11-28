using AutoSim.Core.Logging;
using AutoSim.Core.Services;
using AutoSim.Core.World;
using UnityEngine;

namespace AutoSim.World
{
    /// <summary>At most two zone loops crossfade. One-shots come from the library SO (silence clips are valid).</summary>
    public sealed class AmbienceService : MonoBehaviour
    {
        [SerializeField] AmbienceLibrary _library;

        AudioSource _loopA;
        AudioSource _loopB;
        AudioSource _oneShot;
        AmbienceZone _primary;
        AmbienceZone _secondary;
        float _blend;
        float _oneShotTimer;
        bool _built;

        public void Configure(AmbienceLibrary library) => _library = library;

        public static void NotifyEnter(AmbienceZone zone)
        {
            Instance?.Enter(zone);
        }

        public static void NotifyExit(AmbienceZone zone)
        {
            Instance?.Exit(zone);
        }

        static AmbienceService Instance { get; set; }

        void OnEnable()
        {
            Instance = this;
            EnsureSources();
        }

        void OnDisable()
        {
            if (Instance == this)
                Instance = null;
        }

        void EnsureSources()
        {
            if (_built)
                return;
            _loopA = CreateSource("Ambience_LoopA", true);
            _loopB = CreateSource("Ambience_LoopB", true);
            _oneShot = CreateSource("Ambience_OneShot", false);
            _built = true;
        }

        AudioSource CreateSource(string name, bool loop)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = 0f;
            src.dopplerLevel = 0f;
            return src;
        }

        void Enter(AmbienceZone zone)
        {
            if (zone == null)
                return;
            if (_primary == null)
                _primary = zone;
            else if (_secondary == null && zone != _primary)
                _secondary = zone;
            else
                _primary = zone;
        }

        void Exit(AmbienceZone zone)
        {
            if (zone == _primary)
            {
                _primary = _secondary;
                _secondary = null;
            }
            else if (zone == _secondary)
            {
                _secondary = null;
            }
        }

        void Update()
        {
            if (_library == null)
                return;

            EnsureSources();
            bool night = false;
            if (GameServices.TryGetTimeOfDay(out ITimeOfDayService time))
                night = time.Phase == DayPhase.Night;

            DriveLoop(_loopA, _primary, night, 1f - _blend);
            DriveLoop(_loopB, _secondary, night, _secondary != null ? _blend : 0f);
            _blend = Mathf.MoveTowards(_blend, _secondary != null ? 1f : 0f, Time.deltaTime / Mathf.Max(0.1f, _library.CrossfadeSeconds));

            TickOneShot(night);
        }

        void DriveLoop(AudioSource source, AmbienceZone zone, bool night, float weight)
        {
            if (source == null)
                return;

            if (zone == null || weight <= 0.01f)
            {
                source.volume = 0f;
                return;
            }

            AmbienceBed bed = _library.BedFor(zone.Kind);
            if (bed == null)
            {
                source.volume = 0f;
                return;
            }

            AudioClip clip = FestivalService.AmbienceOverrideClip;
            if (clip == null)
                clip = night ? bed.NightLoop : bed.DayLoop;
            if (clip == null)
                clip = night ? bed.DayLoop : bed.NightLoop;

            if (clip == null)
            {
                source.volume = 0f;
                return;
            }

            if (source.clip != clip)
            {
                source.clip = clip;
                source.Play();
            }

            source.volume = _library.LoopVolume * Mathf.Clamp01(weight);
        }

        void TickOneShot(bool night)
        {
            _oneShotTimer -= Time.deltaTime;
            if (_oneShotTimer > 0f || _primary == null || _oneShot == null)
                return;

            AmbienceBed bed = _library.BedFor(_primary.Kind);
            if (bed == null || bed.OneShots == null || bed.OneShots.Length == 0)
            {
                _oneShotTimer = _library.OneShotMaxSeconds;
                return;
            }

            AudioClip clip = bed.OneShots[Random.Range(0, bed.OneShots.Length)];
            if (clip != null)
                _oneShot.PlayOneShot(clip, _library.OneShotVolume);

            _oneShotTimer = Random.Range(_library.OneShotMinSeconds, Mathf.Max(_library.OneShotMinSeconds, _library.OneShotMaxSeconds));
            if (night)
                _oneShotTimer *= 1.4f;
        }

        void Awake()
        {
            if (_library == null)
                Log.Info("World", "AmbienceService has no library yet — assign SO_World_Ambience.");
        }
    }
}
