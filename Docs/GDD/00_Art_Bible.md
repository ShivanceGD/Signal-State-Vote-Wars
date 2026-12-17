# Signal State — Art Bible (3D Visual Overhaul)

> ⚠️ **SUPERSEDED.** This was the multi-platform "Poster Diorama" direction. The official style is now **Clear-Line Noir with Returning Colour**: see [SIGNAL_STATE_ART_BIBLE.md](../SIGNAL_STATE_ART_BIBLE.md).

> Shared by every GDD in this folder. Each concept GDD only notes where it differs from this document.
> **Engine:** Unity 6 (6000.3) · **URP** · **The game stays fully 3D.**

---

## 1. Art direction in one line

**"A miniature world in a 1940s poster."** Each district looks like a hand-painted tabletop model: chunky low-poly islands, warm, slightly faded colours, soft shadows and a gentle tilt-shift blur. All the UI on top looks like printed paper: posters, telegrams and rubber stamps.

### Visual pillars
1. **Readable from 3 metres away.** At phone size, the player must tell apart within half a second: their boat, enemies, houses that are undecided, swayed or refused, and pickups. Gameplay readability comes before beauty.
2. **Light is the story.** Your party is the *Lantern Party*, so when you win a house it literally **lights up**: porch lantern, warm windows, a glow on the water. Over a level the map fills with warm lights. The enemy brings cold searchlights.
3. **Handmade, not realistic.** Flat-shaded faces, a palette texture instead of photo textures, soft outlines and slightly exaggerated proportions (big antennas, chunky boats).
4. **One look on every platform.** The style uses no costly realism, so a mid-range phone and a WebGL tab look almost as good as a PC.

---

## 2. Before and after

| Area | Now | After the overhaul |
|---|---|---|
| Water | Bright cyan tiling texture | Stylised water shader: depth colour gradient, foam lines at shore edges, gentle vertex waves, a wake trail behind boats |
| Islands | Lime-green flat terrain | Layered cliffs (sand → grass → rock), painted vertex colour, little docks, piers, fences, washing lines |
| Houses | Mixed asset packs, mixed styles | One unified set on a shared palette; every house has 3 states (Undecided / Swayed / Refused) |
| Influence ring | Plain white circle | A soft amber pulse that ripples out from the antenna, with drifting music notes and leaflets |
| Enemies | Small grey models, hard to see | Grey steel cutters with a **visible searchlight cone** that also shows the detection area |
| Lighting | Flat default directional light | Time of day per district, colour grading per district, soft shadows, bloom on lanterns |
| UI | Default sliders and stock images | Paper-and-ink 1940s poster UI with telegram briefings and stamp effects |
| Menu background | AI-generated still image | A live 3D diorama of the Lighthouse at dusk, with the camera slowly orbiting |

---

## 3. Colour language (gameplay meaning)

| Meaning | Colour | Hex (guide) | Also shown by a shape (colour-blind safe) |
|---|---|---|---|
| **You / Lantern Party** | Warm amber | `#F2A33A` | Lantern icon, circular pulse |
| **Swayed house** | Amber + green tick | `#F2A33A` / `#6BBF59` | Lit lantern + ✔ flag |
| **Refused house** | Muted red, shutters closed | `#C0473A` | ✖ shutter icon, the house goes dim |
| **Undecided house** | Neutral cream | `#EDE3CF` | Small ? pennant |
| **Enemy / Iron Tide** | Steel grey + signal red | `#5B6670` / `#D33B2C` | Anchor emblem, searchlight cone |
| **Enemy alert** | Yellow → red | `#F5D04A` → `#D33B2C` | **?** → **!** icon above the boat |
| **Fuel pickup** | Olive drum + white stripe | `#6E7B3A` | Barrel silhouette |
| **Speed pickup** | Cyan bolt | `#3FC1D9` | Arrow / chevron silhouette |
| **Parts / Coins** | Brass / gold | `#C9A45C` | Gear / coin silhouette |

**Rule:** colour is never the only cue. Every state also has a shape, an icon or an animation.

