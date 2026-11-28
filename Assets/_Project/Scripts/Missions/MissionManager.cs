using System.Collections.Generic;
using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using AutoSim.Economy;
using AutoSim.Passenger;
using AutoSim.Vehicle;
using UnityEngine;

namespace AutoSim.Missions
{
    /// <summary>
    /// One active ride at a time. Raises FarePaid (UI/daily) and RideCompleted (Economy wallet/save).
    /// Does not credit Wallet directly — EconomyDirector owns soft currency when present.
    /// </summary>
    public sealed class MissionManager : MonoBehaviour
    {
        [Header("Tuning")]
        [SerializeField] FareTable _fareTable;
        [SerializeField] DailyTarget _dailyTarget;
        [SerializeField] bool _autoAcceptOffers;
        [SerializeField] bool _autoOfferFromSpots = true;
        [SerializeField] float _offerPollSeconds = 4f;
        [SerializeField] KeyCode _acceptKey = KeyCode.Return;
        [SerializeField] KeyCode _declineKey = KeyCode.Backspace;

        [Header("Scene refs")]
        [SerializeField] AutoRickshawController _vehicle;
        [SerializeField] BoardingSequence _boarding;
        [SerializeField] NavigationArrowHook _navArrow;
        [SerializeField] DestinationMarker _destinationMarker;
        [SerializeField] DailyTargetTracker _dailyTracker;
        [SerializeField] FuelSystem _fuel;
        [SerializeField] VehicleDamage _damage;
        [SerializeField] PassengerSpot[] _spots;

        [Header("Events")]
        [SerializeField] PassengerHailEventChannel _hailChannel;
        [SerializeField] RideOfferedEventChannel _rideOfferedChannel;
        [SerializeField] RideStateChangedEventChannel _rideStateChannel;
        [SerializeField] FarePaidEventChannel _farePaidChannel;
        [SerializeField] RideCompletedEventChannel _rideCompletedChannel;
        [SerializeField] DamageEventChannel _damageChannel;
        [SerializeField] DayEndedEventChannel _dayEndedChannel;
        [SerializeField] PassengerPersonalityCatalog _personalities;
        [SerializeField] BoolEventChannel _blocksRearViewChannel;
        [SerializeField] NegotiationSnapshotChannel _negotiationChannel;
        [SerializeField] NegotiationCommandChannel _negotiationCommands;
        [SerializeField] StringEventChannel _dialogueChannel;
        [SerializeField] float _negotiationSeconds = 8f;

        [Header("Time")]
        [SerializeField] float _hourOfDayOverride = 12f;
        [SerializeField] bool _useSystemClockForHour;

        readonly Queue<PassengerRequest> _pending = new Queue<PassengerRequest>();
        RideMission _active;
        int _nextMissionId = 1;
        float _offerPollTimer;
        float _lastDamage;
        float _offerSecondsLeft;
        PassengerPersonality _offerPersonality;
        float _meterEstimate;
        float _flatOffer;
        FareOfferKind _offerKind;
        bool _negotiatedWell;
        bool _wasNegotiating;

        public RideMission ActiveMission => _active;
        public FareTable FareTable => _fareTable;
        public Transform VehicleTransform => _vehicle != null ? _vehicle.transform : null;
        public bool HasActiveMission =>
            _active != null &&
            _active.State is not RideMissionState.Completed and not RideMissionState.Failed;

