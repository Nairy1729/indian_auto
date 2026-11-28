using System;
using System.Collections;
using AutoSim.Core.Logging;
using AutoSim.Vehicle;
using UnityEngine;

namespace AutoSim.Passenger
{
    /// <summary>
    /// Boards when vehicle is within <see cref="PickupRadiusMeters"/> and speed &lt; <see cref="MaxBoardSpeedKmh"/>,
    /// waits <see cref="BoardDurationSeconds"/>, then parents passenger visual to the seat.
    /// </summary>
    public sealed class BoardingSequence : MonoBehaviour
    {
        public const float DefaultPickupRadiusMeters = 3f;
        public const float DefaultMaxBoardSpeedKmh = 2f;
        public const float DefaultBoardDurationSeconds = 2f;

        [SerializeField] float _pickupRadiusMeters = DefaultPickupRadiusMeters;
        [SerializeField] float _maxBoardSpeedKmh = DefaultMaxBoardSpeedKmh;
        [SerializeField] float _boardDurationSeconds = DefaultBoardDurationSeconds;
        [SerializeField] float _dropoffRadiusMeters = DefaultPickupRadiusMeters;
        [SerializeField] Transform _seatOverride;

        AutoRickshawController _vehicle;
        VehicleTelemetry _telemetry;
        Transform _seat;
        Coroutine _routine;
        bool _isBusy;

        public bool IsBusy => _isBusy;
        public float PickupRadiusMeters => _pickupRadiusMeters;
        public float DropoffRadiusMeters => _dropoffRadiusMeters;
        public float MaxBoardSpeedKmh => _maxBoardSpeedKmh;

        public void SetBoardDuration(float seconds) =>
            _boardDurationSeconds = Mathf.Max(0.4f, seconds);

        public event Action BoardingStarted;
        public event Action BoardingCompleted;
        public event Action AlightingCompleted;
        public event Action<string> BoardingFailed;

        public void Configure(
            AutoRickshawController vehicle,
            Transform seatOverride = null,
            float pickupRadius = DefaultPickupRadiusMeters,
            float maxSpeedKmh = DefaultMaxBoardSpeedKmh,
            float boardSeconds = DefaultBoardDurationSeconds)
        {
            _vehicle = vehicle;
            _telemetry = vehicle != null ? vehicle.Telemetry : null;
            _seatOverride = seatOverride;
            _pickupRadiusMeters = pickupRadius;
            _maxBoardSpeedKmh = maxSpeedKmh;
            _boardDurationSeconds = boardSeconds;
            CacheSeat();
        }

        void Awake()
        {
            if (_vehicle == null)
                Log.Warn("Passenger", "BoardingSequence has no vehicle — call Configure from MissionManager.");
            else if (_telemetry == null)
                _telemetry = _vehicle.Telemetry;
            CacheSeat();
        }

        void CacheSeat()
        {
            Transform root = _vehicle != null ? _vehicle.transform : null;
            _seat = PassengerSeatResolver.Resolve(root, _seatOverride);
        }

        public bool IsVehicleReadyAt(Vector3 worldPoint, float radiusMeters)
        {
            if (_vehicle == null || _telemetry == null)
                return false;
            float dist = Vector3.Distance(_vehicle.transform.position, worldPoint);
            return dist <= radiusMeters && _telemetry.SpeedKmh < _maxBoardSpeedKmh;
        }

        public bool TryBeginBoarding(PassengerRequest request, Action onComplete = null)
        {
            if (_isBusy || request == null)
                return false;
            if (!IsVehicleReadyAt(request.PickupPosition, _pickupRadiusMeters))
            {
                BoardingFailed?.Invoke("Vehicle not stopped within pickup radius.");
                return false;
            }

            _routine = StartCoroutine(BoardRoutine(request, onComplete));
            return true;
        }

        public bool TryBeginAlighting(PassengerRequest request, Action onComplete = null)
        {
            if (_isBusy || request == null)
                return false;
            if (!IsVehicleReadyAt(request.DropoffPosition, _dropoffRadiusMeters))
            {
                BoardingFailed?.Invoke("Vehicle not stopped within dropoff radius.");
                return false;
            }

            _routine = StartCoroutine(AlightRoutine(request, onComplete));
            return true;
        }

        public void Cancel()
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }

            _isBusy = false;
        }

        IEnumerator BoardRoutine(PassengerRequest request, Action onComplete)
        {
            _isBusy = true;
            BoardingStarted?.Invoke();
            Log.Info("Passenger", $"Boarding request {request.RequestId} ({_boardDurationSeconds:0.0}s)");

            float elapsed = 0f;
            while (elapsed < _boardDurationSeconds)
            {
                if (_telemetry != null && _telemetry.SpeedKmh >= _maxBoardSpeedKmh)
                {
                    _isBusy = false;
                    _routine = null;
                    BoardingFailed?.Invoke("Moved during boarding.");
                    yield break;
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            CacheSeat();
            Transform visual = request.PassengerVisual;
            if (visual != null && _seat != null)
            {
                visual.SetParent(_seat, false);
                visual.localPosition = Vector3.zero;
                visual.localRotation = Quaternion.identity;
            }

            _isBusy = false;
            _routine = null;
            BoardingCompleted?.Invoke();
            onComplete?.Invoke();
            Log.Info("Passenger", $"Boarded request {request.RequestId}");
        }

        IEnumerator AlightRoutine(PassengerRequest request, Action onComplete)
        {
            _isBusy = true;
            Log.Info("Passenger", $"Alighting request {request.RequestId}");

            float elapsed = 0f;
            while (elapsed < _boardDurationSeconds)
            {
                if (_telemetry != null && _telemetry.SpeedKmh >= _maxBoardSpeedKmh)
                {
                    _isBusy = false;
                    _routine = null;
                    BoardingFailed?.Invoke("Moved during alighting.");
                    yield break;
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            Transform visual = request.PassengerVisual;
            if (visual != null)
            {
                visual.SetParent(null, true);
                visual.position = request.DropoffPosition;
            }

            _isBusy = false;
            _routine = null;
            AlightingCompleted?.Invoke();
            onComplete?.Invoke();
            Log.Info("Passenger", $"Alighted request {request.RequestId}");
        }
    }
}
