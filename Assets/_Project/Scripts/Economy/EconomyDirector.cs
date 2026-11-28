using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using AutoSim.Vehicle;
using UnityEngine;

namespace AutoSim.Economy
{
    /// <summary>
    /// Scene root for economy: hydrates from save, wires systems, autosaves on ride complete / pause.
    /// </summary>
    public sealed class EconomyDirector : MonoBehaviour, IGarageQuery, IRewardGrants
    {
        [SerializeField] EconomyConfig _config;
        [SerializeField] UpgradeCatalog _catalog;
        [SerializeField] AutoRickshawController _vehicle;
        [SerializeField] VehicleDamage _damage;
        [SerializeField] VehicleTelemetry _telemetry;

        [Header("Event channels")]
        [SerializeField] FloatEventChannel _walletChanged;
        [SerializeField] FloatEventChannel _fuelChanged;
        [SerializeField] RideCompletedEventChannel _rideCompleted;
        [SerializeField] StringEventChannel _buyUpgrade;
        [SerializeField] VoidEventChannel _repairRequested;
        [SerializeField] VoidEventChannel _refuelRequested;

        [Header("Systems (auto-added if missing)")]
        [SerializeField] Wallet _wallet;
        [SerializeField] FuelSystem _fuel;
        [SerializeField] MaintenanceSystem _maintenance;
        [SerializeField] UnlockSystem _unlocks;
        [SerializeField] UpgradeService _upgrades;

        EndOfDaySummary _day;

        /// <summary>Active scene director for zones (avoids FindObjectOfType at runtime).</summary>
        public static EconomyDirector Active { get; private set; }

        public Wallet Wallet => _wallet;
        public FuelSystem Fuel => _fuel;
        public MaintenanceSystem Maintenance => _maintenance;
        public UnlockSystem Unlocks => _unlocks;
        public UpgradeService Upgrades => _upgrades;
        public EndOfDaySummary DaySummary => _day;
        public EconomyConfig Config => _config;

        public float Balance => _wallet != null ? _wallet.Balance : 0f;
        public float FuelLitres => _fuel != null ? _fuel.CurrentLitres : 0f;
        public float Damage01 => _damage != null ? _damage.Damage / 100f : 0f;
        public int RepairCost => _maintenance != null ? _maintenance.EstimateFullRepairCost() : 0;

        public int ListingCount => _upgrades?.Catalog?.Upgrades != null ? _upgrades.Catalog.Upgrades.Count : 0;

        public bool TryGetListing(int index, out GarageListing listing)
        {
            listing = default;
            if (_upgrades?.Catalog?.Upgrades == null || index < 0 || index >= _upgrades.Catalog.Upgrades.Count)
                return false;
            UpgradeDefinition def = _upgrades.Catalog.Upgrades[index];
            if (def == null)
                return false;
            bool locked = _unlocks != null && !string.IsNullOrEmpty(def.RequiredUnlockId) && !_unlocks.IsUnlocked(def.RequiredUnlockId);
            listing = new GarageListing
            {
                Id = def.Id,
                DisplayName = def.DisplayName,
                Cost = def.Cost,
                Owned = _upgrades.Owns(def.Id),
                Locked = locked
            };
            return true;
        }

        public void Configure(
            EconomyConfig config,
            UpgradeCatalog catalog,
            AutoRickshawController vehicle,
            FloatEventChannel walletChanged,
            FloatEventChannel fuelChanged,
            RideCompletedEventChannel rideCompleted)
        {
            _config = config;
            _catalog = catalog;
            _vehicle = vehicle;
            _walletChanged = walletChanged;
            _fuelChanged = fuelChanged;
            _rideCompleted = rideCompleted;
            if (vehicle != null)
            {
                _telemetry = vehicle.Telemetry;
                _damage = vehicle.GetComponent<VehicleDamage>();
            }
        }

        void Awake()
        {
            EnsureSystems();
            EnsureSaveRegistered();
            HydrateFromSave();
        }

        void OnEnable()
        {
            Active = this;
            GameServices.RegisterGarage(this);
            GameServices.RegisterRewards(this);
            if (_rideCompleted != null)
                _rideCompleted.Raised += OnRideCompleted;
            if (_buyUpgrade != null)
                _buyUpgrade.Raised += OnBuyRequested;
            if (_repairRequested != null)
                _repairRequested.Raised += OnRepairRequested;
            if (_refuelRequested != null)
                _refuelRequested.Raised += OnRefuelRequested;
        }

