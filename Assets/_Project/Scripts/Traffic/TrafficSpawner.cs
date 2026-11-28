using System.Collections.Generic;
using AutoSim.Core.Events;
using AutoSim.Core.Pooling;
using UnityEngine;

namespace AutoSim.Traffic
{
    /// <summary>
    /// Pooled traffic population. Spawns near the player within <see cref="_spawnRadiusMetres"/>,
    /// despawns beyond <see cref="_despawnRadiusMetres"/>. Cap: <see cref="_maxActive"/> (budget 25).
    /// </summary>
    [DefaultExecutionOrder(-40)]
    public sealed class TrafficSpawner : MonoBehaviour
    {
        [Header("Network & player")]
        [SerializeField]
        private WaypointNetwork _network;

        [SerializeField]
        private Transform _player;

        [Header("Pool")]
        [SerializeField]
        private TrafficAgent _agentPrefab;

        [SerializeField]
        private TrafficVehicleSpec[] _vehicleSpecs;

        [SerializeField]
        private VoidEventChannel _hornEvent;

        [SerializeField]
        [Min(1)]
        private int _maxActive = 25;

        [SerializeField]
        [Min(1)]
        private int _prewarmCount = 25;

        [Header("Streaming radii (m)")]
        [SerializeField]
        private float _spawnRadiusMetres = 120f;

        [SerializeField]
        private float _despawnRadiusMetres = 160f;

        [SerializeField]
        private float _spawnIntervalSeconds = 0.35f;

        [SerializeField]
        private float _minSpacingMetres = 14f;

        private readonly List<TrafficAgent> _active = new List<TrafficAgent>(32);
        private ObjectPool _pool;
        private Transform _poolRoot;
        private float _spawnTimer;

        public int ActiveCount => _active.Count;
        public int MaxActive => _maxActive;
        public float SpawnRadiusMetres => _spawnRadiusMetres;
        public float DespawnRadiusMetres => _despawnRadiusMetres;
        public WaypointNetwork Network => _network;

        public void SetPlayer(Transform player) => _player = player;

        public void SetNetwork(WaypointNetwork network) => _network = network;

        private void Awake()
        {
            EnsureScheduler();
            EnsureSignalRegistry();

            _poolRoot = new GameObject("TrafficPool").transform;
            _poolRoot.SetParent(transform, false);

            if (_agentPrefab != null)
            {
                _pool = new ObjectPool(
                    _agentPrefab.gameObject,
                    _poolRoot,
                    _maxActive,
                    Mathf.Clamp(_prewarmCount, 1, _maxActive));
            }
        }

        private void Update()
        {
            if (_network == null || _player == null || _pool == null)
                return;

            DespawnFarAgents();

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer > 0f)
                return;
            _spawnTimer = _spawnIntervalSeconds;

            if (_active.Count >= _maxActive)
                return;

            TrySpawnOne();
        }

        private void TrySpawnOne()
        {
            if (!TryFindSpawnSlot(out int laneIndex, out int nodeIndex, out Vector3 pos, out Quaternion rot))
                return;
            if (!_pool.TryGet(out GameObject go))
                return;

            TrafficAgent agent = go.GetComponent<TrafficAgent>();
            if (agent == null)
            {
                _pool.Release(go);
                return;
            }

            TrafficVehicleSpec spec = PickSpec();
            agent.Configure(spec, _hornEvent);
            agent.Activate(_network, laneIndex, nodeIndex, pos, rot);
            _active.Add(agent);
        }

