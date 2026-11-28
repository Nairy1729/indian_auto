using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>Stub loading overlay bound to SceneFlowService progress.</summary>
    public sealed class LoadingScreen : MonoBehaviour
    {
        [SerializeField] GameObject _root;
        [SerializeField] Image _fillBar;
        [SerializeField] Text _label;
        [SerializeField] string[] _tipKeys =
        {
            "tip_01", "tip_02", "tip_03", "tip_04", "tip_05", "tip_06"
        };
        [SerializeField] string _loadingFormat = "Loading… {0:0}%";
        float _tipTimer;
        int _tipIndex;

        void OnEnable()
        {
            if (GameServices.TryGetSceneFlow(out ISceneFlowService flow))
            {
                flow.ProgressChanged += OnProgress;
                flow.LoadCompleted += OnCompleted;
                SetVisible(flow.IsLoading);
                OnProgress(flow.Progress);
            }
            else
            {
                SetVisible(false);
            }
        }

        void OnDisable()
        {
            if (GameServices.TryGetSceneFlow(out ISceneFlowService flow))
            {
                flow.ProgressChanged -= OnProgress;
                flow.LoadCompleted -= OnCompleted;
            }
        }

        void Update()
        {
            if (_root != null && !_root.activeSelf)
                return;
            _tipTimer -= Time.unscaledDeltaTime;
            if (_tipTimer > 0f || _tipKeys == null || _tipKeys.Length == 0 || _label == null)
                return;
            _tipTimer = 3.5f;
            _tipIndex = (_tipIndex + 1) % _tipKeys.Length;
            string tip = GameServices.Localization != null
                ? GameServices.Localization.Get(_tipKeys[_tipIndex])
                : _tipKeys[_tipIndex];
            float progress = 0f;
            if (GameServices.TryGetSceneFlow(out ISceneFlowService flow))
                progress = flow.Progress;
            _label.text = string.Format(_loadingFormat, progress * 100f) + "\n" + tip;
        }

        void OnProgress(float progress)
        {
            SetVisible(true);
            if (_fillBar != null)
                _fillBar.fillAmount = Mathf.Clamp01(progress);
            if (_label != null && (_tipKeys == null || _tipKeys.Length == 0))
                _label.text = string.Format(_loadingFormat, progress * 100f);
        }

        void OnCompleted() => SetVisible(false);

        void SetVisible(bool visible)
        {
            if (_root != null)
                _root.SetActive(visible);
        }
    }
}
