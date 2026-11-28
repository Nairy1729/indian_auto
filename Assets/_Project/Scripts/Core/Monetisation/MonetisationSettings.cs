using UnityEngine;

namespace AutoSim.Core.Monetisation
{
    [CreateAssetMenu(menuName = "AutoSim/Settings/Monetisation Settings", fileName = "SO_MonetisationSettings")]
    public sealed class MonetisationSettings : ScriptableObject
    {
        [Header("Frequency cap")]
        public int maxRewardedPerSession = 4;
        public float minSecondsBetweenRewarded = 120f;

        [Header("Placements")]
        public int lowWalletRupees = 80;
        public float freeFuelLitres = 4f;

        [Header("Store")]
        public string privacyPolicyUrl = "https://example.com/autosim/privacy";
        [Tooltip("Google sample rewarded unit. Replace before a store build.")]
        public string rewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
        public string removeAdsSku = Skus.RemoveAds;
    }
}
