using AutoSim.Core.Events;
using AutoSim.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>World/screen prompt when player enters a fuel pump zone.</summary>
    public sealed class RefuelPrompt : MonoBehaviour
    {
        [SerializeField] BoolEventChannel _atPumpChannel;
        [SerializeField] EconomyDirector _director;
        [SerializeField] GameObject _root;
        [SerializeField] Text _label;
        [SerializeField] float _defaultLitres = 999f;

        public void Configure(BoolEventChannel atPump, EconomyDirector director, GameObject root, Text label)
        {
            _atPumpChannel = atPump;
            _director = director;
            _root = root;
            _label = label;
        }

        void OnEnable()
        {
            if (_atPumpChannel != null)
                _atPumpChannel.Raised += OnAtPump;
            SetVisible(false);
        }

        void OnDisable()
        {
            if (_atPumpChannel != null)
                _atPumpChannel.Raised -= OnAtPump;
        }

        void OnAtPump(bool inside)
        {
            if (!inside)
            {
                SetVisible(false);
                return;
            }

            int estimate = 0;
            if (_director?.Fuel != null && _director.Config != null)
            {
                float need = _director.Fuel.CapacityLitres - _director.Fuel.CurrentLitres;
                estimate = Mathf.CeilToInt(need * _director.Config.RefuelPricePerLitre);
            }

            if (_label != null)
                _label.text = estimate > 0 ? $"Refuel ~₹{estimate} — tap" : "Refuel — tap";
            SetVisible(true);
        }

        public void OnClickRefuel()
        {
            if (_director == null)
                _director = EconomyDirector.Active;
            _director?.RefuelAtPump(_defaultLitres);
            SetVisible(false);
        }

        void SetVisible(bool visible)
        {
            if (_root != null)
                _root.SetActive(visible);
        }
    }
}
