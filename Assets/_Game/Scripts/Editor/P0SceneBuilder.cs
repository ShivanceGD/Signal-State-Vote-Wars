using System.Collections.Generic;
using System.IO;
using SignalState.Boat;
using SignalState.Broadcast;
using SignalState.Core;
using SignalState.Regime;
using SignalState.Simulation;
using SignalState.UI;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace SignalState.Editor
{
    /// <summary>Purpose: Edit Mode generator for the P0 grey-box: materials, prefabs, data assets and the Boot / Core / UI / District_FishersReach / Test_StyleTest / Test_LanternStress scenes.</summary>
    /// <remarks>Usage: Tools > Signal State > P0 > Build Grey-box Scenes. Every result is saved as assets and scenes and is hand-editable afterwards; nothing here runs in Play Mode.
    /// Notes: re-running overwrites the generated scenes and prefabs (hand edits to them are lost). Layout numbers here are blockout placement, not game rules.</remarks>
    public static class P0SceneBuilder
    {
        private const string Root = "Assets/_Game";
        private const string Scenes = Root + "/Scenes";
        private const string Mats = Root + "/Art/Materials";
        private const string Prefabs = Root + "/Prefabs";
        private const string Data = Root + "/Data";
        private const string ToonShader = "SignalState/Toon";

        private static readonly Vector3[] Anchors =
        {
            new Vector3(-85f, 1f, 85f), new Vector3(85f, 1f, 85f), new Vector3(-85f, 1f, -85f), new Vector3(85f, 1f, -85f),
        };

        [MenuItem("Tools/Signal State/P0/Build Grey-box Scenes")]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EnsureFolders();
            SimConfigAssetCreator.CreateAll();
            var session = EnsureSession();
            BuildPrefabs(session);
            BuildCore(session);
            BuildUI(session);
            BuildDistrict(session);
            BuildStyleTest();
            BuildLanternStress();
            BuildBoot();
            AddToBuildSettings();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene($"{Scenes}/District_FishersReach.unity");
            Debug.Log("[P0] Grey-box scenes built and saved.");
        }

        // ---------- assets ----------

        private static void EnsureFolders()
        {
            foreach (var f in new[] { Scenes, Mats, Prefabs, Data, Data + "/Meshes", Data + "/UI", Data + "/NavMesh" })
                Directory.CreateDirectory(f);
            AssetDatabase.Refresh();
        }

        private static GameSession EnsureSession()
        {
            var s = AssetDatabase.LoadAssetAtPath<GameSession>(HouseholdAuthoring.SessionPath);
            if (s != null) return s;
            s = ScriptableObject.CreateInstance<GameSession>();
            AssetDatabase.CreateAsset(s, HouseholdAuthoring.SessionPath);
            return s;
        }

        private static Material Mat(string name, Color colour, Color? emission = null, float outline = 0.09f, string shader = ToonShader)
        {
            string path = $"{Mats}/M_{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, path); }
            m.shader = Shader.Find(shader);
            m.enableInstancing = true;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", colour);
            if (m.HasProperty("_Color")) m.SetColor("_Color", colour);
            if (emission.HasValue && m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", emission.Value);
            if (m.HasProperty("_OutlineWidth")) m.SetFloat("_OutlineWidth", outline);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material M(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{Mats}/M_{name}.mat");

        private static void MakeMaterials()
        {
            Mat("House", new Color(0.85f, 0.45f, 0.3f));
            Mat("Roof", new Color(0.24f, 0.22f, 0.26f));
            Mat("Lantern", new Color(1f, 0.72f, 0.3f), Color.black, 0.01f);
            Mat("Shutters", new Color(0.3f, 0.32f, 0.38f), null, 0.02f);
            Mat("Water", new Color(0.2f, 0.33f, 0.42f), null, 0f);
            Mat("Sand", new Color(0.78f, 0.72f, 0.58f), null, 0.06f);
            Mat("Grass", new Color(0.45f, 0.55f, 0.38f), null, 0.06f);
            Mat("Hull", new Color(0.2f, 0.19f, 0.22f));
            Mat("Cabin", new Color(0.85f, 0.8f, 0.68f));
            Mat("Sail", new Color(0.93f, 0.9f, 0.82f), null, 0.02f);
            Mat("Regime", new Color(0.35f, 0.38f, 0.42f));
            Mat("RegimeRed", new Color(0.7f, 0.12f, 0.12f));
            Mat("Flag", new Color(1f, 0.72f, 0.3f), new Color(0.6f, 0.35f, 0.08f), 0.01f);
            Mat("SearchlightCone", new Color(1.4f, 1.4f, 1.3f), null, 0f, "SignalState/LightCone");
            Mat("RangeRing", Color.white, null, 0f, "SignalState/VertexColour");
        }

        private static Mesh ConeMesh()
        {
            string path = Data + "/Meshes/SearchlightCone.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null) return mesh;
            const int seg = 24;
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int i = 0; i <= seg; i++)
            {
                float a = i / (float)seg * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                v.Add(Vector3.zero); n.Add(dir); uv.Add(new Vector2(i / (float)seg, 0f));
                v.Add(dir + Vector3.forward); n.Add(dir); uv.Add(new Vector2(i / (float)seg, 1f));
            }
            for (int i = 0; i < seg; i++) { int b = i * 2; tri.AddRange(new[] { b, b + 1, b + 3, b, b + 3, b + 2 }); }
            mesh = new Mesh { name = "SearchlightCone" };
            mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static void Set(Object target, string field, object value)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            if (p == null) { Debug.LogError($"[P0] {target.GetType().Name}.{field} not found"); return; }
            switch (value)
            {
                case Object o: p.objectReferenceValue = o; break;
                case int i: p.intValue = i; break;
                case float f: p.floatValue = f; break;
                case bool b: p.boolValue = b; break;
                case string s: p.stringValue = s; break;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat, bool keepCollider = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        // ---------- prefabs ----------

        private static void BuildPrefabs(GameSession session)
        {
            MakeMaterials();
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");

            // House
            var house = new GameObject("House_Greybox");
            var body = Prim(PrimitiveType.Cube, "Body", house.transform, new Vector3(0f, 1.5f, 0f), new Vector3(4f, 3f, 4f), M("House"));
            Prim(PrimitiveType.Cube, "Roof", house.transform, new Vector3(0f, 3.4f, 0f), new Vector3(4.6f, 0.8f, 4.6f), M("Roof"), false);
            var lantern = Prim(PrimitiveType.Sphere, "Lantern", house.transform, new Vector3(1.2f, 2.2f, 2.3f), Vector3.one * 0.45f, M("Lantern"), false);
            var shutters = Prim(PrimitiveType.Cube, "Shutters", house.transform, new Vector3(0f, 1.7f, 2.05f), new Vector3(2.4f, 1.2f, 0.12f), M("Shutters"), false);
            shutters.SetActive(false);
            var view = house.AddComponent<HouseView>();
            view.Configure(session, 0, body.GetComponent<Renderer>(), lantern.GetComponent<Renderer>(), shutters, new Color(0.85f, 0.45f, 0.3f));
            PrefabUtility.SaveAsPrefabAsset(house, HouseholdAuthoring.HousePrefabPath);
            Object.DestroyImmediate(house);

            // The Lantern (player boat)
            var boat = new GameObject("TheLantern");
            Prim(PrimitiveType.Cube, "Hull", boat.transform, new Vector3(0f, 0.6f, 0f), new Vector3(3f, 1.2f, 8f), M("Hull"), false);
            Prim(PrimitiveType.Cube, "Cabin", boat.transform, new Vector3(0f, 1.8f, -1.2f), new Vector3(2.2f, 1.4f, 2.8f), M("Cabin"), false);
            Prim(PrimitiveType.Cylinder, "Mast", boat.transform, new Vector3(0f, 4.5f, 1.2f), new Vector3(0.18f, 3.5f, 0.18f), M("Hull"), false);
            var sail = Prim(PrimitiveType.Cube, "Sail", boat.transform, new Vector3(0f, 4.8f, 0.2f), new Vector3(0.08f, 4.5f, 2.6f), M("Sail"), false);
            Prim(PrimitiveType.Cylinder, "Antenna", boat.transform, new Vector3(0.6f, 3.6f, -1.8f), new Vector3(0.06f, 1.6f, 0.06f), M("Flag"), false);
            var col = boat.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1.2f, 0f); col.size = new Vector3(3f, 1.6f, 8f);
            var rb = boat.AddComponent<Rigidbody>();
            rb.useGravity = false; rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            var ctl = boat.AddComponent<LanternBoatController>();
            Set(ctl, "session", session); Set(ctl, "actions", actions); Set(ctl, "sailVisual", sail.transform);
            var station = boat.AddComponent<BroadcastStation>();
            Set(station, "session", session);
            var ringGo = new GameObject("RangeRing");
            ringGo.transform.SetParent(boat.transform, false);
            var ring = ringGo.AddComponent<LineRenderer>();
            ring.useWorldSpace = false; ring.loop = true; ring.positionCount = 0; ring.widthMultiplier = 0.6f;
            ring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; ring.receiveShadows = false;
            ring.sharedMaterial = M("RangeRing");
            Set(station, "rangeRing", ring);
            PrefabUtility.SaveAsPrefabAsset(boat, Prefabs + "/TheLantern.prefab");
            Object.DestroyImmediate(boat);

            // Patrol cutter and DF boat
            var cone = ConeMesh();
            foreach (bool df in new[] { false, true })
            {
                var p = new GameObject(df ? "DFBoat" : "PatrolCutter");
                Prim(PrimitiveType.Cube, "Hull", p.transform, new Vector3(0f, 0.7f, 0f), new Vector3(2.6f, 1.4f, 7f), M("Regime"), false);
                Prim(PrimitiveType.Cube, "Bridge", p.transform, new Vector3(0f, 1.9f, -1f), new Vector3(1.8f, 1.2f, 2.4f), M("Regime"), false);
                Prim(PrimitiveType.Cube, "Stripe", p.transform, new Vector3(0f, 1.1f, 0f), new Vector3(2.65f, 0.25f, 7.05f), M("RegimeRed"), false);
                if (df) Prim(PrimitiveType.Cylinder, "DFLoop", p.transform, new Vector3(0f, 3.2f, -1f), new Vector3(1.4f, 0.06f, 1.4f), M("RegimeRed"), false);
                var lightRoot = new GameObject("Searchlight");
                lightRoot.transform.SetParent(p.transform, false);
                lightRoot.transform.localPosition = new Vector3(0f, 2.8f, 2.6f);
                var beam = new GameObject("Beam");
                beam.transform.SetParent(lightRoot.transform, false);
                beam.transform.localScale = new Vector3(5f, 5f, 22f);
                beam.AddComponent<MeshFilter>().sharedMesh = cone;
                var beamR = beam.AddComponent<MeshRenderer>(); beamR.sharedMaterial = M("SearchlightCone");
                beamR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                var spot = lightRoot.AddComponent<Light>();
                spot.type = LightType.Spot; spot.range = 30f; spot.spotAngle = 30f; spot.intensity = 6f; spot.color = new Color(1f, 0.97f, 0.9f);
                var pc = p.AddComponent<BoxCollider>(); pc.center = new Vector3(0f, 1f, 0f); pc.size = new Vector3(2.6f, 2f, 7f);
                var prb = p.AddComponent<Rigidbody>(); prb.isKinematic = true;
                var agent = p.AddComponent<NavMeshAgent>();
                agent.radius = 2f; agent.height = 2.5f; agent.angularSpeed = 120f; agent.acceleration = 6f; agent.stoppingDistance = 5f; // pull alongside, don't ram
                var ai = p.AddComponent<PatrolAI>();
                Set(ai, "session", session); Set(ai, "searchlight", lightRoot.transform);
                if (df) { var dfb = p.AddComponent<DFBoat>(); Set(dfb, "session", session); }
                PrefabUtility.SaveAsPrefabAsset(p, $"{Prefabs}/{p.name}.prefab");
                Object.DestroyImmediate(p);
            }
            AssetDatabase.SaveAssets();
        }

        private static GameObject Spawn(string prefabPath, Scene scene, string name, Vector3 pos, Quaternion rot, Transform parent = null)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath), scene);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, rot);
            return go;
        }

        private static Scene NewScene() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        private static void Save(Scene scene, string name) => EditorSceneManager.SaveScene(scene, $"{Scenes}/{name}.unity");

        // ---------- scenes ----------

        private static void BuildBoot()
        {
            var s = NewScene();
            new GameObject("Bootstrap").AddComponent<GameBootstrap>();
            Save(s, "Boot");
        }

        private static void BuildCore(GameSession session)
        {
            var s = NewScene();
            session = EnsureSession(); // NewScene unloads assets only this code holds
            var runner = new GameObject("CampaignRunner").AddComponent<CampaignRunner>();
            Set(runner, "session", session);
            Set(runner, "configAsset", AssetDatabase.LoadAssetAtPath<SimConfigAsset>(Data + "/Config/SimConfig_Campaign.asset"));
            Save(s, "Core");
        }

        private static void BuildUI(GameSession session)
        {
            var s = NewScene();
            session = EnsureSession(); // NewScene unloads assets only this code holds
            string psPath = Data + "/UI/GamePanelSettings.asset";
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(psPath);
            if (panel == null) { panel = ScriptableObject.CreateInstance<PanelSettings>(); AssetDatabase.CreateAsset(panel, psPath); }
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Root + "/UI/GameTheme.tss");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.match = 0.5f;
            EditorUtility.SetDirty(panel);

            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
            var go = new GameObject("GameUI");
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = panel;
            doc.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Root + "/UI/GameUI.uxml");
            var hud = go.AddComponent<HudPanel>();
            var composer = go.AddComponent<ComposerPanel>();
            var war = go.AddComponent<WarRoomPanel>();
            var debug = go.AddComponent<DebugOverlay>();
            foreach (Object c in new Object[] { hud, composer, war, debug }) { Set(c, "document", doc); Set(c, "session", session); }
            Set(hud, "actions", actions);
            Set(composer, "hud", hud); Set(composer, "actions", actions);
            var overlay = go.AddComponent<WorldOverlay>();
            Set(overlay, "document", doc); Set(overlay, "session", session);
            Set(debug, "actions", actions);
            Save(s, "UI");
        }

        private static GameObject Island(string name, Transform parent, Vector3 centre, float radius, Material top)
        {
            var island = Prim(PrimitiveType.Cylinder, name, parent, new Vector3(centre.x, -1f, centre.z), new Vector3(radius * 2f, 2f, radius * 2f), M("Sand"));
            Object.DestroyImmediate(island.GetComponent<Collider>());
            island.AddComponent<MeshCollider>();
            Prim(PrimitiveType.Cylinder, "Grass", island.transform, new Vector3(0f, 1.0f, 0f), new Vector3(0.85f, 0.01f, 0.85f), top, false);
            return island;
        }

        private static Camera Lighting(GameSession session, Vector3 camPos, Vector3 camLook, float previewHour)
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.intensity = 1.1f;
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.farClipPlane = 1000f; cam.fieldOfView = 50f;
            camGo.transform.position = camPos;
            camGo.transform.LookAt(camLook);
            var tod = new GameObject("TimeOfDay").AddComponent<TimeOfDayLighting>();
            tod.UseDefaultPalette();
            Set(tod, "sun", sun); Set(tod, "targetCamera", cam);
            if (session != null) Set(tod, "session", session);
            tod.PreviewHour = previewHour;
            tod.Apply(previewHour);
            return cam;
        }

        private static void BuildDistrict(GameSession session)
        {
            var s = NewScene();
            session = EnsureSession(); // NewScene unloads assets only this code holds
            var district = new GameObject("District_FishersReach");
            var info = district.AddComponent<DistrictInfo>();
            var registry = district.AddComponent<HouseRegistry>();
            Set(info, "districtIndex", 0);

            var world = new GameObject("World").transform;
            world.SetParent(district.transform, false);
            Prim(PrimitiveType.Plane, "Sea", world, Vector3.zero, new Vector3(60f, 1f, 60f), M("Water"), false);
            var state = IslandGenerator.Create(SimConfig.CreateDefault(), HouseholdAuthoring.DefaultSeed);
            var anchorsRoot = new GameObject("ConstituencyAnchors").transform;
            anchorsRoot.SetParent(district.transform, false);
            for (int i = 0; i < 4; i++)
            {
                var con = state.constituencies[state.districts[0].firstConstituency + i];
                Island("Island_" + con.name.Replace(" ", ""), world, Anchors[i], 52f, M("Grass"));
                var a = new GameObject(con.name).transform;
                a.SetParent(anchorsRoot, false);
                a.position = Anchors[i];
                a.gameObject.AddComponent<WorldLabel>().Configure(session, WorldLabel.Kind.Seat, con.name, con.id, 16f);
            }
            Island("Islet_OldBoathouse", world, new Vector3(0f, 1f, -190f), 14f, M("Grass"));
            Prim(PrimitiveType.Cube, "Boathouse", world, new Vector3(0f, 2.5f, -184f), new Vector3(10f, 4f, 8f), M("Cabin"));
            var safehouse = new GameObject("Safehouse").transform;
            safehouse.SetParent(district.transform, false);
            safehouse.position = new Vector3(0f, 0f, -165f);
            Set(info, "safehouse", safehouse);
            var walls = new GameObject("SeaEdge").transform;
            walls.SetParent(district.transform, false);
            for (int i = 0; i < 4; i++)
            {
                var w = new GameObject("Edge" + i).AddComponent<BoxCollider>();
                w.transform.SetParent(walls, false);
                bool x = i < 2; float sign = i % 2 == 0 ? 1f : -1f;
                w.transform.position = x ? new Vector3(280f * sign, 2f, 0f) : new Vector3(0f, 2f, 280f * sign);
                w.size = x ? new Vector3(4f, 10f, 600f) : new Vector3(600f, 10f, 4f);
            }

            // Houses (HouseholdAuthoring), then influencers' houses moved to the shore with a flag so the boat can reach them.
            Physics.SyncTransforms();
            var houses = HouseholdAuthoring.Place(info, HouseholdAuthoring.DefaultSeed, 10f, 40f);
            for (int i = 0; i < 4; i++)
            {
                var inf = state.influencers[state.districts[0].firstConstituency + i];
                var view = houses.Find(h => h.HouseholdId == inf.household);
                Vector3 toChannel = new Vector3(-Anchors[i].x, 0f, -Anchors[i].z).normalized;
                view.transform.position = Anchors[i] + toChannel * 46f;
                view.transform.rotation = Quaternion.LookRotation(toChannel);
                view.name += "_Influencer_" + inf.name.Replace(" ", "");
                Prim(PrimitiveType.Cylinder, "InfluencerFlag", view.transform, new Vector3(-1.6f, 4f, 1.6f), new Vector3(0.15f, 4f, 0.15f), M("Flag"), false);
                Prim(PrimitiveType.Cube, "FlagCloth", view.transform, new Vector3(-1.6f, 7.3f, 2.4f), new Vector3(0.05f, 1f, 1.5f), M("Flag"), false);
                view.gameObject.AddComponent<WorldLabel>().Configure(session, WorldLabel.Kind.Influencer, inf.name + " (talk: E)", -1, 10f);
            }
            Physics.SyncTransforms();
            HouseholdAuthoring.Validate(info);

            // NavMesh for regime boats: the sea only (islands are too high to step onto).
            var surface = world.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.RenderMeshes;
            surface.overrideVoxelSize = true; surface.voxelSize = 0.5f;
            surface.BuildNavMesh();
            string navPath = Data + "/NavMesh/NavMesh_FishersReach.asset";
            AssetDatabase.DeleteAsset(navPath);
            AssetDatabase.CreateAsset(surface.navMeshData, navPath);

            var wind = new GameObject("Wind").AddComponent<WindSystem>();
            var pennant = Prim(PrimitiveType.Cube, "WindPennant", wind.transform, new Vector3(0f, 6f, -178f), new Vector3(0.2f, 0.6f, 3f), M("Flag"), false);
            Set(wind, "pennant", pennant.transform);

            var boat = Spawn(Prefabs + "/TheLantern.prefab", s, "TheLantern", safehouse.position, Quaternion.identity);
            var ctl = boat.GetComponent<LanternBoatController>();
            Set(ctl, "wind", wind);
            Set(ctl, "district", info);
            boat.GetComponent<BroadcastStation>().Configure(session, registry, info);
            EditorUtility.SetDirty(boat.GetComponent<BroadcastStation>());

            var regime = new GameObject("Regime").transform;
            Vector3[][] routes =
            {
                new[] { new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 170f), new Vector3(170f, 0f, 170f), new Vector3(170f, 0f, 0f) },
                new[] { new Vector3(0f, 0f, 0f), new Vector3(-170f, 0f, 0f), new Vector3(-170f, 0f, -170f), new Vector3(0f, 0f, -110f) },
            };
            for (int r = 0; r < routes.Length; r++)
            {
                var routeRoot = new GameObject($"Route_{(char)('A' + r)}").transform;
                routeRoot.SetParent(regime, false);
                var points = new Transform[routes[r].Length];
                for (int k = 0; k < points.Length; k++)
                {
                    points[k] = new GameObject($"WP{k}").transform;
                    points[k].SetParent(routeRoot, false);
                    points[k].position = routes[r][k];
                }
                var cutter = Spawn(Prefabs + "/PatrolCutter.prefab", s, $"PatrolCutter_{(char)('A' + r)}", routes[r][1], Quaternion.identity, regime);
                var ai = cutter.GetComponent<PatrolAI>();
                ai.Configure(session, points, ctl, registry, cutter.transform.Find("Searchlight"));
                EditorUtility.SetDirty(ai);
            }
            for (int d = 1; d <= 2; d++)
            {
                var dfGo = Spawn(Prefabs + "/DFBoat.prefab", s, $"DFBoat_{d}", new Vector3(d == 1 ? 230f : -230f, 0f, 230f), Quaternion.Euler(0f, 225f, 0f), regime);
                var ai = dfGo.GetComponent<PatrolAI>();
                ai.Configure(session, new Transform[0], ctl, registry, dfGo.transform.Find("Searchlight"));
                var dfb = dfGo.GetComponent<DFBoat>();
                dfb.Configure(session, 0, d);
                EditorUtility.SetDirty(ai); EditorUtility.SetDirty(dfb);
            }

            var cam = Lighting(session, safehouse.position + new Vector3(0f, 34f, -32f), safehouse.position, 9f);
            Set(cam.gameObject.AddComponent<BoatCamera>(), "target", boat.transform);
            Save(s, "District_FishersReach");
        }

        private static void BuildStyleTest()
        {
            var s = NewScene();
            var world = new GameObject("World").transform;
            Prim(PrimitiveType.Plane, "Sea", world, Vector3.zero, new Vector3(20f, 1f, 20f), M("Water"), false);
            Island("Island", world, new Vector3(0f, 1f, 12f), 22f, M("Grass"));
            float[] sat = { 0.15f, 0.5f, 1f };
            string[] label = { "Grey_SupportMinus20", "Half_Fear60", "Full_Support30" };
            for (int i = 0; i < 3; i++)
            {
                var h = Spawn(HouseholdAuthoring.HousePrefabPath, s, "House_" + label[i], new Vector3(-9f + i * 9f, 1f, 6f), Quaternion.Euler(0f, 180f, 0f), world);
                var v = h.GetComponent<HouseView>();
                v.Configure(null, 0, h.transform.Find("Body").GetComponent<Renderer>(), h.transform.Find("Lantern").GetComponent<Renderer>(), h.transform.Find("Shutters").gameObject, new Color(0.85f, 0.45f, 0.3f));
                v.SetPreview(sat[i], i == 2, i == 1);
                EditorUtility.SetDirty(v);
            }
            var flow = Spawn(HouseholdAuthoring.HousePrefabPath, s, "House_ColourFlowDemo", new Vector3(0f, 1f, 18f), Quaternion.Euler(0f, 180f, 0f), world);
            var fv = flow.GetComponent<HouseView>();
            fv.Configure(null, 0, flow.transform.Find("Body").GetComponent<Renderer>(), flow.transform.Find("Lantern").GetComponent<Renderer>(), flow.transform.Find("Shutters").gameObject, new Color(0.25f, 0.55f, 0.75f));
            fv.SetPreview(0.15f, false, false);
            Set(flow.AddComponent<ColourFlowDemo>(), "house", fv);
            var boat = Spawn(Prefabs + "/TheLantern.prefab", s, "TheLantern", new Vector3(-6f, 0f, -12f), Quaternion.Euler(0f, 60f, 0f));
            boat.GetComponent<LanternBoatController>().enabled = false;
            var patrol = Spawn(Prefabs + "/PatrolCutter.prefab", s, "PatrolCutter", new Vector3(14f, 0f, -10f), Quaternion.Euler(0f, -40f, 0f));
            patrol.GetComponent<PatrolAI>().enabled = false;
            patrol.GetComponent<NavMeshAgent>().enabled = false;
            patrol.transform.Find("Searchlight").LookAt(new Vector3(9f, 2f, 6f));
            Lighting(null, new Vector3(0f, 16f, -34f), new Vector3(0f, 2f, 4f), 12f);
            Save(s, "Test_StyleTest");
        }

        private static void BuildLanternStress()
        {
            var s = NewScene();
            var world = new GameObject("World").transform;
            Prim(PrimitiveType.Plane, "Ground", world, Vector3.zero, new Vector3(14f, 1f, 14f), M("Grass"), false);
            var lanterns = new GameObject("Lanterns_600").transform;
            var lit = Mat("LanternLit", new Color(1f, 0.72f, 0.3f), new Color(2.4f, 1.5f, 0.5f), 0.01f);
            for (int i = 0; i < 600; i++)
            {
                int x = i % 25, z = i / 25;
                var pos = new Vector3(-48f + x * 4f, 1f, -46f + z * 4f);
                var house = Prim(PrimitiveType.Cube, $"House_{i:000}", lanterns, pos, new Vector3(2f, 2f, 2f), M("House"), false);
                house.isStatic = true;
                Prim(PrimitiveType.Sphere, "Lantern", house.transform, new Vector3(0.3f, 0.2f, 0.6f), Vector3.one * 0.2f, lit, false);
            }
            Lighting(null, new Vector3(0f, 55f, -75f), Vector3.zero, 23f);
            var probe = new GameObject("FrameRateProbe").AddComponent<FrameRateProbe>();
            Set(probe, "label", "600 lanterns + houses, night");
            Save(s, "Test_LanternStress");
        }

        private static void AddToBuildSettings()
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var n in new[] { "Boot", "Core", "UI", "District_FishersReach" }) // Test_* scenes stay out of the build (ARCHITECTURE §3)
            {
                string path = $"{Scenes}/{n}.unity";
                if (list.Exists(e => e.path == path)) continue;
                list.Add(new EditorBuildSettingsScene(path, true));
            }
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
