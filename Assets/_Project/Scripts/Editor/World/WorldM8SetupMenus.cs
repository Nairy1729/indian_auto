using AutoSim.Camera;
using AutoSim.Core.Events;
using AutoSim.Vehicle;
using AutoSim.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace AutoSim.Editor.WorldTools
{
    public static class WorldM8SetupMenus
    {
        const string Menu = "Tools/AutoSim/World/";

        [MenuItem(Menu + "Create World Settings", priority = 80)]
        public static void CreateWorldSettings()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.DataWorld);
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.Root + "/Art/Materials");
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.Root + "/Audio/Ambience");

            WorldSettings world = AutoSimEditorPaths.LoadOrCreateAsset<WorldSettings>(AutoSimEditorPaths.WorldSettingsAsset);
            WeatherSettings weather = AutoSimEditorPaths.LoadOrCreateAsset<WeatherSettings>(AutoSimEditorPaths.WeatherSettingsAsset);
            AmbienceLibrary ambience = AutoSimEditorPaths.LoadOrCreateAsset<AmbienceLibrary>(AutoSimEditorPaths.AmbienceLibraryAsset);
            EnsureSilenceBeds(ambience);

            FloatEventChannel hour = AutoSimEditorPaths.LoadOrCreateAsset<FloatEventChannel>(AutoSimEditorPaths.TimeOfDayEventAsset);
            DayPhaseEventChannel phase = AutoSimEditorPaths.LoadOrCreateAsset<DayPhaseEventChannel>(AutoSimEditorPaths.DayPhaseEventAsset);
            FloatEventChannel wet = AutoSimEditorPaths.LoadOrCreateAsset<FloatEventChannel>(AutoSimEditorPaths.WetnessEventAsset);
            FloatEventChannel pothole = AutoSimEditorPaths.LoadOrCreateAsset<FloatEventChannel>(AutoSimEditorPaths.PotholeDamageEventAsset);
            HapticEventChannel haptic = AutoSimEditorPaths.LoadOrCreateAsset<HapticEventChannel>(AutoSimEditorPaths.HapticEventAsset);
            BoolEventChannel hood = AutoSimEditorPaths.LoadOrCreateAsset<BoolEventChannel>(AutoSimEditorPaths.HoodActiveEventAsset);

            Material daySky = EnsureSky(AutoSimEditorPaths.DaySkyMaterial, new Color(0.55f, 0.7f, 0.9f));
            Material nightSky = EnsureSky(AutoSimEditorPaths.NightSkyMaterial, new Color(0.02f, 0.03f, 0.06f));
            world.DaySkybox = daySky;
            world.NightSkybox = nightSky;
            if (world.DayLengthSeconds < 60f)
                world.DayLengthSeconds = 1200f;
            EditorUtility.SetDirty(world);
            EditorUtility.SetDirty(weather);
            EditorUtility.SetDirty(ambience);

            EnsureWorldRoot(world, weather, ambience, hour, phase, wet, pothole, haptic, hood);
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] World settings, events, sky materials ensured (UNVERIFIED). One directional light only.");
        }

        [MenuItem(Menu + "Create Day-Night Volume Profiles", priority = 81)]
        public static void CreateVolumeProfiles()
        {
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.Root + "/Settings/Volumes");
            VolumeProfile day = EnsureProfile(AutoSimEditorPaths.DayVolumeProfile, night: false);
            VolumeProfile night = EnsureProfile(AutoSimEditorPaths.NightVolumeProfile, night: true);

            TimeOfDayService time = Object.FindFirstObjectByType<TimeOfDayService>();
            if (time != null)
            {
                Volume dayVol = EnsureVolume("Volume_Day", day, 1f);
                Volume nightVol = EnsureVolume("Volume_Night", night, 0f);
                var so = new SerializedObject(time);
                so.FindProperty("_dayVolume").objectReferenceValue = dayVol;
                so.FindProperty("_nightVolume").objectReferenceValue = nightVol;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] Day/Night volume profiles created (ColorAdjustments + low Bloom). UNVERIFIED.");
        }

        [MenuItem(Menu + "Convert Lights To StreetLight Emissives", priority = 82)]
        public static void ConvertPointLights()
        {
            Light[] lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            int converted = 0;
            int flickerSlot = 0;
            foreach (Light light in lights)
            {
                if (light == null || light.type != LightType.Point)
                    continue;

                GameObject host = light.gameObject;
                var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                quad.name = "EmissiveCookie";
                quad.transform.SetParent(host.transform, false);
                quad.transform.localScale = Vector3.one * 0.6f;
                Object.DestroyImmediate(quad.GetComponent<Collider>());
                var renderer = quad.GetComponent<Renderer>();
                renderer.sharedMaterial = EmissiveMaterial(light.color);

                var lamp = host.GetComponent<StreetLight>() ?? host.AddComponent<StreetLight>();
                bool flicker = (flickerSlot % 10) == 0;
                flickerSlot++;
                lamp.Configure(renderer, StreetLightKind.Street, flicker, quad);
                Object.DestroyImmediate(light);
                converted++;
            }

            var controller = Object.FindFirstObjectByType<StreetLightController>();
            if (controller == null)
            {
                var go = new GameObject("StreetLightController");
                go.AddComponent<StreetLightController>();
                Undo.RegisterCreatedObjectUndo(go, "StreetLightController");
            }

            Debug.Log($"[AutoSim] Converted {converted} Point Light(s) to StreetLight emissives. Directional lights left untouched. UNVERIFIED.");
        }

        [MenuItem(Menu + "Scatter Potholes", priority = 83)]
        public static void ScatterPotholes()
        {
            CreateWorldSettings();
            FloatEventChannel damage = AssetDatabase.LoadAssetAtPath<FloatEventChannel>(AutoSimEditorPaths.PotholeDamageEventAsset);
            HapticEventChannel haptic = AssetDatabase.LoadAssetAtPath<HapticEventChannel>(AutoSimEditorPaths.HapticEventAsset);

            RoadPath[] roads = Object.FindObjectsByType<RoadPath>(FindObjectsSortMode.None);
            int placed = 0;
            var samples = new System.Collections.Generic.List<Vector3>(64);
            foreach (RoadPath road in roads)
            {
                if (road == null)
                    continue;

                Transform existing = road.transform.Find("Potholes");
                if (existing != null)
                    Object.DestroyImmediate(existing.gameObject);

                var root = new GameObject("Potholes");
                root.transform.SetParent(road.transform, false);
                var field = root.AddComponent<PotholeField>();
                field.Configure(road, 18f, 0.45f, 0.08f, damage, haptic);
                road.SampleWorldPoints(18f, samples);
                for (int i = 0; i < samples.Count; i += 2)
                {
                    var hole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    hole.name = "Pothole";
                    hole.transform.SetParent(root.transform, false);
                    hole.transform.position = samples[i] + Vector3.up * 0.02f;
                    hole.transform.localScale = new Vector3(0.9f, 0.02f, 0.9f);
                    Object.DestroyImmediate(hole.GetComponent<Collider>());
                    var triggerGo = new GameObject("Trigger");
                    triggerGo.transform.SetParent(hole.transform, false);
                    var sphere = triggerGo.AddComponent<SphereCollider>();
                    sphere.isTrigger = true;
                    sphere.radius = 0.45f;
                    var pothole = triggerGo.AddComponent<Pothole>();
                    pothole.Configure(0.45f, 0.08f, damage, haptic);

                    var puddle = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    puddle.name = "Puddle";
                    puddle.transform.SetParent(hole.transform, false);
                    puddle.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    puddle.transform.localPosition = Vector3.up * 0.05f;
                    Object.DestroyImmediate(puddle.GetComponent<Collider>());
                    puddle.AddComponent<PuddleDecal>();
                    placed++;
                }
            }

            Debug.Log($"[AutoSim] Scattered {placed} potholes on {roads.Length} RoadPath(s). UNVERIFIED.");
        }

        [MenuItem(Menu + "Place Ambience Zones From Layout", priority = 84)]
        public static void PlaceAmbienceZones()
        {
            CreateWorldSettings();
            TownZoneMarker[] markers = Object.FindObjectsByType<TownZoneMarker>(FindObjectsSortMode.None);
            int placed = 0;
            foreach (TownZoneMarker marker in markers)
            {
                if (!TryMap(marker.ZoneType, out AmbienceZoneKind kind))
                    continue;
                if (marker.GetComponent<AmbienceZone>() != null)
                    continue;

                var box = marker.GetComponent<BoxCollider>();
                if (box == null)
                {
                    box = marker.gameObject.AddComponent<BoxCollider>();
                    box.isTrigger = true;
                    box.size = Vector3.one * Mathf.Max(4f, marker.Radius * 2f);
                }
                else
                {
                    box.isTrigger = true;
                }

                marker.gameObject.AddComponent<AmbienceZone>().Configure(kind);
                placed++;
            }

            if (Object.FindFirstObjectByType<AmbienceService>() == null)
            {
                var go = new GameObject("AmbienceService");
                var service = go.AddComponent<AmbienceService>();
                service.Configure(AssetDatabase.LoadAssetAtPath<AmbienceLibrary>(AutoSimEditorPaths.AmbienceLibraryAsset));
            }

            Debug.Log($"[AutoSim] Placed {placed} ambience zones from layout markers. UNVERIFIED.");
        }

        static bool TryMap(TownZoneType type, out AmbienceZoneKind kind)
        {
            switch (type)
            {
                case TownZoneType.MarketStreet: kind = AmbienceZoneKind.Market; return true;
                case TownZoneType.ResidentialLanes: kind = AmbienceZoneKind.Residential; return true;
                case TownZoneType.HighwayStretch: kind = AmbienceZoneKind.Highway; return true;
                case TownZoneType.RailwayStationEntrance: kind = AmbienceZoneKind.Station; return true;
                case TownZoneType.TempleSquare: kind = AmbienceZoneKind.Temple; return true;
                default: kind = default; return false;
            }
        }

        static void EnsureWorldRoot(
            WorldSettings world,
            WeatherSettings weather,
            AmbienceLibrary ambience,
            FloatEventChannel hour,
            DayPhaseEventChannel phase,
            FloatEventChannel wet,
            FloatEventChannel pothole,
            HapticEventChannel haptic,
            BoolEventChannel hood)
        {
            if (!EditorSceneManager.GetActiveScene().IsValid())
                return;

            TimeOfDayService time = Object.FindFirstObjectByType<TimeOfDayService>();
            if (time == null)
            {
                var root = new GameObject("WorldSystems");
                time = root.AddComponent<TimeOfDayService>();
                root.AddComponent<StreetLightController>();
                var weatherGo = root.AddComponent<WeatherService>();
                var rain = new GameObject("Rain");
                rain.transform.SetParent(root.transform, false);
                var ps = rain.AddComponent<ParticleSystem>();
                var main = ps.main;
                main.maxParticles = 200;
                main.startLifetime = 0.8f;
                main.startSpeed = 12f;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                var emission = ps.emission;
                emission.rateOverTime = 80f;
                var shape = ps.shape;
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.scale = new Vector3(18f, 1f, 18f);
                var audio = rain.AddComponent<AudioSource>();
                audio.loop = true;
                audio.playOnAwake = false;
                audio.spatialBlend = 0f;
                weatherGo.Configure(weather, wet, ps, audio, Camera.main != null ? Camera.main.transform : null);

                var ambienceGo = root.AddComponent<AmbienceService>();
                ambienceGo.Configure(ambience);

                BuildWindshield(root.transform, hood, wet);
                Undo.RegisterCreatedObjectUndo(root, "WorldSystems");
            }

            Light sun = null;
            foreach (Light light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light != null && light.type == LightType.Directional)
                {
                    sun = light;
                    break;
                }
            }

            time.Configure(world, sun, hour, phase, null, null);

            var rig = Object.FindFirstObjectByType<CameraRig>();
            if (rig != null)
            {
                var so = new SerializedObject(rig);
                so.FindProperty("_hoodActiveChannel").objectReferenceValue = hood;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            var vehicle = Object.FindFirstObjectByType<AutoRickshawController>();
            if (vehicle != null)
            {
                var grip = vehicle.GetComponent<WetRoadGrip>() ?? vehicle.gameObject.AddComponent<WetRoadGrip>();
                grip.Configure(wet, vehicle);
                var dmg = vehicle.GetComponent<VehicleDamage>();
                var listener = vehicle.GetComponent<PotholeDamageListener>() ?? vehicle.gameObject.AddComponent<PotholeDamageListener>();
                listener.Configure(pothole, dmg);
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        static void BuildWindshield(Transform parent, BoolEventChannel hood, FloatEventChannel wet)
        {
            var canvasGo = new GameObject("WindshieldRain");
            canvasGo.transform.SetParent(parent, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            var group = canvasGo.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            var imageGo = new GameObject("Drops");
            imageGo.transform.SetParent(canvasGo.transform, false);
            var rect = imageGo.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = imageGo.AddComponent<Image>();
            image.color = new Color(0.7f, 0.75f, 0.85f, 0.35f);
            image.raycastTarget = false;
            canvasGo.AddComponent<WindshieldRainOverlay>().Configure(hood, wet, group);
        }

        static VolumeProfile EnsureProfile(string path, bool night)
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }

            if (!profile.TryGet(out ColorAdjustments color))
                color = profile.Add<ColorAdjustments>(true);
            color.postExposure.Override(night ? -0.65f : 0.05f);
            color.colorFilter.Override(night ? new Color(0.65f, 0.72f, 1f) : Color.white);
            color.contrast.Override(night ? 8f : 4f);

            if (!profile.TryGet(out Bloom bloom))
                bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(night ? 0.35f : 0.15f);
            bloom.threshold.Override(1.1f);
            bloom.scatter.Override(0.35f);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        static Volume EnsureVolume(string name, VolumeProfile profile, float weight)
        {
            Volume[] volumes = Object.FindObjectsByType<Volume>(FindObjectsSortMode.None);
            foreach (Volume volume in volumes)
            {
                if (volume != null && volume.gameObject.name == name)
                {
                    volume.sharedProfile = profile;
                    volume.weight = weight;
                    volume.isGlobal = true;
                    return volume;
                }
            }

            var go = new GameObject(name);
            var created = go.AddComponent<Volume>();
            created.isGlobal = true;
            created.sharedProfile = profile;
            created.weight = weight;
            return created;
        }

        static Material EnsureSky(string path, Color tint)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null)
                return mat;

            Shader shader = Shader.Find("Skybox/Panoramic") ?? Shader.Find("Skybox/Cubemap") ?? Shader.Find("Unlit/Color");
            mat = new Material(shader);
            if (mat.HasProperty("_Tint"))
                mat.SetColor("_Tint", tint);
            if (mat.HasProperty("_Color"))
                mat.SetColor("_Color", tint);
            if (mat.HasProperty("_Exposure"))
                mat.SetFloat("_Exposure", 1f);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        static Material EmissiveMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(shader);
            mat.EnableKeyword("_EMISSION");
            if (mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", color * 2f);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            return mat;
        }

        static void EnsureSilenceBeds(AmbienceLibrary library)
        {
            AudioClip silence = EnsureSilenceClip();
            library.Market ??= Bed(silence);
            library.Residential ??= Bed(silence);
            library.Highway ??= Bed(silence);
            library.Station ??= Bed(silence);
            library.Temple ??= Bed(silence);
            Fill(library.Market, silence);
            Fill(library.Residential, silence);
            Fill(library.Highway, silence);
            Fill(library.Station, silence);
            Fill(library.Temple, silence);
        }

        static AmbienceBed Bed(AudioClip clip)
        {
            return new AmbienceBed
            {
                DayLoop = clip,
                NightLoop = clip,
                OneShots = new[] { clip }
            };
        }

        static void Fill(AmbienceBed bed, AudioClip clip)
        {
            if (bed.DayLoop == null) bed.DayLoop = clip;
            if (bed.NightLoop == null) bed.NightLoop = clip;
            if (bed.OneShots == null || bed.OneShots.Length == 0)
                bed.OneShots = new[] { clip };
        }

        static AudioClip EnsureSilenceClip()
        {
            const string path = "Assets/_Project/Audio/Ambience/SFX_Silence.asset";
            AudioClip existing = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (existing != null)
                return existing;

            AutoSimEditorPaths.EnsureFolder("Assets/_Project/Audio/Ambience");
            AudioClip clip = AudioClip.Create("SFX_Silence", 4410, 1, 44100, false);
            float[] data = new float[4410];
            clip.SetData(data, 0);
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }
    }
}
