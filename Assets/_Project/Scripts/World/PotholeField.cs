using System.Collections.Generic;
using AutoSim.Core.Events;
using UnityEngine;

namespace AutoSim.World
{
    /// <summary>Holds potholes authored along a RoadPath. Runtime does not search the scene.</summary>
    public sealed class PotholeField : MonoBehaviour
    {
        [SerializeField] RoadPath _road;
        [SerializeField] float _spacing = 18f;
        [SerializeField] float _radius = 0.45f;
        [SerializeField] float _depth = 0.08f;
        [SerializeField] FloatEventChannel _damageTickChannel;
        [SerializeField] HapticEventChannel _hapticChannel;

        public RoadPath Road => _road;
        public float Spacing => _spacing;
        public float Radius => _radius;
        public float Depth => _depth;
        public FloatEventChannel DamageChannel => _damageTickChannel;
        public HapticEventChannel HapticChannel => _hapticChannel;

        public void Configure(
            RoadPath road,
            float spacing,
            float radius,
            float depth,
            FloatEventChannel damage,
            HapticEventChannel haptic)
        {
            _road = road;
            _spacing = spacing;
            _radius = radius;
            _depth = depth;
            _damageTickChannel = damage;
            _hapticChannel = haptic;
        }

        public void CollectSamples(List<Vector3> buffer)
        {
            buffer.Clear();
            if (_road == null)
                return;
            _road.SampleWorldPoints(Mathf.Max(4f, _spacing), buffer);
        }
    }
}
