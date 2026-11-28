using AutoSim.Core.Events;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.World
{
    /// <summary>Screen-space drops. Visible only while the hood-camera bool channel is true and wetness &gt; 0.</summary>
    public sealed class WindshieldRainOverlay : MonoBehaviour
    {
        [SerializeField] BoolEventChannel _hoodActiveChannel;
        [SerializeField] FloatEventChannel _wetnessChannel;
        [SerializeField] CanvasGroup _group;

        bool _hood;
        float _wetness;

        public void Configure(BoolEventChannel hood, FloatEventChannel wetness, CanvasGroup group)
        {
            _hoodActiveChannel = hood;
            _wetnessChannel = wetness;
            _group = group;
        }

        void OnEnable()
        {
            if (_hoodActiveChannel != null)
                _hoodActiveChannel.Raised += OnHood;
            if (_wetnessChannel != null)
                _wetnessChannel.Raised += OnWet;
            Apply();
        }

        void OnDisable()
        {
            if (_hoodActiveChannel != null)
                _hoodActiveChannel.Raised -= OnHood;
            if (_wetnessChannel != null)
                _wetnessChannel.Raised -= OnWet;
        }

        void OnHood(bool hood)
        {
            _hood = hood;
            Apply();
        }

        void OnWet(float wetness)
        {
            _wetness = wetness;
            Apply();
        }

        void Apply()
        {
            if (_group == null)
                return;
            _group.alpha = _hood ? Mathf.Clamp01(_wetness) * 0.55f : 0f;
            _group.blocksRaycasts = false;
            _group.interactable = false;
        }
    }
}
