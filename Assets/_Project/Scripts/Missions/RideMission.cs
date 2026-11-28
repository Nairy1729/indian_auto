using System;
using AutoSim.Core.Events;
using AutoSim.Passenger;
using UnityEngine;

namespace AutoSim.Missions
{
    public sealed class RideMission
    {
        public int MissionId { get; }
        public PassengerRequest Request { get; }
        public RideMissionState State { get; private set; }

        public float DistanceDrivenKm { get; private set; }
        public float WaitSeconds { get; private set; }
        public int CollisionCount { get; private set; }
        public float SmoothSamples { get; private set; }
        public float HarshSamples { get; private set; }
        public FareBreakdown FinalFare { get; private set; }
        public string FailReason { get; private set; }

        Vector3 _lastSamplePos;
        bool _hasLastSample;
        float _lastSpeedKmh;

        public event Action<RideMission, RideMissionState> StateChanged;

        public RideMission(int missionId, PassengerRequest request)
        {
            MissionId = missionId;
            Request = request;
            State = RideMissionState.Offered;
        }

        public Vector3 CurrentNavigationTarget =>
            State switch
            {
                RideMissionState.Offered => Request.PickupPosition,
                RideMissionState.Accepted => Request.PickupPosition,
                RideMissionState.EnRouteToPickup => Request.PickupPosition,
                RideMissionState.Boarding => Request.PickupPosition,
                RideMissionState.EnRouteToDrop => Request.DropoffPosition,
                _ => Request.DropoffPosition
            };

        public float SmoothDriving01
        {
            get
            {
                float total = SmoothSamples + HarshSamples;
                if (total <= 0.001f)
                    return 1f;
                return Mathf.Clamp01(SmoothSamples / total);
            }
        }

        public void SetState(RideMissionState state)
        {
            if (State == state)
                return;
            State = state;
            StateChanged?.Invoke(this, state);
        }

        public void Fail(string reason)
        {
            FailReason = reason;
            SetState(RideMissionState.Failed);
        }

        public void Complete(FareBreakdown fare)
        {
            FinalFare = fare;
            SetState(RideMissionState.Completed);
        }

        public void RegisterCollision()
        {
            if (State is RideMissionState.EnRouteToPickup or RideMissionState.Boarding
                or RideMissionState.EnRouteToDrop or RideMissionState.Accepted)
                CollisionCount++;
        }

        public void SampleMotion(Vector3 worldPos, float speedKmh, float waitingSpeedThresholdKmh, float dt)
        {
            if (State != RideMissionState.EnRouteToDrop && State != RideMissionState.EnRouteToPickup)
            {
                _lastSamplePos = worldPos;
                _hasLastSample = true;
                _lastSpeedKmh = speedKmh;
                return;
            }

            if (_hasLastSample)
            {
                float deltaM = Vector3.Distance(_lastSamplePos, worldPos);
                DistanceDrivenKm += deltaM / 1000f;
            }

            _lastSamplePos = worldPos;
            _hasLastSample = true;

            float accel = Mathf.Abs(speedKmh - _lastSpeedKmh) / Mathf.Max(0.001f, dt);
            _lastSpeedKmh = speedKmh;

            if (accel > 25f)
                HarshSamples += dt;
            else
                SmoothSamples += dt;

            if (State == RideMissionState.EnRouteToDrop && speedKmh < waitingSpeedThresholdKmh)
                WaitSeconds += dt;
        }

        public RideMissionStateId ToStateId() => (RideMissionStateId)(int)State;

        public RideOfferInfo ToOfferInfo(float estMin, float estMax) =>
            new RideOfferInfo(
                MissionId,
                Request.PickupPosition,
                Request.DropoffPosition,
                estMin,
                estMax,
                Request.Label);
    }
}
