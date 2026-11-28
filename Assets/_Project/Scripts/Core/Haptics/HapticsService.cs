using AutoSim.Core.Events;
using AutoSim.Core.Haptics;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Core.Haptics
{
    /// <summary>Consumes HapticEventChannel. Strength maps to light / medium / heavy.</summary>
    public sealed class HapticsService : MonoBehaviour, IHapticsPlayer
    {
        [SerializeField] HapticEventChannel _channel;
        [SerializeField] bool _enabled = true;

        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }

        public void Configure(HapticEventChannel channel) => _channel = channel;

        void OnEnable()
        {
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                _enabled = save.Data.Settings.HapticsEnabled;
            GameServices.RegisterHaptics(this);
            if (_channel != null)
                _channel.Raised += OnHaptic;
        }

        void OnDisable()
        {
            if (_channel != null)
                _channel.Raised -= OnHaptic;
            if (GameServices.Haptics == (IHapticsPlayer)this)
                GameServices.RegisterHaptics(null);
        }

        void OnHaptic(float strength01)
        {
            if (!_enabled)
                return;
            HapticPattern pattern = strength01 < 0.34f
                ? HapticPattern.Light
                : strength01 < 0.67f ? HapticPattern.Medium : HapticPattern.Heavy;
            Play(pattern);
        }

        public void Play(HapticPattern pattern)
        {
            if (!_enabled)
                return;

            // Input.AndroidVibration lives in AutoSim.Input — call through a tiny relay registered there.
            HapticsRouter.Play(pattern);
        }
    }

    /// <summary>Set by AutoSim.Input at startup so Core does not reference Input.</summary>
    public static class HapticsRouter
    {
        public static System.Action<HapticPattern> PlayImpl;

        public static void Play(HapticPattern pattern) => PlayImpl?.Invoke(pattern);
    }
}
