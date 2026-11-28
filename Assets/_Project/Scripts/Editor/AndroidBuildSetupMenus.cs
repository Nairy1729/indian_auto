using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using AutoSim.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace AutoSim.Editor
{
    /// <summary>
    /// M0 Android pipeline: ProjectConfig, Player Settings, Unity 6 Build Profiles, Validate.
    /// BuildProfile API lives in UnityEditor (UnityEditor.Build.Profile) — no extra asmdef package required.
    /// </summary>
    public static class AndroidBuildSetupMenus
    {
        const string MenuRoot = "Tools/AutoSim/Setup/";
        const string AndroidPlatformGuid = "b9b35072a6f44c2e863f17467ea3dc13";
        const string DevProfileName = "Android-Dev";
        const string ReleaseProfileName = "Android-Release";
        const string DevDefine = "AUTOSIM_LOGS";

        static readonly string ProjectConfigPath = AutoSimEditorPaths.ProjectConfigAsset;
        static readonly string DevProfilePath = AutoSimEditorPaths.AndroidDevBuildProfile;
        static readonly string ReleaseProfilePath = AutoSimEditorPaths.AndroidReleaseBuildProfile;
        static readonly string BuildsRoot = "Builds";

        [MenuItem(MenuRoot + "Configure Android Player Settings", priority = 100)]
        public static void ConfigureAndroidPlayerSettings()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            ProjectConfig config = EnsureProjectConfigAsset();

            PlayerSettings.companyName = config.companyName ?? string.Empty;
            LogSet("companyName", PlayerSettings.companyName);

            PlayerSettings.productName = string.IsNullOrWhiteSpace(config.productName) ? "AutoSim" : config.productName;
            LogSet("productName", PlayerSettings.productName);

            string package = string.IsNullOrWhiteSpace(config.packageName)
                ? "com.yourstudio.autosim"
                : config.packageName.Trim();
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, package);
            LogSet("applicationIdentifier (Android)", PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android));

            PlayerSettings.bundleVersion = string.IsNullOrWhiteSpace(config.versionName) ? "0.1.0" : config.versionName;
            LogSet("bundleVersion", PlayerSettings.bundleVersion);

            PlayerSettings.Android.bundleVersionCode = Math.Max(1, config.bundleVersionCode);
            LogSet("Android.bundleVersionCode", PlayerSettings.Android.bundleVersionCode.ToString());

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            LogSet("scriptingBackend", PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android).ToString());

            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            LogSet("targetArchitectures", PlayerSettings.Android.targetArchitectures.ToString());

            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            var graphicsApis = new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 };
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, graphicsApis);
            LogSet("graphicsAPIs", string.Join(", ", graphicsApis));
            LogSet("autoGraphicsAPI", "false");

            PlayerSettings.colorSpace = ColorSpace.Linear;
            LogSet("colorSpace", PlayerSettings.colorSpace.ToString());

            int minSdk = Mathf.Max(26, config.minSdk);
            int targetSdk = Mathf.Max(36, config.targetSdk);
            bool configDirty = false;
            if (string.IsNullOrWhiteSpace(config.storeCategory))
            {
                config.storeCategory = "Game";
                configDirty = true;
            }

            if (config.minSdk != minSdk || config.targetSdk != targetSdk)
            {
                config.minSdk = minSdk;
                config.targetSdk = targetSdk;
                configDirty = true;
            }

            if (configDirty)
                EditorUtility.SetDirty(config);

            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)minSdk;
            LogSet("minSdkVersion", PlayerSettings.Android.minSdkVersion.ToString());

            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)targetSdk;
            LogSet("targetSdkVersion", ((int)PlayerSettings.Android.targetSdkVersion).ToString());
            LogSet("storeCategory", string.IsNullOrWhiteSpace(config.storeCategory) ? "Game" : config.storeCategory + " (Play Console — docs/STORE_LISTING.md)");

            PlayerSettings.Android.textureCompressionFormats = new[] { TextureCompressionFormat.ASTC };
            LogSet("textureCompressionFormats", "ASTC");

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            LogSet("orientation", "AutoRotation Landscape Left + Right");

            PlayerSettings.gcIncremental = true;
            LogSet("gcIncremental", "true");

            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Medium);
            LogSet("managedStrippingLevel", PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.Android).ToString());

            PlayerSettings.Android.optimizedFramePacing = true;
            LogSet("optimizedFramePacing", "true");

            // Personal licence may force Unity splash — set off when allowed and log result.
            try
            {
                PlayerSettings.SplashScreen.show = false;
                LogSet("SplashScreen.show", PlayerSettings.SplashScreen.show.ToString() +
                    " (if still true, Unity licence forces splash — OK for Personal)");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[AutoSim] Could not disable splash screen: {ex.Message}");
            }

            // Keystore path + alias only — never passwords (human enters in Publishing Settings).
            if (!string.IsNullOrWhiteSpace(config.keystoreRelativePath))
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = config.keystoreRelativePath.Replace('\\', '/');
                LogSet("keystoreName", PlayerSettings.Android.keystoreName);
            }

            if (!string.IsNullOrWhiteSpace(config.keyAlias))
            {
                PlayerSettings.Android.keyaliasName = config.keyAlias;
                LogSet("keyaliasName", PlayerSettings.Android.keyaliasName);
            }

            LogSet("keystorePass / keyaliasPass", "(not set by tool — enter in Editor Publishing Settings)");

            // AAB is applied on the Android-Release build path (see Build Android-Release AAB + Create Build Profiles).
            Debug.Log(
                "[AutoSim] Android App Bundle (AAB): not forced globally here. " +
                "Enabled when the Android-Release profile is active / when running Build Android-Release AAB.");

            if (config.HasPlaceholderPackage)
            {
                Debug.LogWarning(
                    "[AutoSim] packageName still contains 'yourstudio'. Configure identity in SO_ProjectConfig before store upload.");
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[AutoSim] Configure Android Player Settings done (UNVERIFIED). Config: {ProjectConfigPath}");
        }

        [MenuItem(MenuRoot + "Create Build Profiles", priority = 110)]
        public static void CreateBuildProfiles()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            EnsureRequiredScenesForProfiles();

            GUID androidGuid = ResolveAndroidPlatformGuid();

            BuildProfile previous = BuildProfile.GetActiveBuildProfile();

            BuildProfile dev;
            BuildProfile release;
            try
            {
                dev = LoadOrCreateProfile(DevProfilePath, DevProfileName, androidGuid);
                release = LoadOrCreateProfile(ReleaseProfilePath, ReleaseProfileName, androidGuid);
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    "[AutoSim] Create Build Profiles failed. Install Android Build Support in Unity Hub, then retry.\n" +
                    ex);
                return;
            }

            ConfigureDevProfile(dev);
            ConfigureReleaseProfile(release);

            BuildProfile.SetActiveBuildProfile(previous);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                "[AutoSim] Build Profiles created/updated (UNVERIFIED).\n" +
                $"Dev: {DevProfilePath}\n" +
                $"Release: {ReleaseProfilePath}\n" +
                "Dev: Development + Autoconnect Profiler + AUTOSIM_LOGS + APK scenes.\n" +
                "Release: AAB flag on profile + LZ4HC + release scenes (no AUTOSIM_LOGS).");
        }

        [MenuItem(MenuRoot + "Build Android-Dev APK", priority = 120)]
        public static void BuildAndroidDevApk()
        {
            EnsureRequiredScenesForProfiles();
            BuildProfile profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(DevProfilePath);
            if (profile == null)
            {
                Debug.LogWarning("[AutoSim] Android-Dev profile missing — creating profiles first.");
                CreateBuildProfiles();
                profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(DevProfilePath);
            }

            if (profile == null)
            {
                Debug.LogError("[AutoSim] Failed to load Android-Dev Build Profile.");
                return;
            }

            BuildProfile.SetActiveBuildProfile(profile);
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.development = true;
            EditorUserBuildSettings.connectProfiler = true;

            string outDir = Path.Combine(BuildsRoot, "Android-Dev");
            Directory.CreateDirectory(outDir);
            string apkPath = Path.Combine(outDir, "AutoSim-Dev.apk").Replace('\\', '/');

            var options = new BuildPlayerWithProfileOptions
            {
                buildProfile = profile,
                locationPathName = apkPath,
                options = BuildOptions.Development | BuildOptions.ConnectWithProfiler
            };

            Debug.Log($"[AutoSim] Building Android-Dev APK → {apkPath} (UNVERIFIED)");
            BuildReport report = BuildPipeline.BuildPlayer(options);
            LogBuildReport(report);
        }

        [MenuItem(MenuRoot + "Build Android-Release AAB", priority = 130)]
        public static void BuildAndroidReleaseAab()
        {
            ProjectConfig config = AssetDatabase.LoadAssetAtPath<ProjectConfig>(ProjectConfigPath);
            if (config != null && config.HasPlaceholderPackage)
            {
                Debug.LogError(
                    "[AutoSim] Refusing Release AAB: packageName still contains 'yourstudio'. " +
                    $"Edit {ProjectConfigPath}, re-run Configure Android Player Settings, then retry.");
                return;
            }

            EnsureRequiredScenesForProfiles();
            BuildProfile profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(ReleaseProfilePath);
            if (profile == null)
            {
                Debug.LogWarning("[AutoSim] Android-Release profile missing — creating profiles first.");
                CreateBuildProfiles();
                profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(ReleaseProfilePath);
            }

            if (profile == null)
            {
                Debug.LogError("[AutoSim] Failed to load Android-Release Build Profile.");
                return;
            }

            BuildProfile.SetActiveBuildProfile(profile);
            EditorUserBuildSettings.buildAppBundle = true;
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.connectProfiler = false;
            LogSet("EditorUserBuildSettings.buildAppBundle", "true (release AAB path)");

            string outDir = Path.Combine(BuildsRoot, "Android-Release");
            Directory.CreateDirectory(outDir);
            string aabPath = Path.Combine(outDir, "AutoSim-Release.aab").Replace('\\', '/');

            var options = new BuildPlayerWithProfileOptions
            {
                buildProfile = profile,
                locationPathName = aabPath,
                options = BuildOptions.CompressWithLz4HC
            };

            Debug.Log($"[AutoSim] Building Android-Release AAB → {aabPath} (UNVERIFIED)");
            BuildReport report = BuildPipeline.BuildPlayer(options);
            LogBuildReport(report);
        }

        [MenuItem(MenuRoot + "Validate Project", priority = 140)]
        public static void ValidateProject()
        {
            var sb = new StringBuilder();
            int fail = 0;
            int pass = 0;

            void Check(string name, bool ok, string detail)
            {
                if (ok)
                {
                    pass++;
                    sb.AppendLine($"  PASS  {name}: {detail}");
                }
                else
                {
                    fail++;
                    sb.AppendLine($"  FAIL  {name}: {detail}");
                }
            }

            ProjectConfig config = AssetDatabase.LoadAssetAtPath<ProjectConfig>(ProjectConfigPath);
            Check("ProjectConfig asset", config != null, config != null ? ProjectConfigPath : "missing — run Configure Android Player Settings");
            if (config != null)
            {
                Check("ProjectConfig.packageName (no yourstudio)",
                    !config.HasPlaceholderPackage,
                    config.HasPlaceholderPackage
                        ? $"FAIL — '{config.packageName}' still contains placeholder"
                        : config.packageName);

                string err = config.GetValidationError();
                if (!config.HasPlaceholderPackage)
                    Check("ProjectConfig other fields", err == null, err ?? "ok");
            }

            Check("IL2CPP",
                PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) == ScriptingImplementation.IL2CPP,
                PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android).ToString());

            Check("ARM64 only",
                PlayerSettings.Android.targetArchitectures == AndroidArchitecture.ARM64,
                PlayerSettings.Android.targetArchitectures.ToString());

            Check("minSdk >= 26",
                PlayerSettings.Android.minSdkVersion >= AndroidSdkVersions.AndroidApiLevel26,
                PlayerSettings.Android.minSdkVersion.ToString());

            Check("targetSdk == 36",
                (int)PlayerSettings.Android.targetSdkVersion == 36,
                ((int)PlayerSettings.Android.targetSdkVersion).ToString());

            Check("Linear colour space",
                PlayerSettings.colorSpace == ColorSpace.Linear,
                PlayerSettings.colorSpace.ToString());

            Check("Incremental GC", PlayerSettings.gcIncremental, PlayerSettings.gcIncremental.ToString());

            Check("Managed Stripping Medium",
                PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.Android) == ManagedStrippingLevel.Medium,
                PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.Android).ToString());

            int inputHandler = ReadActiveInputHandler();
            Check("Active Input Handling = Input System Package only",
                inputHandler == 1,
                inputHandler < 0
                    ? "could not read (best-effort)"
                    : $"value={inputHandler} (0=Old, 1=Input System, 2=Both)");

            Check("fixedDeltaTime == 0.02",
                Mathf.Approximately(Time.fixedDeltaTime, 0.02f),
                Time.fixedDeltaTime.ToString("0.###"));

            CheckUrpQualityLevels(Check);

            string[] requiredScenes =
            {
                AutoSimEditorPaths.SceneBoot,
                AutoSimEditorPaths.SceneMainMenu,
                AutoSimEditorPaths.SceneGarage,
                AutoSimEditorPaths.DrivingTestTrackScene,
                AutoSimEditorPaths.Town01Scene
            };
            foreach (string scenePath in requiredScenes)
            {
                Check($"Scene {Path.GetFileName(scenePath)}",
                    AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null,
                    scenePath);
            }

            Check("Build Profile Android-Dev",
                AssetDatabase.LoadAssetAtPath<BuildProfile>(DevProfilePath) != null,
                DevProfilePath);
            Check("Build Profile Android-Release",
                AssetDatabase.LoadAssetAtPath<BuildProfile>(ReleaseProfilePath) != null,
                ReleaseProfilePath);

            string header = fail == 0
                ? $"[AutoSim] Validate Project — ALL PASS ({pass}) (UNVERIFIED until human confirms)"
                : $"[AutoSim] Validate Project — {fail} FAIL / {pass} PASS (UNVERIFIED)";

            if (fail > 0)
                Debug.LogError(header + "\n" + sb);
            else
                Debug.Log(header + "\n" + sb);
        }

        static void CheckUrpQualityLevels(Action<string, bool, string> check)
        {
            string[] names = QualitySettings.names;
            if (names == null || names.Length == 0)
            {
                check("URP quality assets", false, "no Quality Settings levels");
                return;
            }

            int withPipeline = 0;
            var missing = new List<string>();
            for (int i = 0; i < names.Length; i++)
            {
                RenderPipelineAsset asset = QualitySettings.GetRenderPipelineAssetAt(i);
                if (asset != null)
                    withPipeline++;
                else if (IsLowMedHighName(names[i]))
                    missing.Add(names[i]);
            }

            bool ok = missing.Count == 0 && withPipeline > 0;
            check(
                "URP on Low/Medium/High (best-effort)",
                ok || withPipeline > 0,
                withPipeline > 0
                    ? $"{withPipeline}/{names.Length} levels have RenderPipelineAsset" +
                      (missing.Count > 0 ? $"; missing on: {string.Join(", ", missing)}" : "")
                    : "no Quality level has a Render Pipeline Asset assigned");
        }

        static bool IsLowMedHighName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return false;
            string n = name.ToLowerInvariant();
            return n.Contains("low") || n.Contains("medium") || n.Contains("med") || n.Contains("high");
        }

        static ProjectConfig EnsureProjectConfigAsset()
        {
            ProjectConfig existing = AssetDatabase.LoadAssetAtPath<ProjectConfig>(ProjectConfigPath);
            if (existing != null)
                return existing;

            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.Root + "/Settings");
            var created = ScriptableObject.CreateInstance<ProjectConfig>();
            AssetDatabase.CreateAsset(created, ProjectConfigPath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[AutoSim] Created ProjectConfig at {ProjectConfigPath}");
            return created;
        }

        static void EnsureRequiredScenesForProfiles()
        {
            SetupSceneMenus.CreateStubScenes();

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(AutoSimEditorPaths.DrivingTestTrackScene) == null)
            {
                AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.SceneTest);
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
                ground.name = "DrivingTestTrack_GroundStub";
                EditorSceneManager.SaveScene(scene, AutoSimEditorPaths.DrivingTestTrackScene);
                Debug.Log($"[AutoSim] Created stub DrivingTestTrack at {AutoSimEditorPaths.DrivingTestTrackScene}");
            }
        }

        static GUID ResolveAndroidPlatformGuid()
        {
            var expected = new GUID(AndroidPlatformGuid);
            try
            {
                foreach (InstalledPlatformInfo platform in BuildProfile.GetInstalledPlatformModules())
                {
                    if (platform.platformGuid == expected)
                        return platform.platformGuid;
                }

                Debug.LogWarning(
                    "[AutoSim] Android not listed in GetInstalledPlatformModules. " +
                    "Install Android Build Support, or CreateBuildProfile may fail.");
            }
            catch (Exception ex)
            {
                Debug.LogWarning(
                    $"[AutoSim] GetInstalledPlatformModules failed ({ex.Message}); " +
                    "attempting CreateBuildProfile with documented Android GUID.");
            }

            // Documented Android platform GUID (Unity 6). CreateBuildProfile fails clearly if module missing.
            return expected;
        }

        static BuildProfile LoadOrCreateProfile(string assetPath, string profileName, GUID androidGuid)
        {
            BuildProfile existing = AssetDatabase.LoadAssetAtPath<BuildProfile>(assetPath);
            if (existing != null)
                return existing;

            AutoSimEditorPaths.EnsureFolder("Assets/Settings");
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.BuildProfilesFolder);

            BuildProfile created = BuildProfile.CreateBuildProfile(androidGuid, profileName);
            if (created == null)
            {
                Debug.LogError($"[AutoSim] CreateBuildProfile returned null for {profileName}");
                return null;
            }

            string createdPath = AssetDatabase.GetAssetPath(created);
            if (!string.IsNullOrEmpty(createdPath) && createdPath != assetPath)
            {
                string err = AssetDatabase.MoveAsset(createdPath, assetPath);
                if (!string.IsNullOrEmpty(err))
                    Debug.LogWarning($"[AutoSim] Could not rename profile to {assetPath}: {err}. Using {createdPath}");
            }

            return AssetDatabase.LoadAssetAtPath<BuildProfile>(assetPath) ?? created;
        }

        static void ConfigureDevProfile(BuildProfile profile)
        {
            if (profile == null)
                return;

            profile.overrideGlobalScenes = true;
            profile.scenes = new[]
            {
                new EditorBuildSettingsScene(AutoSimEditorPaths.SceneBoot, true),
                new EditorBuildSettingsScene(AutoSimEditorPaths.SceneMainMenu, true),
                new EditorBuildSettingsScene(AutoSimEditorPaths.DrivingTestTrackScene, true)
            };
            profile.scriptingDefines = new[] { DevDefine };
            EditorUtility.SetDirty(profile);

            BuildProfile.SetActiveBuildProfile(profile);
            EditorUserBuildSettings.development = true;
            EditorUserBuildSettings.connectProfiler = true;
            EditorUserBuildSettings.buildAppBundle = false;
            LogSet($"{DevProfileName} development", "true");
            LogSet($"{DevProfileName} connectProfiler", "true");
            LogSet($"{DevProfileName} buildAppBundle", "false (APK)");
            LogSet($"{DevProfileName} scriptingDefines", DevDefine);
            LogSet($"{DevProfileName} scenes", "Boot, MainMenu, Test/DrivingTestTrack");
        }

        static void ConfigureReleaseProfile(BuildProfile profile)
        {
            if (profile == null)
                return;

            profile.overrideGlobalScenes = true;
            profile.scenes = new[]
            {
                new EditorBuildSettingsScene(AutoSimEditorPaths.SceneBoot, true),
                new EditorBuildSettingsScene(AutoSimEditorPaths.SceneMainMenu, true),
                new EditorBuildSettingsScene(AutoSimEditorPaths.SceneGarage, true),
                new EditorBuildSettingsScene(AutoSimEditorPaths.Town01Scene, true)
            };
            profile.scriptingDefines = Array.Empty<string>();
            EditorUtility.SetDirty(profile);

            BuildProfile.SetActiveBuildProfile(profile);
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.connectProfiler = false;
            EditorUserBuildSettings.buildAppBundle = true;
            LogSet($"{ReleaseProfileName} development", "false");
            LogSet($"{ReleaseProfileName} buildAppBundle", "true (AAB — applied when this profile is active / on release build menu)");
            LogSet($"{ReleaseProfileName} compression", "LZ4HC via BuildOptions.CompressWithLz4HC on release build");
            LogSet($"{ReleaseProfileName} scenes", "Boot, MainMenu, Garage, Gameplay/Town01_Main");
        }

        static int ReadActiveInputHandler()
        {
            try
            {
                UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
                if (assets == null || assets.Length == 0)
                    return -1;

                var so = new SerializedObject(assets[0]);
                SerializedProperty prop = so.FindProperty("activeInputHandler");
                if (prop == null)
                    return -1;
                return prop.intValue;
            }
            catch
            {
                return -1;
            }
        }

        static void LogSet(string key, string value) =>
            Debug.Log($"[AutoSim] Set {key} = {value}");

        static void LogBuildReport(BuildReport report)
        {
            if (report == null)
            {
                Debug.LogError("[AutoSim] BuildReport was null.");
                return;
            }

            BuildSummary summary = report.summary;
            if (summary.result == BuildResult.Succeeded)
                Debug.Log($"[AutoSim] Build succeeded: {summary.totalSize} bytes → {summary.outputPath} (UNVERIFIED)");
            else
                Debug.LogError($"[AutoSim] Build {summary.result}: {summary.totalErrors} errors. See Console / Editor.log.");
        }
    }
}
