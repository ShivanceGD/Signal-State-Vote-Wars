using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SignalState.Editor
{
    /// <summary>Purpose: procedural, vertex-coloured models in the Clear-Line Noir style (Art Bible §3, §5): house variants, island terrain, shore foam, the pier and props, boat hulls. Saved as mesh assets so scenes and prefabs reference them.</summary>
    /// <remarks>Usage: called by the scene builders (P0SceneBuilder, FishersReachArt). Meshes use the toon shader's vertex colour mode: rgb = palette colour, alpha = how much the household colour tints it (walls only).
    /// Notes: deterministic for a given seed; re-running overwrites the mesh assets in place, so references stay valid.</remarks>
    public static class ArtKit
    {
        public const string MeshDir = "Assets/_Game/Data/Meshes/Art";

        // Art Bible §3 palette, in sRGB (the toon shader converts vertex colours to linear).
        public static readonly Color Wall = new Color(0.96f, 0.94f, 0.89f, 0.7f); // tinted by the household colour
        public static readonly Color RoofRed = C(0.78f, 0.33f, 0.24f), RoofSlate = C(0.36f, 0.39f, 0.45f), RoofOchre = C(0.74f, 0.52f, 0.3f);
        public static readonly Color DoorBlue = C(0.18f, 0.43f, 0.71f), DoorGreen = C(0.29f, 0.5f, 0.33f);
        public static readonly Color Trim = C(0.27f, 0.21f, 0.18f), Stone = C(0.62f, 0.6f, 0.57f), Brick = C(0.62f, 0.33f, 0.26f);
        public static readonly Color Leaf = C(0.44f, 0.64f, 0.28f), Flower = C(0.9f, 0.42f, 0.45f);
        public static readonly Color Sand = C(0.86f, 0.79f, 0.62f), Grass = C(0.49f, 0.55f, 0.29f), GrassDark = C(0.4f, 0.47f, 0.25f), Rock = C(0.55f, 0.53f, 0.5f);
        public static readonly Color Wood = C(0.55f, 0.4f, 0.27f), WoodLight = C(0.68f, 0.52f, 0.35f), Foam = C(0.95f, 0.94f, 0.9f);
        public static readonly Color Ink = C(0.12f, 0.12f, 0.14f), Amber = C(0.94f, 0.63f, 0.19f), Steel = C(0.36f, 0.4f, 0.44f), SignalRed = C(0.76f, 0.22f, 0.17f);
        public static readonly Color Paper = C(0.97f, 0.95f, 0.88f), Net = C(0.3f, 0.32f, 0.3f), Trunk = C(0.4f, 0.3f, 0.22f), Foliage = C(0.36f, 0.5f, 0.27f), Pine = C(0.25f, 0.4f, 0.28f);

        private static Color C(float r, float g, float b) => new Color(r, g, b, 0f);

        /// <summary>Purpose: collects flat-shaded faces with vertex colours and writes a Mesh.</summary>
        public class Builder
        {
            private readonly List<Vector3> _v = new List<Vector3>();
            private readonly List<Vector3> _n = new List<Vector3>();
            private readonly List<Color> _c = new List<Color>();
            private readonly List<int> _t = new List<int>();
            public Matrix4x4 Transform = Matrix4x4.identity;
            /// <summary>Reverse the winding of the faces that follow (for shapes listed inside-out).</summary>
            public bool Inverted;

            /// <summary>A flat polygon (convex; listed so that Cross(p1 - p0, p2 - p0) points outward).</summary>
            public void Face(Color col, params Vector3[] p)
            {
                if (Inverted) System.Array.Reverse(p);
                for (int i = 0; i < p.Length; i++) p[i] = Transform.MultiplyPoint3x4(p[i]);
                var n = Vector3.Cross(p[1] - p[0], p[2] - p[0]).normalized;
                int b = _v.Count;
                foreach (var q in p) { _v.Add(q); _n.Add(n); _c.Add(col); }
                for (int i = 1; i < p.Length - 1; i++) { _t.Add(b); _t.Add(b + i); _t.Add(b + i + 1); }
            }

            /// <summary>A smooth vertex (terrain): add vertices, then triangles by index.</summary>
            public int Vertex(Vector3 p, Vector3 n, Color col) { _v.Add(Transform.MultiplyPoint3x4(p)); _n.Add(Transform.MultiplyVector(n).normalized); _c.Add(col); return _v.Count - 1; }
            public void Triangle(int a, int b, int c) { _t.Add(a); _t.Add(b); _t.Add(c); }

            public void Box(Vector3 centre, Vector3 size, Color col, Color? top = null)
            {
                Vector3 h = size * 0.5f, c = centre;
                Vector3 p000 = c + new Vector3(-h.x, -h.y, -h.z), p100 = c + new Vector3(h.x, -h.y, -h.z), p010 = c + new Vector3(-h.x, h.y, -h.z), p110 = c + new Vector3(h.x, h.y, -h.z);
                Vector3 p001 = c + new Vector3(-h.x, -h.y, h.z), p101 = c + new Vector3(h.x, -h.y, h.z), p011 = c + new Vector3(-h.x, h.y, h.z), p111 = c + new Vector3(h.x, h.y, h.z);
                Face(col, p001, p101, p111, p011);          // +z (front)
                Face(col, p100, p000, p010, p110);          // -z
                Face(col, p101, p100, p110, p111);          // +x
                Face(col, p000, p001, p011, p010);          // -x
                Face(top ?? col, p011, p111, p110, p010);   // +y
                Face(col, p000, p100, p101, p001);          // -y
            }

            /// <summary>A gable roof: ridge along x (gables at ±x) or along z when <paramref name="ridgeAlongZ"/>.</summary>
            /// <param name="tileSeed">0 or more: the two slopes are laid as a grid of tiles in three close tones (a hand-coloured, patchy roof); −1: one flat colour.</param>
            public void Gable(Vector3 baseCentre, float width, float depth, float rise, float thickness, Color roof, Color gable, bool ridgeAlongZ, int tileSeed = -1)
            {
                var saved = Transform;
                Transform = saved * Matrix4x4.TRS(baseCentre, ridgeAlongZ ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity, Vector3.one);
                float w = ridgeAlongZ ? depth : width, d = ridgeAlongZ ? width : depth;
                float hx = w * 0.5f, hz = d * 0.5f;
                var ridgeL = new Vector3(-hx, rise, 0f); var ridgeR = new Vector3(hx, rise, 0f);
                // Slopes (with a slab thickness so the silhouette reads), front (+z) and back.
                Face(roof, ridgeL, ridgeR, new Vector3(hx, 0f, hz), new Vector3(-hx, 0f, hz));   // undersides face down
                Face(roof, ridgeR, ridgeL, new Vector3(-hx, 0f, -hz), new Vector3(hx, 0f, -hz));
                var up = new Vector3(0f, thickness, 0f);
                Slope(new Vector3(-hx, 0f, hz) + up, new Vector3(hx, 0f, hz) + up, ridgeR + up, ridgeL + up, roof, tileSeed);
                Slope(new Vector3(hx, 0f, -hz) + up, new Vector3(-hx, 0f, -hz) + up, ridgeL + up, ridgeR + up, roof, tileSeed < 0 ? -1 : tileSeed + 57);
                Face(roof, new Vector3(hx, 0f, hz), new Vector3(hx, 0f, hz) + up, new Vector3(-hx, 0f, hz) + up, new Vector3(-hx, 0f, hz));
                Face(roof, new Vector3(-hx, 0f, -hz), new Vector3(-hx, 0f, -hz) + up, new Vector3(hx, 0f, -hz) + up, new Vector3(hx, 0f, -hz));
                // Gable ends (wall colour, set back under the overhang).
                float g = 0.3f;
                Face(gable, new Vector3(hx - g, 0f, hz - g), new Vector3(hx - g, 0f, -hz + g), new Vector3(hx - g, rise - g, 0f));
                Face(gable, new Vector3(-hx + g, 0f, -hz + g), new Vector3(-hx + g, 0f, hz - g), new Vector3(-hx + g, rise - g, 0f));
                // Roof edges at the gables.
                Face(roof, ridgeR, ridgeR + up, new Vector3(hx, 0f, hz) + up, new Vector3(hx, 0f, hz));
                Face(roof, ridgeR, new Vector3(hx, 0f, -hz), new Vector3(hx, 0f, -hz) + up, ridgeR + up);
                Face(roof, ridgeL, new Vector3(-hx, 0f, hz), new Vector3(-hx, 0f, hz) + up, ridgeL + up);
                Face(roof, ridgeL, ridgeL + up, new Vector3(-hx, 0f, -hz) + up, new Vector3(-hx, 0f, -hz));
                Transform = saved;
            }

            private void Slope(Vector3 eaveA, Vector3 eaveB, Vector3 ridgeB, Vector3 ridgeA, Color roof, int seed)
            {
                if (seed < 0) { Face(roof, eaveA, eaveB, ridgeB, ridgeA); return; }
                var rnd = new System.Random(seed);
                int nx = Mathf.Max(3, Mathf.RoundToInt((eaveB - eaveA).magnitude / 0.8f)), ny = Mathf.Max(3, Mathf.RoundToInt((ridgeA - eaveA).magnitude / 0.6f));
                Color dark = Color.Lerp(roof, Ink, 0.16f), light = Color.Lerp(roof, Paper, 0.14f);
                dark.a = light.a = roof.a;
                for (int y = 0; y < ny; y++)
                    for (int x = 0; x < nx; x++)
                    {
                        float u0 = (float)x / nx, u1 = (float)(x + 1) / nx, v0 = (float)y / ny, v1 = (float)(y + 1) / ny;
                        int pick = rnd.Next(100);
                        Face(pick < 15 ? dark : pick < 27 ? light : roof,
                            Vector3.Lerp(Vector3.Lerp(eaveA, eaveB, u0), Vector3.Lerp(ridgeA, ridgeB, u0), v0), Vector3.Lerp(Vector3.Lerp(eaveA, eaveB, u1), Vector3.Lerp(ridgeA, ridgeB, u1), v0),
                            Vector3.Lerp(Vector3.Lerp(eaveA, eaveB, u1), Vector3.Lerp(ridgeA, ridgeB, u1), v1), Vector3.Lerp(Vector3.Lerp(eaveA, eaveB, u0), Vector3.Lerp(ridgeA, ridgeB, u0), v1));
                    }
            }

            /// <summary>An n-sided prism (posts, trunks, barrels), optionally tapering to <paramref name="topScale"/>.</summary>
            /// <remarks>Notes: with <paramref name="smooth"/> the sides share rounded normals, so the toon ramp bends round the shape and the ink pass draws no line on each facet. Default: smooth from 8 sides up.</remarks>
            public void Prism(Vector3 baseCentre, float radius, float height, int sides, Color col, float topScale = 1f, Color? cap = null, bool? smooth = null)
            {
                bool round = smooth ?? sides >= 8;
                var top = baseCentre + Vector3.up * height;
                float slope = radius * (1f - topScale) / Mathf.Max(0.001f, height);
                for (int i = 0; i < sides; i++)
                {
                    float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
                    var u0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)); var u1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));
                    var d0 = u0 * radius; var d1 = u1 * radius;
                    if (round)
                    {
                        float flip = Inverted ? -1f : 1f;
                        var n0 = (u0 + Vector3.up * slope) * flip; var n1 = (u1 + Vector3.up * slope) * flip;
                        int b1 = Vertex(baseCentre + d1, n1, col), b0 = Vertex(baseCentre + d0, n0, col);
                        int t0 = Vertex(top + d0 * topScale, n0, col), t1 = Vertex(top + d1 * topScale, n1, col);
                        if (Inverted) { Triangle(b1, t0, b0); if (topScale > 0.001f) Triangle(b1, t1, t0); }
                        else { Triangle(b1, b0, t0); if (topScale > 0.001f) Triangle(b1, t0, t1); }
                        if (topScale > 0.001f) Face(cap ?? col, top, top + d1 * topScale, top + d0 * topScale);
                    }
                    else if (topScale > 0.001f)
                    {
                        Face(col, baseCentre + d1, baseCentre + d0, top + d0 * topScale, top + d1 * topScale);
                        Face(cap ?? col, top, top + d1 * topScale, top + d0 * topScale);
                    }
                    else Face(col, baseCentre + d1, baseCentre + d0, top);
                    Face(cap ?? col, baseCentre, baseCentre + d0, baseCentre + d1);
                }
            }

            /// <summary>A smooth, slightly lumpy ball (tree crowns, bushes): rounded normals, one flat colour.</summary>
            /// <param name="radii">Half-size on each axis.</param>
            /// <param name="seed">Changes the lumps; the same seed gives the same shape.</param>
            public void Blob(Vector3 centre, Vector3 radii, Color col, int seed, int segs = 12, int rings = 7, float lumps = 0.34f)
            {
                var idx = new int[rings + 1, segs + 1];
                for (int r = 0; r <= rings; r++)
                    for (int g = 0; g <= segs; g++)
                    {
                        float v = Mathf.PI * r / rings, u = Mathf.PI * 2f * (g % segs) / segs;
                        var dir = new Vector3(Mathf.Sin(v) * Mathf.Cos(u), Mathf.Cos(v), Mathf.Sin(v) * Mathf.Sin(u));
                        float lump = 1f + (Mathf.PerlinNoise(seed * 1.37f + dir.x * 1.6f + dir.y * 0.9f + 5f, seed * 0.71f + dir.z * 1.6f - dir.y * 0.7f + 5f) - 0.5f) * lumps;
                        var n = new Vector3(dir.x / radii.x, dir.y / radii.y, dir.z / radii.z).normalized;
                        idx[r, g] = Vertex(centre + Vector3.Scale(dir, radii) * lump, n, col);
                    }
                for (int r = 0; r < rings; r++)
                    for (int g = 0; g < segs; g++)
                    {
                        if (r > 0) Triangle(idx[r, g], idx[r, g + 1], idx[r + 1, g + 1]);
                        if (r < rings - 1) Triangle(idx[r, g], idx[r + 1, g + 1], idx[r + 1, g]);
                    }
            }

            /// <summary>A thin square bar between two points (rigging, braces, rails).</summary>
            public void Bar(Vector3 from, Vector3 to, float thickness, Color col)
            {
                var d = to - from;
                if (d.sqrMagnitude < 1e-6f) return;
                var saved = Transform;
                Transform = saved * Matrix4x4.TRS((from + to) * 0.5f, Quaternion.LookRotation(d.normalized, Mathf.Abs(d.normalized.y) > 0.99f ? Vector3.forward : Vector3.up), Vector3.one);
                Box(Vector3.zero, new Vector3(thickness, thickness, d.magnitude), col);
                Transform = saved;
            }

            /// <summary>A wooden crate standing on <paramref name="baseCentre"/>, with corner posts and edge slats.</summary>
            public void Crate(Vector3 baseCentre, float size, Color col, float yaw = 0f)
            {
                var saved = Transform;
                Transform = saved * Matrix4x4.TRS(baseCentre, Quaternion.Euler(0f, yaw, 0f), Vector3.one);
                float t = size * 0.1f, o = size * 0.5f;
                Box(new Vector3(0f, o, 0f), Vector3.one * size, col);
                foreach (float sx in new[] { -1f, 1f })
                    foreach (float sz in new[] { -1f, 1f }) Box(new Vector3(sx * o, o, sz * o), new Vector3(t * 1.3f, size + 0.02f, t * 1.3f), Trim);
                foreach (float y in new[] { t * 0.5f, size - t * 0.5f })
                    foreach (float sd in new[] { -1f, 1f })
                    {
                        Box(new Vector3(0f, y, sd * o), new Vector3(size, t, t * 0.7f), Trim);
                        Box(new Vector3(sd * o, y, 0f), new Vector3(t * 0.7f, t, size), Trim);
                    }
                Transform = saved;
            }

            /// <summary>A barrel standing on <paramref name="baseCentre"/>: bulged staves and two dark hoops.</summary>
            public void Barrel(Vector3 baseCentre, float radius, float height, Color col)
            {
                Prism(baseCentre, radius * 0.86f, height * 0.5f, 10, col, 1f / 0.86f);
                Prism(baseCentre + Vector3.up * height * 0.5f, radius, height * 0.5f, 10, col, 0.86f, Color.Lerp(col, Ink, 0.35f));
                Prism(baseCentre + Vector3.up * height * 0.2f, radius * 0.95f, 0.06f, 10, Ink);
                Prism(baseCentre + Vector3.up * height * 0.76f, radius * 0.95f, 0.06f, 10, Ink);
            }

            public Mesh Save(string name)
            {
                Directory();
                string path = $"{MeshDir}/{name}.asset";
                var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                bool create = mesh == null;
                if (create) mesh = new Mesh();
                mesh.Clear();
                mesh.name = name;
                mesh.indexFormat = _v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
                mesh.SetVertices(_v); mesh.SetNormals(_n); mesh.SetColors(_c); mesh.SetTriangles(_t, 0);
                mesh.RecalculateBounds();
                if (create) AssetDatabase.CreateAsset(mesh, path); else EditorUtility.SetDirty(mesh);
                return mesh;
            }
        }

        private static void Directory()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Game/Data/Meshes")) AssetDatabase.CreateFolder("Assets/_Game/Data", "Meshes");
            if (!AssetDatabase.IsValidFolder(MeshDir)) AssetDatabase.CreateFolder("Assets/_Game/Data/Meshes", "Art");
        }

        // ---------------- houses ----------------
        // Every variant shares the house prefab's layout: front wall at z = +2, door left of centre (x ≈ -0.9),
        // ground-floor front window at x = +0.9, y = 1.6 (where the prefab's Shutters sit), porch lantern at (0, 2.3, 2.25).

        /// <summary>Three shapes (cottage, tall house, long low house), each in two dressings: variant % 3 is the shape, variants 3–5 are the second dressing.</summary>
        public const int HouseVariants = 6;
        private const float BackWindowX = -0.6f;

        /// <summary>Purpose: the walls, roof, door, trims and window boxes of a house variant (the "Body", tinted and desaturated by HouseView).</summary>
        public static Mesh HouseBody(int variant)
        {
            var b = new Builder();
            int shape = variant % 3; bool alt = variant >= 3;
            Color roof = shape == 0 ? RoofRed : shape == 1 ? RoofSlate : RoofOchre;
            Color door = shape == 2 ? DoorGreen : DoorBlue;
            if (alt) { roof = shape == 0 ? RoofOchre : shape == 1 ? RoofRed : RoofSlate; door = shape == 2 ? DoorBlue : DoorGreen; }
            float w = shape == 1 ? 3.8f : shape == 2 ? 5f : 4.4f;     // width (x)
            float back = shape == 1 ? -2.6f : -2f;                      // back wall z
            float h = shape == 1 ? 5.2f : shape == 2 ? 2.5f : 2.9f;   // wall height
            float d = 2f - back, zc = (2f + back) * 0.5f;
            b.Box(new Vector3(0f, 0.2f, zc), new Vector3(w + 0.2f, 0.4f, d + 0.2f), Stone);          // plinth
            b.Box(new Vector3(0f, 0.4f + (h - 0.4f) * 0.5f, zc), new Vector3(w, h - 0.4f, d), Wall);  // walls
            foreach (float sx in new[] { -1f, 1f })                                                   // corner boards
                foreach (float z in new[] { 2f, back })
                    b.Box(new Vector3(sx * (w * 0.5f), h * 0.5f + 0.2f, z), new Vector3(0.16f, h - 0.4f, 0.16f), Trim);
            // Door with frame and step.
            float doorW = shape == 2 ? 1.6f : 0.95f, doorX = shape == 2 ? -0.9f : -0.9f;
            b.Box(new Vector3(doorX, 1.15f, 2.03f), new Vector3(doorW + 0.2f, 1.95f, 0.08f), Trim);
            b.Box(new Vector3(doorX, 1.1f, 2.07f), new Vector3(doorW, 1.8f, 0.06f), door);
            b.Box(new Vector3(doorX, 0.12f, 2.35f), new Vector3(doorW + 0.4f, 0.24f, 0.6f), Stone);
            // Window frames (the glass is the separate "Windows" mesh) and a window box with flowers.
            foreach (var win in Windows(variant)) b.Box(new Vector3(win.x, win.y, win.z), new Vector3(win.w + 0.18f, win.h + 0.18f, 0.06f), Trim);
            foreach (var win in Windows(variant))
            {
                b.Box(new Vector3(win.x, win.y - win.h * 0.5f - 0.12f, 2.09f), new Vector3(win.w + 0.34f, 0.09f, 0.18f), Stone);   // sill
                b.Box(new Vector3(win.x, win.y, 2.1f), new Vector3(0.05f, win.h, 0.03f), Trim);                                    // glazing bars
                b.Box(new Vector3(win.x, win.y, 2.1f), new Vector3(win.w, 0.05f, 0.03f), Trim);
            }
            // Side and back windows: frames and glazing bars round the glass of the "Windows" mesh.
            float sideY = shape == 1 ? 1.65f : 1.55f;
            foreach (float sx in new[] { -1f, 1f })
            {
                b.Box(new Vector3(sx * (w * 0.5f + 0.005f), sideY, zc), new Vector3(0.05f, 0.98f, 1.08f), Trim);
                b.Box(new Vector3(sx * (w * 0.5f + 0.06f), sideY, zc), new Vector3(0.03f, 0.8f, 0.05f), Trim);
                b.Box(new Vector3(sx * (w * 0.5f + 0.06f), sideY, zc), new Vector3(0.03f, 0.05f, 0.9f), Trim);
                b.Box(new Vector3(sx * (w * 0.5f + 0.07f), sideY - 0.52f, zc), new Vector3(0.16f, 0.09f, 1.2f), Stone);
            }
            if (shape == 1)
            {
                b.Box(new Vector3(w * 0.5f + 0.005f, 3.9f, zc), new Vector3(0.05f, 0.98f, 1.08f), Trim);
                b.Box(new Vector3(0f, 2.95f, zc), new Vector3(w + 0.1f, 0.14f, d + 0.1f), Trim);        // band between the two floors
            }
            b.Box(new Vector3(BackWindowX, sideY, back - 0.005f), new Vector3(1.08f, 0.98f, 0.05f), Trim);
            b.Box(new Vector3(BackWindowX, sideY, back - 0.06f), new Vector3(0.05f, 0.8f, 0.03f), Trim);
            b.Box(new Vector3(BackWindowX, sideY, back - 0.06f), new Vector3(0.9f, 0.05f, 0.03f), Trim);
            b.Box(new Vector3(BackWindowX, sideY - 0.52f, back - 0.07f), new Vector3(1.2f, 0.09f, 0.16f), Stone);
            // Door furniture: lintel, mid rail and a brass knob.
            b.Box(new Vector3(doorX, 2.22f, 2.08f), new Vector3(doorW + 0.45f, 0.14f, 0.2f), Stone);
            b.Box(new Vector3(doorX, 1.25f, 2.105f), new Vector3(doorW - 0.12f, 0.06f, 0.03f), Trim);
            b.Box(new Vector3(doorX + doorW * 0.34f, 1.05f, 2.12f), new Vector3(0.09f, 0.09f, 0.06f), Amber);
            // Eave boards under the roof edge, front and back.
            foreach (float z in new[] { 2.14f, back - 0.14f }) b.Box(new Vector3(0f, h - 0.08f, z), new Vector3(w + 0.5f, 0.16f, 0.1f), Trim);
            b.Box(new Vector3(0.9f, 0.98f, 2.16f), new Vector3(1.2f, 0.22f, 0.3f), Leaf);
            for (int i = 0; i < 4; i++) b.Box(new Vector3(0.5f + i * 0.27f, 1.14f, 2.18f), new Vector3(0.12f, 0.12f, 0.12f), Flower);
            // Roof.
            if (shape == 1) b.Gable(new Vector3(0f, h, zc), w + 0.6f, d + 0.6f, 2.2f, 0.18f, roof, Wall, true, 11);
            else b.Gable(new Vector3(0f, h, zc), w + 0.6f, d + 0.6f, shape == 2 ? 1.3f : 1.9f, 0.18f, roof, Wall, false, 23 + variant);
            // Ridge cap along the top of the roof.
            float rise = shape == 1 ? 2.2f : shape == 2 ? 1.3f : 1.9f;
            Color ridge = Color.Lerp(roof, Ink, 0.4f); ridge.a = 0f;
            b.Box(new Vector3(0f, h + rise + 0.2f, zc), shape == 1 ? new Vector3(0.26f, 0.14f, d + 0.75f) : new Vector3(w + 0.75f, 0.14f, 0.26f), ridge);
            // Chimney (crooked, Art Bible §5).
            var saved = b.Transform;
            b.Transform = Matrix4x4.TRS(new Vector3(w * 0.28f, h + 1.1f, back + 1f), Quaternion.Euler(0f, 0f, 4f), Vector3.one);
            b.Box(Vector3.zero, new Vector3(0.6f, 2.4f, 0.6f), Brick, Brick);
            b.Box(new Vector3(0f, 1.25f, 0f), new Vector3(0.75f, 0.15f, 0.75f), Stone);
            b.Prism(new Vector3(0f, 1.32f, 0f), 0.17f, 0.36f, 8, C(0.7f, 0.42f, 0.32f), 0.85f, Ink);   // chimney pot
            b.Transform = saved;
            Yard(b, shape, alt, w, h, back, doorX, doorW, roof);
            return b.Save("House_Body_" + variant);
        }

        /// <summary>Purpose: what makes a house a home: a flagstone path, a bush by the wall, and per variant a porch roof and picket fence, a rain barrel and bench, or a dormer and wood pile.</summary>
        /// <remarks>Notes: part of the Body mesh, so the yard greys and blooms with the household (Art Bible §4). Stays within about 4.3 m of the house centre.</remarks>
        private static void Yard(Builder b, int shape, bool alt, float w, float h, float back, float doorX, float doorW, Color roof)
        {
            var saved = b.Transform;
            for (int i = 0; i < 3; i++)                                                         // flagstones from the step
            {
                b.Transform = saved * Matrix4x4.TRS(new Vector3(doorX + (i % 2 == 0 ? 0.1f : -0.12f), 0.03f, 2.95f + i * 0.6f), Quaternion.Euler(0f, i * 13f - 9f, 0f), Vector3.one);
                b.Box(Vector3.zero, new Vector3(0.78f - i * 0.06f, 0.06f, 0.48f), Stone);
            }
            b.Transform = saved;
            float bx = w * 0.5f + 0.35f;
            b.Blob(new Vector3(bx, 0.42f, 1.5f), new Vector3(0.7f, 0.58f, 0.66f), Foliage, 31 + shape, 10, 6);
            b.Blob(new Vector3(bx - 0.1f, 0.34f, 0.75f), new Vector3(0.5f, 0.42f, 0.5f), Leaf, 37 + shape, 9, 5);
            if (alt) Dressing(b, shape, w, h, back, roof);
            if (shape == 0)
            {
                b.Transform = saved * Matrix4x4.TRS(new Vector3(doorX, 2.5f, 2.42f), Quaternion.Euler(20f, 0f, 0f), Vector3.one);   // porch roof
                b.Box(Vector3.zero, new Vector3(doorW + 0.75f, 0.09f, 0.9f), roof);
                b.Transform = saved;
                foreach (float sx in new[] { -1f, 1f }) b.Bar(new Vector3(doorX + sx * (doorW * 0.5f + 0.22f), 1.95f, 2.08f), new Vector3(doorX + sx * (doorW * 0.5f + 0.22f), 2.36f, 2.7f), 0.07f, Trim);
                Pickets(b, new Vector3(doorX + 0.75f, 0f, 3.25f), new Vector3(w * 0.5f + 0.7f, 0f, 3.25f), Paper);
                Pickets(b, new Vector3(-w * 0.5f - 0.7f, 0f, 3.25f), new Vector3(doorX - 0.75f, 0f, 3.25f), Paper);
            }
            else if (shape == 1)
            {
                b.Barrel(new Vector3(-w * 0.5f - 0.42f, 0f, 1.45f), 0.36f, 0.95f, Wood);                                        // rain barrel under the eave
                b.Box(new Vector3(-w * 0.5f - 0.12f, 1.6f, 1.45f), new Vector3(0.1f, 1.4f, 0.1f), Steel);                        // down pipe
                b.Box(new Vector3(0.9f, 0.5f, 2.62f), new Vector3(1.3f, 0.07f, 0.36f), WoodLight);                               // bench under the window
                foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(0.9f + sx * 0.55f, 0.25f, 2.62f), new Vector3(0.08f, 0.5f, 0.32f), Wood);
            }
            else
            {
                // Dormer on the front slope.
                b.Box(new Vector3(1.25f, h + 0.68f, 1.2f), new Vector3(1.15f, 0.95f, 1.3f), Wall);
                b.Box(new Vector3(1.25f, h + 0.72f, 1.86f), new Vector3(0.8f, 0.66f, 0.05f), Trim);
                b.Box(new Vector3(1.25f, h + 0.72f, 1.88f), new Vector3(0.64f, 0.5f, 0.05f), Ink);
                b.Box(new Vector3(1.25f, h + 0.72f, 1.91f), new Vector3(0.05f, 0.5f, 0.02f), Trim);
                b.Gable(new Vector3(1.25f, h + 1.15f, 1.15f), 1.5f, 1.7f, 0.5f, 0.1f, roof, Wall, true);
                // Wood pile against the side wall.
                for (int row = 0; row < 3; row++)
                    for (int i = 0; i < 5 - row; i++)
                    {
                        b.Transform = saved * Matrix4x4.TRS(new Vector3(-w * 0.5f - 0.42f, 0.14f + row * 0.25f, -1.2f + (i + row * 0.5f) * 0.29f), Quaternion.Euler(0f, 0f, 90f), Vector3.one);
                        b.Prism(new Vector3(0f, -0.35f, 0f), 0.14f, 0.7f, 8, Trunk, 1f, WoodLight);
                    }
                b.Transform = saved;
            }
        }

        /// <summary>Purpose: the second dressing of each house shape: a lean-to shed (cottage), dark timber framing (tall house), a striped shop awning and a second chimney (long house).</summary>
        private static void Dressing(Builder b, int shape, float w, float h, float back, Color roof)
        {
            var saved = b.Transform;
            if (shape == 0)
            {
                float x = -w * 0.5f - 0.65f;
                b.Box(new Vector3(x, 0.95f, -0.6f), new Vector3(1.3f, 1.9f, 2.2f), Wall);
                b.Box(new Vector3(x, 0.15f, -0.6f), new Vector3(1.4f, 0.3f, 2.3f), Stone);
                b.Transform = saved * Matrix4x4.TRS(new Vector3(x - 0.05f, 2.12f, -0.6f), Quaternion.Euler(0f, 0f, 16f), Vector3.one);
                b.Box(Vector3.zero, new Vector3(1.65f, 0.12f, 2.5f), roof);
                b.Transform = saved;
                b.Box(new Vector3(x, 0.95f, 0.52f), new Vector3(0.8f, 1.5f, 0.06f), Trim);                    // shed door
                b.Box(new Vector3(x, 0.95f, 0.55f), new Vector3(0.66f, 1.36f, 0.05f), Wood);
            }
            else if (shape == 1)
            {
                float z = 2.03f;                                                                                // timber framing on the upper floor
                foreach (float x in new[] { -w * 0.5f + 0.5f, 0f, w * 0.5f - 0.5f }) b.Box(new Vector3(x, 4.05f, z), new Vector3(0.12f, 2.1f, 0.06f), Trim);
                b.Box(new Vector3(0f, 5.05f, z), new Vector3(w, 0.12f, 0.06f), Trim);
                b.Bar(new Vector3(-w * 0.5f + 0.1f, 3.1f, z), new Vector3(-w * 0.5f + 0.5f, 3.7f, z), 0.1f, Trim);
                b.Bar(new Vector3(w * 0.5f - 0.1f, 3.1f, z), new Vector3(w * 0.5f - 0.5f, 3.7f, z), 0.1f, Trim);
            }
            else
            {
                Color stripe = Color.Lerp(roof, Paper, 0.15f);                                                  // awning over the shop window
                for (int i = 0; i < 6; i++)
                {
                    b.Transform = saved * Matrix4x4.TRS(new Vector3(0.4f + i * 0.22f, 2.28f, 2.45f), Quaternion.Euler(24f, 0f, 0f), Vector3.one);
                    b.Box(Vector3.zero, new Vector3(0.22f, 0.05f, 0.95f), i % 2 == 0 ? stripe : Paper);
                }
                b.Transform = saved;
                foreach (float x in new[] { 0.33f, 1.61f }) b.Bar(new Vector3(x, 2.1f, 2.86f), new Vector3(x, 1.2f, 2.1f), 0.05f, Trim);
                b.Transform = saved * Matrix4x4.TRS(new Vector3(-w * 0.3f, h + 0.8f, back + 1f), Quaternion.Euler(0f, 0f, -3f), Vector3.one);
                b.Box(Vector3.zero, new Vector3(0.5f, 1.8f, 0.5f), Brick);
                b.Box(new Vector3(0f, 0.95f, 0f), new Vector3(0.64f, 0.14f, 0.64f), Stone);
                b.Transform = saved;
            }
        }

        /// <summary>Purpose: a part that appears as a home's colour returns (Art Bible §4.2). Stage 1: a laundry line behind the house. Stage 2: flowers along the path and a child's chalk drawing by the door. Stage 3: bunting to a pole in the yard and open shutters at the front window.</summary>
        /// <remarks>Usage: three child objects of the house prefab, switched on by HouseView. One set fits all house variants (positions stay clear of each variant's yard).</remarks>
        public static Mesh HouseDetail(int stage)
        {
            var b = new Builder();
            Color fadedBlue = C(0.55f, 0.65f, 0.78f), linen = C(0.9f, 0.88f, 0.8f);
            if (stage == 1)
            {
                foreach (float x in new[] { -1.6f, 1.6f }) b.Prism(new Vector3(x, 0f, -3.9f), 0.06f, 1.95f, 6, Trunk);
                b.Bar(new Vector3(-1.6f, 1.85f, -3.9f), new Vector3(1.6f, 1.85f, -3.9f), 0.025f, Ink);
                float[] xs = { -1.1f, -0.45f, 0.25f, 0.95f }; float[] ws = { 0.5f, 0.42f, 0.6f, 0.38f }; float[] hs = { 0.75f, 0.5f, 0.9f, 0.55f };
                Color[] cs = { linen, fadedBlue, Paper, C(0.72f, 0.6f, 0.55f) };
                for (int i = 0; i < 4; i++) b.Box(new Vector3(xs[i], 1.83f - hs[i] * 0.5f, -3.9f), new Vector3(ws[i], hs[i], 0.04f), cs[i]);
            }
            else if (stage == 2)
            {
                var rnd = new System.Random(52);
                Color[] heads = { Flower, Amber, Paper, Flower, C(0.62f, 0.5f, 0.8f) };
                for (int i = 0; i < 12; i++)
                {
                    float x = -0.9f + (i % 2 == 0 ? -0.58f : 0.58f) + ((float)rnd.NextDouble() - 0.5f) * 0.2f, z = 2.8f + (i / 2) * 0.25f + (float)rnd.NextDouble() * 0.1f;
                    float hgt = 0.22f + (float)rnd.NextDouble() * 0.2f;
                    b.Box(new Vector3(x, hgt * 0.5f, z), new Vector3(0.035f, hgt, 0.035f), Leaf);
                    b.Box(new Vector3(x, hgt + 0.05f, z), Vector3.one * 0.13f, heads[i % heads.Length]);
                }
                // Chalk on the wall left of the door: a sun and a little boat.
                float cz = 2.012f;
                b.Box(new Vector3(-1.72f, 1.2f, cz), new Vector3(0.14f, 0.14f, 0.012f), Amber);
                foreach (float a in new[] { 0f, 45f, 90f, 135f })
                {
                    var saved = b.Transform;
                    b.Transform = saved * Matrix4x4.TRS(new Vector3(-1.72f, 1.2f, cz), Quaternion.Euler(0f, 0f, a), Vector3.one);
                    b.Box(Vector3.zero, new Vector3(0.3f, 0.025f, 0.01f), Amber);
                    b.Transform = saved;
                }
                b.Box(new Vector3(-1.7f, 0.72f, cz), new Vector3(0.3f, 0.07f, 0.012f), Paper);
                b.Box(new Vector3(-1.7f, 0.86f, cz), new Vector3(0.025f, 0.22f, 0.012f), Paper);
                b.Box(new Vector3(-1.64f, 0.88f, cz), new Vector3(0.1f, 0.12f, 0.012f), Paper);
            }
            else
            {
                var pole = new Vector3(-3.0f, 0f, 3.5f); var top = pole + Vector3.up * 2.9f; var eave = new Vector3(-1.85f, 2.42f, 2.1f);
                b.Prism(pole, 0.06f, 2.95f, 6, Paper, 0.7f);
                b.Bar(top, eave, 0.02f, Ink);
                Color[] flags = { Amber, Flower, DoorBlue, Paper, Leaf, Amber, SignalRed };
                var along = (eave - top).normalized; var side = Vector3.Cross(Vector3.up, along).normalized;
                for (int i = 0; i < 7; i++)
                {
                    var p = Vector3.Lerp(top, eave, (i + 0.7f) / 7.6f) - Vector3.up * (0.05f * Mathf.Sin((i + 0.7f) / 7.6f * Mathf.PI));
                    Vector3 a = p - along * 0.11f, c = p + along * 0.11f, d = p - Vector3.up * 0.26f;
                    b.Face(flags[i], a + side * 0.006f, c + side * 0.006f, d + side * 0.006f);
                    b.Face(flags[i], c - side * 0.006f, a - side * 0.006f, d - side * 0.006f);
                }
                foreach (float sx in new[] { -1f, 1f })                                                          // open shutters either side of the front window
                {
                    b.Box(new Vector3(0.9f + sx * 0.7f, 1.65f, 2.07f), new Vector3(0.3f, 1.0f, 0.05f), DoorGreen);
                    foreach (float y in new[] { 1.35f, 1.95f }) b.Box(new Vector3(0.9f + sx * 0.7f, y, 2.1f), new Vector3(0.26f, 0.05f, 0.03f), Trim);
                }
            }
            return b.Save("House_Detail_" + stage);
        }

        /// <summary>A white picket fence from one ground point to another.</summary>
        private static void Pickets(Builder b, Vector3 from, Vector3 to, Color col)
        {
            var d = to - from; float len = d.magnitude;
            if (len < 0.4f) return;
            var saved = b.Transform;
            b.Transform = saved * Matrix4x4.TRS(from, Quaternion.LookRotation(d.normalized), Vector3.one);   // local +z runs along the fence
            for (float z = 0.28f; z < len - 0.2f; z += 0.3f) b.Box(new Vector3(0f, 0.4f, z), new Vector3(0.04f, 0.78f, 0.15f), col);
            foreach (float y in new[] { 0.25f, 0.62f }) b.Box(new Vector3(-0.045f, y, len * 0.5f), new Vector3(0.05f, 0.07f, len), col);
            foreach (float z in new[] { 0f, len }) b.Box(new Vector3(0f, 0.47f, z), new Vector3(0.13f, 0.94f, 0.13f), col);
            b.Transform = saved;
        }

        private struct Win { public float x, y, z, w, h; public Win(float x, float y, float z, float w, float h) { this.x = x; this.y = y; this.z = z; this.w = w; this.h = h; } }

        private static IEnumerable<Win> Windows(int variant)
        {
            int shape = variant % 3;
            yield return new Win(0.9f, 1.65f, 2.03f, 1.0f, 0.95f);
            if (shape == 1) { yield return new Win(-0.9f, 3.9f, 2.03f, 0.8f, 0.95f); yield return new Win(0.9f, 3.9f, 2.03f, 0.8f, 0.95f); }
            if (shape == 2) yield return new Win(2.05f, 1.65f, 2.03f, 0.5f, 0.6f);
        }

        /// <summary>Purpose: the glass of a variant's windows (front, sides, back); a separate renderer that glows at night.</summary>
        public static Mesh HouseWindows(int variant)
        {
            var b = new Builder();
            int shape = variant % 3;
            float w = shape == 1 ? 3.8f : shape == 2 ? 5f : 4.4f, back = shape == 1 ? -2.6f : -2f;
            foreach (var win in Windows(variant)) b.Box(new Vector3(win.x, win.y, win.z + 0.03f), new Vector3(win.w, win.h, 0.05f), Ink);
            float y = shape == 1 ? 1.65f : 1.55f;
            b.Box(new Vector3(w * 0.5f + 0.03f, y, (2f + back) * 0.5f), new Vector3(0.05f, 0.8f, 0.9f), Ink);
            b.Box(new Vector3(-w * 0.5f - 0.03f, y, (2f + back) * 0.5f), new Vector3(0.05f, 0.8f, 0.9f), Ink);
            if (shape == 1) b.Box(new Vector3(w * 0.5f + 0.03f, 3.9f, (2f + back) * 0.5f), new Vector3(0.05f, 0.8f, 0.9f), Ink);
            b.Box(new Vector3(BackWindowX, y, back - 0.03f), new Vector3(0.9f, 0.8f, 0.05f), Ink);
            return b.Save("House_Windows_" + variant);
        }

        public static Vector3 HouseBoxSize(int variant) { int shape = variant % 3; return new Vector3(shape == 1 ? 3.8f : shape == 2 ? 5f : 4.4f, shape == 1 ? 7.4f : shape == 2 ? 3.8f : 4.8f, shape == 1 ? 4.6f : 4f); }
        public static Vector3 HouseBoxCentre(int variant) { var s = HouseBoxSize(variant); return new Vector3(0f, s.y * 0.5f, variant % 3 == 1 ? -0.3f : 0f); }

        // ---------------- islands ----------------

        /// <summary>Segments round an island mesh (every ring has this many vertices; the last ring lies 7 m past the coast).</summary>
        public const int IslandSegs = 256;

        // The spits and harbour arms that give each island its own outline: direction (degrees, 0 = +x, 90 = +z, from the island centre),
        // angular width (degrees) and reach past the round coast (m). Kinds follow the Fisher's Reach islands: 0 Lighthouse Point,
        // 1 Gull Haven, 2 Netmakers' Row, 3 Kettle Isle. Arms only point away from the central channel, the patrol routes and the
        // Act I set pieces (cave mouth, reed beds, reefs, salvage), so the sailing space the story uses is unchanged.
        private static readonly float[][] IslandArms =
        {
            new[] { 88f, 11f, 26f,   185f, 13f, 20f },      // a north spit and a west horn either side of the lighthouse head
            new[] { 25f, 9f, 22f,    65f, 9f, 22f },        // two arms round a sheltered haven
            new[] { 225f, 10f, 36f,  256f, 7f, 8f },        // one long row out to sea, with a hook
            new[] { 330f, 8f, 30f,   15f, 10f, 10f },       // the kettle's spout and a low shoulder
        };

        /// <summary>Purpose: how strongly a direction lies on one of an island's arms (0 = round coast, 1 = the arm's centre line).</summary>
        /// <param name="kind">Island kind (0–3), or −1 for a plain round islet.</param>
        public static float ArmWeight(int kind, float angle, out float reach)
        {
            reach = 0f; float best = 0f;
            if (kind < 0 || kind >= IslandArms.Length) return 0f;
            var arms = IslandArms[kind];
            for (int i = 0; i < arms.Length; i += 3)
            {
                float d = Mathf.DeltaAngle(angle * Mathf.Rad2Deg, arms[i]) / arms[i + 1];
                float w = Mathf.Exp(-d * d);
                reach += w * arms[i + 2];
                best = Mathf.Max(best, w);
            }
            return best;
        }

        /// <summary>Purpose: the directions (radians) and lengths past the round coast of an island kind's arms, for placing things along them.</summary>
        public static IEnumerable<Vector2> Arms(int kind)
        {
            if (kind < 0 || kind >= IslandArms.Length) yield break;
            for (int i = 0; i < IslandArms[kind].Length; i += 3) yield return new Vector2(IslandArms[kind][i] * Mathf.Deg2Rad, IslandArms[kind][i + 2]);
        }

        /// <summary>Purpose: an island's coast radius per segment: a round, slightly irregular coast that never comes closer than the houses need, plus the kind's arms.</summary>
        public static float[] IslandCoast(int kind, float radius, int seed)
        {
            var coast = new float[IslandSegs];
            float ox = seed * 13.7f, oz = seed * 7.3f;
            for (int s = 0; s < IslandSegs; s++)
            {
                float a = s * Mathf.PI * 2f / IslandSegs;
                float c = radius + (Mathf.PerlinNoise(ox + Mathf.Cos(a) * 1.3f, oz + Mathf.Sin(a) * 1.3f) - 0.5f) * 9f
                                 + (Mathf.PerlinNoise(ox + 40f + Mathf.Cos(a) * 4f, oz + Mathf.Sin(a) * 4f) - 0.5f) * 3f;
                c = Mathf.Max(c, radius - 1f); // houses near the shore keep their land
                ArmWeight(kind, a, out float reach);
                coast[s] = c + reach;
            }
            return coast;
        }

        /// <summary>Purpose: an island's terrain: its coastline (see <see cref="IslandCoast"/>), a sand beach sloping under the sea, grass, hills that stay flat where houses and set pieces stand, and rocky ridges along the arms.</summary>
        /// <param name="centre">Island centre (y ignored).</param>
        /// <param name="radius">Mean coast radius of the round part (m).</param>
        /// <param name="flat">World points that must stay at ground level (house, landmark and set-piece positions).</param>
        /// <param name="coast">Out: the coast radius per segment (for foam and props).</param>
        /// <param name="kind">Island kind (0–3) for its arms, or −1 for a plain round islet.</param>
        /// <param name="lanes">World-space lane segments (pairs of points) painted as trodden earth, or null.</param>
        public static Mesh IslandMesh(string name, Vector3 centre, float radius, IList<Vector3> flat, int seed, out float[] coast, int kind = -1, IList<Vector3> lanes = null)
        {
            const int segs = IslandSegs;
            int rings = kind < 0 ? 24 : 64;
            float ground = 1f;
            var b = new Builder();
            coast = IslandCoast(kind, radius, seed);
            float ox = seed * 13.7f, oz = seed * 7.3f;
            var idx = new int[rings + 1, segs];
            for (int r = 0; r <= rings; r++)
                for (int s = 0; s < segs; s++)
                {
                    float a = s * Mathf.PI * 2f / segs;
                    float edge = coast[s] + 7f;                       // mesh runs 7 m past the coast, under water
                    float dist = edge * r / rings;
                    var p = centre + new Vector3(Mathf.Cos(a) * dist, 0f, Mathf.Sin(a) * dist);
                    float toCoast = coast[s] - dist;                  // + inland, - seaward
                    float near = NearestDistance(p, flat);
                    float clear = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(7f, 20f, near));
                    float hill = Mathf.PerlinNoise(ox + p.x * 0.035f, oz + p.z * 0.035f);
                    hill = Mathf.Max(0f, hill - 0.35f) * 18f * clear * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(4f, 16f, toCoast));
                    // Arms: a rocky ridge that rises straight from the water, beyond the round part of the island.
                    float arm = ArmWeight(kind, a, out _);
                    float onArm = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.6f, arm)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(radius - 4f, radius + 6f, dist));
                    float ridge = onArm * clear * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 4f, toCoast)) * (3.2f + 5.5f * Mathf.PerlinNoise(ox + 9f + p.x * 0.11f, oz + p.z * 0.11f));
                    float y = toCoast >= 4f ? ground + hill
                            : toCoast >= 0f ? Mathf.Lerp(0.25f, ground, toCoast / 4f) + hill
                            : Mathf.Lerp(0.25f, -2.5f, -toCoast / 7f);
                    p.y = y + ridge;
                    Color col = TerrainMask(toCoast, near);
                    col.b = onArm * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(3.4f, 6f, toCoast)));   // rock: the arm's shore instead of a beach
                    col.a = LaneMask(p, lanes);
                    idx[r, s] = b.Vertex(p - new Vector3(centre.x, 0f, centre.z), Vector3.up, col);
                }
            for (int r = 0; r < rings; r++)
                for (int s = 0; s < segs; s++)
                {
                    int s1 = (s + 1) % segs;
                    b.Triangle(idx[r, s], idx[r + 1, s1], idx[r + 1, s]);
                    b.Triangle(idx[r, s], idx[r, s1], idx[r + 1, s1]);
                }
            var m = b.Save(name);
            m.RecalculateNormals();
            EditorUtility.SetDirty(m);
            return m;
        }

        /// <summary>Purpose: the lane mask at a point: 1 on a lane's centre line, falling to 0 four metres away (the shader draws the lane where it is above 0.6).</summary>
        private static float LaneMask(Vector3 p, IList<Vector3> lanes)
        {
            if (lanes == null) return 0f;
            float best = 999f;
            var q = new Vector2(p.x, p.z);
            for (int i = 0; i + 1 < lanes.Count; i += 2)
            {
                Vector2 a = new Vector2(lanes[i].x, lanes[i].z), ab = new Vector2(lanes[i + 1].x, lanes[i + 1].z) - a;
                float t = ab.sqrMagnitude < 0.0001f ? 0f : Mathf.Clamp01(Vector2.Dot(q - a, ab) / ab.sqrMagnitude);
                best = Mathf.Min(best, (q - (a + ab * t)).magnitude);
            }
            return Mathf.Clamp01(1f - best / 4f);
        }

        /// <summary>Purpose: world points on an island's painted lanes (read back from the saved mesh), so trees, bushes and grass can keep off them.</summary>
        public static List<Vector3> LanePoints(Mesh terrain, Matrix4x4 toWorld)
        {
            var pts = new List<Vector3>();
            var v = terrain.vertices; var c = terrain.colors;
            for (int i = 0; i < v.Length && i < c.Length; i++) if (c[i].a > 0.6f) pts.Add(toWorld.MultiplyPoint3x4(v[i]));
            return pts;
        }

        /// <summary>Purpose: the vertex "colour" of island ground. It is not a colour: the toon shader's island mode reads r = distance inland from the waterline, g = wear near houses, b = rock (the arms' shores) and a = lanes, and paints the ground per pixel.</summary>
        public static Color TerrainMask(float toCoast, float nearestHouse) => new Color(Mathf.Clamp01((toCoast + 8f) / 24f), Mathf.Clamp01(1f - nearestHouse / 9f), 0f, 0f);

        /// <summary>Purpose: rewrite the coast and house-wear masks of a saved island mesh (see <see cref="TerrainMask"/>) without changing its shape, its rock or its lanes, so houses and props stay where they stand.</summary>
        /// <param name="toWorld">The terrain object's local-to-world matrix.</param>
        /// <param name="flat">World positions of houses and set pieces on this island.</param>
        public static void RepaintTerrain(Mesh terrain, Matrix4x4 toWorld, IList<Vector3> flat)
        {
            var coast = CoastFromTerrain(terrain);
            var v = terrain.vertices; var old = terrain.colors; var cols = new Color[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                cols[i] = TerrainMask(coast[i % IslandSegs] - new Vector2(v[i].x, v[i].z).magnitude, NearestDistance(toWorld.MultiplyPoint3x4(v[i]), flat));
                if (old.Length == v.Length) { cols[i].b = old[i].b; cols[i].a = old[i].a; }
            }
            terrain.colors = cols;
            EditorUtility.SetDirty(terrain);
        }

        private static float NearestDistance(Vector3 p, IList<Vector3> pts)
        {
            float best = 999f;
            foreach (var q in pts) { float d = new Vector2(p.x - q.x, p.z - q.z).magnitude; if (d < best) best = d; }
            return best;
        }

        /// <summary>Purpose: the foam along the coast, at sea level (Art Bible §5 "ink-line foam edges"): a band that swells and thins to nothing, plus a thin broken line further out.</summary>
        public static Mesh FoamMesh(string name, float[] coast, int seed)
        {
            var b = new Builder();
            int segs = coast.Length;
            var wide = new float[segs]; var thin = new float[segs];
            for (int s = 0; s < segs; s++)
            {
                // Sample the noise on a circle so the band closes without a seam.
                float a = s * Mathf.PI * 2f / segs;
                wide[s] = Mathf.Max(0f, Mathf.PerlinNoise(seed * 3.1f + 20f + Mathf.Cos(a) * 4.5f, 20f + Mathf.Sin(a) * 4.5f) - 0.3f) * 4.2f;
                thin[s] = Mathf.Max(0f, Mathf.PerlinNoise(seed * 5.3f + 60f + Mathf.Cos(a) * 7f, 60f + Mathf.Sin(a) * 7f) - 0.42f) * 1.6f;
            }
            var up = Vector3.up * 0.05f;
            for (int s = 0; s < segs; s++)
            {
                int s1 = (s + 1) % segs;
                float a0 = s * Mathf.PI * 2f / segs, a1 = s1 * Mathf.PI * 2f / segs;
                var d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)); var d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));
                if (wide[s] > 0f || wide[s1] > 0f)
                    b.Face(Foam, d0 * (coast[s] + 0.4f) + up, d1 * (coast[s1] + 0.4f) + up, d1 * (coast[s1] + 0.4f + wide[s1]) + up, d0 * (coast[s] + 0.4f + wide[s]) + up);
                if (thin[s] > 0f || thin[s1] > 0f)
                    b.Face(Foam, d0 * (coast[s] + 3.6f) + up, d1 * (coast[s1] + 3.6f) + up, d1 * (coast[s1] + 3.6f + thin[s1] * 0.45f) + up, d0 * (coast[s] + 3.6f + thin[s] * 0.45f) + up);
            }
            return b.Save(name);
        }

        /// <summary>Purpose: read an island's coast radii back from its saved terrain mesh (the outer ring lies 7 m past the coast), so the foam can be rebuilt without rebuilding the scene.</summary>
        public static float[] CoastFromTerrain(Mesh terrain)
        {
            const int segs = IslandSegs;
            var v = terrain.vertices;
            var coast = new float[segs];
            int start = v.Length - segs;
            for (int s = 0; s < segs; s++) coast[s] = new Vector2(v[start + s].x, v[start + s].z).magnitude - 7f;
            return coast;
        }

        // ---------------- props ----------------

        /// <summary>Purpose: a plank pier on braced piles, with a handrail, mooring bollards, a ladder, tyre fenders and a little cargo.</summary>
        public static Mesh Pier(float length)
        {
            var b = new Builder();
            Color rope = C(0.8f, 0.72f, 0.5f);
            for (float z = 0f; z < length; z += 0.6f) b.Box(new Vector3(0f, 1.25f, z + 0.3f), new Vector3(3f, 0.16f, 0.55f), (int)(z / 0.6f) % 3 == 0 ? WoodLight : Wood);
            foreach (float x in new[] { -1.45f, 1.45f }) b.Box(new Vector3(x, 1.1f, length * 0.5f), new Vector3(0.14f, 0.2f, length), Trunk);   // stringers
            for (float z = 0.5f; z < length; z += 3f)
            {
                foreach (float x in new[] { -1.4f, 1.4f }) b.Prism(new Vector3(x, -2.5f, z), 0.18f, 4.2f, 8, Trunk);
                b.Bar(new Vector3(-1.4f, 0.95f, z), new Vector3(1.4f, -0.3f, z), 0.1f, Trunk);                                              // cross braces
                b.Bar(new Vector3(1.4f, 0.95f, z), new Vector3(-1.4f, -0.3f, z), 0.1f, Trunk);
            }
            b.Box(new Vector3(-1.45f, 1.62f, length * 0.5f), new Vector3(0.1f, 0.1f, length), Wood);                                       // handrail on the piles
            foreach (float z in new[] { length - 0.6f, length * 0.5f, 2.6f }) { b.Prism(new Vector3(1.2f, 1.33f, z), 0.16f, 0.4f, 8, Ink, 0.8f); b.Prism(new Vector3(1.2f, 1.73f, z), 0.22f, 0.08f, 8, Ink); }
            float lz = length - 2.2f;                                                                                                         // ladder
            foreach (float dz in new[] { -0.22f, 0.22f }) b.Box(new Vector3(1.58f, 0.5f, lz + dz), new Vector3(0.06f, 2.3f, 0.06f), Trunk);
            for (float y = -0.4f; y < 1.3f; y += 0.34f) b.Box(new Vector3(1.58f, y, lz), new Vector3(0.05f, 0.05f, 0.44f), Trunk);
            var saved = b.Transform;
            foreach (float z in new[] { 4.2f, 8.6f })                                                                                         // tyre fenders
            {
                b.Transform = saved * Matrix4x4.TRS(new Vector3(1.62f, 0.72f, z), Quaternion.Euler(0f, 0f, 90f), Vector3.one);
                b.Prism(new Vector3(0f, -0.08f, 0f), 0.32f, 0.16f, 10, Ink);
                b.Transform = saved;
                b.Bar(new Vector3(1.5f, 1.3f, z), new Vector3(1.62f, 1.02f, z), 0.03f, rope);
            }
            b.Prism(new Vector3(0.85f, 1.33f, 2.0f), 0.3f, 0.1f, 10, rope);                                                                   // coiled rope
            b.Crate(new Vector3(-0.75f, 1.33f, length - 1.3f), 0.7f, WoodLight, 12f);
            b.Barrel(new Vector3(-0.85f, 1.33f, length - 2.4f), 0.3f, 0.8f, Wood);
            return b.Save("Pier");
        }

        /// <summary>Purpose: a rowing boat: painted hull, two thwarts, a pair of shipped oars and a coiled painter.</summary>
        public static Mesh Dinghy(int variant)
        {
            var b = new Builder();
            Color hull = variant == 0 ? DoorBlue : variant == 1 ? RoofRed : Paper;
            HullShape(b, 1.7f, 4.2f, 0.8f, hull, Color.Lerp(Wood, Ink, 0.2f), Paper);
            foreach (float z in new[] { -0.7f, 0.85f }) b.Box(new Vector3(0f, 0.56f, z), new Vector3(1.56f, 0.06f, 0.3f), WoodLight);
            foreach (float sx in new[] { -1f, 1f })
            {
                b.Bar(new Vector3(sx * 0.35f, 0.63f, -1.7f), new Vector3(sx * 0.5f, 0.63f, 1.3f), 0.05f, WoodLight);                      // oars
                b.Box(new Vector3(sx * 0.33f, 0.63f, -1.85f), new Vector3(0.16f, 0.03f, 0.55f), WoodLight);
            }
            b.Prism(new Vector3(0f, 0.47f, 1.75f), 0.2f, 0.08f, 8, C(0.8f, 0.72f, 0.5f));
            return b.Save("Dinghy_" + variant);
        }

        /// <summary>Purpose: a boat hull with a pointed bow        /// <summary>Purpose: a boat hull lofted along its length: a tucked stern, straight mid-body and a rounded bow; a lower hull, a coloured strake, a flat deck and a bulwark that rises towards the bow.</summary>
        /// <remarks>Usage: the deck is flat at y = 0.65 × height − 0.05 (superstructures sit on it); the hull is full width from the stern to about 60% of its length. The sides are smooth along the length, with a hard chine between hull and strake.</remarks>
        public static void HullShape(Builder b, float width, float length, float height, Color hull, Color deck, Color stripe)
        {
            const int stations = 18;
            float hw = width * 0.5f, hl = length * 0.5f, bow = hl + length * 0.18f;
            float bottom = -height * 0.35f, top = height * 0.65f, mid = Mathf.Lerp(bottom, top, 0.62f);
            Color cap = Trim;
            // Per station: bottom, chine and sheer points on the starboard side (x > 0), then the bulwark top.
            var pB = new Vector3[stations + 1]; var pM = new Vector3[stations + 1]; var pT = new Vector3[stations + 1]; var pR = new Vector3[stations + 1];
            for (int i = 0; i <= stations; i++)
            {
                float t = (float)i / stations;
                float u = Mathf.InverseLerp(0.6f, 1f, t);
                float shape = t < 0.12f ? Mathf.SmoothStep(0.86f, 1f, t / 0.12f) : Mathf.Pow(Mathf.Max(0f, Mathf.Cos(u * Mathf.PI * 0.5f)), 0.7f); // Max: the cosine is a tiny negative at the stem, and Pow of that is NaN
                float w = hw * shape;
                float zTop = Mathf.Lerp(-hl, bow, t), zBot = Mathf.Lerp(-hl * 0.97f, bow * 0.78f, t); // the stem rakes forward
                pB[i] = new Vector3(w * 0.68f, bottom, zBot);
                pM[i] = new Vector3(w * 0.95f, mid, Mathf.Lerp(zBot, zTop, 0.62f));
                pT[i] = new Vector3(w, top, zTop);
                pR[i] = new Vector3(w, top + height * (0.09f + 0.12f * t * t), zTop + height * 0.04f * t * t);
            }
            Vector3 Mirror(Vector3 p) => new Vector3(-p.x, p.y, p.z);
            // A strip between two lofted lines, smooth along the hull; `outward` is +1 for the outside of the hull, −1 for the inside of the bulwark.
            void Strip(Vector3[] lower, Vector3[] upper, Color col, float inset, float outward)
            {
                foreach (float side in new[] { 1f, -1f })
                {
                    var lo = new int[stations + 1]; var up = new int[stations + 1];
                    for (int i = 0; i <= stations; i++)
                    {
                        int i0 = Mathf.Max(0, i - 1), i1 = Mathf.Min(stations, i + 1);
                        var along = lower[i1] - lower[i0] + upper[i1] - upper[i0];
                        var rise = upper[i] - lower[i];
                        var n = Vector3.Cross(rise, along).normalized;          // points to +x on the starboard side
                        if (n.sqrMagnitude < 0.5f) n = Vector3.right;
                        n *= outward;
                        Vector3 l = lower[i] - new Vector3(Mathf.Min(inset, lower[i].x), 0f, 0f), q = upper[i] - new Vector3(Mathf.Min(inset, upper[i].x), 0f, 0f);
                        if (side < 0f) { l = Mirror(l); q = Mirror(q); n = Mirror(n); }
                        lo[i] = b.Vertex(l, n, col); up[i] = b.Vertex(q, n, col);
                    }
                    bool flip = (side * outward > 0f) != b.Inverted; // keeps Cross(p1 - p0, p2 - p0) pointing out of the surface
                    for (int i = 0; i < stations; i++)
                    {
                        if (flip) { b.Triangle(lo[i], up[i + 1], lo[i + 1]); b.Triangle(lo[i], up[i], up[i + 1]); }
                        else { b.Triangle(lo[i], lo[i + 1], up[i + 1]); b.Triangle(lo[i], up[i + 1], up[i]); }
                    }
                }
            }
            Strip(pB, pM, hull, 0f, 1f);
            Strip(pM, pT, stripe, 0f, 1f);
            Strip(pT, pR, stripe, 0f, 1f);       // bulwark, outside
            Strip(pT, pR, hull, 0.09f, -1f);     // bulwark, inside
            // Bulwark cap rail, deck, bottom and transom are flat faces.
            for (int i = 0; i < stations; i++)
                foreach (float side in new[] { 1f, -1f })
                {
                    Vector3 a0 = pR[i], a1 = pR[i + 1];
                    Vector3 c0 = a0 - new Vector3(Mathf.Min(0.09f, a0.x), 0f, 0f), c1 = a1 - new Vector3(Mathf.Min(0.09f, a1.x), 0f, 0f);
                    if (side > 0f) b.Face(cap, c0, c1, a1, a0); else b.Face(cap, Mirror(a0), Mirror(a1), Mirror(c1), Mirror(c0));
                }
            var deckPts = new List<Vector3>(); var botPts = new List<Vector3>();
            for (int i = 0; i <= stations; i++) { deckPts.Add(new Vector3(pT[i].x, top - 0.05f, pT[i].z)); botPts.Add(pB[i]); }
            for (int i = stations - 1; i >= 0; i--) { deckPts.Add(new Vector3(-pT[i].x, top - 0.05f, pT[i].z)); botPts.Add(Mirror(pB[i])); }
            // Fans from the centre line (the outlines are convex enough, but a fan is safe either way).
            for (int i = 0; i < deckPts.Count; i++)
            {
                Vector3 d0 = deckPts[i], d1 = deckPts[(i + 1) % deckPts.Count], q0 = botPts[i], q1 = botPts[(i + 1) % botPts.Count];
                b.Face(deck, new Vector3(0f, top - 0.05f, 0f), d1, d0);
                b.Face(hull, new Vector3(0f, bottom, 0f), q0, q1);
            }
            b.Face(hull, pB[0], Mirror(pB[0]), Mirror(pM[0]), pM[0]);                     // transom
            b.Face(stripe, pM[0], Mirror(pM[0]), Mirror(pT[0]), pT[0]);
            b.Face(stripe, pT[0], Mirror(pT[0]), Mirror(pR[0]), pR[0]);
            var inStern = new Vector3(0f, 0f, 0.09f);
            b.Face(hull, Mirror(pT[0]) + inStern, pT[0] + inStern, pR[0] + inStern, Mirror(pR[0]) + inStern); // inside of the stern bulwark
            b.Face(cap, pR[0], Mirror(pR[0]), Mirror(pR[0]) + inStern, pR[0] + inStern);
        }

        /// <summary>Purpose: build and save a hull mesh asset (the Lantern, the patrol cutters).</summary>
        public static Mesh HullMesh(string meshName, float width, float length, float height, Color hull, Color deck, Color stripe)
        {
            var b = new Builder();
            HullShape(b, width, length, height, new Color(hull.r, hull.g, hull.b, 0f), new Color(deck.r, deck.g, deck.b, 0f), new Color(stripe.r, stripe.g, stripe.b, 0f));
            return b.Save(meshName);
        }

        /// <summary>Purpose: rebuild every art mesh asset in place (houses, trees, props, boats, lighthouse, shore foam) after the kit changes.</summary>
        /// <remarks>Usage: Tools > Signal State > Art > Rebuild Art Meshes. Scenes and prefabs keep their references, so nothing needs re-placing; island terrain is not rebuilt (it depends on the house layout).</remarks>
        [MenuItem("Tools/Signal State/Art/Rebuild Art Meshes")]
        public static void RebuildAll()
        {
            for (int i = 0; i < HouseVariants; i++) { HouseBody(i); HouseWindows(i); }
            for (int i = 0; i < 3; i++) { Tree(i); RockMesh(i); Dinghy(i); }
            for (int i = 0; i < 4; i++) Reeds(i);
            for (int i = 0; i < 2; i++) { Bush(i); GrassTuft(i); }
            for (int i = 1; i <= 3; i++) HouseDetail(i);
            for (int i = 0; i < 4; i++) Islander(i);
            MeetingHall(); Windmill(); NetLoft(); Well(); MarketStall(); NetRack(); Quay();
            FoamPatch(); SprayChip();
            Wren();
            Fence(); Pier(14f); QuayClutter(); Boathouse(); Lighthouse(); LighthouseLamp(); Buoy(); BuoyLight(); LampPost(); LampHead();
            LanternTop(); LanternGlow(); BowLamp(); LanternSail(); PatrolTop(false); PatrolTop(true); PatrolGlow();
            for (int i = 1; i <= 3; i++) LanternRefit(i);
            Wreck(); SearchlightTower(); SearchlightHead(); SearchlightLens(); Mine();
            foreach (string who in CastNames) Cast(who);
            HullMesh("Hull_Lantern", 3f, 7f, 1.6f, new Color(0.16f, 0.3f, 0.45f), WoodLight, Amber);
            HullMesh("Hull_Patrol", 2.6f, 6.2f, 1.7f, Steel, Steel * 0.8f, SignalRed);
            foreach (string guid in AssetDatabase.FindAssets("Terrain_ t:Mesh", new[] { MeshDir }))
            {
                var terrain = AssetDatabase.LoadAssetAtPath<Mesh>(AssetDatabase.GUIDToAssetPath(guid));
                if (terrain == null || !terrain.name.StartsWith("Terrain_")) continue;
                string island = terrain.name.Substring("Terrain_".Length);
                FoamMesh("Foam_" + island, CoastFromTerrain(terrain), Mathf.Abs(island.GetHashCode()) % 97);
            }
            AssetDatabase.SaveAssets();
        }

        /// <summary>Purpose: a tree: 0 = round oak, 1 = tall poplar, 2 = pine. Crowns are smooth blobs or cones in two greens, so they shade in clean toon bands.</summary>
        public static Mesh Tree(int variant)
        {
            var b = new Builder();
            float h = 2.2f + variant * 0.6f;
            b.Prism(Vector3.zero, 0.26f, h + 0.4f, 8, Trunk, 0.6f);
            b.Prism(Vector3.zero, 0.42f, 0.35f, 8, Trunk, 0.62f); // root flare
            if (variant == 2)
            {
                b.Prism(new Vector3(0f, h * 0.45f, 0f), 1.9f, 2.4f, 10, Pine, 0f);
                b.Prism(new Vector3(0f, h * 0.45f + 1.5f, 0f), 1.5f, 2.2f, 10, Pine, 0f);
                b.Prism(new Vector3(0f, h * 0.45f + 2.9f, 0f), 1.05f, 2.0f, 10, Foliage, 0f);
            }
            else if (variant == 1)
            {
                b.Blob(new Vector3(0f, h + 1.4f, 0f), new Vector3(1.25f, 2.0f, 1.25f), Leaf, 11);
                b.Blob(new Vector3(0.55f, h + 0.35f, 0.3f), new Vector3(0.95f, 0.9f, 0.95f), Foliage, 12);
                b.Blob(new Vector3(-0.5f, h + 0.7f, -0.4f), new Vector3(0.9f, 0.95f, 0.9f), Foliage, 13);
            }
            else
            {
                b.Blob(new Vector3(0f, h + 0.9f, 0f), new Vector3(1.75f, 1.45f, 1.75f), Foliage, 1);
                b.Blob(new Vector3(0.95f, h + 0.35f, 0.4f), new Vector3(1.1f, 0.95f, 1.1f), Foliage, 2);
                b.Blob(new Vector3(-0.85f, h + 0.45f, -0.5f), new Vector3(1.15f, 1.0f, 1.15f), Foliage, 3);
                b.Blob(new Vector3(0.15f, h + 1.85f, -0.2f), new Vector3(1.05f, 0.85f, 1.05f), Leaf, 4);
            }
            return b.Save("Tree_" + variant);
        }

        /// <summary>Purpose: a shoreline rock group: one big rounded boulder with smaller ones leaning on it, in two greys.</summary>
        public static Mesh RockMesh(int variant)
        {
            var b = new Builder();
            var rnd = new System.Random(variant * 7919 + 3);
            float R() => (float)rnd.NextDouble();
            Color dark = C(0.46f, 0.45f, 0.45f);
            for (int i = 0; i < 4; i++)
            {
                float s = i == 0 ? 1.5f + R() * 0.5f : 0.6f + R() * 0.75f;
                float a = R() * Mathf.PI * 2f, d = i == 0 ? 0f : 1.2f + R() * 0.9f;
                var c = new Vector3(Mathf.Cos(a) * d, s * 0.25f - 0.3f, Mathf.Sin(a) * d);
                b.Blob(c, new Vector3(s * (0.9f + R() * 0.4f), s * (0.62f + R() * 0.25f), s * (0.85f + R() * 0.4f)), i % 2 == 0 ? Rock : dark, variant * 10 + i, 9, 6, 0.62f);
            }
            return b.Save("Rock_" + variant);
        }

        /// <summary>Purpose: quay clutter: crates, barrels, a lobster pot and a net-drying rack with floats, in one mesh.</summary>
        public static Mesh QuayClutter()
        {
            var b = new Builder();
            b.Crate(new Vector3(0f, 0f, 0f), 0.9f, WoodLight, 6f);
            b.Crate(new Vector3(1f, 0f, 0.1f), 0.9f, Wood, -8f);
            b.Crate(new Vector3(0.5f, 0.9f, 0.05f), 0.8f, WoodLight, 20f);
            b.Barrel(new Vector3(-1.2f, 0f, 0.6f), 0.4f, 1f, Wood);
            b.Barrel(new Vector3(-1.1f, 0f, -0.4f), 0.4f, 1f, Trunk);
            b.Box(new Vector3(1.9f, 0.25f, 0.9f), new Vector3(0.9f, 0.5f, 0.6f), Net);                                                   // lobster pot
            foreach (float x in new[] { 1.45f, 1.9f, 2.35f }) b.Box(new Vector3(x, 0.26f, 0.9f), new Vector3(0.06f, 0.56f, 0.66f), Trunk);
            foreach (float x in new[] { 2.4f, 5.4f }) b.Prism(new Vector3(x, 0f, -1.5f), 0.1f, 2.3f, 6, Trunk);
            b.Box(new Vector3(3.9f, 2.15f, -1.5f), new Vector3(3.3f, 0.08f, 0.08f), Trunk);
            b.Face(Net, new Vector3(2.5f, 2.1f, -1.48f), new Vector3(5.3f, 2.1f, -1.48f), new Vector3(5.1f, 0.6f, -1.48f), new Vector3(2.7f, 0.6f, -1.48f));
            b.Face(Net, new Vector3(5.3f, 2.1f, -1.52f), new Vector3(2.5f, 2.1f, -1.52f), new Vector3(2.7f, 0.6f, -1.52f), new Vector3(5.1f, 0.6f, -1.52f));
            for (int i = 0; i < 6; i++) b.Box(new Vector3(2.75f + i * 0.46f, 2.02f, -1.5f), new Vector3(0.16f, 0.16f, 0.16f), i % 2 == 0 ? Paper : Stone);  // net floats
            return b.Save("QuayClutter");
        }

        /// <summary>Purpose: a bush: three rounded clumps in two greens; variant 1 carries small white blossom.</summary>
        public static Mesh Bush(int variant)
        {
            var b = new Builder();
            b.Blob(new Vector3(0f, 0.5f, 0f), new Vector3(0.85f, 0.62f, 0.8f), Foliage, 21 + variant, 10, 6);
            b.Blob(new Vector3(0.55f, 0.36f, 0.25f), new Vector3(0.55f, 0.45f, 0.55f), variant == 0 ? Leaf : Foliage, 23 + variant, 9, 5);
            b.Blob(new Vector3(-0.5f, 0.32f, -0.2f), new Vector3(0.5f, 0.4f, 0.5f), Leaf, 25 + variant, 9, 5);
            if (variant == 1)
                for (int i = 0; i < 9; i++)
                {
                    float a = i * 2.4f, r = 0.2f + 0.055f * i;
                    b.Box(new Vector3(Mathf.Cos(a) * r, 0.5f + 0.62f * Mathf.Sqrt(1f - r * r / 0.72f) + 0.05f, Mathf.Sin(a) * r), Vector3.one * 0.11f, Paper);
                }
            return b.Save("Bush_" + variant);
        }

        /// <summary>Purpose: a tussock of meadow grass: a low rounded mound with a few short blades (variant 1 has seed heads). Soft and low, so it reads as ground cover, not as spikes.</summary>
        public static Mesh GrassTuft(int variant)
        {
            var b = new Builder();
            var rnd = new System.Random(variant * 31 + 5);
            Color light = C(0.58f, 0.65f, 0.32f);
            b.Blob(new Vector3(0f, 0.06f, 0f), new Vector3(0.46f, 0.2f, 0.42f), variant == 0 ? GrassDark : Grass, 61 + variant, 9, 4, 0.22f);
            b.Blob(new Vector3(0.3f, 0.04f, 0.18f), new Vector3(0.28f, 0.14f, 0.26f), light, 63 + variant, 8, 4, 0.22f);
            var saved = b.Transform;
            for (int i = 0; i < 5; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = (float)rnd.NextDouble() * 0.24f, h = 0.26f + (float)rnd.NextDouble() * 0.22f;
                b.Transform = saved * Matrix4x4.TRS(new Vector3(Mathf.Cos(a) * r, 0.08f, Mathf.Sin(a) * r), Quaternion.Euler((float)rnd.NextDouble() * 50f - 25f, (float)rnd.NextDouble() * 360f, (float)rnd.NextDouble() * 50f - 25f), Vector3.one);
                int pick = rnd.Next(3);
                b.Prism(Vector3.zero, 0.075f, h, 6, pick == 0 ? Grass : pick == 1 ? GrassDark : light, 0.08f, null, true);
                if (variant == 1 && i % 2 == 0) b.Prism(new Vector3(0f, h * 0.9f, 0f), 0.04f, 0.14f, 4, C(0.76f, 0.68f, 0.42f), 0.5f);
            }
            b.Transform = saved;
            return b.Save("GrassTuft_" + variant);
        }

        // ---------------- boat foam (Art Bible §11: flat shapes) ----------------

        /// <summary>Purpose: one patch of wake foam: a flat, slightly ragged disc lying on the water (a particle mesh; the particle system shrinks it away).</summary>
        public static Mesh FoamPatch()
        {
            var b = new Builder();
            const int sides = 9;
            var rim = new Vector3[sides];
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides, r = 0.5f * (0.78f + 0.22f * Mathf.Sin(i * 2.4f + 1f));
                rim[i] = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            }
            for (int i = 0; i < sides; i++) b.Face(Foam, Vector3.zero, rim[(i + 1) % sides], rim[i]);
            return b.Save("FX_FoamPatch");
        }

        /// <summary>Purpose: one fleck of bow spray: a small flat-shaded chip (a particle mesh).</summary>
        public static Mesh SprayChip()
        {
            var b = new Builder();
            b.Blob(Vector3.zero, Vector3.one * 0.5f, Foam, 3, 6, 4, 0.25f);
            return b.Save("FX_SprayChip");
        }

        // ---------------- town landmarks ----------------

        private static readonly Color Limewash = C(0.89f, 0.87f, 0.81f), Tar = C(0.26f, 0.25f, 0.25f), Canvas = C(0.8f, 0.78f, 0.7f), Faded = C(0.6f, 0.65f, 0.68f);

        /// <summary>Purpose: the meeting hall: a limewashed hall with tall windows, a slate roof and a square bell tower with a weather vane. Front (the tower and door) on +z.</summary>
        public static Mesh MeetingHall()
        {
            var b = new Builder();
            b.Box(new Vector3(0f, 0.2f, 0f), new Vector3(5.6f, 0.4f, 9.4f), Stone);
            b.Box(new Vector3(0f, 2.3f, 0f), new Vector3(5.2f, 3.8f, 9f), Limewash);
            b.Gable(new Vector3(0f, 4.2f, 0f), 5.9f, 9.6f, 2.6f, 0.2f, RoofSlate, Limewash, true, 31);
            foreach (float sx in new[] { -1f, 1f })
                foreach (float z in new[] { -2.8f, 0f, 2.8f })
                {
                    b.Box(new Vector3(sx * 2.62f, 2.5f, z), new Vector3(0.08f, 2.1f, 1f), Trim);
                    b.Box(new Vector3(sx * 2.65f, 2.5f, z), new Vector3(0.06f, 1.9f, 0.8f), Ink);
                    b.Box(new Vector3(sx * 2.68f, 2.5f, z), new Vector3(0.03f, 1.9f, 0.06f), Trim);
                    b.Box(new Vector3(sx * 2.68f, 1.4f, z), new Vector3(0.16f, 0.1f, 1.15f), Stone);
                }
            // Bell tower.
            b.Box(new Vector3(0f, 0.2f, 5.4f), new Vector3(3.1f, 0.4f, 3.1f), Stone);
            b.Box(new Vector3(0f, 4.6f, 5.4f), new Vector3(2.8f, 8.8f, 2.8f), Limewash);
            b.Box(new Vector3(0f, 6.1f, 5.4f), new Vector3(2.95f, 0.14f, 2.95f), Stone);
            b.Box(new Vector3(0f, 9.1f, 5.4f), new Vector3(3.15f, 0.22f, 3.15f), Trim);
            var saved = b.Transform;
            b.Transform = saved * Matrix4x4.TRS(new Vector3(0f, 9.2f, 5.4f), Quaternion.Euler(0f, 45f, 0f), Vector3.one);
            b.Prism(Vector3.zero, 2.25f, 3.4f, 4, RoofSlate, 0f);
            b.Transform = saved;
            b.Box(new Vector3(0f, 7.6f, 6.81f), new Vector3(1.1f, 1.6f, 0.06f), Ink);                      // belfry openings
            b.Box(new Vector3(0f, 7.6f, 3.99f), new Vector3(1.1f, 1.6f, 0.06f), Ink);
            foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * 1.41f, 7.6f, 5.4f), new Vector3(0.06f, 1.6f, 1.1f), Ink);
            b.Box(new Vector3(0f, 7.25f, 6.84f), new Vector3(0.5f, 0.55f, 0.1f), Amber);                   // the bell
            b.Box(new Vector3(0f, 1.6f, 6.82f), new Vector3(1.7f, 2.8f, 0.08f), Trim);                     // door
            b.Box(new Vector3(0f, 1.5f, 6.86f), new Vector3(1.4f, 2.5f, 0.06f), C(0.34f, 0.4f, 0.46f));
            b.Box(new Vector3(0f, 1.5f, 6.9f), new Vector3(0.05f, 2.5f, 0.03f), Trim);
            b.Box(new Vector3(0f, 0.15f, 7.35f), new Vector3(2.6f, 0.3f, 1f), Stone);
            b.Box(new Vector3(0f, 4.4f, 6.82f), new Vector3(0.9f, 0.9f, 0.06f), Trim);
            b.Box(new Vector3(0f, 4.4f, 6.85f), new Vector3(0.7f, 0.7f, 0.06f), Ink);
            b.Prism(new Vector3(0f, 12.5f, 5.4f), 0.06f, 1.3f, 6, Ink);                                    // weather vane
            b.Prism(new Vector3(0f, 13.8f, 5.4f), 0.1f, 0.2f, 6, Amber);                                   // a ball, and a fish that turns with the wind
            b.Box(new Vector3(0.38f, 13.35f, 5.4f), new Vector3(0.7f, 0.26f, 0.05f), Amber);
            b.Box(new Vector3(0.82f, 13.35f, 5.4f), new Vector3(0.16f, 0.44f, 0.05f), Amber);
            return b.Save("MeetingHall");
        }

        /// <summary>Purpose: a tower windmill: a tapering limewashed tower on a stone base, a slate cap and four lattice sails with canvas. The sails face +z.</summary>
        public static Mesh Windmill()
        {
            var b = new Builder();
            b.Prism(Vector3.zero, 2.95f, 0.5f, 12, Stone);
            b.Prism(new Vector3(0f, 0.5f, 0f), 2.6f, 7.5f, 12, Limewash, 0.62f);
            b.Prism(new Vector3(0f, 8f, 0f), 1.85f, 0.25f, 12, Trim);
            b.Prism(new Vector3(0f, 8.25f, 0f), 1.8f, 1.9f, 12, RoofSlate, 0.12f);
            b.Box(new Vector3(0f, 1.55f, 2.42f), new Vector3(1.15f, 2.1f, 0.3f), Trim);
            b.Box(new Vector3(0f, 1.5f, 2.52f), new Vector3(0.88f, 1.86f, 0.14f), Wood);
            b.Box(new Vector3(0f, 0.4f, 2.9f), new Vector3(1.6f, 0.2f, 0.7f), Stone);
            b.Box(new Vector3(0f, 4.9f, 2.02f), new Vector3(0.75f, 0.95f, 0.22f), Ink);
            b.Box(new Vector3(0f, 4.38f, 2.1f), new Vector3(0.95f, 0.1f, 0.24f), Stone);
            foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * 2.26f, 3.3f, 0f), new Vector3(0.22f, 0.95f, 0.75f), Ink);
            // Wind shaft and sails.
            var hub = new Vector3(0f, 8.7f, 2.25f);
            b.Bar(new Vector3(0f, 8.7f, 1.2f), new Vector3(0f, 8.7f, 2.45f), 0.34f, Trim);
            var saved = b.Transform;
            for (int k = 0; k < 4; k++)
            {
                b.Transform = saved * Matrix4x4.TRS(hub, Quaternion.Euler(0f, 0f, 24f + k * 90f), Vector3.one);
                b.Box(new Vector3(3.1f, 0f, 0f), new Vector3(6.2f, 0.16f, 0.16f), Trim);                    // the stock
                b.Box(new Vector3(3.75f, 0.6f, 0.02f), new Vector3(4.5f, 1.05f, 0.05f), Canvas);            // canvas on the lattice
                b.Box(new Vector3(3.75f, 1.14f, 0.04f), new Vector3(4.6f, 0.08f, 0.08f), Trim);
                for (float x = 1.5f; x <= 6.01f; x += 1.125f) b.Box(new Vector3(x, 0.6f, 0.06f), new Vector3(0.08f, 1.1f, 0.05f), Trim);
            }
            b.Transform = saved;
            return b.Save("Windmill");
        }

        /// <summary>Purpose: the net loft: a long tarred shed with a red roof, a loft hatch and hoist, nets hung to dry along one wall, and a little gear at the door. Front on +z.</summary>
        public static Mesh NetLoft()
        {
            var b = new Builder();
            b.Box(new Vector3(0f, 0.15f, 0f), new Vector3(4.6f, 0.3f, 11.4f), Stone);
            b.Box(new Vector3(0f, 1.7f, 0f), new Vector3(4.2f, 2.8f, 11f), Tar);
            for (float z = -5f; z <= 5.01f; z += 1f)
                foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * 2.12f, 1.7f, z), new Vector3(0.05f, 2.8f, 0.1f), Ink);
            b.Gable(new Vector3(0f, 3.1f, 0f), 4.9f, 11.6f, 1.7f, 0.18f, RoofRed, Tar, true, 37);
            b.Box(new Vector3(0f, 1.45f, 5.52f), new Vector3(2.3f, 2.5f, 0.08f), Trim);
            b.Box(new Vector3(0f, 1.4f, 5.56f), new Vector3(2f, 2.3f, 0.06f), Wood);
            b.Box(new Vector3(0f, 1.4f, 5.6f), new Vector3(0.05f, 2.3f, 0.03f), Trim);
            b.Box(new Vector3(0f, 3.75f, 5.52f), new Vector3(0.95f, 0.95f, 0.08f), Wood);                   // loft hatch and hoist beam
            b.Bar(new Vector3(0f, 4.45f, 5.4f), new Vector3(0f, 4.45f, 6.7f), 0.15f, Trim);
            b.Box(new Vector3(0f, 3.9f, 6.6f), new Vector3(0.03f, 1.1f, 0.03f), Ink);
            foreach (float z in new[] { -3.6f, 0f, 3.6f })                                                  // nets drying on the wall
            {
                b.Box(new Vector3(2.19f, 1.75f, z), new Vector3(0.07f, 2.1f, 2.7f), Net);
                b.Box(new Vector3(2.21f, 2.85f, z), new Vector3(0.1f, 0.1f, 2.9f), Wood);
                foreach (float dz in new[] { -1f, 0f, 1f }) b.Box(new Vector3(2.25f, 0.8f, z + dz), Vector3.one * 0.17f, dz == 0f ? Paper : Amber);
            }
            b.Barrel(new Vector3(-1.7f, 0.3f, 6.3f), 0.42f, 1f, Wood);
            b.Crate(new Vector3(1.7f, 0.3f, 6.4f), 0.8f, WoodLight, 14f);
            b.Crate(new Vector3(1.6f, 1.1f, 6.35f), 0.55f, Wood, -10f);
            return b.Save("NetLoft");
        }

        /// <summary>Purpose: the well on a town green: a stone ring, a windlass under a small tiled roof, a bucket, and a few flagstones.</summary>
        public static Mesh Well()
        {
            var b = new Builder();
            foreach (var f in new[] { new Vector3(1.5f, 0f, 0.3f), new Vector3(-1.4f, 0f, -0.7f), new Vector3(0.2f, 0f, 1.6f), new Vector3(-0.5f, 0f, -1.7f), new Vector3(1.1f, 0f, -1.3f), new Vector3(-1.3f, 0f, 1.1f) })
                b.Box(f + Vector3.up * 0.03f, new Vector3(0.9f, 0.06f, 0.75f), Stone);
            b.Prism(Vector3.zero, 1f, 0.85f, 12, Stone);
            b.Prism(new Vector3(0f, 0.83f, 0f), 0.72f, 0.04f, 12, C(0.14f, 0.2f, 0.27f));
            foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * 0.88f, 1.45f, 0f), new Vector3(0.15f, 2.1f, 0.15f), Trim);
            b.Gable(new Vector3(0f, 2.45f, 0f), 2.4f, 1.6f, 0.65f, 0.1f, RoofRed, Trim, false, 5);
            b.Bar(new Vector3(-0.88f, 1.8f, 0f), new Vector3(0.88f, 1.8f, 0f), 0.13f, Wood);
            b.Bar(new Vector3(0.96f, 1.8f, 0f), new Vector3(1.2f, 1.55f, 0f), 0.06f, Ink);                  // crank
            b.Box(new Vector3(0.15f, 1.38f, 0f), new Vector3(0.035f, 0.8f, 0.035f), Ink);
            b.Barrel(new Vector3(0.15f, 0.86f, 0f), 0.17f, 0.28f, Wood);
            return b.Save("Well");
        }

        /// <summary>Purpose: a market stall: four posts, a counter with fish boxes and a crate, and a faded striped awning. The counter faces +z.</summary>
        public static Mesh MarketStall()
        {
            var b = new Builder();
            foreach (float sx in new[] { -1f, 1f })
                foreach (float sz in new[] { -1f, 1f }) b.Box(new Vector3(sx * 1.3f, 1.1f + (sz < 0f ? 0.2f : 0f), sz * 0.8f), new Vector3(0.1f, 2.2f + (sz < 0f ? 0.4f : 0f), 0.1f), Trim);
            b.Box(new Vector3(0f, 0.85f, 0.55f), new Vector3(2.8f, 0.1f, 0.9f), WoodLight);
            b.Box(new Vector3(0f, 0.45f, 0.98f), new Vector3(2.8f, 0.8f, 0.05f), Wood);
            var saved = b.Transform;
            for (int i = 0; i < 7; i++)
            {
                b.Transform = saved * Matrix4x4.TRS(new Vector3(-1.38f + i * 0.46f, 2.38f, 0.15f), Quaternion.Euler(16f, 0f, 0f), Vector3.one);
                b.Box(Vector3.zero, new Vector3(0.46f, 0.05f, 2.5f), i % 2 == 0 ? Paper : Faded);
            }
            b.Transform = saved;
            b.Box(new Vector3(0.35f, 0.96f, 0.55f), new Vector3(0.75f, 0.12f, 0.55f), Faded);                // fish on ice
            b.Box(new Vector3(-0.2f, 0.96f, 0.55f), new Vector3(0.3f, 0.12f, 0.55f), Steel);
            b.Crate(new Vector3(-0.95f, 0.9f, 0.5f), 0.42f, Wood, 8f);
            b.Barrel(new Vector3(1.75f, 0f, 0.2f), 0.34f, 0.8f, Wood);
            b.Crate(new Vector3(-1.8f, 0f, 0.3f), 0.6f, WoodLight, -12f);
            return b.Save("MarketStall");
        }

        /// <summary>Purpose: a net-drying rack: two A-frames and a pole with a net hung over it, cork floats along the hem. 4.8 m long, along x.</summary>
        public static Mesh NetRack()
        {
            var b = new Builder();
            foreach (float sx in new[] { -1f, 1f })
            {
                b.Bar(new Vector3(sx * 2.1f, 0f, -0.65f), new Vector3(sx * 2.1f, 1.95f, 0f), 0.11f, Trunk);
                b.Bar(new Vector3(sx * 2.1f, 0f, 0.65f), new Vector3(sx * 2.1f, 1.95f, 0f), 0.11f, Trunk);
            }
            b.Bar(new Vector3(-2.4f, 1.95f, 0f), new Vector3(2.4f, 1.95f, 0f), 0.11f, Wood);
            var saved = b.Transform;
            foreach (float tilt in new[] { -30f, 30f })
            {
                b.Transform = saved * Matrix4x4.TRS(new Vector3(0f, 1.95f, 0f), Quaternion.Euler(tilt, 0f, 0f), Vector3.one);
                b.Box(new Vector3(0f, -0.8f, 0f), new Vector3(3.9f, 1.6f, 0.05f), C(0.5f, 0.56f, 0.52f));
                foreach (float y in new[] { -0.45f, -1.1f }) b.Box(new Vector3(0f, y, 0.01f), new Vector3(3.9f, 0.07f, 0.05f), Net);
                for (float x = -1.6f; x <= 1.61f; x += 0.8f) b.Box(new Vector3(x, -1.62f, 0f), Vector3.one * 0.14f, x == 0f ? Paper : Amber);
            }
            b.Transform = saved;
            return b.Save("NetRack");
        }

        /// <summary>Purpose: the harbour front at the root of a pier: a stone quay with a kerb, bollards and paving joints, and a little cargo. Origin at the pier's root; +z points out to sea.</summary>
        public static Mesh Quay()
        {
            var b = new Builder();
            Color paving = C(0.7f, 0.68f, 0.63f), joint = C(0.52f, 0.5f, 0.47f);
            b.Box(new Vector3(0f, 0.3f, -1.6f), new Vector3(13f, 1.5f, 7.2f), Stone, paving);
            for (float x = -5.6f; x <= 5.61f; x += 1.6f) b.Box(new Vector3(x, 1.055f, -1.6f), new Vector3(0.05f, 0.02f, 7.2f), joint);
            foreach (float z in new[] { -3.4f, -1.2f }) b.Box(new Vector3(0f, 1.055f, z), new Vector3(13f, 0.02f, 0.05f), joint);
            foreach (float sx in new[] { -1f, 1f })
            {
                b.Box(new Vector3(sx * 4.05f, 1.13f, 1.85f), new Vector3(4.9f, 0.16f, 0.3f), joint);         // kerb, open where the pier starts
                b.Prism(new Vector3(sx * 4.6f, 1.05f, 1.2f), 0.2f, 0.5f, 8, Ink, 0.8f);
                b.Prism(new Vector3(sx * 2.4f, 1.05f, 1.2f), 0.2f, 0.5f, 8, Ink, 0.8f);
            }
            b.Crate(new Vector3(-5.3f, 1.05f, -3.9f), 0.75f, WoodLight, 12f);
            b.Crate(new Vector3(-4.4f, 1.05f, -4.3f), 0.6f, Wood, -8f);
            b.Barrel(new Vector3(5.4f, 1.05f, -4.1f), 0.4f, 0.95f, Wood);
            b.Barrel(new Vector3(4.6f, 1.05f, -4.5f), 0.36f, 0.85f, Trunk);
            return b.Save("Quay");
        }

        /// <summary>Purpose: a 4 m length of weathered post-and-rail field fence along x, a little crooked.</summary>
        public static Mesh Fence()
        {
            var b = new Builder();
            var saved = b.Transform;
            for (int i = 0; i < 3; i++)
            {
                b.Transform = saved * Matrix4x4.TRS(new Vector3(-2f + i * 2f, 0f, 0f), Quaternion.Euler(i * 3f - 3f, 0f, 4f - i * 3f), Vector3.one);
                b.Box(new Vector3(0f, 0.5f, 0f), new Vector3(0.14f, 1.1f, 0.14f), Wood);
            }
            b.Transform = saved;
            b.Bar(new Vector3(-2.15f, 0.82f, 0.08f), new Vector3(2.15f, 0.78f, 0.08f), 0.08f, WoodLight);
            b.Bar(new Vector3(-2.15f, 0.42f, 0.08f), new Vector3(2.15f, 0.46f, 0.08f), 0.08f, WoodLight);
            return b.Save("Fence");
        }

        /// <summary>Purpose: the Old Boathouse        /// <summary>Purpose: the Old Boathouse, Wren's hideout and the first thing the player sees: a weathered board shed with a slate gable roof, double doors onto a slipway, a chimney, a tall radio aerial and a pole for the wind vane.</summary>
        /// <remarks>Usage: built around its centre, 10 × 4 × 8 m like the grey-box block it replaces (floor at y = −2, doors on +z).</remarks>
        public static Mesh Boathouse()
        {
            var b = new Builder();
            Color board = C(0.66f, 0.55f, 0.43f), boardDark = C(0.5f, 0.4f, 0.31f), door = C(0.24f, 0.42f, 0.6f);
            b.Box(new Vector3(0f, -1.75f, 0f), new Vector3(10.3f, 0.5f, 8.3f), Stone);
            b.Box(new Vector3(0f, 0.15f, 0f), new Vector3(10f, 3.7f, 8f), board);
            for (float x = -4.5f; x <= 4.51f; x += 1f)                                         // battens over the board joints
                foreach (float z in new[] { 4.02f, -4.02f }) b.Box(new Vector3(x, 0.15f, z), new Vector3(0.09f, 3.7f, 0.05f), boardDark);
            for (float z = -3.5f; z <= 3.51f; z += 1f)
                foreach (float x in new[] { 5.02f, -5.02f }) b.Box(new Vector3(x, 0.15f, z), new Vector3(0.05f, 3.7f, 0.09f), boardDark);
            foreach (float sx in new[] { -1f, 1f })
                foreach (float sz in new[] { -1f, 1f }) b.Box(new Vector3(sx * 5f, 0.15f, sz * 4f), new Vector3(0.24f, 3.7f, 0.24f), Trim);
            b.Gable(new Vector3(0f, 2f, 0f), 10.8f, 8.8f, 2.4f, 0.2f, RoofSlate, board, true);
            b.Box(new Vector3(0f, 4.6f, 0f), new Vector3(0.3f, 0.16f, 9f), Color.Lerp(RoofSlate, Ink, 0.4f));   // ridge cap
            // Double doors with frame, braces and a lamp over them.
            b.Box(new Vector3(0f, -0.3f, 4.03f), new Vector3(4.8f, 3.1f, 0.08f), Trim);
            b.Box(new Vector3(0f, -0.35f, 4.07f), new Vector3(4.4f, 2.9f, 0.08f), door);
            b.Box(new Vector3(0f, -0.35f, 4.12f), new Vector3(0.07f, 2.9f, 0.03f), Trim);
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float y in new[] { 0.6f, -1.3f }) b.Box(new Vector3(sx * 1.1f, y, 4.12f), new Vector3(2f, 0.12f, 0.03f), Trim);
                b.Box(new Vector3(sx * 0.25f, -0.35f, 4.14f), new Vector3(0.1f, 0.22f, 0.06f), Amber);   // handles
                b.Box(new Vector3(sx * 5.03f, 0.4f, 1.6f), new Vector3(0.06f, 1.05f, 1.45f), Trim);        // side windows
                b.Box(new Vector3(sx * 5.05f, 0.4f, 1.6f), new Vector3(0.06f, 0.85f, 1.25f), Ink);
                b.Box(new Vector3(sx * 5.09f, 0.4f, 1.6f), new Vector3(0.03f, 0.85f, 0.05f), Trim);
                b.Box(new Vector3(sx * 5.08f, -0.18f, 1.6f), new Vector3(0.16f, 0.09f, 1.6f), Stone);
            }
            b.Box(new Vector3(0f, 1.5f, 4.14f), new Vector3(0.34f, 0.44f, 0.3f), Amber);
            b.Box(new Vector3(0f, 1.78f, 4.14f), new Vector3(0.46f, 0.08f, 0.42f), Ink);
            b.Box(new Vector3(0f, 3.05f, 4.13f), new Vector3(1.0f, 1.0f, 0.06f), Trim);            // loft window in the gable
            b.Box(new Vector3(0f, 3.05f, 4.15f), new Vector3(0.8f, 0.8f, 0.06f), Ink);
            b.Box(new Vector3(0f, 3.05f, 4.19f), new Vector3(0.05f, 0.8f, 0.03f), Trim);
            b.Box(new Vector3(0f, 3.05f, 4.19f), new Vector3(0.8f, 0.05f, 0.03f), Trim);
            // Slipway down to the water.
            for (int i = 0; i < 10; i++) b.Box(new Vector3(0f, -1.55f - i * 0.13f, 4.45f + i * 0.75f), new Vector3(4.2f, 0.14f, 0.7f), i % 3 == 0 ? WoodLight : Wood);
            foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * 2.2f, -2.2f, 7.8f), new Vector3(0.2f, 1.6f, 7.4f), Trunk);
            // Chimney, the radio aerial (Art Bible §5: tall antennas) and the wind-vane pole on the ridge.
            var saved = b.Transform;
            b.Transform = saved * Matrix4x4.TRS(new Vector3(3.2f, 3.6f, -2f), Quaternion.Euler(0f, 0f, -4f), Vector3.one);
            b.Box(Vector3.zero, new Vector3(0.75f, 2.8f, 0.75f), Brick);
            b.Box(new Vector3(0f, 1.45f, 0f), new Vector3(0.92f, 0.16f, 0.92f), Stone);
            b.Transform = saved;
            b.Prism(new Vector3(-3.6f, 2.6f, -2.6f), 0.07f, 6.2f, 6, Ink, 0.5f);
            foreach (float y in new[] { 7.4f, 6.5f, 5.6f }) b.Box(new Vector3(-3.6f, y, -2.6f), new Vector3(1.5f - (7.4f - y) * 0.2f, 0.04f, 0.04f), Ink);
            b.Box(new Vector3(-3.6f, 4.3f, -1.4f), new Vector3(0.03f, 0.03f, 2.6f), Ink);          // stay wire
            b.Prism(new Vector3(0f, 4.4f, 3.5f), 0.06f, 1.6f, 6, Ink);
            // Quay clutter by the doors.
            b.Crate(new Vector3(3.7f, -1.5f, 4.7f), 0.9f, WoodLight, 8f);
            b.Crate(new Vector3(4.3f, -1.5f, 5.6f), 0.7f, Wood, -14f);
            b.Barrel(new Vector3(-3.6f, -1.5f, 4.8f), 0.45f, 1.1f, Wood);
            b.Barrel(new Vector3(-4.3f, -1.5f, 5.5f), 0.4f, 1f, Trunk);
            return b.Save("Boathouse");
        }

        /// <summary>Purpose: the Lighthouse Point tower: a tapering whitewashed tower with red bands, a door, small windows, the gallery with its railing, and a red cap (the lamp glass is <see cref="LighthouseLamp"/>).</summary>
        public static Mesh Lighthouse()
        {
            var b = new Builder();
            Color white = Paper, red = SignalRed, dark = Ink;
            b.Prism(Vector3.zero, 4.2f, 1.2f, 16, Stone, 0.92f);                          // plinth
            const int bands = 6; float h = 17f, r0 = 3.0f, r1 = 2.1f;
            for (int i = 0; i < bands; i++)
            {
                float y0 = 1.2f + i * h / bands, y1 = 1.2f + (i + 1) * h / bands;
                float ra = Mathf.Lerp(r0, r1, (float)i / bands), rb = Mathf.Lerp(r0, r1, (float)(i + 1) / bands);
                b.Prism(new Vector3(0f, y0, 0f), ra, y1 - y0, 16, i % 2 == 1 ? red : white, rb / ra);
            }
            float top = 1.2f + h;
            b.Box(new Vector3(0f, 2.25f, r0 - 0.06f), new Vector3(1.5f, 2.3f, 0.2f), Trim);     // door frame
            b.Box(new Vector3(0f, 2.2f, r0 - 0.02f), new Vector3(1.2f, 2.1f, 0.2f), DoorBlue);  // door (+z)
            b.Box(new Vector3(0.38f, 2.2f, r0 + 0.1f), new Vector3(0.1f, 0.1f, 0.06f), Amber);
            b.Box(new Vector3(0f, 1.3f, r0 + 0.5f), new Vector3(1.9f, 0.2f, 0.9f), Stone);       // door step
            b.Box(new Vector3(0f, 3.35f, r0 - 0.05f), new Vector3(1.5f, 0.2f, 0.35f), dark);
            for (int i = 0; i < 3; i++)
            {
                float y = 6f + i * 4.2f, rr = Mathf.Lerp(r0, r1, (y - 1.2f) / h);
                float a = i * 2.1f;
                var saved = b.Transform;
                b.Transform = saved * Matrix4x4.TRS(new Vector3(Mathf.Sin(a) * rr, y, Mathf.Cos(a) * rr), Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f), Vector3.one);
                b.Box(Vector3.zero, new Vector3(0.84f, 1.14f, 0.14f), Trim);
                b.Box(Vector3.zero, new Vector3(0.6f, 0.9f, 0.2f), dark);
                b.Box(new Vector3(0f, -0.62f, 0.06f), new Vector3(1.0f, 0.1f, 0.26f), Stone);
                b.Transform = saved;
            }
            b.Prism(new Vector3(0f, top, 0f), 3.1f, 0.35f, 16, dark);                    // gallery deck
            for (int i = 0; i < 8; i++)                                                   // brackets under the gallery
            {
                float a = (i + 0.5f) * Mathf.PI * 2f / 8f;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                b.Bar(dir * (r1 + 0.05f) + Vector3.up * (top - 1.1f), dir * 2.9f + Vector3.up * (top + 0.02f), 0.14f, dark);
            }
            for (int i = 0; i < 24; i++)                                                  // railing posts
            {
                float a = i * Mathf.PI * 2f / 24f;
                b.Box(new Vector3(Mathf.Cos(a) * 2.95f, top + 0.85f, Mathf.Sin(a) * 2.95f), new Vector3(0.07f, 1f, 0.07f), dark);
            }
            b.Prism(new Vector3(0f, top + 1.3f, 0f), 3.0f, 0.08f, 24, dark);              // hand rail (a thin ring disc)
            b.Prism(new Vector3(0f, top + 0.35f, 0f), 1.65f, 0.5f, 12, dark);             // lamp-room base
            for (int i = 0; i < 8; i++)                                                   // glazing bars
            {
                float a = i * Mathf.PI * 2f / 8f;
                b.Box(new Vector3(Mathf.Cos(a) * 1.55f, top + 1.9f, Mathf.Sin(a) * 1.55f), new Vector3(0.1f, 2.1f, 0.1f), dark);
            }
            b.Prism(new Vector3(0f, top + 2.95f, 0f), 1.9f, 1.6f, 12, red, 0f);           // cap
            b.Prism(new Vector3(0f, top + 4.4f, 0f), 0.15f, 0.6f, 6, dark);
            b.Prism(new Vector3(0f, top + 4.9f, 0f), 0.25f, 0.25f, 6, dark, 0f);
            return b.Save("Lighthouse");
        }

        public static Mesh LighthouseLamp()
        {
            var b = new Builder();
            b.Prism(new Vector3(0f, 19.05f, 0f), 1.5f, 2.1f, 12, Color.white);
            return b.Save("LighthouseLamp");
        }

        /// <summary>Purpose: a channel buoy: red float with a white band, a cage and a light on top.</summary>
        public static Mesh Buoy()
        {
            var b = new Builder();
            b.Prism(new Vector3(0f, -0.4f, 0f), 1.0f, 0.9f, 10, SignalRed, 1.1f);
            b.Prism(new Vector3(0f, 0.5f, 0f), 1.1f, 0.35f, 10, Paper, 0.9f);
            b.Prism(new Vector3(0f, 0.85f, 0f), 1.0f, 0.4f, 10, SignalRed, 0.5f);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f;
                b.Box(new Vector3(Mathf.Cos(a) * 0.35f, 2.0f, Mathf.Sin(a) * 0.35f), new Vector3(0.07f, 1.9f, 0.07f), Ink);
            }
            b.Prism(new Vector3(0f, 2.9f, 0f), 0.5f, 0.12f, 8, Ink);
            return b.Save("Buoy");
        }

        public static Mesh BuoyLight()
        {
            var b = new Builder();
            b.Prism(new Vector3(0f, 3.02f, 0f), 0.2f, 0.35f, 8, Color.white, 0.7f);
            return b.Save("BuoyLight");
        }

        /// <summary>Purpose: a clump of reeds (thin tapered blades in two greens and straw) standing in shallow water.</summary>
        public static Mesh Reeds(int seed)
        {
            var b = new Builder();
            var rnd = new System.Random(seed);
            for (int i = 0; i < 26; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = (float)rnd.NextDouble() * 1.6f;
                float h = 1.6f + (float)rnd.NextDouble() * 1.4f;
                var p = new Vector3(Mathf.Cos(a) * r, -0.5f, Mathf.Sin(a) * r);
                var saved = b.Transform;
                b.Transform = saved * Matrix4x4.TRS(p, Quaternion.Euler((float)rnd.NextDouble() * 14f - 7f, (float)rnd.NextDouble() * 360f, (float)rnd.NextDouble() * 14f - 7f), Vector3.one);
                int pick = rnd.Next(3);
                b.Prism(Vector3.zero, 0.06f, h, 4, pick == 0 ? Grass : pick == 1 ? GrassDark : C(0.76f, 0.68f, 0.42f), 0.1f);
                if (rnd.NextDouble() < 0.3) b.Prism(new Vector3(0f, h * 0.8f, 0f), 0.07f, 0.35f, 5, Trunk, 0.6f); // bulrush head
                b.Transform = saved;
            }
            return b.Save("Reeds_" + seed);
        }

        // ---------------- people ----------------

        private static void Limb(Builder b, Vector3 from, Vector3 to, float radius, Color col)
        {
            var saved = b.Transform;
            b.Transform = saved * Matrix4x4.TRS(from, Quaternion.FromToRotation(Vector3.up, (to - from).normalized), Vector3.one);
            b.Prism(Vector3.zero, radius, (to - from).magnitude, 8, col, 0.8f);
            b.Transform = saved;
        }

        /// <summary>Purpose: a standing figure about 1.75 m tall in the Art Bible §8 proportions (head about 1/6.5 of the height, big hands): legs, a coat, arms, head and hair, with an optional scarf and cap.</summary>
        /// <param name="pose">0 = arms down, 1 = one arm raised in a wave, 2 = both hands forward (on a rail or a wheel), 3 = hands on hips.</param>
        /// <remarks>Notes: a still figure, not rigged, with a minimal face (eyes, brows, mouth). A stand-in until characters are modelled and animated.</remarks>
        public static void Figure(Builder b, Vector3 foot, float yaw, Color coat, Color legs, Color skin, Color hair, int pose, Color? scarf = null, Color? cap = null, int seed = 0)
        {
            var saved = b.Transform;
            b.Transform = saved * Matrix4x4.TRS(foot, Quaternion.Euler(0f, yaw, 0f), Vector3.one);
            foreach (float sx in new[] { -1f, 1f })
            {
                b.Prism(new Vector3(sx * 0.095f, 0.06f, 0f), 0.08f, 0.8f, 8, legs, 0.9f);
                b.Box(new Vector3(sx * 0.095f, 0.045f, 0.04f), new Vector3(0.14f, 0.09f, 0.26f), Ink);
            }
            b.Prism(new Vector3(0f, 0.62f, 0f), 0.235f, 0.28f, 10, coat, 0.88f);                          // coat skirt
            b.Prism(new Vector3(0f, 0.9f, 0f), 0.205f, 0.46f, 10, coat, 1.02f);                           // chest
            b.Prism(new Vector3(0f, 1.36f, 0f), 0.21f, 0.08f, 10, coat, 0.45f);                           // shoulders
            b.Prism(new Vector3(0f, 1.42f, 0f), 0.055f, 0.08f, 8, skin);
            b.Blob(new Vector3(0f, 1.61f, 0.005f), new Vector3(0.118f, 0.138f, 0.128f), skin, 40 + seed, 10, 6, 0.04f);
            b.Blob(new Vector3(0f, 1.67f, -0.03f), new Vector3(0.128f, 0.1f, 0.135f), hair, 44 + seed, 10, 5, 0.12f);
            foreach (float sx in new[] { -1f, 1f })                                                          // eyes and strong brows; a plain mouth
            {
                b.Box(new Vector3(sx * 0.045f, 1.625f, 0.122f), new Vector3(0.026f, 0.03f, 0.02f), Ink);
                b.Box(new Vector3(sx * 0.047f, 1.662f, 0.118f), new Vector3(0.055f, 0.014f, 0.02f), hair);
            }
            b.Box(new Vector3(0f, 1.552f, 0.118f), new Vector3(0.05f, 0.012f, 0.02f), Color.Lerp(skin, Ink, 0.55f));
            if (cap.HasValue)
            {
                b.Prism(new Vector3(0f, 1.7f, 0f), 0.135f, 0.07f, 10, cap.Value, 0.92f);
                b.Box(new Vector3(0f, 1.705f, 0.15f), new Vector3(0.2f, 0.025f, 0.14f), cap.Value);
            }
            if (scarf.HasValue)
            {
                b.Prism(new Vector3(0f, 1.39f, 0f), 0.1f, 0.09f, 10, scarf.Value);
                b.Box(new Vector3(0.07f, 1.2f, 0.19f), new Vector3(0.09f, 0.32f, 0.04f), scarf.Value);
            }
            foreach (float sx in new[] { -1f, 1f })
            {
                var shoulder = new Vector3(sx * 0.235f, 1.36f, 0f);
                Vector3 elbow, hand;
                if (pose == 1 && sx > 0f) { elbow = new Vector3(0.4f, 1.45f, 0.02f); hand = new Vector3(0.46f, 1.8f, 0.04f); }
                else if (pose == 2) { elbow = new Vector3(sx * 0.27f, 1.08f, 0.1f); hand = new Vector3(sx * 0.2f, 1.02f, 0.38f); }
                else if (pose == 3) { elbow = new Vector3(sx * 0.42f, 1.1f, -0.04f); hand = new Vector3(sx * 0.25f, 0.92f, 0.06f); }
                else { elbow = new Vector3(sx * 0.29f, 1.08f, 0f); hand = new Vector3(sx * 0.3f, 0.8f, 0.05f); }
                Limb(b, shoulder, elbow, 0.07f, coat);
                Limb(b, elbow, hand, 0.06f, coat);
                b.Blob(hand, new Vector3(0.062f, 0.07f, 0.062f), skin, 48 + seed, 8, 4, 0.05f);
            }
            b.Transform = saved;
        }

        /// <summary>Purpose: Wren (they/them): navy pea coat, amber scarf, radio headphones round the neck (Art Bible §8). Stands with both hands forward; origin at the feet, facing +z.</summary>
        public static Mesh Wren()
        {
            var b = new Builder();
            Color navy = C(0.15f, 0.21f, 0.36f), skin = C(0.86f, 0.68f, 0.55f), hair = C(0.24f, 0.18f, 0.15f);
            Figure(b, Vector3.zero, 0f, navy, C(0.2f, 0.2f, 0.24f), skin, hair, 2, Amber, null, 1);
            foreach (float sx in new[] { -1f, 1f })                                                           // headphones resting on the collar
            {
                b.Prism(new Vector3(sx * 0.125f, 1.4f, 0.03f), 0.055f, 0.07f, 8, Ink);
                b.Bar(new Vector3(sx * 0.125f, 1.45f, 0.03f), new Vector3(0f, 1.44f, -0.13f), 0.025f, Ink);
            }
            foreach (float sx in new[] { -1f, 1f }) for (int i = 0; i < 3; i++) b.Box(new Vector3(sx * 0.07f, 1.22f - i * 0.14f, 0.215f), Vector3.one * 0.035f, Amber);   // brass buttons
            return b.Save("Wren");
        }

        /// <summary>Purpose: an islander in washed-out clothes (Art Bible §8: grey towns wear faded colours). Four variants: a fisher in a cap, a woman waving, a man with hands on hips, a child.</summary>
        public static Mesh Islander(int variant)
        {
            var b = new Builder();
            Color skinA = C(0.84f, 0.67f, 0.55f), skinB = C(0.7f, 0.52f, 0.4f);
            if (variant == 0) Figure(b, Vector3.zero, 0f, C(0.44f, 0.5f, 0.56f), C(0.3f, 0.3f, 0.32f), skinA, C(0.5f, 0.45f, 0.4f), 0, null, C(0.32f, 0.33f, 0.36f), 2);
            else if (variant == 1) Figure(b, Vector3.zero, 0f, C(0.62f, 0.52f, 0.5f), C(0.42f, 0.4f, 0.42f), skinB, C(0.2f, 0.16f, 0.14f), 1, C(0.78f, 0.74f, 0.66f), null, 3);
            else if (variant == 2) Figure(b, Vector3.zero, 0f, C(0.52f, 0.5f, 0.42f), C(0.34f, 0.32f, 0.3f), skinA, C(0.72f, 0.7f, 0.66f), 3, null, null, 4);
            else
            {
                b.Transform = Matrix4x4.Scale(Vector3.one * 0.66f);
                Figure(b, Vector3.zero, 0f, C(0.5f, 0.56f, 0.5f), C(0.36f, 0.36f, 0.4f), skinB, C(0.3f, 0.22f, 0.16f), 1, null, null, 5);
                b.Transform = Matrix4x4.identity;
            }
            return b.Save("Islander_" + variant);
        }

        /// <summary>The named people of Act I who have a figure (Bible Part 4): the mentor, the two first companions and the four influencers of Fisher's Reach.</summary>
        public static readonly string[] CastNames = { "Amos", "Lena", "Pell", "RosaVell", "AbelFinch", "FatherIbbot", "CaptainDoran" };

        /// <summary>Purpose: a named character's figure. Each wears faded clothes like the rest of a grey town, plus the one signature colour the Art Bible §8 gives them (Amos's amber cardigan, Pell's red cap, Lena's green ink-stained fingers), or the mark of their trade.</summary>
        /// <param name="who">One of <see cref="CastNames"/>.</param>
        /// <remarks>Notes: built on <see cref="Figure"/>, so still a single unrigged mesh; origin at the feet, facing +z.</remarks>
        public static Mesh Cast(string who)
        {
            var b = new Builder();
            Color fair = C(0.86f, 0.69f, 0.57f), tan = C(0.72f, 0.54f, 0.42f), grey = C(0.74f, 0.73f, 0.7f), dark = C(0.2f, 0.16f, 0.14f);
            switch (who)
            {
                case "Amos":            // old broadcaster: amber cardigan over a grey shirt, white hair, hands on hips, spectacles
                    Figure(b, Vector3.zero, 0f, Amber, C(0.36f, 0.34f, 0.33f), fair, C(0.9f, 0.9f, 0.88f), 3, null, null, 11);
                    b.Box(new Vector3(0f, 1.05f, 0.2f), new Vector3(0.12f, 0.5f, 0.03f), C(0.7f, 0.7f, 0.68f));                 // shirt showing down the open front
                    foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * 0.045f, 1.625f, 0.135f), new Vector3(0.05f, 0.045f, 0.008f), Ink);
                    b.Box(new Vector3(0f, 1.63f, 0.135f), new Vector3(0.04f, 0.008f, 0.008f), Ink);
                    break;
                case "Lena":            // journalist: ochre raincoat, dark bob, a notebook in hand, green ink on her fingers
                    Figure(b, Vector3.zero, 0f, C(0.66f, 0.56f, 0.38f), C(0.3f, 0.3f, 0.33f), fair, dark, 0, null, null, 12);
                    foreach (float sx in new[] { -1f, 1f }) b.Blob(new Vector3(sx * 0.3f, 0.77f, 0.06f), new Vector3(0.05f, 0.04f, 0.05f), DoorGreen, 60, 6, 4, 0f);
                    b.Box(new Vector3(0.3f, 0.86f, 0.11f), new Vector3(0.13f, 0.18f, 0.03f), Paper);
                    b.Box(new Vector3(0f, 0.98f, 0.21f), new Vector3(0.34f, 0.05f, 0.03f), C(0.5f, 0.42f, 0.28f));              // belt
                    break;
                case "Pell":            // the lookout: a boy in a red cap and a jersey too big for him
                    b.Transform = Matrix4x4.Scale(Vector3.one * 0.8f);
                    Figure(b, Vector3.zero, 0f, C(0.46f, 0.52f, 0.56f), C(0.34f, 0.33f, 0.34f), tan, dark, 1, null, SignalRed, 13);
                    b.Transform = Matrix4x4.identity;
                    break;
                case "RosaVell":        // café owner: dusty rose dress, a white apron, hair tied in a kerchief
                    Figure(b, Vector3.zero, 0f, C(0.66f, 0.48f, 0.48f), C(0.4f, 0.36f, 0.38f), tan, dark, 3, null, null, 14);
                    b.Box(new Vector3(0f, 0.86f, 0.215f), new Vector3(0.3f, 0.56f, 0.03f), Paper);
                    b.Box(new Vector3(0f, 1.16f, 0.2f), new Vector3(0.2f, 0.12f, 0.03f), Paper);
                    b.Prism(new Vector3(0f, 1.69f, -0.01f), 0.14f, 0.1f, 10, C(0.8f, 0.72f, 0.6f), 0.8f);
                    break;
                case "AbelFinch":       // fisher of Lighthouse Point: yellow oilskin, sou'wester, a grey beard
                    Figure(b, Vector3.zero, 0f, C(0.78f, 0.66f, 0.3f), C(0.3f, 0.3f, 0.32f), fair, grey, 0, null, C(0.7f, 0.58f, 0.26f), 15);
                    b.Blob(new Vector3(0f, 1.53f, 0.07f), new Vector3(0.1f, 0.08f, 0.07f), grey, 61, 8, 4, 0.15f);
                    b.Box(new Vector3(0f, 1.7f, -0.14f), new Vector3(0.26f, 0.025f, 0.2f), C(0.7f, 0.58f, 0.26f));              // the sou'wester's long back brim
                    break;
                case "FatherIbbot":     // priest of Netmakers' Row: a black cassock to the ankle, a white collar, hands folded
                    Figure(b, Vector3.zero, 0f, C(0.17f, 0.17f, 0.19f), C(0.17f, 0.17f, 0.19f), fair, grey, 2, null, null, 16);
                    b.Prism(new Vector3(0f, 0.1f, 0f), 0.27f, 0.54f, 10, C(0.17f, 0.17f, 0.19f), 0.86f);                         // the cassock's skirt
                    b.Prism(new Vector3(0f, 1.43f, 0f), 0.062f, 0.045f, 8, Color.white);
                    break;
                default:                // Captain Doran, retired: his old service coat, faded, brass buttons, a peaked cap, a grey moustache
                    Figure(b, Vector3.zero, 0f, C(0.3f, 0.36f, 0.44f), C(0.26f, 0.28f, 0.32f), fair, grey, 3, null, C(0.24f, 0.28f, 0.36f), 17);
                    foreach (float sx in new[] { -1f, 1f }) for (int i = 0; i < 3; i++) b.Box(new Vector3(sx * 0.07f, 1.22f - i * 0.14f, 0.215f), Vector3.one * 0.035f, Amber);
                    b.Box(new Vector3(0f, 1.585f, 0.13f), new Vector3(0.09f, 0.022f, 0.02f), grey);
                    foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * 0.2f, 1.42f, 0f), new Vector3(0.1f, 0.025f, 0.12f), Amber);   // shoulder boards
                    break;
            }
            return b.Save("Cast_" + who);
        }

        // ---------------- boats ----------------

        private static void Rail(Builder b, float x, float z0, float z1, float y, Color col)
        {
            for (float z = z0; z <= z1 + 0.01f; z += 0.7f) b.Box(new Vector3(x, y + 0.3f, z), new Vector3(0.05f, 0.6f, 0.05f), col);
            b.Box(new Vector3(x, y + 0.6f, (z0 + z1) * 0.5f), new Vector3(0.05f, 0.05f, z1 - z0), col);
        }

        /// <summary>Purpose: the Lantern's deck and superstructure: wheelhouse (window frames and bars, cornice, door, stovepipe, navigation lights), mast with stays and a pennant, boom, bow-lamp post and lantern cage, hatch, cargo, net, tyre fenders, life ring and rails (deck at y ≈ 1.24).</summary>
        public static Mesh LanternTop()
        {
            var b = new Builder();
            const float deck = 1.24f;
            Color wall = Paper, roof = C(0.16f, 0.3f, 0.45f), rope = C(0.8f, 0.72f, 0.5f);
            b.Box(new Vector3(0f, deck + 0.75f, -1.2f), new Vector3(2.0f, 1.5f, 2.3f), wall);
            b.Box(new Vector3(0f, deck + 1.46f, -1.2f), new Vector3(2.08f, 0.08f, 2.38f), Trim);              // cornice
            b.Box(new Vector3(0f, deck + 1.56f, -1.25f), new Vector3(2.3f, 0.14f, 2.7f), roof);
            foreach (float sx in new[] { -1f, 1f })
            {
                b.Box(new Vector3(sx * 1.01f, deck + 1.0f, -1.2f), new Vector3(0.04f, 0.62f, 1.6f), Ink);   // side window frames
                b.Box(new Vector3(sx * 1.065f, deck + 1.0f, -1.2f), new Vector3(0.03f, 0.56f, 0.05f), Ink);  // side window bar (in front of the glass)
                b.Box(new Vector3(sx * 0.98f, deck + 0.08f, -1.2f), new Vector3(0.08f, 0.16f, 2.32f), roof); // kick board
                b.Box(new Vector3(sx * 1.05f, deck + 1.71f, -0.35f), new Vector3(0.12f, 0.16f, 0.22f), sx > 0f ? C(0.2f, 0.6f, 0.36f) : SignalRed); // navigation lights
            }
            b.Box(new Vector3(0f, deck + 1.0f, -0.04f), new Vector3(1.7f, 0.62f, 0.04f), Ink);             // front window frame
            foreach (float x in new[] { -0.27f, 0.27f }) b.Box(new Vector3(x, deck + 1.0f, 0.02f), new Vector3(0.05f, 0.56f, 0.03f), Ink);
            b.Box(new Vector3(0.45f, deck + 0.7f, -2.36f), new Vector3(0.7f, 1.3f, 0.04f), DoorBlue);        // aft door
            b.Box(new Vector3(0.45f, deck + 1.05f, -2.39f), new Vector3(0.3f, 0.3f, 0.03f), Ink);            // its window
            b.Box(new Vector3(0.7f, deck + 0.7f, -2.4f), new Vector3(0.07f, 0.07f, 0.05f), Amber);
            b.Prism(new Vector3(-0.65f, deck + 1.63f, -1.9f), 0.09f, 0.7f, 8, Ink);                         // stovepipe
            b.Prism(new Vector3(-0.65f, deck + 2.33f, -1.9f), 0.16f, 0.09f, 8, Ink, 0.4f);
            b.Prism(new Vector3(0f, deck, 1.2f), 0.13f, 7f, 8, Wood, 0.6f);                                 // mast
            b.Box(new Vector3(0f, deck + 1.85f, -0.5f), new Vector3(0.1f, 0.1f, 3.4f), Wood);               // boom
            var mastTop = new Vector3(0f, deck + 6.9f, 1.2f);
            b.Bar(mastTop, new Vector3(0f, 1.62f, 4.74f), 0.03f, Ink);                                      // forestay to the stem head
            foreach (float sx in new[] { -1f, 1f }) b.Bar(mastTop, new Vector3(sx * 1.42f, deck + 0.3f, 0.85f), 0.025f, Ink);   // shrouds
            b.Box(new Vector3(0f, deck + 7.12f, 0.92f), new Vector3(0.03f, 0.26f, 0.52f), Amber);           // pennant
            b.Box(new Vector3(0.6f, deck + 2.6f, -1.8f), new Vector3(0.04f, 2.2f, 0.04f), Ink);             // aerial
            b.Bar(new Vector3(0.6f, deck + 3.7f, -1.8f), new Vector3(0f, deck + 5.6f, 1.14f), 0.02f, Ink);  // aerial wire to the mast
            b.Prism(new Vector3(0f, deck, 4.0f), 0.06f, 0.9f, 6, Ink);                                      // bow-lamp post
            b.Prism(new Vector3(0f, deck + 0.9f, 4.0f), 0.2f, 0.08f, 6, Ink);
            b.Prism(new Vector3(0f, deck + 1.36f, 4.0f), 0.23f, 0.18f, 6, Ink, 0.2f);                       // lantern cap
            b.Box(new Vector3(0f, deck + 0.08f, 3.0f), new Vector3(0.84f, 0.16f, 0.72f), Trim);             // foredeck hatch
            b.Box(new Vector3(0f, deck + 0.17f, 3.0f), new Vector3(0.7f, 0.04f, 0.58f), WoodLight);
            b.Crate(new Vector3(-0.7f, deck, 1.9f), 0.6f, WoodLight, 8f);                                   // cargo
            b.Crate(new Vector3(-0.66f, deck + 0.6f, 1.93f), 0.42f, Wood, -12f);
            b.Prism(new Vector3(0.75f, deck, 2.2f), 0.32f, 0.12f, 10, rope);                                // coiled rope
            b.Barrel(new Vector3(-0.85f, deck, -2.92f), 0.26f, 0.62f, Wood);                                // stern: barrel and a heap of net
            b.Blob(new Vector3(-0.2f, deck + 0.1f, -2.95f), new Vector3(0.5f, 0.2f, 0.33f), Net, 5, 8, 4);
            for (int i = 0; i < 8; i++)                                                                       // life ring on the wheelhouse
            {
                float a = i * Mathf.PI / 4f;
                b.Box(new Vector3(1.04f, deck + 0.7f + Mathf.Sin(a) * 0.28f, -2.0f + Mathf.Cos(a) * 0.28f), new Vector3(0.08f, 0.16f, 0.16f), i % 2 == 0 ? SignalRed : Paper);
            }
            var saved = b.Transform;
            foreach (float sx in new[] { -1f, 1f })                                                           // tyre fenders on the hull sides
                foreach (float z in new[] { -1.7f, 0.5f })
                {
                    b.Transform = saved * Matrix4x4.TRS(new Vector3(sx * 1.55f, 0.95f, z), Quaternion.Euler(0f, 0f, 90f), Vector3.one);
                    b.Prism(new Vector3(0f, -0.07f, 0f), 0.26f, 0.14f, 10, Ink);
                    b.Transform = saved;
                    b.Bar(new Vector3(sx * 1.46f, 1.42f, z), new Vector3(sx * 1.55f, 1.18f, z), 0.03f, rope);
                }
            Rail(b, 1.28f, 0.3f, 2.0f, deck, Ink);
            Rail(b, -1.28f, 0.3f, 2.0f, deck, Ink);
            return b.Save("Lantern_Top");
        }

        public static Mesh LanternGlow()
        {
            var b = new Builder();
            const float deck = 1.24f;
            b.Box(new Vector3(0f, deck + 1.0f, 0.0f), new Vector3(1.6f, 0.52f, 0.02f), Color.white);           // in front of the frame
            foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * 1.045f, deck + 1.0f, -1.2f), new Vector3(0.02f, 0.52f, 1.5f), Color.white);
            return b.Save("Lantern_Glow");
        }

        /// <summary>Purpose: the glass of the bow lantern (its post, plate and cap are in <see cref="LanternTop"/>).</summary>
        public static Mesh BowLamp()
        {
            var b = new Builder();
            b.Prism(new Vector3(0f, 1.24f + 0.98f, 4.0f), 0.14f, 0.38f, 6, Color.white, 1.2f);
            return b.Save("Lantern_BowLamp");
        }

        /// <summary>Purpose: the Lantern's gaff sail: a patched, panelled cloth with a belly to starboard, both sides, and its gaff spar.</summary>
        public static Mesh LanternSail()
        {
            var b = new Builder();
            Color cloth = C(0.93f, 0.88f, 0.76f), clothB = C(0.88f, 0.83f, 0.7f), patch = C(0.8f, 0.62f, 0.42f);
            Vector3 tack = new Vector3(0f, 3.05f, 1.05f), clew = new Vector3(0f, 3.05f, -2.1f), peak = new Vector3(0f, 8.9f, -1.6f), throat = new Vector3(0f, 7.6f, 1.05f);
            // u runs from the mast (luff) to the free edge (leech), v from the boom to the gaff.
            Vector3 P(float u, float v)
            {
                var p = Vector3.Lerp(Vector3.Lerp(tack, clew, u), Vector3.Lerp(throat, peak, u), v);
                p.x += 0.4f * Mathf.Sin(u * Mathf.PI * 0.92f) * Mathf.Sin(Mathf.Clamp01(v * 0.9f + 0.08f) * Mathf.PI);
                return p;
            }
            Vector3 N(float u, float v) => Vector3.Cross(P(u + 0.01f, v) - P(u - 0.01f, v), P(u, v + 0.01f) - P(u, v - 0.01f)).normalized;   // towards +x
            void Patch(float u0, float u1, float v0, float v1, Color col, float lift)
            {
                foreach (float side in new[] { 1f, -1f })
                {
                    var off = lift * side;
                    int a = b.Vertex(P(u0, v0) + N(u0, v0) * off, N(u0, v0) * side, col), c = b.Vertex(P(u1, v0) + N(u1, v0) * off, N(u1, v0) * side, col);
                    int d = b.Vertex(P(u1, v1) + N(u1, v1) * off, N(u1, v1) * side, col), e = b.Vertex(P(u0, v1) + N(u0, v1) * off, N(u0, v1) * side, col);
                    if (side > 0f) { b.Triangle(a, c, d); b.Triangle(a, d, e); } else { b.Triangle(a, d, c); b.Triangle(a, e, d); }
                }
            }
            const int nu = 6, nv = 8;
            for (int iu = 0; iu < nu; iu++)
                for (int iv = 0; iv < nv; iv++)
                    Patch((float)iu / nu, (float)(iu + 1) / nu, (float)iv / nv, (float)(iv + 1) / nv, iu % 2 == 0 ? cloth : clothB, 0.006f);
            Patch(0.36f, 0.62f, 0.2f, 0.33f, patch, 0.02f);
            Patch(0.12f, 0.3f, 0.58f, 0.68f, patch, 0.02f);
            var gaff = (throat + peak) * 0.5f;
            var saved = b.Transform;
            b.Transform = saved * Matrix4x4.TRS(gaff, Quaternion.LookRotation(peak - throat), Vector3.one);
            b.Box(Vector3.zero, new Vector3(0.09f, 0.09f, (peak - throat).magnitude + 0.3f), Wood);
            b.Transform = saved;
            return b.Save("Lantern_Sail");
        }

        /// <summary>Purpose: a regime cutter's superstructure: bridge with a barred window band, roof, funnel with a red band, mast with the regime pennant, life rafts, searchlight pedestal and yoke, bow jackstaff, hull number board, bollards and rails (deck at y ≈ 1.33).</summary>
        public static Mesh PatrolTop(bool df)
        {
            var b = new Builder();
            const float deck = 1.33f;
            Color steel = C(0.48f, 0.52f, 0.55f), dark = C(0.25f, 0.28f, 0.31f);
            b.Box(new Vector3(0f, deck + 0.65f, -1f), new Vector3(1.8f, 1.3f, 2.4f), steel);
            b.Box(new Vector3(0f, deck + 1.0f, -1f), new Vector3(1.84f, 0.42f, 2.44f), dark);                // window band frame
            b.Box(new Vector3(0f, deck + 1.36f, -1.05f), new Vector3(2.1f, 0.12f, 2.8f), dark);              // roof
            b.Box(new Vector3(0f, deck + 0.2f, 0.25f), new Vector3(1.6f, 0.06f, 0.06f), SignalRed);          // bridge front stripe
            foreach (float x in new[] { -0.38f, 0.38f }) b.Box(new Vector3(x, deck + 1.0f, 0.25f), new Vector3(0.05f, 0.34f, 0.03f), dark);   // window bars
            b.Prism(new Vector3(0f, deck + 1.42f, -0.5f), 0.27f, 0.8f, 10, dark, 0.92f);                     // funnel
            b.Prism(new Vector3(0f, deck + 2.0f, -0.5f), 0.265f, 0.14f, 10, SignalRed, 0.98f);
            b.Prism(new Vector3(0f, deck + 1.42f, -1.6f), 0.07f, 2.4f, 6, dark);                             // mast
            b.Box(new Vector3(0f, deck + 3.4f, -1.6f), new Vector3(0.9f, 0.05f, 0.05f), dark);               // yard
            b.Box(new Vector3(0f, deck + 3.62f, -2.05f), new Vector3(0.04f, 0.3f, 0.9f), SignalRed);         // regime pennant
            b.Prism(new Vector3(0f, deck, 2.6f), 0.18f, 1.1f, 8, dark);                                     // searchlight pedestal
            b.Prism(new Vector3(0f, deck + 1.1f, 2.6f), 0.3f, 0.4f, 10, steel, 1f, dark);
            b.Prism(new Vector3(0f, deck + 0.1f, 3.75f), 0.03f, 1.0f, 6, dark);                              // jackstaff and flag
            b.Box(new Vector3(0f, deck + 0.95f, 3.57f), new Vector3(0.03f, 0.2f, 0.32f), SignalRed);
            var saved = b.Transform;
            foreach (float sx in new[] { -1f, 1f })
            {
                b.Box(new Vector3(sx * 1.3f, deck - 0.35f, 0.7f), new Vector3(0.03f, 0.35f, 0.9f), Paper);   // hull number board
                foreach (float z in new[] { -1.6f, -0.4f }) b.Box(new Vector3(sx * 0.955f, deck + 1.0f, z), new Vector3(0.03f, 0.34f, 0.05f), dark);
                b.Box(new Vector3(sx * 0.36f, deck + 1.3f, 2.6f), new Vector3(0.05f, 0.5f, 0.12f), dark);    // searchlight yoke
                b.Prism(new Vector3(sx * 0.7f, deck, 1.5f), 0.09f, 0.22f, 8, dark, 1.25f);                   // bollards
                b.Transform = saved * Matrix4x4.TRS(new Vector3(sx * 1.05f, deck + 0.42f, -1.3f), Quaternion.Euler(90f, 0f, 0f), Vector3.one);   // life raft drums
                b.Prism(new Vector3(0f, -0.4f, 0f), 0.17f, 0.8f, 10, Paper);
                b.Prism(new Vector3(0f, -0.08f, 0f), 0.18f, 0.16f, 10, SignalRed);
                b.Transform = saved;
                Rail(b, sx * 1.14f, 0.6f, 1.9f, deck, dark);
                Rail(b, sx * 1.2f, -2.8f, -2.4f, deck, dark);
            }
            b.Bar(new Vector3(-1.2f, deck + 0.6f, -2.8f), new Vector3(1.2f, deck + 0.6f, -2.8f), 0.05f, dark);   // stern rail
            // A guard on the foredeck: Steel uniform, Signal Red armband and cap band, the cap pulled low (Art Bible §8).
            Figure(b, new Vector3(-0.5f, deck, 0.95f), 20f, C(0.36f, 0.4f, 0.44f), C(0.3f, 0.33f, 0.37f), C(0.8f, 0.66f, 0.56f), dark, 3, null, C(0.3f, 0.33f, 0.37f), 7);
            b.Transform = saved * Matrix4x4.TRS(new Vector3(-0.5f, deck, 0.95f), Quaternion.Euler(0f, 20f, 0f), Vector3.one);
            b.Prism(new Vector3(0f, 1.7f, 0f), 0.14f, 0.03f, 10, SignalRed);
            b.Box(new Vector3(-0.36f, 1.2f, -0.02f), new Vector3(0.17f, 0.08f, 0.17f), SignalRed);
            b.Transform = saved;
            if (df)                                                                                              // direction-finding loop
            {
                var c = new Vector3(-0.6f, deck + 2.42f, -1.1f);
                b.Prism(new Vector3(-0.6f, deck + 1.42f, -1.1f), 0.05f, 0.7f, 6, dark);
                for (int i = 0; i < 8; i++)
                {
                    float a0 = i * Mathf.PI / 4f, a1 = (i + 1) * Mathf.PI / 4f;
                    b.Bar(c + new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f) * 0.32f, c + new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * 0.32f, 0.045f, dark);
                }
            }
            return b.Save(df ? "Patrol_Top_DF" : "Patrol_Top");
        }

        public static Mesh PatrolGlow()
        {
            var b = new Builder();
            const float deck = 1.33f;
            b.Box(new Vector3(0f, deck + 1.0f, 0.22f), new Vector3(1.5f, 0.3f, 0.03f), Color.white);
            foreach (float sx in new[] { -1f, 1f }) b.Box(new Vector3(sx * 0.93f, deck + 1.0f, -1f), new Vector3(0.03f, 0.3f, 2.0f), Color.white);
            return b.Save("Patrol_Glow");
        }

        /// <summary>Purpose: a street lamp: a tapered iron post on a foot, a bracketed arm and a hanging lantern cage (the glass is <see cref="LampHead"/>).</summary>
        public static Mesh LampPost()
        {
            var b = new Builder();
            b.Prism(Vector3.zero, 0.15f, 0.3f, 8, Ink, 0.65f);
            b.Prism(new Vector3(0f, 0.3f, 0f), 0.08f, 3.2f, 8, Ink, 0.65f);
            b.Bar(new Vector3(0f, 3.4f, 0f), new Vector3(0.52f, 3.52f, 0f), 0.06f, Ink);        // arm
            b.Bar(new Vector3(0f, 3.0f, 0f), new Vector3(0.32f, 3.46f, 0f), 0.04f, Ink);        // bracket
            b.Bar(new Vector3(0.5f, 3.5f, 0f), new Vector3(0.5f, 3.34f, 0f), 0.03f, Ink);       // hanger
            b.Prism(new Vector3(0.5f, 3.2f, 0f), 0.25f, 0.15f, 6, Ink, 0.2f);                   // lantern cap
            b.Prism(new Vector3(0.5f, 2.84f, 0f), 0.13f, 0.05f, 6, Ink);                        // lantern floor
            return b.Save("LampPost");
        }

        public static Mesh LampHead()
        {
            var b = new Builder();
            b.Prism(new Vector3(0.5f, 2.89f, 0f), 0.12f, 0.31f, 6, Amber, 1.35f);
            return b.Save("LampHead");
        }

        /// <summary>Purpose: what a refit adds to the Lantern (GDD §7.5), as one mesh per stage, in the boat's own space so it sits on <see cref="LanternTop"/>.</summary>
        /// <remarks>Usage: 1 = Refit I (tall antenna mast behind the wheelhouse, its wires, the lettered name boards); 2 = the Dockyard Refit (engine housing and stack aft, a cargo hatch, union-red trim);
        /// 3 = the Last Transmitter (a directional loop on the antenna mast, the transmitter cabinet, brass fittings). Each stage is added to the ones before it; <c>BoatRefitVisuals</c> switches them on.</remarks>
        public static Mesh LanternRefit(int stage)
        {
            var b = new Builder();
            const float deck = 1.24f;
            Color brass = C(0.8f, 0.62f, 0.26f), red = C(0.72f, 0.2f, 0.16f);
            var mastFoot = new Vector3(-0.55f, deck + 1.63f, -0.75f);
            float mastTop = deck + 9.4f;
            if (stage == 1)
            {
                b.Prism(mastFoot, 0.1f, 0.25f, 8, Ink);                                                         // mast step on the wheelhouse roof
                b.Prism(mastFoot, 0.055f, mastTop - mastFoot.y, 8, Steel, 0.5f);                                // the antenna mast
                foreach (float h in new[] { 0.45f, 0.78f })                                                     // two spreaders with insulators
                {
                    float y = Mathf.Lerp(mastFoot.y, mastTop, h);
                    b.Bar(new Vector3(mastFoot.x - 0.7f, y, mastFoot.z), new Vector3(mastFoot.x + 0.7f, y, mastFoot.z), 0.035f, Steel);
                    foreach (float sx in new[] { -1f, 1f }) b.Prism(new Vector3(mastFoot.x + sx * 0.7f, y - 0.06f, mastFoot.z), 0.05f, 0.14f, 6, Paper);
                }
                var top = new Vector3(mastFoot.x, mastTop, mastFoot.z);
                b.Bar(top, new Vector3(0f, deck + 6.6f, 1.2f), 0.02f, Ink);                                     // aerial wire across to the sailing mast
                b.Bar(top, new Vector3(-1.2f, deck + 0.35f, -3.1f), 0.02f, Ink);                                // backstays to the stern
                b.Bar(top, new Vector3(1.2f, deck + 0.35f, -3.1f), 0.02f, Ink);
                b.Prism(new Vector3(mastFoot.x, mastTop, mastFoot.z), 0.07f, 0.16f, 6, Amber);                  // masthead cap
                foreach (float sx in new[] { -1f, 1f })                                                         // the name, lettered properly: a board on each side of the wheelhouse
                {
                    b.Box(new Vector3(sx * 1.03f, deck + 0.42f, -1.2f), new Vector3(0.03f, 0.26f, 1.5f), Amber);
                    for (int i = 0; i < 7; i++) b.Box(new Vector3(sx * 1.05f, deck + 0.42f, -1.74f + i * 0.18f), new Vector3(0.02f, 0.14f, i % 3 == 1 ? 0.05f : 0.1f), Ink);
                }
                return b.Save("Lantern_Refit1");
            }
            if (stage == 2)
            {
                b.Box(new Vector3(0.35f, deck + 0.3f, -2.95f), new Vector3(1.3f, 0.6f, 0.8f), Steel);          // engine housing aft
                b.Box(new Vector3(0.35f, deck + 0.63f, -2.95f), new Vector3(1.4f, 0.06f, 0.9f), Ink);
                for (int i = 0; i < 4; i++) b.Box(new Vector3(-0.1f + i * 0.3f, deck + 0.3f, -2.54f), new Vector3(0.18f, 0.3f, 0.02f), Ink);   // louvres
                b.Prism(new Vector3(0.8f, deck + 0.66f, -3.05f), 0.11f, 1.5f, 8, Ink);                          // exhaust stack
                b.Prism(new Vector3(0.8f, deck + 2.16f, -3.05f), 0.15f, 0.1f, 8, red);
                b.Box(new Vector3(0.2f, deck + 0.1f, 2.2f), new Vector3(1.1f, 0.2f, 1.1f), Trim);              // cargo hatch on the foredeck
                b.Box(new Vector3(0.2f, deck + 0.22f, 2.2f), new Vector3(0.96f, 0.05f, 0.96f), red);
                foreach (float sx in new[] { -1f, 1f })                                                         // union-red rubbing strake and plated bow
                {
                    b.Box(new Vector3(sx * 1.5f, 1.08f, -0.6f), new Vector3(0.06f, 0.12f, 5.6f), red);
                    b.Bar(new Vector3(sx * 1.47f, 1.08f, 2.2f), new Vector3(sx * 0.2f, 1.2f, 4.55f), 0.1f, red);
                    b.Bar(new Vector3(sx * 1.47f, 0.7f, 2.2f), new Vector3(sx * 0.2f, 0.82f, 4.5f), 0.08f, Steel);
                }
                return b.Save("Lantern_Refit2");
            }
            // Stage 3: the directional loop on the antenna mast, the transmitter cabinet and the brass.
            var hub = new Vector3(mastFoot.x, deck + 8.1f, mastFoot.z);
            const int seg = 14;
            for (int i = 0; i < seg; i++)
            {
                float a0 = i * Mathf.PI * 2f / seg, a1 = (i + 1) * Mathf.PI * 2f / seg;
                b.Bar(hub + new Vector3(0f, Mathf.Sin(a0) * 0.75f, Mathf.Cos(a0) * 0.75f), hub + new Vector3(0f, Mathf.Sin(a1) * 0.75f, Mathf.Cos(a1) * 0.75f), 0.05f, brass);
            }
            b.Bar(hub + new Vector3(0f, -0.75f, 0f), hub + new Vector3(0f, 0.75f, 0f), 0.03f, brass);
            b.Bar(hub + new Vector3(0f, 0f, -0.75f), hub + new Vector3(0f, 0f, 0.75f), 0.03f, brass);
            b.Box(new Vector3(-0.35f, deck + 1.9f, -1.75f), new Vector3(0.9f, 0.55f, 0.6f), Steel);            // Amos's wartime transmitter, in its cabinet on the roof
            b.Box(new Vector3(-0.35f, deck + 1.9f, -1.44f), new Vector3(0.7f, 0.36f, 0.02f), Ink);
            foreach (float x in new[] { -0.55f, -0.35f, -0.15f }) b.Prism(new Vector3(x, deck + 1.8f, -1.42f), 0.05f, 0.05f, 8, brass);
            foreach (float sx in new[] { -1f, 1f })                                                             // brass: rail caps, bollards, the bell
                foreach (float z in new[] { 0.3f, 1.3f, 2.3f }) b.Prism(new Vector3(sx * 1.28f, deck + 0.78f, z), 0.06f, 0.08f, 6, brass);
            foreach (float sx in new[] { -1f, 1f }) b.Prism(new Vector3(sx * 0.9f, deck, 3.4f), 0.1f, 0.3f, 8, brass, 0.8f);
            b.Prism(new Vector3(0.9f, deck + 1.15f, 0.02f), 0.12f, 0.2f, 8, brass, 0.5f);
            return b.Save("Lantern_Refit3");
        }

        /// <summary>Purpose: a wreck on a shoal (GDD §7.6: salvage comes from shipwrecks): an old wooden hull heeled over and half under water, its planking gone in places, a mast stump and a trailing spar.</summary>
        /// <remarks>Usage: origin at the waterline. Only what stands above the water is meant to be seen; the sea hides the rest.</remarks>
        public static Mesh Wreck()
        {
            var b = new Builder();
            Color old = C(0.33f, 0.29f, 0.25f), oldDeck = C(0.42f, 0.37f, 0.3f), weed = C(0.27f, 0.36f, 0.27f);
            var saved = b.Transform;
            b.Transform = saved * Matrix4x4.TRS(new Vector3(0f, -0.75f, 0f), Quaternion.Euler(-11f, 0f, 27f), Vector3.one);
            HullShape(b, 3.3f, 8.4f, 1.9f, old, oldDeck, weed);
            b.Prism(new Vector3(0f, 1.5f, 0.8f), 0.17f, 2.3f, 7, Trunk, 0.8f);                                  // mast stump
            b.Bar(new Vector3(0f, 3.7f, 0.8f), new Vector3(1.5f, 1.7f, -1.6f), 0.11f, Trunk);                   // the fallen top, hanging by its rigging
            b.Bar(new Vector3(0f, 3.6f, 0.8f), new Vector3(-1.5f, 1.55f, 2.4f), 0.03f, Ink);
            for (int i = 0; i < 6; i++)                                                                         // bare ribs where the planks have gone
            {
                float z = -3.1f + i * 0.5f;
                b.Bar(new Vector3(-1.52f, 0.5f, z), new Vector3(-1.66f, 2.25f, z), 0.1f, Trunk);
            }
            b.Box(new Vector3(-0.1f, 1.62f, -2.2f), new Vector3(1.7f, 0.9f, 1.5f), old);                       // what is left of the deckhouse
            b.Box(new Vector3(-0.1f, 2.1f, -2.2f), new Vector3(1.9f, 0.08f, 1.7f), oldDeck);
            b.Blob(new Vector3(0.9f, 1.55f, 1.9f), new Vector3(0.7f, 0.18f, 0.5f), Net, 3, 8, 4);
            b.Transform = saved;
            b.Blob(new Vector3(2.3f, -0.15f, 1.2f), new Vector3(1.4f, 0.8f, 1.1f), Rock, 9, 9, 5, 0.3f);        // the shoal it struck
            b.Blob(new Vector3(-2.2f, -0.2f, -2.4f), new Vector3(1.1f, 0.7f, 0.9f), Rock, 4, 9, 5, 0.3f);
            return b.Save("Wreck");
        }

        /// <summary>Purpose: a moored sea mine (GDD §7.3): a tarred iron ball riding low in the water, with contact horns round its top, a lifting ring and a skirt of weed at the waterline.</summary>
        /// <remarks>Usage: origin at the waterline, in the middle of the ball. About two thirds of it shows; <see cref="SignalState.Boat.SeaMine"/> hides and shows it by distance.</remarks>
        public static Mesh Mine()
        {
            var b = new Builder();
            Color iron = C(0.2f, 0.2f, 0.22f), rust = C(0.45f, 0.27f, 0.2f), weed = C(0.27f, 0.36f, 0.27f);
            b.Blob(new Vector3(0f, 0.35f, 0f), new Vector3(0.95f, 0.95f, 0.95f), iron, 3, 14, 9, 0.03f);
            b.Prism(new Vector3(0f, 0.28f, 0f), 0.97f, 0.14f, 14, rust);                                      // the riveted band where the two halves join
            b.Prism(new Vector3(0f, -0.12f, 0f), 1.02f, 0.14f, 12, weed, 0.94f);                               // weed at the waterline
            for (int i = 0; i < 6; i++)                                                                         // contact horns
            {
                var around = Quaternion.Euler(0f, i * 60f, 0f);
                Vector3 from = new Vector3(0f, 0.35f, 0f) + around * (Quaternion.Euler(-38f, 0f, 0f) * Vector3.forward * 0.9f);
                Vector3 to = new Vector3(0f, 0.35f, 0f) + around * (Quaternion.Euler(-38f, 0f, 0f) * Vector3.forward * 1.25f);
                b.Bar(from, to, 0.09f, Steel);
                b.Blob(to, new Vector3(0.09f, 0.09f, 0.09f), SignalRed, 5 + i, 6, 4, 0f);
            }
            b.Prism(new Vector3(0f, 1.25f, 0f), 0.1f, 0.16f, 6, Steel);                                        // the top horn and lifting ring
            b.Bar(new Vector3(-0.16f, 1.45f, 0f), new Vector3(0.16f, 1.45f, 0f), 0.05f, Steel);
            b.Bar(new Vector3(-0.16f, 1.3f, 0f), new Vector3(-0.16f, 1.45f, 0f), 0.05f, Steel);
            b.Bar(new Vector3(0.16f, 1.3f, 0f), new Vector3(0.16f, 1.45f, 0f), 0.05f, Steel);
            return b.Save("Mine");
        }

        /// <summary>Purpose: a regime searchlight tower (GDD §7.3): a steel lattice tower on a concrete foot, with a railed platform, a ladder and the lamp pedestal. The turning head is <see cref="SearchlightHead"/>; the lens is <see cref="SearchlightLens"/>.</summary>
        /// <remarks>Usage: origin at the foot, the lamp looks along +z. The behaviour is SearchlightTower (Regime).</remarks>
        public static Mesh SearchlightTower()
        {
            var b = new Builder();
            const float top = 8.5f, foot = 1.15f, head = 0.6f;
            b.Box(new Vector3(0f, 0.3f, 0f), new Vector3(3f, 0.6f, 3f), Stone);
            for (int c = 0; c < 4; c++)
            {
                float sx = c % 2 == 0 ? -1f : 1f, sz = c < 2 ? -1f : 1f;
                b.Bar(new Vector3(sx * foot, 0.6f, sz * foot), new Vector3(sx * head, top, sz * head), 0.11f, Steel);
            }
            const int bays = 5;
            for (int i = 0; i < bays; i++)
            {
                float y0 = Mathf.Lerp(0.6f, top, i / (float)bays), y1 = Mathf.Lerp(0.6f, top, (i + 1) / (float)bays);
                float r0 = Mathf.Lerp(foot, head, i / (float)bays), r1 = Mathf.Lerp(foot, head, (i + 1) / (float)bays);
                float flip = i % 2 == 0 ? 1f : -1f;
                b.Bar(new Vector3(-r0 * flip, y0, -r0), new Vector3(r1 * flip, y1, -r1), 0.05f, Steel);        // zigzag bracing on each face
                b.Bar(new Vector3(-r0 * flip, y0, r0), new Vector3(r1 * flip, y1, r1), 0.05f, Steel);
                b.Bar(new Vector3(-r0, y0, -r0 * flip), new Vector3(-r1, y1, r1 * flip), 0.05f, Steel);
                b.Bar(new Vector3(r0, y0, -r0 * flip), new Vector3(r1, y1, r1 * flip), 0.05f, Steel);
                b.Bar(new Vector3(-r1, y1, -r1), new Vector3(r1, y1, -r1), 0.04f, Steel);
                b.Bar(new Vector3(-r1, y1, r1), new Vector3(r1, y1, r1), 0.04f, Steel);
                b.Bar(new Vector3(-r1, y1, -r1), new Vector3(-r1, y1, r1), 0.04f, Steel);
                b.Bar(new Vector3(r1, y1, -r1), new Vector3(r1, y1, r1), 0.04f, Steel);
            }
            b.Box(new Vector3(0f, top + 0.07f, 0f), new Vector3(2.3f, 0.14f, 2.3f), Ink);                       // platform
            foreach (float s1 in new[] { -1f, 1f })
            {
                foreach (float s2 in new[] { -1f, 1f }) b.Box(new Vector3(s1 * 1.1f, top + 0.6f, s2 * 1.1f), new Vector3(0.06f, 0.95f, 0.06f), Ink);
                b.Bar(new Vector3(s1 * 1.1f, top + 1.05f, -1.1f), new Vector3(s1 * 1.1f, top + 1.05f, 1.1f), 0.05f, Ink);
                b.Bar(new Vector3(-1.1f, top + 1.05f, s1 * 1.1f), new Vector3(1.1f, top + 1.05f, s1 * 1.1f), 0.05f, Ink);
            }
            for (int i = 0; i < 16; i++)                                                                        // ladder up the back
            {
                float y = 0.9f + i * 0.48f, r = Mathf.Lerp(foot, head, (y - 0.6f) / (top - 0.6f)) + 0.08f;
                b.Box(new Vector3(0f, y, -r), new Vector3(0.5f, 0.04f, 0.04f), Ink);
            }
            b.Prism(new Vector3(0f, top + 0.14f, 0.2f), 0.16f, 0.7f, 8, Steel);                                 // lamp pedestal
            return b.Save("SearchlightTower");
        }

        /// <summary>Where the tower's lamp head turns, in the tower's own space: the top of the pedestal.</summary>
        public static readonly Vector3 SearchlightPivot = new Vector3(0f, 8.5f + 1.15f, 0.2f);

        /// <summary>Purpose: the turning head of the searchlight tower: the lamp housing, its bezel and the regime's red cap.</summary>
        /// <remarks>Usage: origin at <see cref="SearchlightPivot"/>, looking along +z; the tower's behaviour turns and tilts it.</remarks>
        public static Mesh SearchlightHead()
        {
            var b = new Builder();
            b.Box(new Vector3(0f, 0f, 0.05f), new Vector3(0.85f, 0.85f, 1.0f), Steel);
            b.Box(new Vector3(0f, 0f, 0.56f), new Vector3(0.95f, 0.95f, 0.06f), Ink);
            b.Box(new Vector3(0f, 0.47f, -0.05f), new Vector3(0.5f, 0.1f, 0.6f), SignalRed);
            return b.Save("SearchlightHead");
        }

        /// <summary>Purpose: the glass of the searchlight's lamp (drawn with the glow material), in the head's space.</summary>
        public static Mesh SearchlightLens()
        {
            var b = new Builder();
            b.Box(new Vector3(0f, 0f, 0.6f), new Vector3(0.74f, 0.74f, 0.03f), Color.white);
            return b.Save("SearchlightLens");
        }
    }
}
