using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Economy
{
    /// <summary>Driver rating 1–5 moving average. Premium queues ask UnlockSystem via rating.</summary>
    public sealed class ReputationSystem : MonoBehaviour
    {
        public const float PremiumRating = 4f;

        [SerializeField] FloatEventChannel _ratingChanged;
        [SerializeField] UnlockSystem _unlocks;
        [SerializeField] float _rating = 3.5f;
        [SerializeField] int _samples = 1;
        [SerializeField] int _declineStreak;

        public static ReputationSystem Active { get; private set; }

        public float Rating => _rating;
        public int DeclineStreak => _declineStreak;

        public void Configure(FloatEventChannel ratingChanged, UnlockSystem unlocks)
        {
            _ratingChanged = ratingChanged;
            _unlocks = unlocks;
        }

        void OnEnable()
        {
            Active = this;
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
            {
                float loaded = save.Data.Settings.DriverRating;
                _rating = loaded < 1f ? 3.5f : Mathf.Clamp(loaded, 1f, 5f);
                _declineStreak = save.Data.Settings.DeclineStreak;
            }

            RefreshPremiumUnlock();
            _ratingChanged?.Raise(_rating);
        }

        void OnDisable()
        {
            if (Active == this)
                Active = null;
        }

        public bool CanUsePremiumQueue() => _rating >= PremiumRating;

        public void RegisterDecline()
        {
            _declineStreak++;
            if (_declineStreak >= 3)
            {
                Nudge(-0.15f);
                _declineStreak = 0;
                Log.Info("Economy", "Three declines in a row — rating tick down.");
            }

            Persist();
        }

        public void RegisterAccept()
        {
            _declineStreak = 0;
            Persist();
        }

        public void RecordRide(float smoothness01, int collisions, bool speeding, int hornPresses, bool negotiatedWell, bool onTime)
        {
            float sample = 3.2f;
            sample += Mathf.Clamp01(smoothness01) * 1.2f;
            sample -= Mathf.Clamp(collisions, 0, 4) * 0.35f;
            if (speeding) sample -= 0.25f;
            if (hornPresses > 8) sample -= 0.4f;
            else if (hornPresses > 4) sample -= 0.15f;
            if (negotiatedWell) sample += 0.2f;
            if (onTime) sample += 0.35f;
            sample = Mathf.Clamp(sample, 1f, 5f);

            _samples = Mathf.Max(1, _samples + 1);
            _rating = Mathf.Clamp((_rating * (_samples - 1) + sample) / _samples, 1f, 5f);
            RefreshPremiumUnlock();
            _ratingChanged?.Raise(_rating);
            Persist();
            Log.Info("Economy", $"Rating {_rating:0.00} after ride sample {sample:0.00}");
        }

        public float CounterChance(float patience01)
        {
            return Mathf.Clamp01(patience01 * 0.55f + (_rating / 5f) * 0.45f);
        }

        void Nudge(float delta)
        {
            _rating = Mathf.Clamp(_rating + delta, 1f, 5f);
            _ratingChanged?.Raise(_rating);
            RefreshPremiumUnlock();
        }

        void RefreshPremiumUnlock()
        {
            if (_unlocks == null)
                return;
            if (_rating >= PremiumRating)
                _unlocks.Unlock("premium_queue");
        }

        void Persist()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            save.Data.Settings.DriverRating = _rating;
            save.Data.Settings.DeclineStreak = _declineStreak;
            save.Save();
        }
    }
}
