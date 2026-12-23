using System.Collections.Generic;
using SignalState.Boat;
using SignalState.Broadcast;
using SignalState.Core;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SignalState.Editor
{
    /// <summary>Purpose: the Fisher's Reach art pass (Art Bible §3–§7): art materials, prop prefabs, house variants, island terrain with beaches and hills, shore foam, piers, moored boats, trees, rocks, quay clutter, lamp posts and the banded sky.</summary>
    /// <remarks>Usage: called by <see cref="P0SceneBuilder"/> while it builds the district (Tools > Signal State > P1 > Build Vertical Slice Scenes runs it all). Everything is saved into the scene as prefab instances, hand-editable afterwards.
    /// Notes: seeded, so a rebuild gives the same layout. Layout numbers are set dressing, not game rules.</remarks>
    public static class FishersReachArt
    {
        public const string Mats = "Assets/_Game/Art/Materials";
        public const string PrefabDir = "Assets/_Game/Prefabs/Art";
        public static readonly Vector3 LighthousePoint = new Vector3(-112f, 1f, 112f); // VerticalSliceBuilder places the lighthouse here

        // ---------- materials ----------

        public static Material Kit(string name, float outline, bool vertexColour = true, Color? emission = null, bool nightOnly = false, string shader = "SignalState/Toon")
        {
            string path = $"{Mats}/M_{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, path); }
            m.shader = Shader.Find(shader);
            m.enableInstancing = true;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
            if (m.HasProperty("_UseVertexColour")) m.SetFloat("_UseVertexColour", vertexColour ? 1f : 0f);
            if (m.HasProperty("_OutlineWidth")) m.SetFloat("_OutlineWidth", outline);
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", emission ?? Color.black);
            if (m.HasProperty("_NightEmission")) m.SetFloat("_NightEmission", nightOnly ? 1f : 0f);
            EditorUtility.SetDirty(m);
            return m;
        }

        /// <summary>Purpose: create or update every art material (house body uses M_House so HouseView's tint and saturation drive it).</summary>
        public static void Materials()
        {
            Kit("House", 0.06f);
            Kit("Kit", 0.05f);
            Kit("Hull", 0.08f);
            Kit("Terrain", 0f);
            // Small, thin props (long grass): kept out of the depth and normals textures, so the ink pass draws no line round them
            // (2 px of ink on a 10 cm blade turns the whole clump black at a distance).
            var soft = Kit("Soft", 0f);
            soft.SetShaderPassEnabled("DepthNormals", false);
            soft.SetShaderPassEnabled("DepthOnly", false);
            // Wake and spray particles: flat foam with no ink line round each patch. One colour from the material, not from vertex colour:
            // a particle system writes its own colour stream over the mesh's, which this shader does not read as paint.
            var fx = Kit("FoamFX", 0f, false);
            fx.SetColor("_BaseColor", new Color(ArtKit.Foam.r, ArtKit.Foam.g, ArtKit.Foam.b, 1f));
            fx.SetShaderPassEnabled("DepthNormals", false);
            fx.SetShaderPassEnabled("DepthOnly", false);
            Kit("Island", 0f).SetFloat("_TerrainMode", 1f); // island ground: the shader paints sand, grass, earth and rock from the mesh's masks
            Kit("Foam", 0f);
            Kit("Sheet", 0f); // sails and cloth: two-sided sheets cannot use the inverted-hull outline
            // [HDR] emission is not colour-converted by Unity, so the sRGB palette colour is made linear here; the factor lifts it over the bloom threshold while it stays amber.
            var win = Kit("Window", 0.01f, false, new Color(0.96f, 0.71f, 0.34f).linear * 1.5f, true);
            win.SetColor("_BaseColor", new Color(0.16f, 0.2f, 0.26f));
            var lamp = Kit("LampGlow", 0.01f, false, new Color(0.94f, 0.63f, 0.19f).linear * 1.9f, true);
            lamp.SetColor("_BaseColor", new Color(0.94f, 0.63f, 0.19f));
            var buoy = Kit("BuoyGlow", 0.01f, false, new Color(1f, 0.35f, 0.25f).linear * 1.9f, true);
            buoy.SetColor("_BaseColor", new Color(0.85f, 0.3f, 0.22f));
            var glow = Kit("InteriorGlow", 0f, false, new Color(1f, 0.72f, 0.38f).linear * 1.4f);
            glow.SetColor("_BaseColor", new Color(1f, 0.8f, 0.5f));
            Kit("Water", 0f, false, null, false, "SignalState/Water");
            Kit("Sky", 0f, false, null, false, "SignalState/Sky");
            AssetDatabase.SaveAssets();
        }

        public static Material M(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{Mats}/M_{name}.mat");

        // ---------- prefabs ----------

        private static GameObject MeshObject(string name, Transform parent, Mesh mesh, Material mat, bool shadows = true)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        /// <summary>Purpose: the house prefab's art: body (variant 0), glowing windows, porch lantern and shutters, with the child names HouseView and HouseholdAuthoring look up.</summary>
        public static GameObject HouseRoot(Material lanternMat, Material shutterMat)
        {
            var house = new GameObject("House");
            var body = MeshObject("Body", house.transform, ArtKit.HouseBody(0), M("House"));
            var box = body.AddComponent<BoxCollider>();
            box.center = ArtKit.HouseBoxCentre(0); box.size = ArtKit.HouseBoxSize(0);
            MeshObject("Windows", house.transform, ArtKit.HouseWindows(0), M("Window"), false);
            var lantern = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lantern.name = "Lantern";
            Object.DestroyImmediate(lantern.GetComponent<Collider>());
            lantern.transform.SetParent(house.transform, false);
            lantern.transform.localPosition = new Vector3(0f, 2.35f, 2.3f);
            lantern.transform.localScale = new Vector3(0.28f, 0.38f, 0.28f);
            lantern.GetComponent<Renderer>().sharedMaterial = lanternMat;
            var shutters = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shutters.name = "Shutters";
            Object.DestroyImmediate(shutters.GetComponent<Collider>());
            shutters.transform.SetParent(house.transform, false);
            shutters.transform.localPosition = new Vector3(0.9f, 1.65f, 2.12f);
            shutters.transform.localScale = new Vector3(1.25f, 1.15f, 0.08f);
            shutters.GetComponent<Renderer>().sharedMaterial = shutterMat;
            shutters.SetActive(false);
            return house;
        }

        /// <summary>Purpose: give a placed house one of the variants (prefab override of the body and window meshes).</summary>
        public static void ApplyVariant(HouseView view, int variant)
        {
            var body = view.transform.Find("Body");
            body.GetComponent<MeshFilter>().sharedMesh = ArtKit.HouseBody(variant);
            var box = body.GetComponent<BoxCollider>();
            box.center = ArtKit.HouseBoxCentre(variant); box.size = ArtKit.HouseBoxSize(variant);
            view.transform.Find("Windows").GetComponent<MeshFilter>().sharedMesh = ArtKit.HouseWindows(variant);
            PrefabUtility.RecordPrefabInstancePropertyModifications(body.GetComponent<MeshFilter>());
            PrefabUtility.RecordPrefabInstancePropertyModifications(box);
            PrefabUtility.RecordPrefabInstancePropertyModifications(view.transform.Find("Windows").GetComponent<MeshFilter>());
        }

        private static string Save(GameObject go)
        {
            if (!AssetDatabase.IsValidFolder(PrefabDir)) AssetDatabase.CreateFolder("Assets/_Game/Prefabs", "Art");
            string path = $"{PrefabDir}/{go.name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return path;
        }

        /// <summary>Purpose: the set-dressing prefabs (pier, dinghies, trees, rocks, quay clutter, lamp post).</summary>
        public static void BuildPrefabs()
        {
            var pier = MeshObject("Pier", null, ArtKit.Pier(14f), M("Kit"));
            var deck = pier.AddComponent<BoxCollider>(); deck.center = new Vector3(0f, 1.25f, 7f); deck.size = new Vector3(3f, 0.3f, 14f);
            Save(pier);
            for (int i = 0; i < 3; i++)
            {
                var d = MeshObject("Dinghy_" + i, null, ArtKit.Dinghy(i), M("Hull"));
                var c = d.AddComponent<BoxCollider>(); c.center = new Vector3(0f, 0.3f, 0.3f); c.size = new Vector3(1.7f, 1f, 5f);
                Save(d);
                var t = MeshObject("Tree_" + i, null, ArtKit.Tree(i), M("Kit"));
                var cap = t.AddComponent<CapsuleCollider>(); cap.radius = 0.3f; cap.height = 3f; cap.center = new Vector3(0f, 1.5f, 0f);
                Save(t);
                var r = MeshObject("Rock_" + i, null, ArtKit.RockMesh(i), M("Kit"));
                r.AddComponent<MeshCollider>();
                Save(r);
            }
            Save(MeshObject("QuayClutter", null, ArtKit.QuayClutter(), M("Kit")));
            var lampPost = MeshObject("LampPost", null, ArtKit.LampPost(), M("Kit"));
            MeshObject("Lamp", lampPost.transform, ArtKit.LampHead(), M("LampGlow"), false);
            Save(lampPost);
            BuildCoverPrefabs();
            BuildLandmarkPrefabs();
            BuildSeaPrefabs();
            BuildCastPrefabs();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Purpose: the town landmark prefabs that <see cref="Landmarks"/> places (meeting hall, windmill, net loft, well, market stall, net rack, quay).</summary>
        public static void BuildLandmarkPrefabs()
        {
            // Simple solid shapes, so nothing passes through them (the boat now, a person on foot later).
            void Box(GameObject go, Vector3 centre, Vector3 size) { var c = go.AddComponent<BoxCollider>(); c.center = centre; c.size = size; }
            void Capsule(GameObject go, float radius, float height) { var c = go.AddComponent<CapsuleCollider>(); c.radius = radius; c.height = height; c.center = new Vector3(0f, height * 0.5f, 0f); }
            var hall = MeshObject("MeetingHall", null, ArtKit.MeetingHall(), M("Kit"));
            Box(hall, new Vector3(0f, 2.3f, 0f), new Vector3(5.2f, 4.6f, 9f)); Box(hall, new Vector3(0f, 4.6f, 5.4f), new Vector3(2.8f, 9.2f, 2.8f));
            Save(hall);
            var mill = MeshObject("Windmill", null, ArtKit.Windmill(), M("Kit")); Capsule(mill, 2.5f, 9f); Save(mill);
            var loft = MeshObject("NetLoft", null, ArtKit.NetLoft(), M("Kit")); Box(loft, new Vector3(0f, 1.9f, 0f), new Vector3(4.2f, 3.8f, 11f)); Save(loft);
            var well = MeshObject("Well", null, ArtKit.Well(), M("Kit")); Capsule(well, 1f, 2.6f); Save(well);
            var stall = MeshObject("MarketStall", null, ArtKit.MarketStall(), M("Kit")); Box(stall, new Vector3(0f, 1.2f, 0f), new Vector3(2.8f, 2.4f, 1.8f)); Save(stall);
            var rack = MeshObject("NetRack", null, ArtKit.NetRack(), M("Kit")); Box(rack, new Vector3(0f, 1f, 0f), new Vector3(4.4f, 2f, 1.3f)); Save(rack);
            var quay = MeshObject("Quay", null, ArtKit.Quay(), M("Kit")); Box(quay, new Vector3(0f, 0.3f, -1.6f), new Vector3(13f, 1.5f, 7.2f)); Save(quay);
        }

        /// <summary>Purpose: the ground-cover prefabs (bushes, grass clumps, field fence) that <see cref="GroundCover"/> scatters.</summary>
        public static void BuildCoverPrefabs()
        {
            for (int i = 0; i < 2; i++)
            {
                Save(MeshObject("Bush_" + i, null, ArtKit.Bush(i), M("Kit")));
                Save(MeshObject("GrassTuft_" + i, null, ArtKit.GrassTuft(i), M("Soft"), false));
            }
            for (int i = 0; i < 4; i++) Save(Idle(MeshObject("Islander_" + i, null, ArtKit.Islander(i), M("Kit"))));
            Save(MeshObject("Fence", null, ArtKit.Fence(), M("Kit")));
        }

        public static GameObject Place(string prefab, Transform parent, Vector3 pos, Quaternion rot, float scale = 1f)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/{prefab}.prefab"), parent.gameObject.scene);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, rot);
            go.transform.localScale = Vector3.one * scale;
            return go;
        }

        // ---------- terrain and dressing ----------

        /// <summary>Purpose: one island: terrain mesh (collider, not walkable for regime boats), foam band, and its record for dressing.</summary>
        public static float[] Island(string name, Transform parent, Vector3 centre, float radius, IList<Vector3> flat, int seed)
        {
            var mesh = ArtKit.IslandMesh("Terrain_" + name, centre, radius, flat, seed, out var coast);
            var go = MeshObject(name, parent, mesh, M("Island"));
            go.transform.position = new Vector3(centre.x, 0f, centre.z);
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
            var mod = go.AddComponent<NavMeshModifier>();
            mod.overrideArea = true; mod.area = 1; // Not Walkable: patrol boats path round the islands
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
            var foam = MeshObject(name + "_Foam", go.transform, ArtKit.FoamMesh("Foam_" + name, coast, seed), M("Foam"), false);
            foam.transform.localPosition = Vector3.zero;
            return coast;
        }

        private static float CoastAt(float[] coast, Vector3 centre, Vector3 p)
        {
            float a = Mathf.Atan2(p.z - centre.z, p.x - centre.x);
            if (a < 0f) a += Mathf.PI * 2f;
            return coast[Mathf.Clamp(Mathf.RoundToInt(a / (Mathf.PI * 2f) * coast.Length) % coast.Length, 0, coast.Length - 1)];
        }

        private static bool Ground(Vector3 p, out Vector3 hit)
        {
            if (Physics.Raycast(new Vector3(p.x, 60f, p.z), Vector3.down, out var h, 100f, ~0, QueryTriggerInteraction.Ignore) && h.collider is MeshCollider && h.collider.name.StartsWith("Isl"))
            { hit = h.point; return true; }
            hit = p; return false;
        }

        private static float Nearest(Vector3 p, IList<Vector3> pts)
        {
            float best = 999f;
            foreach (var q in pts) best = Mathf.Min(best, new Vector2(p.x - q.x, p.z - q.z).magnitude);
            return best;
        }

        /// <summary>Purpose: dress one island: a pier with moored dinghies and lamps facing the channel, quay clutter, lamp posts among the houses, trees on open ground and rocks on the shore.</summary>
        public static void Dress(Transform parent, Vector3 centre, float[] coast, IList<Vector3> houses, int seed, bool pier)
        {
            Physics.SyncTransforms();
            var rnd = new System.Random(seed);
            float R() => (float)rnd.NextDouble();
            var root = new GameObject("Dressing").transform;
            root.SetParent(parent, false);
            var blocked = new List<Vector3>(houses) { LighthousePoint };
            blocked.AddRange(_keepClear);

            if (pier)
            {
                var toChannel = new Vector3(-centre.x, 0f, -centre.z).normalized;
                var dir = Quaternion.Euler(0f, 35f, 0f) * toChannel;
                var side = Vector3.Cross(Vector3.up, dir);
                float c = CoastAt(coast, centre, centre + dir * 50f);
                var start = new Vector3(centre.x, 0f, centre.z) + dir * (c - 3f);
                var rot = Quaternion.LookRotation(dir);
                Place("Pier", root, start, rot);
                Place("Dinghy_" + (seed % 3), root, start + dir * 7f + side * 3.9f, rot * Quaternion.Euler(0f, 6f, 0f));
                Place("Dinghy_" + ((seed + 1) % 3), root, start + dir * 11.5f - side * 4.1f, rot * Quaternion.Euler(0f, -8f, 0f));
                Place("LampPost", root, start + dir * 4f - side * 1.3f + Vector3.up * 0.05f, rot * Quaternion.Euler(0f, 90f, 0f));
                Place("LampPost", root, start + dir * 13f - side * 1.3f + Vector3.up * 0.05f, rot * Quaternion.Euler(0f, 90f, 0f));
                if (Ground(start - dir * 5f + side * 4f, out var q)) { Place("QuayClutter", root, q, rot * Quaternion.Euler(0f, 90f, 0f)); blocked.Add(q); }
                blocked.Add(start); blocked.Add(start - dir * 5f);
            }

            // Lamp posts beside some houses (they light the lanes at night).
            for (int i = 0; i < houses.Count; i += 5)
            {
                var h = houses[i];
                var p = h + new Vector3(R() * 2f - 1f, 0f, R() * 2f - 1f).normalized * 4.2f;
                if (Nearest(p, houses) < 3.2f || !Ground(p, out var g)) continue;
                Place("LampPost", root, g, Quaternion.Euler(0f, R() * 360f, 0f));
            }

            // Trees on open ground (pines on the hills), never on a house plot or the lighthouse.
            for (int tries = 0, placed = 0; tries < 220 && placed < 44; tries++)
            {
                float a = R() * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var p = new Vector3(centre.x, 0f, centre.z) + dir * (CoastAt(coast, centre, centre + dir * 50f) * Mathf.Lerp(0.1f, 0.88f, Mathf.Sqrt(R())));
                if (Nearest(p, blocked) < 6.5f || Nearest(p, _lanes) < 2.6f || !Ground(p, out var g) || g.y < 0.9f) continue;
                int variant = g.y > 3.5f ? 2 : rnd.Next(0, 2);
                Place("Tree_" + variant, root, g - Vector3.up * 0.1f, Quaternion.Euler(0f, R() * 360f, 0f), Mathf.Lerp(0.85f, 1.35f, R()));
                blocked.Add(p);
                placed++;
            }

            // Rocks on the shoreline.
            for (int i = 0; i < 12; i++)
            {
                float a = R() * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var p = new Vector3(centre.x, 0f, centre.z) + dir * (CoastAt(coast, centre, centre + dir * 50f) + Mathf.Lerp(-1.5f, 2.5f, R()));
                if (Nearest(p, blocked) < 7f) continue;
                Place("Rock_" + rnd.Next(0, 3), root, new Vector3(p.x, -0.4f, p.z), Quaternion.Euler(0f, R() * 360f, 0f), Mathf.Lerp(0.7f, 1.6f, R()));
            }
            GroundCover(parent, centre, coast, houses, seed);
        }

        /// <summary>Purpose: scatter bushes (beside houses and in the open), clumps of long grass and a few lengths of field fence over one island, clear of houses and of the island's other dressing.</summary>
        /// <remarks>Usage: called by <see cref="Dress"/> and by <see cref="RefreshIslands"/>. Replaces the island's "GroundCover" child, so it is safe to run again. Edit Mode only; the result is saved in the scene and stays linked to its prefabs.</remarks>
        public static void GroundCover(Transform island, Vector3 centre, float[] coast, IList<Vector3> houses, int seed)
        {
            Physics.SyncTransforms();
            var old = island.Find("GroundCover");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = new GameObject("GroundCover").transform;
            root.SetParent(island, false);
            var rnd = new System.Random(seed * 31 + 7);
            float R() => (float)rnd.NextDouble();
            var props = new List<Vector3>();
            var dressing = island.Find("Dressing");
            if (dressing != null) foreach (Transform t in dressing) props.Add(t.position);
            var c = new Vector3(centre.x, 0f, centre.z);
            Vector3 Anywhere()
            {
                float a = R() * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                return c + dir * (CoastAt(coast, centre, centre + dir * 50f) * Mathf.Lerp(0.08f, 0.9f, Mathf.Sqrt(R())));
            }
            bool Free(Vector3 p, float fromHouse, float fromProp, out Vector3 g)
            {
                g = p;
                return Nearest(p, houses) >= fromHouse && Nearest(p, props) >= fromProp && Nearest(p, _lanes) >= 1.9f && Nearest(p, _keepClear) >= 5.5f && Ground(p, out g) && g.y >= 0.95f;
            }

            for (int i = 0; i < houses.Count; i++)                                   // a bush at the edge of most plots
            {
                if (R() < 0.4f) continue;
                float a = R() * Mathf.PI * 2f;
                var p = houses[i] + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * Mathf.Lerp(4.6f, 5.6f, R());
                if (!Free(p, 4.5f, 1.8f, out var g)) continue;
                Place("Bush_" + rnd.Next(0, 2), root, g - Vector3.up * 0.06f, Quaternion.Euler(0f, R() * 360f, 0f), Mathf.Lerp(0.8f, 1.25f, R()));
                props.Add(g);
            }
            for (int i = 0; i < houses.Count; i += 3)                                // a few islanders outside their homes
            {
                float a = R() * Mathf.PI * 2f;
                var p = houses[i] + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * Mathf.Lerp(4.7f, 5.8f, R());
                if (!Free(p, 4.6f, 1.6f, out var g)) continue;
                Place("Islander_" + rnd.Next(0, 4), root, g, Quaternion.Euler(0f, R() * 360f, 0f), Mathf.Lerp(0.95f, 1.05f, R()));
                props.Add(g);
            }
            for (int tries = 0, placed = 0; tries < 160 && placed < 26; tries++)     // bushes in the open
            {
                if (!Free(Anywhere(), 4.8f, 2.2f, out var g)) continue;
                Place("Bush_" + rnd.Next(0, 2), root, g - Vector3.up * 0.06f, Quaternion.Euler(0f, R() * 360f, 0f), Mathf.Lerp(0.9f, 1.6f, R()));
                props.Add(g); placed++;
            }
            for (int tries = 0, placed = 0; tries < 80 && placed < 6; tries++)       // field fences on level ground
            {
                var dir = Quaternion.Euler(0f, R() * 360f, 0f) * Vector3.right;
                if (!Free(Anywhere(), 6.5f, 3.2f, out var g)) continue;
                if (!Free(g + dir * 2.1f, 4.4f, 2f, out var e0) || !Free(g - dir * 2.1f, 4.4f, 2f, out var e1) || Mathf.Abs(e0.y - g.y) > 0.1f || Mathf.Abs(e1.y - g.y) > 0.1f) continue;
                Place("Fence", root, g, Quaternion.LookRotation(Vector3.Cross(dir, Vector3.up)));
                props.Add(g); props.Add(e0); props.Add(e1); placed++;
            }
            for (int tries = 0, placed = 0; tries < 600 && placed < 110; tries++)   // tussocks of meadow grass
            {
                if (!Free(Anywhere(), 3.7f, 1f, out var g)) continue;
                Place("GrassTuft_" + rnd.Next(0, 2), root, g, Quaternion.Euler(0f, R() * 360f, 0f), Mathf.Lerp(0.9f, 1.5f, R()));
                placed++;
            }
        }

        // Set while one island is being dressed: points on its painted lanes and the places its landmarks stand, which trees and ground cover keep off.
        private static List<Vector3> _lanes = new List<Vector3>();
        private static List<Vector3> _keepClear = new List<Vector3>();

        /// <summary>Purpose: which of the four Fisher's Reach island shapes stands at a position (ArtKit island kinds: 0 Lighthouse Point, 1 Gull Haven, 2 Netmakers' Row, 3 Kettle Isle).</summary>
        public static int KindAt(Vector3 centre) => centre.x < 0f ? (centre.z > 0f ? 0 : 2) : (centre.z > 0f ? 1 : 3);

        /// <summary>Purpose: build or rebuild one town island in the open scene: its shaped terrain with lanes, foam, dressing, ground cover and landmarks.</summary>
        /// <remarks>Usage: called by the scene builder for a new scene and by <see cref="ReshapeIslands"/> for a saved one. Houses are never moved: the terrain is built round <paramref name="houses"/>.
        /// Notes: replaces the island's Dressing, GroundCover and Landmarks children. The sea NavMesh must be rebaked afterwards (<see cref="RebakeSeaNavMesh"/>) because the coast changes.</remarks>
        /// <param name="houses">World positions that must stay on flat ground: the island's houses (and the lighthouse on Lighthouse Point).</param>
        public static void BuildIsland(Transform world, string name, Vector3 centre, float radius, IList<Vector3> houses, int meshSeed, int dressSeed)
        {
            int kind = KindAt(centre);
            var c0 = new Vector3(centre.x, 0f, centre.z);
            var coast = ArtKit.IslandCoast(kind, radius, meshSeed);
            Vector3 Dir(float a) => new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));

            // Where things will stand, decided before the ground is shaped so it can be kept flat under them.
            var pierDir = Quaternion.Euler(0f, 35f, 0f) * -c0.normalized;                         // the same pier as Dress()
            var pierRoot = c0 + pierDir * (CoastAt(coast, centre, centre + pierDir * 50f) - 3f);
            var market = pierRoot - pierDir * 9f;
            bool marketOk = Nearest(market, houses) > 6.5f;
            var arms = new List<Vector2>(ArtKit.Arms(kind));
            string landmark = kind == 1 ? "MeetingHall" : kind == 2 ? "NetLoft" : kind == 3 ? "Windmill" : null;
            float siteAngle = kind == 1 ? 45f * Mathf.Deg2Rad : arms.Count > 0 ? arms[0].x : 0f;  // the hall at the head of the haven; loft and mill at the root of an arm
            var site = c0 + Dir(siteAngle) * (kind == 1 ? radius - 6f : radius + 5f);
            if (landmark != null && Nearest(site, houses) < 8f)
            {
                float best = 0f;                                                                   // fall back to the most open spot behind the houses
                for (float a = 0f; a < Mathf.PI * 2f; a += 0.1f)
                {
                    var q = c0 + Dir(a) * (radius - 7f);
                    float d = Mathf.Min(Nearest(q, houses), (q - pierRoot).magnitude);
                    if (d > best) { best = d; site = q; siteAngle = a; }
                }
            }
            var flat = new List<Vector3>(houses) { c0 };
            if (landmark != null) flat.Add(site);
            if (marketOk) flat.Add(market);
            // Net racks stand in a row along the longer arms (Netmakers' Row is covered in them); the ridge is levelled where they stand.
            var racks = new List<Vector3>();
            foreach (var arm in arms)
            {
                if (arm.y < 15f) continue;
                var across = Vector3.Cross(Vector3.up, Dir(arm.x));
                int count = kind == 2 ? 6 : 2;
                for (int k = 0; k < count; k++)
                {
                    var p = c0 + Dir(arm.x) * (radius + 13f + k * (arm.y - 18f) / (count - 1)) + across * ((k % 2 == 0 ? 1f : -1f) * 3.2f);
                    if (landmark == null || (p - site).magnitude > 9f) racks.Add(p);
                }
            }
            flat.AddRange(racks);

            // Lanes: the shortest network that joins every house, the green, the quay, the landmark and the arms.
            var nodes = new List<Vector3>(flat) { pierRoot - pierDir * 2f };
            foreach (var arm in arms) nodes.Add(c0 + Dir(arm.x) * (radius + arm.y * 0.55f));
            var lanes = new List<Vector3>();
            var linked = new bool[nodes.Count]; linked[0] = true;
            for (int n = 1; n < nodes.Count; n++)
            {
                int from = -1, to = -1; float best = float.MaxValue;
                for (int i = 0; i < nodes.Count; i++)
                {
                    if (!linked[i]) continue;
                    for (int j = 0; j < nodes.Count; j++)
                    {
                        if (linked[j]) continue;
                        float d = (nodes[i] - nodes[j]).sqrMagnitude;
                        if (d < best) { best = d; from = i; to = j; }
                    }
                }
                linked[to] = true; lanes.Add(nodes[from]); lanes.Add(nodes[to]);
            }

            var mesh = ArtKit.IslandMesh("Terrain_" + name, centre, radius, flat, meshSeed, out coast, kind, lanes);
            var existing = world.Find(name);
            GameObject go;
            if (existing == null)
            {
                go = MeshObject(name, world, mesh, M("Island"));
                go.transform.position = c0;
                go.AddComponent<MeshCollider>().sharedMesh = mesh;
                var mod = go.AddComponent<NavMeshModifier>();
                mod.overrideArea = true; mod.area = 1; // Not Walkable: patrol boats path round the islands
                GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
            }
            else
            {
                go = existing.gameObject;
                go.GetComponent<MeshFilter>().sharedMesh = mesh;
                go.GetComponent<MeshRenderer>().sharedMaterial = M("Island");
                var mc = go.GetComponent<MeshCollider>();
                mc.sharedMesh = null; mc.sharedMesh = mesh;                                         // the mesh asset changed in place: make the collider read it again
            }
            RefreshFoam(go.transform, name, coast, meshSeed);
            foreach (string child in new[] { "Dressing", "GroundCover", "Landmarks" })
            {
                var old = go.transform.Find(child);
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }
            Physics.SyncTransforms();

            _lanes = ArtKit.LanePoints(mesh, go.transform.localToWorldMatrix);
            _keepClear = new List<Vector3> { c0, pierRoot - pierDir * 3f };
            if (landmark != null) { _keepClear.Add(site); _keepClear.Add(site + Dir(siteAngle + Mathf.PI * 0.5f) * 4f); _keepClear.Add(site - Dir(siteAngle + Mathf.PI * 0.5f) * 4f); }
            if (marketOk) _keepClear.Add(market);
            Landmarks(go.transform, centre, kind, coast, landmark, site, siteAngle, racks, marketOk, market, pierRoot, pierDir, dressSeed);
            Dress(go.transform, centre, coast, flat, dressSeed, true);
            _lanes = new List<Vector3>(); _keepClear = new List<Vector3>();
            EditorUtility.SetDirty(go);
        }

        private static void RefreshFoam(Transform island, string name, float[] coast, int seed)
        {
            var foamMesh = ArtKit.FoamMesh("Foam_" + name, coast, seed);
            var foam = island.Find(name + "_Foam");
            if (foam == null)
            {
                foam = MeshObject(name + "_Foam", island, foamMesh, M("Foam"), false).transform;
                foam.localPosition = Vector3.zero;
            }
            else foam.GetComponent<MeshFilter>().sharedMesh = foamMesh;
        }

        /// <summary>Purpose: place one island's landmarks: the stone quay at the pier and market stalls behind it, a well and an old tree on the green, the island's own building (meeting hall, net loft or windmill), net racks on the arms and dinghies pulled up on the beaches.</summary>
        private static void Landmarks(Transform island, Vector3 centre, int kind, float[] coast, string landmark, Vector3 site, float siteAngle, IList<Vector3> racks,
                                      bool marketOk, Vector3 market, Vector3 pierRoot, Vector3 pierDir, int seed)
        {
            var root = new GameObject("Landmarks").transform;
            root.SetParent(island, false);
            var rnd = new System.Random(seed * 17 + 3);
            float R() => (float)rnd.NextDouble();
            Vector3 Dir(float a) => new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var c0 = new Vector3(centre.x, 0f, centre.z);
            var pierRot = Quaternion.LookRotation(pierDir);
            var pierSide = Vector3.Cross(Vector3.up, pierDir);

            Place("Quay", root, pierRoot, pierRot);
            if (marketOk && Ground(market, out var m))
            {
                Place("MarketStall", root, m - pierSide * 2.3f, pierRot * Quaternion.Euler(0f, -8f, 0f));
                Place("MarketStall", root, m + pierSide * 2.3f, pierRot * Quaternion.Euler(0f, 10f, 0f));
            }
            if (Ground(c0, out var green))
            {
                Place("Well", root, green, Quaternion.Euler(0f, R() * 360f, 0f));
                if (Ground(c0 + Dir(R() * 6.28f) * 4.6f, out var oak)) Place("Tree_0", root, oak - Vector3.up * 0.1f, Quaternion.Euler(0f, R() * 360f, 0f), 1.9f);
            }
            if (landmark != null && Ground(site, out var s))
            {
                // The hall and the loft lie along the shore; the mill turns its sails to the sea.
                var outward = Dir(siteAngle);
                var rot = landmark == "Windmill" ? Quaternion.LookRotation(outward) : landmark == "NetLoft" ? Quaternion.LookRotation(-outward) : Quaternion.LookRotation(Vector3.Cross(Vector3.up, outward));
                Place(landmark, root, new Vector3(s.x, Mathf.Min(s.y, 1.05f), s.z), rot);
            }
            foreach (var p in racks)
            {
                if (!Ground(p, out var g)) continue;
                var outward = new Vector3(p.x - c0.x, 0f, p.z - c0.z).normalized;
                Place("NetRack", root, g - Vector3.up * 0.05f, Quaternion.LookRotation(Vector3.Cross(Vector3.up, outward)) * Quaternion.Euler(0f, R() * 24f - 12f, 0f), 0.8f);
            }
            // Boulders at the foot of the arms, so the rock breaks up into the sea instead of ending in one smooth slope.
            foreach (var arm in ArtKit.Arms(kind))
                for (int k = 0; k < (arm.y >= 15f ? 5 : 2); k++)
                {
                    var dir = Dir(arm.x + (R() - 0.5f) * 0.42f);
                    var p = c0 + dir * (CoastAt(coast, centre, centre + dir * 50f) + Mathf.Lerp(-2.5f, 1.2f, R()));
                    float y = Ground(p, out var g) ? Mathf.Max(-0.4f, g.y - 0.6f) : -0.4f;
                    Place("Rock_" + rnd.Next(0, 3), root, new Vector3(p.x, y, p.z), Quaternion.Euler(R() * 14f - 7f, R() * 360f, R() * 14f - 7f), Mathf.Lerp(1.1f, 2.3f, R()));
                }
            // Dinghies pulled up on the sand, clear of the rocky arms and the pier.
            for (int tries = 0, placed = 0; tries < 60 && placed < 3; tries++)
            {
                float a = R() * Mathf.PI * 2f;
                if (ArtKit.ArmWeight(kind, a, out _) > 0.08f) continue;
                var dir = Dir(a);
                var p = c0 + dir * (CoastAt(coast, centre, centre + dir * 50f) - 1.4f);
                if ((p - pierRoot).magnitude < 16f || Nearest(p, _keepClear) < 8f || !Ground(p, out var g)) continue;
                Place("Dinghy_" + rnd.Next(0, 3), root, g + Vector3.up * 0.25f, Quaternion.LookRotation(-dir) * Quaternion.Euler(-4f, R() * 50f - 25f, R() < 0.5f ? 14f : -14f));
                _keepClear.Add(p); placed++;
            }
        }

        /// <summary>Purpose: bake the sea NavMesh the regime boats sail on again, after the islands' coasts have changed, and store it at the same asset path.</summary>
        public static void RebakeSeaNavMesh()
        {
            var surface = Object.FindFirstObjectByType<NavMeshSurface>();
            if (surface == null) { Debug.LogWarning("[Art] No NavMeshSurface in the open scene: the sea NavMesh was not rebaked."); return; }
            string path = surface.navMeshData != null ? AssetDatabase.GetAssetPath(surface.navMeshData) : "";
            if (string.IsNullOrEmpty(path)) path = "Assets/_Game/Data/NavMesh/NavMesh_FishersReach.asset";
            Physics.SyncTransforms();
            surface.BuildNavMesh();
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(surface.navMeshData, path);
            EditorUtility.SetDirty(surface);
        }

        /// <summary>Purpose: give the islands of the open district scene their shapes (arms, spits, ridges, lanes) and landmarks without rebuilding the scene or moving a house.</summary>
        /// <remarks>Usage: Tools > Signal State > Art > Reshape Islands, with the district scene open in Edit Mode; then save the scene. Safe to run again: it gives the same result.
        /// Notes: rebuilds each island's terrain, dressing, ground cover and landmarks, the islet's terrain, and the sea NavMesh.</remarks>
        [MenuItem("Tools/Signal State/Art/Reshape Islands")]
        public static void ReshapeIslands()
        {
            Materials();
            BuildPrefabs();
            var houses = new List<HouseView>(Object.FindObjectsByType<HouseView>(FindObjectsSortMode.None));
            var islands = new List<Transform>();
            foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
                if (mf.sharedMesh != null && mf.sharedMesh.name.StartsWith("Terrain_")) islands.Add(mf.transform);
            foreach (var island in islands)
            {
                var centre = new Vector3(island.position.x, 1f, island.position.z);
                if (island.name.StartsWith("Islet"))
                {
                    var mesh = ArtKit.IslandMesh("Terrain_" + island.name, centre, 15f, new List<Vector3> { new Vector3(0f, 1f, -184f) }, 7, out var isletCoast);
                    island.GetComponent<MeshFilter>().sharedMesh = mesh;
                    var mc = island.GetComponent<MeshCollider>(); mc.sharedMesh = null; mc.sharedMesh = mesh;
                    RefreshFoam(island, island.name, isletCoast, 7);
                    continue;
                }
                var flat = new List<Vector3>();
                foreach (var h in houses) if (Vector2.Distance(new Vector2(h.transform.position.x, h.transform.position.z), new Vector2(centre.x, centre.z)) < 70f) flat.Add(h.transform.position);
                int kind = KindAt(centre);
                if (kind == 0) flat.Add(LighthousePoint);
                BuildIsland(island.parent, island.name, centre, 54f, flat, 11 + kind, 1948 + kind);   // the scene builder's seeds
            }
            RebakeSeaNavMesh();
            UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Purpose: add the three parts that appear as a home's colour returns (Art Bible §4.2) to a house root, and hand them to its HouseView.</summary>
        /// <remarks>Usage: called by the scene builder on the house prefab root (after HouseView is added) and by <see cref="UpgradePrefabs"/>. Safe to run again.</remarks>
        public static void AddColourDetails(GameObject house)
        {
            var parts = new GameObject[3];
            for (int i = 1; i <= 3; i++)
            {
                var old = house.transform.Find("Detail_" + i);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                parts[i - 1] = MeshObject("Detail_" + i, house.transform, ArtKit.HouseDetail(i), M("Kit"));
                parts[i - 1].SetActive(false);
            }
            var view = house.GetComponent<HouseView>();
            if (view == null) return;
            var so = new SerializedObject(view);
            var list = so.FindProperty("colourDetails");
            list.arraySize = 3;
            for (int i = 0; i < 3; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = parts[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Gives a figure its idle sway and its turn toward the Lantern (<see cref="FigureIdle"/>).</summary>
        private static GameObject Idle(GameObject figure)
        {
            figure.AddComponent<FigureIdle>().Configure(AssetDatabase.LoadAssetAtPath<GameSession>(HouseholdAuthoring.SessionPath));
            return figure;
        }

        /// <summary>Purpose: one prefab per named character of Act I (<see cref="ArtKit.CastNames"/>), named Cast_&lt;name&gt;, with the idle behaviour; the islander prefabs get the same behaviour.</summary>
        public static void BuildCastPrefabs()
        {
            foreach (string who in ArtKit.CastNames) Save(Idle(MeshObject("Cast_" + who, null, ArtKit.Cast(who), M("Kit"))));
            for (int i = 0; i < 4; i++) Save(Idle(MeshObject("Islander_" + i, null, ArtKit.Islander(i), M("Kit"))));
            AssetDatabase.SaveAssets();
        }

        /// <summary>Purpose: stand Wren on the Lantern's foredeck (a still figure until characters are rigged).</summary>
        public static void AddWren(Transform boat)
        {
            var old = boat.Find("Wren");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var wren = MeshObject("Wren", boat, ArtKit.Wren(), M("Kit"));
            wren.transform.localPosition = new Vector3(0.5f, 1.24f, 0.62f);
        }

        /// <summary>Purpose: give the Lantern its refit parts (GDD §7.5) and the <see cref="BoatRefitVisuals"/> that shows them by stage.</summary>
        /// <remarks>Usage: called by the scene builder on the boat prefab root and by <see cref="UpgradePrefabs"/>. Safe to run again. The bow lantern's glass is treated as a Refit I part ("a lantern hung at the bow").
        /// Notes: the parts are saved switched off, so the prefab shows the Prologue boat; Play Mode switches them on from the campaign.</remarks>
        public static void AddRefitParts(Transform boat, GameSession session)
        {
            var list = new List<BoatRefitVisuals.Part>();
            for (int stage = 1; stage <= 3; stage++)
            {
                var old = boat.Find("Refit" + stage);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var part = MeshObject("Refit" + stage, boat, ArtKit.LanternRefit(stage), M("Kit"));
                part.SetActive(false);
                list.Add(new BoatRefitVisuals.Part { target = part, fromStage = stage });
            }
            var bowLamp = boat.Find("BowLantern");
            if (bowLamp != null) { bowLamp.gameObject.SetActive(false); list.Add(new BoatRefitVisuals.Part { target = bowLamp.gameObject, fromStage = 1 }); }
            var visuals = boat.GetComponent<BoatRefitVisuals>();
            if (visuals == null) visuals = boat.gameObject.AddComponent<BoatRefitVisuals>();
            visuals.Configure(session, list.ToArray());
            EditorUtility.SetDirty(visuals);
        }

        /// <summary>Purpose: the sea-dressing prefabs: the wreck that marks a salvage ground and the regime's searchlight tower.</summary>
        /// <remarks>Notes: also the sea mine. RegimeSceneSetup places the towers; no scene places a mine yet (the Saltmarsh is R3 work).</remarks>
        public static void BuildSeaPrefabs()
        {
            var wreck = MeshObject("Wreck", null, ArtKit.Wreck(), M("Kit"));
            var hull = wreck.AddComponent<BoxCollider>(); hull.center = new Vector3(0.3f, 0.4f, 0f); hull.size = new Vector3(4.6f, 3f, 8.6f);
            Save(wreck);
            var tower = MeshObject("SearchlightTower", null, ArtKit.SearchlightTower(), M("Kit"));
            var foot = tower.AddComponent<BoxCollider>(); foot.center = new Vector3(0f, 4.6f, 0f); foot.size = new Vector3(3f, 9.2f, 3f);
            // The head turns on the pedestal; the lens and the beam (a spot light, the same cool white as the cutters' searchlights) ride on it.
            var lens = MeshObject("Head", tower.transform, ArtKit.SearchlightHead(), M("Kit"));
            lens.transform.localPosition = ArtKit.SearchlightPivot;
            MeshObject("Lens", lens.transform, ArtKit.SearchlightLens(), M("LampGlow"), false);
            // The visible beam, so the player can read where the tower is looking (the same cone the cutters use), reaching the water at the tower's tilt.
            var coneMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Game/Data/Meshes/SearchlightCone.asset");
            if (coneMesh != null && M("SearchlightCone") != null)
            {
                var cone = MeshObject("Beam", lens.transform, coneMesh, M("SearchlightCone"), false);
                cone.transform.localPosition = new Vector3(0f, 0f, 0.6f);
                cone.transform.localScale = new Vector3(9f, 9f, 39f);
            }
            var beam = lens.AddComponent<Light>();
            beam.type = LightType.Spot; beam.color = new Color(0.82f, 0.9f, 1f); beam.intensity = 7f; beam.range = 60f;
            beam.spotAngle = 26f; beam.innerSpotAngle = 18f; beam.shadows = LightShadows.None;
            var behaviour = tower.AddComponent<SignalState.Regime.SearchlightTower>();
            var so = new SerializedObject(behaviour);
            so.FindProperty("lens").objectReferenceValue = lens.transform;
            so.FindProperty("beam").objectReferenceValue = beam;
            var beamCone = lens.transform.Find("Beam");
            so.FindProperty("beamCone").objectReferenceValue = beamCone != null ? beamCone.gameObject : null;
            so.ApplyModifiedPropertiesWithoutUndo();
            Save(tower);
            // A sea mine (GDD §7.3): the root carries the trigger and the behaviour; the Body child is what distance hides and shows.
            var mine = new GameObject("Mine");
            var body = MeshObject("Body", mine.transform, ArtKit.Mine(), M("Kit"));
            var touch = mine.AddComponent<SphereCollider>(); touch.isTrigger = true; touch.radius = 1.3f; touch.center = new Vector3(0f, 0.35f, 0f);
            var mineSo = new SerializedObject(mine.AddComponent<SignalState.Boat.SeaMine>());
            mineSo.FindProperty("session").objectReferenceValue = AssetDatabase.LoadAssetAtPath<SignalState.Core.GameSession>(HouseholdAuthoring.SessionPath);
            mineSo.FindProperty("visual").objectReferenceValue = body;
            mineSo.ApplyModifiedPropertiesWithoutUndo();
            Save(mine);
        }

        /// <summary>Purpose: give a boat its foam: a wake of flat foam patches behind the stern and spray at the bow (Art Bible §11), driven by <see cref="BoatFoam"/>.</summary>
        /// <remarks>Usage: called by the scene builder on each boat prefab root and by <see cref="UpgradePrefabs"/>. Safe to run again: it replaces the boat's Wake and Spray children.
        /// Notes: both systems emit by distance travelled, in world space, so a still boat makes no foam. Mesh particles without GPU instancing, because the toon shader has no particle-instancing path.</remarks>
        /// <param name="halfBeam">Half the hull's width (m).</param>
        /// <param name="sternZ">Local z of the stern at the waterline.</param>
        /// <param name="bowZ">Local z of the bow at the waterline.</param>
        public static void AddBoatFoam(Transform boat, float halfBeam, float sternZ, float bowZ)
        {
            foreach (string child in new[] { "Wake", "Spray" })
            {
                var old = boat.Find(child);
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }
            ParticleSystem Make(string name, Vector3 local, Mesh mesh)
            {
                var go = new GameObject(name);
                go.transform.SetParent(boat, false);
                go.transform.localPosition = local;
                var ps = go.AddComponent<ParticleSystem>();
                var main = ps.main;
                main.loop = true; main.playOnAwake = true; main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.startColor = Color.white; main.startRotation3D = true;
                main.startRotationX = 0f; main.startRotationZ = 0f; main.startRotationY = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                var emission = ps.emission; emission.rateOverTime = 0f;
                var size = ps.sizeOverLifetime; size.enabled = true;
                var r = go.GetComponent<ParticleSystemRenderer>();
                r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = mesh; r.sharedMaterial = M("FoamFX");
                r.alignment = ParticleSystemRenderSpace.World; r.enableGPUInstancing = false;
                r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
                return ps;
            }

            var wake = Make("Wake", new Vector3(0f, 0.07f, sternZ), ArtKit.FoamPatch());
            var wm = wake.main; wm.startLifetime = new ParticleSystem.MinMaxCurve(2.4f, 3.4f); wm.startSpeed = 0f; wm.startSize = new ParticleSystem.MinMaxCurve(0.9f, 1.4f); wm.maxParticles = 160;
            var we = wake.emission; we.rateOverDistance = 1.5f;
            var ws = wake.shape; ws.shapeType = ParticleSystemShapeType.Box; ws.scale = new Vector3(halfBeam * 1.7f, 0f, 0.5f);
            var wsize = wake.sizeOverLifetime; wsize.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.45f), new Keyframe(0.2f, 1f), new Keyframe(1f, 0f)));

            var spray = Make("Spray", new Vector3(0f, 0.5f, bowZ), ArtKit.SprayChip());
            spray.transform.localRotation = Quaternion.Euler(-50f, 0f, 0f);          // the cone throws up and ahead
            var sm = spray.main; sm.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.9f); sm.startSpeed = new ParticleSystem.MinMaxCurve(2.4f, 4.4f);
            sm.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.34f); sm.gravityModifier = 1.3f; sm.maxParticles = 90;
            sm.startRotationX = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f); sm.startRotationZ = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            var se = spray.emission; se.rateOverDistance = 2.6f;
            var ss = spray.shape; ss.shapeType = ParticleSystemShapeType.Cone; ss.angle = 38f; ss.radius = halfBeam * 0.35f;
            var ssize = spray.sizeOverLifetime; ssize.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f)));

            var foam = boat.GetComponent<BoatFoam>();
            if (foam == null) foam = boat.gameObject.AddComponent<BoatFoam>();
            foam.Configure(wake, spray);
            EditorUtility.SetDirty(foam);
        }

        /// <summary>Purpose: bring the saved house and boat prefabs up to the current art kit without rebuilding the scenes: colour-stage details on the house, Wren on the Lantern, wake and spray on every boat.</summary>
        /// <remarks>Usage: Tools > Signal State > Art > Upgrade House and Boat Prefabs. Scene instances pick the change up through their prefab link.</remarks>
        [MenuItem("Tools/Signal State/Art/Upgrade House and Boat Prefabs")]
        public static void UpgradePrefabs()
        {
            Materials();
            var house = PrefabUtility.LoadPrefabContents(HouseholdAuthoring.HousePrefabPath);
            AddColourDetails(house);
            PrefabUtility.SaveAsPrefabAsset(house, HouseholdAuthoring.HousePrefabPath);
            PrefabUtility.UnloadPrefabContents(house);
            const string boatPath = "Assets/_Game/Prefabs/TheLantern.prefab";
            var boat = PrefabUtility.LoadPrefabContents(boatPath);
            AddWren(boat.transform);
            AddBoatFoam(boat.transform, 1.5f, -3.5f, 3.9f);
            AddRefitParts(boat.transform, AssetDatabase.LoadAssetAtPath<GameSession>(HouseholdAuthoring.SessionPath));
            PrefabUtility.SaveAsPrefabAsset(boat, boatPath);
            PrefabUtility.UnloadPrefabContents(boat);
            foreach (string patrol in new[] { "PatrolCutter", "DFBoat" })
            {
                string path = $"Assets/_Game/Prefabs/{patrol}.prefab";
                var p = PrefabUtility.LoadPrefabContents(path);
                AddBoatFoam(p.transform, 1.3f, -3.1f, 3.4f);
                PrefabUtility.SaveAsPrefabAsset(p, path);
                PrefabUtility.UnloadPrefabContents(p);
            }
            AssetDatabase.SaveAssets();
        }

        /// <summary>Purpose: bring the open district scene up to the current art kit without rebuilding it: repaint every island's ground masks, switch the islands to the island material, and re-scatter the ground cover.</summary>
        /// <remarks>Usage: Tools > Signal State > Art > Refresh Island Ground and Cover, with the district scene open in Edit Mode; then save the scene. House and prop positions are not touched.</remarks>
        [MenuItem("Tools/Signal State/Art/Refresh Island Ground and Cover")]
        public static void RefreshIslands()
        {
            Materials();
            BuildCoverPrefabs();
            var houses = new List<Vector3>();
            foreach (var h in Object.FindObjectsByType<HouseView>(FindObjectsSortMode.None))
            {
                houses.Add(h.transform.position);
                ApplyVariant(h, (h.HouseholdId * 7 + 3) % ArtKit.HouseVariants);   // same rule as P0SceneBuilder
                h.enabled = false; h.enabled = true;                                 // re-apply the Edit Mode look (colour details)
            }
            foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                if (mf == null) continue; // old ground cover, destroyed earlier in this loop
                var mesh = mf.sharedMesh;
                if (mesh == null || !mesh.name.StartsWith("Terrain_")) continue;
                var centre = mf.transform.position;
                bool islet = mf.name.StartsWith("Islet");
                var flat = new List<Vector3>();
                foreach (var h in houses) if (Vector2.Distance(new Vector2(h.x, h.z), new Vector2(centre.x, centre.z)) < 75f) flat.Add(h);
                if (islet) flat.Add(new Vector3(0f, 1f, -184f));
                else if (Vector2.Distance(new Vector2(LighthousePoint.x, LighthousePoint.z), new Vector2(centre.x, centre.z)) < 75f) flat.Add(LighthousePoint);
                ArtKit.RepaintTerrain(mesh, mf.transform.localToWorldMatrix, flat);
                mf.GetComponent<MeshRenderer>().sharedMaterial = M("Island");
                int seed = 0;
                foreach (char ch in mf.name) seed = (seed * 31 + ch) % 9973;
                _lanes = ArtKit.LanePoints(mesh, mf.transform.localToWorldMatrix);
                _keepClear = new List<Vector3>();
                var marks = mf.transform.Find("Landmarks");
                if (marks != null) foreach (Transform t in marks) _keepClear.Add(t.position);
                if (!islet) GroundCover(mf.transform, new Vector3(centre.x, 1f, centre.z), ArtKit.CoastFromTerrain(mesh), flat, seed);
                _lanes = new List<Vector3>(); _keepClear = new List<Vector3>();
                EditorUtility.SetDirty(mf.gameObject);
            }
            UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
            AssetDatabase.SaveAssets();
        }

        public const string NightProfilePath = "Assets/_Game/Art/PostFX/PP_Night.asset";

        /// <summary>Purpose: switch a world camera to the game's look: post-processing on (the base profile is the URP asset's default volume profile, PP_Base) and SMAA.</summary>
        public static void PostFX(Camera cam)
        {
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.stopNaN = true; // a safety net under the toon shader's own guard: one invalid pixel must never reach bloom
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
        }

        /// <summary>Purpose: the global Volume with the night look (PP_Night); TimeOfDayLighting fades its weight in as night falls.</summary>
        public static Volume NightVolume()
        {
            var vol = new GameObject("PostFX_Night").AddComponent<Volume>();
            vol.isGlobal = true; vol.priority = 10f; vol.weight = 0f;
            vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(NightProfilePath);
            return vol;
        }

        /// <summary>Purpose: the banded sky dome that follows the camera (one per scene with a world camera).</summary>
        public static void SkyDome(Camera cam)
        {
            var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.name = "SkyDome";
            Object.DestroyImmediate(dome.GetComponent<Collider>());
            dome.transform.localScale = Vector3.one * 1500f; // large enough to hold any camera the scripts move; drawn at the far plane anyway
            var r = dome.GetComponent<MeshRenderer>();
            r.sharedMaterial = M("Sky");
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            var follow = dome.AddComponent<SkyDome>();
            var so = new SerializedObject(follow);
            so.FindProperty("target").objectReferenceValue = cam;
            so.ApplyModifiedPropertiesWithoutUndo();
            if (cam != null) dome.transform.position = cam.transform.position;
        }
    }
}
