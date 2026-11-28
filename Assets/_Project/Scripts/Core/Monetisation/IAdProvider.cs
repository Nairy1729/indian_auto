using System;

namespace AutoSim.Core.Monetisation
{
    /// <summary>Rewarded ads only. Callers go through the placement service, which enforces the ride and speed gate.</summary>
    public interface IAdProvider
    {
        void Initialize();
        bool IsRewardedReady(string placementId);
        void ShowRewarded(string placementId, Action onReward, Action<string> onFail);
    }
}
