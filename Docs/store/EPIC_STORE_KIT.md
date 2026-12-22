# Epic Games Store kit: SIGNAL STATE

Version 1.1 · 2026-12-21 · aligned with GDD v2.0. Everything needed for the **product home page ("Coming Soon")** on the Epic Games Store.

> **Marketing is paused until the R3 gate** (GDD §21, §22; decision 2026-12-19). Nothing in this kit is uploaded or published before then. There is **no launch date**: it is set at the R3 gate, and the store beats are counted back from it (GDD §22). This kit is kept ready so the page can be made quickly when marketing restarts.
Media files live in [`Marketing/EpicStore/`](../../Marketing/EpicStore/) (outside `Assets/`, so Unity never imports them).

> Checked against Epic's official docs on 2026-12-19: [Publish Your Product Home Page](https://dev.epicgames.com/docs/epic-games-store/get-started/get-started-steps/publish-your-product-page), [Storefront Media Guide](https://dev.epicgames.com/docs/epic-games-store/sales-and-marketing/marketing/storefront-media-guide), [Epic Games Store Requirements](https://dev.epicgames.com/docs/epic-games-store/requirements-guidelines/distribution-requirements/requirements-overview). Store rules change: check again before submitting.

## 1. What only the user can do
1. Create an Epic Developer Portal account and organization at dev.epicgames.com/portal (you must be 18+), accept the agreements, pay the per-title fee, and create the product "SIGNAL STATE".
2. Upload the files and text below, **Push to Stage**, **Submit for Review** (2+ days), then **Push to Live**.
3. Note: once published, the page is indexable on the public web even if the viewable date is in the future.

AI agents never sign in, accept agreements or pay for you.

## 2. Portal settings (Step 2 of Epic's "Get Started")
| Portal entity | What to enter |
|---|---|
| **Store Settings → Product configuration** | Name **SIGNAL STATE**; product logo (§3); genres and features (§5); developer and publisher: your studio name |
| **Store Settings → Regions and ratings** | All regions. IARC rating is **not required** by Epic but recommended: answers in §7 |
| **Offers → Base product offer** | Type Game; images (§3); price and editions per §5 (GDD §22), set later, before launch |
| **Offers → Dates** | Not previously released on PC · discoverable when pushed to Live · no pre-purchase · available date type **"Launch date unknown"** (shows "Coming Soon"). No date or estimate is entered until the launch date is set at the R3 gate (GDD §21) |
| **Pages → Product home** | Media carousel (§3), About text + image (§4) |
| **Localization** (optional) | English first. Which other game languages ship is decided at Alpha (GDD §2), so the page lists English only until then. Epic offers free automated translation of page text |

**Not needed for this store:** an AI-content disclosure (Epic has none), Epic achievements (only required if the game has 5+ achievements on another PC store; SIGNAL STATE is Epic-only), crossplay (single-player).

## 3. Media (official sizes) and status
| Asset | Spec (Epic) | File | Source |
|---|---|---|---|
| Product logo* | 960×540 PNG, ≤1 MB | `logo_960x540.png` | Title lettering over transparency |
| Offer image, landscape* (general + library) | 2560×1440 JPG/PNG | `offer_landscape_2560x1440.jpg` | In-game shot + logo, centred |
| Offer image, portrait* (general + library) | 1200×1600 JPG/PNG | `offer_portrait_1200x1600.jpg` | In-game shot + logo, centred |
| Media carousel* (≥1; Epic recommends ≥5 incl. a video, video first, little text) | Images 1920×1080 ≤4 MB; video 1920×1080 MP4, 30/60 fps, AAC stereo 48 kHz 320 kbps, ≤300 MB | `carousel_01..06.jpg`, `trailer_v1.mp4` | In-game screenshots; trailer from in-game capture |
| About section image* | ≥700 px wide, ≤4 MB | `about_01.jpg` | In-game shot |
| Additional images (optional, ≤20) | 1920×1080 JPG ≤1 MB | `extra_*.jpg` | In-game shots |
| Social preview (optional) | 1200×1200 JPG ≤4 MB | `social_1200x1200.jpg` | In-game shot + logo |

\* required by Epic. **Store art rule (user decision 2026-12-19): in-game shots only**, no AI or concept art; `Docs/ArtRefs/` never appears on the store. Videos need a legal notice (§6).

## 4. Store text
**Short description** (one line):
> 1948. Sixty days to win an island nation's first free election in twenty years, with nothing but a pirate radio and your voice.

