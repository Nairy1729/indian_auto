using System;
using AutoSim.Core.Logging;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Core.Monetisation
{
    /// <summary>
    /// First-launch choices persisted on the save. Analytics defaults off.
    /// UMP runs only when AUTOSIM_ADMOB is compiled in.
    /// </summary>
    public sealed class ConsentService
    {
        readonly MonetisationSettings _settings;
        PlayerSettingsData _data;

        public ConsentService(MonetisationSettings settings) => _settings = settings;

        public bool Completed => _data != null && _data.ConsentCompleted;
        public bool AnalyticsEnabled => _data != null && _data.AnalyticsEnabled;
        public bool PersonalisedAds => _data != null && _data.PersonalisedAds;
        public bool AgeConfirmed => _data != null && _data.AgeConfirmed;
        public bool RemoveAds => _data != null && _data.RemoveAds;

        public string PrivacyPolicyUrl =>
            _settings != null && !string.IsNullOrWhiteSpace(_settings.privacyPolicyUrl)
                ? _settings.privacyPolicyUrl
                : "https://example.com/autosim/privacy";

        public event Action Changed;

        public void Load()
        {
            _data = CurrentSettings();
            if (_data == null)
                return;

            if (!_data.ConsentCompleted)
            {
                _data.AnalyticsEnabled = false;
                _data.PersonalisedAds = false;
            }
        }

        public void Apply(bool analytics, bool personalisedAds, bool ageConfirmed)
        {
            _data = CurrentSettings();
            if (_data == null)
            {
                Log.Warn("Consent", "No save — consent not stored.");
                return;
            }

            if (!ageConfirmed)
            {
                Log.Warn("Consent", "Age gate not confirmed.");
                return;
            }

            _data.ConsentCompleted = true;
            _data.AgeConfirmed = true;
            _data.AnalyticsEnabled = analytics;
            _data.PersonalisedAds = personalisedAds && ageConfirmed;
            GameServices.Save.Save();
            Log.Info("Consent",
                $"Saved analytics={_data.AnalyticsEnabled} personalised={_data.PersonalisedAds} age=yes");
            Changed?.Invoke();
            RequestUmp();
        }

        public void SetRemoveAds(bool owned)
        {
            _data = CurrentSettings();
            if (_data == null)
                return;
            _data.RemoveAds = owned;
            GameServices.Save.Save();
            Changed?.Invoke();
        }

        public void OpenPrivacyPolicy()
        {
            Application.OpenURL(PrivacyPolicyUrl);
        }

        public void RequestUmp()
        {
            if (RemoveAds || !Completed || !AgeConfirmed)
                return;

#if AUTOSIM_ADMOB
            // TagForUnderAgeOfConsent has a private setter. The Builder is the public API.
            GoogleMobileAds.Ump.Api.ConsentRequestParameters parameters =
                new GoogleMobileAds.Ump.Api.ConsentRequestParameters.Builder()
                    .SetTagForUnderAgeOfConsent(false)
                    .Build();
            GoogleMobileAds.Ump.Api.ConsentInformation.Update(parameters, error =>
            {
                if (error != null)
                {
                    Log.Warn("Consent", error.Message);
                    return;
                }

                GoogleMobileAds.Ump.Api.ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
                {
                    if (formError != null)
                        Log.Warn("Consent", formError.Message);
                });
            });
#else
            Log.Info("Consent", "UMP skipped (AUTOSIM_ADMOB not defined).");
#endif
        }

        static PlayerSettingsData CurrentSettings()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data == null)
                return null;
            if (save.Data.Settings == null)
                save.Data.Settings = new PlayerSettingsData();
            return save.Data.Settings;
        }
    }
}
