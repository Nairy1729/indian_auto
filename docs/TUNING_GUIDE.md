# AutoSim — Vehicle Tuning Guide

All physics feel numbers live on `VehicleSpec` (`Assets/_Project/Data/Vehicles/SO_Vehicle_PlaceholderAuto.asset`). Change the asset; do not hard-code duplicates in the controller.

Audio / damage / camera offsets are component fields on the prefab (`VehicleAudio`, `VehicleDamage`, `CameraRig`) unless noted.

## VehicleSpec field reference

| Field | What it does |
|---|---|
| **MassKg** | Rigidbody mass. Higher = harder to accelerate/stop, more momentum into tip. |
| **CenterOfMassOffset** | Local COM. Lower Y = more stable; higher Y / more rearward Z = tippier, classic three-wheeler squat. |
| **Drag** | Linear damping. Higher = lazier coast / lower top speed feel. |
| **AngularDrag** | Rotational damping. Higher = less snappy yaw/roll recovery. |
| **WheelRadius** | Must match visual wheels (~0.2). Affects speed-for-RPM relationship. |
| **MaxSteerAngle** | Front lock in degrees (default 38). Higher = tighter U-turn, more tip leverage. Also drives HandlebarVisual. |
| **SteerTimeToLock** | Seconds centre → full lock (~0.25). Lower = snappier turn-in. |
| **SteerTimeToCenter** | Seconds lock → centre (~0.35). Higher = lazier self-return. |
| **MaxMotorTorqueNm** | Peak torque **per rear wheel**, scaled by curve. |
| **TorqueCurve** | X = speed / forward top speed (0..1), Y = torque multiplier. Fat low-end = punchy launch; falling high-end caps pull near Vmax. |
| **TopSpeedKmh** | Forward soft cap (motor cuts when at/over). |
| **ReverseTopSpeedKmh** | Reverse soft cap (default 15). |
| **IdleCreepTorqueNm** | Tiny forward torque when released — auto “idle creep”. |
| **FrontBrakeTorqueNm** / **RearBrakeTorqueNm** | Service brakes. |
| **HandbrakeTorqueNm** | Rear-only lock (default 1200). |
| **SuspensionDistance** | Travel (soft 0.18). More travel = floatier; affects thump sensitivity. |
| **SuspensionSpring** / **SuspensionDamper** | Soft spring (12000) + damper (1500) = body roll / squat. Raise spring for firmer, less tippy. |
| **SuspensionTargetPosition** | Rest compression target (0.5). |
| **RearAntiRollStiffness** | Transfers force between rear wheels. **Lower = tippier.** Default 2800 still allows tip at speed. |
| **TipOverRollDegrees** / **TipOverHoldSeconds** | Tip event threshold (60° for 1.5 s). |
| **RecoverLiftMetres** | Lift on Recover (0.5). |
| **MaxEngineRpm** / **IdleEngineRpm** | Telemetry + VehicleAudio pitch/volume mapping. |
| **ReverseEngageSpeedMs** | Below this forward speed, Brake input becomes reverse. |
| **WetStiffnessMultiplier** | Wheel friction stiffness at full rain (default 0.62). `WetRoadGrip` writes `RuntimeVehicleStats.GripScale` only — the asset is not modified while playing. 1 = no grip loss. Lower = slippier rain. Overcast uses a partial wetness so the scale lands between 1 and this value. |

## VehicleAudio (prefab)

| Field | What it does |
|---|---|
| Engine / Idle clips | Loop sources; idle preferred when nearly stopped. |
| Horn / Brake / Thump clips | One-shots from 3 pooled sources (total sources ≤ 4). |
| **EnginePitchIdle / Max** | Pitch at idle RPM → max RPM. |
| **EngineVolumeIdle / Max** | Volume ramp with RPM. |
| **BrakeSqueakMinSpeedKmh / MinBrake** | When squeak can fire. |
| **SuspensionThumpTravelDelta** | Compression spike size that triggers thump. Higher = fewer thumps. |

Clips live under `Assets/_Project/Audio/Engine` and `Audio/Horns` — assign on the prefab after import.

## VehicleDamage (prefab)

| Field | What it does |
|---|---|
| **MinImpulse** | Ignore softer collisions (default 2500). |
| **DamagePerSecondCap** | Max damage points added per real second (default 35). |
| **ImpulseToDamage** | `damage += impulse / ImpulseToDamage`. Lower = crunchier. |