        public void Configure(
            FareTable fareTable,
            DailyTarget dailyTarget,
            AutoRickshawController vehicle,
            BoardingSequence boarding,
            NavigationArrowHook navArrow,
            DailyTargetTracker dailyTracker,
            PassengerHailEventChannel hail,
            RideOfferedEventChannel offered,
            RideStateChangedEventChannel stateChanged,
            FarePaidEventChannel farePaid,
            RideCompletedEventChannel rideCompleted,
            DamageEventChannel damage,
            FuelSystem fuel = null,
            VehicleDamage vehicleDamage = null,
            PassengerSpot[] spots = null,
            DayEndedEventChannel dayEnded = null)
        {
            _fareTable = fareTable;
            _dailyTarget = dailyTarget;
            _vehicle = vehicle;
            _boarding = boarding;
            _navArrow = navArrow;
            _dailyTracker = dailyTracker;
            _hailChannel = hail;
            _rideOfferedChannel = offered;
            _rideStateChannel = stateChanged;
            _farePaidChannel = farePaid;
            _rideCompletedChannel = rideCompleted;
            _damageChannel = damage;
            _dayEndedChannel = dayEnded;
            _fuel = fuel;
            _damage = vehicleDamage;
            if (spots != null && spots.Length > 0)
                _spots = spots;
        }

        void Awake()
        {
            // Prefer Tools/AutoSim/Missions scaffold Configure wiring — no scene Find* at runtime.
            if (_boarding == null && _vehicle != null)
                _boarding = _vehicle.GetComponent<BoardingSequence>()
                            ?? _vehicle.gameObject.AddComponent<BoardingSequence>();
            if (_boarding != null && _vehicle != null)
                _boarding.Configure(_vehicle);
            if (_destinationMarker == null && _navArrow != null)
                _destinationMarker = _navArrow.Marker;
            if (_dailyTracker != null && _dailyTarget != null)
                _dailyTracker.Configure(_dailyTarget, _farePaidChannel, _rideCompletedChannel, _dayEndedChannel);
            if (_damage == null && _vehicle != null)
                _damage = _vehicle.GetComponent<VehicleDamage>();
            if (_fuel == null && EconomyDirector.Active != null)
                _fuel = EconomyDirector.Active.Fuel;
            if (_vehicle == null)
                Log.Warn("Missions", "MissionManager missing vehicle — run Missions scaffold menu.");
            if (_spots == null || _spots.Length == 0)
                Log.Warn("Missions", "MissionManager has no PassengerSpot[] — assign in scaffold.");
        }

        void OnEnable()
        {
            if (_hailChannel != null)
                _hailChannel.Raised += OnHail;
            if (_damageChannel != null)
                _damageChannel.Raised += OnDamage;
            if (_boarding != null)
            {
                _boarding.BoardingCompleted += OnBoardingCompleted;
                _boarding.AlightingCompleted += OnAlightingCompleted;
                _boarding.BoardingFailed += OnBoardingFailed;
            }

            if (_negotiationCommands != null)
                _negotiationCommands.Raised += OnNegotiationCommand;
        }

        void OnDisable()
        {
            if (_hailChannel != null)
                _hailChannel.Raised -= OnHail;
            if (_damageChannel != null)
                _damageChannel.Raised -= OnDamage;
            if (_boarding != null)
            {
                _boarding.BoardingCompleted -= OnBoardingCompleted;
                _boarding.AlightingCompleted -= OnAlightingCompleted;
                _boarding.BoardingFailed -= OnBoardingFailed;
            }

            if (_negotiationCommands != null)
                _negotiationCommands.Raised -= OnNegotiationCommand;
        }

        void OnNegotiationCommand(NegotiationCommand command)
        {
            switch (command)
            {
                case NegotiationCommand.Accept: AcceptOffer(); break;
                case NegotiationCommand.Counter15: CounterOffer(0.15f); break;
                case NegotiationCommand.Counter30: CounterOffer(0.30f); break;
                case NegotiationCommand.InsistMeter: InsistMeter(); break;
                default: DeclineOffer(); break;
            }
        }

        void Update()
        {
            if (_useSystemClockForHour)
                _hourOfDayOverride = (float)System.DateTime.Now.TimeOfDay.TotalHours;

            TickActiveMission(Time.deltaTime);
            TickNegotiation(Time.deltaTime);
            PublishNegotiation();
            HandleDebugKeys();
            TryOfferNext(Time.deltaTime);
        }

        void HandleDebugKeys()
        {
            if (_active == null)
                return;
            if (_active.State != RideMissionState.Offered)
                return;
            if (Input.GetKeyDown(_acceptKey))
                AcceptOffer();
            if (Input.GetKeyDown(_declineKey))
                DeclineOffer();
        }