        void OnDisable()
        {
            if (Active == this)
                Active = null;
            if (GameServices.Garage == (IGarageQuery)this)
                GameServices.RegisterGarage(null);
            if (GameServices.Rewards == (IRewardGrants)this)
                GameServices.RegisterRewards(null);
            if (_rideCompleted != null)
                _rideCompleted.Raised -= OnRideCompleted;
            if (_buyUpgrade != null)
                _buyUpgrade.Raised -= OnBuyRequested;
            if (_repairRequested != null)
                _repairRequested.Raised -= OnRepairRequested;
            if (_refuelRequested != null)
                _refuelRequested.Raised -= OnRefuelRequested;
        }

        void OnBuyRequested(string id) => TryBuyUpgrade(id);

        void OnRepairRequested() => TryGarageFullRepair();

        void OnRefuelRequested() => RefuelAtPump(999f);

        void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
                PersistToSave(autosaveReason: "pause");
        }

        void EnsureSystems()
        {
            if (_wallet == null)
                _wallet = gameObject.GetComponent<Wallet>() ?? gameObject.AddComponent<Wallet>();
            if (_fuel == null)
                _fuel = gameObject.GetComponent<FuelSystem>() ?? gameObject.AddComponent<FuelSystem>();
            if (_maintenance == null)
                _maintenance = gameObject.GetComponent<MaintenanceSystem>() ?? gameObject.AddComponent<MaintenanceSystem>();
            if (_unlocks == null)
                _unlocks = gameObject.GetComponent<UnlockSystem>() ?? gameObject.AddComponent<UnlockSystem>();
            if (_upgrades == null)
                _upgrades = gameObject.GetComponent<UpgradeService>() ?? gameObject.AddComponent<UpgradeService>();

            if (_vehicle == null)
                Log.Warn("Economy", "EconomyDirector has no vehicle assigned — call Configure from scene scaffold.");
            else
            {
                _telemetry = _vehicle.Telemetry;
                if (_damage == null)
                    _damage = _vehicle.GetComponent<VehicleDamage>();
            }
        }

        static void EnsureSaveRegistered()
        {
            if (GameServices.Save != null)
                return;

            var save = new SaveService();
            save.LoadOrCreate(GameSaveData.CreateDefault(500, 12f, 800));
            GameServices.RegisterSave(save);
            Log.Info("Economy", "SaveService registered via EconomyDirector (no BootServices in scene).");
        }

        void HydrateFromSave()
        {
            ISaveService save = GameServices.Save;
            GameSaveData data = save?.Data;
            if (data == null)
            {
                int startCash = _config != null ? _config.StartingSoftCurrency : 500;
                float startFuel = _config != null ? _config.StartingFuelLitres : 12f;
                data = GameSaveData.CreateDefault(startCash, startFuel, _config != null ? _config.DailyTargetRupees : 800);
            }

            _wallet.Configure(_walletChanged, data.SoftCurrency);
            _fuel.Configure(_config, _telemetry, _fuelChanged, data.FuelLitres);
            _maintenance.Configure(_config, _wallet, _damage);
            _unlocks.Hydrate(data.UnlockedIds);
            _upgrades.Configure(_catalog, _wallet, _unlocks, _vehicle);
            _upgrades.Hydrate(data.OwnedUpgradeIds);

            if (_damage != null)
                _damage.SetDamage(data.VehicleDamage);

            _day = data.DaySummary ?? new EndOfDaySummary();
            if (string.IsNullOrEmpty(_day.DayId))
            {
                int target = _config != null ? _config.DailyTargetRupees : 800;
                int dayIndex = data.DayIndex > 0 ? data.DayIndex : 1;
                _day.ResetForNewDay(System.DateTime.UtcNow.ToString("yyyy-MM-dd"), target, dayIndex);
            }

            _fuel.ResetSessionSpent();
        }

        /// <summary>Advances day index, resets summary, persists. Used by end-of-day flow.</summary>
        public void BeginNextDay()
        {
            if (!GameServices.TryGetSave(out ISaveService save))
                return;

            int target = _config != null ? _config.DailyTargetRupees : 800;
            save.Data.DayIndex = Mathf.Max(1, save.Data.DayIndex) + 1;
            _day ??= new EndOfDaySummary();
            _day.ResetForNewDay(System.DateTime.UtcNow.ToString("yyyy-MM-dd"), target, save.Data.DayIndex);
            save.Data.DaySummary = _day;
            PersistToSave("new-day");
        }

