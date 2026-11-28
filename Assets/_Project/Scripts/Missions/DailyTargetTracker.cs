using System;

using AutoSim.Core.Events;

using AutoSim.Core.Logging;

using AutoSim.Core.Save;

using AutoSim.Core.Services;

using UnityEngine;



namespace AutoSim.Missions

{

    public sealed class DailyTargetTracker : MonoBehaviour

    {

        [SerializeField] DailyTarget _target;

        [SerializeField] FarePaidEventChannel _farePaidChannel;

        [SerializeField] RideCompletedEventChannel _rideCompletedChannel;

        [SerializeField] DayEndedEventChannel _dayEndedChannel;



        int _ridesCompleted;

        float _earnings;

        float _periodElapsed;

        bool _periodEnded;



        public DailyTarget Target => _target;

        public int RidesCompleted => _ridesCompleted;

        public float Earnings => _earnings;

        public bool PeriodEnded => _periodEnded;

        public float RideProgress01 =>

            _target != null && _target.TargetRides > 0

                ? Mathf.Clamp01((float)_ridesCompleted / _target.TargetRides)

                : 0f;

        public float EarningsProgress01 =>

            _target != null && _target.TargetEarnings > 0f

                ? Mathf.Clamp01(_earnings / _target.TargetEarnings)

                : 0f;

        public bool IsComplete =>

            _target != null &&

            _ridesCompleted >= _target.TargetRides &&

            _earnings >= _target.TargetEarnings;



        public event Action ProgressChanged;



        public void Configure(

            DailyTarget target,

            FarePaidEventChannel farePaidChannel,

            RideCompletedEventChannel rideCompleted = null,

            DayEndedEventChannel dayEnded = null)

        {

            _target = target;

            _farePaidChannel = farePaidChannel;

            _rideCompletedChannel = rideCompleted;

            _dayEndedChannel = dayEnded;

        }



        void OnEnable()

        {

            if (_farePaidChannel != null)

                _farePaidChannel.Raised += OnFarePaid;

            if (_rideCompletedChannel != null)

                _rideCompletedChannel.Raised += OnRideCompleted;

        }



        void OnDisable()

        {

            if (_farePaidChannel != null)

                _farePaidChannel.Raised -= OnFarePaid;

            if (_rideCompletedChannel != null)

                _rideCompletedChannel.Raised -= OnRideCompleted;

        }



        void Update()

        {

            if (_periodEnded || _target == null || _target.PeriodMinutes <= 0f)

                return;

            if (GameServices.Pause != null && GameServices.Pause.IsPaused)

                return;



            _periodElapsed += Time.unscaledDeltaTime;

            if (_periodElapsed >= _target.PeriodMinutes * 60f)

                EndPeriod("timer");

        }



        public void ResetDay()

        {

            _ridesCompleted = 0;

            _earnings = 0f;

            _periodElapsed = 0f;

            _periodEnded = false;

            ProgressChanged?.Invoke();

        }



        public void RecordRide(float fareTotal)

        {

            if (_periodEnded)

                return;



            _ridesCompleted++;

            _earnings += Mathf.Max(0f, fareTotal);

            ProgressChanged?.Invoke();

            Log.Info("Missions",

                $"Daily {_ridesCompleted}/{(_target != null ? _target.TargetRides : 0)} rides, " +

                $"₹{_earnings:0}/{(_target != null ? _target.TargetEarnings : 0f):0}");



            if (IsComplete)

                EndPeriod("target-met");

        }



        /// <summary>Force end-of-day (debug / menu).</summary>

        public void EndPeriod(string reason = "manual")

        {

            if (_periodEnded)

                return;



            _periodEnded = true;

            EndOfDaySummary summary = null;

            if (GameServices.TryGetSave(out ISaveService save))

            {

                summary = save.Data.DaySummary;

                if (summary != null)

                {

                    summary.DailyTargetMet = IsComplete || summary.DailyTargetMet;

                    summary.RecalcNet();

                    save.Save();

                }

            }



            _dayEndedChannel?.Raise(summary ?? new EndOfDaySummary());

            ProgressChanged?.Invoke();

            Log.Info("Missions", $"Day period ended ({reason}).");

        }



        void OnFarePaid(FareBreakdown breakdown) => RecordRide(breakdown.Total);



        void OnRideCompleted(RideCompletedInfo info)

        {

            if (_farePaidChannel != null)

                return;

            RecordRide(info.FareEarned);

        }

    }

}