        void TickActiveMission(float dt)
        {
            if (_active == null || _vehicle == null || _vehicle.Telemetry == null)
                return;
            if (_active.State is RideMissionState.Completed or RideMissionState.Failed)
                return;

            VehicleTelemetry tel = _vehicle.Telemetry;
            float waitThreshold = _fareTable != null ? _fareTable.WaitingSpeedThresholdKmh : 2f;
            _active.SampleMotion(_vehicle.transform.position, tel.SpeedKmh, waitThreshold, dt);

            switch (_active.State)
            {
                case RideMissionState.EnRouteToPickup:
                    if (_boarding != null &&
                        _boarding.IsVehicleReadyAt(_active.Request.PickupPosition, _boarding.PickupRadiusMeters))
                    {
                        SetMissionState(RideMissionState.Boarding);
                        if (!_boarding.TryBeginBoarding(_active.Request))
                            SetMissionState(RideMissionState.EnRouteToPickup);
                    }
                    break;

                case RideMissionState.EnRouteToDrop:
                    if (_boarding != null &&
                        _boarding.IsVehicleReadyAt(_active.Request.DropoffPosition, _boarding.DropoffRadiusMeters))
                    {
                        _boarding.TryBeginAlighting(_active.Request);
                    }
                    break;
            }

            PublishNav();
        }

        void TryOfferNext(float dt)
        {
            if (HasActiveMission)
                return;

            if (_pending.Count > 0)
            {
                OfferRequest(_pending.Dequeue());
                return;
            }

            if (!_autoOfferFromSpots || _spots == null || _spots.Length == 0)
                return;

            _offerPollTimer -= dt;
            if (_offerPollTimer > 0f)
                return;
            _offerPollTimer = _offerPollSeconds;

            PassengerSpot spot = _spots[Random.Range(0, _spots.Length)];
            if (spot == null)
                return;
            if (!CanOfferSpot(spot))
                return;
            OfferRequest(spot.GenerateRequest(raiseHail: false));
        }

        void OnHail(PassengerHailPayload hail)
        {
            if (_active != null && _active.Request != null &&
                _active.Request.RequestId == hail.PedestrianInstanceId)
                return;
            if (IsPendingHail(hail.PedestrianInstanceId))
                return;

            var request = PassengerRequest.FromHail(hail);
            if (HasActiveMission)
            {
                _pending.Enqueue(request);
                Log.Info("Missions", $"Queued hail {hail.PedestrianInstanceId}");
            }
            else
            {
                OfferRequest(request);
            }
        }

        bool IsPendingHail(int hailId)
        {
            foreach (PassengerRequest pending in _pending)
            {
                if (pending != null && pending.RequestId == hailId)
                    return true;
            }

            return false;
        }

        public void EnqueueRequest(PassengerRequest request)
        {
            if (request == null)
                return;
            if (HasActiveMission)
                _pending.Enqueue(request);
            else
                OfferRequest(request);
        }

        void OfferRequest(PassengerRequest request)
        {
            _active = new RideMission(_nextMissionId++, request);
            float distKm = Vector3.Distance(request.PickupPosition, request.DropoffPosition) / 1000f;
            bool night = _fareTable != null && _fareTable.IsNightHour(_hourOfDayOverride);
            FareCalculator.EstimateRange(_fareTable, distKm, night, out float minF, out float maxF);

            _meterEstimate = (minF + maxF) * 0.5f;
            _offerPersonality = _personalities != null ? _personalities.Pick(request.Label) : null;
            float mul = _offerPersonality != null ? _offerPersonality.FlatOfferMultiplier : 1f;
            _flatOffer = _meterEstimate * mul;
            _offerKind = Random.value < 0.45f ? FareOfferKind.Meter : FareOfferKind.Flat;
            _offerSecondsLeft = _negotiationSeconds;
            _negotiatedWell = false;
            if (_boarding != null && _offerPersonality != null)
                _boarding.SetBoardDuration(_offerPersonality.BoardingSeconds);

            SetMissionState(RideMissionState.Offered);
            _rideOfferedChannel?.Raise(_active.ToOfferInfo(minF, maxF));
            if (_offerPersonality != null)
                _dialogueChannel?.Raise(_offerPersonality.GreetingKey);
            _fuel?.ResetSessionSpent();
            PublishNav();
            Log.Info("Missions", $"Ride offered #{_active.MissionId} fare ~₹{minF:0}-₹{maxF:0}");

            if (_autoAcceptOffers)
                AcceptOffer();
        }

