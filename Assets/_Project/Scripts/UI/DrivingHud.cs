using AutoSim.Core.Events;
using AutoSim.Core.Services;
using AutoSim.Vehicle;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>
    /// Driving HUD: speed/gear from telemetry; fuel/wallet from float channels.
    /// Never references Wallet or MissionManager directly.
    /// </summary>
    public sealed class DrivingHud : MonoBehaviour
    {
        [SerializeField] VehicleTelemetry _telemetry;
        [SerializeField] FloatEventChannel _walletChanged;
        [SerializeField] FloatEventChannel _fuelChanged;
        [SerializeField] float _fuelCapacityLitres = 12f;

        [Header("Texts")]
        [SerializeField] Text _speedGearText;
        [SerializeField] Text _walletText;
        [SerializeField] Text _rideStateText;
        [SerializeField] Text _destinationText;
        [SerializeField] Text _dailyText;

        [Header("Bars")]
        [SerializeField] Image _fuelBar;
        [SerializeField] Image _damageBar;

        [Header("Minimap")]
        [SerializeField] RectTransform _minimapArrow;

        float _wallet;
        float _fuelLitres;
        Transform _player;

        public void Configure(
            VehicleTelemetry telemetry,
            Text speedGearText,
            FloatEventChannel walletChanged = null,
            FloatEventChannel fuelChanged = null,
            Text walletText = null,
            Image fuelBar = null,
            Image damageBar = null,
            Text rideStateText = null,
            Text destinationText = null,
            Text dailyText = null,
            RectTransform minimapArrow = null,
            float fuelCapacity = 12f)
        {
            _telemetry = telemetry;
            _speedGearText = speedGearText;
            _walletChanged = walletChanged;
            _fuelChanged = fuelChanged;
            _walletText = walletText;
            _fuelBar = fuelBar;
            _damageBar = damageBar;
            _rideStateText = rideStateText;
            _destinationText = destinationText;
            _dailyText = dailyText;
            _minimapArrow = minimapArrow;
            _fuelCapacityLitres = fuelCapacity > 0.01f ? fuelCapacity : 12f;
            if (telemetry != null)
                _player = telemetry.transform;
        }

        void OnEnable()
        {
            if (_walletChanged != null) _walletChanged.Raised += OnWallet;
            if (_fuelChanged != null) _fuelChanged.Raised += OnFuel;
        }

        void OnDisable()
        {
            if (_walletChanged != null) _walletChanged.Raised -= OnWallet;
            if (_fuelChanged != null) _fuelChanged.Raised -= OnFuel;
        }

        void Update()
        {
            RefreshTelemetry();
            RefreshBars();
        }

        void OnWallet(float value)
        {
            _wallet = value;
            if (_walletText != null)
                _walletText.text = $"₹{_wallet:0}";
        }

        void OnFuel(float litres) => _fuelLitres = litres;

        void RefreshTelemetry()
        {
            if (_telemetry == null || _speedGearText == null)
                return;

            string gear = _telemetry.Gear switch
            {
                VehicleGear.Forward => "D",
                VehicleGear.Reverse => "R",
                _ => "N"
            };

            _speedGearText.text = $"{_telemetry.SpeedKmh:0} km/h  {gear}";
        }

        void RefreshBars()
        {
            if (_fuelBar != null)
            {
                float fill = _fuelCapacityLitres > 0.01f
                    ? Mathf.Clamp01(_fuelLitres / _fuelCapacityLitres)
                    : 0f;
                _fuelBar.fillAmount = fill;
            }

            if (_damageBar != null && _telemetry != null)
                _damageBar.fillAmount = Mathf.Clamp01(_telemetry.Damage / 100f);
        }

        public void SetRideStateText(string text)
        {
            if (_rideStateText != null)
                _rideStateText.text = text ?? string.Empty;
        }

        public void SetDestinationText(string text)
        {
            if (_destinationText != null)
                _destinationText.text = text ?? string.Empty;
        }

        public void SetDailyText(string text)
        {
            if (_dailyText != null)
                _dailyText.text = text ?? string.Empty;
        }

        public void SetMinimapDirection(Vector3 worldTarget)
        {
            if (_minimapArrow == null || _player == null)
                return;

            Vector3 to = worldTarget - _player.position;
            to.y = 0f;
            if (to.sqrMagnitude < 0.001f)
                return;

            float angle = Vector3.SignedAngle(_player.forward, to.normalized, Vector3.up);
            _minimapArrow.localEulerAngles = new Vector3(0f, 0f, -angle);
        }

        public void OnClickPause()
        {
            if (GameServices.TryGetPause(out IPauseService pause))
                pause.Pause();
        }
    }
}
