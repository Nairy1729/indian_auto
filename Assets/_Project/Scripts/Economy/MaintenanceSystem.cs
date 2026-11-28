using AutoSim.Core.Logging;
using AutoSim.Vehicle;
using UnityEngine;

namespace AutoSim.Economy
{
    /// <summary>Garage repair: cost from VehicleDamage, debit Wallet, clear/reduce damage.</summary>
    public sealed class MaintenanceSystem : MonoBehaviour
    {
        [SerializeField] EconomyConfig _config;
        [SerializeField] Wallet _wallet;
        [SerializeField] VehicleDamage _damage;

        public void Configure(EconomyConfig config, Wallet wallet, VehicleDamage damage)
        {
            _config = config;
            _wallet = wallet;
            _damage = damage;
        }

        public int EstimateFullRepairCost()
        {
            if (_config == null || _damage == null)
                return 0;
            return Mathf.CeilToInt(_damage.Damage * _config.RepairCostPerDamagePoint);
        }

        /// <summary>Fully repairs if wallet can pay. Returns rupees spent (0 if skipped/failed).</summary>
        public int TryFullRepair()
        {
            if (_wallet == null || _damage == null || _config == null)
                return 0;

            float dmg = _damage.Damage;
            if (dmg <= 0.01f)
                return 0;

            int cost = EstimateFullRepairCost();
            if (!_wallet.TryDebit(cost, "garage-repair"))
            {
                Log.Warn("Maintenance", $"Cannot afford full repair ₹{cost}");
                return 0;
            }

            _damage.ResetDamage();
            Log.Info("Maintenance", $"Repaired {dmg:0} damage for ₹{cost}");
            return cost;
        }

        /// <summary>Repairs as many points as the wallet can afford.</summary>
        public int TryPartialRepair()
        {
            if (_wallet == null || _damage == null || _config == null)
                return 0;

            float dmg = _damage.Damage;
            if (dmg <= 0.01f)
                return 0;

            int perPoint = Mathf.Max(1, _config.RepairCostPerDamagePoint);
            int affordablePoints = _wallet.Balance / perPoint;
            if (affordablePoints <= 0)
                return 0;

            float points = Mathf.Min(dmg, affordablePoints);
            int cost = Mathf.CeilToInt(points * perPoint);
            if (!_wallet.TryDebit(cost, "garage-repair-partial"))
                return 0;

            _damage.RepairBy(points);
            Log.Info("Maintenance", $"Partial repair {points:0} pts for ₹{cost}");
            return cost;
        }
    }
}
