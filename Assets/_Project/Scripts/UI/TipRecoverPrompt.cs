using AutoSim.Core.Events;
using AutoSim.Input;
using AutoSim.Vehicle;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>Shows when tip-over channel fires (vehicle tipped ≥ TipOverHoldSeconds, default 3s).</summary>
    public sealed class TipRecoverPrompt : MonoBehaviour
    {
        [SerializeField] VoidEventChannel _tipOverChannel;
        [SerializeField] GameObject _root;
        [SerializeField] Text _label;
        [SerializeField] TouchVehicleInput _input;
        [SerializeField] AutoRickshawController _vehicle;
        [SerializeField] float _autoHideSeconds = 8f;

        float _hideAt = -1f;

        public void Configure(VoidEventChannel tipOver, GameObject root, TouchVehicleInput input, AutoRickshawController vehicle)
        {
            _tipOverChannel = tipOver;
            _root = root;
            _input = input;
            _vehicle = vehicle;
        }

        void OnEnable()
        {
            if (_tipOverChannel != null)
                _tipOverChannel.Raised += OnTipped;
            SetVisible(false);
        }

        void OnDisable()
        {
            if (_tipOverChannel != null)
                _tipOverChannel.Raised -= OnTipped;
        }

        void Update()
        {
            if (_hideAt > 0f && Time.unscaledTime >= _hideAt)
                SetVisible(false);
        }

        void OnTipped()
        {
            if (_label != null)
                _label.text = "Tipped! Tap REC / R to recover";
            SetVisible(true);
            _hideAt = Time.unscaledTime + _autoHideSeconds;
        }

        public void OnClickRecover()
        {
            if (_vehicle == null)
                _vehicle = FindFirstObjectByType<AutoRickshawController>();
            _vehicle?.Recover();
            if (_input == null)
                _input = FindFirstObjectByType<TouchVehicleInput>();
            _input?.PulseRecover();
            SetVisible(false);
        }

        void SetVisible(bool visible)
        {
            if (_root != null)
                _root.SetActive(visible);
        }
    }
}
