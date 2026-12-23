using UnityEditor;
using UnityEngine;

namespace SignalState.Editor
{
    /// <summary>Purpose: modelled interiors in the Clear-Line Noir style (Art Bible §5, §7): room shells (plank floors, wainscot, beams, windows) and furniture, as vertex-coloured mesh assets.</summary>
    /// <remarks>Usage: VerticalSliceBuilder.BuildInteriors places these with <see cref="Place"/>. Meshes have their origin on the floor; positions are local to the room root.
    /// Notes: room shells face inward and use the outline-free material so walls never draw ink over the view.</remarks>
    public static class InteriorArt
    {
        private static Color C(float r, float g, float b) => new Color(r, g, b, 0f);
        public static readonly Color Plaster = C(0.9f, 0.86f, 0.76f), PlasterShade = C(0.84f, 0.79f, 0.68f);
        public static readonly Color Panel = C(0.45f, 0.31f, 0.21f), PanelDark = C(0.36f, 0.24f, 0.16f);
        public static readonly Color PlankA = C(0.58f, 0.42f, 0.28f), PlankB = C(0.52f, 0.37f, 0.25f), PlankC = C(0.63f, 0.47f, 0.31f);
        public static readonly Color RegimeLow = C(0.3f, 0.37f, 0.35f), RegimeHigh = C(0.64f, 0.64f, 0.58f), TileA = C(0.5f, 0.52f, 0.52f), TileB = C(0.42f, 0.44f, 0.45f);
        public static readonly Color StoneA = C(0.5f, 0.5f, 0.52f), StoneB = C(0.44f, 0.45f, 0.48f), Brass = C(0.78f, 0.6f, 0.25f), Bakelite = C(0.24f, 0.17f, 0.13f);
        private static readonly Color[] Books = { C(0.62f, 0.2f, 0.18f), C(0.18f, 0.36f, 0.55f), C(0.32f, 0.45f, 0.26f), C(0.78f, 0.62f, 0.3f), C(0.4f, 0.27f, 0.36f), C(0.85f, 0.8f, 0.7f) };

        /// <summary>The three looks a room shell can have.</summary>
        public enum Style { Lighthouse, Regime, Cell, Archive }

        private static void Wall(ArtKit.Builder b, Color col, Vector2 a, Vector2 c, float y0, float y1, float inset = 0f)
        {
            // Inward-facing quad from a to c (rooms are walked clockwise seen from above).
            var n = new Vector2(c.y - a.y, -(c.x - a.x)).normalized * inset; // into the room
            b.Face(col, new Vector3(a.x + n.x, y0, a.y + n.y), new Vector3(a.x + n.x, y1, a.y + n.y), new Vector3(c.x + n.x, y1, c.y + n.y), new Vector3(c.x + n.x, y0, c.y + n.y));
        }

        private static void Colours(Style s, out Color low, out Color high, out Color floorA, out Color floorB, out Color trim)
        {
            switch (s)
            {
                case Style.Regime: low = RegimeLow; high = RegimeHigh; floorA = TileA; floorB = TileB; trim = ArtKit.SignalRed; break;
                case Style.Cell: low = StoneB; high = StoneA; floorA = StoneA; floorB = StoneB; trim = StoneB; break;
                default: low = Panel; high = Plaster; floorA = PlankA; floorB = PlankB; trim = PanelDark; break;
            }
        }

        /// <summary>Purpose: a box room shell: floor (planks, tiles or flags), lower wall band, dado rail, upper wall, ceiling and beams.</summary>
        public static Mesh BoxRoom(string name, float w, float h, float d, Style style)
        {
            var b = new ArtKit.Builder();
            Colours(style, out var low, out var high, out var fa, out var fb, out var trim);
            float hx = w * 0.5f, hz = d * 0.5f, dado = style == Style.Regime ? 1.2f : 1.05f;
            var corners = new[] { new Vector2(-hx, hz), new Vector2(hx, hz), new Vector2(hx, -hz), new Vector2(-hx, -hz) };
            for (int i = 0; i < 4; i++)
            {
                var a = corners[i]; var c = corners[(i + 1) % 4];
                if (style == Style.Cell)
                {
                    for (int row = 0; row * 0.4f < h; row++) // stone courses
                        Wall(b, row % 2 == 0 ? StoneA : StoneB, a, c, row * 0.4f, Mathf.Min(h, row * 0.4f + 0.4f));
                }
                else
                {
                    Wall(b, low, a, c, 0f, dado);
                    Wall(b, high, a, c, dado, h);
                    Wall(b, trim, a, c, dado - 0.04f, dado + 0.06f, 0.04f);   // dado rail / regime stripe
                    Wall(b, PanelDark, a, c, 0f, 0.14f, 0.03f);               // skirting
                }
            }
            Floor(b, w, d, fa, fb, style);
            b.Face(style == Style.Cell ? StoneB : PlasterShade, new Vector3(-hx, h, -hz), new Vector3(hx, h, -hz), new Vector3(hx, h, hz), new Vector3(-hx, h, hz));
            if (style == Style.Lighthouse || style == Style.Archive)
                for (float x = -hx + 1.2f; x < hx - 0.5f; x += 1.8f) b.Box(new Vector3(x, h - 0.12f, 0f), new Vector3(0.22f, 0.24f, d), PanelDark);
            return b.Save("Int_Room_" + name);
        }

