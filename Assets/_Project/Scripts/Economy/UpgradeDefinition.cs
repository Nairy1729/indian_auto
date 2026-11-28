using UnityEngine;

namespace AutoSim.Economy
{
    [CreateAssetMenu(menuName = "AutoSim/Economy/Upgrade Definition", fileName = "SO_Upgrade_")]
    public sealed class UpgradeDefinition : ScriptableObject
    {
        public string Id = "upgrade_id";
        public string DisplayName = "Upgrade";
        public UpgradeCategory Category = UpgradeCategory.Engine;
        public int Cost = 250;
        [Tooltip("UnlockSystem id required before purchase (empty = only base unlock).")]
        public string RequiredUnlockId = "unlock_base";
        [TextArea] public string Description;

        [Header("Runtime modifiers (applied to RuntimeVehicleStats copy)")]
        public float MaxMotorTorqueMul = 1f;
        public float TopSpeedMul = 1f;
        public float FrontBrakeMul = 1f;
        public float RearBrakeMul = 1f;
        public float SteerMul = 1f;

        [Header("Cosmetic flags (UI / audio later)")]
        public string CosmeticKey;
    }
}
