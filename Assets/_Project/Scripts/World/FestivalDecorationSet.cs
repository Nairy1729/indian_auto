using UnityEngine;

namespace AutoSim.World
{
    [CreateAssetMenu(menuName = "AutoSim/World/Festival Decoration Set", fileName = "SO_Festival_Set")]
    public sealed class FestivalDecorationSet : ScriptableObject
    {
        public string Id = "diwali";
        public GameObject[] Prefabs;
        public Color EmissiveColour = new Color(1f, 0.55f, 0.15f);
        public AudioClip AmbienceOverride;
    }
}