        private static void Floor(ArtKit.Builder b, float w, float d, Color fa, Color fb, Style style)
        {
            float hx = w * 0.5f, hz = d * 0.5f;
            if (style == Style.Regime || style == Style.Cell)
            {
                float t = style == Style.Cell ? 0.6f : 0.5f;
                for (float x = -hx; x < hx - 0.001f; x += t)
                    for (float z = -hz; z < hz - 0.001f; z += t)
                    {
                        bool odd = (Mathf.RoundToInt((x + hx) / t) + Mathf.RoundToInt((z + hz) / t)) % 2 == 1;
                        float x1 = Mathf.Min(hx, x + t), z1 = Mathf.Min(hz, z + t);
                        b.Face(odd ? fa : fb, new Vector3(x, 0f, z), new Vector3(x, 0f, z1), new Vector3(x1, 0f, z1), new Vector3(x1, 0f, z));
                    }
                return;
            }
            int k = 0;
            for (float z = -hz; z < hz - 0.001f; z += 0.24f, k++)
            {
                float z1 = Mathf.Min(hz, z + 0.24f);
                Color col = k % 3 == 0 ? fa : k % 3 == 1 ? fb : PlankC;
                b.Face(col, new Vector3(-hx, 0f, z), new Vector3(-hx, 0f, z1), new Vector3(hx, 0f, z1), new Vector3(hx, 0f, z));
            }
        }

        /// <summary>Purpose: the round room at the foot of the lighthouse: planked floor, panelled lower wall, whitewash above, a spiral stair along the wall and a ceiling.</summary>
        public static Mesh RoundRoom(string name, float radius, float h, int sides)
        {
            var b = new ArtKit.Builder();
            float step = Mathf.PI * 2f / sides;
            Vector2 P(float a, float r) => new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            for (int i = 0; i < sides; i++)
            {
                var a = P(-i * step, radius); var c = P(-(i + 1) * step, radius);
                Wall(b, Panel, a, c, 0f, 1.05f);
                Wall(b, i % 2 == 0 ? Plaster : PlasterShade, a, c, 1.05f, h);
                Wall(b, PanelDark, a, c, 1.0f, 1.1f, 0.04f);
                Wall(b, PanelDark, a, c, 0f, 0.14f, 0.03f);
            }
            int k = 0;
            for (float z = -radius; z < radius - 0.001f; z += 0.24f, k++)
            {
                float z1 = Mathf.Min(radius, z + 0.24f), zm = Mathf.Abs(z + 0.12f);
                float x = Mathf.Sqrt(Mathf.Max(0f, radius * radius - zm * zm)) + 0.05f;
                Color col = k % 3 == 0 ? PlankA : k % 3 == 1 ? PlankB : PlankC;
                b.Face(col, new Vector3(-x, 0f, z), new Vector3(-x, 0f, z1), new Vector3(x, 0f, z1), new Vector3(x, 0f, z));
            }
            var ceiling = new Vector3[sides];
            for (int i = 0; i < sides; i++) { var p = P(i * step, radius); ceiling[i] = new Vector3(p.x, h, p.y); }
            b.Face(PlasterShade, ceiling);
            // Spiral stair hugging the wall, rising to a hatch in the ceiling.
            int steps = 18;
            var saved = b.Transform;
            for (int i = 0; i < steps; i++)
            {
                float a = Mathf.Deg2Rad * (60f + i * 9f), y = (i + 1) * h / (steps + 1);
                b.Transform = saved * Matrix4x4.TRS(new Vector3(Mathf.Cos(a) * (radius - 0.65f), y, Mathf.Sin(a) * (radius - 0.65f)), Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f), Vector3.one);
                b.Box(new Vector3(0f, -0.05f, 0f), new Vector3(1.1f, 0.1f, 0.55f), i % 2 == 0 ? PlankC : PlankA);
                b.Box(new Vector3(-0.5f, 0.45f, 0f), new Vector3(0.05f, 0.9f, 0.05f), PanelDark); // baluster
            }
            b.Transform = saved;
            return b.Save("Int_Room_" + name);
        }

        /// <summary>Purpose: a window seen from inside: frame, sill, glazing bars (the glass is <see cref="WindowGlass"/>, a separate glowing renderer).</summary>
        public static Mesh WindowFrame(bool barred)
        {
            var b = new ArtKit.Builder();
            Color f = barred ? ArtKit.Steel : C(0.92f, 0.9f, 0.84f);
            b.Box(new Vector3(0f, 0.75f, 0f), new Vector3(1.2f, 0.08f, 0.1f), f);
            b.Box(new Vector3(0f, -0.75f, -0.08f), new Vector3(1.35f, 0.08f, 0.22f), barred ? StoneB : Panel); // sill sticks into the room (-z)
            b.Box(new Vector3(-0.58f, 0f, 0f), new Vector3(0.08f, 1.5f, 0.1f), f);
            b.Box(new Vector3(0.58f, 0f, 0f), new Vector3(0.08f, 1.5f, 0.1f), f);
            if (barred) for (int i = -2; i <= 2; i++) b.Box(new Vector3(i * 0.22f, 0f, -0.02f), new Vector3(0.05f, 1.5f, 0.05f), ArtKit.Steel);
            else { b.Box(new Vector3(0f, 0f, 0f), new Vector3(0.05f, 1.5f, 0.06f), f); b.Box(new Vector3(0f, 0.05f, 0f), new Vector3(1.2f, 0.05f, 0.06f), f); }
            return b.Save(barred ? "Int_WindowBarred" : "Int_Window");
        }