Raises `EVT_Vehicle_Damage` with cumulative 0..100. **M7:** `AutoRickshawController` scales motor/brake by damage (up to `_maxDamageHandlingPenalty`, default 40% at 100 dmg). Garage repair via `MaintenanceSystem` / `GarageZone`. Upgrades mutate `RuntimeVehicleStats` only — never the `VehicleSpec` asset.

## CameraRig

| Field | What it does |
|---|---|
| **BaseFov / MaxFov** | Chase FOV at rest → top speed. |
| **FollowDamping** | Chase follow lag. |
| Mode cycle | Chase → Hood → Orbit (side elevated Follow). |

Hood uses `HoodAnchor`; Orbit uses lateral Follow offset set by Place Auto menu.

## Recipes

### Heavier / planted
- Raise **MassKg** (e.g. 450–500)
- Lower COM Y further (e.g. `-0.32`)
- Raise **RearAntiRollStiffness** (e.g. 5000+)
- Raise **SuspensionSpring** / **Damper**
- Slightly raise **AngularDrag**

### Tippier (more “auto” drama)
- Raise COM Y toward `0` or slightly positive
- Lower **RearAntiRollStiffness** (e.g. 1500–2500)
- Softer **SuspensionSpring**
- Keep **MaxSteerAngle** ≥ 38

### Snappier
- Lower **SteerTimeToLock** (e.g. 0.15)
- Raise low-end **TorqueCurve** / **MaxMotorTorqueNm**
- Lower **AngularDrag** slightly

### Lazier / sluggish taxi
- Raise steer times, **Drag**; lower torque / **TopSpeedKmh**

### Louder / busier audio
- Raise engine volume max; lower thump travel delta and brake squeak thresholds

### Tougher body
- Raise **MinImpulse** and **ImpulseToDamage**; lower **DamagePerSecondCap**

## M8.5 differentiation

Numbers live on ScriptableObjects. Change assets, not the scripts, unless a field is missing.

### PassengerPersonality
| Field | Effect |
|---|---|
| `BoardingSeconds` | How long `BoardingSequence` waits. Market vendor is 4.2 s. |
| `Patience` | Counter success: `patience * 0.55 + (rating / 5) * 0.45`, then minus the counter fraction (0.15 or 0.30). |
| `FlatOfferMultiplier` | Flat rupee offer = fare-table midpoint × this (0.6–1.3). |
| `TipChance` | On ride complete, this probability adds ₹10. |
| `ScenicRouteBonus` | Added as a fraction of the meter estimate (1 = extra 100% of the estimate). |
| `BlocksRearView` | After accept, the rear mirror stops rendering until the ride ends. |

Negotiation window is `MissionManager._negotiationSeconds` (default 8). Three declines in a row call `ReputationSystem.Nudge(-0.15)`.

### Reputation
Ride sample starts at 3.2, plus smoothness × 1.2, minus up to 4 collisions × 0.35, speeding (over 50 km/h) −0.25, horn presses (>8 −0.4, >4 −0.15), negotiated accept +0.2, arrival with wait under 90 s +0.35. Result is a moving average clamped to 1–5. Premium queues use rating ≥ 4.

### Horns
`VehicleSpec.HornVariantA/B/C`. Garage cycles `PlayerSettingsData.HornVariantIndex` (0–2). Traffic honks when blocked longer than 2 s, when a non-bike filters past a gap, and 0.7 s after a signal releases. Player horn within 15 m asks a slow agent to shift laterally.

### Street life
`StreetLifeDirector` hard caps: 2 dogs, 4 hawker carts, 3 standing pedestrians each. Dogs pause in the road and flee a horn inside 12 m. People step aside inside 6 m.

### Radio and mirror
Town FM uses whatever clips are on `SO_Radio_TownFM`. My Music is not tuned in the inspector; see `docs/CONTENT_GUIDE.md`. The mirror is 128×96 and renders at 15 FPS only on Medium/High and only in Chase or Hood. Create a **Pedestrians** layer if Medium should hide people in the mirror.

## Quick validation

Play `DrivingTestTrack`: U-turn, hard tip, reverse, Recover, CAM cycle, bump barriers for damage/audio. See checklists in `PROJECT_STATE.md`.
