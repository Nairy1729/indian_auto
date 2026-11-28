using AutoSim.Core.Events;
using AutoSim.Core.Input;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AutoSim.Core.Tutorial
{
    /// <summary>
    /// First-run steps. Listens to Core channels and the input buffer. Skippable and resumable via save.
    /// </summary>
    public sealed class TutorialService : MonoBehaviour, ITutorialService
    {
        [SerializeField] TutorialSequence _sequence;
        [SerializeField] VehicleInputBuffer _input;
        [SerializeField] VoidEventChannel _horn;
        [SerializeField] RideStateChangedEventChannel _rideState;
        [SerializeField] FarePaidEventChannel _farePaid;
        [SerializeField] FloatEventChannel _fuelChanged;
        [SerializeField] string[] _hostScenes = { "DrivingTestTrack", "Town01_Main" };

        int _index;
        bool _completed;
        bool _active;
        float _fuelSeen = -1f;
        RideMissionStateId _lastRideState;

        public bool IsActive => _active;
        public int StepIndex => _index;
        public int StepCount => _sequence != null && _sequence.Steps != null ? _sequence.Steps.Length : 0;

        public string TitleKey => Current != null ? Current.TitleKey : string.Empty;
        public string BodyKey => Current != null ? Current.BodyKey : string.Empty;

        TutorialStep Current =>
            _sequence != null && _sequence.Steps != null && _index >= 0 && _index < _sequence.Steps.Length
                ? _sequence.Steps[_index]
                : null;

        void OnEnable()
        {
            LoadProgress();
            _active = !_completed && HostScene();
            GameServices.RegisterTutorial(this);
            if (_horn != null) _horn.Raised += OnHorn;
            if (_rideState != null) _rideState.Raised += OnRide;
            if (_farePaid != null) _farePaid.Raised += OnFare;
            if (_fuelChanged != null) _fuelChanged.Raised += OnFuel;
            SceneManager.sceneLoaded += OnScene;
        }

        void OnDisable()
        {
            if (_horn != null) _horn.Raised -= OnHorn;
            if (_rideState != null) _rideState.Raised -= OnRide;
            if (_farePaid != null) _farePaid.Raised -= OnFare;
            if (_fuelChanged != null) _fuelChanged.Raised -= OnFuel;
            SceneManager.sceneLoaded -= OnScene;
            if (GameServices.Tutorial == (ITutorialService)this)
                GameServices.RegisterTutorial(null);
        }

        void Update()
        {
            if (!_active || _input == null)
                return;
            VehicleInputState state = _input.Current;
            TutorialStep step = Current;
            if (step == null)
                return;
            switch (step.Kind)
            {
                case TutorialStepKind.Accelerate when state.Throttle > 0.4f:
                case TutorialStepKind.Brake when state.Brake > 0.4f:
                case TutorialStepKind.Steer when Mathf.Abs(state.Steer) > 0.35f:
                case TutorialStepKind.Camera when state.CameraTogglePressed:
                    Advance();
                    break;
            }
        }

        public void Skip()
        {
            _completed = true;
            _active = false;
            _index = StepCount;
            Persist();
        }

        void OnHorn()
        {
            if (Current != null && Current.Kind == TutorialStepKind.Horn)
                Advance();
        }

        void OnRide(RideStateChangedInfo info)
        {
            _lastRideState = info.State;
            TutorialStep step = Current;
            if (step == null)
                return;
            if (step.Kind == TutorialStepKind.AcceptRide && info.State != RideMissionStateId.Offered)
                Advance();
            else if (step.Kind == TutorialStepKind.Board && info.State == RideMissionStateId.Boarding)
                Advance();
        }

        void OnFare(FareBreakdown _)
        {
            if (Current != null && Current.Kind == TutorialStepKind.Dropoff)
                Advance();
        }

        void OnFuel(float litres)
        {
            if (_fuelSeen < 0f)
            {
                _fuelSeen = litres;
                return;
            }

            if (litres > _fuelSeen + 0.2f && Current != null && Current.Kind == TutorialStepKind.Refuel)
                Advance();
            _fuelSeen = litres;
        }

        void OnScene(Scene scene, LoadSceneMode _)
        {
            if (Current != null && Current.Kind == TutorialStepKind.Garage &&
                scene.name.IndexOf("Garage", System.StringComparison.OrdinalIgnoreCase) >= 0)
                Advance();
            _active = !_completed && HostScene();
        }

        bool HostScene()
        {
            string name = SceneManager.GetActiveScene().name;
            if (_hostScenes == null)
                return false;
            for (int i = 0; i < _hostScenes.Length; i++)
            {
                if (_hostScenes[i] == name)
                    return true;
            }

            return false;
        }

        void Advance()
        {
            _index++;
            if (_index >= StepCount)
            {
                _completed = true;
                _active = false;
            }

            Persist();
        }

        void LoadProgress()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data == null)
                return;
            _completed = save.Data.TutorialCompleted;
            _index = Mathf.Max(0, save.Data.TutorialStepIndex);
        }

        void Persist()
        {
            if (!GameServices.TryGetSave(out ISaveService save) || save.Data == null)
                return;
            save.Data.TutorialCompleted = _completed;
            save.Data.TutorialStepIndex = _index;
            save.Save();
        }
    }
}
