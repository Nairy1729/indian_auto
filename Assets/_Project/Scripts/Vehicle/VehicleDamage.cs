using AutoSim.Core.Events;
using UnityEngine;

namespace AutoSim.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleDamage : MonoBehaviour
    {
        [SerializeField] DamageEventChannel _damageChannel;
        [SerializeField] VehicleTelemetry _telemetry;
        [Tooltip("Ignore collisions softer than this impulse magnitude.")]
        [SerializeField] float _minImpulse = 2500f;
        [Tooltip("Max damage points that may be added per real-time second.")]
        [SerializeField] float _damagePerSecondCap = 35f;
        [Tooltip("Damage added = impulse / this divisor.")]
        [SerializeField] float _impulseToDamage = 400f;

        float _damage;
        float _damageAddedThisSecond;
        float _secondTimer;

        public float Damage => _damage;

        public void Configure(
            DamageEventChannel channel,
            VehicleTelemetry telemetry,
            float minImpulse = 2500f,
            float perSecondCap = 35f,
            float impulseToDamage = 400f)
        {
            _damageChannel = channel;
            _telemetry = telemetry;
            _minImpulse = minImpulse;
            _damagePerSecondCap = perSecondCap;
            _impulseToDamage = impulseToDamage;
        }

        void Update()
        {
            _secondTimer += Time.deltaTime;
            if (_secondTimer >= 1f)
            {
                _secondTimer = 0f;
                _damageAddedThisSecond = 0f;
            }
        }

        void OnCollisionEnter(Collision collision)
        {
            float impulse = collision.impulse.magnitude;
            if (impulse < _minImpulse)
                return;

            float remainingCap = Mathf.Max(0f, _damagePerSecondCap - _damageAddedThisSecond);
            if (remainingCap <= 0f)
                return;

            float raw = impulse / Mathf.Max(1f, _impulseToDamage);
            float applied = Mathf.Min(raw, remainingCap);
            if (applied <= 0.01f)
                return;

            _damageAddedThisSecond += applied;
            float previous = _damage;
            _damage = Mathf.Clamp(_damage + applied, 0f, 100f);

            if (!Mathf.Approximately(previous, _damage))
            {
                _telemetry?.SetDamage(_damage);
                _damageChannel?.Raise(_damage);
            }
        }

        public void ResetDamage() => SetDamage(0f);

        /// <summary>Sets absolute damage 0..100 (garage partial/full repair).</summary>
        public void SetDamage(float damage01To100)
        {
            _damage = Mathf.Clamp(damage01To100, 0f, 100f);
            _telemetry?.SetDamage(_damage);
            _damageChannel?.Raise(_damage);
        }

        /// <summary>Reduces damage by amount (clamped). Returns actual points repaired.</summary>
        public float RepairBy(float amount)
        {
            float before = _damage;
            SetDamage(_damage - Mathf.Max(0f, amount));
            return before - _damage;
        }
    }
}
