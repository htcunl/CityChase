using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
#endif

namespace CityChase
{
    [DefaultExecutionOrder(-900)]
    public sealed class CityChaseBootstrap : MonoBehaviour
    {
        private const string GeneratedRootName = "CityChaseGenerated";
        private const int RoadCount = 6;
        private const float BlockSize = 58f;
        private const float RoadWidth = 18f;
        private const float CityMargin = 70f;
        private const float RoadSurfaceY = 0.11f;
        private const string PedestrianModelAssetPath = "Assets/Resources/CityChase/Pedestrians/PeasantGirlWalking.fbx";
        private const string PedestrianModelResourcePath = "CityChase/Pedestrians/PeasantGirlWalking";
        private const string PedestrianAnimatorAssetPath = "Assets/Resources/CityChase/Animators/Pedestrian.controller";
        private const string PedestrianAnimatorResourcePath = "CityChase/Animators/Pedestrian";
        private static readonly string[] GeneratedRootObjectNames =
        {
            GeneratedRootName,
            "Banka Yon Oku",
            "Banka Oklar",
            "Banka Hedefi",
            nameof(CityChaseGame),
            "Actors",
            "Traffic",
            "Pedestrians",
            "Gold",
            "Crash Impact Template",
            "Player Car",
            "Police Car"
        };

        private readonly List<Vector3[]> trafficLoops = new List<Vector3[]>();
        private readonly List<Vector3[]> pedestrianLoops = new List<Vector3[]>();
        private readonly List<Material> buildingMaterials = new List<Material>();

        private float[] roadPositions;
        private float cityHalfExtent;

        private Material asphaltMaterial;
        private Material laneMaterial;
        private Material sidewalkMaterial;
        private Material grassMaterial;
        private Material goldMaterial;
        private Material pedestrianMaterial;
        private PhysicMaterial vehicleBodyMaterial;
        private RuntimeAnimatorController pedestrianAnimatorController;
        private Vector3 bankEntrancePoint;
        private Coroutine rebuildRoutine;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrap()
        {
            if (SceneManager.GetActiveScene().name != "SampleScene")
            {
                return;
            }

            if (FindAnyObjectByType<CityChaseBootstrap>() != null)
            {
                return;
            }

            new GameObject(nameof(CityChaseBootstrap)).AddComponent<CityChaseBootstrap>();
        }

        private void Awake()
        {
            if (SceneManager.GetActiveScene().name != "SampleScene")
            {
                return;
            }

            if (Application.isPlaying)
            {
                ClearGeneratedRoot();
            }
        }

        private void Start()
        {
            if (SceneManager.GetActiveScene().name != "SampleScene")
            {
                Destroy(gameObject);
                return;
            }

            RebuildCity();
        }

        public void RebuildCity()
        {
            if (Application.isPlaying)
            {
                if (rebuildRoutine != null)
                {
                    StopCoroutine(rebuildRoutine);
                }

                rebuildRoutine = StartCoroutine(RebuildCityRoutine());
                return;
            }

            ClearGeneratedRoot();
            Random.InitState(2706);
            PrepareMaterials();
            GenerateCity();
        }

        private IEnumerator RebuildCityRoutine()
        {
            ClearGeneratedRoot();
            yield return null;

            Random.InitState(2706);
            PrepareMaterials();
            GenerateCity();
            rebuildRoutine = null;
        }

        public void ClearGeneratedRoot()
        {
            GameObject[] rootObjects = SceneManager.GetActiveScene().GetRootGameObjects();
            for (int i = 0; i < rootObjects.Length; i++)
            {
                GameObject rootObject = rootObjects[i];
                if (rootObject == null || rootObject == gameObject)
                {
                    continue;
                }

                if (!IsGeneratedRootObject(rootObject))
                {
                    continue;
                }

                DestroyRootObject(rootObject);
            }
        }

        private void PrepareMaterials()
        {
            asphaltMaterial = CreateMaterial(new Color(0.15f, 0.15f, 0.17f));
            laneMaterial = CreateMaterial(new Color(0.95f, 0.92f, 0.6f));
            sidewalkMaterial = CreateMaterial(new Color(0.55f, 0.56f, 0.58f));
            grassMaterial = CreateMaterial(new Color(0.14f, 0.34f, 0.18f));
            goldMaterial = CreateMaterial(new Color(1f, 0.82f, 0.15f));
            pedestrianMaterial = CreateMaterial(new Color(0.75f, 0.77f, 0.82f));

            buildingMaterials.Clear();
            buildingMaterials.Add(CreateMaterial(new Color(0.27f, 0.42f, 0.58f)));
            buildingMaterials.Add(CreateMaterial(new Color(0.69f, 0.52f, 0.37f)));
            buildingMaterials.Add(CreateMaterial(new Color(0.4f, 0.44f, 0.5f)));
            buildingMaterials.Add(CreateMaterial(new Color(0.55f, 0.28f, 0.22f)));
            buildingMaterials.Add(CreateMaterial(new Color(0.22f, 0.49f, 0.45f)));

            vehicleBodyMaterial = new PhysicMaterial("CityChaseVehicleBody")
            {
                dynamicFriction = 0.38f,
                staticFriction = 0.45f,
                bounciness = 0.02f,
                frictionCombine = PhysicMaterialCombine.Average,
                bounceCombine = PhysicMaterialCombine.Minimum
            };
        }

        private void GenerateCity()
        {
#if UNITY_EDITOR
            EnsurePedestrianAnimatorController();
#endif
            trafficLoops.Clear();
            pedestrianLoops.Clear();
            bankEntrancePoint = Vector3.zero;
            pedestrianAnimatorController = LoadPedestrianAnimatorController();

            Transform root = new GameObject(GeneratedRootName).transform;

            CityChaseGame game = new GameObject(nameof(CityChaseGame)).AddComponent<CityChaseGame>();
            game.transform.SetParent(root);

            BuildRoadPositions();
            ConfigureLighting();
            CreateGround(root);
            CreateRoadGrid(root);
            CreateBlocksAndBuildings(root);
            CreateTrafficLoops();
            CreatePedestrianLoops();
            SpawnGold(root);

            BankHeistObjective bank = SpawnBankObjective(root);

            Transform actorsRoot = new GameObject("Actors").transform;
            actorsRoot.SetParent(root);

            PlayerCarController player = SpawnPlayer(actorsRoot);
            PoliceCarAI police = SpawnPolice(actorsRoot, player.transform);
            game.BindActors(player, police, bank);
            SpawnNavigationArrows(root, player.transform.position, bank.transform.position);
            CreateTargetPointer(root, player.transform, bank.transform);

            SpawnTraffic(root);
            SpawnPedestrians(root);
            Physics.SyncTransforms();
            SetupCamera(player.transform);
        }

