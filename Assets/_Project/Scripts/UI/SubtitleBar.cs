using AutoSim.Core.Events;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    public sealed class SubtitleBar : MonoBehaviour
    {
        [SerializeField] StringEventChannel _dialogue;
        [SerializeField] Text _line;
        [SerializeField] float _seconds = 4f;

        float _hideAt;

        void OnEnable()
        {
            if (_dialogue != null)
                _dialogue.Raised += OnLine;
        }

        void OnDisable()
        {
            if (_dialogue != null)
                _dialogue.Raised -= OnLine;
        }

        void OnLine(string key)
        {
            if (!Enabled())
                return;
            if (_line == null)
                return;
            _line.gameObject.SetActive(true);
            _line.text = GameServices.Localization != null ? GameServices.Localization.Get(key) : key;
            _hideAt = Time.unscaledTime + _seconds;
        }

        void Update()
        {
            if (_line == null || !_line.gameObject.activeSelf)
                return;
            if (Time.unscaledTime >= _hideAt)
                _line.gameObject.SetActive(false);
        }

        static bool Enabled()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return true;
            return save.Data.Settings.SubtitlesEnabled;
        }
    }
}