### District palettes and time of day
| District | Time of day | Sky / ambient light | Water | Mood |
|---|---|---|---|---|
| 1 · Fisher's Reach | Golden afternoon | Peach → soft blue | Turquoise | Hopeful, quiet |
| 2 · Foundry Bay | Smoky dusk | Orange haze, purple shadows | Grey-green, oily sheen | Tense, industrial |
| 3 · Capital Harbour | Night | Deep navy, moonlight | Dark ink blue | Climactic; lanterns and searchlights do most of the lighting |
| Lighthouse hub | Blue hour | Lavender + lighthouse beam | Calm teal | Safe, cosy |

---

## 4. Asset style rules

### 4.1 Modelling
- **Low-poly, flat or soft shading.** Bevel only the silhouette edges.
- **Proportions:** about 1.2× chunkier than real life. Boats are short and wide; antennas are tall (the player boat's antenna is its signature).
- **Polygon budgets** (triangles):
  | Asset | Target | Max |
  |---|---|---|
  | Player boat | 2,500 | 4,000 |
  | Patrol boat | 2,000 | 3,000 |
  | House (each state) | 800 | 1,500 |
  | Prop (barrel, crate, tree) | 100–300 | 600 |
  | Island chunk | 3,000 | 6,000 |
  | **Whole scene on screen** | **150k** | **250k** (mobile/web), 500k (PC) |

### 4.2 Texturing: one palette for everything
- Everything uses **one shared 256×256 palette (gradient) texture** with one material, `M_Palette_Lit`. Each face's UVs are placed on a colour swatch.
- Why:
  - **It unifies the mixed asset packs** (BrokenVector trees, low-poly house pack, medieval props): re-UV them, or swap their materials, onto the palette and they instantly look like one set.
  - **Huge performance gain:** one material means far fewer draw calls (SRP Batcher and GPU instancing), which matters on WebGL and phones.
- Exceptions: water, VFX, the UI, the lantern glow (emissive) and the player boat's livery.

### 4.3 Shaders (URP Shader Graph)
| Shader | Features | Notes |
|---|---|---|
| `SG_ToonLit` | 2–3 step light ramp, soft rim light, palette texture, optional emission mask | Used by all props, houses and boats |
| `SG_Water` | Depth colour (shallow → deep), shoreline foam (depth difference), scrolling normal, vertex waves, intersection foam around boats | Needs the depth texture: on for every quality tier; turn waves off on the Low tier |
| `SG_InfluencePulse` | Additive ring with radial noise and fade-out, coloured by party | Replaces the current `RingMat` |
| `SG_Searchlight` | Additive cone mesh with fake volumetric falloff, soft edges where it meets the water | Gives the patrol a visible vision cone |
| `SG_Outline` | Inverted-hull outline, 1–2 px, warm dark brown (not black) | On player, patrols and pickups only (readability); turned off on Low |

### 4.4 Characters (story panels and portraits)
- **2D comic panels** in the same palette: ink lines, flat colour, halftone dots (like old printing).
- Portraits for Wren, Amos, Calder, Hale, Varro, Pell, Mags and Tobias: **head and shoulders, 3 expressions each** (neutral, happy/determined, worried/angry).
- **AI-made art:** fine for concepts and drafts. Any AI image used in the final game must be painted over or redrawn to match this bible, and disclosed where a store requires it (see the Publishing Bible).

---

## 5. The house: the most important asset

Each house prefab has **one shared mesh** with **3 visual states** switched by `HouseManager`:

| State | Mesh / material | Light | VFX | Audio |
|---|---|---|---|---|
| **Undecided** | Windows dark, shutters half-open, ? pennant | None | Gentle chimney smoke | Faint radio static when you're within range |
| **Listening** (being influenced) | Windows flicker, ring meter shown on the ground | Flickering warm light | Music-note particles drifting toward the house | Your broadcast becomes clear inside the house |
| **Swayed** | Windows lit amber, porch lantern on, ✔ flag raised | Point light (baked or a fake emissive glow on Low) | A burst of leaflets and confetti, plus a lantern "ignite" flare | Cheer / bell sting |
| **Refused** | Shutters slam, ✖ pennant, house dims slightly | None | Little puff of dust | Shutter slam + a muttered line |

**End-of-level shot:** the camera pulls up and every swayed house's lantern is glowing across the map. This becomes the **share screenshot** and store screenshot.

---

## 6. Boats

### Player: "The Lantern" (LANTERN-7)
- A patched wooden fishing boat with mismatched planks, a **tall wire antenna**, a hanging lantern at the bow and a **party flag**.
- The antenna **pulses with light** in time with the influence pulse.
- **Upgrades are visible on the model** (Hybrid / RPG concepts):
  - Bigger engine housing
  - Extra fuel drums strapped on
  - Taller antenna with a dish
  - Dark "quiet" hull paint
  - Gadget racks
- **Cosmetic skins** (monetization/rewards): Pell's smuggler skiff, Mags's tugboat, a newspaper-printed hull, a captured Coast Guard cutter, a parade float, and others.

### Enemy: Coast Guard cutter
- A sleek grey steel hull, anchor emblem, red stripe, and a **searchlight on a turret**.
- **The searchlight cone is the real detection cone.** The player learns to read it.
- Alert icon above the boat: **?** in yellow, then **!** in red. The **seize meter** is a ring that fills around your boat when you are too close.
- Boss variant (Varro): larger, with two searchlights, a pennant and a unique siren.

---

## 7. VFX list
| Effect | Where | Mobile/web budget |
|---|---|---|
| Boat wake (trail + foam particles) | Player and patrols | ≤ 40 particles per boat |
| Influence pulse rings | Player antenna, every 1.2 s | 1 mesh, no particles |
| Leaflet / confetti burst | House swayed | 30 particles, plays once |
| Lantern ignite flare | House swayed | 1 flare sprite + light |
| Shutter dust puff | House refused | 10 particles |
| Speed boost streaks | Player with boost | Trail renderer |
| Fuel splash + glug | Fuel pickup | 15 particles |
| Searchlight sweep | Patrols | Mesh + shader, no particles |
| Siren light (red/blue) | Chasing patrols | Emissive flash |
| "SEIZED" stamp | Game over | UI animation |
| Chimney smoke, gulls, floating debris | Ambient | Low tier: off |
| Rain and fog | District 2/3 ambient | Low tier: fog only |

---

## 8. Camera
- A **3/4 top-down perspective** (about 55° pitch); the camera sits behind and above the boat and looks slightly ahead in the direction of travel.
- **Look-ahead:** the target point is offset in the direction of speed, so the player sees more of what is ahead.
- **Dynamic zoom:** pulls out slightly during chases and boosts, and pushes in during story beats.
- **Tilt-shift:** a light depth-of-field blur at the top and bottom of the screen (PC and High tier only) gives the miniature-model feel.
- **Aspect ratios:** design for 16:9, with safe layouts from 4:3 (tablets) to 21:9 (phones, ultrawide). Wider screens see more of the map sideways, never less vertically.
- Replace `CameraFollow` with a **Cinemachine** camera (Follow, look-ahead, damping). It is easier to tune and fixes the current `FixedUpdate` jitter.

---

## 9. Post-processing and quality tiers

| Setting | Low (old phones, weak web) | Medium (most phones, web default) | High (PC, flagship phones) |
|---|---|---|---|
| Render scale | 0.75 | 0.9–1.0 | 1.0 |
| Shadows | One cascade, hard, short distance | One cascade, soft | Two cascades, soft |
| Water | Flat colour + foam | Depth + foam | Depth + foam + waves + reflections (planar probe) |
| Outline | Off | Player + enemies only | All important objects |
| Bloom | Off | On (low) | On |
| Colour grading LUT | On (it's cheap) | On | On |
| Vignette | On | On | On |
| Depth of field (tilt-shift) | Off | Off | On |
| Ambient VFX | Off | Reduced | Full |
| Target FPS | 30 | 60 | 60 / uncapped |
| MSAA | Off | 2× | 4× |

- **Auto-detect** the tier on first launch (GPU and memory tier); the player can change it in Settings.
- **WebGL defaults to Medium** and drops to Low if the frame rate stays under 30 for 5 seconds.

---

## 10. UI art direction

### Style: "Propaganda print"
- **Paper:** off-white, slightly yellowed card with a subtle grain; drop shadows suggest stacked paper.
- **Typography:**
  - **Headlines:** a condensed, bold Art Deco or poster typeface (for example *Bebas Neue* or *League Gothic*, both under the OFL licence).
  - **Body / telegrams:** a typewriter face (for example *Special Elite* (Apache 2.0) or *Courier Prime* (OFL)).
  - **Numbers / HUD:** a clean condensed sans (for example *Oswald*, OFL).
  - Check every font's licence. All the examples above allow commercial use.
- **Stamps:** "SEIZED", "POLLS CLOSED", "DISTRICT WON" and "★★★" hit the screen as rubber stamps with a thud and a slight rotation.
- **Briefings** arrive as **telegrams** typed out letter by letter with a typewriter sound, signed by Amos.
- **Buttons:** chunky printed tickets or badges; they press down with a small squash animation.

### HUD layout (landscape)
```
┌───────────────────────────────────────────────────────────┐
│ [⏸]  ⏱ POLLS CLOSE 03:42        VOTES ▓▓▓▓▓░░░ 6/10   [≡]│
│                                                           │
│                                                           │
│                     ( 3D game view )                      │
│                                                           │
│  ⛽ ▓▓▓▓▓░                                    COMBO ×3     │
│ (  joystick  )                        [MSG]  [G1]  [G2]  │
└───────────────────────────────────────────────────────────┘
```
- Every HUD element sits inside the **safe area** (reuse `ClampUIWithinSafeArea`, but update it only when the screen size changes).
- Touch buttons are **at least 9 mm** (about 64 px at 1080p) with an 8 px gap.
- On PC/web with a keyboard, the touch controls **hide** and key hints appear instead (`[Q]`, `[Space]`).

### Screens to design
Splash → Title (Lighthouse diorama) → District map → Mission briefing (telegram) → HUD → Pause → Results (stamps + stars + rewards) → Workshop (upgrades) → Skins → Settings (graphics, audio, controls, language, accessibility) → Story panel viewer → Endings → Credits. On mobile and web also: ad consent, the "rewarded ad" offer and the shop.

---

## 11. Branding and marketing art
| Asset | Spec | Notes |
|---|---|---|
| Logo | SVG + 4096 px PNG | "SIGNAL STATE" in poster type with radio waves coming out of the A; subtitle "VOTE WARS" |
| App icon | 1024×1024 master | The Lantern boat's antenna sending amber waves on a navy background. No text. Must read clearly at 48 px |
| Key art | 3840×2160 | Night harbour: the player boat with lit lanterns behind it, a Coast Guard searchlight sweeping toward it |
| Store screenshots | Taken in-game on the High tier, with a poster-style caption banner | See the per-platform sizes in the Publishing Bible |
| Trailer | 30–60 s, 1080p/60 | Order: hook (searchlight near-miss) → sway montage → lanterns lighting up the map → logo |

---

## 12. Audio direction (paired with the visuals)
- **Music:** 1940s swing / big band and radio-jazz instruments (clarinet, upright bass, brushed drums); tension layers come in during chases (adaptive stems).
  - District 1 is light accordion swing; District 2 has brass and industrial percussion; District 3 is a noir saxophone theme.
- **Your broadcast** sounds as if it comes through an old radio: band-pass filtered, with crackle.
- **SFX:**
  - wooden boat creaks
  - a puttering diesel engine
  - teletype / typewriter UI sounds
  - rubber-stamp thuds
  - sirens and foghorns
  - gulls
- **Voice:** the current ElevenLabs voice clips, regenerated in a 1940s radio-announcer style and run through the same old-radio filter.

---

## 13. Overhaul production plan
1. **Style test scene (1 week):** one island chunk, 3 houses (all states), player boat, one patrol, water shader, lighting and HUD mock-up. Test on: a mid-range Android phone, the WebGL build in Chrome, and PC. **Lock the look here before mass production.**
2. **Palette conversion (1 week):** move all existing models onto `M_Palette_Lit`; delete unused materials and textures.
3. **Hero assets (1–2 weeks):** player boat with upgrade parts, Coast Guard cutter and boss, 6–8 house variants × 3 states, the Lighthouse hub.
4. **District dressing (1 week per district):** palette, lighting and LUT, props, ambient VFX.
5. **UI pass (1–2 weeks):** all screens, fonts, stamps, telegrams, icons.
6. **Marketing art (1 week):** logo, icon, key art, screenshots, trailer.

**Total:** about 6–8 weeks of art time, overlapping with the code milestones in each concept GDD.
