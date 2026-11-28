using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Core.Events
{
    public sealed class DamageEventLogger : MonoBehaviour
    {
        [SerializeField] DamageEventChannel _channel;

        public void Configure(DamageEventChannel channel) => _channel = channel;

        void OnEnable()
        {
            if (_channel != null)
                _channel.Raised += OnRaised;
        }

        void OnDisable()
        {
            if (_channel != null)
                _channel.Raised -= OnRaised;
        }

        void OnRaised(float damage) => Log.Info("Damage", $"Damage → {damage:0.0}");
    }
}
