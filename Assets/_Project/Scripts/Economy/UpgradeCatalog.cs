using System.Collections.Generic;
using UnityEngine;

namespace AutoSim.Economy
{
    [CreateAssetMenu(menuName = "AutoSim/Economy/Upgrade Catalog", fileName = "SO_UpgradeCatalog_Default")]
    public sealed class UpgradeCatalog : ScriptableObject
    {
        public List<UpgradeDefinition> Upgrades = new List<UpgradeDefinition>();

        public UpgradeDefinition FindById(string id)
        {
            if (string.IsNullOrEmpty(id) || Upgrades == null)
                return null;
            for (int i = 0; i < Upgrades.Count; i++)
            {
                UpgradeDefinition u = Upgrades[i];
                if (u != null && u.Id == id)
                    return u;
            }

            return null;
        }

        public void GetByCategory(UpgradeCategory category, List<UpgradeDefinition> results)
        {
            results.Clear();
            if (Upgrades == null)
                return;
            for (int i = 0; i < Upgrades.Count; i++)
            {
                UpgradeDefinition u = Upgrades[i];
                if (u != null && u.Category == category)
                    results.Add(u);
            }
        }
    }
}
