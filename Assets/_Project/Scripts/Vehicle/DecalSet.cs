using UnityEngine;

namespace AutoSim.Vehicle
{
    [CreateAssetMenu(menuName = "AutoSim/Vehicle/Decal Set", fileName = "SO_DecalSet")]
    public sealed class DecalSet : ScriptableObject
    {
        public string Id = "plain";
        public string DisplayNameKey = "decal_plain";
        public Texture2D Decal;
    }
}