        public static Mesh WindowGlass()
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0f, 0.04f), new Vector3(1.1f, 1.45f, 0.02f), Color.white); // behind the frame and bars
            return b.Save("Int_WindowGlass");
        }

        // ---------------- furniture ----------------

        private static void Legs(ArtKit.Builder b, float w, float d, float h, float t, Color col)
        {
            foreach (float sx in new[] { -1f, 1f })
                foreach (float sz in new[] { -1f, 1f })
                    b.Box(new Vector3(sx * (w * 0.5f - t), h * 0.5f, sz * (d * 0.5f - t)), new Vector3(t, h, t), col);
        }

        public static Mesh Table(string name, float w, float d, float h, Color top, Color leg)
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, h - 0.04f, 0f), new Vector3(w, 0.08f, d), top);
            b.Box(new Vector3(0f, h - 0.15f, 0f), new Vector3(w - 0.2f, 0.14f, d - 0.2f), leg); // apron
            Legs(b, w - 0.12f, d - 0.12f, h - 0.08f, 0.09f, leg);
            return b.Save("Int_" + name);
        }

        public static Mesh Chair(string name, Color wood, Color seat)
        {
            var b = new ArtKit.Builder();
            Legs(b, 0.46f, 0.46f, 0.45f, 0.05f, wood);
            b.Box(new Vector3(0f, 0.47f, 0f), new Vector3(0.48f, 0.05f, 0.48f), seat);
            foreach (float sx in new[] { -0.2f, 0.2f }) b.Box(new Vector3(sx, 0.75f, -0.21f), new Vector3(0.05f, 0.55f, 0.05f), wood);
            b.Box(new Vector3(0f, 0.92f, -0.21f), new Vector3(0.46f, 0.14f, 0.04f), wood);
            b.Box(new Vector3(0f, 0.7f, -0.21f), new Vector3(0.46f, 0.05f, 0.03f), wood);
            return b.Save("Int_" + name);
        }

        /// <summary>Where a seat of Fisher's Reach sits on the chart, from the table's centre (seats in the district's order: north-west, north-east, south-west, south-east).</summary>
        public static Vector3 ChartSeat(int seat) => new Vector3(seat % 2 == 0 ? -0.5f : 0.5f, 0f, seat < 2 ? 0.32f : -0.32f);

        /// <summary>Purpose: the station chart on the map table: paper, the sea, the four islands of Fisher's Reach with their channels, the lighthouse mark and a brass ruler.</summary>
        /// <remarks>Notes: the seat flags are separate objects (<see cref="SeatFlag"/>) so the War Room table can colour them.</remarks>
        public static Mesh Chart()
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0.005f, 0f), new Vector3(2.4f, 0.01f, 1.5f), ArtKit.Paper);
            b.Box(new Vector3(0f, 0.008f, 0f), new Vector3(2.2f, 0.004f, 1.3f), C(0.72f, 0.82f, 0.86f));
            for (int i = 0; i < 4; i++)
            {
                Vector3 at = ChartSeat(i);
                b.Prism(at + Vector3.up * 0.01f, 0.3f, 0.004f, 11, C(0.86f, 0.79f, 0.6f));              // sand
                b.Prism(at + Vector3.up * 0.014f, 0.24f, 0.012f, 11, C(0.56f, 0.62f, 0.38f));           // land, raised a little
                b.Prism(at + new Vector3(-0.06f, 0.026f, 0.03f), 0.12f, 0.012f, 9, C(0.5f, 0.57f, 0.36f));
                for (int h = 0; h < 5; h++)                                                               // a few houses, as on a model
                {
                    float a = h * 1.26f + i;
                    b.Box(at + new Vector3(Mathf.Cos(a) * 0.14f, 0.036f, Mathf.Sin(a) * 0.14f), new Vector3(0.035f, 0.03f, 0.03f), C(0.78f, 0.76f, 0.72f));
                }
            }
            b.Box(new Vector3(0f, 0.011f, 0f), new Vector3(0.012f, 0.002f, 1.25f), C(0.5f, 0.62f, 0.7f)); // the two channels, drawn as sounding lines
            b.Box(new Vector3(0f, 0.011f, 0f), new Vector3(2.1f, 0.002f, 0.012f), C(0.5f, 0.62f, 0.7f));
            b.Prism(new Vector3(-0.78f, 0.03f, 0.5f), 0.018f, 0.1f, 6, Color.white);                      // the lighthouse
            b.Prism(new Vector3(-0.78f, 0.13f, 0.5f), 0.022f, 0.02f, 6, ArtKit.Amber);
            b.Box(new Vector3(0.7f, 0.016f, -0.6f), new Vector3(0.6f, 0.008f, 0.06f), Brass);
            return b.Save("Int_Chart");
        }

        /// <summary>Purpose: a seat's flag for the War Room table: a pin with a pennant. All white, so the table's behaviour can tint it.</summary>
        public static Mesh SeatFlag()
        {
            var b = new ArtKit.Builder();
            b.Prism(Vector3.zero, 0.008f, 0.2f, 6, Color.white);
            b.Box(new Vector3(0.05f, 0.165f, 0f), new Vector3(0.1f, 0.06f, 0.006f), Color.white);
            b.Prism(Vector3.zero, 0.02f, 0.008f, 8, Color.white);
            return b.Save("Int_SeatFlag");
        }

        /// <summary>Purpose: the pirate transmitter desk: desk, valve radio with grille and knobs, microphone, headphones, wire to the ceiling.</summary>
        public static Mesh RadioDesk()
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0.74f, 0f), new Vector3(1.6f, 0.06f, 0.7f), Panel);
            Legs(b, 1.5f, 0.6f, 0.71f, 0.07f, PanelDark);
            b.Box(new Vector3(0.55f, 0.4f, 0f), new Vector3(0.45f, 0.62f, 0.6f), PanelDark); // drawers
            b.Box(new Vector3(-0.15f, 1.03f, 0.08f), new Vector3(0.95f, 0.52f, 0.42f), Bakelite);
            b.Box(new Vector3(-0.38f, 1.03f, -0.135f), new Vector3(0.36f, 0.36f, 0.02f), C(0.55f, 0.45f, 0.32f)); // speaker cloth
            for (int i = 0; i < 3; i++) b.Prism(new Vector3(0.12f + i * 0.13f, 0.86f, -0.13f), 0.035f, 0.03f, 8, Brass);
            b.Prism(new Vector3(0.45f, 0.77f, -0.18f), 0.07f, 0.03f, 8, ArtKit.Ink);       // microphone base
            b.Prism(new Vector3(0.45f, 0.8f, -0.18f), 0.012f, 0.28f, 5, ArtKit.Steel);
            b.Prism(new Vector3(0.45f, 1.08f, -0.18f), 0.05f, 0.12f, 8, ArtKit.Steel, 0.8f);
            b.Box(new Vector3(-0.55f, 0.8f, -0.2f), new Vector3(0.3f, 0.06f, 0.18f), ArtKit.Ink);  // headphones
            b.Box(new Vector3(-0.15f, 2.2f, 0.25f), new Vector3(0.03f, 1.9f, 0.03f), ArtKit.Ink);  // aerial lead
            return b.Save("Int_RadioDesk");
        }

        public static Mesh RadioGlow()
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0.25f, 1.12f, -0.135f), new Vector3(0.38f, 0.14f, 0.02f), Color.white); // tuning dial
            return b.Save("Int_RadioGlow");
        }

        public static Mesh Bookcase(int seed, float w, float h)
        {
            var b = new ArtKit.Builder();
            var rnd = new System.Random(seed);
            b.Box(new Vector3(0f, h * 0.5f, 0.17f), new Vector3(w, h, 0.04f), PanelDark);
            b.Box(new Vector3(-w * 0.5f, h * 0.5f, 0f), new Vector3(0.05f, h, 0.36f), Panel);
            b.Box(new Vector3(w * 0.5f, h * 0.5f, 0f), new Vector3(0.05f, h, 0.36f), Panel);
            int shelves = Mathf.RoundToInt(h / 0.42f);
            for (int s = 0; s <= shelves; s++)
            {
                float y = s * h / shelves;
                b.Box(new Vector3(0f, y, 0f), new Vector3(w, 0.04f, 0.36f), Panel);
                if (s == shelves) break;
                for (float x = -w * 0.5f + 0.06f; x < w * 0.5f - 0.1f;)
                {
                    float bw = 0.035f + (float)rnd.NextDouble() * 0.05f, bh = 0.22f + (float)rnd.NextDouble() * 0.12f;
                    if (rnd.NextDouble() < 0.1) { x += 0.12f; continue; } // gaps
                    bool box = rnd.NextDouble() < 0.12;
                    b.Box(new Vector3(x + bw * 0.5f, y + 0.02f + (box ? 0.1f : bh * 0.5f), 0f), box ? new Vector3(0.26f, 0.2f, 0.3f) : new Vector3(bw, bh, 0.26f),
                          box ? C(0.7f, 0.6f, 0.45f) : Books[rnd.Next(Books.Length)]);
                    x += box ? 0.28f : bw + 0.005f;
                }
            }
            return b.Save("Int_Bookcase_" + seed);
        }

        public static Mesh FilingCabinet(Color body)
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0.65f, 0f), new Vector3(0.5f, 1.3f, 0.6f), body);
            for (int i = 0; i < 3; i++)
            {
                float y = 0.25f + i * 0.4f;
                b.Box(new Vector3(0f, y, -0.305f), new Vector3(0.44f, 0.34f, 0.02f), body * 0.88f);
                b.Box(new Vector3(0f, y + 0.08f, -0.325f), new Vector3(0.14f, 0.03f, 0.03f), Brass);
                b.Box(new Vector3(0f, y + 0.02f, -0.318f), new Vector3(0.1f, 0.06f, 0.01f), ArtKit.Paper);
            }
            return b.Save("Int_FilingCabinet");
        }

        public static Mesh HangingLamp(float drop, Color shade)
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, -drop * 0.5f, 0f), new Vector3(0.02f, drop, 0.02f), ArtKit.Ink);
            b.Prism(new Vector3(0f, -drop - 0.22f, 0f), 0.34f, 0.22f, 10, shade, 0.25f);
            return b.Save("Int_Lamp_" + Mathf.RoundToInt(drop * 10));
        }

        public static Mesh Bulb(float drop)
        {
            var b = new ArtKit.Builder();
            b.Prism(new Vector3(0f, -drop - 0.3f, 0f), 0.08f, 0.12f, 8, Color.white, 0.6f);
            return b.Save("Int_Bulb_" + Mathf.RoundToInt(drop * 10));
        }

        public static Mesh TeaTray()
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0.01f, 0f), new Vector3(0.5f, 0.02f, 0.34f), Brass);
            b.Prism(new Vector3(-0.1f, 0.02f, 0f), 0.09f, 0.13f, 10, ArtKit.Paper, 0.75f);
            b.Prism(new Vector3(-0.1f, 0.15f, 0f), 0.025f, 0.03f, 6, ArtKit.Paper);
            b.Box(new Vector3(0.02f, 0.11f, 0f), new Vector3(0.1f, 0.02f, 0.02f), ArtKit.Paper); // spout
            foreach (float z in new[] { -0.08f, 0.08f }) b.Prism(new Vector3(0.14f, 0.02f, z), 0.04f, 0.06f, 8, ArtKit.Paper, 1.15f);
            return b.Save("Int_TeaTray");
        }

        public static Mesh Bunk()
        {
            var b = new ArtKit.Builder();
            Legs(b, 0.9f, 2f, 0.35f, 0.06f, ArtKit.Steel);
            b.Box(new Vector3(0f, 0.38f, 0f), new Vector3(0.92f, 0.06f, 2.02f), ArtKit.Steel);
            b.Box(new Vector3(0f, 0.47f, 0f), new Vector3(0.84f, 0.12f, 1.94f), C(0.62f, 0.6f, 0.52f));
            b.Box(new Vector3(0f, 0.55f, 0.1f), new Vector3(0.86f, 0.06f, 1.3f), C(0.35f, 0.38f, 0.42f));
            b.Box(new Vector3(0f, 0.58f, 0.82f), new Vector3(0.5f, 0.1f, 0.3f), ArtKit.Paper);
            return b.Save("Int_Bunk");
        }

        public static Mesh Door(bool cell)
        {
            var b = new ArtKit.Builder();
            Color frame = cell ? StoneB : PanelDark, leaf = cell ? ArtKit.Steel : C(0.29f, 0.43f, 0.55f);
            b.Box(new Vector3(0f, 1.05f, 0f), new Vector3(1.1f, 2.1f, 0.06f), leaf);
            b.Box(new Vector3(0f, 2.15f, 0f), new Vector3(1.3f, 0.12f, 0.12f), frame);
            b.Box(new Vector3(-0.6f, 1.05f, 0f), new Vector3(0.1f, 2.1f, 0.12f), frame);
            b.Box(new Vector3(0.6f, 1.05f, 0f), new Vector3(0.1f, 2.1f, 0.12f), frame);
            if (cell) { b.Box(new Vector3(0f, 1.6f, -0.04f), new Vector3(0.36f, 0.14f, 0.03f), ArtKit.Ink); for (int i = 0; i < 4; i++) b.Box(new Vector3(0f, 0.3f + i * 0.5f, -0.04f), new Vector3(1.0f, 0.05f, 0.03f), ArtKit.Steel * 0.8f); }
            else { b.Box(new Vector3(0f, 1.45f, -0.04f), new Vector3(0.8f, 0.7f, 0.02f), leaf * 0.85f); b.Box(new Vector3(0f, 0.6f, -0.04f), new Vector3(0.8f, 0.7f, 0.02f), leaf * 0.85f); }
            b.Box(new Vector3(0.4f, 1.0f, -0.08f), new Vector3(0.07f, 0.07f, 0.06f), Brass);
            return b.Save(cell ? "Int_DoorCell" : "Int_Door");
        }

        /// <summary>Purpose: a framed poster (regime notice or a sea chart) to break up a wall.</summary>
        public static Mesh Poster(bool regime)
        {
            var b = new ArtKit.Builder();
            b.Box(Vector3.zero, new Vector3(0.7f, 0.95f, 0.03f), regime ? ArtKit.Ink : PanelDark);
            b.Box(new Vector3(0f, 0f, -0.02f), new Vector3(0.6f, 0.85f, 0.01f), regime ? C(0.85f, 0.82f, 0.74f) : ArtKit.Paper);
            if (regime)
            {
                b.Box(new Vector3(0f, 0.26f, -0.03f), new Vector3(0.6f, 0.18f, 0.01f), ArtKit.SignalRed);
                b.Box(new Vector3(0f, -0.08f, -0.03f), new Vector3(0.24f, 0.24f, 0.01f), ArtKit.Ink);
                for (int i = 0; i < 3; i++) b.Box(new Vector3(0f, -0.3f + i * 0.04f, -0.03f), new Vector3(0.44f, 0.015f, 0.01f), ArtKit.Ink);
            }
            else
            {
                b.Box(new Vector3(0f, 0f, -0.026f), new Vector3(0.54f, 0.78f, 0.005f), C(0.72f, 0.82f, 0.86f));
                b.Box(new Vector3(-0.1f, 0.1f, -0.03f), new Vector3(0.18f, 0.12f, 0.005f), C(0.56f, 0.62f, 0.38f));
                b.Box(new Vector3(0.12f, -0.15f, -0.03f), new Vector3(0.12f, 0.16f, 0.005f), C(0.56f, 0.62f, 0.38f));
            }
            return b.Save(regime ? "Int_PosterRegime" : "Int_PosterChart");
        }

        public static Mesh TapeRecorder()
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0.09f, 0f), new Vector3(0.9f, 0.18f, 0.5f), ArtKit.Steel);
            b.Box(new Vector3(0f, 0.185f, 0f), new Vector3(0.86f, 0.01f, 0.46f), C(0.82f, 0.8f, 0.74f));
            foreach (float x in new[] { -0.24f, 0.24f })
            {
                b.Prism(new Vector3(x, 0.19f, 0.03f), 0.17f, 0.02f, 14, ArtKit.Ink);
                b.Prism(new Vector3(x, 0.21f, 0.03f), 0.05f, 0.015f, 8, Brass);
            }
            for (int i = 0; i < 4; i++) b.Prism(new Vector3(-0.2f + i * 0.13f, 0.19f, -0.18f), 0.025f, 0.03f, 6, ArtKit.Ink);
            return b.Save("Int_TapeRecorder");
        }

        public static Mesh PrisonRadio()
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0.16f, 0f), new Vector3(0.46f, 0.32f, 0.24f), Bakelite);
            b.Box(new Vector3(-0.08f, 0.17f, -0.125f), new Vector3(0.22f, 0.22f, 0.01f), C(0.55f, 0.45f, 0.32f));
            b.Prism(new Vector3(0.14f, 0.1f, -0.13f), 0.03f, 0.02f, 8, Brass);
            b.Box(new Vector3(0f, -0.02f, 0f), new Vector3(0.6f, 0.04f, 0.3f), PanelDark); // shelf
            return b.Save("Int_PrisonRadio");
        }

        public static Mesh Crates()
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0.3f, 0f), new Vector3(0.6f, 0.6f, 0.6f), ArtKit.WoodLight);
            b.Box(new Vector3(0.05f, 0.82f, 0.02f), new Vector3(0.5f, 0.44f, 0.5f), ArtKit.Wood);
            b.Box(new Vector3(0.68f, 0.22f, 0.05f), new Vector3(0.6f, 0.44f, 0.5f), ArtKit.Wood);
            b.Prism(new Vector3(-0.65f, 0f, 0.1f), 0.28f, 0.75f, 9, ArtKit.Trunk, 1f, ArtKit.Wood);
            return b.Save("Int_Crates");
        }

        // ---------- landmark interiors: meeting hall, windmill, net loft ----------

        /// <summary>Purpose: a plain hall bench with a back rail, 2 m wide (the sitter faces +z).</summary>
        public static Mesh Bench()
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0.45f, 0f), new Vector3(2f, 0.07f, 0.4f), PlankA);
            b.Box(new Vector3(0f, 0.85f, -0.2f), new Vector3(2f, 0.16f, 0.05f), PlankB);
            foreach (float sx in new[] { -0.9f, 0.9f })
            {
                b.Box(new Vector3(sx, 0.22f, 0f), new Vector3(0.07f, 0.44f, 0.36f), PanelDark);
                b.Box(new Vector3(sx, 0.7f, -0.2f), new Vector3(0.07f, 0.5f, 0.06f), PanelDark);
            }
            return b.Save("Int_Bench");
        }

        /// <summary>Purpose: the speaker's stand at the head of the hall: a sloped desk on a panelled box, with a brass hand bell.</summary>
        public static Mesh Lectern()
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0.1f, 0f), new Vector3(2.4f, 0.2f, 1.5f), PlankB);                       // low platform
            b.Box(new Vector3(0f, 0.75f, 0f), new Vector3(0.8f, 1.1f, 0.5f), Panel);
            b.Box(new Vector3(0f, 0.75f, -0.26f), new Vector3(0.6f, 0.8f, 0.02f), PanelDark);
            var saved = b.Transform;
            b.Transform = saved * Matrix4x4.TRS(new Vector3(0f, 1.36f, -0.02f), Quaternion.Euler(-18f, 0f, 0f), Vector3.one);
            b.Box(Vector3.zero, new Vector3(0.95f, 0.06f, 0.62f), PanelDark);
            b.Box(new Vector3(0f, 0.045f, 0f), new Vector3(0.5f, 0.02f, 0.36f), ArtKit.Paper);
            b.Transform = saved;
            b.Prism(new Vector3(0.85f, 0.2f, 0.3f), 0.09f, 0.14f, 8, Brass, 0.5f);
            b.Prism(new Vector3(0.85f, 0.34f, 0.3f), 0.025f, 0.12f, 6, PanelDark);
            return b.Save("Int_Lectern");
        }

        /// <summary>Purpose: the mill's working floor: the stone casing with its hopper, the upright shaft to the ceiling and the great spur wheel under the beams.</summary>
        /// <param name="h">Room height: the shaft runs from the stones to the ceiling.</param>
        public static Mesh Millstones(float h)
        {
            var b = new ArtKit.Builder();
            b.Prism(Vector3.zero, 0.95f, 0.3f, 12, PanelDark);                                               // timber bed
            b.Prism(new Vector3(0f, 0.3f, 0f), 0.8f, 0.26f, 14, StoneA);                                     // bed stone
            b.Prism(new Vector3(0f, 0.58f, 0f), 0.8f, 0.24f, 14, StoneB);                                    // runner stone
            b.Prism(new Vector3(0f, 0.82f, 0f), 0.16f, h - 0.82f, 8, Panel);                                 // upright shaft
            b.Prism(new Vector3(0f, h - 0.85f, 0f), 1.15f, 0.16f, 16, PanelDark);                            // spur wheel
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI * 2f / 16f;
                b.Box(new Vector3(Mathf.Cos(a) * 1.2f, h - 0.77f, Mathf.Sin(a) * 1.2f), new Vector3(0.12f, 0.2f, 0.12f), PlankC);
            }
            var saved = b.Transform;                                                                          // hopper on its frame
            b.Transform = saved * Matrix4x4.TRS(new Vector3(0.55f, 1.62f, 0f), Quaternion.Euler(180f, 45f, 0f), Vector3.one);
            b.Prism(Vector3.zero, 0.45f, 0.5f, 4, PlankA, 0.3f);
            b.Transform = saved;
            foreach (float sz in new[] { -0.3f, 0.3f }) b.Box(new Vector3(0.55f, 1f, sz), new Vector3(0.07f, 0.5f, 0.07f), PanelDark);
            b.Box(new Vector3(1.05f, 0.25f, 0.2f), new Vector3(0.5f, 0.5f, 0.6f), PlankB);                   // meal bin
            b.Box(new Vector3(1.05f, 0.5f, 0.2f), new Vector3(0.44f, 0.04f, 0.54f), ArtKit.Paper);
            return b.Save("Int_Millstones");
        }

        /// <summary>Purpose: a pile of grain sacks, two standing and some lying.</summary>
        public static Mesh Sacks()
        {
            var b = new ArtKit.Builder();
            Color sack = C(0.76f, 0.68f, 0.5f), sackDark = C(0.66f, 0.58f, 0.42f);
            b.Blob(new Vector3(0f, 0.22f, 0f), new Vector3(0.5f, 0.22f, 0.32f), sack, 71, 10, 5, 0.12f);
            b.Blob(new Vector3(0.1f, 0.6f, 0.03f), new Vector3(0.48f, 0.2f, 0.3f), sackDark, 72, 10, 5, 0.12f);
            b.Blob(new Vector3(-0.05f, 0.95f, 0f), new Vector3(0.45f, 0.19f, 0.3f), sack, 73, 10, 5, 0.12f);
            b.Blob(new Vector3(0.85f, 0.42f, 0.1f), new Vector3(0.28f, 0.42f, 0.26f), sack, 74, 10, 6, 0.1f);
            b.Blob(new Vector3(0.85f, 0.86f, 0.1f), new Vector3(0.12f, 0.09f, 0.12f), sackDark, 75, 8, 4, 0.1f);   // the tied neck
            b.Blob(new Vector3(-0.8f, 0.4f, 0.2f), new Vector3(0.27f, 0.4f, 0.25f), sackDark, 76, 10, 6, 0.1f);
            return b.Save("Int_Sacks");
        }

        /// <summary>Purpose: a ladder leaning on a wall behind it (-z), reaching height <paramref name="h"/>.</summary>
        public static Mesh Ladder(float h)
        {
            var b = new ArtKit.Builder();
            var saved = b.Transform;
            b.Transform = saved * Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(-12f, 0f, 0f), Vector3.one);
            foreach (float sx in new[] { -0.26f, 0.26f }) b.Box(new Vector3(sx, h * 0.5f, 0f), new Vector3(0.07f, h, 0.07f), PlankB);
            for (float y = 0.35f; y < h - 0.1f; y += 0.36f) b.Box(new Vector3(0f, y, 0f), new Vector3(0.52f, 0.05f, 0.06f), PlankC);
            b.Transform = saved;
            return b.Save("Int_Ladder_" + Mathf.RoundToInt(h * 10f));
        }

        /// <summary>Purpose: a net hung on wall pegs with a row of cork floats (the wall is behind it at +z); <paramref name="w"/> m wide.</summary>
        public static Mesh HangingNet(float w)
        {
            var b = new ArtKit.Builder();
            Color net = C(0.5f, 0.56f, 0.52f);
            b.Box(new Vector3(0f, 2.3f, -0.05f), new Vector3(w + 0.2f, 0.07f, 0.07f), PanelDark);
            b.Box(new Vector3(0f, 1.45f, -0.04f), new Vector3(w, 1.7f, 0.04f), net);
            for (float y = 0.9f; y < 2.2f; y += 0.42f) b.Box(new Vector3(0f, y, -0.07f), new Vector3(w, 0.04f, 0.02f), ArtKit.Net);
            for (float x = -w * 0.5f + 0.2f; x < w * 0.5f; x += 0.45f) b.Box(new Vector3(x, 0.58f, -0.06f), Vector3.one * 0.13f, Mathf.Abs(x) < 0.3f ? ArtKit.Paper : ArtKit.Amber);
            return b.Save("Int_HangingNet_" + Mathf.RoundToInt(w * 10f));
        }

        /// <summary>Purpose: the net loft's bench work: a heap of net on the floor with floats, a coil of rope and a mending needle's worth of twine on a stool.</summary>
        public static Mesh NetPile()
        {
            var b = new ArtKit.Builder();
            Color net = C(0.46f, 0.52f, 0.48f);
            b.Blob(new Vector3(0f, 0.2f, 0f), new Vector3(0.8f, 0.24f, 0.6f), net, 81, 11, 5, 0.3f);
            b.Blob(new Vector3(0.35f, 0.38f, 0.1f), new Vector3(0.45f, 0.2f, 0.4f), ArtKit.Net, 82, 10, 5, 0.3f);
            foreach (var f in new[] { new Vector3(-0.5f, 0.4f, 0.2f), new Vector3(0.1f, 0.55f, -0.2f), new Vector3(0.6f, 0.5f, 0.3f), new Vector3(-0.2f, 0.42f, 0.42f) })
                b.Blob(f, Vector3.one * 0.09f, ArtKit.Amber, 83, 7, 4, 0.05f);
            for (int i = 0; i < 4; i++) b.Prism(new Vector3(-1.2f, i * 0.07f, 0.1f), 0.3f - i * 0.02f, 0.07f, 12, C(0.72f, 0.62f, 0.42f));   // rope coil
            b.Prism(new Vector3(1.25f, 0f, -0.1f), 0.2f, 0.45f, 8, PlankB, 0.85f);                             // stool
            b.Prism(new Vector3(1.25f, 0.45f, -0.1f), 0.09f, 0.14f, 8, ArtKit.Paper);                          // ball of twine
            return b.Save("Int_NetPile");
        }

        public static Mesh Rug(float w, float d)
        {
            var b = new ArtKit.Builder();
            b.Box(new Vector3(0f, 0.005f, 0f), new Vector3(w, 0.01f, d), C(0.55f, 0.22f, 0.18f));
            b.Box(new Vector3(0f, 0.008f, 0f), new Vector3(w - 0.3f, 0.01f, d - 0.3f), C(0.7f, 0.33f, 0.24f));
            b.Box(new Vector3(0f, 0.011f, 0f), new Vector3(w - 0.6f, 0.01f, d - 0.6f), C(0.8f, 0.62f, 0.36f));
            return b.Save("Int_Rug");
        }

        // ---------------- placing ----------------

        /// <summary>Purpose: put a mesh in a room (local position and yaw), with a material.</summary>
        public static GameObject Place(string name, Transform room, Mesh mesh, Material mat, Vector3 local, float yaw = 0f, bool shadows = true)
        {
            var go = new GameObject(name);
            go.transform.SetParent(room, false);
            go.transform.localPosition = local;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        /// <summary>Purpose: the room shell: two-sided shadows so its inward faces still keep the sun out.</summary>
        public static Transform Shell(string name, Vector3 origin, Mesh mesh, Material mat)
        {
            var root = new GameObject(name).transform;
            root.position = origin;
            var shell = Place("Shell", root, mesh, mat, Vector3.zero);
            shell.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
            shell.AddComponent<MeshCollider>().sharedMesh = mesh;
            return root;
        }

        /// <summary>Purpose: a point on the inside of a round room's wall, and the yaw that turns a wall object's front (-z) to face the room.</summary>
        public static Vector3 OnRoundWall(float angleDeg, float radius, float inset, float y, out float yaw)
        {
            float a = angleDeg * Mathf.Deg2Rad;
            yaw = 90f - angleDeg;
            return new Vector3(Mathf.Cos(a) * (radius - inset), y, Mathf.Sin(a) * (radius - inset));
        }

        /// <summary>Purpose: interior materials: kit (outlined), shell (no outline), glass (daylight blue) and glow (lamp bulbs, radio dial).</summary>
        public static void Materials(out Material kit, out Material shell, out Material glass, out Material glow)
        {
            kit = FishersReachArt.Kit("Kit", 0.05f);
            shell = FishersReachArt.Kit("Terrain", 0f);
            glass = FishersReachArt.Kit("InteriorGlass", 0f, false, new Color(0.45f, 0.58f, 0.72f));
            glass.SetColor("_BaseColor", new Color(0.55f, 0.68f, 0.8f));
            glow = FishersReachArt.Kit("InteriorGlow", 0f, false, new Color(1f, 0.72f, 0.38f).linear * 1.4f);
            glow.SetColor("_BaseColor", new Color(1f, 0.8f, 0.5f));
            AssetDatabase.SaveAssets();
        }
    }
}