**About** (well under Epic's 10,000-character limit):

> **Your only weapon is your voice.**
>
> 1948. The Halvern Isles will hold their first free election in twenty years, in sixty days. The regime owns every radio station, every harbour and every patrol boat. You are **Wren**, call sign LANTERN-7: a former navy radio operator with a stolen transmitter bolted to an old fishing boat, *the Lantern*.
>
> Sail a living archipelago. Listen to the islanders. Write your broadcasts, choose your words, and go on air, then watch the lanterns come on in the windows of the people who heard you.
>
> **Every vote is earned.** Hundreds of households think, talk and change their minds. Inspect any home to see *why* it moved: a broadcast, a neighbour, a rumour, or fear.
>
> **Truth costs something.** The truth is slower to spread; a lie spreads fast and leaves a mark. The Fact Desk is listening, and so is the regime.
>
> **Time is the enemy.** Dodge searchlights and patrols in the fog. Get caught and the regime takes what you can't afford to lose: days.
>
> **The election is real.** Register voters, guard the polling stations and win the count, seat by seat. Twenty-one seats. You need eleven.
>
> **No combat, ever.** A narrative RPG with naval stealth and campaign strategy, every scripted line voiced, and a story with many endings.

(Never in store text: Marr = LANTERN-1, Hale's lost voice, the archivist's identity: GDD §22.)

**Voice claim:** every scripted line is voiced; narration and text built at run time are not (GDD §2, §17.5). Do not write "fully voiced" or "voiced from first line to last" anywhere on the page.

## 5. Genres, features, tags
- **Genres:** Narrative, RPG, Strategy, Adventure, Stealth.
- **Features:** Single Player, Controller Support (gamepad via Unity Input System), Cloud Saves only if added later.
- **Languages at launch:** English voice and text is certain. Other text languages are decided at Alpha (GDD §2 lists the candidates); do not promise any of them before then.
- **Price and editions (GDD §22):**
  | Offer | Price | Contents |
  |---|---|---|
  | SIGNAL STATE | $29.99 (−10% at launch) | The game |
  | Director's Edition | $39.99 | The game, the soundtrack, the *Lantern Tapes* prequel audio drama, the digital art book |
  | Soundtrack | $7.99 | Sold separately |
- **Demo (GDD §22):** the Prologue and all of Act I, ending on Day 14. Free on the Epic store; its timing is counted back from the launch date.
- **Launch date:** none yet. It is set at the R3 gate (GDD §21).

## 6. Trailer legal notice (Epic: media legal requirements)
End card text: "SIGNAL STATE © [year] [studio name]. All rights reserved. Game footage captured in engine; work in progress." The user fills in the year and the studio name.

## 7. IARC questionnaire: draft answers (the user submits)
| Topic | Answer for SIGNAL STATE |
|---|---|
| Violence | None: no weapons, combat, blood or killing. Threats are surveillance, arrest, interrogation (non-graphic, off-screen pressure) and lost time |
| Fear / scary content | Mild tension (patrols, searchlights, interrogation scenes) |
| Language | Mild (check the final script; none in the slice) |
| Sexual content, nudity | None |
| Drugs, alcohol, tobacco | Period references may appear (tea house, harbour bars): check the script before submitting |
| Gambling | None |
| User interaction / online | None (single-player, no chat, no user-generated content) |
| In-game purchases | None (premium only) |
| Data sharing / location | None; Microphone Mode processes audio on the device only and never records or sends it |

## 8. System requirements (GDD §19.4 targets; confirm in R6)
| | Minimum (1080p, 30 fps) | Recommended (1440p, 60 fps) |
|---|---|---|
| OS | Windows 10 64-bit | Windows 11 |
| CPU | Intel i5-6600 / Ryzen 5 1500X | i5-10400 / Ryzen 5 3600 |
| GPU | GTX 960 4 GB / RX 470 | RTX 3060 / RX 6600 |
| RAM | 8 GB | 16 GB |
| Storage | 15 GB (SSD recommended) | 15 GB SSD |

## 9. Checklist
- [ ] R3 gate passed and a launch date set (GDD §21): nothing below starts before this
- [ ] Portal account, agreements, fee, product created (user)
- [ ] Logo, 2 offer images (general; copy them as library images)
- [ ] 5+ carousel items, video first
- [ ] About text + 1 image
- [ ] Regions; IARC rating (optional)
- [ ] Dates: "Launch date unknown"
- [ ] Push to Stage → Submit for Review → Push to Live
