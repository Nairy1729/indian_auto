using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    public enum IndicatorRole
    {
        Neutral = 0,
        Positive = 1,
        Caution = 2,
        Alert = 3
    }

    /// <summary>UI scale plus colour-blind safe indicator tints (blue / yellow / orange).</summary>
    public sealed class AccessibilityApplier : MonoBehaviour
    {
        [SerializeField] CanvasScaler _scaler;
        [SerializeField] Graphic[] _positive;
        [SerializeField] Graphic[] _caution;
        [SerializeField] Graphic[] _alert;

        static readonly Color SafePositive = new Color(0.2f, 0.45f, 0.95f);
        static readonly Color SafeCaution = new Color(0.95f, 0.8f, 0.2f);
        static readonly Color SafeAlert = new Color(0.95f, 0.45f, 0.15f);
        static readonly Color DefaultPositive = new Color(0.2f, 0.75f, 0.3f);
        static readonly Color DefaultCaution = new Color(0.95f, 0.85f, 0.2f);
        static readonly Color DefaultAlert = new Color(0.85f, 0.2f, 0.2f);

        void OnEnable() => Apply();

        public void OnScaleChanged(float value)
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            save.Data.Settings.UiScale = Mathf.Clamp(value, 0.8f, 1.4f);
            save.Save();
            Apply();
        }

        public void OnClickColourBlind()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            save.Data.Settings.ColourBlindSafe = !save.Data.Settings.ColourBlindSafe;
            save.Save();
            Apply();
        }

        public void OnClickSubtitles()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            save.Data.Settings.SubtitlesEnabled = !save.Data.Settings.SubtitlesEnabled;
            save.Save();
        }

        public void Apply()
        {
            float scale = 1f;
            bool safe = false;
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
            {
                scale = save.Data.Settings.UiScale < 0.5f ? 1f : save.Data.Settings.UiScale;
                safe = save.Data.Settings.ColourBlindSafe;
            }

            if (_scaler != null)
                _scaler.referenceResolution = new Vector2(1920f / scale, 1080f / scale);
            Tint(_positive, safe ? SafePositive : DefaultPositive);
            Tint(_caution, safe ? SafeCaution : DefaultCaution);
            Tint(_alert, safe ? SafeAlert : DefaultAlert);
        }

        static void Tint(Graphic[] graphics, Color colour)
        {
            if (graphics == null)
                return;
            for (int i = 0; i < graphics.Length; i++)
            {
                if (graphics[i] != null)
                    graphics[i].color = colour;
            }
        }
    }
}
