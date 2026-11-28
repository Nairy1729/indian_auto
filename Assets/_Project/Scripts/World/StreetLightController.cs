using AutoSim.Core.Services;
using AutoSim.Core.World;
using UnityEngine;

namespace AutoSim.World
{
    /// <summary>Toggles registered StreetLights from the current day phase. No per-frame searches.</summary>
    public sealed class StreetLightController : MonoBehaviour
    {
        [SerializeField] bool _onAtDusk = true;

        void LateUpdate()
        {
            bool lit = true;
            float noise = 0f;
            if (GameServices.TryGetTimeOfDay(out ITimeOfDayService time))
            {
                DayPhase phase = time.Phase;
                lit = phase == DayPhase.Night || (_onAtDusk && (phase == DayPhase.Dusk || phase == DayPhase.Dawn));
                noise = time.Hour;
            }

            ListApply(lit, noise);
        }

        static void ListApply(bool lit, float noise)
        {
            var list = StreetLight.Active;
            for (int i = 0; i < list.Count; i++)
            {
                StreetLight lamp = list[i];
                if (lamp != null)
                    lamp.Apply(lit, noise);
            }
        }
    }
}
