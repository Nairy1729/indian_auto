using AutoSim.Core.Events;
using AutoSim.Missions;
using AutoSim.Vehicle;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>
    /// Mission overlay binder. Uses NavigationArrowHook + player transform — no MissionManager / Wallet.
    /// Prefer <see cref="HudBinder"/> for full HUD; this remains for mission-scaffold compatibility.
    /// </summary>
    public sealed class RideHudBinder : MonoBehaviour
    {
        [SerializeField] RideOfferedEventChannel _rideOffered;
        [SerializeField] RideStateChangedEventChannel _rideState;
        [SerializeField] FarePaidEventChannel _farePaid;
        [SerializeField] NavigationArrowHook _navArrow;
        [SerializeField] DailyTargetTracker _dailyTracker;
        [SerializeField] VehicleTelemetry _telemetry;
        [SerializeField] Transform _playerTransform;

        [Header("Optional texts (assign in prefab)")]
        [SerializeField] Text _destinationText;
        [SerializeField] Text _fareText;
        [SerializeField] Text _progressText;
        [SerializeField] Text _dailyText;

        RideOfferInfo _lastOffer;
        RideStateChangedInfo _lastState;
        float _lastFarePaid;

        public void Configure(
            RideOfferedEventChannel offered,
            RideStateChangedEventChannel state,
            FarePaidEventChannel farePaid,
            NavigationArrowHook nav,
            DailyTargetTracker daily,
            Text destinationText = null,
            Text fareText = null,
            Text progressText = null,
            Text dailyText = null,
            VehicleTelemetry telemetry = null,
            Transform playerTransform = null)
        {
            _rideOffered = offered;
            _rideState = state;
            _farePaid = farePaid;
            _navArrow = nav;
            _dailyTracker = daily;
            _telemetry = telemetry;
            _playerTransform = playerTransform;
            if (destinationText != null) _destinationText = destinationText;
            if (fareText != null) _fareText = fareText;
            if (progressText != null) _progressText = progressText;
            if (dailyText != null) _dailyText = dailyText;
        }

        void OnEnable()
        {
            if (_rideOffered != null) _rideOffered.Raised += OnOffered;
            if (_rideState != null) _rideState.Raised += OnState;
            if (_farePaid != null) _farePaid.Raised += OnFarePaid;
            if (_dailyTracker != null) _dailyTracker.ProgressChanged += RefreshDaily;
        }

        void OnDisable()
        {
            if (_rideOffered != null) _rideOffered.Raised -= OnOffered;
            if (_rideState != null) _rideState.Raised -= OnState;
            if (_farePaid != null) _farePaid.Raised -= OnFarePaid;
            if (_dailyTracker != null) _dailyTracker.ProgressChanged -= RefreshDaily;
        }

        static readonly ProfilerMarker UpdateMarker = new ProfilerMarker("AutoSim.UI.RideHudBinder");

        void Update()
        {
            using (UpdateMarker.Auto())
                RefreshDestination();
        }

        void OnOffered(RideOfferInfo info)
        {
            _lastOffer = info;
            if (_fareText != null)
                _fareText.text = $"Fare ~₹{info.EstimatedFareMin:0}-₹{info.EstimatedFareMax:0}  [Enter accept / Backspace decline]";
            if (_destinationText != null)
                _destinationText.text = $"OFFER → Pickup {FormatPos(info.PickupPosition)}";
            if (_progressText != null)
                _progressText.text = "Ride offered";
        }

        void OnState(RideStateChangedInfo info)
        {
            _lastState = info;
            if (_progressText != null)
                _progressText.text = $"{info.State}  {info.Progress01 * 100f:0}%";
            RefreshDestination();
        }

        void OnFarePaid(FareBreakdown fare)
        {
            _lastFarePaid = fare.Total;
            if (_fareText != null)
                _fareText.text = $"Paid ₹{fare.Total:0.00}";
            if (_progressText != null)
                _progressText.text = "Completed";
            RefreshDaily();
        }

        void RefreshDestination()
        {
            if (_destinationText == null)
                return;

            if (_navArrow != null && _navArrow.HasTarget)
            {
                Vector3 from = ResolvePlayerPosition();
                float dist = _navArrow.GetFlatDistanceFrom(from);
                _destinationText.text = $"{_navArrow.Label}  {dist:0} m";
                return;
            }

            if (_lastState.MissionId != 0 &&
                _lastState.State is not RideMissionStateId.Completed and not RideMissionStateId.Failed)
            {
                _destinationText.text = $"{_lastState.State}: {FormatPos(_lastState.NavigationTarget)}";
            }
        }

        Vector3 ResolvePlayerPosition()
        {
            if (_playerTransform != null)
                return _playerTransform.position;
            if (_telemetry != null)
                return _telemetry.transform.position;
            return Vector3.zero;
        }

        void RefreshDaily()
        {
            if (_dailyText == null || _dailyTracker == null)
                return;
            DailyTarget t = _dailyTracker.Target;
            int rideGoal = t != null ? t.TargetRides : 0;
            float earnGoal = t != null ? t.TargetEarnings : 0f;
            _dailyText.text =
                $"Daily {_dailyTracker.RidesCompleted}/{rideGoal}  ₹{_dailyTracker.Earnings:0}/{earnGoal:0}";
        }

        static string FormatPos(Vector3 p) => $"({p.x:0},{p.z:0})";

        public bool TryGetArrowTarget(out Vector3 worldPos, out string label)
        {
            if (_navArrow != null && _navArrow.HasTarget)
            {
                worldPos = _navArrow.WorldPosition;
                label = _navArrow.Label;
                return true;
            }

            worldPos = default;
            label = null;
            return false;
        }

        public float LastFarePaid => _lastFarePaid;
        public RideOfferInfo LastOffer => _lastOffer;
    }
}
