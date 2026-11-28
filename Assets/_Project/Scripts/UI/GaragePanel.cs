using System.Text;
using AutoSim.Core.Events;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using AutoSim.Economy;
using AutoSim.Vehicle;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>
    /// Garage: lists UpgradeCatalog (price/owned/buy), repair via MaintenanceSystem.
    /// Upgrades apply through EconomyDirector → RuntimeVehicleStats only.
    /// </summary>
    public sealed class GaragePanel : MonoBehaviour
    {
        [SerializeField] EconomyDirector _director;
        [SerializeField] Text _statusText;
        [SerializeField] Text _walletText;
        [SerializeField] Text _upgradeListText;
        [SerializeField] FloatEventChannel _walletChanged;
        [SerializeField] CosmeticCatalog _cosmetics;
        [SerializeField] VoidEventChannel _cosmeticChanged;
        [SerializeField] VoidEventChannel _repairRequested;
        [SerializeField] VoidEventChannel _refuelRequested;
        [SerializeField] StringEventChannel _buyUpgrade;
        [SerializeField] Text _statsText;

        public void Configure(
            EconomyDirector director,
            Text statusText,
            Text walletText,
            Text upgradeListText = null,
            FloatEventChannel walletChanged = null)
        {
            _director = director;
            _statusText = statusText;
            _walletText = walletText;
            _upgradeListText = upgradeListText;
            _walletChanged = walletChanged;
            Refresh();
        }

        void OnEnable()
        {
            if (_walletChanged != null)
                _walletChanged.Raised += OnWalletChanged;
            Refresh();
        }

        void OnDisable()
        {
            if (_walletChanged != null)
                _walletChanged.Raised -= OnWalletChanged;
        }

        void OnWalletChanged(float _) => Refresh();

        public void Refresh()
        {
            if (_director == null)
                return;

            if (_walletText != null)
            {
                float balance = GameServices.Garage != null ? GameServices.Garage.Balance : 0f;
                _walletText.text = $"₹{balance:0}";
            }

            float fuel = _director.Fuel != null ? _director.Fuel.CurrentLitres : 0f;
            int repair = _director.Maintenance != null ? _director.Maintenance.EstimateFullRepairCost() : 0;

            if (_statusText != null)
            {
                float rating = 3.5f;
                if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                    rating = save.Data.Settings.DriverRating;
                _statusText.text = $"Fuel {fuel:0.0}L | Repair ₹{repair} | Rating {rating:0.0}";
            }

            RefreshUpgradeList();
        }

        void RefreshUpgradeList()
        {
            if (_upgradeListText == null || _director?.Upgrades?.Catalog?.Upgrades == null)
                return;

            var sb = new StringBuilder();
            var catalog = _director.Upgrades.Catalog;
            for (int i = 0; i < catalog.Upgrades.Count; i++)
            {
                UpgradeDefinition def = catalog.Upgrades[i];
                if (def == null)
                    continue;

                bool owned = _director.Upgrades.Owns(def.Id);
                bool locked = _director.Unlocks != null && !_director.Unlocks.IsUnlocked(def.RequiredUnlockId);
                string flag = owned ? "OWNED" : locked ? "LOCKED" : $"₹{def.Cost}";
                sb.AppendLine($"{i + 1}. {def.DisplayName} [{def.Category}] — {flag}");
            }

            _upgradeListText.text = sb.ToString();
        }

        public void OnClickRepair()
        {
            if (_repairRequested != null)
                _repairRequested.Raise();
            else
                _director?.TryGarageFullRepair();
            Refresh();
        }

        public void OnClickRefuel()
        {
            if (_refuelRequested != null)
                _refuelRequested.Raise();
            else
                _director?.RefuelAtPump(999f);
            Refresh();
        }

        public void OnClickPaint(int index)
        {
            if (_cosmetics == null || _cosmetics.PaintSwatches == null || _cosmetics.PaintSwatches.Length == 0)
                return;
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            Color colour = _cosmetics.PaintSwatches[Mathf.Clamp(index, 0, _cosmetics.PaintSwatches.Length - 1)];
            save.Data.Settings.PaintR = colour.r;
            save.Data.Settings.PaintG = colour.g;
            save.Data.Settings.PaintB = colour.b;
            save.Save();
            _cosmeticChanged?.Raise();
        }

        public void OnClickNextDecal()
        {
            if (_cosmetics == null || _cosmetics.Decals == null || _cosmetics.Decals.Length == 0)
                return;
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            int count = _cosmetics.Decals.Length;
            save.Data.Settings.DecalSetIndex = (save.Data.Settings.DecalSetIndex + 1) % count;
            save.Save();
            _cosmeticChanged?.Raise();
        }

        public void OnClickCycleHorn()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            PlayerSettingsData settings = save.Data.Settings;
            settings.HornVariantIndex = (settings.HornVariantIndex + 1) % 3;
            save.Save();
            if (_statusText != null)
                _statusText.text += $" | Horn {settings.HornVariantIndex + 1}";
        }

        /// <summary>Buy catalog entry by 1-based index (UI buttons / debug keys).</summary>
        public void OnClickBuyIndex(int oneBasedIndex)
        {
            if (_director?.Upgrades?.Catalog?.Upgrades == null)
                return;
            int i = oneBasedIndex - 1;
            if (i < 0 || i >= _director.Upgrades.Catalog.Upgrades.Count)
                return;
            UpgradeDefinition def = _director.Upgrades.Catalog.Upgrades[i];
            if (def == null)
                return;
            if (_buyUpgrade != null)
                _buyUpgrade.Raise(def.Id);
            else
                _director.TryBuyUpgrade(def.Id);
            Refresh();
        }

        public void OnClickBuyFirstAffordableUpgrade()
        {
            if (_director?.Upgrades?.Catalog?.Upgrades == null)
                return;

            for (int i = 0; i < _director.Upgrades.Catalog.Upgrades.Count; i++)
            {
                UpgradeDefinition def = _director.Upgrades.Catalog.Upgrades[i];
                if (def == null)
                    continue;
                if (_director.TryBuyUpgrade(def.Id))
                    break;
            }

            Refresh();
        }
    }
}
