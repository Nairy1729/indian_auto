using AutoSim.Core.Monetisation;
using UnityEngine;

namespace AutoSim.UI
{
    public sealed class RemoveAdsButton : MonoBehaviour
    {
        public void OnClickPurchase() =>
            MonetisationServices.Purchases?.Purchase(Skus.RemoveAds);

        public void OnClickRestore() =>
            MonetisationServices.Purchases?.Restore();
    }
}
