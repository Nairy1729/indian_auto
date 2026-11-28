using System.IO;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>Pauses, orbits a free camera, hides the driving HUD, writes a PNG.</summary>
    public sealed class PhotoModeController : MonoBehaviour
    {
        [SerializeField] Transform _pivot;
        [SerializeField] CanvasGroup _hud;
        [SerializeField] GameObject _chrome;
        [SerializeField] Slider _fovSlider;
        [SerializeField] Slider _rollSlider;

        UnityEngine.Camera _camera;
        bool _active;
        float _yaw = 20f;
        float _pitch = 15f;
        float _distance = 6f;
        Vector2 _lastPointer;

        void Awake()
        {
            var go = new GameObject("PhotoCamera");
            go.transform.SetParent(transform, false);
            _camera = go.AddComponent<UnityEngine.Camera>();
            _camera.enabled = false;
            _camera.clearFlags = CameraClearFlags.Skybox;
            _camera.fieldOfView = 40f;
            if (_chrome != null)
                _chrome.SetActive(false);
        }

        public void Enter()
        {
            _active = true;
            GameServices.Pause?.Pause();
            if (_hud != null)
            {
                _hud.alpha = 0f;
                _hud.blocksRaycasts = false;
            }

            if (_chrome != null)
                _chrome.SetActive(true);
            _camera.enabled = true;
        }

        public void Exit()
        {
            _active = false;
            _camera.enabled = false;
            if (_chrome != null)
                _chrome.SetActive(false);
            if (_hud != null)
            {
                _hud.alpha = 1f;
                _hud.blocksRaycasts = true;
            }

            GameServices.Pause?.Resume();
        }

        public void OnFovChanged(float value)
        {
            if (_camera != null)
                _camera.fieldOfView = Mathf.Clamp(value, 15f, 80f);
        }

        public void OnRollChanged(float value)
        {
            if (_camera != null)
                _camera.transform.localRotation = Quaternion.Euler(_pitch, _yaw, value);
        }

        void Update()
        {
            if (!_active || _pivot == null || _camera == null)
                return;
            if (PointerDown())
            {
                Vector2 now = PointerPosition();
                Vector2 delta = now - _lastPointer;
                _lastPointer = now;
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (delta.sqrMagnitude > 0.01f && !overUi)
                {
                    _yaw += delta.x * 0.2f;
                    _pitch = Mathf.Clamp(_pitch - delta.y * 0.15f, -20f, 60f);
                }
            }
            else
            {
                _lastPointer = PointerPosition();
            }

            float roll = _rollSlider != null ? _rollSlider.value : 0f;
            float fov = _fovSlider != null ? _fovSlider.value : _camera.fieldOfView;
            Quaternion orbit = Quaternion.Euler(_pitch, _yaw, roll);
            _camera.transform.position = _pivot.position + orbit * new Vector3(0f, 0.5f, -_distance);
            _camera.transform.rotation = orbit;
            _camera.fieldOfView = Mathf.Clamp(fov, 15f, 80f);
        }

        public void Capture()
        {
            if (_camera == null)
                return;
            var rt = new RenderTexture(Screen.width, Screen.height, 24);
            _camera.targetTexture = rt;
            _camera.Render();
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = rt;
            var image = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            image.Apply();
            RenderTexture.active = previous;
            _camera.targetTexture = null;
            byte[] png = image.EncodeToPNG();
            Destroy(image);
            rt.Release();
            Destroy(rt);

            string dir = Path.Combine(Application.persistentDataPath, "Screenshots");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "autosim_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
            File.WriteAllBytes(path, png);
            AndroidGallerySaver.TryInsert(path);
        }

        static bool PointerDown()
        {
            if (UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.isPressed)
                return true;
            var touch = UnityEngine.InputSystem.Touchscreen.current;
            return touch != null && touch.primaryTouch.press.isPressed;
        }

        static Vector2 PointerPosition()
        {
            if (UnityEngine.InputSystem.Touchscreen.current != null &&
                UnityEngine.InputSystem.Touchscreen.current.primaryTouch.press.isPressed)
                return UnityEngine.InputSystem.Touchscreen.current.primaryTouch.position.ReadValue();
            if (UnityEngine.InputSystem.Mouse.current != null)
                return UnityEngine.InputSystem.Mouse.current.position.ReadValue();
            return Vector2.zero;
        }
    }
}
