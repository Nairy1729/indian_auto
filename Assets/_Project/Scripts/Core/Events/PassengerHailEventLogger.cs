using UnityEngine;
using AutoSim.Core.Logging;

namespace AutoSim.Core.Events
{
    /// <summary>Debug logger for passenger hail events (assign EVT asset in Inspector).</summary>
    public sealed class PassengerHailEventLogger : MonoBehaviour
    {
        [SerializeField] PassengerHailEventChannel _channel;

        public void Configure(PassengerHailEventChannel channel) => _channel = channel;

        void OnEnable()
        {
            if (_channel != null)
                _channel.Raised += OnHail;
        }

        void OnDisable()
        {
            if (_channel != null)
                _channel.Raised -= OnHail;
        }

        void OnHail(PassengerHailPayload payload)
        {
            Log.Info(
                "Hail",
                $"Passenger hail id={payload.PedestrianInstanceId} at {payload.WorldPosition}");
        }
    }
}
