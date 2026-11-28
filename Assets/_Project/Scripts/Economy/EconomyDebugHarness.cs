using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Economy
{
    /// <summary>Play-mode keyboard helpers for EconomyTestHarness.</summary>
    public sealed class EconomyDebugHarness : MonoBehaviour
    {
        [SerializeField] EconomyDirector _director;
        [SerializeField] RideCompletedEventChannel _rideCompleted;

        public void Configure(EconomyDirector director, RideCompletedEventChannel rideCompleted = null)
        {
            _director = director;
            _rideCompleted = rideCompleted;
        }

        void Update()
        {
            if (_director == null)
                _director = EconomyDirector.Active;

            // Legacy Input Manager KeyCode — see ISSUES.md ISS-015 (migrate to Input System later).
            if (UnityEngine.Input.GetKeyDown(KeyCode.F5))
            {
                if (_rideCompleted != null)
                {
                    float fuelSpent = _director?.Fuel != null
                        ? _director.Fuel.ConsumeSessionSpentAndReset()
                        : 0f;
                    var info = RideCompletedInfo.Create(120, 2.5f, fuelSpent, 0f, false);
                    _rideCompleted.Raise(info);
                }
                else
                {
                    _director?.DebugCompleteRide(120);
                }

                Log.Info("EconomyDebug", "F5 synthetic ride complete ₹120");
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.F6) && _director != null && _director.Upgrades?.Catalog != null)
            {
                foreach (UpgradeDefinition def in _director.Upgrades.Catalog.Upgrades)
                {
                    if (def != null && _director.TryBuyUpgrade(def.Id))
                        break;
                }
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.F7))
                _director?.PersistToSave("manual");
        }
    }
}
