using AutoSim.Core.Events;
using AutoSim.Pedestrians;
using AutoSim.Traffic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace AutoSim.Editor
{
    public static class PedestrianSetupMenus
    {
        const string PrefabPedestrians = AutoSimEditorPaths.Root + "/Prefabs/Pedestrians";
        const string DataPedestrians = AutoSimEditorPaths.Root + "/Data/Pedestrians";
        const string PedPrefab = PrefabPedestrians + "/PFB_Pedestrian_Placeholder.prefab";
        const string CowPrefab = PrefabPedestrians + "/PFB_Pedestrian_Cow.prefab";
        const string HailEvent = AutoSimEditorPaths.DataEvents + "/EVT_Pedestrian_PassengerHail.asset";
        const string CrossingState = AutoSimEditorPaths.DataEvents + "/SO_Traffic_CrossingSignalState.asset";

        [MenuItem("Tools/AutoSim/Pedestrians/Create Event Assets")]
        public static void CreateEventAssets()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.EnsureFolder(DataPedestrians);

            PassengerHailEventChannel hail =
                AutoSimEditorPaths.LoadOrCreateAsset<PassengerHailEventChannel>(HailEvent);
            CrossingSignalState crossing =
                AutoSimEditorPaths.LoadOrCreateAsset<CrossingSignalState>(CrossingState);
            crossing.IsPedestrianWalk = true;
            EditorUtility.SetDirty(crossing);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = hail;
            Debug.Log(
                "[AutoSim][UNVERIFIED] Created EVT_Pedestrian_PassengerHail + SO_Traffic_CrossingSignalState.\n" +
                "M4 TrafficSignal should set CrossingSignalState.IsPedestrianWalk.");
        }

        [MenuItem("Tools/AutoSim/Pedestrians/Create Placeholder Prefabs")]
        public static void CreatePlaceholderPrefabs()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            AutoSimEditorPaths.EnsureFolder(PrefabPedestrians);
            CreateEventAssets();

            PassengerHailEventChannel hail =
                AssetDatabase.LoadAssetAtPath<PassengerHailEventChannel>(HailEvent);
            CrossingSignalState crossing =
                AssetDatabase.LoadAssetAtPath<CrossingSignalState>(CrossingState);

            GameObject ped = BuildCapsuleAgent("PFB_Pedestrian_Placeholder", new Color(0.85f, 0.7f, 0.45f));
            PedestrianAgent agent = ped.AddComponent<PedestrianAgent>();
            agent.Configure(hail, crossing, null);
            GameObject pedPrefab = PrefabUtility.SaveAsPrefabAsset(ped, PedPrefab);
            Object.DestroyImmediate(ped);

            GameObject cow = BuildCapsuleAgent("PFB_Pedestrian_Cow", new Color(0.55f, 0.4f, 0.25f), 0.55f, 0.9f);
            cow.AddComponent<CowAgent>();
            GameObject cowPrefabAsset = PrefabUtility.SaveAsPrefabAsset(cow, CowPrefab);
            Object.DestroyImmediate(cow);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = pedPrefab;
            Debug.Log(
                "[AutoSim][UNVERIFIED] Pedestrian + Cow prefabs saved under Prefabs/Pedestrians.\n" +
                "Requires NavMesh bake before Play. Verify: " + PedPrefab + " , " + CowPrefab);
        }

        [MenuItem("Tools/AutoSim/Pedestrians/Place Spawner + Cow In Open Scene")]
        public static void PlaceSpawnerAndCow()
        {
            AutoSimEditorPaths.EnsureProjectFolders();
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PedPrefab) == null)
                CreatePlaceholderPrefabs();

            PassengerHailEventChannel hail =
                AutoSimEditorPaths.LoadOrCreateAsset<PassengerHailEventChannel>(HailEvent);
            CrossingSignalState crossing =
                AutoSimEditorPaths.LoadOrCreateAsset<CrossingSignalState>(CrossingState);

            Transform player = FindPlayerTransform();
            GameObject pedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PedPrefab);
            GameObject cowPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CowPrefab);

            PedestrianSpawner existing = Object.FindFirstObjectByType<PedestrianSpawner>();
            GameObject spawnerGo = existing != null ? existing.gameObject : new GameObject("PedestrianSpawner");
            if (existing == null)
                Undo.RegisterCreatedObjectUndo(spawnerGo, "Create PedestrianSpawner");

            PedestrianSpawner spawner = spawnerGo.GetComponent<PedestrianSpawner>()
                                       ?? spawnerGo.AddComponent<PedestrianSpawner>();

            // Sidewalk ring anchors around origin / player.
            Transform anchorsRoot = spawnerGo.transform.Find("SpawnAnchors");
            if (anchorsRoot == null)
            {
                var ar = new GameObject("SpawnAnchors");
                Undo.RegisterCreatedObjectUndo(ar, "SpawnAnchors");
                ar.transform.SetParent(spawnerGo.transform, false);
                anchorsRoot = ar.transform;
                Transform[] anchors = new Transform[8];
                for (int i = 0; i < 8; i++)
                {
                    float ang = i * Mathf.PI * 0.25f;
                    var a = new GameObject($"Anchor_{i}");
                    a.transform.SetParent(anchorsRoot, false);
                    a.transform.position = new Vector3(Mathf.Cos(ang) * 18f, 0f, Mathf.Sin(ang) * 18f);
                    anchors[i] = a.transform;
                }

                spawner.SetSpawnAnchors(anchors);
            }

            var spawnerSo = new SerializedObject(spawner);
            spawnerSo.FindProperty("_player").objectReferenceValue = player;
            spawnerSo.FindProperty("_pedestrianPrefab").objectReferenceValue = pedPrefab;
            spawnerSo.FindProperty("_hailChannel").objectReferenceValue = hail;
            spawnerSo.FindProperty("_crossingSignal").objectReferenceValue = crossing;
            spawnerSo.FindProperty("_maxPooled").intValue = PedestrianBudget.MaxPooledAgents;
            spawnerSo.FindProperty("_spawnRadius").floatValue = PedestrianBudget.SpawnRadiusMeters;
            spawnerSo.FindProperty("_despawnRadius").floatValue = PedestrianBudget.DespawnRadiusMeters;
            spawnerSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(spawner);

            // Hail logger
            if (Object.FindFirstObjectByType<PassengerHailEventLogger>() == null)
            {
                var loggerGo = new GameObject("PassengerHailEventLogger");
                Undo.RegisterCreatedObjectUndo(loggerGo, "Hail Logger");
                loggerGo.AddComponent<PassengerHailEventLogger>().Configure(hail);
            }

            // Stub signal driver until M4 TrafficSignal writes CrossingSignalState.
            CrossingSignalStubDriver stub = Object.FindFirstObjectByType<CrossingSignalStubDriver>();
            if (stub == null)
            {
                var stubGo = new GameObject("CrossingSignalStubDriver");
                Undo.RegisterCreatedObjectUndo(stubGo, "Crossing Stub");
                stub = stubGo.AddComponent<CrossingSignalStubDriver>();
            }

            // Prefer real TrafficSignal publisher when present; stub only if none in scene.
            TrafficSignal[] signals =
                Object.FindObjectsByType<TrafficSignal>(FindObjectsSortMode.None);
            if (signals != null && signals.Length > 0)
            {
                for (int i = 0; i < signals.Length; i++)
                {
                    signals[i].SetPedestrianCrossingState(crossing);
                    EditorUtility.SetDirty(signals[i]);
                }

                if (stub != null)
                    stub.enabled = false;
            }
            else
            {
                stub.Configure(crossing);
                stub.enabled = true;
                EditorUtility.SetDirty(stub);
            }

            // One cow
            CowAgent cow = Object.FindFirstObjectByType<CowAgent>();
            if (cow == null && cowPrefab != null)
            {
                GameObject cowInstance = (GameObject)PrefabUtility.InstantiatePrefab(cowPrefab);
                Undo.RegisterCreatedObjectUndo(cowInstance, "Place Cow");
                cowInstance.name = "Cow";
                cowInstance.transform.position = new Vector3(6f, 0f, 4f);
                cow = cowInstance.GetComponent<CowAgent>();
                cow?.WarpHome(cowInstance.transform.position);
            }

            // Optional crossing volume near origin
            if (Object.FindFirstObjectByType<PedestrianCrossingTrigger>() == null)
            {
                var cross = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cross.name = "PedestrianCrossing";
                Object.DestroyImmediate(cross.GetComponent<MeshRenderer>());
                cross.transform.position = new Vector3(0f, 0.5f, 0f);
                cross.transform.localScale = new Vector3(4f, 1f, 2f);
                Collider col = cross.GetComponent<Collider>();
                col.isTrigger = true;
                var far = new GameObject("FarSide");
                far.transform.SetParent(cross.transform, false);
                far.transform.position = new Vector3(0f, 0f, 6f);
                PedestrianCrossingTrigger trigger = cross.AddComponent<PedestrianCrossingTrigger>();
                SerializedObject so = new SerializedObject(trigger);
                so.FindProperty("_farSide").objectReferenceValue = far.transform;
                so.ApplyModifiedPropertiesWithoutUndo();
                Undo.RegisterCreatedObjectUndo(cross, "Crossing");
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Selection.activeGameObject = spawnerGo;
            Debug.Log(
                "[AutoSim][UNVERIFIED] PedestrianSpawner + Cow + Crossing placed in open scene.\n" +
                "Verify: bake NavMesh, assign player if missing, Play — max 30 peds, hail logs on BeginHail.");
        }

        static Transform FindPlayerTransform()
        {
            AutoSim.Vehicle.AutoRickshawController auto =
                Object.FindFirstObjectByType<AutoSim.Vehicle.AutoRickshawController>();
            if (auto != null)
                return auto.transform;

            GameObject tagged = GameObject.FindGameObjectWithTag("Player");
            return tagged != null ? tagged.transform : null;
        }

        static GameObject BuildCapsuleAgent(string name, Color color, float radius = 0.3f, float height = 1.6f)
        {
            var root = new GameObject(name);
            CapsuleCollider capsule = root.AddComponent<CapsuleCollider>();
            capsule.height = height;
            capsule.radius = radius;
            capsule.center = new Vector3(0f, height * 0.5f, 0f);

            var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Visual";
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            visual.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            MeshRenderer mr = visual.GetComponent<MeshRenderer>();
            mr.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")
                                             ?? Shader.Find("Standard"))
            {
                color = color
            };

            NavMeshAgent agent = root.AddComponent<NavMeshAgent>();
            agent.radius = radius;
            agent.height = height;
            agent.baseOffset = 0f;
            return root;
        }
    }
}
