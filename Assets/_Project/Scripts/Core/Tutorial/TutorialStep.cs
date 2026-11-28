using UnityEngine;

namespace AutoSim.Core.Tutorial
{
    public enum TutorialStepKind : byte
    {
        Accelerate = 0,
        Brake = 1,
        Steer = 2,
        Horn = 3,
        Camera = 4,
        AcceptRide = 5,
        Board = 6,
        Dropoff = 7,
        Refuel = 8,
        Garage = 9
    }

    [CreateAssetMenu(menuName = "AutoSim/Tutorial/Step", fileName = "SO_Tutorial_Step")]
    public sealed class TutorialStep : ScriptableObject
    {
        public string Id = "accelerate";
        public TutorialStepKind Kind = TutorialStepKind.Accelerate;
        public string TitleKey = "tut_accel_title";
        public string BodyKey = "tut_accel_body";
    }
}
