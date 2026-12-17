# SIGNAL STATE — Production Roadmap

**From today's jam prototype to a deploy-ready Steam release.** Version 1.0 · 2026-12-17

> - **What to build:** [GDD](SIGNAL_STATE_GDD.md) · **What it means:** [Bible](SIGNAL_STATE_BIBLE.md) · **How it looks:** [Art Bible](SIGNAL_STATE_ART_BIBLE.md) · **Store and legal:** [Publishing Bible](GDD/00_Publishing_Bible.md)
> - This document expands GDD §21 into concrete phases. Each phase has a **goal**, the **work** by discipline, **deliverables**, and an **exit gate**: a checklist that must pass before the next phase starts.
> - **Team assumption:** you plus a core team of 3–4, with contractors (voice, music, QA, localization). **Solo:** roughly double each duration, or apply the GDD §21 cut list.
> - **Every scene is built in the Unity Editor and saved, never generated at runtime** (AGENTS.md §6). This applies to every phase below.

---

## Overview
| # | Phase | Duration | Version | Ends with |
|---|---|---|---|---|
| **F** | Foundation | 3–5 weeks | 0.0.x | A clean repo that builds a Windows .exe; legal cleanup; workflow ready |
| **P0** | Pre-production | 3–4 months | 0.1 | The core loop is fun for 30 minutes in grey-box; art style approved |
| **P1** | Vertical slice | 6–7 months | 0.2 | Prologue + Act I at final quality: the demo and the pitch |
| **P2** | Funding and announce | overlaps the end of P1 (2–3 months) | — | Money secured (or scope cut); Steam page live |
| **P3** | Production | 14–17 months | 0.3 → 0.7 | Acts II–IV, Election Day, Count Night, all endings: **Alpha** |
| **P4** | Alpha → Beta → Release Candidate | 5–6 months | 0.8 → 1.0 RC | Content complete, localized, optimized, QA'd, Steam Deck Verified |
| **P5** | Launch | about 1 month | 1.0 | Live on Steam (and GOG) with a day-one patch ready |
| **P6** | Post-launch support | 3+ months | 1.x | Fixes, first free update, ports considered |
| | **Total to launch** | **about 33–40 months** | | |

```
Month:  0    4    8    12   16   20   24   28   32   36   40
F+P0   ████
P1          ███████
P2               ███
P3                  ████████████████
P4                                   ██████
P5/P6                                      █▶ launch, then support
Marketing:        teaser·····reveal/Steam page···festivals···Next Fest demo···previews·▶
```

---

## The district pipeline (used in P1 and P3)
Every district and interior goes through the same steps, **all in the Unity Editor**:
| Step | What happens | Done when |
|---|---|---|
| 1. **Paper map** | Constituencies, towns, channels, reefs, patrol lanes, wrecks on a 2D map | Design review signed off |
| 2. **Blockout** | Grey-box islands, water, houses (prefab placeholders with household IDs) placed in the district scene and saved | Sail around it; every constituency reachable; scale feels right |
| 3. **Gameplay pass** | Patrol routes, searchlight towers, tides, hiding spots, quests, influencers, dialogue triggers | A playtester can do every activity in the district |
| 4. **Simulation hook-up** | `HouseholdAuthoring` check: every household in the data has a house in the scene; constituency volumes | Zero validation errors |
| 5. **Art pass** | Final models and props, toon shader, outlines, Returning Colour states | Passes the Art Bible 3-second test |
| 6. **Lighting pass** | Day, dusk, night, storm; lantern and window emissives; light budget | Meets frame-rate targets on minimum spec |
| 7. **Audio pass** | Ambience, sound stealth sources (bells, dogs, gulls), music cues | Mixed and balanced |
| 8. **Polish and detail touches** | Children's games, graffiti, gifts, Ship's Log entries | Lead sign-off |

---

## Phase F: Foundation (3–5 weeks, starting now)
**Goal:** turn the jam project into a safe, clean base that any person or AI can work on.

**Work**
- **Repository**
  - Commit the design docs and AI setup.
  - Review the auto-modified `.mat` files before committing them.
  - Set up **Git LFS** for binaries (textures, audio, models, `.psd`, `.fbx`).
  - Decide the branch model: `main` always builds; feature branches; a tag per milestone.
- **Legal cleanup** (Publishing Bible §6)
  - Remove the clip-art PNGs, the ElevenLabs MP3s and any asset whose licence can't be proven.
  - List every remaining third-party asset with its licence in `Docs/ASSET_LICENSES.md`.
