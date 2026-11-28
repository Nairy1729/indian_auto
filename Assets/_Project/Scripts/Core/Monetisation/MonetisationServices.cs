using System;

namespace AutoSim.Core.Monetisation
{
    /// <summary>Locator for the boot-registered monetisation objects. Cleared with the bootstrap.</summary>
    public static class MonetisationServices
    {
        public static ConsentService Consent { get; private set; }
        public static IPurchaseProvider Purchases { get; private set; }
        public static RewardedPlacementService Rewarded { get; private set; }

        public static bool RemoveAds => Consent != null && Consent.RemoveAds;

        public static void Register(
            ConsentService consent,
            IPurchaseProvider purchases,
            RewardedPlacementService rewarded)
        {
            Consent = consent;
            Purchases = purchases;
            Rewarded = rewarded;
        }

        public static void Clear()
        {
            Consent = null;
            Purchases = null;
            Rewarded = null;
        }

        public static bool IsRewardedReady(string placementId) =>
            Rewarded != null && Rewarded.IsReady(placementId);

        public static void RequestRewarded(string placementId, Action onGranted, Action<string> onFail)
        {
            if (Rewarded == null)
            {
                onFail?.Invoke("monetisation not booted");
                return;
            }

            Rewarded.Request(placementId, onGranted, onFail);
        }
    }
}
