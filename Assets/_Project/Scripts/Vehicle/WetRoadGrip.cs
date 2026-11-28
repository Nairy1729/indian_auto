using AutoSim.Core.Events;
using UnityEngine;

namespace AutoSim.Vehicle
{
    /// <summary>
    /// Listens to world wetness and scales wheel stiffness on the runtime stats only.
    /// Does not write VehicleSpec.
    /// </summary>
    public sealed class WetRoadGrip : MonoBehaviour
    {
        [SerializeField] FloatEventChannel _wetnessChannel;
        [SerializeField] AutoRickshawController _controller;

        float _last = -1f;

        public void Configure(FloatEventChannel wetness, AutoRickshawController controller)
        {
            _wetnessChannel = wetness;
            _controller = controller;
        }

        void Awake()
        {
            if (_controller == null)
                _controller = GetComponent<AutoRickshawController>();
        }

        void OnEnable()
        {
            if (_wetnessChannel != null)
                _wetnessChannel.Raised += OnWetness;
        }

        void OnDisable()
        {
            if (_wetnessChannel != null)
                _wetnessChannel.Raised -= OnWetness;
        }

        void OnWetness(float wetness)
        {
            if (_controller == null || _controller.Spec == null)
                return;

            float wetMul = _controller.Spec.WetStiffnessMultiplier;
            float scale = Mathf.Lerp(1f, wetMul, Mathf.Clamp01(wetness));
            if (Mathf.Abs(scale - _last) < 0.01f)
                return;
            _last = scale;
            _controller.SetGripScale(scale);
        }
    }
}
