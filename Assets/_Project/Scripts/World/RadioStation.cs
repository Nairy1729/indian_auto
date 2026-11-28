using UnityEngine;

namespace AutoSim.World
{
    [CreateAssetMenu(menuName = "AutoSim/World/Radio Station", fileName = "SO_Radio_Station")]
    public sealed class RadioStation : ScriptableObject
    {
        public string StationName = "Station";
        public AudioClip[] Clips;
        public AudioClip Jingle;
        [Tooltip("When true, clips come from Application.persistentDataPath/Music at launch.")]
        public bool ScanUserMusicFolder;
    }
}