#if AUTOSIM_ADMOB
using System;
using AutoSim.Core.Logging;
using GoogleMobileAds.Api;

namespace AutoSim.Core.Monetisation
{
    /// <summary>
    /// Google Mobile Ads rewarded adapter. Compiled only when AUTOSIM_ADMOB is set
    /// and the OpenUPM package com.google.ads.mobile is installed. Do not add the
    /// define until that package resolves.
    /// </summary>
    public sealed class AdMobAdProvider : IAdProvider
    {
        readonly MonetisationSettings _settings;
        RewardedAd _rewarded;
        bool _ready;

        public AdMobAdProvider(MonetisationSettings settings) => _settings = settings;

        public void Initialize()
        {
            MobileAds.Initialize(_ => Load());
        }

        public bool IsRewardedReady(string placementId) =>
            _ready && _rewarded != null && _rewarded.CanShowAd();

        public void ShowRewarded(string placementId, Action onReward, Action<string> onFail)
        {
            if (!IsRewardedReady(placementId))
            {
                onFail?.Invoke("rewarded not ready");
                Load();
                return;
            }

            RewardedAd showing = _rewarded;
            _rewarded = null;
            _ready = false;

            showing.OnAdFullScreenContentFailed += error =>
            {
                onFail?.Invoke(error != null ? error.GetMessage() : "ad failed");
                Load();
            };
            showing.OnAdFullScreenContentClosed += () => Load();
            showing.Show(_ => onReward?.Invoke());
        }

        void Load()
        {
            string unit = _settings != null ? _settings.rewardedAdUnitId : string.Empty;
            if (string.IsNullOrEmpty(unit))
            {
                Log.Warn("Ads", "Rewarded ad unit id is empty.");
                _ready = false;
                return;
            }

            RewardedAd.Load(unit, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    _ready = false;
                    Log.Warn("Ads", error != null ? error.GetMessage() : "rewarded load returned null");
                    return;
                }

                _rewarded = ad;
                _ready = true;
                Log.Info("Ads", "Rewarded ad loaded.");
            });
        }
    }
}
#endif
