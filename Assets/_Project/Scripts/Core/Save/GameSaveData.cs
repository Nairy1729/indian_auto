using System;



namespace AutoSim.Core.Save

{

    [Serializable]

    public sealed class GameSaveData

    {

        public const int CurrentSchemaVersion = 5;



        public int SchemaVersion = CurrentSchemaVersion;

        public int SoftCurrency;

        public float FuelLitres = 12f;

        public float VehicleDamage;



        // JsonUtility does not serialize List<T> — use arrays.

        public string[] OwnedUpgradeIds = Array.Empty<string>();

        public string[] UnlockedIds = new[] { "unlock_base" };



        public int DayIndex = 1;

        public EndOfDaySummary DaySummary = new EndOfDaySummary();

        public PlayerSettingsData Settings = new PlayerSettingsData();

        public bool TutorialCompleted;

        public int TutorialStepIndex;

        public long SavedUtcTicks;



        public static GameSaveData CreateDefault(int startingCurrency, float startingFuel, int dailyTarget)

        {

            var data = new GameSaveData

            {

                SchemaVersion = CurrentSchemaVersion,

                SoftCurrency = startingCurrency,

                FuelLitres = startingFuel,

                VehicleDamage = 0f,

                OwnedUpgradeIds = Array.Empty<string>(),

                UnlockedIds = new[] { "unlock_base" },

                DayIndex = 1,

                DaySummary = new EndOfDaySummary(),

                Settings = new PlayerSettingsData(),

                SavedUtcTicks = DateTime.UtcNow.Ticks

            };

            data.DaySummary.ResetForNewDay(DateTime.UtcNow.ToString("yyyy-MM-dd"), dailyTarget, data.DayIndex);

            return data;

        }

    }

}

