using UnityEngine;

namespace AutoSim.World
{
    /// <summary>Fades a decal renderer with global wetness. Place in potholes.</summary>
    public sealed class PuddleDecal : MonoBehaviour
    {
        [SerializeField] Renderer _renderer;
        MaterialPropertyBlock _block;
        static readonly int ColorId = Shader.PropertyToID("_BaseColor");

        void Awake()
        {
            if (_renderer == null)
                _renderer = GetComponent<Renderer>();
            _block = new MaterialPropertyBlock();
        }

        void LateUpdate()
        {
            if (_renderer == null)
                return;

            float wet = Shader.GetGlobalFloat(WeatherService.WetnessId);
            _renderer.GetPropertyBlock(_block);
            _block.SetColor(ColorId, new Color(0.15f, 0.16f, 0.18f, Mathf.Clamp01(wet)));
            _renderer.SetPropertyBlock(_block);
            _renderer.enabled = wet > 0.02f;
        }
    }
}
