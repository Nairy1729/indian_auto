using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Economy
{
    /// <summary>Trigger zone at a fuel pump. Raises at-pump channel for UI prompt; optional auto-refuel.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class FuelPumpZone : MonoBehaviour
    {
        [SerializeField] EconomyDirector _director;
        [SerializeField] BoolEventChannel _atPumpChannel;
        [SerializeField] bool _refuelOnEnter;
        [SerializeField] float _litresPerVisit = 999f;

        void Reset()
        {
            var col = GetComponent<Collider>();
            if (col != null)
                col.isTrigger = true;
        }

        public void Configure(
            EconomyDirector director,
            float litresPerVisit = 999f,
            bool refuelOnEnter = false,
            BoolEventChannel atPumpChannel = null)
        {
            _director = director;
            _litresPerVisit = litresPerVisit;
            _refuelOnEnter = refuelOnEnter;
            _atPumpChannel = atPumpChannel;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!IsPlayer(other))
                return;

            if (_director == null)
                _director = EconomyDirector.Active;

            _atPumpChannel?.Raise(true);

            if (!_refuelOnEnter || _director == null)
                return;

            int spent = _director.RefuelAtPump(_litresPerVisit);
            Log.Info("FuelPump", $"Player entered pump; spent ₹{spent}");
        }

        void OnTriggerExit(Collider other)
        {
            if (!IsPlayer(other))
                return;
            _atPumpChannel?.Raise(false);
        }

        static bool IsPlayer(Collider other)
        {
            return other.CompareTag("Player") ||
                   other.GetComponentInParent<AutoSim.Vehicle.AutoRickshawController>() != null;
        }
    }
}
