using System.Collections.Generic;
using AutoSim.Core.Events;
using AutoSim.Core.Pooling;
using UnityEngine;
using UnityEngine.AI;

namespace AutoSim.Pedestrians
{
    /// <summary>
    /// Pooled pedestrians (max 30). Spawn/despawn radii match traffic (~120 / ~160 m from player).
    /// AI ticks are time-sliced across frames.
    /// </summary>
    public sealed class PedestrianSpawner : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] Transform _player;
        [SerializeField] GameObject _pedestrianPrefab;
        [SerializeField] PassengerHailEventChannel _hailChannel;
        [SerializeField] CrossingSignalState _crossingSignal;
        [SerializeField] Transform _poolRoot;

        [Header("Budget")]
        [SerializeField] int _maxPooled = PedestrianBudget.MaxPooledAgents;
        [SerializeField] float _spawnRadius = PedestrianBudget.SpawnRadiusMeters;
        [SerializeField] float _despawnRadius = PedestrianBudget.DespawnRadiusMeters;
        [SerializeField] int _agentsPerFrame = PedestrianBudget.DefaultAgentsPerFrame;
        [SerializeField] float _spawnIntervalSeconds = 0.35f;
        [SerializeField] int _prewarmCount = 8;

        [Header("Spawn points (sidewalk anchors)")]
        [SerializeField] Transform[] _spawnAnchors;

        ObjectPool _pool;
        readonly List<PedestrianAgent> _active = new List<PedestrianAgent>(32);
        float _spawnTimer;
        int _tickCursor;
        float _spawnRadiusSq;
        float _despawnRadiusSq;

        public int ActiveCount => _active.Count;
        public int MaxPooled => _maxPooled;

        public void Configure(
            Transform player,
            GameObject pedestrianPrefab,
            PassengerHailEventChannel hailChannel,
            CrossingSignalState crossingSignal,
            Transform[] spawnAnchors = null)
        {
            _player = player;
            _pedestrianPrefab = pedestrianPrefab;
            _hailChannel = hailChannel;
            _crossingSignal = crossingSignal;
            if (spawnAnchors != null)
                _spawnAnchors = spawnAnchors;
        }

        void Awake()
        {
            _spawnRadiusSq = _spawnRadius * _spawnRadius;
            _despawnRadiusSq = _despawnRadius * _despawnRadius;

            if (_poolRoot == null)
            {
                var root = new GameObject("PedestrianPool");
                root.transform.SetParent(transform, false);
                _poolRoot = root.transform;
            }

            if (_pedestrianPrefab != null)
            {
                _pool = new ObjectPool(
                    _pedestrianPrefab,
                    _poolRoot,
                    Mathf.Clamp(_maxPooled, 1, PedestrianBudget.MaxPooledAgents),
                    Mathf.Clamp(_prewarmCount, 0, PedestrianBudget.MaxPooledAgents));
            }
        }

        void Update()
        {
            if (_player == null || _pool == null)
                return;

            DespawnFarAgents();
            TickTimeSlicedAi(Time.deltaTime);

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f)
            {
                _spawnTimer = _spawnIntervalSeconds;
                TrySpawnNearPlayer();
            }
        }

        static readonly Unity.Profiling.ProfilerMarker ThinkMarker = new Unity.Profiling.ProfilerMarker("AutoSim.Pedestrians.Think");

        void TickTimeSlicedAi(float dt)
        {
            int count = _active.Count;
            AutoSim.Core.Performance.SimCounters.PedestriansActive = count;
            if (count == 0)
                return;
            using (ThinkMarker.Auto())
            TickTimeSlicedAiBody(dt);
        }

        void TickTimeSlicedAiBody(float dt)
        {
            int count = _active.Count;

            int budget = Mathf.Clamp(_agentsPerFrame, 1, count);
            for (int n = 0; n < budget; n++)
            {
                if (_tickCursor >= count)
                    _tickCursor = 0;
                PedestrianAgent agent = _active[_tickCursor++];
                if (agent != null && agent.IsActiveInWorld)
                    agent.TickAi(dt * budget); // compensate slice so idle timers feel real-time-ish
            }
        }

        void DespawnFarAgents()
        {
            Vector3 playerPos = _player.position;
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                PedestrianAgent agent = _active[i];
                if (agent == null)
                {
                    _active.RemoveAt(i);
                    continue;
                }

                float dSq = (agent.transform.position - playerPos).sqrMagnitude;
                if (dSq > _despawnRadiusSq)
                    ReleaseAgent(agent, i);
            }
        }

        void TrySpawnNearPlayer()
        {
            if (_active.Count >= _maxPooled)
                return;

            if (!TryPickSpawnPose(out Vector3 pos, out Quaternion rot))
                return;

            float dSq = (pos - _player.position).sqrMagnitude;
            if (dSq > _spawnRadiusSq || dSq < 9f)
                return;

            if (!_pool.TryGet(out GameObject go))
                return;

            PedestrianAgent agent = go.GetComponent<PedestrianAgent>();
            if (agent == null)
            {
                _pool.Release(go);
                return;
            }

            agent.Configure(_hailChannel, _crossingSignal, _player);
            agent.ResetForPool(pos, rot);
            _active.Add(agent);
        }

        bool TryPickSpawnPose(out Vector3 pos, out Quaternion rot)
        {
            pos = default;
            rot = Quaternion.identity;

            if (_spawnAnchors != null && _spawnAnchors.Length > 0)
            {
                // Prefer anchors inside spawn ring.
                for (int attempt = 0; attempt < 8; attempt++)
                {
                    Transform anchor = _spawnAnchors[Random.Range(0, _spawnAnchors.Length)];
                    if (anchor == null)
                        continue;
                    Vector3 candidate = anchor.position;
                    float dSq = (candidate - _player.position).sqrMagnitude;
                    if (dSq > _spawnRadiusSq || dSq < 9f)
                        continue;
                    if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                    {
                        pos = hit.position;
                        rot = anchor.rotation;
                        return true;
                    }
                }
            }

            // Fallback: random point on ring around player.
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(_spawnRadius * 0.35f, _spawnRadius * 0.95f);
            Vector3 offset = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            Vector3 raw = _player.position + offset;
            if (!NavMesh.SamplePosition(raw, out NavMeshHit navHit, 4f, NavMesh.AllAreas))
                return false;

            pos = navHit.position;
            rot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            return true;
        }

        void ReleaseAgent(PedestrianAgent agent, int listIndex)
        {
            _active.RemoveAt(listIndex);
            _pool.Release(agent.gameObject);
        }

        public void SetSpawnAnchors(Transform[] anchors) => _spawnAnchors = anchors;

#if UNITY_EDITOR
        void OnValidate()
        {
            _maxPooled = Mathf.Clamp(_maxPooled, 1, PedestrianBudget.MaxPooledAgents);
            _spawnRadius = Mathf.Max(10f, _spawnRadius);
            _despawnRadius = Mathf.Max(_spawnRadius + 1f, _despawnRadius);
            _agentsPerFrame = Mathf.Max(1, _agentsPerFrame);
        }

        void OnDrawGizmosSelected()
        {
            if (_player == null)
                return;
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.25f);
            Gizmos.DrawWireSphere(_player.position, _spawnRadius);
            Gizmos.color = new Color(1f, 0.4f, 0.2f, 0.25f);
            Gizmos.DrawWireSphere(_player.position, _despawnRadius);
        }
#endif
    }
}
