using UnityEngine;

namespace AutoSim.Missions
{
    [CreateAssetMenu(menuName = "AutoSim/Missions/Daily Target", fileName = "SO_Mission_DailyTarget")]
    public sealed class DailyTarget : ScriptableObject
    {
        [Min(0)] public int TargetRides = 10;
        [Min(0f)] public float TargetEarnings = 500f;
        [Tooltip("Optional play-session minutes before period ends (0 = only when ride/earnings targets met).")]
        [Min(0f)] public float PeriodMinutes;
        [TextArea] public string Description = "Complete rides and earn your daily target.";
    }
}
