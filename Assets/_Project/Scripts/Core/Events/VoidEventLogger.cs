using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Core.Events
{
    /// <summary>Dev helper: logs when a void channel raises.</summary>
    public sealed class VoidEventLogger : MonoBehaviour
    {
        [SerializeField] VoidEventChannel _channel;
        [SerializeField] string _label = "Event";

        public void Configure(VoidEventChannel channel, string label)
        {
            _channel = channel;
            _label = label;
        }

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

        void OnRaised() => Log.Info("Event", $"{_label} raised");
    }
}
