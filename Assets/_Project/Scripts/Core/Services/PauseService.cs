using System;
using AutoSim.Core.Logging;
using UnityEngine;
using UnityEngine.Audio;

namespace AutoSim.Core.Services
{
    /// <summary>
    /// Pauses simulation (timeScale), optionally swaps AudioMixer snapshot, blocks vehicle input.
    /// </summary>
    public sealed class PauseService : MonoBehaviour, IPauseService
    {
        [SerializeField] AudioMixerSnapshot _pausedSnapshot;
        [SerializeField] AudioMixerSnapshot _gameplaySnapshot;
        [SerializeField] float _snapshotTransitionSeconds = 0.05f;

        float _timeScaleBeforePause = 1f;
        bool _paused;

        public bool IsPaused => _paused;
        public bool InputBlocked => _paused;

        public event Action<bool> PauseChanged;

        public void Configure(AudioMixerSnapshot paused, AudioMixerSnapshot gameplay, float transition = 0.05f)
        {
            _pausedSnapshot = paused;
            _gameplaySnapshot = gameplay;
            _snapshotTransitionSeconds = transition;
        }

        public void Pause()
        {
            if (_paused)
                return;

            _timeScaleBeforePause = Time.timeScale > 0.001f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
            _paused = true;
            TryTransition(_pausedSnapshot);
            PauseChanged?.Invoke(true);
            Log.Info("Pause", "Paused.");
        }

        public void Resume()
        {
            if (!_paused)
                return;

            Time.timeScale = _timeScaleBeforePause > 0.001f ? _timeScaleBeforePause : 1f;
            _paused = false;
            TryTransition(_gameplaySnapshot);
            PauseChanged?.Invoke(false);
            Log.Info("Pause", "Resumed.");
        }

        public void Toggle()
        {
            if (_paused)
                Resume();
            else
                Pause();
        }

        void TryTransition(AudioMixerSnapshot snapshot)
        {
            if (snapshot == null)
                return;
            snapshot.TransitionTo(_snapshotTransitionSeconds);
        }

        void OnDestroy()
        {
            if (_paused)
            {
                Time.timeScale = 1f;
                _paused = false;
            }
        }
    }
}