        private void BuildRoadPositions()
        {
            float spacing = BlockSize + RoadWidth;
            float start = -0.5f * (RoadCount - 1) * spacing;

            roadPositions = new float[RoadCount];
            for (int i = 0; i < RoadCount; i++)
            {
                roadPositions[i] = start + (i * spacing);
            }

            cityHalfExtent = Mathf.Abs(roadPositions[RoadCount - 1]) + (RoadWidth * 0.5f) + CityMargin;
        }

        private void ConfigureLighting()
        {
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.79f, 0.84f, 0.9f);
            RenderSettings.fogStartDistance = 190f;
            RenderSettings.fogEndDistance = 520f;
            RenderSettings.ambientIntensity = 1.1f;

            Light directional = null;
            Light[] lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Directional)
                {
                    directional = lights[i];
                    break;
                }
            }

            if (directional == null)
            {
                GameObject lightGo = new GameObject("Directional Light");
                directional = lightGo.AddComponent<Light>();
                directional.type = LightType.Directional;
            }

            directional.transform.rotation = Quaternion.Euler(45f, -28f, 0f);
            directional.intensity = 1.15f;
            directional.color = new Color(1f, 0.97f, 0.9f);
            directional.shadows = LightShadows.Soft;
        }

        private void CreateGround(Transform parent)
        {
            CreateBox(
                "Ground",
                new Vector3(0f, -1f, 0f),
                new Vector3(cityHalfExtent * 2.2f, 2f, cityHalfExtent * 2.2f),
                grassMaterial,
                parent);
        }

        private void CreateRoadGrid(Transform parent)
        {
            Transform roadsRoot = new GameObject("Roads").transform;
            roadsRoot.SetParent(parent);

            float roadLength = (cityHalfExtent * 2f) + 24f;

            for (int i = 0; i < roadPositions.Length; i++)
            {
                CreateBox(
                    $"Vertical Road {i + 1}",
                    new Vector3(roadPositions[i], 0.05f, 0f),
                    new Vector3(RoadWidth, 0.1f, roadLength),
                    asphaltMaterial,
                    roadsRoot);

                CreateBox(
                    $"Horizontal Road {i + 1}",
                    new Vector3(0f, 0.05f, roadPositions[i]),
                    new Vector3(roadLength, 0.1f, RoadWidth),
                    asphaltMaterial,
                    roadsRoot);

                CreateLaneMarkers(true, roadPositions[i], roadLength, roadsRoot);
                CreateLaneMarkers(false, roadPositions[i], roadLength, roadsRoot);
            }
        }

        private void CreateLaneMarkers(bool verticalRoad, float roadCenter, float roadLength, Transform parent)
        {
            const float dashLength = 7f;
            const float dashGap = 12f;
            float start = -(roadLength * 0.5f) + 10f;
            float end = (roadLength * 0.5f) - 10f;

            for (float cursor = start; cursor < end; cursor += dashGap)
            {
                Vector3 position;
                Vector3 scale;

                if (verticalRoad)
                {
                    position = new Vector3(roadCenter, 0.11f, cursor);
                    scale = new Vector3(0.45f, 0.02f, dashLength);
                }
                else
                {
                    position = new Vector3(cursor, 0.11f, roadCenter);
                    scale = new Vector3(dashLength, 0.02f, 0.45f);
                }

                GameObject dash = CreateBox("Lane Marker", position, scale, laneMaterial, parent);
                Collider dashCollider = dash.GetComponent<Collider>();
                if (dashCollider != null)
                {
                    dashCollider.enabled = false;
                }
            }
        }

        private void CreateBlocksAndBuildings(Transform parent)
        {
            Transform blocksRoot = new GameObject("Blocks").transform;
            blocksRoot.SetParent(parent);

            Vector2[] slots =
            {
                new Vector2(-0.25f, -0.25f),
                new Vector2(0.25f, -0.25f),
                new Vector2(-0.25f, 0.25f),
                new Vector2(0.25f, 0.25f)
            };

            for (int x = 0; x < roadPositions.Length - 1; x++)
            {
                for (int z = 0; z < roadPositions.Length - 1; z++)
                {
                    float centerX = (roadPositions[x] + roadPositions[x + 1]) * 0.5f;
                    float centerZ = (roadPositions[z] + roadPositions[z + 1]) * 0.5f;
                    Vector3 blockCenter = new Vector3(centerX, 0.11f, centerZ);

                    CreateBox(
                        $"Sidewalk {x}-{z}",
                        blockCenter,
                        new Vector3(BlockSize, 0.22f, BlockSize),
                        sidewalkMaterial,
                        blocksRoot);

                    bool parkBlock = (x == 1 && z == 3) || (x == 3 && z == 1);
                    if (parkBlock)
                    {
                        CreatePark(blockCenter, blocksRoot);
                        continue;
                    }

                    bool bankBlock = x == roadPositions.Length - 2 && z == roadPositions.Length - 2;
                    if (bankBlock)
                    {
                        CreateBank(blockCenter, blocksRoot);
                        continue;
                    }

                    for (int i = 0; i < slots.Length; i++)
                    {
                        float width = Random.Range(11f, 17f);
                        float depth = Random.Range(11f, 17f);
                        float height = Random.Range(16f, 50f);

                        Vector3 jitter = new Vector3(Random.Range(-4f, 4f), 0f, Random.Range(-4f, 4f));
                        Vector3 localOffset = new Vector3(slots[i].x * BlockSize, 0f, slots[i].y * BlockSize);
                        Vector3 buildingCenter = blockCenter + localOffset + jitter;
                        buildingCenter.y = (height * 0.5f) + 0.22f;

                        Material facade = buildingMaterials[Random.Range(0, buildingMaterials.Count)];
                        GameObject building = CreateBox(
                            $"Building {x}-{z}-{i}",
                            buildingCenter,
                            new Vector3(width, height, depth),
                            facade,
                            blocksRoot);

                        CreateBox(
                            $"Roof {x}-{z}-{i}",
                            buildingCenter + new Vector3(0f, (height * 0.5f) + 0.18f, 0f),
                            new Vector3(width * 0.7f, 0.35f, depth * 0.7f),
                            sidewalkMaterial,
                            building.transform);
                    }
                }
            }
        }

        private void CreatePark(Vector3 blockCenter, Transform parent)
        {
            CreateBox(
                "Park Lawn",
                blockCenter + new Vector3(0f, 0.03f, 0f),
                new Vector3(BlockSize * 0.72f, 0.08f, BlockSize * 0.72f),
                grassMaterial,
                parent);

            for (int i = 0; i < 8; i++)
            {
                Vector3 treePos = blockCenter + new Vector3(Random.Range(-18f, 18f), 0f, Random.Range(-18f, 18f));
                GameObject trunk = CreateCylinder(
                    "Tree Trunk",
                    treePos + new Vector3(0f, 1.1f, 0f),
                    new Vector3(1f, 2.2f, 1f),
                    CreateMaterial(new Color(0.38f, 0.25f, 0.15f)),
                    parent);

                CreateSphere(
                    "Tree Crown",
                    treePos + new Vector3(0f, 4.4f, 0f),
                    Vector3.one * Random.Range(3.4f, 4.8f),
                    CreateMaterial(new Color(0.18f, Random.Range(0.4f, 0.6f), 0.18f)),
                    trunk.transform);
            }
        }

        private void CreateTrafficLoops()
        {
            float outerMin = roadPositions[0];
            float outerMax = roadPositions[RoadCount - 1];
            float innerMin = roadPositions[1];
            float innerMax = roadPositions[RoadCount - 2];
            float midMin = roadPositions[2];
            float midMax = roadPositions[RoadCount - 3];

            trafficLoops.Add(CreateRectangleLoop(outerMin + 4f, outerMax - 4f, outerMin + 4f, outerMax - 4f, 20f, true));
            trafficLoops.Add(CreateRectangleLoop(outerMin - 4f, outerMax + 4f, outerMin - 4f, outerMax + 4f, 20f, false));
            trafficLoops.Add(CreateRectangleLoop(innerMin + 4f, innerMax - 4f, innerMin + 4f, innerMax - 4f, 18f, true));
            trafficLoops.Add(CreateRectangleLoop(innerMin - 4f, innerMax + 4f, innerMin - 4f, innerMax + 4f, 18f, false));
            trafficLoops.Add(CreateRectangleLoop(midMin + 4f, midMax - 4f, midMin + 4f, midMax - 4f, 14f, true));
        }

        private void CreatePedestrianLoops()
        {
            for (int x = 0; x < roadPositions.Length - 1; x++)
            {
                for (int z = 0; z < roadPositions.Length - 1; z++)
                {
                    float centerX = (roadPositions[x] + roadPositions[x + 1]) * 0.5f;
                    float centerZ = (roadPositions[z] + roadPositions[z + 1]) * 0.5f;
                    Vector3 center = new Vector3(centerX, 0f, centerZ);
                    pedestrianLoops.Add(CreatePedestrianLoop(center, BlockSize * 0.35f));
                }
            }
        }

        private void SpawnGold(Transform parent)
        {
            Transform goldRoot = new GameObject("Gold").transform;
            goldRoot.SetParent(parent);

            for (int i = 0; i < 36; i++)
            {
                bool verticalLane = Random.value > 0.5f;
                float lane = roadPositions[Random.Range(0, roadPositions.Length)] + Random.Range(-4.5f, 4.5f);
                float travel = Random.Range(-cityHalfExtent + 28f, cityHalfExtent - 28f);

                Vector3 position = verticalLane
                    ? new Vector3(lane, 1.1f, travel)
                    : new Vector3(travel, 1.1f, lane);

                GameObject gold = CreateCylinder("Gold", position, new Vector3(1.1f, 0.35f, 1.1f), goldMaterial, goldRoot);
                Collider collider = gold.GetComponent<Collider>();
                if (collider != null)
                {
                    collider.isTrigger = true;
                }

                gold.AddComponent<CollectibleGold>();
            }
        }

        private PlayerCarController SpawnPlayer(Transform parent)
        {
            GameObject playerGo = CreateVehicleFromResource("CityChase/Vehicles/PlayerCar", new Color(0.25f, 0.8f, 1f));
            playerGo.name = "Player Car";
            playerGo.transform.SetParent(parent);
            playerGo.transform.position = new Vector3(roadPositions[2] - 4f, 3f, roadPositions[2] - 20f);
            playerGo.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

            SetupVehicleCollider(playerGo);
            AlignBottomTo(playerGo, RoadSurfaceY);

            Rigidbody body = EnsureComponent<Rigidbody>(playerGo);
            ConfigureVehicleBody(body, 980f, 0.05f, 1.08f, CollisionDetectionMode.ContinuousDynamic, 14, 12);

            ArcadeVehicle vehicle = EnsureComponent<ArcadeVehicle>(playerGo);
            vehicle.Configure(235f, 84f, 142f, 238f, 28f);
            EnsureComponent<VehicleImpactEffects>(playerGo);

            PlayerCarController controller = EnsureComponent<PlayerCarController>(playerGo);
            controller.Setup(vehicle);

            return controller;
        }

        private PoliceCarAI SpawnPolice(Transform parent, Transform target)
        {
            GameObject policeGo = CreateVehicleFromResource("CityChase/Vehicles/PoliceCar", new Color(0.95f, 0.2f, 0.2f));
            policeGo.name = "Police Car";
            policeGo.transform.SetParent(parent);
            policeGo.transform.position = target.position - (target.forward * 16f) + Vector3.up * 3f;
            policeGo.transform.rotation = target.rotation;

            SetupVehicleCollider(policeGo);
            AlignBottomTo(policeGo, RoadSurfaceY);
            AddPoliceSiren(policeGo.transform);

            Rigidbody body = EnsureComponent<Rigidbody>(policeGo);
            ConfigureVehicleBody(body, 1040f, 0.055f, 1.02f, CollisionDetectionMode.ContinuousDynamic, 14, 12);

            ArcadeVehicle vehicle = EnsureComponent<ArcadeVehicle>(policeGo);
            vehicle.Configure(248f, 82f, 154f, 248f, 30f);
            EnsureComponent<VehicleImpactEffects>(policeGo);
            CreateWorldLabel("POLIS", Color.red, policeGo.transform, new Vector3(0f, 2.9f, 0f), 28);

            PoliceCarAI police = EnsureComponent<PoliceCarAI>(policeGo);
            police.Setup(vehicle, target);

            return police;
        }

        private void SpawnTraffic(Transform parent)
        {
            Transform trafficRoot = new GameObject("Traffic").transform;
            trafficRoot.SetParent(parent);

            string[] vehiclePaths =
            {
                "CityChase/Vehicles/TrafficCarA",
                "CityChase/Vehicles/TrafficCarB",
                "CityChase/Vehicles/TrafficCarC"
            };

            for (int loopIndex = 0; loopIndex < trafficLoops.Count; loopIndex++)
            {
                Vector3[] loop = trafficLoops[loopIndex];
                int carsOnLoop = loopIndex < 2 ? 8 : 6;

                for (int carIndex = 0; carIndex < carsOnLoop; carIndex++)
                {
                    GameObject trafficCar = CreateVehicleFromResource(
                        vehiclePaths[(loopIndex + carIndex) % vehiclePaths.Length],
                        new Color(0.82f, 0.82f, 0.82f));

                    trafficCar.name = $"Traffic Car {loopIndex + 1}-{carIndex + 1}";
                    trafficCar.transform.SetParent(trafficRoot);
                    int routeIndex = (carIndex * 5) % loop.Length;
                    int nextIndex = (routeIndex + 1) % loop.Length;
                    trafficCar.transform.position = loop[routeIndex] + Vector3.up * 3f;
                    Vector3 lookDirection = loop[nextIndex] - loop[routeIndex];
                    lookDirection.y = 0f;
                    if (lookDirection.sqrMagnitude > 0.01f)
                    {
                        trafficCar.transform.rotation = Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
                    }

                    SetupVehicleCollider(trafficCar);
                    AlignBottomTo(trafficCar, RoadSurfaceY);

                    Rigidbody body = EnsureComponent<Rigidbody>(trafficCar);
                    ConfigureVehicleBody(body, 1140f, 0.09f, 1.15f, CollisionDetectionMode.ContinuousSpeculative, 12, 10);

                    ArcadeVehicle vehicle = EnsureComponent<ArcadeVehicle>(trafficCar);
                    vehicle.Configure(88f, 32f, Random.Range(34f, 42f), 158f, 18f);
                    EnsureComponent<VehicleImpactEffects>(trafficCar);

                    TrafficCarAI traffic = EnsureComponent<TrafficCarAI>(trafficCar);
                    traffic.Setup(loop, routeIndex, Random.Range(19f, 24f));
                }
            }
        }

        private void SpawnPedestrians(Transform parent)
        {
            Transform crowdRoot = new GameObject("Pedestrians").transform;
            crowdRoot.SetParent(parent);

            int crowdCount = Mathf.Min(48, pedestrianLoops.Count * 2);
            for (int i = 0; i < crowdCount; i++)
            {
                Vector3[] route = pedestrianLoops[i % pedestrianLoops.Count];
                int startIndex = Random.Range(0, route.Length);
                float height = Random.Range(1.55f, 1.85f);
                float diameter = Random.Range(0.34f, 0.42f);

                GameObject pedestrian = new GameObject($"Pedestrian {i + 1}");
                pedestrian.transform.SetParent(crowdRoot);
                pedestrian.transform.position = route[startIndex];
                Vector3 nextPoint = route[(startIndex + 1) % route.Length] - route[startIndex];
                nextPoint.y = 0f;
                if (nextPoint.sqrMagnitude > 0.01f)
                {
                    pedestrian.transform.rotation = Quaternion.LookRotation(nextPoint.normalized, Vector3.up);
                }

                CapsuleCollider collider = pedestrian.AddComponent<CapsuleCollider>();
                collider.center = Vector3.up * (height * 0.5f);
                collider.height = height;
                collider.radius = diameter * 0.5f;
                collider.isTrigger = true;

                GameObject visual = CreatePedestrianVisual(pedestrian.transform, height, diameter);

                float pedestrianSpeed = Random.Range(1.5f, 2.8f);
                pedestrian.transform.position = route[startIndex];

                PedestrianWalker walker = pedestrian.AddComponent<PedestrianWalker>();
                walker.Setup(route, startIndex, pedestrianSpeed);

                PedestrianAnimation pedestrianAnimation = visual.AddComponent<PedestrianAnimation>();
                pedestrianAnimation.Setup(pedestrianSpeed, pedestrianAnimatorController);
            }
        }

        private GameObject CreatePedestrianVisual(Transform parent, float targetHeight, float targetDiameter)
        {
            GameObject prefab = Resources.Load<GameObject>(PedestrianModelResourcePath);
            if (prefab != null)
            {
                GameObject visual = Instantiate(prefab, parent);
                visual.name = "Visual";
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.identity;
                visual.transform.localScale = Vector3.one;

                RemoveColliders(visual);
                FitVisualToPedestrian(visual, parent.position.y, targetHeight, targetDiameter);
                return visual;
            }

            GameObject fallback = CreateCapsule("Visual", parent.position, Vector3.one, pedestrianMaterial, parent);
            fallback.transform.localPosition = new Vector3(0f, targetHeight * 0.5f, 0f);
            fallback.transform.localRotation = Quaternion.identity;
            fallback.transform.localScale = new Vector3(targetDiameter, targetHeight * 0.5f, targetDiameter);

            Collider visualCollider = fallback.GetComponent<Collider>();
            if (visualCollider != null)
            {
                Destroy(visualCollider);
            }

            Renderer renderer = fallback.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Random.ColorHSV(0f, 1f, 0.45f, 0.85f, 0.45f, 0.95f);
            }

            return fallback;
        }

        private void FitVisualToPedestrian(GameObject visual, float groundY, float targetHeight, float targetDiameter)
        {
            Renderer[] renderers = visual.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                visual.transform.localScale = Vector3.one * targetHeight;
                return;
            }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            float sourceHeight = Mathf.Max(0.01f, bounds.size.y);
            float sourceDiameter = Mathf.Max(0.01f, Mathf.Max(bounds.size.x, bounds.size.z));
            float heightScale = targetHeight / sourceHeight;
            float diameterScale = targetDiameter / sourceDiameter;
            float scaleFactor = Mathf.Clamp(Mathf.Min(heightScale, diameterScale * 1.35f), 0.005f, 3f);
            visual.transform.localScale = Vector3.one * scaleFactor;

            renderers = visual.GetComponentsInChildren<Renderer>();
            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            Vector3 localPosition = visual.transform.localPosition;
            localPosition.y += groundY - bounds.min.y;
            visual.transform.localPosition = localPosition;
        }

        private void RemoveColliders(GameObject root)
        {
            Collider[] colliders = root.GetComponentsInChildren<Collider>();
            for (int i = 0; i < colliders.Length; i++)
            {
                if (Application.isPlaying)
                {
                    Destroy(colliders[i]);
                }
                else
                {
                    DestroyImmediate(colliders[i]);
                }
            }
        }

        private void SetupCamera(Transform target)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject cameraGo = new GameObject("Main Camera");
                mainCamera = cameraGo.AddComponent<Camera>();
                cameraGo.tag = "MainCamera";
                cameraGo.AddComponent<AudioListener>();
            }

            CameraFollow follow = mainCamera.GetComponent<CameraFollow>();
            if (follow == null)
            {
                follow = mainCamera.gameObject.AddComponent<CameraFollow>();
            }

            follow.target = target;
            follow.offset = new Vector3(0f, 14f, -30f);
            mainCamera.fieldOfView = 70f;
            mainCamera.nearClipPlane = 0.1f;
            mainCamera.farClipPlane = 1000f;
            follow.SnapNow();
        }

        private void AddPoliceSiren(Transform policeCar)
        {
            Material redMaterial = CreateMaterial(new Color(0.92f, 0.1f, 0.1f));
            Material blueMaterial = CreateMaterial(new Color(0.12f, 0.42f, 1f));

            GameObject sirenBase = CreateBox(
                "Police Siren Base",
                policeCar.position + policeCar.up * 1.08f,
                new Vector3(0.7f, 0.14f, 0.35f),
                sidewalkMaterial,
                policeCar);
            sirenBase.transform.localPosition = new Vector3(0f, 1.08f, -0.1f);

            GameObject redLamp = CreateBox(
                "Police Siren Red",
                policeCar.position + policeCar.up * 1.12f,
                new Vector3(0.24f, 0.16f, 0.28f),
                redMaterial,
                sirenBase.transform);
            redLamp.transform.localPosition = new Vector3(-0.18f, 0.06f, 0f);

            GameObject blueLamp = CreateBox(
                "Police Siren Blue",
                policeCar.position + policeCar.up * 1.12f,
                new Vector3(0.24f, 0.16f, 0.28f),
                blueMaterial,
                sirenBase.transform);
            blueLamp.transform.localPosition = new Vector3(0.18f, 0.06f, 0f);

            PoliceSirenAnimation sirenAnimation = sirenBase.AddComponent<PoliceSirenAnimation>();
            sirenAnimation.Setup(redLamp.transform, blueLamp.transform);

            Collider baseCollider = sirenBase.GetComponent<Collider>();
            if (baseCollider != null)
            {
                baseCollider.enabled = false;
            }

            Collider redCollider = redLamp.GetComponent<Collider>();
            if (redCollider != null)
            {
                redCollider.enabled = false;
            }

            Collider blueCollider = blueLamp.GetComponent<Collider>();
            if (blueCollider != null)
            {
                blueCollider.enabled = false;
            }
        }

        private void CreateBank(Vector3 blockCenter, Transform parent)
        {
            Material facadeMaterial = CreateMaterial(new Color(0.91f, 0.88f, 0.8f));
            Material accentMaterial = CreateMaterial(new Color(0.72f, 0.08f, 0.08f));
            Material glassMaterial = CreateMaterial(new Color(0.24f, 0.42f, 0.55f));
            Material darkTrimMaterial = CreateMaterial(new Color(0.24f, 0.22f, 0.2f));

            Vector3 bankBaseCenter = blockCenter + new Vector3(0f, 1.8f, 0f);
            GameObject bankBody = CreateBox(
                "Banka Binasi",
                bankBaseCenter,
                new Vector3(BlockSize * 0.78f, 3.6f, BlockSize * 0.72f),
                facadeMaterial,
                parent);

            CreateBox(
                "Banka Cati",
                bankBaseCenter + new Vector3(0f, 2.4f, 0f),
                new Vector3(BlockSize * 0.85f, 0.35f, BlockSize * 0.78f),
                sidewalkMaterial,
                bankBody.transform);

            CreateBox(
                "Banka Kirmizi Bant",
                blockCenter + new Vector3(0f, 3.6f, -(BlockSize * 0.34f)),
                new Vector3(BlockSize * 0.76f, 0.42f, 0.55f),
                accentMaterial,
                bankBody.transform);

            CreateBox(
                "Banka Giris Cam",
                blockCenter + new Vector3(0f, 1.8f, -(BlockSize * 0.34f)),
                new Vector3(15f, 2.7f, 0.35f),
                glassMaterial,
                bankBody.transform);

            CreateBox(
                "Banka Kapi",
                blockCenter + new Vector3(0f, 1.25f, -(BlockSize * 0.29f)),
                new Vector3(5.5f, 2.5f, 0.45f),
                darkTrimMaterial,
                bankBody.transform);

            CreateBox(
                "Banka Merdiven",
                blockCenter + new Vector3(0f, 0.35f, -(BlockSize * 0.37f)),
                new Vector3(12f, 0.45f, 4.8f),
                sidewalkMaterial,
                bankBody.transform);

            CreateBox(
                "Banka Sol Kolon",
                blockCenter + new Vector3(-8.2f, 1.8f, -(BlockSize * 0.31f)),
                new Vector3(1.4f, 3.2f, 1.1f),
                facadeMaterial,
                bankBody.transform);

            CreateBox(
                "Banka Sag Kolon",
                blockCenter + new Vector3(8.2f, 1.8f, -(BlockSize * 0.31f)),
                new Vector3(1.4f, 3.2f, 1.1f),
                facadeMaterial,
                bankBody.transform);

            CreateCylinder(
                "Banka Logo",
                blockCenter + new Vector3(0f, 4.5f, -(BlockSize * 0.31f)),
                new Vector3(1.8f, 0.18f, 1.8f),
                accentMaterial,
                bankBody.transform);

            CreateWorldLabel("ZIRAAT BANKASI", new Color(1f, 0.96f, 0.9f), bankBody.transform, new Vector3(0f, 4.1f, -(BlockSize * 0.32f)), 30);
            bankEntrancePoint = blockCenter + new Vector3(0f, 0.6f, -(BlockSize * 0.43f));
        }

        private BankHeistObjective SpawnBankObjective(Transform parent)
        {
            Transform bankRoot = new GameObject("Banka Hedefi").transform;
            bankRoot.SetParent(parent);
            bankRoot.position = bankEntrancePoint;

            GameObject zone = CreateBox(
                "Banka Tetikleyici",
                bankEntrancePoint,
                new Vector3(10f, 2.4f, 8f),
                CreateMaterial(new Color(0.18f, 0.75f, 0.28f, 0.35f)),
                bankRoot);

            Collider collider = zone.GetComponent<Collider>();
            if (collider != null)
            {
                collider.isTrigger = true;
            }

            Renderer renderer = zone.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.material.SetFloat("_Mode", 3f);
                renderer.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                renderer.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                renderer.material.SetInt("_ZWrite", 0);
                renderer.material.DisableKeyword("_ALPHATEST_ON");
                renderer.material.EnableKeyword("_ALPHABLEND_ON");
                renderer.material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                renderer.material.renderQueue = 3000;
            }

            CreateWorldLabel("BANKA GIRISI", Color.white, bankRoot, new Vector3(0f, 3.6f, 0f), 18);

            BankHeistObjective objective = zone.AddComponent<BankHeistObjective>();
            objective.Setup(500);
            return objective;
        }

        private void CreateWorldLabel(string text, Color color, Transform parent, Vector3 localPosition, int fontSize)
        {
            GameObject label = new GameObject(text + " Label");
            label.transform.position = parent != null ? parent.TransformPoint(localPosition) : localPosition;
            if (parent != null)
            {
                label.transform.SetParent(parent, true);
            }

            TextMesh textMesh = label.AddComponent<TextMesh>();
            textMesh.text = text;
            textMesh.characterSize = 0.22f;
            textMesh.fontSize = fontSize;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.color = color;

            MeshRenderer renderer = label.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sortingOrder = 8;
            }

            label.AddComponent<WorldBillboard>();
        }

        private void SpawnNavigationArrows(Transform parent, Vector3 start, Vector3 target)
        {
            Transform arrowsRoot = new GameObject("Banka Oklar").transform;
            arrowsRoot.SetParent(parent);

            Vector3 laneStart = new Vector3(start.x, RoadSurfaceY + 0.08f, start.z);
            Vector3 turnPoint = new Vector3(start.x, RoadSurfaceY + 0.08f, target.z - 18f);
            Vector3 approachPoint = new Vector3(target.x, RoadSurfaceY + 0.08f, target.z - 18f);
            Vector3 finalPoint = new Vector3(target.x, RoadSurfaceY + 0.08f, target.z - 4f);

            CreateArrowSegment(laneStart, turnPoint, arrowsRoot);
            CreateArrowSegment(turnPoint, approachPoint, arrowsRoot);
            CreateArrowSegment(approachPoint, finalPoint, arrowsRoot);
        }

        private void CreateArrowSegment(Vector3 start, Vector3 end, Transform parent)
        {
            Vector3 segment = end - start;
            segment.y = 0f;
            float distance = segment.magnitude;
            if (distance < 1f)
            {
                return;
            }

            Vector3 direction = segment.normalized;
            int arrowCount = Mathf.Max(1, Mathf.CeilToInt(distance / 12f));
            for (int i = 0; i <= arrowCount; i++)
            {
                float t = i / (float)arrowCount;
                Vector3 position = Vector3.Lerp(start, end, t);
                CreateGroundArrow(position, direction, parent);
            }
        }

        private void CreateGroundArrow(Vector3 position, Vector3 direction, Transform parent)
        {
            Transform arrowRoot = new GameObject("Yon Oku").transform;
            arrowRoot.SetParent(parent);
            arrowRoot.position = position;
            arrowRoot.rotation = Quaternion.LookRotation(direction, Vector3.up);

            Material arrowMaterial = CreateMaterial(new Color(1f, 0.88f, 0.16f));

            GameObject shaft = CreateBox(
                "Ok Govde",
                position + Vector3.up * 0.06f,
                new Vector3(1.15f, 0.05f, 3.6f),
                arrowMaterial,
                arrowRoot);
            shaft.transform.localPosition = new Vector3(0f, 0.06f, -0.55f);

            GameObject head = CreateBox(
                "Ok Bas",
                position + Vector3.up * 0.06f,
                new Vector3(2.8f, 0.05f, 1.4f),
                arrowMaterial,
                arrowRoot);
            head.transform.localPosition = new Vector3(0f, 0.06f, 1.55f);
            head.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);

            DisableCollider(shaft);
            DisableCollider(head);
        }

        private void CreateTargetPointer(Transform parent, Transform followTarget, Transform target)
        {
            Transform pointerRoot = new GameObject("Banka Yon Oku").transform;
            pointerRoot.SetParent(parent);

            Material pointerMaterial = CreateMaterial(new Color(1f, 0.92f, 0.2f));
            GameObject shaft = CreateBox(
                "Pointer Govde",
                Vector3.zero,
                new Vector3(0.55f, 0.18f, 1.8f),
                pointerMaterial,
                pointerRoot);
            shaft.transform.localPosition = new Vector3(0f, 0f, -0.35f);

            GameObject head = CreateBox(
                "Pointer Bas",
                Vector3.zero,
                new Vector3(1.4f, 0.18f, 1.4f),
                pointerMaterial,
                pointerRoot);
            head.transform.localPosition = new Vector3(0f, 0f, 0.95f);
            head.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);

            DisableCollider(shaft);
            DisableCollider(head);

            TargetPointer pointer = pointerRoot.gameObject.AddComponent<TargetPointer>();
            pointer.Setup(followTarget, target);
        }

        private void DisableCollider(GameObject go)
        {
            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }
        }

        private GameObject CreateVehicleFromResource(string resourcePath, Color fallbackColor)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);

