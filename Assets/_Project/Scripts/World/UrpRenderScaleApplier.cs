using AutoSim.Core.Performance;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace AutoSim.World
{
    /// <summary>Writes PerformanceService render scale onto the active URP asset and restores it on exit.</summary>
    public sealed class UrpRenderScaleApplier : MonoBehaviour
    {
        UniversalRenderPipelineAsset _asset;
        float _baseline = 1f;
        System.Action<float> _apply;

        void OnEnable()
        {
            _asset = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
            if (_asset != null)
                _baseline = _asset.renderScale;
            _apply = ApplyScale;
            RenderScaleRouter.Apply = _apply;
            ApplyScale(RenderScaleRouter.Current);
        }

        void OnDisable()
        {
            if (RenderScaleRouter.Apply == _apply)
                RenderScaleRouter.Apply = null;
            if (_asset != null)
                _asset.renderScale = _baseline;
        }

        void ApplyScale(float scale)
        {
            if (_asset == null)
                return;
            _asset.renderScale = Mathf.Clamp(scale, 0.7f, 1f);
        }
    }
}
