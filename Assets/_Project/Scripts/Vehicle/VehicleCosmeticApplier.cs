using AutoSim.Core.Events;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Vehicle
{
    /// <summary>Applies saved paint and decal. Does not write VehicleSpec.</summary>
    public sealed class VehicleCosmeticApplier : MonoBehaviour
    {
        [SerializeField] Renderer[] _paintRenderers;
        [SerializeField] Renderer _decalRenderer;
        [SerializeField] CosmeticCatalog _catalog;
        [SerializeField] VoidEventChannel _cosmeticChanged;

        void OnEnable()
        {
            if (_cosmeticChanged != null)
                _cosmeticChanged.Raised += Apply;
            Apply();
        }

        void OnDisable()
        {
            if (_cosmeticChanged != null)
                _cosmeticChanged.Raised -= Apply;
        }

        public void Apply()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            PlayerSettingsData settings = save.Data.Settings;
            var colour = new Color(settings.PaintR, settings.PaintG, settings.PaintB);
            var block = new MaterialPropertyBlock();
            if (_paintRenderers != null)
            {
                for (int i = 0; i < _paintRenderers.Length; i++)
                {
                    if (_paintRenderers[i] == null)
                        continue;
                    _paintRenderers[i].GetPropertyBlock(block);
                    block.SetColor("_BaseColor", colour);
                    block.SetColor("_Color", colour);
                    _paintRenderers[i].SetPropertyBlock(block);
                }
            }

            if (_decalRenderer == null || _catalog == null || _catalog.Decals == null || _catalog.Decals.Length == 0)
                return;
            int index = Mathf.Clamp(settings.DecalSetIndex, 0, _catalog.Decals.Length - 1);
            DecalSet set = _catalog.Decals[index];
            if (set == null || set.Decal == null)
                return;
            _decalRenderer.GetPropertyBlock(block);
            block.SetTexture("_BaseMap", set.Decal);
            block.SetTexture("_MainTex", set.Decal);
            _decalRenderer.SetPropertyBlock(block);
        }
    }
}
