using AutoSim.Core.Events;
using AutoSim.Core.Save;
using AutoSim.Core.Services;
using AutoSim.Economy;
using AutoSim.Missions;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    /// <summary>Shown when DailyTarget period ends — rides, earnings, fuel, repairs, net, target, best fare.</summary>
    public sealed class EndOfDaySummaryPanel : MonoBehaviour
    {
        [SerializeField] GameObject _root;
        [SerializeField] Text _bodyText;
        [SerializeField] DayEndedEventChannel _dayEnded;
        [SerializeField] EconomyDirector _director;
        [SerializeField] DailyTargetTracker _dailyTracker;

        void Awake()
        {
            if (_root != null)
                _root.SetActive(false);
        }

        void OnEnable()
        {
            if (_dayEnded != null)
                _dayEnded.Raised += Show;
        }

        void OnDisable()
        {
            if (_dayEnded != null)
                _dayEnded.Raised -= Show;
        }

        public void Configure(
            DayEndedEventChannel dayEnded,
            Text bodyText,
            EconomyDirector director = null,
            DailyTargetTracker dailyTracker = null)
        {
            _dayEnded = dayEnded;
            _bodyText = bodyText;
            _director = director;
            _dailyTracker = dailyTracker;
        }

        public void ShowSaved()
        {
            EndOfDaySummary summary = null;
            if (GameServices.TryGetSave(out ISaveService save))
                summary = save.Data.DaySummary;
            Show(summary);
        }

        public void Show(EndOfDaySummary summary)
        {
            if (summary == null && GameServices.TryGetSave(out ISaveService save))
                summary = save.Data.DaySummary;

            if (_bodyText != null && summary != null)
            {
                summary.RecalcNet();
                _bodyText.text =
                    $"Day {summary.DayIndex} ({summary.DayId})\n" +
                    $"Rides: {summary.RidesCompleted}\n" +
                    $"Earnings: ₹{summary.FaresEarned}\n" +
                    $"Fuel spent: {summary.FuelSpentLitres:0.00} L (₹{summary.FuelCostPaid:0})\n" +
                    $"Repairs: ₹{summary.RepairCostPaid}\n" +
                    $"Upgrades: ₹{summary.UpgradeSpend}\n" +
                    $"Net: ₹{summary.NetEarnings}\n" +
                    $"Target: ₹{summary.DailyTargetProgressRupees}/₹{summary.DailyTargetRupees} " +
                    $"({(summary.DailyTargetMet ? "MET" : "missed")})\n" +
                    $"Best fare: ₹{summary.BestFare}";
            }

            if (_root != null)
                _root.SetActive(true);
            else
                gameObject.SetActive(true);

            GameServices.Pause?.Pause();
            GameServices.Save?.Save();
        }

        public void OnClickContinue()
        {
            _director?.BeginNextDay();
            _dailyTracker?.ResetDay();
            GameServices.Pause?.Resume();
            if (_root != null)
                _root.SetActive(false);
        }

        public void OnClickQuitToMenu()
        {
            GameServices.Pause?.Resume();
            GameServices.Save?.Save();
            if (GameServices.TryGetSceneFlow(out ISceneFlowService flow))
                flow.GoToMainMenu();
        }
    }
}
