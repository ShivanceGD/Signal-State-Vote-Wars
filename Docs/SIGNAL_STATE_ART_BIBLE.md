# SIGNAL STATE — Art Bible

**Official art direction: Clear-Line Noir with Returning Colour** · Version 1.0 · decided 2026-12-17

> The visual rules for the whole game. Every artist, technical artist and level designer works from this document.
> - **Reference images:** [ArtRefs/index.html](ArtRefs/index.html) (the two "Recommended" images are the target; they are AI concept images for direction only, never shipped).
> - **Why this style was chosen:** [ART_STYLE_OPTIONS.md](ART_STYLE_OPTIONS.md).
> - **Game terms** (Support, Fear, Heat, constituency…) are explained in the [Bible glossary](SIGNAL_STATE_BIBLE.md#part-9--glossary-az).
> - Engine: **Unity 6, URP**. The game is **fully 3D**.

---

## 1. The style in one line
> **"A clear-line comic album in which colour is a vote."**

The Halvern Isles are drawn like a mid-century European adventure comic: even ink outlines, flat colour, simple confident shapes. The world starts **almost colourless**. Colour returns to each home, street and island **as its people find their voice**. By day it is calm and clear; at night it becomes **film noir**: deep navy, warm windows, hard white searchlights.

## 2. Pillars
1. **Colour is a vote.** Saturation is gameplay information. A player must be able to read a town's mood in 3 seconds without opening a menu.
2. **Ink makes it readable.** Every object has a clean outline and a clear silhouette, at 1280×800 on a Steam Deck and at 4K.
3. **Day is hope, night is danger.** Daylight is flat and friendly; night carries the menace (patrols, curfews, interrogations).
4. **The Lantern is always in colour.** The boat carries the voice, so it is never grey.
5. **The regime has no colour of its own.** Only steel grey and signal red, and its light takes colour away.
6. **Never colour alone.** Every colour signal is backed by a shape: lanterns, shutters, flowers, icons (accessibility, §12).

---

## 3. Palette
### 3.1 Core
| Name | Hex | Use |
|---|---|---|
| Paper | `#F7F1E1` | Day sky, UI paper, highlights |
| Ink | `#1E1E24` | All outlines, text, deepest shadow |
| Lantern Amber | `#F0A030` | Lantern Party, lit windows, porch lanterns, the boat's lantern |
| Window Glow | `#F5B556` | Emissive windows at night |
| Sea Blue | `#4B86B4` | Day sea |
| Night Navy | `#1B2638` | Night sky and sea |
| Roof Red | `#C8553D` | Won homes: roofs |
| Door Blue | `#2F6DB5` | Won homes: painted doors |
| Leaf Green | `#6FA247` | Won homes: gardens, window boxes |
| Olive | `#7C8B4A` | Hills, grass (scaled by town saturation) |

### 3.2 The grey world (before colour returns)
| Name | Hex | Use |
|---|---|---|
| Ash Blue | `#8A94A0` | Grey walls and roofs |
| Slate | `#4F5A66` | Grey shadows, grey sea near regime ports |
| Washed Cream | `#D9D4C8` | Grey paper, grey sky |

### 3.3 The regime (never changes)
| Name | Hex | Use |
|---|---|---|
| Steel | `#5B6670` | Coast Guard boats, uniforms, towers |
| Signal Red | `#C2392B` | Iron Tide flags, stripes, alarm lights |
| Searchlight White | `#F3F1E7` | Searchlight cones (no outline, pure light) |

### 3.4 Chorus accents
One accent each, used on costume and their duel's set: the Whisper **tea green** `#8FAF8A` · the Echo **mirror silver** `#C9CED6` · the Censor **black** `#121214` · the Static **pale white** `#E8ECEF` · the Anthem **gold** `#C9A24A`. Marr wears a **faded amber** scarf `#C98F45`: a hint that she was once a Lantern.

---

## 4. Returning Colour (the signature system)
### 4.1 Rules
Each household gets a **Saturation** value from 0 (grey) to 1 (full colour), driven by the opinion simulation:
- **Support** sets the base: Support −20 or lower → **0.15** (nearly grey); Support **+30 or higher** (lantern lit) → **1.0**; linear in between.
- **Fear** caps it: Fear above **60** (shutters closed) → maximum **0.5**, however much the home agrees with you. Afraid homes stay muted.
- **Changes are animated:** colour flows in over about 2 seconds from the door outwards (door → window boxes → walls → roof), so the player sees each win happen.
- **Shared spaces** (streets, quays, gardens, boats in harbour, hills) take the **average** of the nearest 6 homes.
- **Constituencies** won on Count Night lock to full colour; lost ones lock to grey (the Count Night map, GDD §13.5).

### 4.2 What colour adds (detail that appears with it)
| Saturation | What the player sees |
|---|---|
| 0–0.25 | Bare walls, closed or plain shutters, no decoration, faded paint |
| 0.25–0.5 | Window boxes appear (grey-green), a few laundry lines |
| 0.5–0.75 | Painted doors, flowers, children's chalk drawings on walls |
| 0.75–1.0 | Full colour, porch lantern lit, bunting, lantern graffiti, open shutters, music from windows |

### 4.3 The regime takes colour away
- A **searchlight** passing over a home drops its saturation by 50% for 1.5 seconds (a cold pulse), then it recovers.
- **Arrests, curfews and Register Purges** show as colour draining from a street over one night.
- **Regime buildings** (Coast Guard posts, the prison, the State Radio Tower) are always Steel and Signal Red, never affected.

---

## 5. Shapes, outlines and shading
| Element | Rule |
|---|---|
| **Outlines** | Ink `#1E1E24`. Characters and boats: inverted-hull outlines, 2 px at 1080p. Buildings and terrain: screen-space edge detection. Outlines **thin with distance** and **fade into fog**, never disappearing completely within 150 m |
| **Shading** | Toon ramp with **2 light steps + 1 shadow**; hard edges; a soft rim light on characters and the boat only |
| **Textures** | No photo textures. Flat colour from one **shared palette texture** plus a few hand-drawn detail decals (planks, bricks, nets) in ink lines |
| **Shapes** | Simple and slightly exaggerated: tall antennas, chunky boats, crooked chimneys, big windows. Silhouettes must read from above |
| **Water** | Flat toon sea: two tones + ink-line wave crests and foam edges; Gerstner waves for storms; reflections only of lights (windows, lanterns, searchlights) |
| **Sky** | Flat painted gradients are forbidden: skies use 3 flat bands + ink-outlined clouds |

---

## 6. Lighting: day and night
| Time | Look |
|---|---|
| **Dawn** (06:00–08:00) | Pale paper sky, long soft shadows, fishing fleet silhouettes; fog banks with ink-outlined edges |
| **Day** (08:00–18:00) | Flat, clear, friendly; crisp cast shadows; colour reads best here |
| **Dusk** (18:00–21:00) | Amber sky band, windows begin to glow, first lanterns light |
| **Night** (21:00+, curfew) | **Film noir:** Night Navy sky and sea, almost no ambient light; warm Window Glow pools; **volumetric searchlight cones** in Searchlight White; long hard shadows; rain streaks as ink lines |
| **Storm** | Desaturated by 20%, lightning flashes flatten the image to Ink and Paper for 2 frames |
| **Interiors** (interrogation, cells, War Room) | One hard key light (a lamp, a barred window), deep shadow, steam and smoke as flat shapes |

**Performance rule:** lanterns and windows are emissive materials at a distance; real lights only within 40 m of the camera. About 600 lanterns must be possible on screen.

---

## 7. The Lantern (the boat)
- **Always in full colour**, whatever the surrounding saturation.
- **Refits change it visibly** (GDD §7.5):
  | Stage | Look |
  |---|---|
  | The *Marigold* | Faded paint (the only time the boat is muted, saturation 0.6), patched hull, transmitter in a crate, thin whip antenna |
  | Refit I: the Lantern | Tall antenna mast, wheelhouse studio, amber bow lantern, the new name hand-painted |
  | Refit II: the Dockyard Refit | Reinforced hull, bigger engine housing, cargo hatch, union-red trim |
  | Refit III: the Last Transmitter | Brass fittings, directional antenna array; the brightest object on the sea |
- **Every module level** adds a visible part (GDD §7.6). Upgrades are drawn in the same ink style, newer wood slightly lighter.
- **Cosmetics and gifts** are small spots of colour from the towns you won; scratches and patches are ink-line decals that never reset.
- **Broadcasting:** amber **radio-wave rings** spread from the antenna across the water (flat rings with ink edges); range shown by how far they travel; Clarity shown by ring sharpness.

---

## 8. People
- **Proportions:** slightly stylised (heads about 1/6.5 of height), big readable hands (hands on the radio dial are a recurring close-up).
- **Faces:** simple features, strong eyebrows, expressive mouths (lip movement matters: this is a game about voice).
- **Grey and colour apply to people too:** islanders in grey towns wear washed-out clothes; as their home's colour returns, so does theirs.
- **Wren:** gender-neutral design; navy pea coat, amber scarf, radio headphones around the neck; changes over time (stubble after custody, tired eyes, a hoarse posture).
- **Regime:** Steel uniforms with Signal Red stripes; caps hide eyes; no individual colour.
- **Companions:** each has one signature colour object (Amos's amber cardigan, Pell's red cap, Lena's green ink-stained fingers, Mags's blue overalls, Tobias's scarf like Wren's, Varro's steel coat with a single amber button after she defects).

---

## 9. Regime and danger
| Element | Look |
|---|---|
| Patrol boats | Steel hull, Signal Red stripe, searchlight mounted high; state icons (? ! …) drawn as ink speech-balloon symbols |
| Searchlights | Pure light: Searchlight White volumetric cone with **no outline**; the only un-inked object in the game |
| DF boats | Steel with a rotating loop antenna; faint grey "listening" rings (the opposite of the Lantern's amber rings) |
| Mines | Black spheres with ink spikes; visible only within 15 m or when Pell marks them |
| Prison, towers | Hard straight lines, Steel and Signal Red, flat grey sky behind |

---

## 10. UI and story panels
- **UI is printed paper:** Paper backgrounds, Ink type, Lantern Amber for the player's side, Signal Red for the regime. Telegrams, newspaper pages, ration cards, rubber stamps.
- **Typography:** a condensed 1940s poster face for titles; a typewriter face for documents and the Ship's Log; a clean readable sans for all gameplay numbers (all fonts licensed for commercial use, Publishing Bible §6).
- **The Broadcast Composer** is a radio desk drawn in clear-line: physical cards, dials, a VU meter needle.
- **Story panels and epilogue slides:** comic panels in the same style as the 3D world (rendered from the game camera and inked, or painted over renders), with speech balloons for barks.
- **Episode title cards:** big poster type over a frozen frame, like a comic chapter opener.

---

## 11. Effects (VFX)
All effects are flat shapes with ink edges, never soft glows:
- **Radio waves:** amber rings (player), grey rings (regime DF and jamming).
- **Jamming / static:** ink scribble noise over the image edges.
- **Fog:** layered flat sheets with ink-outlined tops.
- **Smoke and steam:** flat curls (tea steam matters in the Tea Duel).
- **Lantern lighting:** a quick amber "pop" and a small ink sparkle; the moment the player is rewarded for.
- **Colour returning:** paint-flow effect from the door outwards (§4.1).

---

## 12. Readability and accessibility
- **The 3-second test:** a new player must be able to point out supportive, undecided and afraid homes in 3 seconds on a Steam Deck screenshot.
- **Shape backups:** support = lit lantern + open shutters + flowers; undecided = no lantern; afraid = closed shutters. These read in greyscale.
- **Colour-blind options:** deuteranopia/protanopia/tritanopia palettes swap Lantern Amber and Signal Red for safe pairs; a **pattern mode** adds small ink symbols to doors.
- **Outline thickness slider** (0.5× to 2×) and a **high-contrast night** option.
- **Minimum UI text size:** 18 px at 1080p.

---

## 13. Technical art (Unity 6 URP)
| System | Implementation |
|---|---|
| Toon shader | Shader Graph: 3-step ramp, rim light, palette texture lookup, `_Saturation` property |
| Outlines | Inverted hull (characters, boats, props) + screen-space edge-detection renderer feature (architecture, terrain) |
| Returning Colour | `MaterialPropertyBlock` per house with `_Saturation`, written by `OpinionSim` each night and animated by a `ColourFlow` component; area props sample a low-res **saturation map** of the district |
| Searchlight drain | Searchlight writes into the saturation map at runtime (−50%, 1.5 s recovery) |
| Night | Volumetric cone meshes + shader; emissive windows; light budget of 16 real lights near the camera |
| Water | Toon water shader with ink foam edges; Gerstner displacement for storms |
| Performance targets | 60 fps at 1080p on a GTX 1060-class GPU; 30+ fps on Steam Deck (low tier: outlines on buildings off beyond 80 m, 8 real lights) |
| Jam assets | Houses, trees and props are re-coloured to the palette, given outlines and a `_Saturation` property; water and sky are replaced |

---

## 14. Do and don't
| Do | Don't |
|---|---|
| Outline every object in Ink | Leave soft, outline-less objects (except searchlights) |
| Use flat colour from the palette | Use photo textures or gradients |
| Make grey towns beautiful in their own way (fog, texture, shape) | Make grey towns ugly or dead: the player must want to visit them |
| Tie every colour change to a simulation reason | Add colour for decoration where nobody has found their voice |
| Keep the Lantern always in colour | Ever grey out the boat (except the faded *Marigold*) |
| Keep the regime Steel and Red only | Give the regime warm colours or amber |
| Show danger with light and shadow | Show violence, blood or weapons |
| Keep the world fictional | Copy real flags, uniforms, insignia or real places |

---

## 15. Production checklist (style test, GDD P0)
Build the style test scene from [ART_STYLE_OPTIONS.md §7](ART_STYLE_OPTIONS.md) in this style and approve it before full production:
- [ ] Toon shader + palette texture + `_Saturation`
- [ ] Outline pass (inverted hull + edge detection), distance and fog fade
- [ ] 3 houses at saturation 0.15 / 0.5 / 1.0 with the §4.2 detail stages
- [ ] Colour-flow animation on one house
- [ ] The Lantern at Refit I, with radio-wave rings
- [ ] A patrol boat with a volumetric searchlight that drains colour
- [ ] Day, dusk and night lighting
- [ ] HUD mock-up and one comic story panel
- [ ] Passes the 3-second test and the performance targets
