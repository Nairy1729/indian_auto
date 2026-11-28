using System.Collections;
using System.Collections.Generic;
using System.IO;
using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.Networking;

namespace AutoSim.World
{
    /// <summary>Station playlist plus a user folder station. UI talks to IRadioService only.</summary>
    public sealed class RadioService : MonoBehaviour, IRadioService
    {
        [SerializeField] RadioStation[] _stations;
        [SerializeField] HornPulseEventChannel _hornPulse;
        [SerializeField] DamageEventChannel _damage;

        AudioSource _source;
        readonly List<AudioClip> _userClips = new List<AudioClip>(8);
        int _stationIndex;
        int _clipIndex;
        bool _off;
        float _duckUntil;
        float _baseVolume = 0.6f;

        public string CurrentStationName
        {
            get
            {
                if (_off)
                    return "Off";
                RadioStation station = Current;
                return station != null ? station.StationName : "Radio";
            }
        }

        public bool IsPlaying => !_off && _source != null && _source.isPlaying;

        RadioStation Current =>
            _stations != null && _stations.Length > 0
                ? _stations[Mathf.Clamp(_stationIndex, 0, _stations.Length - 1)]
                : null;

        void Awake()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.loop = false;
            _source.spatialBlend = 0f;
        }

        void OnEnable()
        {
            GameServices.RegisterRadio(this);
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
            {
                _stationIndex = save.Data.Settings.RadioStationIndex;
                _baseVolume = save.Data.Settings.MusicVolume;
                if (_stationIndex < 0)
                {
                    _off = true;
                    _stationIndex = 0;
                }
            }

            if (_hornPulse != null)
                _hornPulse.Raised += OnHorn;
            if (_damage != null)
                _damage.Raised += OnDamage;
            StartCoroutine(Boot());
        }

        void OnDisable()
        {
            if (_hornPulse != null)
                _hornPulse.Raised -= OnHorn;
            if (_damage != null)
                _damage.Raised -= OnDamage;
            if (GameServices.Radio == (IRadioService)this)
                GameServices.RegisterRadio(null);
        }

        IEnumerator Boot()
        {
            yield return LoadUserMusic();
            if (!_off)
                PlayCurrent();
        }

        public void Next()
        {
            if (_stations == null || _stations.Length == 0)
                return;
            _off = false;
            _stationIndex = (_stationIndex + 1) % _stations.Length;
            _clipIndex = 0;
            Persist();
            PlayCurrent();
        }

        public void Previous()
        {
            if (_stations == null || _stations.Length == 0)
                return;
            _off = false;
            _stationIndex--;
            if (_stationIndex < 0)
                _stationIndex = _stations.Length - 1;
            _clipIndex = 0;
            Persist();
            PlayCurrent();
        }

        public void ToggleOff()
        {
            _off = !_off;
            if (_off)
                _source.Stop();
            else
                PlayCurrent();
            Persist();
        }

        public void Duck(float seconds)
        {
            _duckUntil = Time.unscaledTime + Mathf.Max(0.05f, seconds);
        }

        void OnHorn(Vector3 _) => Duck(0.55f);

        void OnDamage(float amount)
        {
            if (amount > 0.01f)
                Duck(0.8f);
        }

        void Update()
        {
            if (_source == null)
                return;
            float ducked = Time.unscaledTime < _duckUntil ? 0.15f : 1f;
            _source.volume = _baseVolume * ducked;
            if (_off || _source.isPlaying)
                return;
            AdvanceClip();
        }

        void PlayCurrent()
        {
            if (_source == null || _off)
                return;
            AudioClip clip = ResolveClip(playJingle: true);
            if (clip == null)
            {
                _source.Stop();
                Log.Info("World", $"Radio '{CurrentStationName}' has no clips yet.");
                return;
            }

            _source.clip = clip;
            _source.Play();
        }

        void AdvanceClip()
        {
            _clipIndex++;
            AudioClip clip = ResolveClip(playJingle: false);
            if (clip == null)
                return;
            _source.clip = clip;
            _source.Play();
        }

        AudioClip ResolveClip(bool playJingle)
        {
            RadioStation station = Current;
            if (station == null)
                return null;
            if (playJingle && _clipIndex == 0 && station.Jingle != null)
                return station.Jingle;
            if (station.ScanUserMusicFolder)
            {
                if (_userClips.Count == 0)
                    return null;
                _clipIndex = Mathf.Clamp(_clipIndex, 0, _userClips.Count);
                if (_clipIndex >= _userClips.Count)
                    _clipIndex = 0;
                return _userClips[_clipIndex];
            }

            if (station.Clips == null || station.Clips.Length == 0)
                return null;
            if (_clipIndex >= station.Clips.Length)
                _clipIndex = 0;
            return station.Clips[_clipIndex];
        }

        IEnumerator LoadUserMusic()
        {
            string dir = Path.Combine(Application.persistentDataPath, "Music");
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            string[] files;
            try
            {
                files = Directory.GetFiles(dir);
            }
            catch (IOException)
            {
                yield break;
            }

            for (int i = 0; i < files.Length; i++)
            {
                string path = files[i];
                string ext = Path.GetExtension(path).ToLowerInvariant();
                AudioType type;
                if (ext == ".ogg")
                    type = AudioType.OGGVORBIS;
                else if (ext == ".mp3")
                    type = AudioType.MPEG;
                else
                    continue;

                string uri = new System.Uri(path).AbsoluteUri;
                using UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(uri, type);
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Log.Warn("World", $"Radio skipped {path}: {request.error}");
                    continue;
                }

                AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
                if (clip != null)
                    _userClips.Add(clip);
            }

            Log.Info("World", $"My Music loaded {_userClips.Count} file(s) from {dir}");
        }

        void Persist()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            save.Data.Settings.RadioStationIndex = _off ? -1 : _stationIndex;
            save.Save();
        }
    }
}