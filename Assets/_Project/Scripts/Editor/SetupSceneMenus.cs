using AutoSim.Core.Events;
using AutoSim.Core.Services;
using AutoSim.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AutoSim.Editor
{
    /// <summary>Boot / MainMenu / Garage / Gameplay stub scenes + UI scaffolding.</summary>
    public static class SetupSceneMenus
    {
        const string MenuRoot = "Tools/AutoSim/Setup/";

        [MenuItem(MenuRoot + "Create Stub Scenes (Boot/MainMenu/Garage/Town01)", priority = 10)]
        public static void CreateStubScenes()
        {
            AutoSimEditorPaths.EnsureProjectFolders();

            CreateBootScene();
            CreateMainMenuScene();
            CreateGarageScene();
            EnsureTown01Stub();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(
                "[AutoSim] Stub scenes created/updated (UNVERIFIED).\n" +
                $"Boot: {AutoSimEditorPaths.SceneBoot}\n" +
                $"MainMenu: {AutoSimEditorPaths.SceneMainMenu}\n" +
                $"Garage: {AutoSimEditorPaths.SceneGarage}\n" +
                $"Gameplay: {AutoSimEditorPaths.Town01Scene}");
        }

        [MenuItem(MenuRoot + "Create Default UI Event Channels", priority = 20)]
        public static void CreateUiEventChannels()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.LoadOrCreateAsset<DayEndedEventChannel>(AutoSimEditorPaths.DayEndedEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<BoolEventChannel>(AutoSimEditorPaths.AtPumpEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<FloatEventChannel>(AutoSimEditorPaths.WalletChangedEventAsset);
            AutoSimEditorPaths.LoadOrCreateAsset<FloatEventChannel>(AutoSimEditorPaths.FuelChangedEventAsset);
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSim] UI/economy event channels ensured (UNVERIFIED).");
        }

        [MenuItem(MenuRoot + "Create Pause/Settings/Loading UI Prefabs", priority = 30)]
        public static void CreateUiPrefabs()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            CreateUiEventChannels();

            CreateOverlayPrefab("PFB_UI_LoadingScreen", typeof(LoadingScreen), "Loading…");
            CreateOverlayPrefab("PFB_UI_PausePanel", typeof(PausePanel), "Paused");
            CreateOverlayPrefab("PFB_UI_SettingsPanel", typeof(SettingsPanel), "Settings");
            CreateOverlayPrefab("PFB_UI_EndOfDaySummary", typeof(EndOfDaySummaryPanel), "End of Day");
            CreateOverlayPrefab("PFB_UI_TipRecoverPrompt", typeof(TipRecoverPrompt), "Tipped!");
            CreateOverlayPrefab("PFB_UI_RefuelPrompt", typeof(RefuelPrompt), "Refuel");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AutoSim] UI overlay prefabs under Prefabs/UI (UNVERIFIED).");
        }

        static void CreateBootScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(AutoSimEditorPaths.SceneBoot) != null)
            {
                Debug.Log("[AutoSim] Boot scene already exists — skipping recreate.");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var boot = new GameObject("GameBootstrap");
            boot.AddComponent<GameBootstrap>();
            boot.AddComponent<SceneFlowService>();
            boot.AddComponent<PauseService>();
            boot.AddComponent<BootServices>();

            var loadGo = CreateCanvas("LoadingScreen");
            var loading = loadGo.AddComponent<LoadingScreen>();
            var fill = CreateFillBar(loadGo.transform, "Progress");
            var label = CreateLabel(loadGo.transform, "Label", "Loading…");
            var so = new SerializedObject(loading);
            so.FindProperty("_root").objectReferenceValue = loadGo;
            so.FindProperty("_fillBar").objectReferenceValue = fill;
            so.FindProperty("_label").objectReferenceValue = label;
            so.ApplyModifiedPropertiesWithoutUndo();

            EnsureEventSystem();
            EditorSceneManager.SaveScene(scene, AutoSimEditorPaths.SceneBoot);
        }

        static void CreateMainMenuScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(AutoSimEditorPaths.SceneMainMenu) != null)
            {
                Debug.Log("[AutoSim] MainMenu scene already exists — skipping recreate.");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var canvas = CreateCanvas("MainMenu");
            canvas.AddComponent<MainMenuPanel>();
            CreateButton(canvas.transform, "Btn_Play", new Vector2(0f, 80f), "Play");
            CreateButton(canvas.transform, "Btn_Garage", new Vector2(0f, 0f), "Garage");
            CreateButton(canvas.transform, "Btn_Settings", new Vector2(0f, -80f), "Settings");
            CreateButton(canvas.transform, "Btn_Quit", new Vector2(0f, -160f), "Quit");
#if AUTOSIM_LOGS
            CreateButton(canvas.transform, "Btn_DrivingTest", new Vector2(0f, 160f), "Driving Test");
#endif
            var settingsRoot = CreateCanvas("SettingsOverlay");
            settingsRoot.AddComponent<SettingsPanel>();
            EnsureEventSystem();
            EditorSceneManager.SaveScene(scene, AutoSimEditorPaths.SceneMainMenu);
        }

        static void CreateGarageScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(AutoSimEditorPaths.SceneGarage) != null)
            {
                Debug.Log("[AutoSim] Garage scene already exists — skipping recreate.");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var systems = new GameObject("GarageSystems");
            systems.AddComponent<BootServices>();

            var canvas = CreateCanvas("GarageUI");
            var panel = canvas.AddComponent<GaragePanel>();
            Text wallet = CreateLabel(canvas.transform, "Wallet", "₹0");
            Text status = CreateLabel(canvas.transform, "Status", "Garage");
            status.rectTransform.anchoredPosition = new Vector2(0f, -40f);
            Text list = CreateLabel(canvas.transform, "UpgradeList", "Upgrades…");
            list.rectTransform.anchoredPosition = new Vector2(0f, -160f);
            list.rectTransform.sizeDelta = new Vector2(700f, 320f);
            list.alignment = TextAnchor.UpperLeft;

            var so = new SerializedObject(panel);
            so.FindProperty("_statusText").objectReferenceValue = status;
            so.FindProperty("_walletText").objectReferenceValue = wallet;
            so.FindProperty("_upgradeListText").objectReferenceValue = list;
            so.ApplyModifiedPropertiesWithoutUndo();

            CreateButton(canvas.transform, "Btn_Repair", new Vector2(-200f, -280f), "Repair");
            CreateButton(canvas.transform, "Btn_Buy", new Vector2(0f, -280f), "Buy");
            CreateButton(canvas.transform, "Btn_Back", new Vector2(200f, -280f), "Menu");
            EnsureEventSystem();
            EditorSceneManager.SaveScene(scene, AutoSimEditorPaths.SceneGarage);
        }

        static void EnsureTown01Stub()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(AutoSimEditorPaths.Town01Scene) != null)
                return;

            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.SceneGameplay);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Town01_GroundStub";
            ground.transform.localScale = new Vector3(20f, 1f, 20f);
            var systems = new GameObject("GameplaySystems");
            systems.AddComponent<BootServices>();
            systems.AddComponent<PauseService>();
            EditorSceneManager.SaveScene(scene, AutoSimEditorPaths.Town01Scene);
        }

        static void CreateOverlayPrefab(string name, System.Type componentType, string title)
        {
            string path = AutoSimEditorPaths.PrefabUi + "/" + name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                return;

            var root = CreateCanvas(name);
            root.AddComponent(componentType);
            CreateLabel(root.transform, "Title", title);
            AutoSimEditorPaths.EnsureFolder(AutoSimEditorPaths.PrefabUi);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        static GameObject CreateCanvas(string name)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            go.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            go.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920f, 1080f);
            go.AddComponent<GraphicRaycaster>();
            return go;
        }

        static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
                return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        static Text CreateLabel(Transform parent, string name, string text)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(600f, 48f);
            var label = go.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (label.font == null)
                label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = 28;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.text = text;
            return label;
        }

        static Image CreateFillBar(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.2f, 0.45f);
            rt.anchorMax = new Vector2(0.8f, 0.55f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.7f, 0.3f, 0.9f);
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 0f;
            return img;
        }

        static void CreateButton(Transform parent, string name, Vector2 pos, string label)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(240f, 64f);
            go.AddComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 0.85f);
            go.AddComponent<Button>();
            CreateLabel(go.transform, "Label", label);
        }
    }
}
