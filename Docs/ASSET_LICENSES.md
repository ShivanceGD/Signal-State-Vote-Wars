# Asset licence register

> **Rule:** no asset ships unless this file records its source and a licence that allows commercial use in a game (Production Roadmap, Phase F; Publishing Bible §6). Add a row **before** importing anything new.
> Audit of 2026-12-17. "Used" = referenced by one of the four build scenes (MainMenu, Level 1–3), checked through the Unity AssetDatabase.

**Status key:** ✅ cleared · 🟡 probably fine, proof needed · 🔴 unknown, find the source or replace · ⛔ cannot ship, remove or replace

## Register
| Asset | Path | Used | Source (best guess) | Status | Action |
|---|---|---|---|---|---|
| Cinemachine 3.1.8 | `Packages/manifest.json` (com.unity.cinemachine) | Yes (P1 camera) | Unity registry package | ✅ | Unity Companion License; no credit needed |
| Ink Unity Integration 2.0.0 (ink runtime) | `Packages/manifest.json` (git, pinned commit 73cc147) | Yes (P1 dialogue) | github.com/inkle/ink-unity-integration | ✅ | MIT: include the licence text in third-party notices / credits |
| TextMesh Pro + LiberationSans font | `Assets/TextMesh Pro/` (Resources, Fonts, Shaders) | Yes | Unity package; LiberationSans is SIL Open Font License | ✅ | Credit the OFL font in the credits |
| Low Poly Tree Pack | `Assets/BrokenVector/` | Yes | Unity Asset Store (Broken Vector; the README says "purchased") | 🟡 | Asset Store EULA allows use in games. Keep proof: the user's Asset Store "My Assets" entry or invoice |
| Low Poly Medieval Props Lite | `Assets/LowPolyMedievalPropsLite/` | Yes (6 props) | Unity Asset Store (likely free) | 🟡 | Same as above |
| Farm house | `Assets/Assets/Houses/farm-house/` | Yes | Looks like a Sketchfab download | 🔴 | Find the Sketchfab page: CC BY = credit required; CC BY-NC or "Editorial" = **cannot ship** |
| Low poly houses pack (10 houses) | `Assets/Assets/Houses/low-poly-houses-pack/` | Yes | Looks like a Sketchfab download | 🔴 | Same as above |
| **Aircraft carrier, Ka-27, Su-33, AK-630, Kashtan** | `Assets/textures/` (`yns_kuz.FBX` + ~40 textures and materials, 47 MB) | **Yes** | Unknown free model of a **real Russian warship with weapon systems** | ⛔ | Breaks the **no-weapons** and **fictional-world** rules and has no licence. **Replace** in P0 (the regime's ships are designed fresh: Art Bible §9) |
| Player boat, enemy boat, ripples, trail | `Assets/Assets/Player/`, `Assets/Assets/Enemy/` | Yes | Unknown: made by the jam team? | 🔴 | **User to confirm.** If made by the team ✅; otherwise find the source |
| Barrel, rings, environment base, water | `Assets/Assets/Barrel/`, `Rings/`, `Level Assets/` | Yes | Unknown | 🔴 | **User to confirm** |
| Menu background, menu panel | `Assets/Assets/Background/` | Yes | Unknown | 🔴 | **User to confirm**, or replace with the new UI (Art Bible §10) |
| Font "Battlesbridge **Demo**" | `Assets/Assets/Fonts/BattlesbridgeDemo-AL126.*` | Yes | Free font site; **demo fonts are usually personal-use only** | ⛔ | **Replace** with a commercially licensed font |
| Font "Treasuremap" | `Assets/Assets/Fonts/Treasuremap-Ea1vj.*` | Yes | Free font site (the "-Ea1vj" suffix is typical of FontSpace) | 🔴 | Check its FontSpace licence, or replace |
| Sound effects (menu music, sea, birds, patrol alert) | `Assets/Assets/Sound Effects/*.mp3` (4 files) | Yes | Unknown (possibly AI music tools: Publishing Bible §6) | 🔴 | **User to confirm** the source and plan terms |
| ElevenLabs voice clips | `Assets/ElevenLabs_*.mp3` (4, 2 used) | Yes | ElevenLabs text-to-speech | 🔴 | Commercial use depends on the plan used when generated (free plans are typically non-commercial). The final game uses human actors (GDD): **replace** |
| **Election clip-art** | `Assets/png-clipart-voting-election-united-states-…png` | **Yes** | Clip-art website | ⛔ | No licence, and it shows **real US election** imagery (breaks the fictional-world rule). **Replace** |
| Background-removed images | `Assets/image (1).png`, `image (2).png`, `image-removebg-preview (4).png`, `images-removebg-preview.png`, `Assets/Scenes/Level 2/image-removebg-preview (5).png` | Yes | Unknown downloads run through remove.bg | 🔴 | Find the sources, or replace |
| MCP for Unity | `Packages/com.coplaydev.unity-mcp/` | Editor only (not shipped) | CoplayDev, MIT licence (`LICENSE.md`) | ✅ | — |
| Music and sound effects (AI-generated, Ludo Pro plan, 2026-12-18) | `Assets/_Game/Audio/Music/`, `Assets/_Game/Audio/SFX/`, `Assets/_Game/Audio/Ambience/` | Yes (P1 slice) | Ludo audio generator (ludo.ai); prompts in `Tools/audio/` | ✅ AI | Ludo ToS: nonexclusive worldwide licence for commercial games, no attribution. **Must be declared in the Steam AI content disclosure** (Publishing Bible §6). Original prompts; no real songs, anthems or "in the style of" a named artist |
| Character voices (AI-designed voices, Ludo Pro plan, 2026-12-18) | `Assets/_Game/Audio/VO/` (`VO_*`) | Yes | Ludo voice design + speech; voices designed from text descriptions, no cloning of real people; records in `Tools/audio/` | ✅ AI | Ludo ToS: commercial licence, no attribution. Shipping by decision 2026-12-18 (AUDIO_DIRECTION §12). **Must be declared in the Steam AI content disclosure** (Publishing Bible §6) |
| Art reference images | `Docs/ArtRefs/` | Not in Unity | AI-generated (Ludo) | Reference only | **Never ship** or use on the store page |

## Removed (2026-12-17, unused by any scene or prefab; moved to the Recycle Bin, still in git history)
TextMesh Pro *Examples & Extras*; the Unity template readme (`TutorialInfo/`, `Readme.asset`); the old stone, street and suburban shabby house packs; 3 WhatsApp audio clips; the Medieval Props Lite demo scenes. 362 files including `.meta`.

## Summary
- **Cleared:** TextMesh Pro and its font, the MCP package.
- **Proof needed (likely fine):** the two Unity Asset Store packs.
- **Cannot ship (5):**
  - the aircraft carrier set;
  - the demo font;
  - the US election clip-art;
  - the ElevenLabs clips (unless a commercial plan is proven; they're being replaced anyway);
  - any Sketchfab model whose licence turns out to be non-commercial.
- **Unknown (needs the user):** the boats, barrel, rings, environment, menu art, sound effects and the remove.bg images.
- The rebuilt game replaces nearly all jam art anyway (Art Bible). The safe plan is:
  - ~~delete the unused clutter~~ (done 2026-12-17);
  - replace the **used** problem assets as the jam levels are rebuilt in P0;
  - keep this register current.
