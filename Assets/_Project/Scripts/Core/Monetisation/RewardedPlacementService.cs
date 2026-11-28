using System;
using AutoSim.Core.Logging;
using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Core.Monetisation
{
    /// <summary>
    /// Rewarded placements only. Shows an ad only after the ride/speed gate, the
    /// frequency cap, and the placement rule. Remove-ads grants the reward and
    /// does not call the provider.
    /// </summary>
    public sealed class RewardedPlacementService
    {
        readonly IAdProvider _ads;
        readonly MonetisationSettings _settings;
        readonly ConsentService _consent;
        int _shownThisSession;
        float _lastShownAt = -9999f;
        int _lastFareRupees;
        bool _fareAlreadyDoubled;

        public RewardedPlacementService(IAdProvider ads, MonetisationSettings settings, ConsentService consent)
        {
            _ads = ads;
            _settings = settings;
            _consent = consent;
        }

        public void NoteFare(float total)
        {
            _lastFareRupees = Mathf.Max(0, Mathf.RoundToInt(total));
            _fareAlreadyDoubled = false;
        }

        public bool IsReady(string placementId)
        {
            return TryPrepare(placementId, out _);
        }

        public void Request(string placementId, Action onGranted, Action<string> onFail)
        {
            if (!TryPrepare(placementId, out string reason))
            {
                onFail?.Invoke(reason);
                return;
            }

            if (_consent != null && _consent.RemoveAds)
            {
                NoteImpression();
                Grant(placementId);
                onGranted?.Invoke();
                return;
            }

            if (_ads == null)
            {
                onFail?.Invoke("no ad provider");
                return;
            }

            _ads.ShowRewarded(placementId, () =>
            {
                NoteImpression();
                Grant(placementId);
                onGranted?.Invoke();
            }, onFail);
        }

        bool TryPrepare(string placementId, out string reason)
        {
            if (!AdGate.Allows(out reason))
                return false;

            if (_consent == null || !_consent.Completed || !_consent.AgeConfirmed)
            {
                reason = "consent incomplete";
                return false;
            }

            int cap = _settings != null ? Mathf.Max(1, _settings.maxRewardedPerSession) : 1;
            float gap = _settings != null ? Mathf.Max(0f, _settings.minSecondsBetweenRewarded) : 0f;
            if (_shownThisSession >= cap)
            {
                reason = "frequency cap";
                return false;
            }

            if (Time.unscaledTime - _lastShownAt < gap)
            {
                reason = "too soon";
                return false;
            }

            if (!PlacementAllows(placementId, out reason))
                return false;

            bool removed = _consent.RemoveAds;
            if (!removed && (_ads == null || !_ads.IsRewardedReady(placementId)))
            {
                reason = "not ready";
                return false;
            }

            reason = null;
            return true;
        }

        bool PlacementAllows(string placementId, out string reason)
        {
            if (placementId == RewardedPlacements.DoubleFare)
            {
                if (_lastFareRupees <= 0 || _fareAlreadyDoubled)
                {
                    reason = "no fare to double";
                    return false;
                }
            }
            else if (placementId == RewardedPlacements.FreeFuel)
            {
                int low = _settings != null ? _settings.lowWalletRupees : 80;
                if (GameServices.Garage == null)
                {
                    reason = "wallet unknown";
                    return false;
                }

                if (GameServices.Garage.Balance >= low)
                {
                    reason = "wallet not low";
                    return false;
                }
            }
            else if (placementId != RewardedPlacements.SkipRepairWait)
            {
                reason = "unknown placement";
                return false;
            }

            reason = null;
            return true;
        }

        void NoteImpression()
        {
            _shownThisSession++;
            _lastShownAt = Time.unscaledTime;
        }

        void Grant(string placementId)
        {
            IRewardGrants grants = GameServices.Rewards;
            if (grants == null)
            {
                Log.Warn("Ads", $"Granted '{placementId}' but no reward listener is registered.");
                return;
            }

            if (placementId == RewardedPlacements.DoubleFare)
            {
                grants.CreditRupees(_lastFareRupees, RewardedPlacements.DoubleFare);
                _fareAlreadyDoubled = true;
            }
            else if (placementId == RewardedPlacements.FreeFuel)
            {
                float litres = _settings != null ? _settings.freeFuelLitres : 4f;
                grants.GrantFuelLitres(litres, RewardedPlacements.FreeFuel);
            }
            else if (placementId == RewardedPlacements.SkipRepairWait)
            {
                grants.SkipRepairWait();
            }
        }
    }
}