        public bool TryGetNegotiation(out NegotiationSnapshot snapshot)
        {
            snapshot = default;
            if (_active == null || _active.State != RideMissionState.Offered)
                return false;
            snapshot.Active = true;
            snapshot.PassengerName = _offerPersonality != null ? _offerPersonality.DisplayNameEn : "Passenger";
            snapshot.Kind = _offerKind;
            snapshot.MeterEstimate = _meterEstimate;
            snapshot.FlatOffer = _flatOffer;
            snapshot.SecondsLeft = _offerSecondsLeft;
            snapshot.GreetingKey = _offerPersonality != null ? _offerPersonality.GreetingKey : "";
            snapshot.PortraitKey = _offerPersonality != null ? _offerPersonality.Id : "";
            return true;
        }

        public void AcceptOffer()
        {
            if (_active == null || _active.State != RideMissionState.Offered)
                return;
            ReputationSystem.Active?.RegisterAccept();
            _negotiatedWell = true;
            _blocksRearViewChannel?.Raise(_offerPersonality != null && _offerPersonality.BlocksRearView);
            SetMissionState(RideMissionState.Accepted);
            SetMissionState(RideMissionState.EnRouteToPickup);
            Log.Info("Missions", $"Ride #{_active.MissionId} accepted ({_offerKind})");
        }

        public void CounterOffer(float extraFraction)
        {
            if (_active == null || _active.State != RideMissionState.Offered)
                return;
            float patience = _offerPersonality != null ? _offerPersonality.Patience : 0.5f;
            float chance = ReputationSystem.Active != null
                ? ReputationSystem.Active.CounterChance(patience)
                : patience;
            chance = Mathf.Clamp01(chance - extraFraction);
            if (Random.value <= chance)
            {
                _flatOffer *= 1f + extraFraction;
                _offerKind = FareOfferKind.Flat;
                _negotiatedWell = true;
                Log.Info("Missions", $"Counter accepted ₹{_flatOffer:0}");
                AcceptOffer();
            }
            else
            {
                Log.Info("Missions", "Counter refused — passenger walks away");
                DeclineOffer();
            }
        }

        public void InsistMeter()
        {
            if (_active == null || _active.State != RideMissionState.Offered)
                return;
            _offerKind = FareOfferKind.Meter;
            _negotiatedWell = true;
            AcceptOffer();
        }

        public void DeclineOffer()
        {
            if (_active == null || _active.State != RideMissionState.Offered)
                return;
            ReputationSystem.Active?.RegisterDecline();
            _active.Fail("Declined");
            PublishState();
            ClearActive();
        }

        void PublishNegotiation()
        {
            if (_negotiationChannel == null)
                return;
            bool active = TryGetNegotiation(out NegotiationSnapshot snapshot);
            if (!active && !_wasNegotiating)
                return;
            _wasNegotiating = active;
            if (!active)
                snapshot = default;
            _negotiationChannel.Raise(snapshot);
        }

        void TickNegotiation(float dt)
        {
            if (_active == null || _active.State != RideMissionState.Offered)
                return;
            _offerSecondsLeft -= dt;
            if (_offerSecondsLeft > 0f)
                return;
            Log.Info("Missions", "Negotiation window elapsed");
            DeclineOffer();
        }

