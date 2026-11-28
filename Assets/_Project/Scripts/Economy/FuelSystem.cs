using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using AutoSim.Vehicle;
using UnityEngine;

namespace AutoSim.Economy
{
    /// <summary>
    /// Consumes fuel from VehicleTelemetry throttle/speed.
    /// Writes DrivePowerMultiplier on telemetry (0 when empty) so Vehicle stays Economy-free.
    /// </summary>
    public sealed class FuelSystem : MonoBehaviour
    {
        [SerializeField] EconomyConfig _config;
        [SerializeField] VehicleTelemetry _telemetry;
        [SerializeField] FloatEventChannel _fuelChangedChannel;
        [SerializeField] float _currentLitres;

        float _sessionSpentLitres;
        float _fuelEventTimer;
        const float FuelEventInterval = 0.25f;

        public float CurrentLitres => _currentLitres;
        public float CapacityLitres => _config != null ? _config.TankCapacityLitres : 12f;
        public float FillNormalized => CapacityLitres > 0.01f ? Mathf.Clamp01(_currentLitres / CapacityLitres) : 0f;
        public float SessionSpentLitres => _sessionSpentLitres;
        public bool IsEmpty => _currentLitres <= 0.001f;

        public void Configure(EconomyConfig config, VehicleTelemetry telemetry, FloatEventChannel fuelChanged, float litres)
        {
            _config = config;
            _telemetry = telemetry;
            _fuelChangedChannel = fuelChanged;
            SetLitres(litres);
        }

        public void SetLitres(float litres, bool raiseEvent = true)
        {
            float cap = CapacityLitres;
            _currentLitres = Mathf.Clamp(litres, 0f, cap);
            ApplyPowerMultiplier();
            if (raiseEvent)
                _fuelChangedChannel?.Raise(_currentLitres);
        }

        public void ResetSessionSpent() => _sessionSpentLitres = 0f;

        public float ConsumeSessionSpentAndReset()
        {
            float spent = _sessionSpentLitres;
            _sessionSpentLitres = 0f;
            return spent;
        }

        /// <summary>Adds fuel up to capacity. Returns litres actually added.</summary>
        public float Refuel(float litresRequested)
        {
            if (litresRequested <= 0f || _config == null)
                return 0f;

            float room = CapacityLitres - _currentLitres;
            float added = Mathf.Min(room, litresRequested);
            if (added <= 0f)
                return 0f;

            SetLitres(_currentLitres + added);
            return added;
        }

        /// <summary>Pays wallet and fills tank (or partial). Returns rupees spent.</summary>
        public int RefuelAtPump(Wallet wallet, float litresRequested)
        {
            if (wallet == null || _config == null || litresRequested <= 0f)
                return 0;

            float room = CapacityLitres - _currentLitres;
            float want = Mathf.Min(room, litresRequested);
            if (want <= 0.01f)
                return 0;

            int cost = Mathf.CeilToInt(want * _config.RefuelPricePerLitre);
            if (!wallet.TryDebit(cost, "refuel"))
            {
                // Afford partial fill.
                int affordableLitres = Mathf.FloorToInt(wallet.Balance / Mathf.Max(1f, _config.RefuelPricePerLitre));
                if (affordableLitres <= 0)
                    return 0;
                want = Mathf.Min(want, affordableLitres);
                cost = Mathf.CeilToInt(want * _config.RefuelPricePerLitre);
                if (!wallet.TryDebit(cost, "refuel-partial"))
                    return 0;
            }

            Refuel(want);
            Log.Info("Fuel", $"Refueled {want:0.00} L for ₹{cost}");
            return cost;
        }

        void Update()
        {
            if (_config == null || _telemetry == null)
                return;

            ApplyPowerMultiplier();

            if (IsEmpty)
                return;

            float speed = _telemetry.SpeedKmh;
            if (speed < _config.MinSpeedKmhForConsumption)
                return;

            float throttle = Mathf.Max(_telemetry.ThrottleAmount, 0.15f);
            float km = speed * (Time.deltaTime / 3600f);
            float burn = _config.LitresPerKmAtFullThrottle * km * throttle;
            if (burn <= 0f)
                return;

            float before = _currentLitres;
            _currentLitres = Mathf.Max(0f, _currentLitres - burn);
            _sessionSpentLitres += before - _currentLitres;
            ApplyPowerMultiplier();

            bool emptied = before > 0.001f && IsEmpty;
            _fuelEventTimer += Time.deltaTime;
            if (emptied || _fuelEventTimer >= FuelEventInterval)
            {
                _fuelEventTimer = 0f;
                _fuelChangedChannel?.Raise(_currentLitres);
            }
        }

        void ApplyPowerMultiplier()
        {
            if (_telemetry == null)
                return;
            _telemetry.SetDrivePowerMultiplier(IsEmpty ? 0f : 1f);
        }
    }
}
