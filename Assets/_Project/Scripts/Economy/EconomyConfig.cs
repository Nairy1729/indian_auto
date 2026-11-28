using UnityEngine;

namespace AutoSim.Economy
{
    [CreateAssetMenu(menuName = "AutoSim/Economy/Economy Config", fileName = "SO_Economy_Config")]
    public sealed class EconomyConfig : ScriptableObject
    {
        [Header("Wallet")]
        public int StartingSoftCurrency = 500;

        [Header("Fuel")]
        public float TankCapacityLitres = 12f;
        public float StartingFuelLitres = 12f;
        [Tooltip("Litres per km at full throttle (scaled by throttle * speed).")]
        public float LitresPerKmAtFullThrottle = 0.08f;
        public float MinSpeedKmhForConsumption = 1f;
        public float RefuelPricePerLitre = 95f;

        [Header("Maintenance")]
        [Tooltip("Rupees charged per damage point repaired at garage.")]
        public int RepairCostPerDamagePoint = 8;

        [Header("Daily")]
        public int DailyTargetRupees = 800;
    }
}
