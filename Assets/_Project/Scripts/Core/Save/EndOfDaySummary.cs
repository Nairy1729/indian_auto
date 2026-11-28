using System;



namespace AutoSim.Core.Save

{

    /// <summary>Serializable end-of-day rollup for HUD / save / summary panel.</summary>

    [Serializable]

    public sealed class EndOfDaySummary

    {

        public string DayId;

        public int DayIndex = 1;

        public int RidesCompleted;

        public int FaresEarned;

        public float FuelSpentLitres;

        public float FuelCostPaid;

        public float DamageAccumulated;

        public int RepairCostPaid;

        public int UpgradeSpend;

        public int DailyTargetRupees;

        public int DailyTargetProgressRupees;

        public bool DailyTargetMet;

        public int BestFare;

        public int NetEarnings;



        public void ResetForNewDay(string dayId, int dailyTargetRupees, int dayIndex = 1)

        {

            DayId = dayId;

            DayIndex = dayIndex;

            RidesCompleted = 0;

            FaresEarned = 0;

            FuelSpentLitres = 0f;

            FuelCostPaid = 0f;

            DamageAccumulated = 0f;

            RepairCostPaid = 0;

            UpgradeSpend = 0;

            DailyTargetRupees = dailyTargetRupees;

            DailyTargetProgressRupees = 0;

            DailyTargetMet = false;

            BestFare = 0;

            NetEarnings = 0;

        }



        public void RecordRide(int fare, float fuelSpent, float damageAtEnd)

        {

            RidesCompleted++;

            FaresEarned += fare;

            FuelSpentLitres += fuelSpent;

            DamageAccumulated = Math.Max(DamageAccumulated, damageAtEnd);

            DailyTargetProgressRupees += fare;

            DailyTargetMet = DailyTargetProgressRupees >= DailyTargetRupees;

            if (fare > BestFare)

                BestFare = fare;

            RecalcNet();

        }



        public void RecalcNet()

        {

            NetEarnings = FaresEarned - RepairCostPaid - UpgradeSpend - (int)Math.Round(FuelCostPaid);

        }

    }

}

