using System.IO;
using System.Text;
using AutoSim.Camera;
using AutoSim.Core.Events;
using AutoSim.Core.Haptics;
using AutoSim.Economy;
using AutoSim.Input;
using AutoSim.Passenger;
using AutoSim.Pedestrians;
using AutoSim.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AutoSim.Editor
{
    /// <summary>M8.5 ScriptableObjects, placeholder prefabs, and a static self-audit.</summary>
    public static class DifferentiationMenus
    {
        [MenuItem("Tools/AutoSim/Missions/Create Passenger Personalities", priority = 210)]
        public static void CreatePersonalities()
        {
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.DataPassengers);
            PassengerPersonality[] list =
            {
                MakePersonality("hurried_office", "Hurried Office-goer", "जल्दी में ऑफिस जाने वाला", 1.2f, 0.25f, 0.05f, 0.75f, 0f, false, "office"),
                MakePersonality("chatty_uncle", "Chatty Uncle", "बातूनी अंकल", 2.4f, 0.7f, 0.35f, 1.05f, 0.4f, false, "market", "temple"),
                MakePersonality("elderly_aunty", "Elderly Aunty", "बुजुर्ग आंटी", 3.2f, 0.85f, 0.2f, 0.95f, 0.2f, false, "hospital", "temple"),
                MakePersonality("college_student", "College Student", "कॉलेज छात्र", 1.6f, 0.45f, 0.08f, 0.7f, 0.1f, false, "college"),
                MakePersonality("tourist", "Tourist", "पर्यटक", 2.8f, 0.6f, 0.5f, 1.25f, 1f, false, "landmark", "market"),
                MakePersonality("market_vendor", "Market Vendor with bags", "बैग वाला दुकानदार", 4.2f, 0.35f, 0.15f, 0.9f, 0f, true, "market")
            };

            var catalog = AutoSimEditorPaths.LoadOrCreateAsset<PassengerPersonalityCatalog>(AutoSimEditorPaths.PersonalityCatalogAsset);
            catalog.Personalities = list;
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] Six passenger personalities + catalog ensured (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/World/Create Radio Stations", priority = 80)]
        public static void CreateRadioStations()
        {
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.DataRadio);
            AutoSimEditorPaths.EnsureFolder("Assets/_Project/Audio/Music");
            AudioClip placeholder = EnsureSilenceClip("Assets/_Project/Audio/Music/AUD_Radio_Placeholder.wav");

            var stock = AutoSimEditorPaths.LoadOrCreateAsset<RadioStation>(AutoSimEditorPaths.RadioStockAsset);
            stock.StationName = "Town FM";
            stock.ScanUserMusicFolder = false;
            if (stock.Clips == null || stock.Clips.Length == 0)
                stock.Clips = new[] { placeholder };
            if (stock.Jingle == null)
                stock.Jingle = placeholder;
            EditorUtility.SetDirty(stock);

            var mine = AutoSimEditorPaths.LoadOrCreateAsset<RadioStation>(AutoSimEditorPaths.RadioUserAsset);
            mine.StationName = "My Music";
            mine.ScanUserMusicFolder = true;
            EditorUtility.SetDirty(mine);
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] Radio stations ensured. My Music reads persistentDataPath/Music (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/World/Create Festival Sets", priority = 81)]
        public static void CreateFestivalSets()
        {
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.DataWorld);
            var diwali = AutoSimEditorPaths.LoadOrCreateAsset<FestivalDecorationSet>(AutoSimEditorPaths.FestivalDiwaliAsset);
            diwali.Id = "diwali";
            diwali.EmissiveColour = new Color(1f, 0.55f, 0.15f);
            if (diwali.Prefabs == null)
                diwali.Prefabs = System.Array.Empty<GameObject>();
            EditorUtility.SetDirty(diwali);

            var settings = AutoSimEditorPaths.LoadOrCreateAsset<WorldSettings>(AutoSimEditorPaths.WorldSettingsAsset);
            if (settings.Festivals == null || settings.Festivals.Length == 0)
            {
                settings.Festivals = new[]
                {
                    new FestivalWindow
                    {
                        Id = "diwali",
                        StartMonth = 10,
                        StartDay = 18,
                        EndMonth = 11,
                        EndDay = 5,
                        Set = diwali
                    }
                };
                EditorUtility.SetDirty(settings);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] Empty Diwali festival set + date window ensured (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Vehicle/Create Horn Variants", priority = 52)]
        public static void CreateHornVariants()
        {
            AutoSimEditorPaths.EnsureFolder("Assets/_Project/Audio/Horns");
            AudioClip a = EnsureSilenceClip("Assets/_Project/Audio/Horns/AUD_Horn_A.wav");
            AudioClip b = EnsureSilenceClip("Assets/_Project/Audio/Horns/AUD_Horn_B.wav");
            AudioClip c = EnsureSilenceClip("Assets/_Project/Audio/Horns/AUD_Horn_C.wav");
            var spec = AutoSimEditorPaths.LoadOrCreateAsset<AutoSim.Vehicle.VehicleSpec>(AutoSimEditorPaths.VehicleSpecAsset);
            if (spec.HornVariantA == null) spec.HornVariantA = a;
            if (spec.HornVariantB == null) spec.HornVariantB = b;
            if (spec.HornVariantC == null) spec.HornVariantC = c;
            EditorUtility.SetDirty(spec);
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] Three horn placeholder clips on VehicleSpec (existing clips kept) (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Pedestrians/Create Street Life Prefabs", priority = 60)]
        public static void CreateStreetLifePrefabs()
        {
            AutoSimEditorPaths.EnsureFolder("Assets/_Project/Prefabs/Pedestrians");
            EnsurePrimitivePrefab(AutoSimEditorPaths.DogPrefab, "PFB_Pedestrian_StrayDog", PrimitiveType.Capsule, typeof(StrayDogAgent));
            EnsurePrimitivePrefab(AutoSimEditorPaths.HawkerPrefab, "PFB_Pedestrian_HawkerCart", PrimitiveType.Cube, typeof(HawkerCart));
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] Stray dog + hawker cart prefabs ensured (max 2 / 4 at runtime) (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Economy/Create Rating Channel", priority = 30)]
        public static void CreateRatingChannel()
        {
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.DataEvents);
            AutoSimEditorPaths.LoadOrCreateAsset<FloatEventChannel>(AutoSimEditorPaths.RatingChangedEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<HornPulseEventChannel>(AutoSimEditorPaths.HornPulseEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<BoolEventChannel>(AutoSimEditorPaths.BlocksRearViewEventAsset);
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] Rating, horn pulse, and rear-view channels ensured (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Setup/Add M8.5 Services To Open Scene", priority = 40)]
        public static void AddServicesToOpenScene()
        {
            CreateAllData();
            var horn = AssetDatabase.LoadAssetAtPath<HornPulseEventChannel>(AutoSimEditorPaths.HornPulseEventAsset);
            var rating = AssetDatabase.LoadAssetAtPath<FloatEventChannel>(AutoSimEditorPaths.RatingChangedEventAsset);
            var blocks = AssetDatabase.LoadAssetAtPath<BoolEventChannel>(AutoSimEditorPaths.BlocksRearViewEventAsset);
            var haptic = AssetDatabase.LoadAssetAtPath<HapticEventChannel>(AutoSimEditorPaths.HapticEventAsset);
            var damage = AssetDatabase.LoadAssetAtPath<DamageEventChannel>(AutoSimEditorPaths.DamageEventAsset);
            var catalog = AssetDatabase.LoadAssetAtPath<PassengerPersonalityCatalog>(AutoSimEditorPaths.PersonalityCatalogAsset);
            var settings = AssetDatabase.LoadAssetAtPath<WorldSettings>(AutoSimEditorPaths.WorldSettingsAsset);
            var stock = AssetDatabase.LoadAssetAtPath<RadioStation>(AutoSimEditorPaths.RadioStockAsset);
            var mine = AssetDatabase.LoadAssetAtPath<RadioStation>(AutoSimEditorPaths.RadioUserAsset);
            var dog = AssetDatabase.LoadAssetAtPath<GameObject>(AutoSimEditorPaths.DogPrefab);
            var hawker = AssetDatabase.LoadAssetAtPath<GameObject>(AutoSimEditorPaths.HawkerPrefab);
            var ped = AssetDatabase.LoadAssetAtPath<GameObject>(AutoSimEditorPaths.PedestrianPrefab);

            var reputation = FindOrCreate<ReputationSystem>("ReputationSystem");
            SetObject(reputation, "_ratingChanged", rating);
            var unlocks = Object.FindAnyObjectByType<UnlockSystem>();
            if (unlocks != null)
                SetObject(reputation, "_unlocks", unlocks);

            var radio = FindOrCreate<RadioService>("RadioService");
            SetObject(radio, "_hornPulse", horn);
            SetObject(radio, "_damage", damage);
            var radioSo = new SerializedObject(radio);
            radioSo.FindProperty("_stations").arraySize = 2;
            radioSo.FindProperty("_stations").GetArrayElementAtIndex(0).objectReferenceValue = stock;
            radioSo.FindProperty("_stations").GetArrayElementAtIndex(1).objectReferenceValue = mine;
            radioSo.ApplyModifiedPropertiesWithoutUndo();

            var festival = FindOrCreate<FestivalService>("FestivalService");
            SetObject(festival, "_settings", settings);

            var life = FindOrCreate<StreetLifeDirector>("StreetLife");
            SetObject(life, "_dogPrefab", dog);
            SetObject(life, "_hawkerPrefab", hawker);
            SetObject(life, "_clusterPedPrefab", ped);
            SetObject(life, "_playerHorn", horn);

            FindOrCreate<HapticsService>("HapticsService");
            var haptics = Object.FindAnyObjectByType<HapticsService>();
            SetObject(haptics, "_channel", haptic);
            FindOrCreate<HapticsBootstrap>("HapticsBootstrap");

            var missions = Object.FindAnyObjectByType<AutoSim.Missions.MissionManager>();
            if (missions != null)
            {
                SetObject(missions, "_personalities", catalog);
                SetObject(missions, "_blocksRearViewChannel", blocks);
            }

            var rig = Object.FindAnyObjectByType<CameraRig>();
            if (rig != null && rig.GetComponent<RearViewMirror>() == null)
                rig.gameObject.AddComponent<RearViewMirror>();
            var mirror = Object.FindAnyObjectByType<RearViewMirror>();
            if (mirror != null)
            {
                SetObject(mirror, "_rig", rig);
                SetObject(mirror, "_blocksRearView", blocks);
            }

            var traffic = Object.FindObjectsByType<AutoSim.Traffic.TrafficAgent>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < traffic.Length; i++)
                SetObject(traffic[i], "_playerHorn", horn);
            var people = Object.FindObjectsByType<PedestrianAgent>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < people.Length; i++)
                SetObject(people[i], "_playerHorn", horn);

            var vehicle = Object.FindAnyObjectByType<AutoSim.Vehicle.AutoRickshawController>();
            if (vehicle != null)
            {
                SetObject(vehicle, "_hornPulseChannel", horn);
                if (vehicle.GetComponent<AutoSim.Vehicle.HornSpamCounter>() == null)
                    vehicle.gameObject.AddComponent<AutoSim.Vehicle.HornSpamCounter>();
            }

            MarkPremiumSpots();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[AutoSim] M8.5 services added to the open scene (UNVERIFIED). Save the scene.");
        }

        [MenuItem("Tools/AutoSim/Missions/Mark Premium Pickup Spots", priority = 211)]
        public static void MarkPremiumSpots()
        {
            var spots = Object.FindObjectsByType<PassengerSpot>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int marked = 0;
            for (int i = 0; i < spots.Length; i++)
            {
                string label = spots[i].Label ?? spots[i].name;
                string probe = (label + " " + spots[i].name).ToLowerInvariant();
                if (!probe.Contains("station") && !probe.Contains("bus"))
                    continue;
                var so = new SerializedObject(spots[i]);
                so.FindProperty("_minimumDriverRating").floatValue = 4f;
                so.ApplyModifiedPropertiesWithoutUndo();
                marked++;
            }

            Debug.Log($"[AutoSim] Premium rating 4 set on {marked} station/bus spots (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/Debug/Audit M8.5", priority = 90)]
        public static void Audit()
        {
            CreateAllData();
            var report = new StringBuilder();
            report.AppendLine("[AutoSim] M8.5 static self-audit");
            int issues = 0;

            string scripts = Path.Combine(Directory.GetCurrentDirectory(), "Assets/_Project/Scripts");
            var classes = new System.Collections.Generic.Dictionary<string, string>();
            foreach (string file in Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories))
            {
                string text = File.ReadAllText(file);
                bool editorFile = file.Contains($"{Path.DirectorySeparatorChar}Editor{Path.DirectorySeparatorChar}");
                bool knownDebugKeys = file.EndsWith("MissionManager.cs");
                if (!editorFile)
                {
                    if (!knownDebugKeys && file.IndexOf("Debug", System.StringComparison.OrdinalIgnoreCase) < 0 &&
                        (text.Contains("UnityEngine.Input") || text.Contains("Input.GetKey") || text.Contains("Input.GetAxis")))
                    {
                        report.AppendLine("Legacy Input API: " + file);
                        issues++;
                    }

                    if (text.Contains("FindObjectOfType<") || text.Contains("FindObjectOfType(") || text.Contains("GameObject.Find("))
                    {
                        report.AppendLine("Runtime Find: " + file);
                        issues++;
                    }
                }

                int idx = 0;
                while ((idx = text.IndexOf("class ", idx, System.StringComparison.Ordinal)) >= 0)
                {
                    int start = idx + 6;
                    int end = start;
                    while (end < text.Length && (char.IsLetterOrDigit(text[end]) || text[end] == '_'))
                        end++;
                    if (end > start)
                    {
                        string name = text.Substring(start, end - start);
                        if (classes.TryGetValue(name, out string other) && other != file)
                        {
                            report.AppendLine($"Duplicate type '{name}' in {file} and {other}");
                            issues++;
                        }
                        else
                            classes[name] = file;
                    }

                    idx = end;
                }
            }

            string[] required =
            {
                AutoSimEditorPaths.PersonalityCatalogAsset,
                AutoSimEditorPaths.RadioStockAsset,
                AutoSimEditorPaths.RadioUserAsset,
                AutoSimEditorPaths.FestivalDiwaliAsset,
                AutoSimEditorPaths.HornPulseEventAsset,
                AutoSimEditorPaths.RatingChangedEventAsset,
                AutoSimEditorPaths.BlocksRearViewEventAsset
            };
            for (int i = 0; i < required.Length; i++)
            {
                if (AssetDatabase.LoadAssetAtPath<Object>(required[i]) == null)
                {
                    report.AppendLine("Missing asset " + required[i]);
                    issues++;
                }
            }

            report.AppendLine(issues == 0 ? "No new issues flagged." : issues + " item(s) flagged.");
            Debug.Log(report.ToString());
        }

        public static void CreateAllData()
        {
            CreatePersonalities();
            CreateRadioStations();
            CreateFestivalSets();
            CreateHornVariants();
            CreateStreetLifePrefabs();
            CreateRatingChannel();
        }

        static PassengerPersonality MakePersonality(
            string id, string en, string hi, float board, float patience, float tip, float mul, float scenic, bool bags, params string[] tags)
        {
            string path = AutoSimEditorPaths.DataPassengers + "/SO_Passenger_" + id + ".asset";
            var asset = AutoSimEditorPaths.LoadOrCreateAsset<PassengerPersonality>(path);
            asset.Id = id;
            asset.DisplayNameEn = en;
            asset.DisplayNameHi = hi;
            asset.BoardingSeconds = board;
            asset.Patience = patience;
            asset.TipChance = tip;
            asset.FlatOfferMultiplier = mul;
            asset.ScenicRouteBonus = scenic;
            asset.BlocksRearView = bags;
            asset.GreetingKey = "dlg_" + id + "_greet";
            asset.MidRideKey = "dlg_" + id + "_mid";
            asset.ArrivalKey = "dlg_" + id + "_arrive";
            asset.ComplaintKey = "dlg_" + id + "_complain";
            asset.PreferredDestinationTags = tags;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        static void SetObject(Object target, string property, Object value)
        {
            if (target == null)
                return;
            var so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(property);
            if (prop == null)
                return;
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static T FindOrCreate<T>(string name) where T : Component
        {
            T existing = Object.FindAnyObjectByType<T>();
            if (existing != null)
                return existing;
            var go = new GameObject(name);
            return go.AddComponent<T>();
        }

        static GameObject EnsurePrimitivePrefab(string path, string name, PrimitiveType type, System.Type component)
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
                return existing;
            GameObject temp = GameObject.CreatePrimitive(type);
            temp.name = name;
            if (temp.GetComponent(component) == null)
                temp.AddComponent(component);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
            Object.DestroyImmediate(temp);
            return prefab;
        }

        static AudioClip EnsureSilenceClip(string assetPath)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
            if (clip != null)
                return clip;

            AutoSimEditorPaths.EnsureFolder(Path.GetDirectoryName(assetPath)!.Replace('\\', '/'));
            string full = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
            const int sampleRate = 8000;
            const int samples = 1600;
            const int dataBytes = samples * 2;
            using (var stream = new FileStream(full, FileMode.Create, FileAccess.Write))
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + dataBytes);
                writer.Write(Encoding.ASCII.GetBytes("WAVE"));
                writer.Write(Encoding.ASCII.GetBytes("fmt "));
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(sampleRate);
                writer.Write(sampleRate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data"));
                writer.Write(dataBytes);
                writer.Write(new byte[dataBytes]);
            }

            AssetDatabase.ImportAsset(assetPath);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
        }
    }
}
