using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Economy
{
    /// <summary>Trigger zone at garage — offers repair (and later upgrade UI).</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class GarageZone : MonoBehaviour
    {
        [SerializeField] EconomyDirector _director;
        [SerializeField] bool _repairOnEnter = true;
        [SerializeField] bool _preferFullRepair = true;

        void Reset()
        {
            var col = GetComponent<Collider>();
            if (col != null)
                col.isTrigger = true;
        }

        public void Configure(EconomyDirector director, bool repairOnEnter = true, bool preferFullRepair = true)
        {
            _director = director;
            _repairOnEnter = repairOnEnter;
            _preferFullRepair = preferFullRepair;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!_repairOnEnter)
                return;
            if (other.GetComponentInParent<AutoSim.Vehicle.AutoRickshawController>() == null &&
                !other.CompareTag("Player"))
                return;

            if (_director == null)
                _director = EconomyDirector.Active;
            if (_director == null)
            {
                Log.Warn("Garage", "No EconomyDirector assigned or Active.");
                return;
            }

            int spent = _preferFullRepair
                ? _director.TryGarageFullRepair()
                : _director.TryGaragePartialRepair();
            Log.Info("Garage", $"Player entered garage; repair spend ₹{spent}");
        }
    }
}
