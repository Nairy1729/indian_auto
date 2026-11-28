using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    public sealed class WeatherTimeWidget : MonoBehaviour
    {
        [SerializeField] Text _label;

        void Update()
        {
            if (_label == null)
                return;
            string hour = "--";
            if (GameServices.TryGetTimeOfDay(out ITimeOfDayService time))
                hour = $"{Mathf.FloorToInt(time.Hour):00}:{Mathf.FloorToInt((time.Hour % 1f) * 60f):00}";
            string weather = "weather_clear";
            if (GameServices.Weather != null)
                weather = GameServices.Weather.ConditionKey;
            string local = GameServices.Localization != null ? GameServices.Localization.Get(weather) : weather;
            _label.text = hour + "  " + local;
        }
    }
}
