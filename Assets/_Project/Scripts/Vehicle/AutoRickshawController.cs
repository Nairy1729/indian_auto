using AutoSim.Core.Events;
using AutoSim.Core.Input;
using Unity.Profiling;
using UnityEngine;

namespace AutoSim.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(VehicleTelemetry))]
    public sealed class AutoRickshawController : MonoBehaviour
    {
        [SerializeField] VehicleSpec _spec;
        [SerializeField] VehicleInputBuffer _inputBuffer;
        [SerializeField] WheelCollider _frontWheel;
        [SerializeField] WheelCollider _rearLeftWheel;
        [SerializeField] WheelCollider _rearRightWheel;
        [SerializeField] VoidEventChannel _hornChannel;
        [SerializeField] HornPulseEventChannel _hornPulseChannel;
        [SerializeField] VoidEventChannel _tipOverChannel;
        [Tooltip("At 100 damage, motor/brake torque is scaled by (1 - this).")]
        [SerializeField] [Range(0f, 0.8f)] float _maxDamageHandlingPenalty = 0.4f;

        Rigidbody _body;
        VehicleTelemetry _telemetry;
        VehicleDamage _damage;
        RuntimeVehicleStats _runtime;
        float _steerAngle;
        VehicleGear _gear = VehicleGear.Neutral;
        float _tipOverTimer;
        bool _tipOverRaised;
        float _lastBrake;
        float _lastThrottle;

        public VehicleSpec Spec => _spec;
        public RuntimeVehicleStats RuntimeStats => _runtime;
        public VehicleTelemetry Telemetry => _telemetry;
        public float SteerAngleDegrees => _steerAngle;
        public WheelCollider FrontWheel => _frontWheel;
        public WheelCollider RearLeftWheel => _rearLeftWheel;
        public WheelCollider RearRightWheel => _rearRightWheel;

        public void Configure(
            VehicleSpec spec,
            VehicleInputBuffer inputBuffer,
            WheelCollider front,
            WheelCollider rearLeft,
            WheelCollider rearRight,
            VoidEventChannel hornChannel,
            VoidEventChannel tipOverChannel)
        {
            _spec = spec;
            _inputBuffer = inputBuffer;
            _frontWheel = front;
            _rearLeftWheel = rearLeft;
            _rearRightWheel = rearRight;
            _hornChannel = hornChannel;
            _tipOverChannel = tipOverChannel;
            RebuildRuntimeFromSpec();
            ApplyRuntimeToBodyAndWheels();
        }

        /// <summary>
        /// Replaces runtime overlay (upgrade stack). Does not mutate the VehicleSpec asset.
        /// </summary>
        public void SetRuntimeStats(RuntimeVehicleStats stats)
        {
            _runtime = stats ?? (_spec != null ? RuntimeVehicleStats.FromSpec(_spec) : new RuntimeVehicleStats());
            ApplyRuntimeToBodyAndWheels();
        }

        public void RebuildRuntimeFromSpec()
        {
            if (_spec != null)
                _runtime = RuntimeVehicleStats.FromSpec(_spec);
        }

        void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _telemetry = GetComponent<VehicleTelemetry>();
            _damage = GetComponent<VehicleDamage>();
            if (_runtime == null)
                RebuildRuntimeFromSpec();
            ApplyRuntimeToBodyAndWheels();
        }

        static readonly ProfilerMarker FixedMarker = new ProfilerMarker("AutoSim.Vehicle.FixedUpdate");

        void FixedUpdate()
        {
            using (FixedMarker.Auto())
            FixedUpdateBody();
        }

        void FixedUpdateBody()
        {
            if (_runtime == null || _inputBuffer == null)
                return;

            VehicleInputState input = _inputBuffer.Current;
            _lastThrottle = Mathf.Clamp01(input.Throttle);
            _lastBrake = Mathf.Clamp01(input.Brake);
            ApplySteer(input.Steer);
            ApplyDriveAndBrakes(input);
            ApplyRearAntiRoll();
            UpdateTipOver();
            UpdateTelemetry();

            if (input.HornPressed)
            {
                _hornChannel?.Raise();
                _hornPulseChannel?.Raise(transform.position);
                var spam = GetComponent<HornSpamCounter>();
                if (spam != null)
                    spam.Register();
            }

            if (input.RecoverPressed)
                Recover();

            _inputBuffer.ClearVehiclePulses();
        }

        public void Recover()
        {
            if (_body == null || _runtime == null)
                return;

            Transform t = transform;
            Vector3 pos = t.position + Vector3.up * _runtime.RecoverLiftMetres;
            Quaternion upright = Quaternion.Euler(0f, t.eulerAngles.y, 0f);
            t.SetPositionAndRotation(pos, upright);
            _body.linearVelocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;
            _tipOverTimer = 0f;
            _tipOverRaised = false;
        }

        void ApplyRuntimeToBodyAndWheels()
        {
            if (_runtime == null)
                return;

            if (_body == null)
                _body = GetComponent<Rigidbody>();

            _body.mass = _runtime.MassKg;
            _body.centerOfMass = _runtime.CenterOfMassOffset;
            _body.linearDamping = _runtime.Drag;
            _body.angularDamping = _runtime.AngularDrag;
            _body.interpolation = RigidbodyInterpolation.Interpolate;

            ConfigureWheel(_frontWheel, false);
            ConfigureWheel(_rearLeftWheel, true);
            ConfigureWheel(_rearRightWheel, true);
        }

        void ConfigureWheel(WheelCollider wheel, bool driven)
        {
            if (wheel == null || _runtime == null)
                return;

            wheel.radius = _runtime.WheelRadius;
            wheel.suspensionDistance = _runtime.SuspensionDistance;

            JointSpring spring = wheel.suspensionSpring;
            spring.spring = _runtime.SuspensionSpring;
            spring.damper = _runtime.SuspensionDamper;
            spring.targetPosition = _runtime.SuspensionTargetPosition;
            wheel.suspensionSpring = spring;

            wheel.forceAppPointDistance = 0.1f;
            wheel.wheelDampingRate = 0.25f;
            wheel.mass = driven ? 25f : 20f;

            WheelFrictionCurve forward = wheel.forwardFriction;
            forward.extremumSlip = 0.4f;
            forward.extremumValue = 1f;
            forward.asymptoteSlip = 0.8f;
            forward.asymptoteValue = 0.5f;
            float grip = _runtime.GripScale <= 0f ? 1f : _runtime.GripScale;
            forward.stiffness = 1.2f * grip;
            wheel.forwardFriction = forward;

            WheelFrictionCurve side = wheel.sidewaysFriction;
            side.extremumSlip = 0.3f;
            side.extremumValue = 1f;
            side.asymptoteSlip = 0.5f;
            side.asymptoteValue = 0.75f;
            side.stiffness = 1.1f * grip;
            wheel.sidewaysFriction = side;
        }

        public void SetGripScale(float scale)
        {
            if (_runtime == null)
                return;
            _runtime.GripScale = Mathf.Clamp(scale, 0.2f, 1.2f);
            ConfigureWheel(_frontWheel, false);
            ConfigureWheel(_rearLeftWheel, true);
            ConfigureWheel(_rearRightWheel, true);
        }

        float HandlingScale()
        {
            float damage = _damage != null ? _damage.Damage : (_telemetry != null ? _telemetry.Damage : 0f);
            float damageScale = 1f - (Mathf.Clamp01(damage / 100f) * _maxDamageHandlingPenalty);
            float fuelScale = _telemetry != null ? _telemetry.DrivePowerMultiplier : 1f;
            return Mathf.Clamp01(damageScale) * Mathf.Clamp01(fuelScale);
        }

        void ApplySteer(float steerInput)
        {
            float target = Mathf.Clamp(steerInput, -1f, 1f) * _runtime.MaxSteerAngle;
            bool returningTowardCenter = Mathf.Abs(target) < Mathf.Abs(_steerAngle) - 0.01f;
            float seconds = returningTowardCenter ? _runtime.SteerTimeToCenter : _runtime.SteerTimeToLock;
            float maxDelta = _runtime.MaxSteerAngle / Mathf.Max(0.01f, seconds) * Time.fixedDeltaTime;
            _steerAngle = Mathf.MoveTowards(_steerAngle, target, maxDelta);
            if (_frontWheel != null)
                _frontWheel.steerAngle = _steerAngle;
        }

        void ApplyDriveAndBrakes(in VehicleInputState input)
        {
            float throttle = Mathf.Clamp01(input.Throttle);
            float brake = Mathf.Clamp01(input.Brake);
            float handbrake = Mathf.Clamp01(input.Handbrake);
            float scale = HandlingScale();

            float forwardSpeed = Vector3.Dot(_body.linearVelocity, transform.forward);
            float speedMs = _body.linearVelocity.magnitude;
            float topMs = _runtime.TopSpeedKmh / 3.6f;
            float reverseTopMs = _runtime.ReverseTopSpeedKmh / 3.6f;
            float normSpeed = topMs > 0.01f ? Mathf.Clamp01(speedMs / topMs) : 0f;
            float torqueMul = _runtime.TorqueCurve != null ? Mathf.Clamp01(_runtime.TorqueCurve.Evaluate(normSpeed)) : 1f;

            bool wantReverse = brake > 0.1f && throttle < 0.1f &&
                               Mathf.Abs(forwardSpeed) < _runtime.ReverseEngageSpeedMs;

            float motor = 0f;
            float frontBrake = 0f;
            float rearBrake = 0f;

            if (wantReverse)
            {
                _gear = VehicleGear.Reverse;
                float reverseNorm = reverseTopMs > 0.01f ? Mathf.Clamp01(Mathf.Abs(Mathf.Min(forwardSpeed, 0f)) / reverseTopMs) : 0f;
                float reverseMul = _runtime.TorqueCurve != null ? Mathf.Clamp01(_runtime.TorqueCurve.Evaluate(reverseNorm)) : 1f;
                if (Mathf.Abs(forwardSpeed) < reverseTopMs)
                    motor = -_runtime.MaxMotorTorqueNm * brake * reverseMul * scale;
                else
                    motor = 0f;
            }
            else if (throttle > 0.01f)
            {
                _gear = VehicleGear.Forward;
                if (forwardSpeed < topMs)
                    motor = _runtime.MaxMotorTorqueNm * throttle * torqueMul * scale;
                else
                    motor = 0f;

                frontBrake = brake * _runtime.FrontBrakeTorqueNm * scale;
                rearBrake = brake * _runtime.RearBrakeTorqueNm * scale;
            }
            else
            {
                if (Mathf.Abs(forwardSpeed) < 0.35f)
                    _gear = VehicleGear.Neutral;
                else
                    _gear = forwardSpeed >= 0f ? VehicleGear.Forward : VehicleGear.Reverse;

                if (brake < 0.05f && handbrake < 0.05f && forwardSpeed >= -0.1f && forwardSpeed < 1.5f)
                    motor = _runtime.IdleCreepTorqueNm * scale;
                else
                    motor = 0f;

                frontBrake = brake * _runtime.FrontBrakeTorqueNm * scale;
                rearBrake = brake * _runtime.RearBrakeTorqueNm * scale;
            }

            rearBrake = Mathf.Max(rearBrake, handbrake * _runtime.HandbrakeTorqueNm);

            // Never apply drive torque in mid-air (wheels spinning with no grip).
            if (!AnyWheelGrounded())
                motor = 0f;

            if (_frontWheel != null)
            {
                _frontWheel.motorTorque = 0f;
                _frontWheel.brakeTorque = frontBrake;
            }

            if (_rearLeftWheel != null)
            {
                _rearLeftWheel.motorTorque = motor;
                _rearLeftWheel.brakeTorque = rearBrake;
            }

            if (_rearRightWheel != null)
            {
                _rearRightWheel.motorTorque = motor;
                _rearRightWheel.brakeTorque = rearBrake;
            }
        }

        public bool AnyWheelGrounded()
        {
            return IsGrounded(_frontWheel) || IsGrounded(_rearLeftWheel) || IsGrounded(_rearRightWheel);
        }

        static bool IsGrounded(WheelCollider wheel) =>
            wheel != null && wheel.GetGroundHit(out _);

        void ApplyRearAntiRoll()
        {
            if (_rearLeftWheel == null || _rearRightWheel == null || _runtime == null)
                return;

            ApplyAntiRollPair(_rearLeftWheel, _rearRightWheel, _runtime.RearAntiRollStiffness);
        }

        void ApplyAntiRollPair(WheelCollider left, WheelCollider right, float stiffness)
        {
            float travelL = 1f;
            float travelR = 1f;

            bool groundedL = left.GetGroundHit(out WheelHit hitL);
            bool groundedR = right.GetGroundHit(out WheelHit hitR);

            if (groundedL)
                travelL = (-left.transform.InverseTransformPoint(hitL.point).y - left.radius) /
                          left.suspensionDistance;
            if (groundedR)
                travelR = (-right.transform.InverseTransformPoint(hitR.point).y - right.radius) /
                          right.suspensionDistance;

            float antiRollForce = (travelL - travelR) * stiffness;

            if (groundedL)
                _body.AddForceAtPosition(left.transform.up * -antiRollForce, left.transform.position);
            if (groundedR)
                _body.AddForceAtPosition(right.transform.up * antiRollForce, right.transform.position);
        }

        void UpdateTipOver()
        {
            float roll = GetRollAngleDegrees();
            if (Mathf.Abs(roll) > _runtime.TipOverRollDegrees)
            {
                _tipOverTimer += Time.fixedDeltaTime;
                if (_tipOverTimer >= _runtime.TipOverHoldSeconds && !_tipOverRaised)
                {
                    _tipOverRaised = true;
                    _tipOverChannel?.Raise();
                }
            }
            else
            {
                _tipOverTimer = 0f;
                _tipOverRaised = false;
            }
        }

        float GetRollAngleDegrees()
        {
            Vector3 right = transform.right;
            float roll = Vector3.SignedAngle(Vector3.ProjectOnPlane(right, Vector3.up).normalized, right, transform.forward);
            if (float.IsNaN(roll))
                roll = transform.eulerAngles.z > 180f ? transform.eulerAngles.z - 360f : transform.eulerAngles.z;
            return roll;
        }

        void OnDisable()
        {
            if (Application.isPlaying)
                SpeedSample.Kmh = 0f;
        }

        void UpdateTelemetry()
        {
            float speedKmh = _body.linearVelocity.magnitude * 3.6f;
            SpeedSample.Kmh = speedKmh;
            float top = Mathf.Max(1f, _runtime.TopSpeedKmh);
            float rpm = Mathf.Lerp(_runtime.IdleEngineRpm, _runtime.MaxEngineRpm, Mathf.Clamp01(speedKmh / top));
            if (_gear == VehicleGear.Neutral && speedKmh < 1f)
                rpm = _runtime.IdleEngineRpm;

            _telemetry.Set(speedKmh, rpm, _gear, GetRollAngleDegrees(), _steerAngle, _lastBrake, _lastThrottle);
        }

#if UNITY_EDITOR
        void OnValidate()
        {
            if (!Application.isPlaying && _spec != null)
            {
                if (_body == null)
                    _body = GetComponent<Rigidbody>();
                RebuildRuntimeFromSpec();
                if (_body != null && _runtime != null)
                    ApplyRuntimeToBodyAndWheels();
            }
        }
#endif
    }
}
