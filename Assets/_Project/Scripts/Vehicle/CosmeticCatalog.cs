using UnityEngine;

namespace AutoSim.Vehicle
{
    [CreateAssetMenu(menuName = "AutoSim/Vehicle/Cosmetic Catalog", fileName = "SO_CosmeticCatalog")]
    public sealed class CosmeticCatalog : ScriptableObject
    {
        public Color[] PaintSwatches =
        {
            new Color(0.85f, 0.72f, 0.15f),
            new Color(0.15f, 0.45f, 0.75f),
            new Color(0.75f, 0.28f, 0.12f),
            new Color(0.2f, 0.2f, 0.22f)
        };

        public DecalSet[] Decals;
    }
}
