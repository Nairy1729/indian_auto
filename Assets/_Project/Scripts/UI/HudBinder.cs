using AutoSim.Core.Events;
using AutoSim.Missions;
using AutoSim.Vehicle;
using Unity.Profiling;
using UnityEngine;

namespace AutoSim.UI
{
    /// <summary>
    /// Single binder that feeds DrivingHud from telemetry + mission event channels + nav arrow.
    /// No MissionManager or Wallet references.
    /// </summary>
    public sealed class HudBinder : MonoBehaviour
    {
        [SerializeField] DrivingHud _hud;
        [SerializeField] VehicleTelemetry _telemetry;
        [SerializeField] RideOfferedEventChannel _rideOffered;
        [SerializeField] RideStateChangedEventChannel _rideState;
        [SerializeField] FarePaidEventChannel _farePaid;
        [SerializeField] FloatEventChannel _walletChanged;
        [SerializeField] FloatEventChannel _fuelChanged;
        [SerializeField] NavigationArrowHook _navArrow;
        [SerializeField] DailyTargetTracker _dailyTracker;
        [SerializeField] Transform _playerTransform;

        public void Configure(
            DrivingHud hud,
            VehicleTelemetry telemetry,
            RideOfferedEventChannel offered,
            RideStateChangedEventChannel state,
            FarePaidEventChannel farePaid,
            FloatEventChannel walletChanged,
            FloatEventChannel fuelChanged,
            NavigationArrowHook nav,
            DailyTargetTracker daily,
            Transform player)
        {
            _hud = hud;
            _telemetry = telemetry;
            _rideOffered = offered;
            _rideState = state;
            _farePaid = farePaid;
            _walletChanged = walletChanged;
            _fuelChanged = fuelChanged;
            _navArrow = nav;
            _dailyTracker = daily;
            _playerTransform = player;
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

        static readonly ProfilerMarker UpdateMarker = new ProfilerMarker("AutoSim.UI.HudBinder");

        void Update()
        {
            using (UpdateMarker.Auto())
                RefreshDestination();
        }

        void OnOffered(RideOfferInfo info)
        {
            _hud?.SetRideStateText("Ride offered");
            _hud?.SetDestinationText($"Pickup {FormatPos(info.PickupPosition)}");
        }

        void OnState(RideStateChangedInfo info)
        {
            _hud?.SetRideStateText($"{info.State}  {info.Progress01 * 100f:0}%");
            RefreshDestination();
        }

        void OnFarePaid(FareBreakdown fare)
        {
            _hud?.SetRideStateText($"Paid ₹{fare.Total:0}");
            RefreshDaily();
        }

        void RefreshDestination()
        {
            if (_hud == null)
                return;

            if (_navArrow != null && _navArrow.HasTarget)
            {
                Vector3 from = _playerTransform != null
                    ? _playerTransform.position
                    : (_telemetry != null ? _telemetry.transform.position : Vector3.zero);
                float dist = _navArrow.GetFlatDistanceFrom(from);
                _hud.SetDestinationText($"{_navArrow.Label}  {dist:0} m");
                _hud.SetMinimapDirection(_navArrow.WorldPosition);
                return;
            }

            _hud.SetDestinationText(string.Empty);
        }

        void RefreshDaily()
        {
            if (_hud == null || _dailyTracker == null)
                return;
            DailyTarget t = _dailyTracker.Target;
            int rideGoal = t != null ? t.TargetRides : 0;
            float earnGoal = t != null ? t.TargetEarnings : 0f;
            _hud.SetDailyText(
                $"Daily {_dailyTracker.RidesCompleted}/{rideGoal}  ₹{_dailyTracker.Earnings:0}/{earnGoal:0}");
        }

        static string FormatPos(Vector3 p) => $"({p.x:0},{p.z:0})";
    }
}
