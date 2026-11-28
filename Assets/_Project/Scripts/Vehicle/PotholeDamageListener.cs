using AutoSim.Core.Events;
using UnityEngine;

namespace AutoSim.Vehicle
{
    /// <summary>Applies a small damage tick from world potholes. Does not search the scene.</summary>
    public sealed class PotholeDamageListener : MonoBehaviour
    {
        [SerializeField] FloatEventChannel _tickChannel;
        [SerializeField] VehicleDamage _damage;

        public void Configure(FloatEventChannel tickChannel, VehicleDamage damage)
        {
            _tickChannel = tickChannel;
            _damage = damage;
        }

        void Awake()
        {
            if (_damage == null)
                _damage = GetComponent<VehicleDamage>();
        }

        void OnEnable()
        {
            if (_tickChannel != null)
                _tickChannel.Raised += OnTick;
        }

        void OnDisable()
        {
            if (_tickChannel != null)
                _tickChannel.Raised -= OnTick;
        }

        void OnTick(float amount)
        {
            if (_damage == null || amount <= 0f)
                return;
            _damage.SetDamage(_damage.Damage + amount);
        }
    }
}