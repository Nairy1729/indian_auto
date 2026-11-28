using System.Collections.Generic;
using System.IO;
using System.Text;
using AutoSim.Core.Events;
using AutoSim.Core.Localization;
using AutoSim.Core.Tutorial;
using AutoSim.UI;
using AutoSim.Vehicle;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.Editor
{
    public static class UiM9Menus
    {
        const string CsvPath = "Assets/_Project/Localization/strings.csv";
        const string TablePath = "Assets/_Project/Localization/SO_Strings_Default.asset";
        const string CreditsPath = "Assets/_Project/Data/UI/SO_Credits.asset";
        const string TutorialPath = "Assets/_Project/Data/UI/SO_Tutorial_FirstRun.asset";
        const string CosmeticPath = "Assets/_Project/Data/Vehicles/SO_CosmeticCatalog.asset";

        [MenuItem("Tools/AutoSim/UI/Build All UI Prefabs", priority = 10)]
        public static void BuildAll()
        {
            AutoSimEditorPaths.EnsureFolder("Assets/_Project/Prefabs/UI");
            AutoSimEditorPaths.EnsureFolder("Assets/_Project/Localization");
            AutoSimEditorPaths.EnsureFolder("Assets/_Project/Data/UI");
            GenerateTables();
            BuildCredits();
            BuildTutorial();
            BuildCosmetics();
            EnsureScreen("PFB_UI_MainMenu", "ui_drive", typeof(MainMenuPanel));
            EnsureScreen("PFB_UI_Settings", "ui_settings", typeof(SettingsPanel));
            EnsureScreen("PFB_UI_Garage", "ui_garage", typeof(GaragePanel));
            EnsureScreen("PFB_UI_DailySummary", "ui_daily", typeof(EndOfDaySummaryPanel));
            EnsureScreen("PFB_UI_Credits", "ui_credits", typeof(CreditsScreen));
            EnsureScreen("PFB_UI_Loading", "tip_01", typeof(LoadingScreen));
            EnsureScreen("PFB_UI_Tutorial", "tut_accel_title", typeof(TutorialOverlay));
            EnsureScreen("PFB_UI_PhotoMode", "ui_photo", typeof(PhotoModeController));
            BuildDrivingHud();
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] UI prefabs ensured, one canvas each (UNVERIFIED). Existing prefabs were left in place.");
        }

        [MenuItem("Tools/AutoSim/UI/Generate Localization Tables From CSV", priority = 11)]
        public static void GenerateTables()
        {
            AutoSimEditorPaths.EnsureFolder("Assets/_Project/Localization");
            var table = AutoSimEditorPaths.LoadOrCreateAsset<StringTable>(TablePath);
            table.Entries = ParseCsv(CsvPath);
            EditorUtility.SetDirty(table);
            AssetDatabase.SaveAssets();
            Debug.Log($"[AutoSim] String table {table.Entries.Length} keys from CSV (UNVERIFIED).");
        }

        [MenuItem("Tools/AutoSim/UI/Validate Localization", priority = 12)]
        public static void ValidateLocalization()
        {
            GenerateTables();
            var table = AssetDatabase.LoadAssetAtPath<StringTable>(TablePath);
            var report = new StringBuilder();
            int issues = 0;
            var keys = new HashSet<string>();
            if (table == null || table.Entries == null)
            {
                report.AppendLine("Missing string table.");
                issues++;
            }
            else
            {
                for (int i = 0; i < table.Entries.Length; i++)
                {
                    StringEntry entry = table.Entries[i];
                    if (string.IsNullOrEmpty(entry.Key) || string.IsNullOrEmpty(entry.En) || string.IsNullOrEmpty(entry.Hi))
                    {
                        report.AppendLine("Empty EN or HI: " + entry.Key);
                        issues++;
                    }

                    if (!keys.Add(entry.Key))
                    {
                        report.AppendLine("Duplicate key: " + entry.Key);
                        issues++;
                    }
                }
            }

            string scripts = Path.Combine(Directory.GetCurrentDirectory(), "Assets/_Project/Scripts");
            foreach (string file in Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories))
            {
                string text = File.ReadAllText(file);
                CollectKeys(text, "ui_", keys, report, ref issues, file);
                CollectKeys(text, "tip_", keys, report, ref issues, file);
                CollectKeys(text, "tut_", keys, report, ref issues, file);
                CollectKeys(text, "dlg_", keys, report, ref issues, file);
                CollectKeys(text, "weather_", keys, report, ref issues, file);
                CollectKeys(text, "decal_", keys, report, ref issues, file);
            }

            report.Insert(0, issues == 0 ? "[AutoSim] Localization OK.\n" : "[AutoSim] Localization issues: " + issues + "\n");
            Debug.Log(report.ToString());
        }

        [MenuItem("Tools/AutoSim/UI/Audit M9", priority = 13)]
        public static void Audit()
        {
            var report = new StringBuilder();
            report.AppendLine("[AutoSim] M9 static self-audit");
            int issues = 0;
            string ui = Path.Combine(Directory.GetCurrentDirectory(), "Assets/_Project/Scripts/UI");
            foreach (string file in Directory.GetFiles(ui, "*.cs"))
            {
                foreach (string line in File.ReadAllLines(file))
                {
                    string trimmed = line.TrimStart();
                    if (trimmed.StartsWith("//"))
                        continue;
                    if (trimmed.Contains("MissionManager") || trimmed.Contains("AutoSim.Traffic") ||
                        trimmed.Contains("Wallet ") || trimmed.Contains("Wallet>") || trimmed.Contains(".Wallet"))
                    {
                        report.AppendLine(Path.GetFileName(file) + ": " + trimmed);
                        issues++;
                    }
                }
            }

            report.AppendLine(issues == 0 ? "UI scripts do not reference MissionManager, Wallet, or Traffic." : issues + " hit(s).");
            Debug.Log(report.ToString());
        }

        [MenuItem("Tools/AutoSim/UI/Wire M9 On Open Scene", priority = 14)]
        public static void WireOpenScene()
        {
            BuildAll();
            var negotiation = AutoSimEditorPaths.LoadOrCreateAsset<NegotiationSnapshotChannel>("Assets/_Project/Data/Events/EVT_Mission_Negotiation.asset");
            var commands = AutoSimEditorPaths.LoadOrCreateAsset<NegotiationCommandChannel>("Assets/_Project/Data/Events/EVT_UI_NegotiationCommand.asset");
            var dialogue = AutoSimEditorPaths.LoadOrCreateAsset<StringEventChannel>("Assets/_Project/Data/Events/EVT_UI_Dialogue.asset");
            var buy = AutoSimEditorPaths.LoadOrCreateAsset<StringEventChannel>("Assets/_Project/Data/Events/EVT_UI_BuyUpgrade.asset");
            var repair = AutoSimEditorPaths.LoadOrCreateAsset<VoidEventChannel>("Assets/_Project/Data/Events/EVT_UI_Repair.asset");
            var refuel = AutoSimEditorPaths.LoadOrCreateAsset<VoidEventChannel>("Assets/_Project/Data/Events/EVT_UI_Refuel.asset");
            var cosmetic = AutoSimEditorPaths.LoadOrCreateAsset<VoidEventChannel>("Assets/_Project/Data/Events/EVT_Vehicle_CosmeticChanged.asset");
            var table = AssetDatabase.LoadAssetAtPath<StringTable>(TablePath);
            var tutorial = AssetDatabase.LoadAssetAtPath<TutorialSequence>(TutorialPath);

            SetOn<AutoSim.Missions.MissionManager>("_negotiationChannel", negotiation);
            SetOn<AutoSim.Missions.MissionManager>("_negotiationCommands", commands);
            SetOn<AutoSim.Missions.MissionManager>("_dialogueChannel", dialogue);
            SetOn<AutoSim.Economy.EconomyDirector>("_buyUpgrade", buy);
            SetOn<AutoSim.Economy.EconomyDirector>("_repairRequested", repair);
            SetOn<AutoSim.Economy.EconomyDirector>("_refuelRequested", refuel);
            SetOn<NegotiationCard>("_snapshots", negotiation);
            SetOn<NegotiationCard>("_commands", commands);
            SetOn<SubtitleBar>("_dialogue", dialogue);
            SetOn<LocalizationService>("_table", table);
            SetOn<TutorialService>("_sequence", tutorial);
            SetOn<VehicleCosmeticApplier>("_cosmeticChanged", cosmetic);
            SetOn<GaragePanel>("_cosmeticChanged", cosmetic);
            SetOn<GaragePanel>("_repairRequested", repair);
            SetOn<GaragePanel>("_refuelRequested", refuel);
            SetOn<GaragePanel>("_buyUpgrade", buy);

            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] M9 channels wired on the open scene (UNVERIFIED). Save the scene.");
        }

        static void BuildDrivingHud()
        {
            const string path = "Assets/_Project/Prefabs/UI/PFB_UI_DrivingHud.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                if (existing.GetComponent<NegotiationCard>() != null)
                    return;
                GameObject contents = PrefabUtility.LoadPrefabContents(path);
                AddOfferCard(contents);
                PrefabUtility.SaveAsPrefabAsset(contents, path);
                PrefabUtility.UnloadPrefabContents(contents);
                return;
            }

            var root = new GameObject("PFB_UI_DrivingHud");
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            root.AddComponent<GraphicRaycaster>();
            root.AddComponent<RatingStars>();
            root.AddComponent<WeatherTimeWidget>();
            root.AddComponent<RadioHudButton>();
            root.AddComponent<MinimapView>();
            root.AddComponent<SubtitleBar>();
            AddOfferCard(root);

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        static void AddOfferCard(GameObject root)
        {
            var card = root.GetComponent<NegotiationCard>() ?? root.AddComponent<NegotiationCard>();
            var panel = CreateUiObject("OfferCard", root.transform, new Vector2(0f, 160f), new Vector2(640f, 280f));
            var panelImage = panel.AddComponent<Image>();
            panelImage.sprite = UiSprite();
            panelImage.color = new Color(0f, 0f, 0f, 0.55f);
            var body = CreateUiObject("Body", panel.transform, new Vector2(0f, 40f), new Vector2(600f, 140f));
            var bodyText = body.AddComponent<Text>();
            bodyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            bodyText.alignment = TextAnchor.MiddleCenter;
            bodyText.color = Color.white;
            var portrait = CreateUiObject("Portrait", panel.transform, new Vector2(-240f, 40f), new Vector2(72f, 72f));
            var portraitImage = portrait.AddComponent<Image>();
            portraitImage.sprite = UiSprite();
            portraitImage.color = new Color(0.4f, 0.35f, 0.25f);

            var cardSo = new SerializedObject(card);
            cardSo.FindProperty("_root").objectReferenceValue = panel;
            cardSo.FindProperty("_body").objectReferenceValue = bodyText;
            cardSo.FindProperty("_portrait").objectReferenceValue = portraitImage;
            cardSo.ApplyModifiedPropertiesWithoutUndo();

            AddCommandButton(panel.transform, card, "Accept", "ui_accept", new Vector2(-240f, -90f), nameof(NegotiationCard.OnClickAccept));
            AddCommandButton(panel.transform, card, "Counter15", "ui_counter15", new Vector2(-80f, -90f), nameof(NegotiationCard.OnClickCounter15));
            AddCommandButton(panel.transform, card, "Counter30", "ui_counter30", new Vector2(80f, -90f), nameof(NegotiationCard.OnClickCounter30));
            AddCommandButton(panel.transform, card, "Meter", "ui_meter", new Vector2(200f, -40f), nameof(NegotiationCard.OnClickInsistMeter));
            AddCommandButton(panel.transform, card, "Decline", "ui_decline", new Vector2(240f, -90f), nameof(NegotiationCard.OnClickDecline));
        }

        static void MenuButton(Transform parent, MainMenuPanel menu, string name, string key, Vector2 position, string method)
        {
            var go = CreateUiObject(name, parent, position, new Vector2(360f, 56f));
            var image = go.AddComponent<Image>();
            image.sprite = UiSprite();
            image.color = new Color(0.12f, 0.18f, 0.16f, 0.95f);
            var button = go.AddComponent<Button>();
            var labelGo = CreateUiObject("Label", go.transform, Vector2.zero, new Vector2(340f, 48f));
            labelGo.AddComponent<TextMeshProUGUI>();
            var label = labelGo.AddComponent<LocalizedLabel>();
            var so = new SerializedObject(label);
            so.FindProperty("_key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
            var target = typeof(MainMenuPanel).GetMethod(method);
            if (target == null)
                return;
            var action = (UnityEngine.Events.UnityAction)System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), menu, target);
            UnityEventTools.AddPersistentListener(button.onClick, action);
        }

        static void AddCommandButton(Transform parent, NegotiationCard card, string name, string key, Vector2 position, string method)
        {
            var go = CreateUiObject(name, parent, position, new Vector2(140f, 48f));
            var image = go.AddComponent<Image>();
            image.sprite = UiSprite();
            image.color = new Color(0.15f, 0.2f, 0.28f, 0.95f);
            var button = go.AddComponent<Button>();
            var labelGo = CreateUiObject("Label", go.transform, Vector2.zero, new Vector2(130f, 40f));
            labelGo.AddComponent<TextMeshProUGUI>();
            var label = labelGo.AddComponent<LocalizedLabel>();
            var so = new SerializedObject(label);
            so.FindProperty("_key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
            var target = typeof(NegotiationCard).GetMethod(method);
            if (target != null)
            {
                var action = (UnityEngine.Events.UnityAction)System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), card, target);
                UnityEditor.Events.UnityEventTools.AddPersistentListener(button.onClick, action);
            }
        }

        static Sprite UiSprite() => AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        static GameObject CreateUiObject(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return go;
        }

        static void EnsureScreen(string prefabName, string titleKey, System.Type behaviour)
        {
            string path = "Assets/_Project/Prefabs/UI/" + prefabName + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                return;

            var root = new GameObject(prefabName);
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            root.AddComponent<GraphicRaycaster>();
            if (root.GetComponent(behaviour) == null)
                root.AddComponent(behaviour);

            var title = new GameObject("Title");
            title.transform.SetParent(root.transform, false);
            var rect = title.AddComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(0f, 420f);
            rect.sizeDelta = new Vector2(800f, 80f);
            title.AddComponent<TextMeshProUGUI>();
            var label = title.AddComponent<LocalizedLabel>();
            var so = new SerializedObject(label);
            so.FindProperty("_key").stringValue = titleKey;
            so.ApplyModifiedPropertiesWithoutUndo();
            if (behaviour == typeof(MainMenuPanel))
            {
                var menu = root.GetComponent<MainMenuPanel>();
                MenuButton(root.transform, menu, "Drive", "ui_drive", new Vector2(0f, 80f), nameof(MainMenuPanel.OnClickPlay));
                MenuButton(root.transform, menu, "Garage", "ui_garage", new Vector2(0f, 10f), nameof(MainMenuPanel.OnClickGarage));
                MenuButton(root.transform, menu, "Settings", "ui_settings", new Vector2(0f, -60f), nameof(MainMenuPanel.OnClickSettings));
                MenuButton(root.transform, menu, "Daily", "ui_daily", new Vector2(0f, -130f), nameof(MainMenuPanel.OnClickDailySummary));
                MenuButton(root.transform, menu, "Credits", "ui_credits", new Vector2(0f, -200f), nameof(MainMenuPanel.OnClickCredits));
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        static void BuildTutorial()
        {
            string folder = "Assets/_Project/Data/UI/Tutorial";
            AutoSimEditorPaths.EnsureFolder(folder);
            var sequence = AutoSimEditorPaths.LoadOrCreateAsset<TutorialSequence>(TutorialPath);
            sequence.Steps = new[]
            {
                Step(folder, "accelerate", TutorialStepKind.Accelerate, "tut_accel_title", "tut_accel_body"),
                Step(folder, "brake", TutorialStepKind.Brake, "tut_brake_title", "tut_brake_body"),
                Step(folder, "steer", TutorialStepKind.Steer, "tut_steer_title", "tut_steer_body"),
                Step(folder, "horn", TutorialStepKind.Horn, "tut_horn_title", "tut_horn_body"),
                Step(folder, "camera", TutorialStepKind.Camera, "tut_cam_title", "tut_cam_body"),
                Step(folder, "accept", TutorialStepKind.AcceptRide, "tut_offer_title", "tut_offer_body"),
                Step(folder, "board", TutorialStepKind.Board, "tut_board_title", "tut_board_body"),
                Step(folder, "drop", TutorialStepKind.Dropoff, "tut_drop_title", "tut_drop_body"),
                Step(folder, "refuel", TutorialStepKind.Refuel, "tut_fuel_title", "tut_fuel_body"),
                Step(folder, "garage", TutorialStepKind.Garage, "tut_garage_title", "tut_garage_body")
            };
            EditorUtility.SetDirty(sequence);
        }

        static TutorialStep Step(string folder, string id, TutorialStepKind kind, string title, string body)
        {
            var step = AutoSimEditorPaths.LoadOrCreateAsset<TutorialStep>(folder + "/SO_Tutorial_" + id + ".asset");
            step.Id = id;
            step.Kind = kind;
            step.TitleKey = title;
            step.BodyKey = body;
            EditorUtility.SetDirty(step);
            return step;
        }

        static void BuildCosmetics()
        {
            var plain = AutoSimEditorPaths.LoadOrCreateAsset<DecalSet>("Assets/_Project/Data/Vehicles/SO_Decal_Plain.asset");
            plain.Id = "plain";
            plain.DisplayNameKey = "decal_plain";
            var stripe = AutoSimEditorPaths.LoadOrCreateAsset<DecalSet>("Assets/_Project/Data/Vehicles/SO_Decal_Stripe.asset");
            stripe.Id = "stripe";
            stripe.DisplayNameKey = "decal_stripe";
            var catalog = AutoSimEditorPaths.LoadOrCreateAsset<CosmeticCatalog>(CosmeticPath);
            catalog.Decals = new[] { plain, stripe };
            EditorUtility.SetDirty(plain);
            EditorUtility.SetDirty(stripe);
            EditorUtility.SetDirty(catalog);
        }

        static void BuildCredits()
        {
            AutoSimEditorPaths.EnsureFolder("Assets/_Project/Data/UI");
            var catalog = AutoSimEditorPaths.LoadOrCreateAsset<CreditsCatalog>(CreditsPath);
            string root = Path.Combine(Directory.GetCurrentDirectory(), "Assets/ThirdParty");
            var entries = new List<CreditsEntry>();
            if (Directory.Exists(root))
            {
                foreach (string dir in Directory.GetDirectories(root))
                {
                    string license = Path.Combine(dir, "LICENSE");
                    if (!File.Exists(license))
                        license = Path.Combine(dir, "LICENSE.txt");
                    if (!File.Exists(license))
                        continue;
                    entries.Add(new CreditsEntry
                    {
                        Package = Path.GetFileName(dir),
                        Body = File.ReadAllText(license)
                    });
                }
            }

            catalog.Entries = entries.ToArray();
            EditorUtility.SetDirty(catalog);
        }

        static void SetOn<T>(string property, Object value) where T : Object
        {
            var targets = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < targets.Length; i++)
            {
                var so = new SerializedObject(targets[i]);
                SerializedProperty prop = so.FindProperty(property);
                if (prop == null)
                    continue;
                prop.objectReferenceValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        static StringEntry[] ParseCsv(string assetPath)
        {
            string full = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
            if (!File.Exists(full))
                return System.Array.Empty<StringEntry>();
            string[] lines = File.ReadAllLines(full);
            var list = new List<StringEntry>();
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;
                string[] fields = SplitCsv(lines[i]);
                if (fields.Length < 3)
                    continue;
                list.Add(new StringEntry { Key = fields[0], En = fields[1], Hi = fields[2] });
            }

            return list.ToArray();
        }

        static string[] SplitCsv(string line)
        {
            var fields = new List<string>();
            var current = new StringBuilder();
            bool quoted = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    quoted = !quoted;
                    continue;
                }

                if (c == ',' && !quoted)
                {
                    fields.Add(current.ToString());
                    current.Clear();
                    continue;
                }

                current.Append(c);
            }

            fields.Add(current.ToString());
            return fields.ToArray();
        }

        static void CollectKeys(string text, string prefix, HashSet<string> known, StringBuilder report, ref int issues, string file)
        {
            int idx = 0;
            string needle = "\"" + prefix;
            while ((idx = text.IndexOf(needle, idx, System.StringComparison.Ordinal)) >= 0)
            {
                int start = idx + 1;
                int end = text.IndexOf('"', start);
                if (end < 0)
                    break;
                string key = text.Substring(start, end - start);
                if (key.Length <= prefix.Length)
                    continue;
                if (!known.Contains(key))
                {
                    report.AppendLine("Missing key " + key + " in " + Path.GetFileName(file));
                    issues++;
                    known.Add(key);
                }

                idx = end + 1;
            }
        }
    }
}
