using AutoSim.Core.Events;
using UnityEngine;

namespace AutoSim.World
{
    /// <summary>Trigger bump. Applies a suspension impulse to the overlapping rigidbody and raises damage + haptic channels.</summary>
    public sealed class Pothole : MonoBehaviour
    {
        [SerializeField] float _radius = 0.45f;
        [SerializeField] float _depth = 0.08f;
        [SerializeField] float _impulse = 1800f;
        [SerializeField] float _damageTick = 1.5f;
        [SerializeField] float _cooldown = 0.6f;
        [SerializeField] FloatEventChannel _damageTickChannel;
        [SerializeField] HapticEventChannel _hapticChannel;

        float _nextHit;

        public float Radius => _radius;
        public float Depth => _depth;

        public void Configure(float radius, float depth, FloatEventChannel damage, HapticEventChannel haptic)
        {
            _radius = radius;
            _depth = depth;
            _damageTickChannel = damage;
            _hapticChannel = haptic;
            var sphere = GetComponent<SphereCollider>();
            if (sphere != null)
                sphere.radius = Mathf.Max(0.15f, radius);
        }

        void Reset()
        {
            var sphere = gameObject.AddComponent<SphereCollider>();
            sphere.isTrigger = true;
            sphere.radius = _radius;
        }

        void OnTriggerEnter(Collider other)
        {
            if (Time.time < _nextHit)
                return;

            Rigidbody body = other.attachedRigidbody;
            if (body == null || body.isKinematic)
                return;

            _nextHit = Time.time + _cooldown;
            Vector3 impulse = (-transform.up * _depth * _impulse) + (Vector3.down * _impulse * 0.35f);
            body.AddForceAtPosition(impulse, transform.position, ForceMode.Impulse);
            _damageTickChannel?.Raise(_damageTick);
            _hapticChannel?.Raise(Mathf.Clamp01(_depth * 4f));
        }
    }
}
