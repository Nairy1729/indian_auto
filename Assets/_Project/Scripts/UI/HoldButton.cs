using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace AutoSim.UI
{
    /// <summary>Press/release float or bool for touch driving controls.</summary>
    public sealed class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] UnityEvent<bool> _onPressedChanged;
        [SerializeField] UnityEvent _onClickPulse;

        [Tooltip("If true, fires OnClickPulse on pointer down (horn/recover/camera).")]
        [SerializeField] bool _pulseMode;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_pulseMode)
                _onClickPulse?.Invoke();
            else
                _onPressedChanged?.Invoke(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_pulseMode)
                _onPressedChanged?.Invoke(false);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_pulseMode)
                _onPressedChanged?.Invoke(false);
        }
    }
}
