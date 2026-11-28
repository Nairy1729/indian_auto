using System;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;

namespace AutoSim.Core.Localization
{
    /// <summary>EN/HI lookup. UI binds labels to keys; this service never references UI.</summary>
    public sealed class LocalizationService : MonoBehaviour, ILocalizationService
    {
        [SerializeField] StringTable _table;
        [SerializeField] LocaleId _locale = LocaleId.En;

        public LocaleId Locale => _locale;
        public event Action LocaleChanged;

        public void Configure(StringTable table) => _table = table;

        void OnEnable()
        {
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                _locale = (LocaleId)Mathf.Clamp(save.Data.Settings.Locale, 0, 1);
            GameServices.RegisterLocalization(this);
        }

        void OnDisable()
        {
            if (GameServices.Localization == (ILocalizationService)this)
                GameServices.RegisterLocalization(null);
        }

        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;
            if (_table != null && _table.TryGet(key, _locale, out string value))
                return value;
            return key;
        }

        public void SetLocale(LocaleId locale)
        {
            _locale = locale;
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
            {
                save.Data.Settings.Locale = (int)locale;
                save.Save();
            }

            LocaleChanged?.Invoke();
        }
    }
}