        bool CanOfferSpot(PassengerSpot spot)
        {
            if (spot.MinimumDriverRating <= 0.01f)
                return true;
            float rating = ReputationSystem.Active != null ? ReputationSystem.Active.Rating : 3.5f;
            if (rating >= spot.MinimumDriverRating)
                return true;
            var unlocks = EconomyDirector.Active != null ? EconomyDirector.Active.Unlocks : null;
            return unlocks != null && unlocks.IsUnlocked("premium_queue") && rating >= spot.MinimumDriverRating;
        }

        public void FailActive(string reason)
        {
            if (!HasActiveMission)
                return;
            _boarding?.Cancel();
            _active.Fail(reason);
            PublishState();
            ClearActive();
        }

        void OnBoardingCompleted()
        {
            if (_active == null || _active.State != RideMissionState.Boarding)
                return;
            SetMissionState(RideMissionState.EnRouteToDrop);
            if (_offerPersonality != null)
                _dialogueChannel?.Raise(_offerPersonality.MidRideKey);
        }

        void OnAlightingCompleted()
        {
            if (_active == null || _active.State != RideMissionState.EnRouteToDrop)
                return;
            FinishRideSuccess();
        }

        void OnBoardingFailed(string reason)
        {
            if (_active == null)
                return;
            if (_active.State == RideMissionState.Boarding)
                SetMissionState(RideMissionState.EnRouteToPickup);
            Log.Warn("Missions", $"Boarding interrupted: {reason}");
        }

        void FinishRideSuccess()
        {
            bool night = _fareTable != null && _fareTable.IsNightHour(_hourOfDayOverride);
            var ctx = new FareContext
            {
                MissionId = _active.MissionId,
                DistanceKm = Mathf.Max(
                    _active.DistanceDrivenKm,
                    Vector3.Distance(_active.Request.PickupPosition, _active.Request.DropoffPosition) / 1000f),
                WaitSeconds = _active.WaitSeconds,
                CollisionCount = _active.CollisionCount,
                SmoothDriving01 = _active.SmoothDriving01,
                IsNight = night
            };

            if (_offerPersonality != null)
                _dialogueChannel?.Raise(_offerPersonality.ArrivalKey);
            FareBreakdown fare = FareCalculator.Calculate(_fareTable, ctx);
            if (_offerKind == FareOfferKind.Flat && _flatOffer > 1f)
                fare.Total = _flatOffer;
            if (_offerPersonality != null && _offerPersonality.ScenicRouteBonus > 0f)
                fare.Total += _meterEstimate * _offerPersonality.ScenicRouteBonus;
            if (_offerPersonality != null && Random.value < _offerPersonality.TipChance)
                fare.Total += 10f;
            _active.Complete(fare);
            int horns = 0;
            var spam = _vehicle != null ? _vehicle.GetComponent<HornSpamCounter>() : null;
            if (spam != null)
                horns = spam.Consume();
            bool speeding = _vehicle != null && _vehicle.Telemetry != null && _vehicle.Telemetry.SpeedKmh > 50f;
            ReputationSystem.Active?.RecordRide(
                _active.SmoothDriving01,
                _active.CollisionCount,
                speeding,
                horns,
                _negotiatedWell,
                _active.WaitSeconds < 90f);
            PublishState();

            float fuelSpent = _fuel != null ? _fuel.ConsumeSessionSpentAndReset() : 0f;
            float damage = _damage != null
                ? _damage.Damage
                : (_vehicle != null && _vehicle.Telemetry != null ? _vehicle.Telemetry.Damage : 0f);

            // Raise FarePaid first so DailyTargetTracker updates before RideCompleted payload.
            _farePaidChannel?.Raise(fare);
            bool targetMet = _dailyTracker != null && _dailyTracker.IsComplete;
            _rideCompletedChannel?.Raise(RideCompletedInfo.Create(
                Mathf.RoundToInt(fare.Total),
                fare.DistanceKm,
                fuelSpent,
                damage,
                targetMet));

            Log.Info("Missions",
                $"Ride #{_active.MissionId} complete ₹{fare.Total:0.00} " +
                $"(base {fare.BaseFare:0} +km {fare.DistanceCharge:0} +wait {fare.WaitingCharge:0} " +
                $"+smooth {fare.SmoothDrivingBonus:0} -col {fare.CollisionPenalty:0} +night {fare.NightSurcharge:0})");

            ClearActive();
        }

