using System;
using AutoSim.Core.Logging;

namespace AutoSim.Core.Monetisation
{
    /// <summary>Default provider. Logs and never grants. No SDK calls.</summary>
    public sealed class NullAdProvider : IAdProvider
    {
        public void Initialize() => Log.Info("Ads", "NullAdProvider.Initialize (no SDK).");

        public bool IsRewardedReady(string placementId) => false;

        public void ShowRewarded(string placementId, Action onReward, Action<string> onFail)
        {
            Log.Info("Ads", $"NullAdProvider.ShowRewarded '{placementId}' — no ad shown.");
            onFail?.Invoke("no ad sdk");
        }
    }
}
