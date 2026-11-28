using UnityEngine;

namespace AutoSim.Vehicle
{
    /// <summary>
    /// Mutable runtime copy of VehicleSpec drivetrain/handling numbers.
    /// Upgrades and temporary modifiers must mutate this — never the ScriptableObject asset.
    /// </summary>
    public sealed class RuntimeVehicleStats
    {
        public float MassKg;
        public Vector3 CenterOfMassOffset;
        public float Drag;
        public float AngularDrag;
        public float WheelRadius;
        public float MaxSteerAngle;
        public float SteerTimeToLock;
        public float SteerTimeToCenter;
        public float MaxMotorTorqueNm;
        public AnimationCurve TorqueCurve;
        public float TopSpeedKmh;
        public float ReverseTopSpeedKmh;
        public float IdleCreepTorqueNm;
        public float FrontBrakeTorqueNm;
        public float RearBrakeTorqueNm;
        public float HandbrakeTorqueNm;
        public float SuspensionDistance;
        public float SuspensionSpring;
        public float SuspensionDamper;
        public float SuspensionTargetPosition;
        public float RearAntiRollStiffness;
        public float TipOverRollDegrees;
        public float TipOverHoldSeconds;
        public float RecoverLiftMetres;
        public float MaxEngineRpm;
        public float IdleEngineRpm;
        public float ReverseEngageSpeedMs;
        public float WetStiffnessMultiplier = 0.62f;
        public float GripScale = 1f;

        public static RuntimeVehicleStats FromSpec(VehicleSpec spec)
        {
            var s = new RuntimeVehicleStats();
            s.CopyFrom(spec);
            return s;
        }

        public void CopyFrom(VehicleSpec spec)
        {
            if (spec == null)
                return;

            MassKg = spec.MassKg;
            CenterOfMassOffset = spec.CenterOfMassOffset;
            Drag = spec.Drag;
            AngularDrag = spec.AngularDrag;
            WheelRadius = spec.WheelRadius;
            MaxSteerAngle = spec.MaxSteerAngle;
            SteerTimeToLock = spec.SteerTimeToLock;
            SteerTimeToCenter = spec.SteerTimeToCenter;
            MaxMotorTorqueNm = spec.MaxMotorTorqueNm;
            TorqueCurve = spec.TorqueCurve != null
                ? new AnimationCurve(spec.TorqueCurve.keys)
                : AnimationCurve.Linear(0f, 1f, 1f, 1f);
            TopSpeedKmh = spec.TopSpeedKmh;
            ReverseTopSpeedKmh = spec.ReverseTopSpeedKmh;
            IdleCreepTorqueNm = spec.IdleCreepTorqueNm;
            FrontBrakeTorqueNm = spec.FrontBrakeTorqueNm;
            RearBrakeTorqueNm = spec.RearBrakeTorqueNm;
            HandbrakeTorqueNm = spec.HandbrakeTorqueNm;
            SuspensionDistance = spec.SuspensionDistance;
            SuspensionSpring = spec.SuspensionSpring;
            SuspensionDamper = spec.SuspensionDamper;
            SuspensionTargetPosition = spec.SuspensionTargetPosition;
            RearAntiRollStiffness = spec.RearAntiRollStiffness;
            TipOverRollDegrees = spec.TipOverRollDegrees;
            TipOverHoldSeconds = spec.TipOverHoldSeconds;
            RecoverLiftMetres = spec.RecoverLiftMetres;
            MaxEngineRpm = spec.MaxEngineRpm;
            IdleEngineRpm = spec.IdleEngineRpm;
            ReverseEngageSpeedMs = spec.ReverseEngageSpeedMs;
            WetStiffnessMultiplier = spec.WetStiffnessMultiplier;
            GripScale = 1f;
        }

        public void ApplyMultipliers(
            float motorMul,
            float topSpeedMul,
            float frontBrakeMul,
            float rearBrakeMul,
            float steerMul = 1f)
        {
            MaxMotorTorqueNm *= motorMul;
            TopSpeedKmh *= topSpeedMul;
            FrontBrakeTorqueNm *= frontBrakeMul;
            RearBrakeTorqueNm *= rearBrakeMul;
            MaxSteerAngle *= steerMul;
        }
    }
}