        void OnDamage(float damage01To100)
        {
            if (_active == null)
            {
                _lastDamage = damage01To100;
                return;
            }

            if (damage01To100 > _lastDamage + 0.01f)
                _active.RegisterCollision();
            _lastDamage = damage01To100;
        }

        void SetMissionState(RideMissionState state)
        {
            if (_active == null)
                return;
            _active.SetState(state);
            PublishState();
            PublishNav();
        }

        void PublishState()
        {
            if (_active == null || _rideStateChannel == null)
                return;

            float progress = _active.State switch
            {
                RideMissionState.Offered => 0f,
                RideMissionState.Accepted => 0.05f,
                RideMissionState.EnRouteToPickup => 0.25f,
                RideMissionState.Boarding => 0.4f,
                RideMissionState.EnRouteToDrop => 0.7f,
                RideMissionState.Completed => 1f,
                _ => 0f
            };

            _rideStateChannel.Raise(new RideStateChangedInfo(
                _active.MissionId,
                _active.ToStateId(),
                _active.CurrentNavigationTarget,
                progress,
                _active.FailReason));
        }

        void PublishNav()
        {
            if (_active == null || !HasActiveMission)
            {
                _navArrow?.Clear();
                _destinationMarker?.Hide();
                return;
            }

            Vector3 target = _active.CurrentNavigationTarget;
            string label = _active.State switch
            {
                RideMissionState.EnRouteToDrop => "Drop-off",
                RideMissionState.Boarding => "Boarding",
                _ => "Pickup"
            };

            if (_navArrow != null)
                _navArrow.PointTo(target, label);
            else if (_destinationMarker != null)
                _destinationMarker.Show(target, label);
        }

        void ClearActive()
        {
            _navArrow?.Clear();
            _destinationMarker?.Hide();
            _blocksRearViewChannel?.Raise(false);
            _active = null;
        }

        /// <summary>Dev/Economy harness: synthetic complete ride (raises FarePaid + RideCompleted).</summary>
        public void DebugStartAndComplete(int baseFare = 100, float distanceKm = 2.5f)
        {
            Vector3 origin = _vehicle != null ? _vehicle.transform.position : Vector3.zero;
            var request = new PassengerRequest(
                900000 + (Time.frameCount & 0xffff),
                origin,
                origin + Vector3.forward * Mathf.Max(10f, distanceKm * 1000f),
                1f,
                "debug");

            _active = new RideMission(_nextMissionId++, request);
            _fuel?.ResetSessionSpent();

            var fare = new FareBreakdown
            {
                MissionId = _active.MissionId,
                BaseFare = baseFare,
                DistanceCharge = 0f,
                WaitingCharge = 0f,
                SmoothDrivingBonus = 0f,
                CollisionPenalty = 0f,
                NightSurcharge = 0f,
                Total = baseFare,
                DistanceKm = distanceKm,
                WaitSeconds = 0f,
                CollisionCount = 0,
                IsNight = false
            };

            _active.Complete(fare);
            PublishState();

            float fuelSpent = _fuel != null ? _fuel.ConsumeSessionSpentAndReset() : 0f;
            float damage = _damage != null
                ? _damage.Damage
                : (_vehicle != null && _vehicle.Telemetry != null ? _vehicle.Telemetry.Damage : 0f);

            _farePaidChannel?.Raise(fare);
            bool targetMet = _dailyTracker != null && _dailyTracker.IsComplete;
            _rideCompletedChannel?.Raise(RideCompletedInfo.Create(
                baseFare,
                distanceKm,
                fuelSpent,
                damage,
                targetMet));

            Log.Info("Missions", $"Debug ride complete ₹{baseFare} dist={distanceKm:0.00}km");
            ClearActive();
        }
    }
}
