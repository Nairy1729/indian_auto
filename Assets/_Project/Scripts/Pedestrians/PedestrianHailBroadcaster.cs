using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Pedestrians
{
    /// <summary>
    /// One-shot hail for tests / non-NavMesh markers. Canonical live hail is <see cref="PedestrianAgent"/>.
    /// Does not implement a separate hail interface — raises the shared Core channel only.
    /// </summary>
    public sealed class PedestrianHailBroadcaster : MonoBehaviour
    {
        [SerializeField] PassengerHailEventChannel _hailChannel;
        [SerializeField] Transform _dropoffOverride;
        [SerializeField] float _destinationWeight = 1f;
        [SerializeField] string _label = "Hail";
        [SerializeField] bool _autoBroadcastOnStart;
        [SerializeField] int _hailId;

        static int s_nextId = 1000;

        public bool IsHailing { get; private set; }
        public Vector3 WorldPosition => transform.position;
        public int HailId => _hailId;

        public void Configure(PassengerHailEventChannel channel, Transform dropoff = null, float weight = 1f)
        {
            _hailChannel = channel;
            _dropoffOverride = dropoff;
            _destinationWeight = weight;
        }

        void Start()
        {
            if (_autoBroadcastOnStart)
                Broadcast();
        }

        public void Broadcast()
        {
            if (_hailChannel == null)
            {
                Log.Warn("Pedestrians", "PassengerHailEventChannel not assigned.");
                return;
            }

            if (_hailId == 0)
                _hailId = ++s_nextId;

            Vector3 drop = _dropoffOverride != null
                ? _dropoffOverride.position
                : transform.position + transform.forward * 80f;

            var payload = new PassengerHailPayload(
                transform.position,
                _hailId,
                drop,
                Mathf.Max(0.01f, _destinationWeight),
                _label);

            IsHailing = true;
            _hailChannel.Raise(payload);
            Log.Info("Pedestrians", $"Hail raised id={_hailId} at {transform.position}");
        }

        public void ClearHail() => IsHailing = false;
    }
}
