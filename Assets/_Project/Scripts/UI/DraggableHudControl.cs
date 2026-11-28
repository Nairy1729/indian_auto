using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace AutoSim.UI
{
    /// <summary>Drag, pinch-scale, and snap while control-layout edit mode is on. Saved per scheme.</summary>
    public sealed class DraggableHudControl : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public const float SnapPixels = 16f;

        [SerializeField] string _id;
        [SerializeField] RectTransform _rect;

        Vector2 _defaultPosition;
        float _defaultScale = 1f;
        int _secondPointer = -1;
        float _pinchStartDistance;
        float _pinchStartScale;

        public string Id => string.IsNullOrEmpty(_id) ? name : _id;

        void OnEnable() => EnhancedTouchSupport.Enable();

        void Awake()
        {
            if (_rect == null)
                _rect = transform as RectTransform;
            if (_rect != null)
            {
                _defaultPosition = _rect.anchoredPosition;
                _defaultScale = _rect.localScale.x;
            }

            Load();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!ControlLayoutEditor.Editing || _rect == null)
                return;
            _secondPointer = -1;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!ControlLayoutEditor.Editing || _rect == null)
                return;

            if (TryPinch(eventData))
                return;

            _rect.anchoredPosition += eventData.delta / CanvasScale();
            _rect.anchoredPosition = Snap(_rect.anchoredPosition);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (ControlLayoutEditor.Editing)
                Save();
        }

        public void ResetLayout()
        {
            if (_rect == null)
                return;
            _rect.anchoredPosition = _defaultPosition;
            _rect.localScale = Vector3.one * _defaultScale;
            Save();
        }

        bool TryPinch(PointerEventData eventData)
        {
            if (Touch.activeTouches.Count < 2)
                return false;
            Touch a = Touch.activeTouches[0];
            Touch b = Touch.activeTouches[1];
            float distance = Vector2.Distance(a.position, b.position);
            if (_secondPointer != b.fingerId)
            {
                _secondPointer = b.fingerId;
                _pinchStartDistance = Mathf.Max(8f, distance);
                _pinchStartScale = _rect.localScale.x;
            }

            float scale = Mathf.Clamp(_pinchStartScale * (distance / _pinchStartDistance), 0.5f, 2.2f);
            _rect.localScale = Vector3.one * scale;
            return true;
        }

        void Load()
        {
            if (_rect == null || !GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            ControlLayoutEntry[] entries = EntriesFor(save.Data.Settings);
            if (entries == null)
                return;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i] == null || entries[i].Id != Id)
                    continue;
                _rect.anchoredPosition = new Vector2(entries[i].AnchoredX, entries[i].AnchoredY);
                float scale = entries[i].Scale < 0.2f ? 1f : entries[i].Scale;
                _rect.localScale = Vector3.one * scale;
                return;
            }
        }

        void Save()
        {
            if (_rect == null || !GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            PlayerSettingsData settings = save.Data.Settings;
            int scheme = settings.ControlScheme;
            ControlLayoutEntry[] entries = EntriesFor(settings) ?? System.Array.Empty<ControlLayoutEntry>();
            int found = -1;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i] != null && entries[i].Id == Id)
                {
                    found = i;
                    break;
                }
            }

            if (found < 0)
            {
                var grown = new ControlLayoutEntry[entries.Length + 1];
                for (int i = 0; i < entries.Length; i++)
                    grown[i] = entries[i];
                found = entries.Length;
                grown[found] = new ControlLayoutEntry { Id = Id };
                entries = grown;
            }

            entries[found].Id = Id;
            entries[found].AnchoredX = _rect.anchoredPosition.x;
            entries[found].AnchoredY = _rect.anchoredPosition.y;
            entries[found].Scale = _rect.localScale.x;
            if (scheme == 1)
                settings.LayoutWheel = entries;
            else if (scheme == 2)
                settings.LayoutTilt = entries;
            else
                settings.LayoutButtons = entries;
            save.Save();
        }

        static ControlLayoutEntry[] EntriesFor(PlayerSettingsData settings)
        {
            if (settings.ControlScheme == 1)
                return settings.LayoutWheel;
            if (settings.ControlScheme == 2)
                return settings.LayoutTilt;
            return settings.LayoutButtons;
        }

        static Vector2 Snap(Vector2 position)
        {
            return new Vector2(
                Mathf.Round(position.x / SnapPixels) * SnapPixels,
                Mathf.Round(position.y / SnapPixels) * SnapPixels);
        }

        float CanvasScale()
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
                return 1f;
            return Mathf.Max(0.01f, canvas.scaleFactor);
        }
    }
}
