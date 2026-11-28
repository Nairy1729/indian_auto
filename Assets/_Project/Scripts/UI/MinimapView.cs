using AutoSim.Core.Navigation;
using AutoSim.Core.Performance;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>Top-down ortho camera into a texture at 10 FPS on Medium and High. Low quality keeps the compass only.</summary>
    public sealed class MinimapView : MonoBehaviour
    {
        const float FrameSeconds = 0.1f;

        [SerializeField] Transform _follow;
        [SerializeField] MonoBehaviour _navigation;
        [SerializeField] RawImage _mapImage;
        [SerializeField] RectTransform _compassNeedle;
        [SerializeField] int _textureSize = 256;
        [SerializeField] float _orthoSize = 45f;

        UnityEngine.Camera _camera;
        RenderTexture _target;
        float _accum;
        INavigationArrowTarget _arrow;

        void Awake()
        {
            _target = new RenderTexture(_textureSize, _textureSize, 16) { name = "RT_Minimap" };
            var go = new GameObject("MinimapCamera");
            go.transform.SetParent(transform, false);
            _camera = go.AddComponent<UnityEngine.Camera>();
            _camera.orthographic = true;
            _camera.orthographicSize = _orthoSize;
            _camera.nearClipPlane = 0.3f;
            _camera.farClipPlane = 200f;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(0.12f, 0.16f, 0.12f);
            _camera.enabled = false;
            _camera.targetTexture = _target;
            if (_mapImage != null)
                _mapImage.texture = _target;
            _arrow = _navigation as INavigationArrowTarget;
        }

        void OnDestroy()
        {
            if (_target != null)
            {
                _target.Release();
                Destroy(_target);
            }
        }

        void LateUpdate()
        {
            bool map = QualityAllowsMap();
            if (_mapImage != null)
                _mapImage.enabled = map;
            if (map && _follow != null && _camera != null)
            {
                _camera.transform.position = _follow.position + Vector3.up * 80f;
                _camera.transform.rotation = Quaternion.Euler(90f, _follow.eulerAngles.y, 0f);
                _accum += Time.unscaledDeltaTime;
                if (_accum >= FrameSeconds)
                {
                    _accum = 0f;
                    _camera.Render();
                }
            }

            if (_compassNeedle == null || _follow == null || _arrow == null || !_arrow.HasTarget)
                return;
            Vector3 flat = _arrow.WorldPosition - _follow.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.01f)
                return;
            float angle = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg - _follow.eulerAngles.y;
            _compassNeedle.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }

        static bool QualityAllowsMap()
        {
            int quality = 1;
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                quality = save.Data.Settings.GraphicsQuality;
            return quality >= 1 && PerformanceGuards.MinimapEnabled;
        }
    }
}
