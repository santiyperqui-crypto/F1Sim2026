using System.Collections.Generic;
using F1Sim.AI;
using F1Sim.Cameras;
using F1Sim.Car;
using F1Sim.Controls;
using F1Sim.Race;
using F1Sim.Season;
using F1Sim.Track;
using F1Sim.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace F1Sim.Editor
{
    public static class PrototypeSceneBuilder
    {
        private const string Root = "Assets/F1Sim2026";
        private const string SetupPath = Root + "/DefaultCarSetup.asset";

        [MenuItem("F1Sim/Build Prototype Scene")]
        public static void Build()
        {
            EnsureFolders();
            CarSetup setup = LoadOrCreateSetup();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateGround();
            TrackDefinition track = CreateTrack();
            List<CarController> cars = CreateCars(setup, track);
            RaceManager race = CreateRaceManager(track, cars);
            CreateCamera(cars[0]);
            CreateHud(race, cars[0]);

            EditorSceneManager.SaveScene(scene, Root + "/Prototype.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("F1Sim prototype scene created at " + Root + "/Prototype.unity");
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder(Root))
            {
                AssetDatabase.CreateFolder("Assets", "F1Sim2026");
            }

            if (!AssetDatabase.IsValidFolder(Root + "/Materials"))
            {
                AssetDatabase.CreateFolder(Root, "Materials");
            }
        }

        private static CarSetup LoadOrCreateSetup()
        {
            CarSetup setup = AssetDatabase.LoadAssetAtPath<CarSetup>(SetupPath);
            if (setup != null)
            {
                return setup;
            }

            setup = ScriptableObject.CreateInstance<CarSetup>();
            setup.name = "DefaultCarSetup";
            AssetDatabase.CreateAsset(setup, SetupPath);
            return setup;
        }

        private static void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.03f, 0f);
            ground.transform.localScale = new Vector3(40f, 1f, 40f);
            ground.GetComponent<Renderer>().sharedMaterial = LoadOrCreateMaterial("Ground.mat", new Color(0.16f, 0.28f, 0.16f));
        }

        private static TrackDefinition CreateTrack()
        {
            GameObject root = new GameObject("Track");
            const int count = 20;
            const float radiusX = 90f;
            const float radiusZ = 55f;
            Transform[] waypoints = new Transform[count];
            Material roadMaterial = LoadOrCreateMaterial("Road.mat", new Color(0.12f, 0.12f, 0.14f));

            for (int i = 0; i < count; i++)
            {
                float angle = i / (float)count * Mathf.PI * 2f;
                Vector3 position = new Vector3(Mathf.Sin(angle) * radiusX, 0.15f, Mathf.Cos(angle) * radiusZ);
                GameObject waypoint = new GameObject("Waypoint_" + i.ToString("00"));
                waypoint.transform.SetParent(root.transform, true);
                waypoint.transform.position = position;
                waypoints[i] = waypoint.transform;
            }

            for (int i = 0; i < count; i++)
            {
                Vector3 from = waypoints[i].position;
                Vector3 to = waypoints[(i + 1) % count].position;
                Vector3 direction = to - from;
                GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
                segment.name = "Road_" + i.ToString("00");
                segment.transform.SetParent(root.transform, true);
                segment.transform.position = (from + to) * 0.5f + Vector3.down * 0.05f;
                segment.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
                segment.transform.localScale = new Vector3(11f, 0.12f, direction.magnitude + 1.5f);
                segment.GetComponent<Renderer>().sharedMaterial = roadMaterial;
            }

            float lapLength = 0f;
            for (int i = 0; i < count; i++)
            {
                lapLength += Vector3.Distance(waypoints[i].position, waypoints[(i + 1) % count].position);
            }

            TrackDefinition definition = root.AddComponent<TrackDefinition>();
            SerializedObject serialized = new SerializedObject(definition);
            serialized.FindProperty("TrackName").stringValue = "Circuito Aurora";
            SerializedProperty points = serialized.FindProperty("Waypoints");
            points.arraySize = waypoints.Length;
            for (int i = 0; i < waypoints.Length; i++)
            {
                points.GetArrayElementAtIndex(i).objectReferenceValue = waypoints[i];
            }

            serialized.FindProperty("WaypointSpacing").floatValue = Vector3.Distance(waypoints[0].position, waypoints[1].position);
            serialized.FindProperty("LapLengthMeters").floatValue = lapLength;
            serialized.FindProperty("SectorCount").intValue = 3;
            serialized.ApplyModifiedProperties();
            return definition;
        }

        private static List<CarController> CreateCars(CarSetup setup, TrackDefinition track)
        {
            List<CarController> cars = new List<CarController>();
            Vector3 start = track.Waypoints[0].position;
            Vector3 direction = (track.Waypoints[1].position - start).normalized;
            Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);
            Vector3 right = rotation * Vector3.right;
            const int carCount = 6;

            for (int i = 0; i < carCount; i++)
            {
                TeamInfo team = SeasonData.Teams[i % SeasonData.Teams.Length];
                string driverName = i == 0 ? "Tú" : (i % 2 == 0 ? team.DriverOne : team.DriverTwo);
                Vector3 position = start - direction * (5f + i * 5.5f) + right * ((i % 2 == 0 ? -2.2f : 2.2f));
                position.y = 0.35f;

                GameObject carObject = new GameObject("Car_" + i.ToString("00"));
                carObject.transform.SetPositionAndRotation(position, rotation);

                Rigidbody body = carObject.AddComponent<Rigidbody>();
                body.mass = setup.Mass;

                BoxCollider collider = carObject.AddComponent<BoxCollider>();
                collider.size = new Vector3(1.9f, 0.5f, 5.2f);

                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
                visual.name = "Body";
                visual.transform.SetParent(carObject.transform, false);
                visual.transform.localScale = new Vector3(1.9f, 0.45f, 5.2f);
                Object.DestroyImmediate(visual.GetComponent<Collider>());
                visual.GetComponent<Renderer>().sharedMaterial = LoadOrCreateMaterial("Car_" + i.ToString("00") + ".mat", team.Color);

                CarController controller = carObject.AddComponent<CarController>();
                SerializedObject carSerialized = new SerializedObject(controller);
                carSerialized.FindProperty("setup").objectReferenceValue = setup;
                carSerialized.FindProperty("driverName").stringValue = driverName;
                carSerialized.FindProperty("carNumber").intValue = i + 1;
                carSerialized.ApplyModifiedProperties();

                if (i == 0)
                {
                    PlayerInput input = carObject.AddComponent<PlayerInput>();
                    SerializedObject inputSerialized = new SerializedObject(input);
                    inputSerialized.FindProperty("target").objectReferenceValue = controller;
                    inputSerialized.ApplyModifiedProperties();
                }
                else
                {
                    AIDriver ai = carObject.AddComponent<AIDriver>();
                    SerializedObject aiSerialized = new SerializedObject(ai);
                    aiSerialized.FindProperty("track").objectReferenceValue = track;
                    aiSerialized.FindProperty("aggression").floatValue = 0.86f + i * 0.015f;
                    aiSerialized.FindProperty("skill").floatValue = 0.82f + i * 0.02f;
                    aiSerialized.ApplyModifiedProperties();
                }

                cars.Add(controller);
            }

            return cars;
        }

        private static RaceManager CreateRaceManager(TrackDefinition track, List<CarController> cars)
        {
            GameObject managerObject = new GameObject("RaceManager");
            RaceManager manager = managerObject.AddComponent<RaceManager>();
            SerializedObject serialized = new SerializedObject(manager);
            serialized.FindProperty("track").objectReferenceValue = track;
            serialized.FindProperty("player").objectReferenceValue = cars[0];
            SerializedProperty opponents = serialized.FindProperty("opponents");
            opponents.arraySize = cars.Count - 1;
            for (int i = 1; i < cars.Count; i++)
            {
                opponents.GetArrayElementAtIndex(i - 1).objectReferenceValue = cars[i];
            }

            serialized.FindProperty("session").enumValueIndex = (int)SessionType.Race;
            serialized.FindProperty("totalLaps").intValue = 5;
            serialized.ApplyModifiedProperties();
            return manager;
        }

        private static void CreateCamera(CarController player)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = player.transform.position + new Vector3(0f, 3f, -8f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox;
            cameraObject.AddComponent<AudioListener>();

            ChaseCamera chase = cameraObject.AddComponent<ChaseCamera>();
            SerializedObject serialized = new SerializedObject(chase);
            serialized.FindProperty("target").objectReferenceValue = player;
            serialized.ApplyModifiedProperties();
        }

        private static void CreateHud(RaceManager race, CarController player)
        {
            GameObject hudObject = new GameObject("RaceHUD");
            RaceHud hud = hudObject.AddComponent<RaceHud>();
            SerializedObject serialized = new SerializedObject(hud);
            serialized.FindProperty("player").objectReferenceValue = player;
            if (race != null)
            {
                serialized.FindProperty("race").objectReferenceValue = race;
            }

            serialized.ApplyModifiedProperties();
        }

        private static Material LoadOrCreateMaterial(string fileName, Color color)
        {
            string path = Root + "/Materials/" + fileName;
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                return material;
            }

            Shader shader = Shader.Find("Standard");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }

            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }

            if (shader == null)
            {
                shader = Shader.Find("Hidden/InternalErrorShader");
            }

            material = new Material(shader) { color = color };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
