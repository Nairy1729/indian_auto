using UnityEngine;

namespace AutoSim.Core.Tutorial
{
    [CreateAssetMenu(menuName = "AutoSim/Tutorial/Sequence", fileName = "SO_Tutorial_FirstRun")]
    public sealed class TutorialSequence : ScriptableObject
    {
        public TutorialStep[] Steps;
    }
}
