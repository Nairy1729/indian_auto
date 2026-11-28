using AutoSim.Core.Localization;
using AutoSim.Core.Services;
using TMPro;
using UnityEngine;

namespace AutoSim.UI
{
    /// <summary>One label, one key. Font asset is assigned when the Noto TMP font exists.</summary>
    public sealed class LocalizedLabel : MonoBehaviour
    {
        [SerializeField] string _key;
        [SerializeField] TMP_Text _text;
        [SerializeField] TMP_FontAsset _font;

        public void SetKey(string key)
        {
            _key = key;
            Refresh();
        }

        void Awake()
        {
            if (_text == null)
                _text = GetComponent<TMP_Text>();
        }

        void OnEnable()
        {
            if (GameServices.Localization != null)
                GameServices.Localization.LocaleChanged += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            if (GameServices.Localization != null)
                GameServices.Localization.LocaleChanged -= Refresh;
        }

        public void Refresh()
        {
            if (_text == null)
                return;
            if (_font != null)
                _text.font = _font;
            ILocalizationService loc = GameServices.Localization;
            _text.text = loc != null ? loc.Get(_key) : _key;
        }
    }
}