#if UNITY_EDITOR
            if (prefab == null)
            {
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Resources/{resourcePath}.prefab");
                if (prefab == null)
                {
                    string filename = GetOriginalMeshOnlyPrefabName(resourcePath);
                    prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                        $"Assets/ARCADE - FREE Racing Car/Prefabs (Meshes Only)/{filename}.prefab");
                }
            }
#endif

            if (prefab != null)
            {
                return Instantiate(prefab);
            }

            GameObject fallback = new GameObject("Fallback Car");
            GameObject fallbackVisual = CreateBox("Fallback Visual", Vector3.zero, new Vector3(2f, 1f, 4f), CreateMaterial(fallbackColor), fallback.transform);
            Collider fallbackCollider = fallbackVisual.GetComponent<Collider>();
            if (fallbackCollider != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(fallbackCollider);
                }
                else
                {
                    DestroyImmediate(fallbackCollider);
                }
            }

            return fallback;
        }

        private void ConfigureVehicleBody(
            Rigidbody body,
            float mass,
            float drag,
            float angularDrag,
            CollisionDetectionMode collisionMode,
            int solverIterations,
            int solverVelocityIterations)
        {
            body.mass = mass;
            body.drag = drag;
            body.angularDrag = angularDrag;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = collisionMode;
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.maxDepenetrationVelocity = 6f;
            body.solverIterations = solverIterations;
            body.solverVelocityIterations = solverVelocityIterations;
        }

        private void SetupVehicleCollider(GameObject vehicle)
        {
            BoxCollider existing = vehicle.GetComponent<BoxCollider>();
            if (existing != null)
            {
                existing.material = vehicleBodyMaterial;
                return;
            }

            Renderer[] renderers = vehicle.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                BoxCollider collider = vehicle.AddComponent<BoxCollider>();
                collider.size = new Vector3(2.2f, 1.4f, 4.5f);
                collider.center = new Vector3(0f, 0.7f, 0f);
                collider.material = vehicleBodyMaterial;
                return;
            }

            Bounds localBounds = TransformWorldBoundsToLocal(vehicle.transform, renderers[0].bounds);
            for (int i = 1; i < renderers.Length; i++)
            {
                localBounds.Encapsulate(TransformWorldBoundsToLocal(vehicle.transform, renderers[i].bounds));
            }

            Vector3 lossyScale = vehicle.transform.lossyScale;
            Vector3 padding = new Vector3(
                0.15f / Mathf.Max(0.001f, Mathf.Abs(lossyScale.x)),
                0.12f / Mathf.Max(0.001f, Mathf.Abs(lossyScale.y)),
                0.25f / Mathf.Max(0.001f, Mathf.Abs(lossyScale.z)));

            BoxCollider box = vehicle.AddComponent<BoxCollider>();
            box.center = localBounds.center;
            box.size = localBounds.size + padding;
            box.material = vehicleBodyMaterial;
        }

        private void AlignBottomTo(GameObject go, float y)
        {
            Collider collider = go.GetComponent<Collider>();
            if (collider == null)
            {
                return;
            }

            Vector3 position = go.transform.position;
            position.y += y - collider.bounds.min.y;
            go.transform.position = position;
        }

        private Vector3[] CreateRectangleLoop(float minX, float maxX, float minZ, float maxZ, float step, bool clockwise)
        {
            List<Vector3> points = new List<Vector3>();

            if (clockwise)
            {
                AddSegment(points, new Vector3(minX, RoadSurfaceY, minZ), new Vector3(maxX, RoadSurfaceY, minZ), step);
                AddSegment(points, new Vector3(maxX, RoadSurfaceY, minZ), new Vector3(maxX, RoadSurfaceY, maxZ), step);
                AddSegment(points, new Vector3(maxX, RoadSurfaceY, maxZ), new Vector3(minX, RoadSurfaceY, maxZ), step);
                AddSegment(points, new Vector3(minX, RoadSurfaceY, maxZ), new Vector3(minX, RoadSurfaceY, minZ), step);
            }
            else
            {
                AddSegment(points, new Vector3(minX, RoadSurfaceY, minZ), new Vector3(minX, RoadSurfaceY, maxZ), step);
                AddSegment(points, new Vector3(minX, RoadSurfaceY, maxZ), new Vector3(maxX, RoadSurfaceY, maxZ), step);
                AddSegment(points, new Vector3(maxX, RoadSurfaceY, maxZ), new Vector3(maxX, RoadSurfaceY, minZ), step);
                AddSegment(points, new Vector3(maxX, RoadSurfaceY, minZ), new Vector3(minX, RoadSurfaceY, minZ), step);
            }

            return points.ToArray();
        }

        private Vector3[] CreatePedestrianLoop(Vector3 center, float halfSize)
        {
            return new[]
            {
                center + new Vector3(-halfSize, 0f, -halfSize),
                center + new Vector3(halfSize, 0f, -halfSize),
                center + new Vector3(halfSize, 0f, halfSize),
                center + new Vector3(-halfSize, 0f, halfSize)
            };
        }

        private void AddSegment(List<Vector3> points, Vector3 start, Vector3 end, float step)
        {
            float distance = Vector3.Distance(start, end);
            int segments = Mathf.Max(2, Mathf.CeilToInt(distance / step));

            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)segments;
                points.Add(Vector3.Lerp(start, end, t));
            }
        }

        private bool IsGeneratedRootObject(GameObject rootObject)
        {
            if (rootObject == null)
            {
                return false;
            }

            if (rootObject.GetComponent<CityChaseGame>() != null
                || rootObject.GetComponent<PlayerCarController>() != null
                || rootObject.GetComponent<PoliceCarAI>() != null
                || rootObject.GetComponent<TrafficCarAI>() != null
                || rootObject.GetComponent<CollectibleGold>() != null
                || rootObject.GetComponent<BankHeistObjective>() != null
                || rootObject.GetComponent<TargetPointer>() != null)
            {
                return true;
            }

            if (rootObject.name.StartsWith("Traffic Car ")
                || rootObject.name.StartsWith("Pedestrian "))
            {
                return true;
            }

            for (int i = 0; i < GeneratedRootObjectNames.Length; i++)
            {
                if (rootObject.name == GeneratedRootObjectNames[i])
                {
                    return true;
                }
            }

            return false;
        }

        private void DestroyRootObject(GameObject rootObject)
        {
            if (rootObject == null)
            {
                return;
            }

            rootObject.SetActive(false);
            if (Application.isPlaying)
            {
                Destroy(rootObject);
            }
            else
            {
                DestroyImmediate(rootObject);
            }
        }

        private static T EnsureComponent<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            if (component == null)
            {
                component = target.AddComponent<T>();
            }

            return component;
        }

        private Material CreateMaterial(Color color)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;
            return material;
        }

        private RuntimeAnimatorController LoadPedestrianAnimatorController()
        {
            RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>(PedestrianAnimatorResourcePath);
#if UNITY_EDITOR
            if (controller == null)
            {
                controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(PedestrianAnimatorAssetPath);
            }
#endif
            return controller;
        }

