using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SignalState.Audio;
using SignalState.Boat;
using SignalState.Broadcast;
using SignalState.Core;
using SignalState.Narrative;
using SignalState.Regime;
using SignalState.UI;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace SignalState.Editor
{
    /// <summary>Purpose: Edit Mode generator for the P1 vertical slice. It runs the P0 grey-box build, then adds the story systems, the title screen, the settings menu, the Cinemachine chase camera, the Act I set pieces (lighthouse, cave, buoys, reeds, salvage, reefs, Varro's cutter) and the interior scenes.</summary>
    /// <remarks>Usage: Tools > Signal State > P1 > Build Vertical Slice Scenes. Everything is saved into scenes and assets and is hand-editable afterwards; nothing is built at runtime (AGENTS.md §6).
    /// Notes: re-running overwrites the generated scenes. Positions are blockout placement for Fisher's Reach, not game rules.</remarks>
    public static class VerticalSliceBuilder
    {
        private const string Root = "Assets/_Game";
        private const string Scenes = Root + "/Scenes";
        private const string Prefabs = Root + "/Prefabs";
        private const string Data = Root + "/Data";
        private const string Mats = Root + "/Art/Materials";
        private const string StoryData = Data + "/Story";
        private static readonly string[] Interiors = { "Int_Lighthouse", "Int_InterrogationRoom", "Int_Archive" };

        // Fisher's Reach blockout points (see P0SceneBuilder.Anchors: Lighthouse Point is the north-west island, Gull Haven the north-east).
        private static readonly Vector3 CaveMouth = new Vector3(-126f, 0f, 126f);
        private static readonly Vector3 Bay = new Vector3(-38f, 0f, 38f);
        private static readonly Vector3[] Buoys = { new Vector3(-160f, 0f, 40f), new Vector3(-95f, 0f, 12f) };
        private static readonly Vector3 Reeds = new Vector3(128f, 0f, 42f);

        [MenuItem("Tools/Signal State/P1/Build Vertical Slice Scenes")]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            StoryCompiler.Compile();
            P0SceneBuilder.BuildAll();
            AudioLinker.LinkAll();
            Directory.CreateDirectory(StoryData);
            AssetDatabase.Refresh();
            MakeMaterials();
            BuildPrefabs();
            var comics = ComicLibrary();
            var cues = CueLibrary();
            AugmentCore(cues);
            AugmentUI(comics);
            AugmentBoot();
            AugmentDistrict();
            BuildInteriors();
            AddToBuildSettings();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene($"{Scenes}/District_FishersReach.unity");
            Debug.Log("[P1] Vertical slice scenes built and saved.");
        }

        // ---------- helpers ----------

        private static GameSession Session => AssetDatabase.LoadAssetAtPath<GameSession>(HouseholdAuthoring.SessionPath);
        private static InputActionAsset Actions => AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        private static Material M(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{Mats}/M_{name}.mat");

        private static void Set(Object target, string field, object value)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            if (p == null) { Debug.LogError($"[P1] {target.GetType().Name}.{field} not found"); return; }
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

        private static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat, bool keepCollider = false)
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

        private static Material Mat(string name, Color colour, Color? emission = null, float outline = 0.06f)
        {
            string path = $"{Mats}/M_{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("SignalState/Toon")); AssetDatabase.CreateAsset(m, path); }
            m.enableInstancing = true;
            m.SetColor("_BaseColor", colour);
            if (emission.HasValue) m.SetColor("_EmissionColor", emission.Value);
            m.SetFloat("_OutlineWidth", outline);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static void MakeMaterials()
        {
            Mat("Stone", new Color(0.55f, 0.53f, 0.5f));
            Mat("Wood", new Color(0.45f, 0.32f, 0.22f));
            Mat("Plaster", new Color(0.8f, 0.76f, 0.66f), null, 0.03f);
            Mat("Floor", new Color(0.36f, 0.27f, 0.2f), null, 0.02f);
            Mat("Reed", new Color(0.55f, 0.6f, 0.35f), null, 0.01f);
            Mat("Beacon", new Color(1f, 0.75f, 0.3f), new Color(2.4f, 1.4f, 0.4f), 0.01f);
            Mat("Warning", new Color(0.95f, 0.35f, 0.15f), new Color(1.6f, 0.4f, 0.1f), 0.01f);
            Mat("Steel", new Color(0.4f, 0.42f, 0.45f));
            Mat("Paper", new Color(0.92f, 0.88f, 0.78f), null, 0.01f);
        }

        private static Light PointLight(Transform parent, Vector3 localPos, Color colour, float range, float intensity)
        {
            var l = new GameObject("Light").AddComponent<Light>();
            l.transform.SetParent(parent, false);
            l.transform.localPosition = localPos;
            l.type = LightType.Point; l.color = colour; l.range = range; l.intensity = intensity; l.shadows = LightShadows.None;
            return l;
        }

        private static CinemachineCamera Vcam(string name, Transform parent, Vector3 pos, Vector3 lookAt, float fov = 45f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.LookAt(lookAt);
            var cam = go.AddComponent<CinemachineCamera>();
            cam.Lens.FieldOfView = fov;
            cam.Lens.NearClipPlane = 0.1f;
            cam.Lens.FarClipPlane = 200f;
            cam.Priority = 0;
            return cam;
        }

        // ---------- prefabs and data ----------

        private static void BuildPrefabs()
        {
            var session = Session;
            var decoy = new GameObject("DecoyBuoy");
            Prim(PrimitiveType.Sphere, "Float", decoy.transform, new Vector3(0f, 0.4f, 0f), new Vector3(1.2f, 1f, 1.2f), M("Warning"));
            Prim(PrimitiveType.Cylinder, "Pole", decoy.transform, new Vector3(0f, 1.6f, 0f), new Vector3(0.1f, 1.2f, 0.1f), M("Hull"));
            PointLight(decoy.transform, new Vector3(0f, 2.9f, 0f), new Color(1f, 0.6f, 0.3f), 14f, 3f);
            var decoyPrefab = PrefabUtility.SaveAsPrefabAsset(decoy, Prefabs + "/DecoyBuoy.prefab");
            Object.DestroyImmediate(decoy);

            string boatPath = Prefabs + "/TheLantern.prefab";
            var boat = PrefabUtility.LoadPrefabContents(boatPath);
            var launcher = boat.GetComponent<GadgetLauncher>() ?? boat.AddComponent<GadgetLauncher>();
            Set(launcher, "session", session); Set(launcher, "actions", Actions); Set(launcher, "decoyBuoyPrefab", decoyPrefab);
            PrefabUtility.SaveAsPrefabAsset(boat, boatPath);
            PrefabUtility.UnloadPrefabContents(boat);

            var salvage = new GameObject("Salvage");
            var body = new GameObject("Body");
            body.transform.SetParent(salvage.transform, false);
            Prim(PrimitiveType.Cube, "Crate", body.transform, new Vector3(0f, 0.3f, 0f), new Vector3(1.4f, 1f, 1.4f), M("Wood"));
            Prim(PrimitiveType.Cube, "Crate2", body.transform, new Vector3(1.1f, 0.15f, 0.4f), new Vector3(1f, 0.7f, 1f), M("Wood"));
            var beacon = Prim(PrimitiveType.Cylinder, "LookoutBeacon", salvage.transform, new Vector3(0f, 6f, 0f), new Vector3(0.35f, 6f, 0.35f), M("Beacon"));
            beacon.SetActive(false);
            salvage.AddComponent<SalvagePickup>().Configure(session, "salvage", 15, beacon, body);
            PrefabUtility.SaveAsPrefabAsset(salvage, Prefabs + "/Salvage.prefab");
            Object.DestroyImmediate(salvage);

            var reef = new GameObject("Reef");
            var box = reef.AddComponent<BoxCollider>();
            box.isTrigger = true; box.center = new Vector3(0f, 1f, 0f); box.size = new Vector3(12f, 3f, 8f);
            Prim(PrimitiveType.Sphere, "Rock1", reef.transform, new Vector3(-2f, -0.2f, 0f), new Vector3(4f, 1.2f, 3f), M("Stone"));
            Prim(PrimitiveType.Sphere, "Rock2", reef.transform, new Vector3(3f, -0.35f, 1f), new Vector3(3f, 1f, 2.5f), M("Stone"));
            var warn = Prim(PrimitiveType.Cylinder, "PellWarning", reef.transform, new Vector3(0f, 4f, 0f), new Vector3(0.4f, 4f, 0.4f), M("Warning"));
            warn.SetActive(false);
            reef.AddComponent<ReefHazard>().Configure(session, warn);
            PrefabUtility.SaveAsPrefabAsset(reef, Prefabs + "/Reef.prefab");
            Object.DestroyImmediate(reef);
        }

        private static List<string> TagValues(string tag)
        {
            var ids = new SortedSet<string>();
            foreach (var file in Directory.GetFiles(StoryCompiler.InkFolder, "*.ink"))
                foreach (Match m in Regex.Matches(File.ReadAllText(file), "#" + tag + ":([a-z0-9_]+)"))
                    if (m.Groups[1].Value != "end") ids.Add(m.Groups[1].Value);
            return new List<string>(ids);
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a != null) return a;
            a = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(a, path);
            return a;
        }

        /// <summary>Adds an entry for every id the story uses that the library lacks (keeps assigned art and clips).</summary>
        private static void AddIds(Object library, string arrayField, IEnumerable<string> ids)
        {
            var so = new SerializedObject(library);
            var arr = so.FindProperty(arrayField);
            var have = new HashSet<string>();
            for (int i = 0; i < arr.arraySize; i++) have.Add(arr.GetArrayElementAtIndex(i).FindPropertyRelative("id").stringValue);
            foreach (var id in ids)
            {
                if (have.Contains(id)) continue;
                arr.arraySize++;
                var e = arr.GetArrayElementAtIndex(arr.arraySize - 1);
                e.FindPropertyRelative("id").stringValue = id;
                var vol = e.FindPropertyRelative("volume");
                if (vol != null) vol.floatValue = 1f;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(library);
        }

        private static ComicPanelLibrary ComicLibrary()
        {
            var lib = LoadOrCreate<ComicPanelLibrary>(StoryData + "/ComicPanels.asset");
            AddIds(lib, "panels", TagValues("panel"));
            return lib;
        }

        private static AudioCueLibrary CueLibrary()
        {
            var lib = LoadOrCreate<AudioCueLibrary>(StoryData + "/AudioCues.asset");
            var ids = new List<string>();
            foreach (var t in new[] { "music", "sfx", "vo" }) ids.AddRange(TagValues(t));
            AddIds(lib, "cues", ids);
            return lib;
        }

        // ---------- scenes ----------

        private static Scene Open(string name) => EditorSceneManager.OpenScene($"{Scenes}/{name}.unity", OpenSceneMode.Single);
        private static void SaveOpen(Scene s) => EditorSceneManager.SaveScene(s);

        private static void AugmentCore(AudioCueLibrary cues)
        {
            var s = Open("Core");
            var session = Session;
            var go = new GameObject("Story");
            var story = go.AddComponent<StoryDirector>();
            Set(story, "session", session);
            Set(story, "storyJson", AssetDatabase.LoadAssetAtPath<TextAsset>(StoryCompiler.JsonPath));
            var interiors = go.AddComponent<InteriorDirector>();
            Set(interiors, "session", session); Set(interiors, "story", story);
            var audio = go.AddComponent<StoryAudio>();
            Set(audio, "session", session); Set(audio, "story", story); Set(audio, "library", cues);
            Set(audio, "voices", AssetDatabase.LoadAssetAtPath<VoiceLibrary>(AudioLinker.VoicesPath));
            var gameplay = new GameObject("GameplayAudio").AddComponent<GameplayAudio>();
            Set(gameplay, "session", session); Set(gameplay, "storyAudio", audio); Set(gameplay, "cues", cues);
            foreach (var src in new[] { "musicA", "musicB", "effects", "voice" })
            {
                var child = new GameObject("Audio_" + src);
                child.transform.SetParent(go.transform, false);
                var a = child.AddComponent<AudioSource>();
                a.playOnAwake = false; a.spatialBlend = 0f; a.loop = src.StartsWith("music");
                Set(audio, src, a);
            }
            SaveOpen(s);
        }

        private static void AugmentUI(ComicPanelLibrary comics)
        {
            var s = Open("UI");
            var session = Session;
            var go = GameObject.Find("GameUI");
            var doc = go.GetComponent<UIDocument>();
            var dialogue = go.AddComponent<DialoguePanel>();
            Set(dialogue, "document", doc); Set(dialogue, "session", session); Set(dialogue, "actions", Actions); Set(dialogue, "comics", comics);
            var settings = go.AddComponent<SettingsPanel>();
            Set(settings, "document", doc); Set(settings, "session", session); Set(settings, "actions", Actions);
            Set(settings, "composer", go.GetComponent<ComposerPanel>());
            var applier = go.AddComponent<SettingsApplier>();
            Set(applier, "session", session); Set(applier, "actions", Actions);
            go.AddComponent<AudioSource>().playOnAwake = false;
            var clicks = go.AddComponent<UiSounds>();
            Set(clicks, "document", doc); Set(clicks, "session", session); Set(clicks, "cues", AssetDatabase.LoadAssetAtPath<AudioCueLibrary>(AudioLinker.CuesPath));
            SaveOpen(s);
        }

        private static void AugmentBoot()
        {
            var s = Open("Boot");
            var boot = GameObject.Find("Bootstrap").GetComponent<GameBootstrap>();
            Set(boot, "session", Session);
            var go = new GameObject("Title");
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(Data + "/UI/GamePanelSettings.asset");
            doc.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Root + "/UI/Title.uxml");
            doc.sortingOrder = 10;
            var music = go.AddComponent<AudioSource>();
            music.playOnAwake = false;
            var title = go.AddComponent<TitleMenu>();
            Set(title, "document", doc); Set(title, "bootstrap", boot);
            Set(title, "session", Session); Set(title, "cues", AssetDatabase.LoadAssetAtPath<AudioCueLibrary>(AudioLinker.CuesPath)); Set(title, "music", music);
            // A plain camera so the title has a dark background before the district loads.
            var cam = new GameObject("TitleCamera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.055f, 0.05f, 0.063f); cam.cullingMask = 0; cam.depth = -10;
            SaveOpen(s);
        }

        private static void AugmentDistrict()
        {
            var s = Open("District_FishersReach");
            var session = Session;
            var district = GameObject.Find("District_FishersReach").transform;
            var setRoot = new GameObject("ActI_SetPieces").transform;
            setRoot.SetParent(district, false);

            // The lighthouse on Lighthouse Point and the cave under it, where the Lantern hides.
            var lighthouse = new GameObject("Lighthouse").transform;
            lighthouse.SetParent(setRoot, false);
            lighthouse.position = new Vector3(-112f, 1f, 112f);
            Prim(PrimitiveType.Cylinder, "Tower", lighthouse, new Vector3(0f, 9f, 0f), new Vector3(5f, 9f, 5f), M("Plaster"), true);
            Prim(PrimitiveType.Cylinder, "Gallery", lighthouse, new Vector3(0f, 18.3f, 0f), new Vector3(6.4f, 0.3f, 6.4f), M("Hull"));
            Prim(PrimitiveType.Cylinder, "Lamp", lighthouse, new Vector3(0f, 19.6f, 0f), new Vector3(3f, 1.2f, 3f), M("Beacon"));
            Prim(PrimitiveType.Cylinder, "Cap", lighthouse, new Vector3(0f, 21.2f, 0f), new Vector3(3.6f, 0.5f, 3.6f), M("Roof"));
            PointLight(lighthouse, new Vector3(0f, 19.6f, 0f), new Color(1f, 0.8f, 0.5f), 60f, 4f);
            var cave = new GameObject("CaveMouth").transform;
            cave.SetParent(setRoot, false);
            cave.position = CaveMouth;
            Vector3 outDir = new Vector3(-1f, 0f, 1f).normalized;
            Prim(PrimitiveType.Cube, "RockLeft", cave, Quaternion.LookRotation(outDir) * new Vector3(-9f, 3f, -4f), new Vector3(6f, 8f, 10f), M("Stone"), true).transform.rotation = Quaternion.LookRotation(outDir);
            Prim(PrimitiveType.Cube, "RockRight", cave, Quaternion.LookRotation(outDir) * new Vector3(9f, 3f, -4f), new Vector3(6f, 8f, 10f), M("Stone"), true).transform.rotation = Quaternion.LookRotation(outDir);
            Prim(PrimitiveType.Cube, "RockArch", cave, Quaternion.LookRotation(outDir) * new Vector3(0f, 8f, -6f), new Vector3(24f, 3f, 8f), M("Stone")).transform.rotation = Quaternion.LookRotation(outDir);
            PointLight(cave, new Vector3(0f, 4f, 0f), new Color(1f, 0.7f, 0.4f), 16f, 2f);
            var prologueStart = new GameObject("PrologueStart").transform;
            prologueStart.SetParent(setRoot, false);
            prologueStart.position = CaveMouth + outDir * 6f;
            prologueStart.rotation = Quaternion.LookRotation((Buoys[0] - CaveMouth).normalized);

            // Two channel buoys lead to the bay ("past the second buoy").
            for (int i = 0; i < Buoys.Length; i++)
            {
                var b = new GameObject($"ChannelBuoy_{i + 1}").transform;
                b.SetParent(setRoot, false);
                b.position = Buoys[i];
                Prim(PrimitiveType.Cylinder, "Float", b, new Vector3(0f, 0.6f, 0f), new Vector3(1.6f, 0.8f, 1.6f), M("RegimeRed"));
                Prim(PrimitiveType.Cylinder, "Top", b, new Vector3(0f, 2.2f, 0f), new Vector3(0.3f, 1f, 0.3f), M("Hull"));
                PointLight(b, new Vector3(0f, 3.4f, 0f), new Color(1f, 0.4f, 0.3f), 18f, 2.5f);
            }

            // Reeds and the Coast Guard's fuel dump past Gull Haven (Pell).
            var reeds = new GameObject("Reeds_FuelDump").transform;
            reeds.SetParent(setRoot, false);
            reeds.position = Reeds;
            var rnd = new System.Random(48);
            for (int i = 0; i < 40; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = 4f + (float)rnd.NextDouble() * 12f;
                Prim(PrimitiveType.Cylinder, "Reed", reeds, new Vector3(Mathf.Cos(a) * r, 1.5f, Mathf.Sin(a) * r), new Vector3(0.12f, 1.5f + (float)rnd.NextDouble(), 0.12f), M("Reed"));
            }
            Prim(PrimitiveType.Cylinder, "FuelDrum1", reeds, new Vector3(14f, 1f, -6f), new Vector3(1.2f, 1f, 1.2f), M("Steel"));
            Prim(PrimitiveType.Cylinder, "FuelDrum2", reeds, new Vector3(15.5f, 1f, -4.5f), new Vector3(1.2f, 1f, 1.2f), M("Steel"));
            Prim(PrimitiveType.Cube, "Jetty", reeds, new Vector3(8f, 0.3f, -4f), new Vector3(10f, 0.4f, 2.5f), M("Wood"));

            // Story goals with their markers (shown only while the story waits for them).
            StoryGoal Goal(string name, string evt, Vector3 pos, float radius, bool stop)
            {
                var g = new GameObject("Goal_" + name);
                g.transform.SetParent(setRoot, false);
                g.transform.position = pos;
                var marker = new GameObject("Marker");
                marker.transform.SetParent(g.transform, false);
                Prim(PrimitiveType.Cylinder, "Pillar", marker.transform, new Vector3(0f, 10f, 0f), new Vector3(0.6f, 10f, 0.6f), M("Beacon"));
                Prim(PrimitiveType.Cylinder, "Ring", marker.transform, new Vector3(0f, 0.05f, 0f), new Vector3(radius * 2f, 0.02f, radius * 2f), M("Lantern"));
                PointLight(marker.transform, new Vector3(0f, 6f, 0f), new Color(1f, 0.75f, 0.35f), radius * 2f, 3f);
                marker.SetActive(false);
                var goal = g.AddComponent<StoryGoal>();
                goal.Configure(evt, radius, stop, marker);
                return goal;
            }
            var goals = new[]
            {
                Goal("Bay", "arrived_bay", Bay, 14f, false),
                Goal("CaveRefuge", "escaped_fog", CaveMouth + outDir * 6f, 16f, false),
                Goal("FuelDump", "docked", Reeds + new Vector3(4f, 0f, -8f), 12f, true),
            };

            // Varro's cutter: switched on by the fog chase.
            var ctl = Object.FindFirstObjectByType<LanternBoatController>();
            var registry = district.GetComponent<HouseRegistry>();
            var varroGo = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/PatrolCutter.prefab"), s);
            varroGo.name = "VarroCutter";
            varroGo.transform.SetParent(setRoot, false);
            varroGo.transform.position = new Vector3(0f, 0f, 200f);
            varroGo.transform.localScale = new Vector3(1.25f, 1.25f, 1.25f);
            var varro = varroGo.GetComponent<PatrolAI>();
            varro.Configure(session, new Transform[0], ctl, registry, varroGo.transform.Find("Searchlight"));
            EditorUtility.SetDirty(varro);
            varroGo.SetActive(false);

            var director = new GameObject("SetPieceDirector").AddComponent<SetPieceDirector>();
            director.transform.SetParent(setRoot, false);
            director.Configure(session, goals, prologueStart, varro);
            EditorUtility.SetDirty(director);

            // Salvage on the water and reefs in the shallows (Pell sees both from the lookout).
            var salvageRoot = new GameObject("Salvage").transform;
            salvageRoot.SetParent(setRoot, false);
            Vector3[] salvageAt = { new Vector3(-20f, 0f, -120f), new Vector3(160f, 0f, -40f), new Vector3(-180f, 0f, -60f), new Vector3(30f, 0f, 150f), new Vector3(200f, 0f, 170f), new Vector3(-60f, 0f, 220f) };
            for (int i = 0; i < salvageAt.Length; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/Salvage.prefab"), s);
                go.name = $"Salvage_{i + 1}";
                go.transform.SetParent(salvageRoot, false);
                go.transform.position = salvageAt[i];
                var pickup = go.GetComponent<SalvagePickup>();
                Set(pickup, "id", $"fishers_reach_salvage_{i + 1}");
            }
            var reefRoot = new GameObject("Reefs").transform;
            reefRoot.SetParent(setRoot, false);
            Vector3[] reefAt = { new Vector3(-140f, 0f, -10f), new Vector3(150f, 0f, 10f), new Vector3(60f, 0f, -150f) };
            for (int i = 0; i < reefAt.Length; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/Reef.prefab"), s);
                go.name = $"Reef_{i + 1}";
                go.transform.SetParent(reefRoot, false);
                go.transform.position = reefAt[i];
                go.transform.rotation = Quaternion.Euler(0f, i * 47f, 0f);
            }

            // Cinemachine: the main camera gets a brain; a chase camera follows the Lantern (replaces BoatCamera).
            var cam = Camera.main;
            var old = cam.GetComponent<BoatCamera>();
            if (old != null) Object.DestroyImmediate(old);
            var brain = cam.gameObject.AddComponent<CinemachineBrain>();
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
            var chase = Vcam("CM_Chase", null, cam.transform.position, ctl.transform.position, 50f);
            chase.Lens.FarClipPlane = 1000f;
            chase.Priority = 10;
            chase.Follow = ctl.transform;
            chase.LookAt = ctl.transform;
            var follow = chase.gameObject.AddComponent<CinemachineFollow>();
            follow.FollowOffset = new Vector3(0f, 22f, -30f);
            var tracker = follow.TrackerSettings;
            tracker.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.LockToTargetWithWorldUp;
            tracker.PositionDamping = new Vector3(0.3f, 0.3f, 0.3f);
            tracker.RotationDamping = new Vector3(0f, 1.2f, 0f);
            follow.TrackerSettings = tracker;
            var composer = chase.gameObject.AddComponent<CinemachineRotationComposer>();
            composer.TargetOffset = new Vector3(0f, 0f, 8f);
            composer.Damping = new Vector2(0.4f, 0.4f);
            SaveOpen(s);
        }

        // ---------- interiors ----------

        private static Transform Room(string name, Vector3 origin, Vector3 size, Material wall, Material floor)
        {
            var root = new GameObject(name).transform;
            root.position = origin;
            float w = size.x, h = size.y, d = size.z;
            Prim(PrimitiveType.Cube, "Floor", root, new Vector3(0f, -0.1f, 0f), new Vector3(w, 0.2f, d), floor);
            Prim(PrimitiveType.Cube, "Ceiling", root, new Vector3(0f, h + 0.1f, 0f), new Vector3(w, 0.2f, d), wall);
            Prim(PrimitiveType.Cube, "WallN", root, new Vector3(0f, h / 2f, d / 2f), new Vector3(w, h, 0.2f), wall);
            Prim(PrimitiveType.Cube, "WallS", root, new Vector3(0f, h / 2f, -d / 2f), new Vector3(w, h, 0.2f), wall);
            Prim(PrimitiveType.Cube, "WallE", root, new Vector3(w / 2f, h / 2f, 0f), new Vector3(0.2f, h, d), wall);
            Prim(PrimitiveType.Cube, "WallW", root, new Vector3(-w / 2f, h / 2f, 0f), new Vector3(0.2f, h, d), wall);
            return root;
        }

        private static InteriorSet.Spot Spot(string id, CinemachineCamera cam) => new InteriorSet.Spot { id = id, camera = cam };

        private static void BuildInteriors()
        {
            // Each interior sits far from the district so the two never overlap on screen.
            {
                var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var room = Room("Int_Lighthouse", new Vector3(3000f, 0f, 0f), new Vector3(9f, 4f, 9f), M("Plaster"), M("Floor"));
                Prim(PrimitiveType.Cube, "MapTable", room, new Vector3(0f, 0.85f, 0f), new Vector3(3.2f, 0.12f, 2f), M("Wood"));
                Prim(PrimitiveType.Cube, "Chart", room, new Vector3(0f, 0.92f, 0f), new Vector3(2.8f, 0.02f, 1.6f), M("Paper"));
                Prim(PrimitiveType.Cube, "TableLegs", room, new Vector3(0f, 0.4f, 0f), new Vector3(2.8f, 0.8f, 1.6f), M("Hull"));
                Prim(PrimitiveType.Cube, "RadioSet", room, new Vector3(3.6f, 1.1f, 2.8f), new Vector3(1.4f, 1f, 0.8f), M("Hull"));
                Prim(PrimitiveType.Cube, "Stairs", room, new Vector3(-3.4f, 1.5f, 3f), new Vector3(1.6f, 3f, 2.4f), M("Wood"));
                Prim(PrimitiveType.Sphere, "TableLamp", room, new Vector3(1.1f, 1.1f, 0.5f), Vector3.one * 0.3f, M("Beacon"));
                PointLight(room, new Vector3(1.1f, 1.6f, 0.5f), new Color(1f, 0.75f, 0.45f), 9f, 2.5f);
                PointLight(room, new Vector3(3.6f, 2.2f, 2.6f), new Color(0.6f, 0.8f, 1f), 4f, 1f);
                var cam = Vcam("CM_WarRoom", room, room.position + new Vector3(-2.6f, 3.2f, -3.6f), room.position + new Vector3(0.4f, 0.8f, 0.6f));
                room.gameObject.AddComponent<InteriorSet>().Configure(new[] { Spot("lighthouse", cam) });
                EditorSceneManager.SaveScene(s, $"{Scenes}/Int_Lighthouse.unity");
            }
            {
                var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var root = new GameObject("Int_InterrogationRoom").transform;
                var room = Room("Interrogation", new Vector3(3100f, 0f, 0f), new Vector3(6f, 3.4f, 6f), M("Regime"), M("Steel"));
                room.SetParent(root, true);
                Prim(PrimitiveType.Cube, "Table", room, new Vector3(0f, 0.8f, 0f), new Vector3(1.8f, 0.1f, 1f), M("Steel"));
                Prim(PrimitiveType.Cube, "ChairWren", room, new Vector3(0f, 0.45f, -1.1f), new Vector3(0.6f, 0.9f, 0.6f), M("Wood"));
                Prim(PrimitiveType.Cube, "ChairMarr", room, new Vector3(0f, 0.45f, 1.1f), new Vector3(0.6f, 0.9f, 0.6f), M("Wood"));
                Prim(PrimitiveType.Cube, "TeaTray", room, new Vector3(0.5f, 0.88f, 0.1f), new Vector3(0.5f, 0.04f, 0.35f), M("Paper"));
                Prim(PrimitiveType.Sphere, "Bulb", room, new Vector3(0f, 2.8f, 0f), Vector3.one * 0.25f, M("Beacon"));
                PointLight(room, new Vector3(0f, 2.7f, 0f), new Color(1f, 0.92f, 0.75f), 7f, 3f);
                var interrogation = Vcam("CM_Interrogation", room, room.position + new Vector3(-2.2f, 1.8f, -2.4f), room.position + new Vector3(0f, 1f, 0.2f));
                var cell = Room("Cell", new Vector3(3100f, 0f, 20f), new Vector3(3.5f, 3f, 4f), M("Stone"), M("Stone"));
                cell.SetParent(root, true);
                Prim(PrimitiveType.Cube, "Bunk", cell, new Vector3(1.1f, 0.4f, 0.6f), new Vector3(1f, 0.2f, 2.4f), M("Wood"));
                Prim(PrimitiveType.Cube, "Window", cell, new Vector3(0f, 2.3f, 1.95f), new Vector3(0.6f, 0.4f, 0.12f), M("Beacon"));
                Prim(PrimitiveType.Cube, "PrisonRadio", cell, new Vector3(-1.2f, 1.6f, 1.8f), new Vector3(0.5f, 0.35f, 0.25f), M("Hull"));
                PointLight(cell, new Vector3(0f, 2.2f, 1.4f), new Color(0.55f, 0.65f, 0.9f), 5f, 1.5f);
                var cellCam = Vcam("CM_Cell", cell, cell.position + new Vector3(-1.4f, 2.4f, -1.7f), cell.position + new Vector3(0.6f, 0.6f, 0.8f), 55f);
                root.gameObject.AddComponent<InteriorSet>().Configure(new[] { Spot("interrogation", interrogation), Spot("cell", cellCam) });
                EditorSceneManager.SaveScene(s, $"{Scenes}/Int_InterrogationRoom.unity");
            }
            {
                var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var room = Room("Int_Archive", new Vector3(3200f, 0f, 0f), new Vector3(8f, 3.2f, 6f), M("Plaster"), M("Floor"));
                for (int i = 0; i < 4; i++)
                    Prim(PrimitiveType.Cube, "Shelf" + i, room, new Vector3(-3f + i * 2f, 1.4f, 2.5f), new Vector3(1.6f, 2.8f, 0.6f), M("Wood"));
                Prim(PrimitiveType.Cube, "Desk", room, new Vector3(0f, 0.75f, -0.5f), new Vector3(2.2f, 0.1f, 1.1f), M("Wood"));
                Prim(PrimitiveType.Cylinder, "TapeReelL", room, new Vector3(-0.4f, 0.95f, -0.5f), new Vector3(0.5f, 0.03f, 0.5f), M("Hull"));
                Prim(PrimitiveType.Cylinder, "TapeReelR", room, new Vector3(0.4f, 0.95f, -0.5f), new Vector3(0.5f, 0.03f, 0.5f), M("Hull"));
                PointLight(room, new Vector3(0.6f, 1.6f, -0.6f), new Color(0.95f, 0.85f, 0.65f), 7f, 2.5f);
                var cam = Vcam("CM_Archive", room, room.position + new Vector3(-1.8f, 1.9f, -2.6f), room.position + new Vector3(0f, 0.9f, -0.4f));
                room.gameObject.AddComponent<InteriorSet>().Configure(new[] { Spot("archive", cam) });
                EditorSceneManager.SaveScene(s, $"{Scenes}/Int_Archive.unity");
            }
        }

        private static void AddToBuildSettings()
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var name in Interiors)
            {
                string path = $"{Scenes}/{name}.unity";
                if (list.Exists(x => x.path == path)) continue;
                list.Add(new EditorBuildSettingsScene(path, true));
            }
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