- **Project settings for PC**
  - Windows x64 target; Input System only (no legacy input); IL2CPP backend test build.
  - Company and product names; a `com.<company>.signalstate` identifier.
  - Remove mobile-only code (`ClampUIWithinSafeArea`).
- **AI workflow**
  - The `CODEMAP.md` generator editor script.
  - The folder and assembly-definition skeleton under `Assets/_Game/` (ARCHITECTURE §2).
  - EditMode test assembly.
- **Automated builds**
  - A one-click build script (`Tools > Build > Windows`) that writes a versioned build.
  - Optional CI later (a cloud build service, or GitHub Actions with a Unity licence).

**Deliverables:** clean repo · a Windows build of the jam game · `ASSET_LICENSES.md` · `CODEMAP.md` · empty `_Game` skeleton that compiles.

**Exit gate**
- [ ] `main` builds a Windows .exe with one command
- [ ] No unlicensed assets left in the project
- [ ] No secrets in the repo (history checked)
- [ ] `STATUS.md` is up to date; an AI new to the project can explain the project from `AGENTS.md` alone

---

## Phase P0: Pre-production (3–4 months)
**Goal:** prove that the core loop is fun and the riskiest technology works, **before** spending on final content.

**Work**
- **Simulation (pure C#, unit-tested)**
  - `OpinionSim` (640 households, links, overnight changes).
  - `ElectionSystem` (registration, turnout, fraud, Poll Watchers, count).
  - `CampaignClock`.
  - A **balance bot** that plays all 60 days with simple strategies and reports seat results.
- **Grey-box gameplay**
  - Broadcast Composer UI (grey).
  - One War Room night with the regime's turn.
  - Boat handling rework (fix the reverse bug; throttle levels; sail and wind).
  - `PatrolAI` (built from `EnemyMover`): states, vision cone, Seize meter.
  - Heat and DF boats.
- **Unity scenes (in the Editor)**
  - `Test_StyleTest`, the Art Bible §15 checklist.
  - `District_FishersReach` **blockout** (pipeline steps 1–4).
  - `Boot`, `Core` and `UI` scene skeletons.
- **Technical risk tests**
  - 600 lanterns and emissive windows on screen at the target frame rate.
  - `OpinionSim` night update under 50 ms.
  - Save and load round trip.
  - A Steam Deck test of the style-test scene.
- **Tools**
  - `HouseholdAuthoring` (Edit Mode house placement and validation).
  - ScriptableObject data for all GDD numbers.
  - Debug overlay: the opinion lens, Heat and Awareness readouts.
- **Narrative**
  - Choose Ink or Yarn Spinner.
  - Full story outline.
  - First draft of the Prologue and Act I script.
  - Hale's address template.
- **Audio:** sound direction and temporary voice (text-to-speech placeholders are allowed **in development only**).
- **Business:** budget; hiring plan; contracts; company and legal setup.

**Deliverables:** "Day 1 to Day 14 of Fisher's Reach" playable in grey-box · approved style test · technical risk report · balance bot results.

**Exit gate**
- [ ] 5+ external playtesters say the broadcast and War Room loop is fun for 30 minutes, and can explain *why* a seat moved
- [ ] The balance bot shows that seats are winnable and losable with different strategies
- [ ] Art style test passes the 3-second readability test and performance targets
- [ ] No unsolved "can't be done" technical risk remains

---

## Phase P1: Vertical slice (6–7 months)
**Goal:** one complete chunk of the game at **final quality**: Prologue + Act I in Fisher's Reach. It becomes the demo, the pitch and the trailer source.

**Work**
- **Fisher's Reach:** pipeline steps 5–8 (art, lighting, audio, polish) on the full district scene, plus interiors `Int_Lighthouse` (War Room) and `Int_InterrogationRoom`.
- **Systems at final quality**
  - Voice resource.
  - Integrity and the Fact Desk.
  - Radio Silence and Anticipation.
  - The Echo effect (basic).
  - Custody (short form).
  - The boat at Refit I, with modules levels 1–2 and 2 gadgets.
  - Crew stations for Pell and Lena.
- **Set pieces**
  - Cold open.
  - First broadcast and the late title card.
  - The **Tea Duel** with the Whisper.
  - The fog chase with Varro.
  - A mock "Act I poll" in place of the election.
- **Presentation**
  - The Lantern Tapes frame story.
  - Episode cards.
  - The final UI style.
  - Comic story panels.
  - 15 detail touches.
- **Voice and music**
  - Cast and record Wren, Amos, Pell, Lena, the Whisper and Hale's addresses for Act I.
  - The main theme.
- **Accessibility basics:** remappable controls, subtitles, colour-blind modes, outline slider.
- **Marketing:** capture footage; teaser (about −18 months before launch); website; press kit; social channels; Discord.

**Deliverables:** a 60–90 minute slice build · a 1-minute pitch trailer · a pitch deck · a demo build candidate.

**Exit gate**
- [ ] The slice runs at 60 fps at 1080p on recommended spec and 30 fps on minimum spec and Steam Deck
- [ ] Average external playtest score ≥ 8/10 on "I want to keep playing"
- [ ] No placeholder art, audio or voice in the slice
- [ ] Every system in the slice is final (not a mock-up), except the full election

---

## Phase P2: Funding and announce (overlaps the end of P1, 2–3 months)
**Goal:** pay for full production, and start building an audience.

**Work**
- **Pitch** the slice to publishers, game funds, cultural grants and investors, or prepare a crowdfunding campaign.
- **Scope decision:** if funding is smaller than planned, apply the GDD §21 **cut list** *now*, not later.
- **Steam "Coming Soon" page** (about −12 months before launch):
  - capsule images, trailer, screenshots, description;
  - **content survey** and **AI content disclosure**;
  - wishlist tracking.
- **Plan the marketing calendar** (GDD §22): ARG, festivals, Next Fest, press.

**Exit gate**
- [ ] Budget for P3–P5 secured, or the scope reduced to what is funded
- [ ] Steam page live; wishlists being collected
- [ ] Final production schedule agreed, with milestone dates

---

## Phase P3: Production (14–17 months)
**Goal:** build the rest of the game. Every district goes through the pipeline; every system becomes complete.

**Milestones** (each ends with a full internal playtest and a build tagged in git)
| Milestone | Months | Content |
|---|---|---|
| **M1: Act II, Foundry Bay** (0.3) | 4 | District (6 constituencies); Mags; the strike; Quill; the Echo and the **Mirror Broadcast** duel; Refit II; cargo, smuggling, leaflets; the full War Room |
| **M2: Act III, the Saltmarsh** (0.4) | 3–4 | District (3 constituencies), mines, tides; Anselm; the **Storm Mast** and **Quiet Marsh** duels; prison break (`Int_Prison`); Refit III; the Truth or Lie scandal; the registration deadline |
| **M3: Act IV, Capital Harbour** (0.5) | 4 | District (8 constituencies); state of emergency; Varro's choice; the **Live Debate** (`Int_RadioTower`); the **Last Frequency** |
| **M4: Election Day, Count Night, endings** (0.6) | 2–3 | The 25-minute Election Day (ferrying, Poll Watchers, incidents); Count Night; the Silent Tower; **all 13 headline endings and 6 layers**; epilogue panels |
| **M5: Systems complete** (0.7, Alpha) | 1–2 | All 20 gambits, custody and interrogation in full, all boat modules, gadgets and cosmetics, 24 side quests, 40 influencers, the Ship's Log, New Campaign+, Chapter Select, the Archive Shelf |

**Running through all of P3**
- **Voice recording** in blocks per act (about 12,000 lines).
- **Music** (about 90 minutes plus the theme song).
- **Writing** (about 140,000 words), with a **script lock per act** before its voice recording.
- **Monthly external playtests,** asking "why did you win or lose that seat?"
- **Weekly balance bot runs.**
- **Marketing:**
  - reveal trailer (about −12 months);
  - festivals (about −9 months);
  - the **Steam Next Fest demo** (about −6 months), built from the polished slice.

**Exit gate = ALPHA**
- [ ] The whole game is playable from Day 0 to every ending (placeholders allowed)
- [ ] All features are implemented (**feature lock**: no new features after this)
- [ ] The balance bot and 10+ full human playthroughs reach at least 10 of the 13 endings
- [ ] Save files work across the whole campaign

---

## Phase P4: Alpha → Beta → Release Candidate (5–6 months)
**Goal:** turn a complete game into a **shippable** one.

### Alpha → Beta (about 3 months)
- **Content lock:** replace every placeholder (art, voice, text, sound).
- **Balance:** difficulty presets tuned; gambit timing; the 15-day test; economy (Parts, Fuel, Funds).
- **Performance:** profile every district at minimum spec. Includes:
  - LODs, culling, the light budget, lantern emissive switching;
  - memory under 6 GB;
  - load times under 20 seconds on an SSD.
- **Localization:**
  - text freeze, then send for translation (languages per Publishing Bible §10);
  - in-game font checks;
  - LQA (testers check each language in the game).
- **Accessibility:** the full GDD §15 list.
- **Steamworks:** achievements (one per ending and boat fate), Steam Cloud saves, Steam Input, Rich Presence.
- **Steam Deck:** controller-only play, text size, the 1280×800 UI, suspend and resume. Submit for **Deck Verified**.
- **QA:** an external QA partner for functional testing; a bug database with priorities (A = crash or blocker … D = cosmetic).

**Exit gate = BETA:** no placeholders · text frozen · zero A-priority bugs · performance targets met on minimum spec.

### Beta → Release Candidate (2–3 months)
- **Bug fixing only** (bugs fixed in order of priority).
- **Closed beta** on a Steam beta branch for 100–500 players, with **opt-in** crash reports.
- **Compliance and legal:**
  - credits, including every licence;
  - EULA and privacy policy (if any analytics are used, they are opt-in);
  - the AI content disclosure is up to date.
- **Ratings:** Steam's content survey. A formal rating (e.g. through IARC) only if a store or a future console version requires it.
- **Store and press:**
  - final store page, trailer and screenshots;
  - press and creator **preview builds** (about −3 months), with review keys;
  - embargo date set.
- **GOG:** submit the build and store materials (if releasing there).

**Exit gate = RELEASE CANDIDATE (1.0.0)**
- [ ] Zero A- and B-priority bugs; known C/D bugs listed
- [ ] Full playthrough on minimum spec, recommended spec and Steam Deck by three different testers
- [ ] Clean install, update and uninstall tested; saves from the beta load, or are deliberately reset with a warning
- [ ] Steam build review passed (allow several working days); store page review passed
- [ ] Day-one patch branch prepared

---

## Phase P5: Launch (about 1 month)
**Goal:** release a stable game and react fast.

### Building and deploying (deploy-ready checklist)
| Item | Setting |
|---|---|
| Platform | Windows x64 (Linux / macOS only if tested) |
| Scripting backend | **IL2CPP**, Release configuration, managed code stripping tested |
| Graphics | DX11 default, DX12 tested; Vulkan for a Linux build |
| Build contents | Only release scenes in Build Settings (no `Test_*`); debug menus compiled out |
| Versioning | `1.0.0` + build number shown on the title screen and in crash reports |
| Crash reporting | A crash and exception reporting service, opt-in where required, with symbols uploaded per build |
| Upload | **SteamPipe:** depots for Windows (plus the soundtrack and Director's Edition DLC), `default` branch for the release, a `beta` branch for testing, a private `rc` branch for the release candidate |
| DRM-free | GOG build: the same build without Steam features (a build flag) |
| Backup | Every release build archived with its git tag, symbols and SteamPipe build ID |

### Launch sequence
1. **−2 weeks:** release candidate locked; uploaded to Steam (private branch); launch trailer final.
2. **−1 week:** review embargo lifts (or on launch day); creators stream preview builds.
3. **Launch day:**
   - release the build to the `default` branch, priced at $29.99 with the launch discount, if any;
   - post the launch trailer, publish the patch notes and announce on Discord.
4. **Days 1–14:** daily crash and review monitoring; **hotfix** builds via a `beta` branch, then to `default`; reply to reviews.

**Exit gate:** crash rate under 1% of sessions; no blocker bugs open; review score stable.

---

## Phase P6: Post-launch support (3+ months)
- **Patches 1.0.x:** bug fixes, balance, performance.
- **Free update 1.1:** *Short Campaign* mode (GDD §22), photo mode additions, accessibility requests.
- **Director's Edition** content (commentary tracks, art book, soundtrack) if not shipped at launch.
- **Ports:** consider Linux / macOS (and consoles only with a partner); each is its own mini-P4.
- **Post-mortem:** what worked, sales and wishlist data, what to do differently.

---

## Cross-cutting rules (all phases)
| Area | Rule |
|---|---|
| **Scenes** | Built in the Unity Editor and saved; never generated at runtime (AGENTS.md §6) |
| **Builds** | `main` always builds; a playable build at least weekly from P0 onwards |
| **Playtests** | Monthly external playtests from P0; the same three questions every time ("Was it fun? Why did that seat change? What confused you?") |
| **Data** | All tuning numbers in ScriptableObjects that match the GDD; change the GDD first, then the data |
| **AI workflow** | Every AI session starts with `AGENTS.md` + `Docs/ai/STATUS.md` and updates `STATUS.md` before stopping; decisions go in `DECISIONS.md` |
| **Legal** | No asset enters the project without a recorded licence; AI-generated material is reference-only unless disclosed and cleared |
| **Scope** | Review the cut list at the end of every milestone; never cut the "never cut" list |
| **Risk review** | GDD §23 risks re-checked at every phase gate |
