using AutoSim.Core.Events;
using AutoSim.Core.Logging;
using UnityEngine;

namespace AutoSim.Core.Monetisation
{
    /// <summary>
    /// Boot-scene registrar. Lives in AutoSim.Monetisation so Core does not reference this assembly.
    /// Add it to the same object as GameBootstrap.
    /// </summary>
    [DefaultExecutionOrder(-400)]
    public sealed class MonetisationBootstrap : MonoBehaviour
    {
        [SerializeField] MonetisationSettings _settings;
        [SerializeField] RideStateChangedEventChannel _rideState;
        [SerializeField] FarePaidEventChannel _farePaid;

        IAdProvider _ads;
        IPurchaseProvider _purchases;
        ConsentService _consent;
        RewardedPlacementService _rewarded;
        bool _adsInitialized;

        void OnEnable()
        {
            if (_rideState != null)
                _rideState.Raised += OnRide;
            if (_farePaid != null)
                _farePaid.Raised += OnFare;
        }

        void OnDisable()
        {
            if (_rideState != null)
                _rideState.Raised -= OnRide;
            if (_farePaid != null)
                _farePaid.Raised -= OnFare;
        }

        void Start()
        {
            _consent = new ConsentService(_settings);
            _consent.Load();
            _consent.Changed += OnConsentChanged;

#if AUTOSIM_ADMOB
            _ads = new AdMobAdProvider(_settings);
#elif UNITY_EDITOR
            _ads = new EditorFakeAdProvider(this);
#else
            _ads = new NullAdProvider();
#endif

#if AUTOSIM_IAP
            _purchases = new UnityIAPProvider();
#else
            _purchases = new NullPurchaseProvider();
#endif
            _purchases.Purchased += OnPurchased;
            _purchases.Initialize();

            _rewarded = new RewardedPlacementService(_ads, _settings, _consent);
            MonetisationServices.Register(_consent, _purchases, _rewarded);
            TryInitializeAds();
            Log.Info("Boot", "MonetisationBootstrap ready.");
        }

        void OnDestroy()
        {
            if (_consent != null)
                _consent.Changed -= OnConsentChanged;
            if (_purchases != null)
                _purchases.Purchased -= OnPurchased;
            if (MonetisationServices.Consent == _consent)
                MonetisationServices.Clear();
        }

        void OnRide(RideStateChangedInfo info) => AdGate.NoteRideState(info.State);

        void OnFare(FareBreakdown fare) => _rewarded?.NoteFare(fare.Total);

        void OnPurchased(string sku)
        {
            if (sku != Skus.RemoveAds)
                return;
            _consent?.SetRemoveAds(true);
            Log.Info("IAP", "remove_ads stored. Ad calls stay off.");
        }

        void OnConsentChanged() => TryInitializeAds();

        void TryInitializeAds()
        {
            if (_adsInitialized || _ads == null || _consent == null)
                return;
            if (!_consent.Completed || !_consent.AgeConfirmed || _consent.RemoveAds)
                return;

            _ads.Initialize();
            _adsInitialized = true;
        }
    }
}
