using System;
using System.Collections.Generic;
using UnityEngine;

namespace AutoSim.World
{
    /// <summary>Activates a decoration set when today's date falls in a WorldSettings window.</summary>
    public sealed class FestivalService : MonoBehaviour
    {
        public static FestivalService Active { get; private set; }
        public static AudioClip AmbienceOverrideClip => Active != null ? Active._overrideClip : null;

        [SerializeField] WorldSettings _settings;
        [SerializeField] Transform _decorationRoot;

        readonly List<GameObject> _spawned = new List<GameObject>(8);
        AudioClip _overrideClip;
        FestivalDecorationSet _activeSet;

        public FestivalDecorationSet ActiveSet => _activeSet;

        void OnEnable()
        {
            Active = this;
            if (_decorationRoot == null)
            {
                var root = new GameObject("FestivalDecorations");
                root.transform.SetParent(transform, false);
                _decorationRoot = root.transform;
            }

            TryActivateForDate(DateTime.Now);
        }

        void OnDisable()
        {
            if (Active == this)
                Active = null;
        }

        public void TryActivateForDate(DateTime date)
        {
            if (_settings == null || _settings.Festivals == null)
                return;
            for (int i = 0; i < _settings.Festivals.Length; i++)
            {
                FestivalWindow window = _settings.Festivals[i];
                if (window.Set == null || !window.Contains(date))
                    continue;
                Activate(window.Set);
                return;
            }
        }

        public void Activate(FestivalDecorationSet set)
        {
            Clear();
            _activeSet = set;
            if (set == null)
                return;

            _overrideClip = set.AmbienceOverride;
            Shader.SetGlobalColor("_FestivalEmissive", set.EmissiveColour);
            if (set.Prefabs == null)
                return;
            for (int i = 0; i < set.Prefabs.Length; i++)
            {
                if (set.Prefabs[i] == null)
                    continue;
                GameObject instance = Instantiate(set.Prefabs[i], _decorationRoot);
                _spawned.Add(instance);
            }
        }

        public void Clear()
        {
            for (int i = 0; i < _spawned.Count; i++)
            {
                if (_spawned[i] != null)
                    Destroy(_spawned[i]);
            }

            _spawned.Clear();
            _activeSet = null;
            _overrideClip = null;
        }
    }
}