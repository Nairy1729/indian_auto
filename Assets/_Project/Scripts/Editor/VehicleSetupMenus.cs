using AutoSim.Core.Events;
using AutoSim.Core.Input;
using AutoSim.Input;
using AutoSim.UI;
using AutoSim.Vehicle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.Cinemachine;
using AutoSimCamera = AutoSim.Camera.CameraRig;

namespace AutoSim.Editor
{
    public static class VehicleSetupMenus
    {
        [MenuItem("Tools/AutoSim/Setup/Ensure Folder Structure")]
        public static void EnsureFolders()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AutoSim] Folder structure ensured under Assets/_Project.");
        }

        [MenuItem("Tools/AutoSim/Setup/Apply M1 Time Settings")]
        public static void ApplyM1TimeSettings()
        {
            Time.fixedDeltaTime = 0.02f;
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TimeManager.asset");
            if (assets != null && assets.Length > 0)
            {
                var timeManager = new SerializedObject(assets[0]);
                SerializedProperty prop = timeManager.FindProperty("Fixed Timestep")
                                         ?? timeManager.FindProperty("m_FixedTimestep");
                if (prop != null)
                {
                    prop.floatValue = 0.02f;
                    timeManager.ApplyModifiedProperties();
                }
            }

            Debug.Log("[AutoSim] Fixed Timestep set to 0.02 (verify in Project Settings → Time).");
        }

        [MenuItem("Tools/AutoSim/Vehicle/Create Placeholder Auto Prefab")]
        public static void CreatePlaceholderAutoPrefab()
        {
            AutoSimEditorPaths.EnsureProjectFolders();

            VehicleSpec spec = AutoSimEditorPaths.LoadOrCreateAsset<VehicleSpec>(AutoSimEditorPaths.VehicleSpecAsset);
            ApplyDefaultSpec(spec);
            EditorUtility.SetDirty(spec);

            VoidEventChannel horn = AutoSimEditorPaths.LoadOrCreateAsset<VoidEventChannel>(AutoSimEditorPaths.HornEventAsset);
            VoidEventChannel tipOver = AutoSimEditorPaths.LoadOrCreateAsset<VoidEventChannel>(AutoSimEditorPaths.TipOverEventAsset);
            DamageEventChannel damage = AutoSimEditorPaths.LoadOrCreateAsset<DamageEventChannel>(AutoSimEditorPaths.DamageEventAsset);

            GameObject root = BuildPlayableAutoHierarchy(
                "PFB_Vehicle_PlaceholderAuto",
                spec,
                horn,
                tipOver,
                damage,
                createPrimitiveVisuals: true);
            GameObject hud = BuildDrivingHudPrefab(null);

            PrefabUtility.SaveAsPrefabAsset(hud, AutoSimEditorPaths.HudPrefab);
            Object.DestroyImmediate(hud);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, AutoSimEditorPaths.AutoPrefab);
            Object.DestroyImmediate(root);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = prefab;
            Debug.Log(
                "[AutoSim] Created placeholder auto prefab + VehicleSpec + horn/tip/damage events + HUD prefab.\n" +
                $"Auto: {AutoSimEditorPaths.AutoPrefab}\nHUD: {AutoSimEditorPaths.HudPrefab}\nSpec: {AutoSimEditorPaths.VehicleSpecAsset}");
        }

        [MenuItem("Tools/AutoSim/Vehicle/Place Auto In Test Track")]
        public static void PlaceAutoInTestTrack()
        {
            AutoSimEditorPaths.EnsureProjectFolders();

            if (AssetDatabase.LoadAssetAtPath<GameObject>(AutoSimEditorPaths.Auto01Prefab) == null &&
                AssetDatabase.LoadAssetAtPath<GameObject>(AutoSimEditorPaths.AutoPrefab) == null)
            {
                VehicleAuto01Builder.BuildAuto01PrefabFromFbx();
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Flat asphalt strip ~120 m x 12 m with a U-turn bulb.
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Track_Ground";
            ground.transform.position = new Vector3(0f, -0.15f, 40f);
            ground.transform.localScale = new Vector3(12f, 0.3f, 120f);
            ground.isStatic = true;

            GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bulb.name = "Track_UTurnBulb";
            bulb.transform.position = new Vector3(0f, -0.15f, 100f);
            bulb.transform.localScale = new Vector3(18f, 0.15f, 18f);
            bulb.isStatic = true;

            // Soft barriers along the strip (grey-box).
            CreateBarrier("Barrier_L", new Vector3(-6.2f, 0.5f, 40f), new Vector3(0.4f, 1f, 120f));
            CreateBarrier("Barrier_R", new Vector3(6.2f, 0.5f, 40f), new Vector3(0.4f, 1f, 120f));

            string prefabPath = AutoSimEditorPaths.ResolvePlayerAutoPrefabPath();
            GameObject autoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            GameObject auto = (GameObject)PrefabUtility.InstantiatePrefab(autoPrefab);
            auto.name = "Player_Auto";
            auto.transform.position = new Vector3(0f, 0.6f, 0f);
            auto.transform.rotation = Quaternion.identity;

            var inputBuffer = auto.GetComponent<VehicleInputBuffer>();
            var telemetry = auto.GetComponent<VehicleTelemetry>();
            var touch = auto.GetComponent<TouchVehicleInput>();
            if (touch == null)
                touch = auto.AddComponent<TouchVehicleInput>();
            var router = auto.GetComponent<InputRouter>();
            if (router == null)
                router = auto.AddComponent<InputRouter>();
            router.Configure(touch, inputBuffer);

            Transform lookAt = EnsureChild(auto.transform, VehicleHierarchyNames.LookAt, new Vector3(0f, 1.2f, 0.4f));
            Transform followTarget = EnsureChild(auto.transform, VehicleHierarchyNames.Follow, new Vector3(0f, 1.0f, 0f));
            Transform hoodAnchor = EnsureChild(auto.transform, VehicleHierarchyNames.HoodAnchor, new Vector3(0f, 1.35f, 0.55f));

            GameObject camRoot = new GameObject("CameraRig");
            var rig = camRoot.AddComponent<AutoSimCamera>();

            CinemachineCamera chase = CreateCmCamera(camRoot.transform, "CM_Chase", new Vector3(0f, 3.2f, -7.5f));
            CinemachineCamera hood = CreateCmCamera(camRoot.transform, "CM_Hood", new Vector3(0f, 0.15f, 0.05f));
            CinemachineCamera orbit = CreateCmCamera(camRoot.transform, "CM_Orbit", new Vector3(5.5f, 3.0f, 0f));

            rig.Configure(chase, hood, orbit, telemetry, inputBuffer, followTarget, lookAt, hoodAnchor);

            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                var camGo = new GameObject("Main Camera");
                mainCam = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
                camGo.AddComponent<AudioListener>();
            }

            if (mainCam.GetComponent<CinemachineBrain>() == null)
                mainCam.gameObject.AddComponent<CinemachineBrain>();

            GameObject hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(AutoSimEditorPaths.HudPrefab);
            GameObject hudInstance = hudPrefab != null
                ? (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab)
                : BuildDrivingHudPrefab(telemetry);

            hudInstance.name = "HUD_Driving";
            WireHud(hudInstance, touch, telemetry);

            VoidEventChannel hornEvt = AssetDatabase.LoadAssetAtPath<VoidEventChannel>(AutoSimEditorPaths.HornEventAsset);
            VoidEventChannel tipEvt = AssetDatabase.LoadAssetAtPath<VoidEventChannel>(AutoSimEditorPaths.TipOverEventAsset);
            DamageEventChannel dmgEvt = AssetDatabase.LoadAssetAtPath<DamageEventChannel>(AutoSimEditorPaths.DamageEventAsset);
            auto.AddComponent<VoidEventLogger>().Configure(hornEvt, "Horn");
            auto.AddComponent<VoidEventLogger>().Configure(tipEvt, "TipOver");
            auto.AddComponent<DamageEventLogger>().Configure(dmgEvt);

            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }

            Light sun = Object.FindFirstObjectByType<Light>();
            if (sun != null)
            {
                sun.shadows = LightShadows.Soft;
                sun.type = LightType.Directional;
            }

            EditorSceneManager.SaveScene(scene, AutoSimEditorPaths.DrivingTestTrackScene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                "[AutoSim] DrivingTestTrack ready (Chase/Hood/Orbit via CAM / C).\n" +
                $"Player prefab: {prefabPath}\nScene: {AutoSimEditorPaths.DrivingTestTrackScene}");
        }

        static Transform EnsureChild(Transform parent, string name, Vector3 localPos)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
                return existing;
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            return go.transform;
        }

        static CinemachineCamera CreateCmCamera(Transform parent, string name, Vector3 followOffset)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var cam = go.AddComponent<CinemachineCamera>();
            var follow = go.AddComponent<CinemachineFollow>();
            follow.FollowOffset = followOffset;
            go.AddComponent<CinemachineRotationComposer>();
            return cam;
        }

        static void CreateBarrier(string name, Vector3 pos, Vector3 scale)
        {
            GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            b.name = name;
            b.transform.position = pos;
            b.transform.localScale = scale;
            b.isStatic = true;
        }

        static void ApplyDefaultSpec(VehicleSpec spec)
        {
            spec.MassKg = 400f;
            spec.CenterOfMassOffset = new Vector3(0f, -0.25f, -0.15f);
            spec.Drag = 0.05f;
            spec.AngularDrag = 0.5f;
            spec.WheelRadius = 0.2f;
            spec.MaxSteerAngle = 38f;
            spec.SteerTimeToLock = 0.25f;
            spec.SteerTimeToCenter = 0.35f;
            spec.MaxMotorTorqueNm = 180f;
            spec.TorqueCurve = new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(0.45f, 0.85f),
                new Keyframe(1f, 0.3f));
            spec.TopSpeedKmh = 55f;
            spec.ReverseTopSpeedKmh = 15f;
            spec.IdleCreepTorqueNm = 12f;
            spec.FrontBrakeTorqueNm = 600f;
            spec.RearBrakeTorqueNm = 400f;
            spec.HandbrakeTorqueNm = 1200f;
            spec.SuspensionDistance = 0.18f;
            spec.SuspensionSpring = 12000f;
            spec.SuspensionDamper = 1500f;
            spec.SuspensionTargetPosition = 0.5f;
            spec.RearAntiRollStiffness = 2800f;
            spec.TipOverRollDegrees = 60f;
            spec.TipOverHoldSeconds = 3f;
            spec.RecoverLiftMetres = 0.5f;
        }

        /// <summary>Shared by placeholder + Auto01 FBX fallback.</summary>
        public static GameObject BuildPlayableAutoHierarchy(
            string rootName,
            VehicleSpec spec,
            VoidEventChannel horn,
            VoidEventChannel tipOver,
            DamageEventChannel damage,
            bool createPrimitiveVisuals)
        {
            var root = new GameObject(rootName);
            Transform frontVis;
            Transform rearLVis;
            Transform rearRVis;
            Transform handlebar = null;

            if (createPrimitiveVisuals)
            {
                var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
                body.name = VehicleHierarchyNames.Body;
                body.transform.SetParent(root.transform, false);
                body.transform.localPosition = new Vector3(0f, 0.85f, 0f);
                body.transform.localScale = new Vector3(1.0f, 1.7f, 2.6f);
                // Keep BoxCollider for damage impulses.

                var canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
                canopy.name = VehicleHierarchyNames.Canopy;
                canopy.transform.SetParent(root.transform, false);
                canopy.transform.localPosition = new Vector3(0f, 1.55f, -0.15f);
                canopy.transform.localScale = new Vector3(0.95f, 0.08f, 1.6f);
                Object.DestroyImmediate(canopy.GetComponent<BoxCollider>());

                var hb = GameObject.CreatePrimitive(PrimitiveType.Cube);
                hb.name = VehicleHierarchyNames.Handlebar;
                hb.transform.SetParent(root.transform, false);
                hb.transform.localPosition = new Vector3(0f, 1.15f, 0.85f);
                hb.transform.localScale = new Vector3(0.55f, 0.06f, 0.06f);
                Object.DestroyImmediate(hb.GetComponent<BoxCollider>());
                handlebar = hb.transform;

                frontVis = CreateWheelVisual(root.transform, VehicleHierarchyNames.WheelF, new Vector3(0f, 0.2f, 1.05f), spec.WheelRadius);
                rearLVis = CreateWheelVisual(root.transform, VehicleHierarchyNames.WheelRL, new Vector3(-0.45f, 0.2f, -0.85f), spec.WheelRadius);
                rearRVis = CreateWheelVisual(root.transform, VehicleHierarchyNames.WheelRR, new Vector3(0.45f, 0.2f, -0.85f), spec.WheelRadius);
            }
            else
            {
                frontVis = rearLVis = rearRVis = null;
            }

            WheelCollider frontCol = CreateWheel(root.transform, "WC_Front", new Vector3(0f, 0.2f, 1.05f), spec.WheelRadius);
            WheelCollider rearLCol = CreateWheel(root.transform, "WC_RearLeft", new Vector3(-0.45f, 0.2f, -0.85f), spec.WheelRadius);
            WheelCollider rearRCol = CreateWheel(root.transform, "WC_RearRight", new Vector3(0.45f, 0.2f, -0.85f), spec.WheelRadius);

            return FinishPlayableAuto(
                root,
                spec,
                horn,
                tipOver,
                damage,
                frontCol,
                rearLCol,
                rearRCol,
                frontVis,
                rearLVis,
                rearRVis,
                handlebar);
        }

        public static GameObject FinishPlayableAuto(
            GameObject root,
            VehicleSpec spec,
            VoidEventChannel horn,
            VoidEventChannel tipOver,
            DamageEventChannel damage,
            WheelCollider frontCol,
            WheelCollider rearLCol,
            WheelCollider rearRCol,
            Transform frontVis,
            Transform rearLVis,
            Transform rearRVis,
            Transform handlebar)
        {
            var rb = root.GetComponent<Rigidbody>();
            if (rb == null)
                rb = root.AddComponent<Rigidbody>();
            rb.mass = spec.MassKg;
            rb.centerOfMass = spec.CenterOfMassOffset;
            rb.linearDamping = spec.Drag;
            rb.angularDamping = spec.AngularDrag;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            if (frontVis != null)
            {
                root.AddComponent<WheelVisualSync>().Configure(frontCol, frontVis);
                root.AddComponent<WheelVisualSync>().Configure(rearLCol, rearLVis);
                root.AddComponent<WheelVisualSync>().Configure(rearRCol, rearRVis);
            }

            var buffer = root.GetComponent<VehicleInputBuffer>() ?? root.AddComponent<VehicleInputBuffer>();
            var telemetry = root.GetComponent<VehicleTelemetry>() ?? root.AddComponent<VehicleTelemetry>();
            var controller = root.GetComponent<AutoRickshawController>() ?? root.AddComponent<AutoRickshawController>();
            controller.Configure(spec, buffer, frontCol, rearLCol, rearRCol, horn, tipOver);

            if (root.GetComponent<TouchVehicleInput>() == null)
                root.AddComponent<TouchVehicleInput>();
            var router = root.GetComponent<InputRouter>() ?? root.AddComponent<InputRouter>();
            router.Configure(root.GetComponent<TouchVehicleInput>(), buffer);
            if (root.GetComponent<VehicleSafetyController>() == null)
                root.AddComponent<VehicleSafetyController>();

            if (handlebar != null)
            {
                var hbVisual = root.GetComponent<HandlebarVisual>() ?? root.AddComponent<HandlebarVisual>();
                hbVisual.Configure(handlebar, telemetry, spec);
            }

            var audio = root.GetComponent<VehicleAudio>() ?? root.AddComponent<VehicleAudio>();
            audio.Configure(telemetry, spec, horn, frontCol, rearLCol, rearRCol);

            var dmg = root.GetComponent<VehicleDamage>() ?? root.AddComponent<VehicleDamage>();
            dmg.Configure(damage, telemetry);

            EnsureChild(root.transform, VehicleHierarchyNames.Follow, new Vector3(0f, 1.0f, 0f));
            EnsureChild(root.transform, VehicleHierarchyNames.LookAt, new Vector3(0f, 1.2f, 0.4f));
            EnsureChild(root.transform, VehicleHierarchyNames.HoodAnchor, new Vector3(0f, 1.35f, 0.55f));

            return root;
        }

        static WheelCollider CreateWheel(Transform parent, string name, Vector3 localPos, float radius)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var col = go.AddComponent<WheelCollider>();
            col.radius = radius;
            col.suspensionDistance = 0.18f;
            return col;
        }

        static Transform CreateWheelVisual(Transform parent, string name, Vector3 localPos, float radius)
        {
            var cyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cyl.name = name;
            cyl.transform.SetParent(parent, false);
            cyl.transform.localPosition = localPos;
            cyl.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            cyl.transform.localScale = new Vector3(radius * 2f, 0.06f, radius * 2f);
            Object.DestroyImmediate(cyl.GetComponent<CapsuleCollider>());
            return cyl.transform;
        }

        static GameObject BuildDrivingHudPrefab(VehicleTelemetry telemetry)
        {
            var canvasGo = new GameObject("PFB_UI_DrivingHud");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            var hud = canvasGo.AddComponent<DrivingHud>();

            Text speedText = CreateLabel(canvasGo.transform, "SpeedGear", new Vector2(0f, -40f), new Vector2(0.5f, 1f), "0 km/h  N");
            hud.Configure(telemetry, speedText);

            // Buttons — positions for landscape phone.
            CreateHoldButton(canvasGo.transform, "Btn_SteerLeft", new Vector2(160f, 160f), new Vector2(0f, 0f), "◀");
            CreateHoldButton(canvasGo.transform, "Btn_SteerRight", new Vector2(320f, 160f), new Vector2(0f, 0f), "▶");
            CreateHoldButton(canvasGo.transform, "Btn_Accel", new Vector2(-160f, 200f), new Vector2(1f, 0f), "A");
            CreateHoldButton(canvasGo.transform, "Btn_Brake", new Vector2(-160f, 80f), new Vector2(1f, 0f), "B");
            CreateHoldButton(canvasGo.transform, "Btn_Handbrake", new Vector2(-320f, 80f), new Vector2(1f, 0f), "HB");
            CreateHoldButton(canvasGo.transform, "Btn_Horn", new Vector2(160f, 320f), new Vector2(0f, 0f), "HORN", pulse: true);
            CreateHoldButton(canvasGo.transform, "Btn_Recover", new Vector2(0f, 80f), new Vector2(0.5f, 0f), "REC", pulse: true);
            CreateHoldButton(canvasGo.transform, "Btn_Camera", new Vector2(-160f, -80f), new Vector2(1f, 1f), "CAM", pulse: true);

            return canvasGo;
        }

        static void WireHud(GameObject hudRoot, TouchVehicleInput touch, VehicleTelemetry telemetry)
        {
            var drivingHud = hudRoot.GetComponent<DrivingHud>();
            var speed = hudRoot.transform.Find("SpeedGear")?.GetComponent<Text>();
            if (drivingHud != null && speed != null)
                drivingHud.Configure(telemetry, speed);

            WireHold(hudRoot, "Btn_SteerLeft", touch, nameof(TouchVehicleInput.SetSteerLeftPressed));
            WireHold(hudRoot, "Btn_SteerRight", touch, nameof(TouchVehicleInput.SetSteerRightPressed));
            WireHold(hudRoot, "Btn_Accel", touch, nameof(TouchVehicleInput.SetThrottlePressed));
            WireHold(hudRoot, "Btn_Brake", touch, nameof(TouchVehicleInput.SetBrakePressed));
            WireHold(hudRoot, "Btn_Handbrake", touch, nameof(TouchVehicleInput.SetHandbrakePressed));
            WirePulse(hudRoot, "Btn_Horn", touch, nameof(TouchVehicleInput.PulseHorn));
            WirePulse(hudRoot, "Btn_Recover", touch, nameof(TouchVehicleInput.PulseRecover));
            WirePulse(hudRoot, "Btn_Camera", touch, nameof(TouchVehicleInput.PulseCameraToggle));
        }

        static void WireHold(GameObject hudRoot, string child, TouchVehicleInput touch, string method)
        {
            Transform t = hudRoot.transform.Find(child);
            if (t == null || touch == null)
                return;

            var hold = t.GetComponent<HoldButton>();
            if (hold == null)
                return;

            var action = (UnityEngine.Events.UnityAction<bool>)System.Delegate.CreateDelegate(
                typeof(UnityEngine.Events.UnityAction<bool>), touch, method);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(GetPressedEvent(hold), action);
        }

        static void WirePulse(GameObject hudRoot, string child, TouchVehicleInput touch, string method)
        {
            Transform t = hudRoot.transform.Find(child);
            if (t == null || touch == null)
                return;

            var hold = t.GetComponent<HoldButton>();
            if (hold == null)
                return;

            var action = (UnityEngine.Events.UnityAction)System.Delegate.CreateDelegate(
                typeof(UnityEngine.Events.UnityAction), touch, method);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(GetPulseEvent(hold), action);
        }

        static UnityEngine.Events.UnityEvent<bool> GetPressedEvent(HoldButton hold)
        {
            var field = typeof(HoldButton).GetField(
                "_onPressedChanged",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (UnityEngine.Events.UnityEvent<bool>)field!.GetValue(hold);
        }

        static UnityEngine.Events.UnityEvent GetPulseEvent(HoldButton hold)
        {
            var field = typeof(HoldButton).GetField(
                "_onClickPulse",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (UnityEngine.Events.UnityEvent)field!.GetValue(hold);
        }

        static Text CreateLabel(Transform parent, string name, Vector2 anchoredPos, Vector2 anchor, string text)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(360f, 64f);
            var label = go.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (label.font == null)
                label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = 36;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.text = text;
            return label;
        }

        static void CreateHoldButton(Transform parent, string name, Vector2 anchoredPos, Vector2 anchor, string label, bool pulse = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(120f, 120f);

            var img = go.AddComponent<Image>();
            img.color = new Color(0.15f, 0.15f, 0.15f, 0.65f);

            var hold = go.AddComponent<HoldButton>();
            var so = new SerializedObject(hold);
            so.FindProperty("_pulseMode").boolValue = pulse;
            so.ApplyModifiedPropertiesWithoutUndo();

            var textGo = new GameObject("Label");
            textGo.transform.SetParent(go.transform, false);
            var trt = textGo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            var text = textGo.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (text.font == null)
                text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 28;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = label;
        }
    }
}
