using System.Collections.Generic;
using UnityEngine;

namespace AutoSim.Traffic
{
    /// <summary>
    /// Scene lookup for <see cref="TrafficSignal"/> by SignalId.
    /// </summary>
    public sealed class TrafficSignalRegistry : MonoBehaviour
    {
        public static TrafficSignalRegistry Instance { get; private set; }

        private readonly Dictionary<string, TrafficSignal> _byId =
            new Dictionary<string, TrafficSignal>(16);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Rebuild();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void Rebuild()
        {
            _byId.Clear();
            TrafficSignal[] signals = FindObjectsByType<TrafficSignal>(FindObjectsSortMode.None);
            for (int i = 0; i < signals.Length; i++)
            {
                TrafficSignal s = signals[i];
                if (s == null || string.IsNullOrEmpty(s.SignalId))
                    continue;
                _byId[s.SignalId] = s;
            }
        }

        public void Register(TrafficSignal signal)
        {
            if (signal == null || string.IsNullOrEmpty(signal.SignalId))
                return;
            _byId[signal.SignalId] = signal;
        }

        public bool TryGet(string signalId, out TrafficSignal signal)
        {
            if (string.IsNullOrEmpty(signalId))
            {
                signal = null;
                return false;
            }

            return _byId.TryGetValue(signalId, out signal) && signal != null;
        }

        public bool TryGetByNetworkIndex(WaypointNetwork network, int signalIndex, out TrafficSignal signal)
        {
            signal = null;
            if (network == null || network.SignalIds == null)
                return false;
            if (signalIndex < 0 || signalIndex >= network.SignalIds.Length)
                return false;
            return TryGet(network.SignalIds[signalIndex], out signal);
        }
    }
}
