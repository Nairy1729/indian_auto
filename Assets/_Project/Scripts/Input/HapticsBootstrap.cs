using AutoSim.Core.Haptics;
using UnityEngine;

namespace AutoSim.Input
{
    /// <summary>Binds Core haptic patterns to AndroidVibration. Place once in Boot.</summary>
    public sealed class HapticsBootstrap : MonoBehaviour
    {
        void Awake()
        {
            HapticsRouter.PlayImpl = Play;
        }

        void OnDestroy()
        {
            if (HapticsRouter.PlayImpl == (System.Action<HapticPattern>)Play)
                HapticsRouter.PlayImpl = null;
        }

        static void Play(HapticPattern pattern)
        {
            switch (pattern)
            {
                case HapticPattern.Light:
                    AndroidVibration.Play(20, 40);
                    break;
                case HapticPattern.Medium:
                    AndroidVibration.Play(40, 120);
                    break;
                default:
                    AndroidVibration.Play(70, 220);
                    break;
            }
        }
    }
}
