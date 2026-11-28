using AutoSim.Input;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AutoSim.UI
{
    /// <summary>On-screen wheel. Returns to centre with a spring when released.</summary>
    public sealed class SteeringWheelWidget : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] TouchVehicleInput _input;
        [SerializeField] RectTransform _graphic;
        [SerializeField] float _maxAngle = 90f;
        [SerializeField] float _returnSpeed = 280f;

        float _angle;
        bool _held;

        void Update()
        {
            if (_held)
                return;
            _angle = Mathf.MoveTowards(_angle, 0f, _returnSpeed * Time.unscaledDeltaTime);
            Apply();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _held = true;
            ApplyDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData) => ApplyDrag(eventData);

        public void OnPointerUp(PointerEventData eventData) => _held = false;

        void ApplyDrag(PointerEventData eventData)
        {
            RectTransform rect = _graphic != null ? _graphic : transform as RectTransform;
            if (rect == null)
                return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out Vector2 local);
            _angle = Mathf.Clamp(Mathf.Atan2(local.x, local.y) * Mathf.Rad2Deg, -_maxAngle, _maxAngle);
            Apply();
        }

        void Apply()
        {
            if (_graphic != null)
                _graphic.localRotation = Quaternion.Euler(0f, 0f, -_angle);
            _input?.SetWheelSteer(_angle / Mathf.Max(1f, _maxAngle));
        }
    }
}