        public void PersistToSave(string autosaveReason = null)
        {
            if (!GameServices.TryGetSave(out ISaveService save))
                return;

            GameSaveData data = save.Data;
            data.SoftCurrency = _wallet != null ? _wallet.Balance : data.SoftCurrency;
            data.FuelLitres = _fuel != null ? _fuel.CurrentLitres : data.FuelLitres;
            data.VehicleDamage = _damage != null ? _damage.Damage : data.VehicleDamage;
            data.OwnedUpgradeIds = _upgrades != null ? _upgrades.ToArray() : data.OwnedUpgradeIds;
            data.UnlockedIds = _unlocks != null ? _unlocks.ToArray() : data.UnlockedIds;
            if (_day != null)
            {
                _day.RecalcNet();
                data.DaySummary = _day;
                if (_day.DayIndex > 0)
                    data.DayIndex = _day.DayIndex;
            }
            save.Save();
            if (!string.IsNullOrEmpty(autosaveReason))
                Log.Info("Save", $"Autosave ({autosaveReason})");
        }

        void OnRideCompleted(RideCompletedInfo info)
        {
            if (_wallet != null && info.FareEarned > 0)
                _wallet.Credit(info.FareEarned, "ride-fare");

            float fuelSpent = info.FuelSpentLitres;
            if (fuelSpent <= 0f && _fuel != null)
                fuelSpent = _fuel.ConsumeSessionSpentAndReset();
            else
                _fuel?.ResetSessionSpent();

            _day?.RecordRide(info.FareEarned, fuelSpent, info.DamageAtEnd);
            PersistToSave("ride-complete");
        }

        public int RefuelAtPump(float litres)
        {
            int spent = _fuel != null ? _fuel.RefuelAtPump(_wallet, litres) : 0;
            if (spent > 0 && _day != null)
            {
                _day.FuelCostPaid += spent;
                _day.RecalcNet();
            }
            if (spent > 0)
                PersistToSave("refuel");
            return spent;
        }

        public int TryGarageFullRepair()
        {
            int spent = _maintenance != null ? _maintenance.TryFullRepair() : 0;
            if (spent > 0 && _day != null)
                _day.RepairCostPaid += spent;
            if (spent > 0)
                PersistToSave("garage-repair");
            return spent;
        }

        public int TryGaragePartialRepair()
        {
            int spent = _maintenance != null ? _maintenance.TryPartialRepair() : 0;
            if (spent > 0 && _day != null)
                _day.RepairCostPaid += spent;
            if (spent > 0)
                PersistToSave("garage-repair");
            return spent;
        }

        public void CreditRupees(int amount, string reason)
        {
            if (amount <= 0 || _wallet == null)
                return;
            _wallet.Credit(amount, reason);
            PersistToSave(string.IsNullOrEmpty(reason) ? "reward" : reason);
        }

        public void GrantFuelLitres(float litres, string reason)
        {
            if (_fuel == null || litres <= 0f)
                return;
            _fuel.Refuel(litres);
            PersistToSave(string.IsNullOrEmpty(reason) ? "free-fuel" : reason);
        }

        public void SkipRepairWait()
        {
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                save.Data.Settings.RepairWaitWaived = true;
            Log.Info("Maintenance", "SkipRepairWait granted. No repair timer is running in this build.");
            PersistToSave("skip-repair-wait");
        }

        public bool TryBuyUpgrade(string upgradeId)
        {
            if (_upgrades == null || !_upgrades.TryPurchase(upgradeId))
                return false;
            UpgradeDefinition def = _catalog != null ? _catalog.FindById(upgradeId) : null;
            if (def != null && _day != null)
                _day.UpgradeSpend += def.Cost;
            PersistToSave("upgrade");
            return true;
        }

        /// <summary>Dev/helper: raise a synthetic ride complete for wiring tests.</summary>
        public void DebugCompleteRide(int fare)
        {
            float fuelSpent = _fuel != null ? _fuel.ConsumeSessionSpentAndReset() : 0f;
            float dmg = _damage != null ? _damage.Damage : 0f;
            var info = RideCompletedInfo.Create(fare, 0f, fuelSpent, dmg, _day != null && _day.DailyTargetMet);
            if (_rideCompleted != null)
                _rideCompleted.Raise(info);
            else
                OnRideCompleted(info);
        }
    }
}