        private void DespawnFarAgents()
        {
            Vector3 playerPos = _player.position;
            float despawnSq = _despawnRadiusMetres * _despawnRadiusMetres;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                TrafficAgent agent = _active[i];
                if (agent == null)
                {
                    _active.RemoveAt(i);
                    continue;
                }

                float sq = (agent.transform.position - playerPos).sqrMagnitude;
                if (sq <= despawnSq)
                    continue;

                agent.Deactivate();
                _active.RemoveAt(i);
                _pool.Release(agent.gameObject);
            }
        }

        private TrafficVehicleSpec PickSpec()
        {
            if (_vehicleSpecs == null || _vehicleSpecs.Length == 0)
                return null;
            return _vehicleSpecs[Random.Range(0, _vehicleSpecs.Length)];
        }

        private bool TryFindSpawnSlot(out int laneIndex, out int nodeIndex, out Vector3 pos, out Quaternion rot)
        {
            laneIndex = 0;
            nodeIndex = 0;
            pos = Vector3.zero;
            rot = Quaternion.identity;

            if (_network.LaneCount == 0)
                return false;

            Vector3 playerPos = _player.position;
            float spawnMin = _spawnRadiusMetres * 0.55f;
            float spawnMax = _spawnRadiusMetres;
            float spawnMinSq = spawnMin * spawnMin;
            float spawnMaxSq = spawnMax * spawnMax;
            float spacingSq = _minSpacingMetres * _minSpacingMetres;

            for (int attempt = 0; attempt < 12; attempt++)
            {
                int li = Random.Range(0, _network.LaneCount);
                WaypointLane lane = _network.GetLane(li);
                if (lane == null || lane.Count < 2)
                    continue;

                int ni = Random.Range(0, lane.Count);
                WaypointNode node = lane.GetNode(ni);
                if ((node.Flags & WaypointFlags.StopLine) != 0)
                    continue;

                Vector3 p = node.Position;
                float sq = (p - playerPos).sqrMagnitude;
                if (sq < spawnMinSq || sq > spawnMaxSq)
                    continue;

                if (IsOccupied(p, spacingSq))
                    continue;

                laneIndex = li;
                nodeIndex = ni;
                pos = p;
                rot = node.Rotation.Equals(default) ? EstimateRotation(lane, ni) : node.Rotation;
                return true;
            }

            return false;
        }

        private bool IsOccupied(Vector3 pos, float spacingSq)
        {
            for (int i = 0; i < _active.Count; i++)
            {
                TrafficAgent a = _active[i];
                if (a == null || !a.IsActive)
                    continue;
                if ((a.transform.position - pos).sqrMagnitude < spacingSq)
                    return true;
            }

            return false;
        }

        private static Quaternion EstimateRotation(WaypointLane lane, int index)
        {
            WaypointNode node = lane.GetNode(index);
            int next = node.NextIndex >= 0 ? node.NextIndex : (index + 1) % lane.Count;
            Vector3 delta = lane.GetPosition(next) - node.Position;
            delta.y = 0f;
            if (delta.sqrMagnitude < 0.0001f)
                return Quaternion.identity;
            return Quaternion.LookRotation(delta.normalized, Vector3.up);
        }

        private static void EnsureScheduler()
        {
            if (TrafficBrainScheduler.Instance != null)
                return;
            var go = new GameObject("TrafficBrainScheduler");
            go.AddComponent<TrafficBrainScheduler>();
        }

        private static void EnsureSignalRegistry()
        {
            if (TrafficSignalRegistry.Instance != null)
                return;
            var go = new GameObject("TrafficSignalRegistry");
            go.AddComponent<TrafficSignalRegistry>();
        }

        private void OnValidate()
        {
            if (_despawnRadiusMetres < _spawnRadiusMetres)
                _despawnRadiusMetres = _spawnRadiusMetres + 40f;
            if (_maxActive > 25)
                _maxActive = 25;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!TrafficDebugSettings.DrawGizmos || _player == null)
                return;
            Vector3 c = _player.position;
            Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.35f);
            Gizmos.DrawWireSphere(c, _spawnRadiusMetres);
            Gizmos.color = new Color(1f, 0.3f, 0.2f, 0.35f);
            Gizmos.DrawWireSphere(c, _despawnRadiusMetres);
        }
#endif
    }
}
