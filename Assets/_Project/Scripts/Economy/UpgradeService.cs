using System.Collections.Generic;
using AutoSim.Core.Logging;
using AutoSim.Vehicle;
using UnityEngine;

namespace AutoSim.Economy
{
    /// <summary>
    /// Owns purchased upgrade ids and applies a non-mutating runtime modifier stack onto the vehicle.
    /// </summary>
    public sealed class UpgradeService : MonoBehaviour
    {
        [SerializeField] UpgradeCatalog _catalog;
        [SerializeField] Wallet _wallet;
        [SerializeField] UnlockSystem _unlocks;
        [SerializeField] AutoRickshawController _vehicle;

        readonly HashSet<string> _owned = new HashSet<string>();

        public IReadOnlyCollection<string> OwnedIds => _owned;
        public UpgradeCatalog Catalog => _catalog;

        public void Configure(
            UpgradeCatalog catalog,
            Wallet wallet,
            UnlockSystem unlocks,
            AutoRickshawController vehicle)
        {
            _catalog = catalog;
            _wallet = wallet;
            _unlocks = unlocks;
            _vehicle = vehicle;
        }

        public void Hydrate(IEnumerable<string> ownedIds)
        {
            _owned.Clear();
            if (ownedIds == null)
                return;
            foreach (string id in ownedIds)
            {
                if (!string.IsNullOrEmpty(id))
                    _owned.Add(id);
            }

            ApplyOwnedToVehicle();
        }

        public string[] ToArray()
        {
            var arr = new string[_owned.Count];
            _owned.CopyTo(arr);
            return arr;
        }

        public bool Owns(string upgradeId) => !string.IsNullOrEmpty(upgradeId) && _owned.Contains(upgradeId);

        public bool CanPurchase(UpgradeDefinition def, out string failReason)
        {
            failReason = null;
            if (def == null)
            {
                failReason = "null";
                return false;
            }

            if (Owns(def.Id))
            {
                failReason = "already-owned";
                return false;
            }

            if (_unlocks != null && !_unlocks.IsUnlocked(def.RequiredUnlockId))
            {
                failReason = "locked";
                return false;
            }

            if (_wallet != null && _wallet.Balance < def.Cost)
            {
                failReason = "funds";
                return false;
            }

            return true;
        }

        public bool TryPurchase(string upgradeId)
        {
            if (_catalog == null)
                return false;
            return TryPurchase(_catalog.FindById(upgradeId));
        }

        public bool TryPurchase(UpgradeDefinition def)
        {
            if (!CanPurchase(def, out string reason))
            {
                Log.Warn("Upgrade", $"Cannot buy '{def?.Id}': {reason}");
                return false;
            }

            if (_wallet != null && !_wallet.TryDebit(def.Cost, $"upgrade:{def.Id}"))
                return false;

            _owned.Add(def.Id);
            ApplyOwnedToVehicle();
            Log.Info("Upgrade", $"Purchased '{def.Id}'");
            return true;
        }

        /// <summary>
        /// Copies VehicleSpec → RuntimeVehicleStats, stacks owned upgrade multipliers, pushes to controller.
        /// Never mutates the VehicleSpec ScriptableObject asset.
        /// </summary>
        public void ApplyOwnedToVehicle()
        {
            if (_vehicle == null || _vehicle.Spec == null)
                return;

            RuntimeVehicleStats stats = RuntimeVehicleStats.FromSpec(_vehicle.Spec);
            if (_catalog != null)
            {
                foreach (string id in _owned)
                {
                    UpgradeDefinition def = _catalog.FindById(id);
                    if (def == null)
                        continue;
                    stats.ApplyMultipliers(
                        def.MaxMotorTorqueMul,
                        def.TopSpeedMul,
                        def.FrontBrakeMul,
                        def.RearBrakeMul,
                        def.SteerMul);
                }
            }

            _vehicle.SetRuntimeStats(stats);
        }
    }
}
