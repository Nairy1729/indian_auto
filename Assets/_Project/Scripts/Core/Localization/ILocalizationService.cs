using System;

namespace AutoSim.Core.Localization
{
    public interface ILocalizationService
    {
        LocaleId Locale { get; }
        event Action LocaleChanged;
        string Get(string key);
        void SetLocale(LocaleId locale);
    }
}
