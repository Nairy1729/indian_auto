using AutoSim.Core.Save;
using AutoSim.Core.Services;
using AutoSim.Input;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>Settings → Controls → Edit Layout. One canvas panel, not a second HUD canvas.</summary>
    public sealed class ControlLayoutEditor : MonoBehaviour
    {
        public static bool Editing { get; private set; }

        [SerializeField] GameObject _root;
        [SerializeField] TouchVehicleInput _input;
        [SerializeField] Text _status;
        [SerializeField] DraggableHudControl[] _controls;

        public void Show()
        {
            if (_root != null)
                _root.SetActive(true);
            Refresh();
        }

        public void Hide()
        {
            Editing = false;
            if (_root != null)
                _root.SetActive(false);
        }

        public void OnClickEditLayout()
        {
            Editing = !Editing;
            Refresh();
        }

        public void OnClickResetLayout()
        {
            if (_controls == null)
                return;
            for (int i = 0; i < _controls.Length; i++)
            {
                if (_controls[i] != null)
                    _controls[i].ResetLayout();
            }
        }

        public void OnClickSchemeButtons() => SetScheme(0);
        public void OnClickSchemeWheel() => SetScheme(1);
        public void OnClickSchemeTilt() => SetScheme(2);

        public void OnAssistChanged(float value)
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            save.Data.Settings.SteeringAssist = Mathf.Clamp01(value);
            save.Save();
            _input?.SetSteeringAssist(value);
        }

        public void OnDeadZoneChanged(float value)
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            save.Data.Settings.TiltDeadZone = value;
            save.Save();
            _input?.SetTiltDeadZone(value);
        }

        public void OnClickCalibrateTilt() => _input?.CalibrateTilt();

        void SetScheme(int scheme)
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data?.Settings == null)
                return;
            save.Data.Settings.ControlScheme = scheme;
            save.Save();
            _input?.SetScheme((ControlScheme)scheme);
            Refresh();
        }

        void Refresh()
        {
            if (_status == null)
                return;
            int scheme = 0;
            if (GameServices.TryGetSave(out ISaveService save) && save.Data?.Settings != null)
                scheme = save.Data.Settings.ControlScheme;
            string name = scheme == 1 ? "wheel" : scheme == 2 ? "tilt" : "buttons";
            _status.text = GameServices.Localization != null
                ? GameServices.Localization.Get(Editing ? "ui_layout_editing" : "ui_layout_idle") + " / " + name
                : name;
        }
    }
}
