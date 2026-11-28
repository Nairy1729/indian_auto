using System;
using System.Collections.Generic;
using UnityEngine;

namespace AutoSim.Core.Pooling
{
    /// <summary>Live totals across every ObjectPool. Overlay only.</summary>
    public static class PoolStats
    {
        public static int Active;
        public static int Inactive;
    }

    /// <summary>
    /// Lightweight GameObject pool for traffic / pedestrians. No per-frame alloc in Get/Release steady state.
    /// </summary>
    public sealed class ObjectPool
    {
        readonly GameObject _prefab;
        readonly Transform _parent;
        readonly Stack<GameObject> _inactive = new Stack<GameObject>(32);
        readonly HashSet<GameObject> _active = new HashSet<GameObject>();
        readonly int _maxSize;

        public int ActiveCount => _active.Count;
        public int InactiveCount => _inactive.Count;
        public int MaxSize => _maxSize;

        public ObjectPool(GameObject prefab, Transform parent, int maxSize, int prewarm = 0)
        {
            _prefab = prefab != null ? prefab : throw new ArgumentNullException(nameof(prefab));
            _parent = parent;
            _maxSize = Mathf.Max(1, maxSize);

            int warm = Mathf.Clamp(prewarm, 0, _maxSize);
            for (int i = 0; i < warm; i++)
            {
                GameObject go = CreateInstance();
                go.SetActive(false);
                _inactive.Push(go);
                PoolStats.Inactive++;
            }
        }

        public bool TryGet(out GameObject instance)
        {
            instance = null;
            if (_active.Count >= _maxSize)
                return false;

            if (_inactive.Count > 0)
            {
                instance = _inactive.Pop();
                PoolStats.Inactive--;
            }
            else
                instance = CreateInstance();

            instance.SetActive(true);
            _active.Add(instance);
            PoolStats.Active++;
            return true;
        }

        public void Release(GameObject instance)
        {
            if (instance == null)
                return;
            if (!_active.Remove(instance))
            {
                instance.SetActive(false);
                return;
            }

            instance.SetActive(false);
            if (_parent != null)
                instance.transform.SetParent(_parent, false);
            _inactive.Push(instance);
            PoolStats.Active--;
            PoolStats.Inactive++;
        }

        public void ReleaseAll()
        {
            if (_active.Count == 0)
                return;

            var snapshot = new List<GameObject>(_active);
            for (int i = 0; i < snapshot.Count; i++)
                Release(snapshot[i]);
        }

        GameObject CreateInstance()
        {
            GameObject go = UnityEngine.Object.Instantiate(_prefab, _parent);
            go.name = _prefab.name;
            return go;
        }
    }
}
