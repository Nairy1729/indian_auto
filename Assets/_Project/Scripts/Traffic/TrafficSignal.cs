using AutoSim.Core.Events;
using UnityEngine;

namespace AutoSim.Traffic
{
    public enum TrafficLightPhase
    {
        Green = 0,
        Amber = 1,
        Red = 2
    }

    /// <summary>
    /// Simple fixed-cycle signal. Agents approaching a StopLine waypoint with matching
    /// <see cref="SignalId"/> halt while phase is Red (and optionally Amber).
    /// Optionally publishes pedestrian walk permission to <see cref="CrossingSignalState"/> (Core)
    /// so AutoSim.Pedestrians can react without referencing Traffic.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TrafficSignal : MonoBehaviour
    {
        [Tooltip("Must match an entry in WaypointNetwork.signalIds / stop-line authoring.")]
        public string SignalId = "signal_0";

        [Header("Cycle (seconds)")]
        public float GreenSeconds = 12f;
        public float AmberSeconds = 3f;
        public float RedSeconds = 10f;

        [Tooltip("If true, agents treat Amber like Red at the stop line.")]
        public bool AmberMeansStop = true;

        [Header("Pedestrians (M5 / Core channel)")]
        [Tooltip("When set, IsPedestrianWalk = true while vehicles MustStop (red / amber-stop).")]
        [SerializeField]
        CrossingSignalState _pedestrianCrossingState;

        [SerializeField]
        bool _publishPedestrianWalk = true;

        [SerializeField]
        private float _phaseElapsed;

        public TrafficLightPhase Phase { get; private set; } = TrafficLightPhase.Green;

        public bool MustStop
        {
            get
            {
                if (Phase == TrafficLightPhase.Red)
                    return true;
                return AmberMeansStop && Phase == TrafficLightPhase.Amber;
            }
        }

        /// <summary>Assign shared CrossingSignalState asset (EVT/SO under Data/Events).</summary>
        public void SetPedestrianCrossingState(CrossingSignalState state) =>
            _pedestrianCrossingState = state;

        private void Update()
        {
            float green = Mathf.Max(0.1f, GreenSeconds);
            float amber = Mathf.Max(0.1f, AmberSeconds);
            float red = Mathf.Max(0.1f, RedSeconds);
            float cycle = green + amber + red;

            _phaseElapsed += Time.deltaTime;
            if (_phaseElapsed >= cycle)
                _phaseElapsed -= cycle;

            if (_phaseElapsed < green)
                Phase = TrafficLightPhase.Green;
            else if (_phaseElapsed < green + amber)
                Phase = TrafficLightPhase.Amber;
            else
                Phase = TrafficLightPhase.Red;

            PublishPedestrianWalk();
        }

        void PublishPedestrianWalk()
        {
            if (!_publishPedestrianWalk || _pedestrianCrossingState == null)
                return;
            // Pedestrians walk when traffic is stopped at this signal.
            _pedestrianCrossingState.IsPedestrianWalk = MustStop;
        }

        public void ForcePhase(TrafficLightPhase phase, float elapsedInPhase = 0f)
        {
            Phase = phase;
            float green = Mathf.Max(0.1f, GreenSeconds);
            float amber = Mathf.Max(0.1f, AmberSeconds);
            _phaseElapsed = phase switch
            {
                TrafficLightPhase.Green => Mathf.Clamp(elapsedInPhase, 0f, green),
                TrafficLightPhase.Amber => green + Mathf.Clamp(elapsedInPhase, 0f, amber),
                _ => green + amber + Mathf.Clamp(elapsedInPhase, 0f, Mathf.Max(0.1f, RedSeconds))
            };
            PublishPedestrianWalk();
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!TrafficDebugSettings.DrawGizmos)
                return;

            Gizmos.color = Phase switch
            {
                TrafficLightPhase.Green => Color.green,
                TrafficLightPhase.Amber => new Color(1f, 0.65f, 0f),
                _ => Color.red
            };
            Gizmos.DrawCube(transform.position + Vector3.up * 3f, new Vector3(0.4f, 1.2f, 0.4f));
        }
#endif
    }
}
