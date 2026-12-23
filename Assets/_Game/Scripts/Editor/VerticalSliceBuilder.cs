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
    /// Notes: the menu asks before replacing anything that exists (<see cref="SceneBuildChoice"/>), and Rebuild One Scene regenerates a single scene; a replaced scene loses its hand edits. Positions are blockout placement for Fisher's Reach, not game rules.</remarks>
    public static class VerticalSliceBuilder
    {
        private const string Root = "Assets/_Game";
        private const string Scenes = Root + "/Scenes";
        private const string Prefabs = Root + "/Prefabs";
        private const string Data = Root + "/Data";
        private const string Mats = Root + "/Art/Materials";
        private const string StoryData = Data + "/Story";
        private static readonly string[] Interiors = { "Int_Lighthouse", "Int_InterrogationRoom", "Int_Archive", "Int_Landmarks" };

        // Fisher's Reach blockout points (see P0SceneBuilder.Anchors: Lighthouse Point is the north-west island, Gull Haven the north-east).
        private static readonly Vector3 CaveMouth = new Vector3(-126f, 0f, 126f);
        private static readonly Vector3 Bay = new Vector3(-38f, 0f, 38f);
        private static readonly Vector3[] Buoys = { new Vector3(-160f, 0f, 40f), new Vector3(-95f, 0f, 12f) };
        private static readonly Vector3 Reeds = new Vector3(128f, 0f, 42f);
        /// <summary>Wrecks: which salvage ground each one marks, where it lies from the flotsam, and its heading.</summary>
        public static readonly int[] WreckAt = { 0, 2, 4 };
        public static readonly Vector3[] WreckOffset = { new Vector3(8f, 0f, 3f), new Vector3(-7f, 0f, 5f), new Vector3(6f, 0f, -7f) };
        public static readonly float[] WreckYaw = { 35f, 200f, 110f };

        /// <summary>The Prologue start: metres out from the cave mouth, and the bow's heading (west-south-west, along the shore toward the first buoy).</summary>
        public const float PrologueStartOut = 12f;
        public static readonly Vector3 PrologueStartHeading = new Vector3(-0.8f, 0f, -0.6f);

        /// <summary>Every scene the P1 build generates: the grey-box scenes and the interiors.</summary>
        public static IReadOnlyList<string> SceneNames
        {
            get { var all = new List<string>(P0SceneBuilder.SceneNames); all.AddRange(Interiors); return all; }
        }

        [MenuItem("Tools/Signal State/P1/Build Vertical Slice Scenes")]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!SceneBuildChoice.Ask(SceneNames, out var build, out bool rebuildPrefabs)) return;
            Build(build, rebuildPrefabs);
            EditorSceneManager.OpenScene($"{Scenes}/District_FishersReach.unity");
            Debug.Log($"[P1] Vertical slice scenes built and saved: {(build.Count == 0 ? "none" : string.Join(", ", build))}.");
        }

        /// <summary>Purpose: generate the named scenes (grey-box layer, then the vertical-slice layer on top) and leave every other scene untouched.</summary>
        /// <remarks>Usage: from the menus here, or from a script with <see cref="SceneBuildChoice.Missing"/>. Replaces the open scene; the caller saves first.</remarks>
        /// <param name="build">Scene names from <see cref="SceneNames"/>.</param>
        /// <param name="rebuildPrefabs">Overwrite generated prefabs and materials too.</param>
        public static void Build(HashSet<string> build, bool rebuildPrefabs)
        {
            StoryCompiler.Compile();
            rebuildPrefabs = P0SceneBuilder.Build(build, rebuildPrefabs);
            AudioLinker.LinkAll();
            Directory.CreateDirectory(StoryData);
            AssetDatabase.Refresh();
            if (rebuildPrefabs || !File.Exists(Prefabs + "/DecoyBuoy.prefab") || !File.Exists(Prefabs + "/Salvage.prefab") || !File.Exists(Prefabs + "/Reef.prefab"))
            {
                MakeMaterials();
                BuildPrefabs();
            }
            var comics = ComicLibrary();
            var cues = CueLibrary();
            if (build.Contains("Core")) AugmentCore(cues);
            if (build.Contains("UI")) AugmentUI(comics);
            if (build.Contains("Boot")) AugmentBoot();
            if (build.Contains("District_FishersReach")) AugmentDistrict();
            BuildInteriors(build);
            AddToBuildSettings();
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Tools/Signal State/Rebuild One Scene/Boot")] private static void RebuildBoot() => RebuildOne("Boot");
        [MenuItem("Tools/Signal State/Rebuild One Scene/Core")] private static void RebuildCore() => RebuildOne("Core");
        [MenuItem("Tools/Signal State/Rebuild One Scene/UI")] private static void RebuildUI() => RebuildOne("UI");
        [MenuItem("Tools/Signal State/Rebuild One Scene/District_FishersReach")] private static void RebuildDistrict() => RebuildOne("District_FishersReach");
        [MenuItem("Tools/Signal State/Rebuild One Scene/Int_Lighthouse")] private static void RebuildLighthouse() => RebuildOne("Int_Lighthouse");
        [MenuItem("Tools/Signal State/Rebuild One Scene/Int_InterrogationRoom")] private static void RebuildInterrogation() => RebuildOne("Int_InterrogationRoom");
        [MenuItem("Tools/Signal State/Rebuild One Scene/Int_Archive")] private static void RebuildArchive() => RebuildOne("Int_Archive");
        [MenuItem("Tools/Signal State/Rebuild One Scene/Int_Landmarks")] private static void RebuildLandmarks() => RebuildOne("Int_Landmarks");

        /// <summary>Purpose: regenerate one scene and nothing else, after asking; then reopen the scene that was open.</summary>
        private static void RebuildOne(string scene)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() || !SceneBuildChoice.ConfirmOne(scene)) return;
            string previous = SceneManager.GetActiveScene().path;
            Build(new HashSet<string> { scene }, false);
            EditorSceneManager.OpenScene(string.IsNullOrEmpty(previous) ? $"{Scenes}/{scene}.unity" : previous, OpenSceneMode.Single);
            Debug.Log($"[P1] Rebuilt {scene}.");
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
            SettingsSceneSetup.UI();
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
            SettingsSceneSetup.Boot();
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
            var kit = FishersReachArt.M("Kit");
            var tower = InteriorArt.Place("Tower", lighthouse, ArtKit.Lighthouse(), kit, Vector3.zero, 225f);
            tower.AddComponent<MeshCollider>().sharedMesh = tower.GetComponent<MeshFilter>().sharedMesh;
            InteriorArt.Place("Lamp", lighthouse, ArtKit.LighthouseLamp(), FishersReachArt.M("InteriorGlow"), Vector3.zero, 0f, false);
            PointLight(lighthouse, new Vector3(0f, 19.6f, 0f), new Color(1f, 0.8f, 0.5f), 60f, 4f);
            var cave = new GameObject("CaveMouth").transform;
            cave.SetParent(setRoot, false);
            cave.position = CaveMouth;
            Vector3 outDir = new Vector3(-1f, 0f, 1f).normalized;
            // Sea cliffs and an overhang of modelled rock (ArtKit) around the cave mouth.
            void CaveRock(string name, int variant, Vector3 local, Vector3 scale, float yaw)
            {
                var rock = InteriorArt.Place(name, cave, ArtKit.RockMesh(variant), kit, Vector3.zero);
                rock.transform.position = cave.position + Quaternion.LookRotation(outDir) * local;
                rock.transform.rotation = Quaternion.LookRotation(outDir) * Quaternion.Euler(0f, yaw, 0f);
                rock.transform.localScale = scale;
                rock.AddComponent<MeshCollider>().sharedMesh = rock.GetComponent<MeshFilter>().sharedMesh;
            }
            CaveRock("RockLeft", 0, new Vector3(-9f, -1f, -4f), new Vector3(3.2f, 3.6f, 3.6f), 20f);
            CaveRock("RockLeftLow", 2, new Vector3(-13f, -1.5f, 2f), new Vector3(2.4f, 2f, 2.4f), 70f);
            CaveRock("RockRight", 1, new Vector3(9f, -1f, -4f), new Vector3(3.2f, 3.8f, 3.6f), -30f);
            CaveRock("RockRightLow", 0, new Vector3(13f, -1.5f, 1f), new Vector3(2.2f, 1.8f, 2.6f), 140f);
            CaveRock("RockArch", 2, new Vector3(0f, 6.5f, -6f), new Vector3(7.5f, 1.6f, 3f), 0f);
            PointLight(cave, new Vector3(0f, 4f, 0f), new Color(1f, 0.7f, 0.4f), 16f, 2f);
            var prologueStart = new GameObject("PrologueStart").transform;
            prologueStart.SetParent(setRoot, false);
            // Clear of the cave rocks, bow to open water: a straight run ahead must not meet the cliff (checked in Play Mode).
            prologueStart.position = CaveMouth + outDir * PrologueStartOut;
            prologueStart.rotation = Quaternion.LookRotation(PrologueStartHeading.normalized);

            // Two channel buoys lead to the bay ("past the second buoy").
            for (int i = 0; i < Buoys.Length; i++)
            {
                var b = new GameObject($"ChannelBuoy_{i + 1}").transform;
                b.SetParent(setRoot, false);
                b.position = Buoys[i];
                InteriorArt.Place("Float", b, ArtKit.Buoy(), kit, Vector3.zero);
                InteriorArt.Place("Light", b, ArtKit.BuoyLight(), FishersReachArt.M("BuoyGlow"), Vector3.zero, 0f, false);
                PointLight(b, new Vector3(0f, 3.4f, 0f), new Color(1f, 0.4f, 0.3f), 18f, 2.5f);
            }

            // Reeds and the Coast Guard's fuel dump past Gull Haven (Pell).
            var reeds = new GameObject("Reeds_FuelDump").transform;
            reeds.SetParent(setRoot, false);
            reeds.position = Reeds;
            var rnd = new System.Random(48);
            for (int i = 0; i < 14; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = 4f + (float)rnd.NextDouble() * 12f;
                InteriorArt.Place("Reeds", reeds, ArtKit.Reeds(i % 4), kit, new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), (float)rnd.NextDouble() * 360f);
            }
            Prim(PrimitiveType.Cylinder, "FuelDrum1", reeds, new Vector3(14f, 1f, -6f), new Vector3(1.2f, 1f, 1.2f), M("Steel"));
            Prim(PrimitiveType.Cylinder, "FuelDrum2", reeds, new Vector3(15.5f, 1f, -4.5f), new Vector3(1.2f, 1f, 1.2f), M("Steel"));
            var jetty = FishersReachArt.Place("Pier", reeds, reeds.position + new Vector3(2f, -0.9f, -4f), Quaternion.Euler(0f, 90f, 0f));
            jetty.name = "Jetty";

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
            // A wreck marks three of the salvage grounds (GDD §7.6: salvage comes from shipwrecks); the flotsam drifts beside it.
            for (int i = 0; i < WreckAt.Length; i++)
                FishersReachArt.Place("Wreck", salvageRoot, salvageAt[WreckAt[i]] + WreckOffset[i], Quaternion.Euler(0f, WreckYaw[i], 0f)).name = $"Wreck_{i + 1}";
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
            SettingsSceneSetup.District();
            RegimeSceneSetup.District(0);
            CastSceneSetup.District();
            SaveOpen(s);
        }

        // ---------- interiors ----------

        private static InteriorSet.Spot Spot(string id, CinemachineCamera cam) => new InteriorSet.Spot { id = id, camera = cam };

        private static void BuildInteriors(HashSet<string> build)
        {
            // Each interior sits far from the district so the two never overlap on screen. Art: InteriorArt (modelled, vertex-coloured).
            InteriorArt.Materials(out var kit, out var shellMat, out var glass, out var glow);
            var steelShade = ArtKit.Steel; var warmShade = new Color(0.36f, 0.5f, 0.33f, 0f);
            if (build.Contains("Int_Lighthouse"))
            {
                // The round room at the foot of the lighthouse: the station's war room.
                var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                const float r = 4.6f, h = 4f;
                var room = InteriorArt.Shell("Int_Lighthouse", new Vector3(3000f, 0f, 0f), InteriorArt.RoundRoom("Lighthouse", r, h, 20), shellMat);
                InteriorArt.Place("Rug", room, InteriorArt.Rug(3.6f, 2.6f), kit, new Vector3(0f, 0f, 0.2f), 0f, false);
                InteriorArt.Place("MapTable", room, InteriorArt.Table("MapTable", 2.6f, 1.6f, 0.85f, InteriorArt.Panel, InteriorArt.PanelDark), kit, new Vector3(0f, 0f, 0.2f));
                InteriorArt.Place("Chart", room, InteriorArt.Chart(), kit, new Vector3(0f, 0.85f, 0.2f), 0f, false);
                var chair = InteriorArt.Chair("Chair", InteriorArt.PanelDark, new Color(0.55f, 0.22f, 0.18f, 0f));
                InteriorArt.Place("Chair", room, chair, kit, new Vector3(-0.4f, 0f, -0.85f), 8f);
                InteriorArt.Place("Chair", room, chair, kit, new Vector3(1.75f, 0f, 0.3f), -95f);
                InteriorArt.Place("RadioDesk", room, InteriorArt.RadioDesk(), kit, new Vector3(2.55f, 0f, 2.55f), 45f);
                InteriorArt.Place("RadioDial", room, InteriorArt.RadioGlow(), glow, new Vector3(2.55f, 0f, 2.55f), 45f, false);
                InteriorArt.Place("RadioChair", room, chair, kit, new Vector3(1.95f, 0f, 1.95f), 45f);
                float yaw;
                var p = InteriorArt.OnRoundWall(262f, r, 0.25f, 0f, out yaw); InteriorArt.Place("Bookcase", room, InteriorArt.Bookcase(1, 1.3f, 2.3f), kit, p, yaw);
                p = InteriorArt.OnRoundWall(285f, r, 0.25f, 0f, out yaw); InteriorArt.Place("Bookcase", room, InteriorArt.Bookcase(2, 1.3f, 2.3f), kit, p, yaw);
                p = InteriorArt.OnRoundWall(318f, r, 0.55f, 0f, out yaw); InteriorArt.Place("Crates", room, InteriorArt.Crates(), kit, p, yaw + 20f);
                p = InteriorArt.OnRoundWall(232f, r, 0.08f, 0f, out yaw); InteriorArt.Place("Door", room, InteriorArt.Door(false), kit, p, yaw);
                foreach (float a in new[] { 20f, 345f, 160f })
                {
                    p = InteriorArt.OnRoundWall(a, r, 0.06f, a == 160f ? 3.2f : 2.1f, out yaw);
                    InteriorArt.Place("Window", room, InteriorArt.WindowFrame(false), kit, p, yaw);
                    InteriorArt.Place("WindowGlass", room, InteriorArt.WindowGlass(), glass, p, yaw, false);
                }
                p = InteriorArt.OnRoundWall(300f, r, 0.04f, 2.1f, out yaw); InteriorArt.Place("PosterChart", room, InteriorArt.Poster(false), kit, p + Vector3.up * 0.4f, yaw);
                InteriorArt.Place("Lamp", room, InteriorArt.HangingLamp(1.55f, warmShade), kit, new Vector3(0f, h, 0.2f));
                InteriorArt.Place("LampBulb", room, InteriorArt.Bulb(1.55f), glow, new Vector3(0f, h, 0.2f), 0f, false);
                PointLight(room, new Vector3(0f, 2.05f, 0.2f), new Color(1f, 0.78f, 0.5f), 7f, 2.2f);
                PointLight(room, new Vector3(2.2f, 1.6f, 2.2f), new Color(0.6f, 0.8f, 1f), 3f, 0.8f);
                var cam = Vcam("CM_WarRoom", room, room.position + new Vector3(-2.6f, 3.2f, -3.6f), room.position + new Vector3(0.4f, 0.8f, 0.6f));
                room.gameObject.AddComponent<InteriorSet>().Configure(new[] { Spot("lighthouse", cam) });
                CastSceneSetup.Lighthouse();
                EditorSceneManager.SaveScene(s, $"{Scenes}/Int_Lighthouse.unity");
            }
            if (build.Contains("Int_InterrogationRoom"))
            {
                var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var root = new GameObject("Int_InterrogationRoom").transform;
                var room = InteriorArt.Shell("Interrogation", new Vector3(3100f, 0f, 0f), InteriorArt.BoxRoom("Interrogation", 6f, 3.4f, 6f, InteriorArt.Style.Regime), shellMat);
                room.SetParent(root, true);
                InteriorArt.Place("Table", room, InteriorArt.Table("SteelTable", 1.8f, 1f, 0.8f, ArtKit.Steel, ArtKit.Steel * 0.75f), kit, Vector3.zero);
                var chair = InteriorArt.Chair("RegimeChair", ArtKit.Steel * 0.8f, ArtKit.Wood);
                InteriorArt.Place("ChairWren", room, chair, kit, new Vector3(0f, 0f, -1.05f), 0f);
                InteriorArt.Place("ChairMarr", room, chair, kit, new Vector3(0f, 0f, 1.05f), 180f);
                InteriorArt.Place("TeaTray", room, InteriorArt.TeaTray(), kit, new Vector3(0.45f, 0.8f, 0.1f), 15f);
                InteriorArt.Place("FilingCabinet", room, InteriorArt.FilingCabinet(new Color(0.36f, 0.42f, 0.4f, 0f)), kit, new Vector3(2.4f, 0f, 2.62f));
                InteriorArt.Place("FilingCabinet", room, InteriorArt.FilingCabinet(new Color(0.36f, 0.42f, 0.4f, 0f)), kit, new Vector3(1.85f, 0f, 2.62f));
                InteriorArt.Place("Poster", room, InteriorArt.Poster(true), kit, new Vector3(-1.2f, 1.9f, 2.95f));
                InteriorArt.Place("Door", room, InteriorArt.Door(false), kit, new Vector3(1.8f, 0f, -2.94f), 180f);
                InteriorArt.Place("Window", room, InteriorArt.WindowFrame(true), kit, new Vector3(2.94f, 2f, 0f), 90f);
                InteriorArt.Place("WindowGlass", room, InteriorArt.WindowGlass(), glass, new Vector3(2.94f, 2f, 0f), 90f, false);
                InteriorArt.Place("Lamp", room, InteriorArt.HangingLamp(0.95f, steelShade), kit, new Vector3(0f, 3.4f, 0f));
                InteriorArt.Place("Bulb", room, InteriorArt.Bulb(0.95f), glow, new Vector3(0f, 3.4f, 0f), 0f, false);
                PointLight(room, new Vector3(0f, 2.2f, 0f), new Color(1f, 0.92f, 0.75f), 6f, 2.6f);
                var interrogation = Vcam("CM_Interrogation", room, room.position + new Vector3(-2.2f, 1.8f, -2.4f), room.position + new Vector3(0f, 1f, 0.2f));
                var cell = InteriorArt.Shell("Cell", new Vector3(3100f, 0f, 20f), InteriorArt.BoxRoom("Cell", 3.5f, 3f, 4f, InteriorArt.Style.Cell), shellMat);
                cell.SetParent(root, true);
                InteriorArt.Place("Bunk", cell, InteriorArt.Bunk(), kit, new Vector3(1.1f, 0f, 0.75f));
                InteriorArt.Place("Window", cell, InteriorArt.WindowFrame(true), kit, new Vector3(0f, 2.05f, 1.95f));
                InteriorArt.Place("WindowGlass", cell, InteriorArt.WindowGlass(), glass, new Vector3(0f, 2.05f, 1.95f), 0f, false);
                InteriorArt.Place("PrisonRadio", cell, InteriorArt.PrisonRadio(), kit, new Vector3(-1.4f, 1.45f, 1.82f));
                InteriorArt.Place("Door", cell, InteriorArt.Door(true), kit, new Vector3(-0.6f, 0f, -1.95f), 180f);
                PointLight(cell, new Vector3(0f, 2.2f, 1.4f), new Color(0.55f, 0.65f, 0.9f), 5f, 1.5f);
                var cellCam = Vcam("CM_Cell", cell, cell.position + new Vector3(-1.4f, 2.4f, -1.7f), cell.position + new Vector3(0.6f, 0.6f, 0.8f), 55f);
                root.gameObject.AddComponent<InteriorSet>().Configure(new[] { Spot("interrogation", interrogation), Spot("cell", cellCam) });
                EditorSceneManager.SaveScene(s, $"{Scenes}/Int_InterrogationRoom.unity");
            }
            if (build.Contains("Int_Archive"))
            {
                var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var room = InteriorArt.Shell("Int_Archive", new Vector3(3200f, 0f, 0f), InteriorArt.BoxRoom("Archive", 8f, 3.2f, 6f, InteriorArt.Style.Archive), shellMat);
                for (int i = 0; i < 4; i++)
                    InteriorArt.Place("Bookcase" + i, room, InteriorArt.Bookcase(10 + i, 1.7f, 2.6f), kit, new Vector3(-2.7f + i * 1.8f, 0f, 2.75f));
                InteriorArt.Place("FilingCabinet", room, InteriorArt.FilingCabinet(new Color(0.42f, 0.36f, 0.28f, 0f)), kit, new Vector3(3.65f, 0f, -0.9f), 90f);
                InteriorArt.Place("FilingCabinet", room, InteriorArt.FilingCabinet(new Color(0.42f, 0.36f, 0.28f, 0f)), kit, new Vector3(3.65f, 0f, -0.35f), 90f);
                InteriorArt.Place("Desk", room, InteriorArt.Table("Desk", 2.2f, 1.1f, 0.76f, InteriorArt.Panel, InteriorArt.PanelDark), kit, new Vector3(0f, 0f, -0.5f));
                InteriorArt.Place("TapeRecorder", room, InteriorArt.TapeRecorder(), kit, new Vector3(0f, 0.76f, -0.45f), 4f);
                InteriorArt.Place("Chair", room, InteriorArt.Chair("Chair", InteriorArt.PanelDark, new Color(0.55f, 0.22f, 0.18f, 0f)), kit, new Vector3(0.1f, 0f, -1.4f), -6f);
                InteriorArt.Place("Crates", room, InteriorArt.Crates(), kit, new Vector3(-3.2f, 0f, 1.5f), 30f);
                InteriorArt.Place("Window", room, InteriorArt.WindowFrame(false), kit, new Vector3(-3.94f, 1.8f, -0.5f), -90f);
                InteriorArt.Place("WindowGlass", room, InteriorArt.WindowGlass(), glass, new Vector3(-3.94f, 1.8f, -0.5f), -90f, false);
                InteriorArt.Place("Door", room, InteriorArt.Door(false), kit, new Vector3(2.2f, 0f, -2.94f), 180f);
                InteriorArt.Place("Lamp", room, InteriorArt.HangingLamp(1.15f, warmShade), kit, new Vector3(0.3f, 3.2f, -0.6f));
                InteriorArt.Place("Bulb", room, InteriorArt.Bulb(1.15f), glow, new Vector3(0.3f, 3.2f, -0.6f), 0f, false);
                PointLight(room, new Vector3(0.3f, 1.7f, -0.6f), new Color(0.95f, 0.85f, 0.65f), 7f, 2.5f);
                var cam = Vcam("CM_Archive", room, room.position + new Vector3(-1.8f, 1.9f, -2.6f), room.position + new Vector3(0f, 0.9f, -0.4f));
                room.gameObject.AddComponent<InteriorSet>().Configure(new[] { Spot("archive", cam) });
                EditorSceneManager.SaveScene(s, $"{Scenes}/Int_Archive.unity");
            }
            if (build.Contains("Int_Landmarks")) LandmarkInteriorScene();
        }

        /// <summary>Purpose: build and save Int_Landmarks: the inside of the Gull Haven meeting hall ("hall"), the Kettle Isle windmill ("mill") and the Netmakers' Row net loft ("loft").</summary>
        /// <remarks>Notes: replaces the open scene (like the other interior builders). Rooms match the outside buildings' footprints. No story scene uses these spots yet.</remarks>
        private static void LandmarkInteriorScene()
        {
            InteriorArt.Materials(out var kit, out var shellMat, out var glass, out var glow);
            var warmShade = new Color(0.36f, 0.5f, 0.33f, 0f);
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Int_Landmarks").transform;

            // Meeting hall: benches facing the speaker's stand, tall windows down both sides.
            var hall = InteriorArt.Shell("Hall", new Vector3(3300f, 0f, 0f), InteriorArt.BoxRoom("Hall", 5f, 4.2f, 8.6f, InteriorArt.Style.Lighthouse), shellMat);
            hall.SetParent(root, true);
            var bench = InteriorArt.Bench();
            for (int row = 0; row < 4; row++)
                foreach (float sx in new[] { -1.25f, 1.25f }) InteriorArt.Place("Bench", hall, bench, kit, new Vector3(sx, 0f, -2.6f + row * 1.15f), sx < 0f ? 3f : -3f);
            InteriorArt.Place("Lectern", hall, InteriorArt.Lectern(), kit, new Vector3(0f, 0f, 3.2f), 180f);
            InteriorArt.Place("Notice", hall, InteriorArt.Poster(false), kit, new Vector3(1.4f, 2.1f, 4.25f));
            foreach (float sx in new[] { -1f, 1f })
                foreach (float z in new[] { -2.2f, 0.4f, 3f })
                {
                    InteriorArt.Place("Window", hall, InteriorArt.WindowFrame(false), kit, new Vector3(sx * 2.44f, 2.3f, z), sx * 90f);
                    InteriorArt.Place("WindowGlass", hall, InteriorArt.WindowGlass(), glass, new Vector3(sx * 2.44f, 2.3f, z), sx * 90f, false);
                }
            InteriorArt.Place("Door", hall, InteriorArt.Door(false), kit, new Vector3(0f, 0f, -4.24f), 180f);
            foreach (float z in new[] { -1.6f, 1.8f })
            {
                InteriorArt.Place("Lamp", hall, InteriorArt.HangingLamp(1.3f, warmShade), kit, new Vector3(0f, 4.2f, z));
                InteriorArt.Place("Bulb", hall, InteriorArt.Bulb(1.3f), glow, new Vector3(0f, 4.2f, z), 0f, false);
                PointLight(hall, new Vector3(0f, 2.6f, z), new Color(1f, 0.8f, 0.55f), 7f, 2.2f);
            }
            var hallCam = Vcam("CM_Hall", hall, hall.position + new Vector3(-1.9f, 2.7f, -3.9f), hall.position + new Vector3(0.3f, 1.1f, 1.6f), 55f);

            // Windmill: the stone floor, round like the tower (the round room shell brings the stair up to the next floor).
            const float mr = 2.6f, mh = 3.6f;
            var mill = InteriorArt.Shell("Mill", new Vector3(3300f, 0f, 30f), InteriorArt.RoundRoom("Mill", mr, mh, 16), shellMat);
            mill.SetParent(root, true);
            InteriorArt.Place("Millstones", mill, InteriorArt.Millstones(mh), kit, new Vector3(0.2f, 0f, 0.3f), 20f);
            float yaw;
            var p = InteriorArt.OnRoundWall(110f, mr, 0.75f, 0f, out yaw); InteriorArt.Place("Sacks", mill, InteriorArt.Sacks(), kit, p, yaw);
            p = InteriorArt.OnRoundWall(165f, mr, 0.7f, 0f, out yaw); InteriorArt.Place("Sacks", mill, InteriorArt.Sacks(), kit, p, yaw + 40f);
            p = InteriorArt.OnRoundWall(250f, mr, 0.08f, 0f, out yaw); InteriorArt.Place("Door", mill, InteriorArt.Door(false), kit, p, yaw);
            p = InteriorArt.OnRoundWall(75f, mr, 0.06f, 2.1f, out yaw);
            InteriorArt.Place("Window", mill, InteriorArt.WindowFrame(false), kit, p, yaw);
            InteriorArt.Place("WindowGlass", mill, InteriorArt.WindowGlass(), glass, p, yaw, false);
            InteriorArt.Place("Lamp", mill, InteriorArt.HangingLamp(0.9f, warmShade), kit, new Vector3(1.3f, mh, -1.1f));
            InteriorArt.Place("Bulb", mill, InteriorArt.Bulb(0.9f), glow, new Vector3(1.3f, mh, -1.1f), 0f, false);
            PointLight(mill, new Vector3(1.3f, 2.4f, -1.1f), new Color(1f, 0.8f, 0.55f), 6f, 2.2f);
            var millCam = Vcam("CM_Mill", mill, mill.position + new Vector3(-1.5f, 2.5f, -1.75f), mill.position + new Vector3(0.5f, 1.1f, 0.6f), 68f);

            // Net loft: nets on the long wall, a heap being mended, a workbench.
            var loft = InteriorArt.Shell("Loft", new Vector3(3300f, 0f, 60f), InteriorArt.BoxRoom("Loft", 4f, 3f, 10.4f, InteriorArt.Style.Archive), shellMat);
            loft.SetParent(root, true);
            foreach (float z in new[] { -3.2f, 0f, 3.2f }) InteriorArt.Place("Net", loft, InteriorArt.HangingNet(2.6f), kit, new Vector3(1.94f, 0f, z), 90f);
            InteriorArt.Place("NetPile", loft, InteriorArt.NetPile(), kit, new Vector3(-0.2f, 0f, 0.6f), 25f);
            InteriorArt.Place("Workbench", loft, InteriorArt.Table("Workbench", 2.4f, 0.8f, 0.9f, InteriorArt.PlankA, InteriorArt.PanelDark), kit, new Vector3(-1.5f, 0f, 3f), 90f);
            InteriorArt.Place("Crates", loft, InteriorArt.Crates(), kit, new Vector3(-1.3f, 0f, -1.6f), 80f);
            InteriorArt.Place("Crates", loft, InteriorArt.Crates(), kit, new Vector3(1.2f, 0f, 4.5f), -30f);
            InteriorArt.Place("Ladder", loft, InteriorArt.Ladder(3f), kit, new Vector3(-0.6f, 0f, 5.05f), 180f);
            foreach (float z in new[] { -1.5f, 2.2f })
            {
                InteriorArt.Place("Window", loft, InteriorArt.WindowFrame(false), kit, new Vector3(-1.94f, 1.9f, z), -90f);
                InteriorArt.Place("WindowGlass", loft, InteriorArt.WindowGlass(), glass, new Vector3(-1.94f, 1.9f, z), -90f, false);
            }
            InteriorArt.Place("Door", loft, InteriorArt.Door(false), kit, new Vector3(0.6f, 0f, -5.14f), 180f);
            foreach (float z in new[] { -2f, 2.4f })
            {
                InteriorArt.Place("Lamp", loft, InteriorArt.HangingLamp(0.8f, warmShade), kit, new Vector3(-0.3f, 3f, z));
                InteriorArt.Place("Bulb", loft, InteriorArt.Bulb(0.8f), glow, new Vector3(-0.3f, 3f, z), 0f, false);
                PointLight(loft, new Vector3(-0.3f, 2f, z), new Color(1f, 0.8f, 0.55f), 6.5f, 2.2f);
            }
            var loftCam = Vcam("CM_Loft", loft, loft.position + new Vector3(-1.5f, 2.3f, -4.7f), loft.position + new Vector3(0.4f, 0.9f, 0.8f), 58f);

            root.gameObject.AddComponent<InteriorSet>().Configure(new[] { Spot("hall", hallCam), Spot("mill", millCam), Spot("loft", loftCam) });
            EditorSceneManager.SaveScene(s, $"{Scenes}/Int_Landmarks.unity");
        }

        /// <summary>Purpose: add the landmark interiors to a project that is already built, without rebuilding the other scenes: build Int_Landmarks, add it to the build list, and teach the Core scene's InteriorDirector its three spots.</summary>
        /// <remarks>Usage: Tools > Signal State > Art > Build Landmark Interiors. Saves the open scenes first, then reopens the scene that was open.</remarks>
        [MenuItem("Tools/Signal State/Art/Build Landmark Interiors")]
        public static void BuildLandmarkInteriors()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string previous = SceneManager.GetActiveScene().path;
            LandmarkInteriorScene();
            AddToBuildSettings();
            var core = EditorSceneManager.OpenScene($"{Scenes}/Core.unity", OpenSceneMode.Single);
            var director = Object.FindFirstObjectByType<InteriorDirector>();
            if (director != null)
            {
                var so = new SerializedObject(director);
                var list = so.FindProperty("interiors");
                foreach (string id in new[] { "hall", "mill", "loft" })
                {
                    bool known = false;
                    for (int i = 0; i < list.arraySize; i++) known |= list.GetArrayElementAtIndex(i).FindPropertyRelative("id").stringValue == id;
                    if (known) continue;
                    list.arraySize++;
                    var entry = list.GetArrayElementAtIndex(list.arraySize - 1);
                    entry.FindPropertyRelative("id").stringValue = id;
                    entry.FindPropertyRelative("scene").stringValue = "Int_Landmarks";
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.SaveScene(core);
            }
            if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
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
