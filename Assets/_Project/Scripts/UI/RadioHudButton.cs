using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>HUD radio control. Next / previous / off go through IRadioService.</summary>
    public sealed class RadioHudButton : MonoBehaviour
    {
        [SerializeField] Text _label;

        void Update()
        {
            if (_label == null)
                return;
            IRadioService radio = GameServices.Radio;
            _label.text = radio == null ? "Radio" : radio.CurrentStationName;
        }

        public void OnClickNext() => GameServices.Radio?.Next();
        public void OnClickPrevious() => GameServices.Radio?.Previous();
        public void OnClickOff() => GameServices.Radio?.ToggleOff();
    }
}