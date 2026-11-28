using AutoSim.Core.Monetisation;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>
    /// First-launch consent. Re-opened from Settings. Analytics toggle starts off.
    /// Continue stays disabled until the age gate is on.
    /// </summary>
    public sealed class ConsentScreen : MonoBehaviour
    {
        [SerializeField] GameObject _root;
        [SerializeField] Text _title;
        [SerializeField] Text _body;
        [SerializeField] Toggle _analytics;
        [SerializeField] Toggle _personalised;
        [SerializeField] Toggle _age;
        [SerializeField] Button _continue;
        [SerializeField] Button _privacy;

        bool _built;
        bool _opened;

        void Start()
        {
            EnsureUi();
            if (GameServices.Localization != null)
                GameServices.Localization.LocaleChanged += RefreshCopy;
            if (_opened)
                return;
            ConsentService consent = MonetisationServices.Consent;
            if (consent == null || consent.Completed)
                Hide();
            else
                Show(false);
        }

        void OnDestroy()
        {
            if (GameServices.Localization != null)
                GameServices.Localization.LocaleChanged -= RefreshCopy;
        }

        public void Show(bool reopen)
        {
            _opened = true;
            EnsureUi();
            ConsentService consent = MonetisationServices.Consent;
            if (_analytics != null)
                _analytics.isOn = consent != null && consent.AnalyticsEnabled;
            if (_personalised != null)
                _personalised.isOn = consent != null && consent.PersonalisedAds;
            if (_age != null)
                _age.isOn = consent != null && consent.AgeConfirmed;
            if (_root != null)
                _root.SetActive(true);
            RefreshCopy();
            RefreshContinue();
            if (reopen)
                LogOpen();
        }

        public void Hide()
        {
            if (_root != null)
                _root.SetActive(false);
        }

        public void OnClickPrivacy() => MonetisationServices.Consent?.OpenPrivacyPolicy();

        public void OnToggleChanged() => RefreshContinue();

        public void OnClickContinue()
        {
            bool age = _age == null || _age.isOn;
            if (!age)
                return;

            bool analytics = _analytics != null && _analytics.isOn;
            bool personalised = _personalised != null && _personalised.isOn;
            MonetisationServices.Consent?.Apply(analytics, personalised, true);
            Hide();
        }

        void RefreshContinue()
        {
            if (_continue != null)
                _continue.interactable = _age == null || _age.isOn;
        }

        void RefreshCopy()
        {
            if (_title != null)
                _title.text = T("consent_title", "Before you drive");
            if (_body != null)
                _body.text = T("consent_body", "AutoSim is offline-first. Ads stay off until you agree.");
        }

        static string T(string key, string fallback)
        {
            string value = GameServices.Localization != null ? GameServices.Localization.Get(key) : key;
            return string.IsNullOrEmpty(value) || value == key ? fallback : value;
        }

        static void LogOpen()
        {
            AutoSim.Core.Logging.Log.Info("Consent", "Consent screen reopened.");
        }

        void EnsureUi()
        {
            if (_built || _root != null)
                return;
            _built = true;

            var canvasGo = new GameObject("ConsentCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            var panel = new GameObject("Panel");
            panel.transform.SetParent(canvasGo.transform, false);
            var image = panel.AddComponent<Image>();
            image.color = new Color(0.08f, 0.1f, 0.08f, 0.94f);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(48f, 48f);
            rect.offsetMax = new Vector2(-48f, -48f);
            _root = panel;

            _title = Label(panel.transform, "Title", new Vector2(0.5f, 0.86f), 36);
            _body = Label(panel.transform, "Body", new Vector2(0.5f, 0.68f), 24);
            _analytics = MakeToggle(panel.transform, "Analytics", new Vector2(0.5f, 0.5f), "consent_analytics", "Share anonymous usage");
            _personalised = MakeToggle(panel.transform, "Personalised", new Vector2(0.5f, 0.38f), "consent_ads", "Personalised ads");
            _age = MakeToggle(panel.transform, "Age", new Vector2(0.5f, 0.26f), "consent_age", "I am 18 or older");
            _analytics.isOn = false;
            _personalised.isOn = false;
            _age.isOn = false;
            _privacy = MakeButton(panel.transform, "Privacy", new Vector2(0.32f, 0.12f), "consent_privacy", "Privacy policy", OnClickPrivacy);
            _continue = MakeButton(panel.transform, "Continue", new Vector2(0.68f, 0.12f), "consent_continue", "Continue", OnClickContinue);
        }

        static Text Label(Transform parent, string name, Vector2 anchor, int size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            var rect = text.rectTransform;
            rect.anchorMin = anchor - new Vector2(0.4f, 0.06f);
            rect.anchorMax = anchor + new Vector2(0.4f, 0.06f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return text;
        }

        Toggle MakeToggle(Transform parent, string name, Vector2 anchor, string key, string fallback)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0.12f);
            var toggle = go.AddComponent<Toggle>();
            toggle.targetGraphic = image;
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.sizeDelta = new Vector2(720f, 48f);
            var label = Label(go.transform, "Label", new Vector2(0.5f, 0.5f), 22);
            label.alignment = TextAnchor.MiddleLeft;
            label.text = T(key, fallback);
            toggle.onValueChanged.AddListener(_ => OnToggleChanged());
            return toggle;
        }

        Button MakeButton(Transform parent, string name, Vector2 anchor, string key, string fallback, UnityEngine.Events.UnityAction click)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = new Color(0.85f, 0.55f, 0.15f, 1f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.sizeDelta = new Vector2(280f, 64f);
            var label = Label(go.transform, "Label", new Vector2(0.5f, 0.5f), 22);
            label.color = new Color(0.1f, 0.08f, 0.05f, 1f);
            label.text = T(key, fallback);
            button.onClick.AddListener(click);
            return button;
        }
    }
}
