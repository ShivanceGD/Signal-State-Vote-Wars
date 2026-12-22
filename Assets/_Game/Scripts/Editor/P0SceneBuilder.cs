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
    /// Notes: the menu asks before replacing anything that exists (<see cref="SceneBuildChoice"/>); a replaced scene or prefab loses its hand edits. Layout numbers here are blockout placement, not game rules.</remarks>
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

        /// <summary>The scenes this builder generates.</summary>
        public static readonly string[] SceneNames = { "Core", "UI", "District_FishersReach", "Test_StyleTest", "Test_LanternStress", "Boot" };

        [MenuItem("Tools/Signal State/P0/Build Grey-box Scenes")]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!SceneBuildChoice.Ask(SceneNames, out var build, out bool rebuildPrefabs)) return;
            Build(build, rebuildPrefabs);
            EditorSceneManager.OpenScene($"{Scenes}/District_FishersReach.unity");
            Debug.Log($"[P0] Grey-box scenes built and saved: {(build.Count == 0 ? "none" : string.Join(", ", build))}.");
        }

        /// <summary>Purpose: generate the named grey-box scenes, and the prefabs they are made of when asked or when one is missing.</summary>
        /// <remarks>Usage: scenes not in <paramref name="build"/> are left untouched, so hand edits in them survive. Replaces the open scene; the caller saves first.</remarks>
        /// <param name="build">Scene names from <see cref="SceneNames"/> to replace with generated ones.</param>
        /// <param name="rebuildPrefabs">Overwrite the generated prefabs and materials too.</param>
        /// <returns>True if the prefabs were regenerated (builders that extend them must then extend them again).</returns>
        public static bool Build(HashSet<string> build, bool rebuildPrefabs)
        {
            EnsureFolders();
            SimConfigAssetCreator.CreateAll();
            var session = EnsureSession();
            rebuildPrefabs |= !File.Exists(HouseholdAuthoring.HousePrefabPath) || !File.Exists(Prefabs + "/TheLantern.prefab") || !File.Exists(Prefabs + "/PatrolCutter.prefab") || !File.Exists(Prefabs + "/DFBoat.prefab");
            if (rebuildPrefabs) BuildPrefabs(session);
            if (build.Contains("Core")) BuildCore(session);
            if (build.Contains("UI")) BuildUI(session);
            if (build.Contains("District_FishersReach")) BuildDistrict(session);
            if (build.Contains("Test_StyleTest")) BuildStyleTest();
            if (build.Contains("Test_LanternStress")) BuildLanternStress();
            if (build.Contains("Boot")) BuildBoot();
            AddToBuildSettings();
            AssetDatabase.SaveAssets();
            return rebuildPrefabs;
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
            if (s == null)
            {
                s = ScriptableObject.CreateInstance<GameSession>();
                AssetDatabase.CreateAsset(s, HouseholdAuthoring.SessionPath);
            }
            SimConfigAssetCreator.LinkTuning(s);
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
            FishersReachArt.Materials(); // art pass: vertex-coloured kit, windows, terrain, toon sea, sky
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

            // House (art pass: modelled variants, glowing windows; FishersReachArt)
            FishersReachArt.BuildPrefabs();
            var house = FishersReachArt.HouseRoot(M("Lantern"), M("Shutters"));
            var view = house.AddComponent<HouseView>();
            view.Configure(session, 0, house.transform.Find("Body").GetComponent<Renderer>(), house.transform.Find("Lantern").GetComponent<Renderer>(),
                           house.transform.Find("Shutters").gameObject, new Color(0.85f, 0.45f, 0.3f));
            FishersReachArt.AddColourDetails(house);
            PrefabUtility.SaveAsPrefabAsset(house, HouseholdAuthoring.HousePrefabPath);
            Object.DestroyImmediate(house);

            // The Lantern (player boat)
            var boat = new GameObject("TheLantern");
            HullObject(boat.transform, "Hull_Lantern", 3f, 7f, 1.6f, new Color(0.16f, 0.3f, 0.45f), ArtKit.WoodLight, ArtKit.Amber);
            // Art pass (ArtKit): wheelhouse, mast, cargo and rails; glowing windows and bow lantern; a patched gaff sail.
            InteriorArt.Place("Cabin", boat.transform, ArtKit.LanternTop(), FishersReachArt.M("Kit"), Vector3.zero);
            InteriorArt.Place("CabinWindows", boat.transform, ArtKit.LanternGlow(), FishersReachArt.M("Window"), Vector3.zero, 0f, false);
            InteriorArt.Place("BowLantern", boat.transform, ArtKit.BowLamp(), FishersReachArt.M("LampGlow"), Vector3.zero, 0f, false);
            var sail = InteriorArt.Place("Sail", boat.transform, ArtKit.LanternSail(), FishersReachArt.M("Sheet"), Vector3.zero); // no outline: a two-sided sheet
            FishersReachArt.AddWren(boat.transform);
            FishersReachArt.AddBoatFoam(boat.transform, 1.5f, -3.5f, 3.9f);
            FishersReachArt.AddRefitParts(boat.transform, session);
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
                HullObject(p.transform, "Hull_Patrol", 2.6f, 6.2f, 1.7f, ArtKit.Steel, ArtKit.Steel * 0.8f, ArtKit.SignalRed);
                InteriorArt.Place("Bridge", p.transform, ArtKit.PatrolTop(df), FishersReachArt.M("Kit"), Vector3.zero);
                InteriorArt.Place("BridgeWindows", p.transform, ArtKit.PatrolGlow(), FishersReachArt.M("Window"), Vector3.zero, 0f, false);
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
                FishersReachArt.AddBoatFoam(p.transform, 1.3f, -3.1f, 3.4f);
                PrefabUtility.SaveAsPrefabAsset(p, $"{Prefabs}/{p.name}.prefab");
                Object.DestroyImmediate(p);
            }
            AssetDatabase.SaveAssets();
        }

        /// <summary>Purpose: a modelled hull (ArtKit) as the boat's "Hull" child; top of the deck at about the old block's height.</summary>
        private static void HullObject(Transform boat, string meshName, float width, float length, float height, Color hull, Color deck, Color stripe)
        {
            var go = new GameObject("Hull");
            go.transform.SetParent(boat, false);
            go.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            go.AddComponent<MeshFilter>().sharedMesh = ArtKit.HullMesh(meshName, width, length, height, hull, deck, stripe);
            go.AddComponent<MeshRenderer>().sharedMaterial = FishersReachArt.M("Hull");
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
            var inspect = go.AddComponent<HouseInspectPanel>();
            Set(inspect, "document", doc); Set(inspect, "session", session);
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
            sun.shadowBias = 0.08f; sun.shadowNormalBias = 0.9f; // no shadow acne on the smooth island terrain
            if (!sun.TryGetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>(out var sunData)) sunData = sun.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>();
            sunData.usePipelineSettings = false; // use the biases above, not the pipeline defaults
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.farClipPlane = 1000f; cam.fieldOfView = 50f;
            camGo.transform.position = camPos;
            camGo.transform.LookAt(camLook);
            FishersReachArt.SkyDome(cam);
            FishersReachArt.PostFX(cam);
            var tod = new GameObject("TimeOfDay").AddComponent<TimeOfDayLighting>();
            tod.UseDefaultPalette();
            tod.NightVolume = FishersReachArt.NightVolume();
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
            Prim(PrimitiveType.Plane, "Sea", world, Vector3.zero, new Vector3(420f, 1f, 420f), M("Water"), false); // runs past the far plane, so the sea meets the horizon band with no visible edge
            var state = IslandGenerator.Create(SimConfig.CreateDefault(), HouseholdAuthoring.DefaultSeed);
            var anchorsRoot = new GameObject("ConstituencyAnchors").transform;
            anchorsRoot.SetParent(district.transform, false);
            for (int i = 0; i < 4; i++)
            {
                var con = state.constituencies[state.districts[0].firstConstituency + i];
                var a = new GameObject(con.name).transform;
                a.SetParent(anchorsRoot, false);
                a.position = Anchors[i];
                a.gameObject.AddComponent<WorldLabel>().Configure(session, WorldLabel.Kind.Seat, con.name, con.id, 16f);
            }
            var boathouse = InteriorArt.Place("Boathouse", world, ArtKit.Boathouse(), FishersReachArt.M("Kit"), new Vector3(0f, 2.5f, -184f)); // modelled (ArtKit), same footprint as the old block
            boathouse.AddComponent<BoxCollider>().size = new Vector3(10f, 4f, 8f);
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
                Prim(PrimitiveType.Cylinder, "InfluencerFlag", view.transform, new Vector3(-2.8f, 4f, 2.4f), new Vector3(0.15f, 4f, 0.15f), M("Flag"), false);
                Prim(PrimitiveType.Cube, "FlagCloth", view.transform, new Vector3(-2.8f, 7.3f, 3.2f), new Vector3(0.05f, 1f, 1.5f), M("Flag"), false);
                view.gameObject.AddComponent<WorldLabel>().Configure(session, WorldLabel.Kind.Influencer, inf.name + " (talk: E)", -1, 10f);
            }
            // Art pass: terrain under the houses, house variants, set dressing (FishersReachArt).
            var conNames = new List<string>();
            for (int i = 0; i < 4; i++) conNames.Add(state.constituencies[state.districts[0].firstConstituency + i].name.Replace(" ", ""));
            foreach (var h in houses) FishersReachArt.ApplyVariant(h, (h.HouseholdId * 7 + 3) % ArtKit.HouseVariants);
            for (int i = 0; i < 4; i++)
            {
                var flat = new List<Vector3>();
                foreach (var h in houses) if (Vector2.Distance(new Vector2(h.transform.position.x, h.transform.position.z), new Vector2(Anchors[i].x, Anchors[i].z)) < 70f) flat.Add(h.transform.position);
                if (i == 0) flat.Add(FishersReachArt.LighthousePoint);
                FishersReachArt.BuildIsland(world, "Island_" + conNames[i], Anchors[i], 54f, flat, 11 + i, 1948 + i);   // shaped terrain, lanes, dressing, landmarks
            }
            FishersReachArt.Island("Islet_OldBoathouse", world, new Vector3(0f, 1f, -190f), 15f, new List<Vector3> { new Vector3(0f, 1f, -184f) }, 7);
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
            var pennant = Prim(PrimitiveType.Cube, "WindPennant", wind.transform, new Vector3(0f, 8.25f, -180.5f), new Vector3(0.08f, 0.5f, 2.4f), M("Flag"), false); // on the pole on the boathouse ridge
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