#if UNITY_EDITOR
        private void EnsurePedestrianAnimatorController()
        {
            EnsureFolder("Assets", "Resources");
            EnsureFolder("Assets/Resources", "CityChase");
            EnsureFolder("Assets/Resources/CityChase", "Animators");
            EnsureFolder("Assets/Resources/CityChase", "Pedestrians");

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(PedestrianAnimatorAssetPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(PedestrianAnimatorAssetPath);
            }

            AnimationClip modelClip = LoadPedestrianModelClipEditor();
            if (modelClip != null)
            {
                EnsureSingleStateController(controller, "Walk", modelClip);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                return;
            }

            string clipPath = "Assets/Resources/CityChase/Animators/PedestrianWalk.anim";
            AnimationClip walkClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (walkClip == null)
            {
                walkClip = new AnimationClip
                {
                    frameRate = 30f
                };

                walkClip.SetCurve(string.Empty, typeof(Transform), "localPosition.x", new AnimationCurve(
                    new Keyframe(0f, -0.04f),
                    new Keyframe(0.15f, 0.04f),
                    new Keyframe(0.3f, -0.04f),
                    new Keyframe(0.45f, 0.04f),
                    new Keyframe(0.6f, -0.04f)));

                walkClip.SetCurve(string.Empty, typeof(Transform), "localEulerAnglesRaw.z", new AnimationCurve(
                    new Keyframe(0f, -4f),
                    new Keyframe(0.15f, 4f),
                    new Keyframe(0.3f, -4f),
                    new Keyframe(0.45f, 4f),
                    new Keyframe(0.6f, -4f)));

                AssetDatabase.CreateAsset(walkClip, clipPath);

                SerializedObject clipObject = new SerializedObject(walkClip);
                SerializedProperty settings = clipObject.FindProperty("m_AnimationClipSettings");
                if (settings != null)
                {
                    settings.FindPropertyRelative("m_LoopTime").boolValue = true;
                    settings.FindPropertyRelative("m_LoopBlend").boolValue = true;
                }

                clipObject.ApplyModifiedProperties();
            }

            EnsureSingleStateController(controller, "Walk", walkClip);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private AnimationClip LoadPedestrianModelClipEditor()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(PedestrianModelAssetPath);
            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                {
                    return clip;
                }
            }

            return null;
        }

        private void EnsureSingleStateController(AnimatorController controller, string stateName, Motion motion)
        {
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            ChildAnimatorState[] states = stateMachine.states;
            AnimatorState state = states.Length > 0 ? states[0].state : stateMachine.AddState(stateName);
            state.name = stateName;
            state.motion = motion;
            stateMachine.defaultState = state;

            for (int i = 1; i < states.Length; i++)
            {
                stateMachine.RemoveState(states[i].state);
            }
        }

        private void EnsureFolder(string parentPath, string folderName)
        {
            string combinedPath = (parentPath + "/" + folderName).Replace("\\", "/");
            if (!AssetDatabase.IsValidFolder(combinedPath))
            {
                AssetDatabase.CreateFolder(parentPath, folderName);
            }
        }
