using AutoSim.Core.World;
using UnityEngine;

namespace AutoSim.World
{
    public enum WeatherState : byte
    {
        Clear = 0,
        Overcast = 1,
        Rain = 2
    }

    [CreateAssetMenu(menuName = "AutoSim/World/Weather Settings", fileName = "SO_World_Weather")]
    public sealed class WeatherSettings : ScriptableObject
    {
        [Tooltip("Seconds to blend wetness / audio / volume between states.")]
        public float TransitionSeconds = 8f;

        public float MinDurationSeconds = 40f;
        public float MaxDurationSeconds = 140f;

        [Header("Probability of Rain / Overcast / Clear per phase (must sum ~1)")]
        public Vector3 DawnWeights = new Vector3(0.25f, 0.35f, 0.4f);
        public Vector3 DayWeights = new Vector3(0.15f, 0.25f, 0.6f);
        public Vector3 DuskWeights = new Vector3(0.3f, 0.4f, 0.3f);
        public Vector3 NightWeights = new Vector3(0.35f, 0.35f, 0.3f);

        [Header("Wetness targets")]
        public float ClearWetness = 0f;
        public float OvercastWetness = 0.15f;
        public float RainWetness = 1f;

        public Vector3 WeightsFor(DayPhase phase)
        {
            switch (phase)
            {
                case DayPhase.Dawn: return DawnWeights;
                case DayPhase.Day: return DayWeights;
                case DayPhase.Dusk: return DuskWeights;
                default: return NightWeights;
            }
        }
    }
}
