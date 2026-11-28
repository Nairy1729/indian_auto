using AutoSim.Core.Events;
using AutoSim.Core.Performance;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Camera
{
    /// <summary>
    /// Second camera into a 128×96 texture at 15 FPS.
    /// Medium and High quality only, Chase and Hood only. Medium drops the pedestrian layer.
    /// </summary>
    public sealed class RearViewMirror : MonoBehaviour
    {
        const int Width = 128;
        const int Height = 96;
        const float FrameSeconds = 1f / 15f;

        [SerializeField] CameraRig _rig;
        [SerializeField] BoolEventChannel _blocksRearView;
        [SerializeField] Renderer _quad;

        UnityEngine.Camera _mirrorCamera;
        RenderTexture _target;
        float _accum;
        bool _blocked;

        public RenderTexture Target => _target;

        void Awake()
        {
            _target = new RenderTexture(Width, Height, 16, RenderTextureFormat.Default)
            {
                name = "RT_RearMirror",
                useMipMap = false,
                autoGenerateMips = false
            };
            _target.Create();

            var camGo = new GameObject("RearMirrorCamera");
            camGo.transform.SetParent(transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.4f, -0.35f);
            camGo.transform.localRotation = Quaternion.Euler(8f, 180f, 0f);
            _mirrorCamera = camGo.AddComponent<UnityEngine.Camera>();
            _mirrorCamera.enabled = false;
            _mirrorCamera.targetTexture = _target;
            _mirrorCamera.fieldOfView = 55f;
            _mirrorCamera.nearClipPlane = 0.15f;
            _mirrorCamera.farClipPlane = 40f;
            _mirrorCamera.clearFlags = CameraClearFlags.SolidColor;
            _mirrorCamera.backgroundColor = new Color(0.15f, 0.16f, 0.18f);

            if (_quad != null)
            {
                var block = new MaterialPropertyBlock();
                _quad.GetPropertyBlock(block);
                block.SetTexture("_BaseMap", _target);
                block.SetTexture("_MainTex", _target);
                _quad.SetPropertyBlock(block);
            }
        }

        void OnEnable()
        {
            if (_blocksRearView != null)
                _blocksRearView.Raised += OnBlocked;
        }

        void OnDisable()
        {
            if (_blocksRearView != null)
                _blocksRearView.Raised -= OnBlocked;
        }

        void OnDestroy()
        {
            if (_target != null)
            {
                _target.Release();
                Destroy(_target);
            }
        }

        void OnBlocked(bool blocked) => _blocked = blocked;

        void LateUpdate()
        {
            if (_mirrorCamera == null)
                return;
            if (!ShouldRender())
                return;

            _accum += Time.unscaledDeltaTime;
            if (_accum < FrameSeconds)
                return;
            _accum = 0f;
            ApplyCulling();
            _mirrorCamera.Render();
        }

        bool ShouldRender()
        {
            if (_blocked || !PerformanceGuards.MirrorsEnabled)
                return false;
            if (_rig != null && _rig.Mode == CameraMode.Orbit)
                return false;
            int quality = 1;
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                quality = save.Data.Settings.GraphicsQuality;
            return quality >= 1;
        }

        void ApplyCulling()
        {
            int mask = ~0;
            int quality = 1;
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                quality = save.Data.Settings.GraphicsQuality;
            if (quality < 2)
            {
                int pedestrians = LayerMask.NameToLayer("Pedestrians");
                if (pedestrians >= 0)
                    mask &= ~(1 << pedestrians);
            }

            int ui = LayerMask.NameToLayer("UI");
            if (ui >= 0)
                mask &= ~(1 << ui);
            _mirrorCamera.cullingMask = mask;
        }
    }
}