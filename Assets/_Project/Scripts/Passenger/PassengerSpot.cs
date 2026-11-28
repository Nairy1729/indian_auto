using System.Collections.Generic;
using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Passenger
{
    /// <summary>Scene marker that generates weighted passenger requests (and optionally raises a hail event).</summary>
    public sealed class PassengerSpot : MonoBehaviour
    {
        [SerializeField] DestinationWeight[] _destinations =
        {
            new DestinationWeight { Weight = 1f }
        };

        [SerializeField] string _label = "Spot";
        [SerializeField] Transform _passengerVisualPrefabRoot;
        [SerializeField] PassengerHailEventChannel _hailChannel;
        [SerializeField] bool _raiseHailOnGenerate = true;
        [SerializeField] float _gizmoRadius = 1.2f;
        [Tooltip("Station / bus-stand queues. Missions hide these until driver rating >= this value. 0 = open.")]
        [SerializeField] float _minimumDriverRating;

        static int s_nextRequestId = 5000;

        public float MinimumDriverRating => _minimumDriverRating;
        public string Label => _label;
        public Vector3 Position => transform.position;
        public IReadOnlyList<DestinationWeight> Destinations => _destinations;

        public void Configure(PassengerHailEventChannel hailChannel, DestinationWeight[] destinations = null)
        {
            _hailChannel = hailChannel;
            if (destinations != null && destinations.Length > 0)
                _destinations = destinations;
        }

        /// <param name="raiseHail">
        /// When false, skips the hail channel (use when MissionManager already consumes the returned request).
        /// </param>
        public PassengerRequest GenerateRequest(bool raiseHail = true)
        {
            int id = ++s_nextRequestId;
            Vector3 drop = PickDestination();
            float weight = GetSelectedWeight(drop);

            Transform visual = null;
            if (_passengerVisualPrefabRoot != null)
                visual = Instantiate(_passengerVisualPrefabRoot, transform.position, transform.rotation);

            var request = new PassengerRequest(
                id,
                transform.position,
                drop,
                weight,
                _label,
                visual,
                this);

            if (raiseHail && _raiseHailOnGenerate && _hailChannel != null)
                _hailChannel.Raise(request.ToHailPayload());

            Log.Info("Passenger", $"Spot '{_label}' generated request {id} → {drop}");
            return request;
        }

        Vector3 PickDestination()
        {
            if (_destinations == null || _destinations.Length == 0)
                return transform.position + transform.forward * 60f;

            float total = 0f;
            for (int i = 0; i < _destinations.Length; i++)
                total += Mathf.Max(0.01f, _destinations[i].Weight);

            float roll = Random.Range(0f, total);
            float acc = 0f;
            for (int i = 0; i < _destinations.Length; i++)
            {
                acc += Mathf.Max(0.01f, _destinations[i].Weight);
                if (roll <= acc)
                    return _destinations[i].ResolvePosition(transform.position + Vector3.forward * 60f);
            }

            return _destinations[_destinations.Length - 1]
                .ResolvePosition(transform.position + Vector3.forward * 60f);
        }

        float GetSelectedWeight(Vector3 drop)
        {
            if (_destinations == null)
                return 1f;
            for (int i = 0; i < _destinations.Length; i++)
            {
                if (_destinations[i].Destination != null &&
                    (_destinations[i].Destination.position - drop).sqrMagnitude < 0.01f)
                    return Mathf.Max(0.01f, _destinations[i].Weight);
            }

            return _destinations.Length > 0 ? Mathf.Max(0.01f, _destinations[0].Weight) : 1f;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.85f, 0.35f, 0.85f);
            Gizmos.DrawWireSphere(transform.position, _gizmoRadius);
            if (_destinations == null)
                return;
            Gizmos.color = new Color(0.95f, 0.7f, 0.15f, 0.7f);
            for (int i = 0; i < _destinations.Length; i++)
            {
                if (_destinations[i].Destination == null)
                    continue;
                Gizmos.DrawLine(transform.position, _destinations[i].Destination.position);
                Gizmos.DrawWireCube(_destinations[i].Destination.position, Vector3.one * 0.6f);
            }
        }
    }
}
