using AutoSim.Core.Input;
using UnityEngine;

namespace AutoSim.Input
{
    /// <summary>Copies the active <see cref="IVehicleInputProvider"/> into a <see cref="VehicleInputBuffer"/> each tick.</summary>
    [DefaultExecutionOrder(-100)]
    public sealed class InputRouter : MonoBehaviour
    {
        [SerializeField] MonoBehaviour _providerBehaviour;
        [SerializeField] VehicleInputBuffer _buffer;

        IVehicleInputProvider _provider;

        public void Configure(IVehicleInputProvider provider, VehicleInputBuffer buffer)
        {
            _provider = provider;
            _providerBehaviour = provider as MonoBehaviour;
            _buffer = buffer;
        }

        void Awake()
        {
            ResolveProvider();
        }

        void Update()
        {
            if (_buffer == null)
                return;

            if (_provider == null)
                ResolveProvider();

            if (_provider == null)
                return;

            _buffer.Write(_provider.GetState());
        }

        void ResolveProvider()
        {
            if (_providerBehaviour is IVehicleInputProvider typed)
                _provider = typed;
        }
    }
}
