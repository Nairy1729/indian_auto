#if UNITY_EDITOR
using System;
using System.Collections;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Core.Monetisation
{
    /// <summary>Editor stand-in: waits 3 seconds, then grants. Not used in player builds.</summary>
    public sealed class EditorFakeAdProvider : IAdProvider
    {
        readonly MonoBehaviour _runner;
        bool _busy;

        public EditorFakeAdProvider(MonoBehaviour runner) => _runner = runner;

        public void Initialize() => Log.Info("Ads", "EditorFakeAdProvider ready (3s delay).");

        public bool IsRewardedReady(string placementId) => !_busy && _runner != null;

        public void ShowRewarded(string placementId, Action onReward, Action<string> onFail)
        {
            if (_runner == null)
            {
                onFail?.Invoke("no runner");
                return;
            }

            if (_busy)
            {
                onFail?.Invoke("ad already showing");
                return;
            }

            _runner.StartCoroutine(WaitThenGrant(placementId, onReward));
        }

        IEnumerator WaitThenGrant(string placementId, Action onReward)
        {
            _busy = true;
            Log.Info("Ads", $"Editor fake rewarded '{placementId}' — 3s.");
            yield return new WaitForSecondsRealtime(3f);
            _busy = false;
            onReward?.Invoke();
        }
    }
}
#endif
