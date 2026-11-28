using UnityEngine;

namespace AutoSim.World
{
    public enum AmbienceZoneKind : byte
    {
        Market = 0,
        Residential = 1,
        Highway = 2,
        Station = 3,
        Temple = 4
    }

    [CreateAssetMenu(menuName = "AutoSim/World/Ambience Library", fileName = "SO_World_Ambience")]
    public sealed class AmbienceLibrary : ScriptableObject
    {
        public AmbienceBed Market;
        public AmbienceBed Residential;
        public AmbienceBed Highway;
        public AmbienceBed Station;
        public AmbienceBed Temple;

        [Range(0f, 1f)] public float LoopVolume = 0.45f;
        [Range(0f, 1f)] public float OneShotVolume = 0.7f;
        public float OneShotMinSeconds = 6f;
        public float OneShotMaxSeconds = 18f;
        public float CrossfadeSeconds = 1.25f;

        public AmbienceBed BedFor(AmbienceZoneKind kind)
        {
            switch (kind)
            {
                case AmbienceZoneKind.Market: return Market;
                case AmbienceZoneKind.Residential: return Residential;
                case AmbienceZoneKind.Highway: return Highway;
                case AmbienceZoneKind.Station: return Station;
                default: return Temple;
            }
        }
    }

    [System.Serializable]
    public sealed class AmbienceBed
    {
        public AudioClip DayLoop;
        public AudioClip NightLoop;
        public AudioClip[] OneShots;
    }
}
