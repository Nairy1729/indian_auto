using System.Collections.Generic;
using UnityEngine;

namespace AutoSim.World
{
    public enum StreetLightKind : byte
    {
        Street = 0,
        Signboard = 1
    }

    /// <summary>Emissive-only lamp or shop sign. Never a Point/Spot light.</summary>
    public sealed class StreetLight : MonoBehaviour
    {
        public static readonly List<StreetLight> Active = new List<StreetLight>(64);

        [SerializeField] StreetLightKind _kind = StreetLightKind.Street;
        [SerializeField] Renderer _renderer;
        [SerializeField] Color _emission = new Color(1f, 0.85f, 0.45f);
        [SerializeField] float _onIntensity = 2.2f;
        [SerializeField] bool _flicker;
        [SerializeField] GameObject _cookieQuad;

        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        MaterialPropertyBlock _block;
        float _flickerClock;

        public StreetLightKind Kind => _kind;
        public bool Flicker => _flicker;

        public void Configure(Renderer renderer, StreetLightKind kind, bool flicker, GameObject cookieQuad)
        {
            _renderer = renderer;
            _kind = kind;
            _flicker = flicker;
            _cookieQuad = cookieQuad;
        }

        void OnEnable()
        {
            if (_renderer == null)
                _renderer = GetComponent<Renderer>();
            _block ??= new MaterialPropertyBlock();
            Active.Add(this);
        }

        void OnDisable()
        {
            Active.Remove(this);
        }

        public void Apply(bool lit, float hourNoise)
        {
            if (_renderer == null)
                return;

            float intensity = lit ? _onIntensity : 0f;
            if (lit && _flicker)
            {
                _flickerClock += Time.deltaTime * (6f + hourNoise);
                float dip = Mathf.PerlinNoise(_flickerClock, 0.2f);
                if (dip < 0.15f)
                    intensity *= 0.15f;
            }

            _renderer.GetPropertyBlock(_block);
            _block.SetColor(EmissionId, _emission * intensity);
            _renderer.SetPropertyBlock(_block);

            if (_cookieQuad != null && _cookieQuad.activeSelf != lit)
                _cookieQuad.SetActive(lit);
        }
    }
}
