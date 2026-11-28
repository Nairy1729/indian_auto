using AutoSim.Core.Logging;
using AutoSim.Core.Monetisation;
using UnityEngine;

namespace AutoSim.UI
{
    /// <summary>One rewarded placement. Does not call an ad SDK itself.</summary>
    public sealed class RewardedOfferButton : MonoBehaviour
    {
        [SerializeField] string _placementId = RewardedPlacements.DoubleFare;

        public void OnClick()
        {
            MonetisationServices.RequestRewarded(
                _placementId,
                () => Log.Info("Ads", $"Reward granted: {_placementId}"),
                reason => Log.Info("Ads", $"Reward blocked ({_placementId}): {reason}"));
        }
    }
}
