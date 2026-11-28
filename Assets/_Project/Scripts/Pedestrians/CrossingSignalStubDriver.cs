using AutoSim.Core.Events;
using UnityEngine;

namespace AutoSim.Pedestrians
{
    /// <summary>
    /// Test-only toggler for CrossingSignalState when M4 TrafficSignal is not yet present.
    /// Disable or remove once real TrafficSignal writes the same SO.
    /// </summary>
    public sealed class CrossingSignalStubDriver : MonoBehaviour
    {
        [SerializeField] CrossingSignalState _state;
        [SerializeField] float _walkSeconds = 8f;
        [SerializeField] float _dontWalkSeconds = 6f;

        float _timer;
        bool _walk = true;

        public void Configure(CrossingSignalState state) => _state = state;

        void OnEnable()
        {
            _walk = true;
            _timer = _walkSeconds;
            Apply();
        }

        void Update()
        {
            if (_state == null)
                return;

            _timer -= Time.deltaTime;
            if (_timer > 0f)
                return;

            _walk = !_walk;
            _timer = _walk ? _walkSeconds : _dontWalkSeconds;
            Apply();
        }

        void Apply()
        {
            if (_state != null)
                _state.IsPedestrianWalk = _walk;
        }
    }
}
