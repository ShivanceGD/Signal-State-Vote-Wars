# SIGNAL STATE — Art Style Options

> ✅ **DECIDED (2026-12-17): the recommended style, Clear-Line Noir with Returning Colour (§6).** The rules are in the [Art Bible](SIGNAL_STATE_ART_BIBLE.md). This document is kept as the record of the options considered.

> Five possible art directions for the game. **All of them stay fully 3D** (Unity 6, URP). Pick one, or the recommended blend (§6), then build the **style test scene** (§7) before producing any real assets.
> **Reference images:** open [ArtRefs/index.html](ArtRefs/index.html) to see the same scene in every style (AI concept images for choosing only, not final art).
> Terms used here (Support, Lantern, Heat, constituency…) are explained in the [Bible glossary](SIGNAL_STATE_BIBLE.md#part-9--glossary-az).

---

## What any style must do for this game
1. **Show the election on the map.** The player must see, at a glance, which homes support Lantern (a lit lantern), which are afraid (closed shutters) and which are undecided.
2. **Make the voice visible.** Broadcasts, radio waves and the Lantern's antenna need a clear visual language.
3. **Feel like 1948 without being grey and boring.** Warm, human and a little magical, with real menace at night.
4. **Read at 1280×800 on a Steam Deck** and at 4K on a desktop.
5. **Look different from every other game in a single Steam screenshot.**
6. **Be achievable** by a small team (1–2 artists), reusing what the jam project already has where possible.

---

## Option A: "Poster Diorama"
*The current Art Bible direction.*

**In one line:** a hand-painted tabletop miniature of the Isles, with a 1940s propaganda-poster UI on top.

| | |
|---|---|
| **3D look** | Chunky low-poly models, one shared palette texture, soft shadows, a slight tilt-shift blur so the world looks like a model village |
| **Lighting** | Warm and soft by day; lantern glow at night |
| **UI** | Printed paper, poster typefaces, rubber stamps, telegrams |
| **Palette** | Cream `#EDE3CF` · Amber `#F2A33A` · Sea teal `#3E8E8C` · Grass `#8DAA5B` · Steel `#5B6670` · Signal red `#D33B2C` |
| **Art inspirations** | 1940s travel and propaganda posters, model railway dioramas |
| **Strengths** | Cheapest; very readable; the jam's low-poly assets can be converted; runs well everywhere |
| **Risks** | "Cosy low-poly" is a crowded look on Steam; may feel too cute for interrogations and prisons |
| **Cost** | ★☆☆ low |
| **Award-calibre distinctiveness** | ★★☆ |

---

## Option B: "Painted Noir"
**In one line:** a painterly 3D world where every scene looks like an oil painting, lit like a 1940s film noir.

| | |
|---|---|
| **3D look** | Stylised models with **hand-painted textures** (visible brush strokes), softened edges, painted skies |
| **Lighting** | **Strong contrast:** warm windows against deep blue night, volumetric searchlights cutting through fog and rain, long shadows. Day is golden and calm; night is where the drama lives |
| **UI** | Typewritten pages, film-title cards, grainy photographs |
| **Palette** | Night navy `#1B2638` · Window amber `#F5B556` · Fog grey-blue `#7F8FA6` · Brick `#8E4A3A` · Searchlight white `#F3F1E7` · Signal red `#C2392B` |
| **Art inspirations** | Mid-century realist paintings of lonely lit windows at night; film-noir cinematography; harbour paintings |
| **Strengths** | The most cinematic and emotional; ideal for the frame story, interrogations and Count Night; very strong trailers and screenshots |
| **Risks** | The most expensive (every texture painted); dark scenes can hurt readability; harder on the Steam Deck |
| **Cost** | ★★★ high |
| **Award-calibre distinctiveness** | ★★★ |

---

## Option C: "Clear-Line"
**In one line:** the 3D world drawn like a European comic album: clean ink outlines, flat colours, no texture noise.

| | |
|---|---|
| **3D look** | **Toon shading** (2–3 flat light steps), **even ink outlines** on every object, flat colour fills, simple shapes |
| **Lighting** | Flat by day with crisp cast shadows; at night, flat dark colours with glowing lanterns and outlined searchlight cones |
| **UI** | Comic speech balloons for barks, panel borders for cutscenes, hand-lettered titles |
| **Palette** | Paper white `#F7F1E1` · Ink `#1E1E24` · Amber `#F0A030` · Sea blue `#4B86B4` · Roof red `#C8553D` · Olive `#7C8B4A` |
| **Art inspirations** | Mid-century European adventure comics ("ligne claire"), travel-poster illustration |
| **Strengths** | **The most readable style** (perfect for the opinion simulation and the Steam Deck); cheap textures; story panels and 3D world share one look; ages well |
| **Risks** | Outlines need careful tuning in fog and at distance; can feel light-hearted if the night lighting isn't dramatic |
| **Cost** | ★★☆ medium |
| **Award-calibre distinctiveness** | ★★☆ (★★★ with the colour system in §5) |

---

## Option D: "Woodcut Print"
**In one line:** the whole 3D world rendered like a carved print: hatched shadows, paper grain, only a few inks.

| | |
|---|---|
| **3D look** | A **printmaking shader:** shadows made of cross-hatched lines, a visible paper texture, slight misalignment between colour layers (like a cheap printing press) |
| **Lighting** | Light shown as paper showing through; darkness as dense hatching |
| **UI** | Printed leaflets and newspaper layouts; everything looks like it came off Lantern Radio's own press |
| **Palette** (limited inks) | Paper `#EFE6D2` · Black ink `#22201C` · Lantern amber `#E8962E` · Regime red `#B8322A` (+ one blue `#3D5A80` for the sea) |
| **Art inspirations** | Woodcut and linocut prints, 1940s pamphlets and leaflets |
| **Strengths** | Extremely distinctive; ties the art to the theme (printing, leaflets, propaganda) |
| **Risks** | Hardest to read in motion (hatching shimmers); custom shaders need a technical artist; can tire the eyes over 25 hours |
| **Cost** | ★★★ high (shader R&D) |
| **Award-calibre distinctiveness** | ★★★ |

---

## Option E: "Returning Colour"
*A system that can be layered on top of A, B or C.*

**In one line:** the Isles start **almost colourless**, and **colour returns to each place as its people find their voice.**

| | |
|---|---|
| **How it works** | Every household's **Support** and **Fear** drive a colour-saturation value. Regime-dominated towns are grey-blue and washed out; as Support rises, colour flows back: painted doors, flowers in window boxes, laundry lines, warm windows, then the lantern. Fearful homes stay grey even if they agree with you |
| **At the end** | On Count Night the map shows the result **in colour**: the islands you won are vivid, the ones you lost stay grey |
| **The regime** | Always grey steel and red; its searchlights literally wash colour out where they sweep (a short desaturation pulse) |
| **Palette** | Start: Grey-blue `#8A94A0` · Slate `#4F5A66` · Washed cream `#D9D4C8` → Won: Amber `#F2A33A` · Door blue `#2F6DB5` · Window-box red `#D0473B` · Leaf green `#6FA247` |
| **Strengths** | **The art itself shows the election.** A unique selling point a player understands from one screenshot; strong theme fit (finding your voice brings the world back to life) |
| **Risks** | Needs per-house colour control (a material property block per house: cheap); grey areas must still be readable and pretty |
| **Cost** | ★☆☆ extra on top of the base style |
| **Award-calibre distinctiveness** | ★★★ |

---

## Comparison
| | A Poster Diorama | B Painted Noir | C Clear-Line | D Woodcut | E Returning Colour (add-on) |
|---|---|---|---|---|---|
| Readability (Deck, opinion map) | ★★★ | ★★☆ | ★★★ | ★☆☆ | ★★★ |
| Emotional range (cosy ↔ menace) | ★★☆ | ★★★ | ★★☆ | ★★☆ | ★★★ |
| Distinctiveness on Steam | ★★☆ | ★★★ | ★★☆ | ★★★ | ★★★ |
| Cost for a small team | ★★★ (cheap) | ★☆☆ | ★★☆ | ★☆☆ | ★★★ |
| Reuses jam assets | ★★★ | ★☆☆ | ★★☆ | ★☆☆ | — |
| Fits the theme | ★★☆ | ★★★ | ★★☆ | ★★★ | ★★★ |

---

## 6. Recommendation: **"Clear-Line Noir with Returning Colour"** (C + E, with B's night lighting)
- **Base:** Clear-Line (C), for readability, a reasonable cost, and one shared look between the 3D world and the comic story panels.
- **Signature:** Returning Colour (E). The world gains colour as people find their voice, so the art shows the election.
- **Night:** borrow Painted Noir's (B) lighting. Deep navy nights, volumetric searchlights, warm windows. That gives the interrogations, prison and Count Night their menace.
- **Why this combination:**
  1. Every screenshot explains the game: grey islands slowly turning to colour, lit by lanterns.
  2. It is readable on a Steam Deck and in the opinion lens.
  3. It is achievable by 1–2 artists with a technical-art pass.
  4. It suits both the warm, funny moments and the dark ones.
- **The one-line pitch for artists:** *"A clear-line comic album in which colour is a vote."*

### What it means for the boat (the Lantern)
- The boat is **always in colour**, because it carries the voice: amber lantern, painted hull, coloured flags.
- Each refit adds colour and detail. The *Marigold* starts faded; by Refit III the Lantern is the brightest thing on the sea.
- Islanders' gifts in the cabin are small spots of colour from the towns you won.

### What it means for the regime
- Steel grey and signal red; hard, straight shapes; no outlines on searchlight beams (pure light).
- The Chorus each have one colour accent: the Whisper (tea green), the Echo (mirror silver), the Censor (black), the Static (pale white), the Anthem (gold). Marr wears a faded amber scarf, a hint that she was once a Lantern.

---

## 7. How to choose: the style test
Build the **same small test scene** in the two finalist styles (one week each):
- One island chunk with 3 houses (undecided, swayed, afraid)
- The Lantern at Refit I
- One patrol boat with a searchlight
- Day and night lighting
- A 10-second broadcast moment
- The HUD and one comic story panel

**Judge with five questions:**
1. Can a new player say which houses support Lantern in 3 seconds?
2. Does the night feel dangerous?
3. Would this screenshot stand out on a Steam page?
4. Does it run at 60 fps on a mid-range PC and 30 fps on a Steam Deck?
5. Can the team produce 640 houses, 14 towns and 4 districts in this style?

---

## 8. Production notes (for the recommended style)
| Item | Approach |
|---|---|
| Toon shading | URP Shader Graph: 3-step light ramp, rim light, palette texture |
| Outlines | Inverted-hull outlines for characters and boats; a screen-space edge-detection pass for buildings and terrain; thinner with distance and fog |
| Returning Colour | Each house has a material property block with a `Saturation` value driven by `OpinionSim` (Support, Fear); the terrain and props around a town blend from that town's average |
| Night | Volumetric light cones for searchlights (a cheap mesh + shader); additive glow for windows and lanterns; fog |
| Story panels | Painted in the same clear-line style, so cutscene panels and the 3D world match |
| Reusing the jam assets | Houses, trees and props are re-coloured to the palette and given outlines. The water needs a new toon water shader |
| Performance | One shared palette material = few draw calls; lanterns use emission instead of real lights at a distance (real lights only near the camera) |
