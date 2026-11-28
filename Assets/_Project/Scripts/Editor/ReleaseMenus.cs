using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using AutoSim.Core.Events;
using AutoSim.Core.Services;
using AutoSim.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AutoSim.Editor
{
    /// <summary>
    /// M11 store scaffolding. Does not reference AutoSim.Monetisation at compile time.
    /// Bootstrap and settings are added through MonoScript so only UI's asmdef references that assembly.
    /// </summary>
    public static class ReleaseMenus
    {
        const string MenuRoot = "Tools/AutoSim/Release/";
        const string SettingsPath = "Assets/_Project/Settings/SO_MonetisationSettings.asset";
        const string BootstrapScript = "Assets/_Project/Scripts/Core/Monetisation/MonetisationBootstrap.cs";
        const string SettingsScript = "Assets/_Project/Scripts/Core/Monetisation/MonetisationSettings.cs";
        const string IconFolder = "Assets/_Project/Store/Icons";

        [MenuItem(MenuRoot + "Create Monetisation Settings", priority = 10)]
        public static void CreateMonetisationSettings()
        {
            Directory.CreateDirectory("Assets/_Project/Settings");
            if (AssetDatabase.LoadAssetAtPath<ScriptableObject>(SettingsPath) != null)
            {
                Debug.Log($"[AutoSim] Monetisation settings already exist: {SettingsPath}");
                return;
            }

            Type settingsType = ScriptType(SettingsScript);
            if (settingsType == null)
                return;

            var asset = ScriptableObject.CreateInstance(settingsType);
            AssetDatabase.CreateAsset(asset, SettingsPath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[AutoSim] Created {SettingsPath} (UNVERIFIED).");
        }

        [MenuItem(MenuRoot + "Add Monetisation Bootstrap To Boot Scene", priority = 11)]
        public static void AddBootstrapToBoot()
        {
            CreateMonetisationSettings();
            Type bootstrapType = ScriptType(BootstrapScript);
            if (bootstrapType == null)
                return;

            GameBootstrap boot = UnityEngine.Object.FindFirstObjectByType<GameBootstrap>();
            if (boot == null)
            {
                Debug.LogWarning("[AutoSim] Open the Boot scene, then run Add Monetisation Bootstrap To Boot Scene.");
                return;
            }

            if (boot.GetComponent(bootstrapType) == null)
                Undo.AddComponent(boot.gameObject, bootstrapType);

            var settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(SettingsPath);
            var ride = AssetDatabase.LoadAssetAtPath<RideStateChangedEventChannel>(AutoSimEditorPaths.RideStateChangedEventAsset);
            var fare = AssetDatabase.LoadAssetAtPath<FarePaidEventChannel>(AutoSimEditorPaths.FarePaidEventAsset);
            var so = new SerializedObject(boot.GetComponent(bootstrapType));
            SerializedProperty settingsProp = so.FindProperty("_settings");
            SerializedProperty rideProp = so.FindProperty("_rideState");
            SerializedProperty fareProp = so.FindProperty("_farePaid");
            if (settingsProp == null || rideProp == null || fareProp == null)
            {
                Debug.LogError("[AutoSim] MonetisationBootstrap fields missing. Compile the scripts, then run the menu again.");
                return;
            }

            settingsProp.objectReferenceValue = settings;
            rideProp.objectReferenceValue = ride;
            fareProp.objectReferenceValue = fare;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(boot.gameObject.scene);
            Debug.Log("[AutoSim] MonetisationBootstrap is on the boot object (UNVERIFIED). Save the scene.");
        }

        [MenuItem(MenuRoot + "Add Consent And Offer Buttons To Open Scene", priority = 12)]
        public static void AddConsentAndOffers()
        {
            if (UnityEngine.Object.FindFirstObjectByType<ConsentScreen>() == null)
            {
                var go = new GameObject("ConsentScreen");
                Undo.RegisterCreatedObjectUndo(go, "Consent screen");
                Undo.AddComponent<ConsentScreen>(go);
            }

            AddOffer("Offer_DoubleFare", "DoubleFare");
            AddOffer("Offer_FreeFuel", "FreeFuel");
            AddOffer("Offer_SkipRepairWait", "SkipRepairWait");

            if (UnityEngine.Object.FindFirstObjectByType<RemoveAdsButton>() == null)
            {
                var go = new GameObject("RemoveAds");
                Undo.RegisterCreatedObjectUndo(go, "Remove ads");
                Undo.AddComponent<RemoveAdsButton>(go);
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("[AutoSim] Consent screen and offer objects added (UNVERIFIED). Wire buttons to OnClick in the Inspector if you build your own UI.");
        }

        [MenuItem(MenuRoot + "Capture Store Screenshots", priority = 20)]
        public static void CaptureStoreScreenshots()
        {
            List<Transform> anchors = CollectAnchors();
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../docs/store/screenshots"));
            Directory.CreateDirectory(folder);

            var rt = new RenderTexture(1920, 1080, 24);
            var camGo = new GameObject("StoreShotCamera") { hideFlags = HideFlags.HideAndDontSave };
            var cam = camGo.AddComponent<Camera>();
            cam.enabled = false;
            cam.fieldOfView = 50f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 300f;
            cam.targetTexture = rt;

            try
            {
                for (int i = 0; i < anchors.Count; i++)
                {
                    Transform anchor = anchors[i];
                    Camera source = anchor.GetComponent<Camera>();
                    if (source != null)
                    {
                        cam.CopyFrom(source);
                        cam.targetTexture = rt;
                        cam.enabled = false;
                    }

                    cam.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
                    cam.Render();
                    var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
                    tex.Apply();
                    RenderTexture.active = null;
                    string path = Path.Combine(folder, $"shot_{i + 1:00}.png");
                    File.WriteAllBytes(path, tex.EncodeToPNG());
                    UnityEngine.Object.DestroyImmediate(tex);
                    Debug.Log($"[AutoSim] Screenshot {path}");
                }
            }
            finally
            {
                cam.targetTexture = null;
                UnityEngine.Object.DestroyImmediate(camGo);
                UnityEngine.Object.DestroyImmediate(rt);
            }

            Debug.Log($"[AutoSim] {anchors.Count} screenshots at 1920x1080 in {folder} (UNVERIFIED).");
        }

        [MenuItem(MenuRoot + "Generate Adaptive Icon Placeholders", priority = 21)]
        public static void GenerateAdaptiveIcons()
        {
            Directory.CreateDirectory(IconFolder);
            Texture2D background = Solid(1024, new Color(0.12f, 0.27f, 0.2f, 1f));
            Texture2D foreground = RickshawForeground(1024);
            Texture2D bgAsset = SaveIcon(background, IconFolder + "/IconBackground.png", false);
            Texture2D fgAsset = SaveIcon(foreground, IconFolder + "/IconForeground.png", true);
            AssignAdaptive(bgAsset, fgAsset);
            Debug.Log("[AutoSim] Adaptive icon placeholders written. Legacy icons were not generated (UNVERIFIED).");
        }

        [MenuItem(MenuRoot + "Audit M11", priority = 50)]
        public static void AuditM11()
        {
            var sb = new StringBuilder();
            int fail = 0;
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../"));
            string scripts = Path.Combine(root, "Assets/_Project/Scripts");
            string[] asmdefs = Directory.GetFiles(scripts, "*.asmdef", SearchOption.AllDirectories);

            bool uiReferences = false;
            foreach (string file in asmdefs)
            {
                string name = Path.GetFileName(file);
                string text = File.ReadAllText(file);
                bool mentions = text.Contains("\"AutoSim.Monetisation\"");
                if (name == "AutoSim.Monetisation.asmdef")
                {
                    bool onlyCore = text.Contains("\"AutoSim.Core\"") && !text.Contains("\"AutoSim.UI\"");
                    Line(sb, ref fail, onlyCore, "Monetisation asmdef references Core only");
                    continue;
                }

                if (name == "AutoSim.UI.asmdef")
                {
                    uiReferences = mentions;
                    Line(sb, ref fail, mentions, "UI asmdef references AutoSim.Monetisation");
                    continue;
                }

                Line(sb, ref fail, !mentions, $"{name} does not reference AutoSim.Monetisation");
            }

            Line(sb, ref fail, uiReferences, "UI is the runtime compile reference");

            string coreAsm = File.ReadAllText(Path.Combine(scripts, "Core/AutoSim.Core.asmdef"));
            Line(sb, ref fail, !coreAsm.Contains("AutoSim.Monetisation"), "Core asmdef has no Monetisation reference (avoids a cycle)");

            string bootstrap = File.ReadAllText(Path.Combine(scripts, "Core/Monetisation/MonetisationBootstrap.cs"));
            Line(sb, ref fail, bootstrap.Contains("class MonetisationBootstrap"), "Boot registrar is MonetisationBootstrap");
            Line(sb, ref fail, bootstrap.Contains("AdMobAdProvider") && bootstrap.Contains("NullAdProvider"), "Providers selected behind defines");

            string gate = File.ReadAllText(Path.Combine(scripts, "Core/Monetisation/AdGate.cs"));
            Line(sb, ref fail, gate.Contains("MaxSpeedKmh = 1f") && gate.Contains("RideActive"), "Ride and speed gate present");

            string admob = File.ReadAllText(Path.Combine(scripts, "Core/Monetisation/AdMobAdProvider.cs")).TrimStart();
            string iap = File.ReadAllText(Path.Combine(scripts, "Core/Monetisation/UnityIAPProvider.cs")).TrimStart();
            Line(sb, ref fail, admob.StartsWith("#if AUTOSIM_ADMOB"), "AdMob file compiled out without AUTOSIM_ADMOB");
            Line(sb, ref fail, iap.StartsWith("#if AUTOSIM_IAP"), "Unity IAP file compiled out without AUTOSIM_IAP");

            string projectSettings = Path.Combine(root, "ProjectSettings/ProjectSettings.asset");
            if (File.Exists(projectSettings))
            {
                string defines = File.ReadAllText(projectSettings);
                Line(sb, ref fail, !defines.Contains("AUTOSIM_ADMOB"), "AUTOSIM_ADMOB is not in Player defines");
                Line(sb, ref fail, !defines.Contains("AUTOSIM_IAP"), "AUTOSIM_IAP is not in Player defines");
            }

            string uiDir = Path.Combine(scripts, "UI");
            foreach (string uiFile in Directory.GetFiles(uiDir, "*.cs"))
            {
                string text = File.ReadAllText(uiFile);
                bool providerCall = text.Contains("IAdProvider") || text.Contains(".ShowRewarded(");
                Line(sb, ref fail, !providerCall, $"{Path.GetFileName(uiFile)} does not call IAdProvider");
            }

            Debug.Log(fail == 0
                ? "[AutoSim] Audit M11 PASS (static, UNVERIFIED in the Editor until you run this menu).\n" + sb
                : $"[AutoSim] Audit M11 FAIL ({fail})\n" + sb);
        }

        static void AddOffer(string objectName, string placement)
        {
            RewardedOfferButton existing = null;
            foreach (var button in UnityEngine.Object.FindObjectsByType<RewardedOfferButton>(FindObjectsSortMode.None))
            {
                if (button.gameObject.name == objectName)
                    existing = button;
            }

            if (existing != null)
                return;

            var go = new GameObject(objectName);
            Undo.RegisterCreatedObjectUndo(go, objectName);
            var buttonComponent = Undo.AddComponent<RewardedOfferButton>(go);
            var so = new SerializedObject(buttonComponent);
            so.FindProperty("_placementId").stringValue = placement;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static List<Transform> CollectAnchors()
        {
            var anchors = new List<Transform>();
            foreach (var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (t.name.StartsWith("StoreAnchor_"))
                    anchors.Add(t);
            }

            anchors.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.Ordinal));
            if (anchors.Count >= 6)
                return anchors.GetRange(0, 6);

            var root = GameObject.Find("StoreAnchors");
            if (root == null)
            {
                root = new GameObject("StoreAnchors");
                Undo.RegisterCreatedObjectUndo(root, "Store anchors");
            }

            while (anchors.Count < 6)
            {
                int index = anchors.Count + 1;
                var go = new GameObject($"StoreAnchor_{index:00}");
                Undo.RegisterCreatedObjectUndo(go, "Store anchor");
                go.transform.SetParent(root.transform, false);
                float yaw = (index - 1) * 60f;
                go.transform.position = Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 2.2f, -12f);
                go.transform.LookAt(Vector3.up * 1.2f);
                anchors.Add(go.transform);
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            anchors.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.Ordinal));
            return anchors.GetRange(0, 6);
        }

        static Texture2D Solid(int size, Color color)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = color;
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        static Texture2D RickshawForeground(int size)
        {
            var pixels = new Color[size * size];
            var clear = new Color(0f, 0f, 0f, 0f);
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = clear;

            var body = new Color(0.88f, 0.48f, 0.16f, 1f);
            var cabin = new Color(0.95f, 0.9f, 0.75f, 1f);
            var wheel = new Color(0.08f, 0.08f, 0.08f, 1f);
            FillRect(pixels, size, 280, 280, 460, 220, body);
            FillRect(pixels, size, 340, 480, 300, 180, cabin);
            FillCircle(pixels, size, 360, 250, 70, wheel);
            FillCircle(pixels, size, 660, 250, 70, wheel);
            FillCircle(pixels, size, 510, 250, 28, cabin);

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        static void FillRect(Color[] pixels, int size, int x, int y, int w, int h, Color color)
        {
            for (int py = y; py < y + h; py++)
            {
                for (int px = x; px < x + w; px++)
                {
                    if (px < 0 || py < 0 || px >= size || py >= size)
                        continue;
                    pixels[py * size + px] = color;
                }
            }
        }

        static void FillCircle(Color[] pixels, int size, int cx, int cy, int radius, Color color)
        {
            int r2 = radius * radius;
            for (int y = -radius; y <= radius; y++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    if (x * x + y * y > r2)
                        continue;
                    int px = cx + x;
                    int py = cy + y;
                    if (px < 0 || py < 0 || px >= size || py >= size)
                        continue;
                    pixels[py * size + px] = color;
                }
            }
        }

        static Texture2D SaveIcon(Texture2D tex, string path, bool alpha)
        {
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = alpha;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static void AssignAdaptive(Texture2D background, Texture2D foreground)
        {
            Type kindType = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                kindType = asm.GetType("UnityEditor.Android.AndroidPlatformIconKind");
                if (kindType != null)
                    break;
            }

            if (kindType == null)
            {
                Debug.LogWarning("[AutoSim] AndroidPlatformIconKind not loaded. PNGs saved. Legacy icons were not created.");
                return;
            }

            object adaptive = kindType.GetProperty("Adaptive", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            MethodInfo getter = null;
            MethodInfo setter = null;
            foreach (var method in typeof(PlayerSettings).GetMethods())
            {
                ParameterInfo[] p = method.GetParameters();
                if (method.Name == "GetPlatformIcons" && p.Length == 2)
                    getter = method;
                if (method.Name == "SetPlatformIcons" && p.Length == 3)
                    setter = method;
            }

            if (adaptive == null || getter == null || setter == null)
            {
                Debug.LogWarning("[AutoSim] Could not assign adaptive icons. PNGs saved. Legacy icons were not created.");
                return;
            }

            var icons = getter.Invoke(null, new[] { (object)BuildTargetGroup.Android, adaptive }) as Array;
            if (icons == null)
                return;

            foreach (var icon in icons)
            {
                MethodInfo setTextures = icon.GetType().GetMethod("SetTextures");
                setTextures?.Invoke(icon, new object[] { new[] { background, foreground } });
            }

            setter.Invoke(null, new[] { (object)BuildTargetGroup.Android, adaptive, icons });
        }

        static Type ScriptType(string assetPath)
        {
            var script = AssetDatabase.LoadAssetAtPath<MonoScript>(assetPath);
            Type type = script != null ? script.GetClass() : null;
            if (type == null)
                Debug.LogError($"[AutoSim] Could not load {assetPath}. Wait for scripts to compile and run the menu again.");
            return type;
        }

        static void Line(StringBuilder sb, ref int fail, bool pass, string message)
        {
            if (!pass)
                fail++;
            sb.AppendLine(pass ? "  PASS  " + message : "  FAIL  " + message);
        }
    }
}