#endif

        private string GetOriginalMeshOnlyPrefabName(string resourcePath)
        {
            switch (resourcePath)
            {
                case "CityChase/Vehicles/PlayerCar":
                    return "Free Racing Car";
                case "CityChase/Vehicles/PoliceCar":
                    return "Free Racing Car Red Variant";
                case "CityChase/Vehicles/TrafficCarA":
                    return "Free Racing Car Blue Variant";
                case "CityChase/Vehicles/TrafficCarB":
                    return "Free Racing Car Gray Variant";
                case "CityChase/Vehicles/TrafficCarC":
                    return "Free Racing Car Purple Variant";
                default:
                    return "Free Racing Car";
            }
        }

        private GameObject CreateBox(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            if (parent != null)
            {
                go.transform.SetParent(parent, true);
            }

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }

            return go;
        }

        private GameObject CreateCylinder(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            if (parent != null)
            {
                go.transform.SetParent(parent, true);
            }

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }

            return go;
        }

        private GameObject CreateSphere(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            if (parent != null)
            {
                go.transform.SetParent(parent, true);
            }

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }

            return go;
        }

        private GameObject CreateCapsule(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            if (parent != null)
            {
                go.transform.SetParent(parent, true);
            }

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }

            return go;
        }

        private Bounds TransformWorldBoundsToLocal(Transform target, Bounds worldBounds)
        {
            Vector3 min = worldBounds.min;
            Vector3 max = worldBounds.max;
            Vector3[] worldCorners =
            {
                new Vector3(min.x, min.y, min.z),
                new Vector3(max.x, min.y, min.z),
                new Vector3(min.x, max.y, min.z),
                new Vector3(max.x, max.y, min.z),
                new Vector3(min.x, min.y, max.z),
                new Vector3(max.x, min.y, max.z),
                new Vector3(min.x, max.y, max.z),
                new Vector3(max.x, max.y, max.z)
            };

            Vector3 localCorner = target.InverseTransformPoint(worldCorners[0]);
            Bounds localBounds = new Bounds(localCorner, Vector3.zero);
            for (int i = 1; i < worldCorners.Length; i++)
            {
                localBounds.Encapsulate(target.InverseTransformPoint(worldCorners[i]));
            }

            return localBounds;
        }
    }
}
