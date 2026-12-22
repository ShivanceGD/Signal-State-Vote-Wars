# Signal State — Publishing, Monetization & Compliance Bible

> **Superseded for store and platform (decision 2026-12-19):** SIGNAL STATE ships on the **Epic Games Store** only, as a premium PC game. Steam, mobile and web sections below are kept for the record; use [`../store/EPIC_STORE_KIT.md`](../store/EPIC_STORE_KIT.md) and [`../P2_SCOPE_AND_SCHEDULE.md`](../P2_SCOPE_AND_SCHEDULE.md) instead. §6 (legal and asset audit) still applies.
>
> **Updated 2026-12-21, aligned with GDD v2.0.** Where this document and the [master GDD](../SIGNAL_STATE_GDD.md) disagree, the GDD is right. In short:
> - **Store:** Epic Games Store only. No Steam page, no Steam Deck target, no Steam Next Fest, no Steamworks (GDD §2, §22).
> - **No ads, no in-app purchases, no mobile or web builds** (GDD §2). §2 to §5, §8.1 to §8.3, §9, §12 and §13 below describe the old multi-platform plan and are **not in use**.
> - **Voices and music:** all final voices are AI-designed voices and the music is AI-made; both ship. No human voice actors (GDD §17.5; decision 2026-12-18).
> - **No funding, publisher, hiring or company steps** are part of the plan: the game is built by AI agents with one person (GDD §21).
> - **No telemetry at launch:** the game sends nothing, so §7 (analytics and KPIs) is not in use (GDD §24).
> - **No launch date** is set or published before the R3 gate; marketing is paused until then (GDD §21, §22).
> - **Rating target:** PEGI 12 / ESRB T (GDD §2), not the figures in §5.3.
> - **Languages:** English at launch is certain; others are decided at Alpha (GDD §2), not the waves in §10.

> Shared by every GDD in this folder. It covers ads, in-app purchases, store requirements, privacy and legal, analytics, store assets and the launch checklist for **Google Play (Android), iOS App Store, the Web and PC (Steam / itch.io)**.
>
> ⚠️ **Store policies, fees and SDK versions change often.** The values below were current as of the last research for this doc. **Check each point against the official store documentation when you submit.**

---

## 1. Platform strategy overview

| | **Web** | **Android** | **iOS** | **PC** |
|---|---|---|---|---|
| Stores / portals | itch.io, CrazyGames, Poki, GameDistribution, Newgrounds | Google Play | App Store | Steam (main), itch.io |
| Business model | Free + ads (portal SDK) | Free + rewarded ads + "Remove Ads"/cosmetic IAP | Same as Android | Premium (paid), no ads |
| Entry cost | Free | Google Play developer account: $25 one-time | Apple Developer Program: $99/year | Steam Direct fee: $100 per app (recoupable) |
| Build | WebGL (Brotli) | IL2CPP, ARM64, Android App Bundle (.aab) | IL2CPP, Xcode project (needs a Mac or a cloud Mac build) | Windows x64 (Mac/Linux optional) |
| Main risk | Build size and load time | Ad and data policies, testing requirements for new accounts | Review rules, tracking-consent rules, Mac needed | Discoverability (wishlists) |

**Release order (recommended for a solo/indie team):** Web (soft launch and feedback) → Android → PC (Steam) → iOS (once revenue covers the Apple fee and Mac access).

---

## 2. Build flags (one codebase, many storefronts)

Use **Scripting Define Symbols** for each build profile (Unity 6 *Build Profiles*):

| Define | Turns on |
|---|---|
| `SS_ADS` | Ad service (mobile mediation or web portal SDK) |
| `SS_IAP` | Unity IAP store (mobile) |
| `SS_PORTAL_POKI` / `SS_PORTAL_CRAZY` / `SS_PORTAL_GD` | That web portal's SDK bridge |
| `SS_STEAM` | Steamworks (achievements, cloud save) |
| `SS_DEMO` | Content limited to the demo set (web / Steam demo) |
| `SS_PREMIUM` | Removes all ads and shop menus (PC) |

All third-party SDK calls go through a single **`PlatformServices`** interface (`ShowRewarded()`, `ShowInterstitial()`, `Purchase()`, `UnlockAchievement()`, `GameplayStart/Stop()`, etc.), with a stub version for the Editor and for PC. Game code never calls an SDK directly.

---

## 3. Ads

### 3.1 Mobile (Android / iOS)
- **Mediation:** **Unity LevelPlay** (Unity's mediation platform) **or Google AdMob** mediation. Choose one. Both handle consent and support rewarded videos and interstitials.
  - LevelPlay fits most naturally with Unity 6 and its dashboard. AdMob usually has better fill rates in South Asia. **Recommendation:** start with LevelPlay plus AdMob as a network inside it.
- **Formats used:**
  | Format | Use | Rules |
  |---|---|---|
  | **Rewarded video** (main earner) | Double rewards after a mission, one continue per mission, "Call Pell" refuel, a daily free skin spin | Always optional; the reward is shown before the ad; never block progress behind an ad |
  | **Interstitial** | Between missions only | No ads in the first session or during the tutorial; **at most 1 every 3 minutes, and no more than once per 2 missions**; never during gameplay or right after a loss on the first try |
  | **Banner** | **Not used** | Banners hurt the HUD and how premium the game feels, and earn little |
- **"Remove Ads"** purchase: removes interstitials. Rewarded ads stay but are optional; keep them, because players who buy Remove Ads often still want rewards.
- **No ads on PC** and none in any premium build.

### 3.2 Web portals
| Portal | SDK | Ad calls | Notes |
|---|---|---|---|
| **Poki** | Poki SDK (Unity WebGL bridge) | `commercialBreak()` between missions, `rewardedBreak()` for rewards, `gameplayStart/Stop()` | Poki reviews and selects games; it is strict about load size and quality. Check their rules on external links and exclusivity before signing |
| **CrazyGames** | CrazyGames SDK (Unity package available) | `midgameAd`, `rewardedAd`, `gameplayStart/Stop`, `happytime()` | Open developer portal with a QA review; the basic launch allows a limited set of countries/players before full launch |
| **GameDistribution** | GD SDK | `showAd()` (interstitial/rewarded) | Wide syndication network; lower quality bar |
| **itch.io** | None | — | Hosts the free web demo + "buy the full game" PC download; no ads |

- On web, **pause gameplay and mute audio** during an ad (`gameplayStop` → ad → `gameplayStart`).
- Use **one web build per portal** (a different define for each) and never include two portal SDKs together.

### 3.3 Ad content safety
- The game has **fictional political themes**. Some ad networks treat "politics" as a sensitive category. Keep the store descriptions and metadata clearly fictional ("fictional island nation", "1948") and **never reference real parties, candidates or elections**.
- Block sensitive ad categories in the mediation dashboard (gambling, dating, political ads, alcohol) to fit a 12+ audience.

---

## 4. In-app purchases (mobile)

**Package:** `com.unity.purchasing` (Unity IAP), connected to Google Play Billing and Apple StoreKit.

| SKU | Type | Suggested price (USD, set local price tiers) | Contents |
|---|---|---|---|
| `remove_ads` | Non-consumable | $2.99 | Removes interstitials |
| `supporter_pack` | Non-consumable | $4.99 | Remove Ads + "Golden Lantern" boat skin + 500 Coins + a supporter badge on the Lighthouse wall |
| `skin_pack_harbour` | Non-consumable | $1.99 | 3 boat skins |
| `coins_small` / `coins_medium` / `coins_large` | Consumable | $0.99 / $2.99 / $6.99 | Coins (cosmetics only) |
| `full_campaign` (concept-specific) | Non-consumable | $3.99 | Unlocks paid content when a concept uses a "free first chapter" model |

**The prices above are defaults.** Each concept GDD sets its own final prices to fit its length and economy:

| Concept | PC price | Mobile unlock / main SKU | `remove_ads` | Coin packs (Coins for $0.99 / $2.99 / $6.99) |
|---|---|---|---|---|
| 01 Signal Rush | Free or pay-what-you-want on itch.io (no standalone Steam release) | `supporter_pack` $4.99 | $2.99 | 600 / 2,000 / 5,000 |
| 02 Frequency | $3.99 | `full_campaign` $3.99 (Worlds 2–3) · `supporter_pack` $5.99 | $1.99 | not sold |
| 03 Campaign Trail | $12.99 | `full_campaign` $4.99 (Acts 2–3, removes ads) · Supporter Edition $6.99 | included in the unlock | not sold |
| 04 Election Night | $7.99 | `supporter_pack` $4.99 · `skin_pack_candidates` $2.99 (cosmetic only) | $2.99 | 300 / 1,000 / 2,600 |
| 05 Vote Wars (Hybrid) | $6.99 | `supporter_pack` $4.99 | $2.99 | 300 / 1,000 / 2,600 |

**Rules:**
- **No pay-to-win:** upgrades that change gameplay are earned with in-game Parts only.
- **No loot boxes** with paid currency. If there is a "daily spin", it is free or rewarded-ad only, and its odds are shown.
- Offer **Restore Purchases** on iOS (required) and Android.
- Prices: use the stores' **local price tiers**, and lower them for India and other emerging markets.

---

## 5. Privacy, consent and age rules

### 5.1 Privacy policy (required everywhere)
- Host a privacy policy at a public URL (for example a GitHub Pages page or an itch.io devlog page). Link it in the stores, the main menu and the Settings screen.
- It must list: the data collected (device ID / advertising ID, analytics events, crash logs, purchase receipts), the SDKs used (ads, analytics, IAP), what the data is used for, how long it is kept, a contact email, and how to request deletion.

### 5.2 Consent
- **EEA / UK / Switzerland:** show a **Google-certified consent management platform (CMP)**, for example the **Google User Messaging Platform (UMP)**, before ads or analytics start. Without consent, show only non-personalised ads.
- **US states (California and others):** a "Do Not Sell or Share" option. The UMP or the mediation tool handles this.
- **iOS:** show **App Tracking Transparency (ATT)** only if you use the advertising ID (IDFA). Show a short explainer screen first. Fill in the **App Store privacy "nutrition labels"**.
- **Android:** fill in Google Play's **Data safety** form so it matches the SDKs you actually use.

### 5.3 Age and audience
- The GDD target is **ages 12+**. On Google Play, setting the target audience to **include under-13s** brings in the **Families Policy**: only *Families Self-Certified* ad SDKs are allowed, no personalised ads for children, and stricter data rules.
- **Recommendation:** set the Play Console target audience to **13+** (13–15, 16–17, 18+). Keep the content suitable for 12+ anyway. Do not use child-directed art or marketing.
- **Expected content rating** (IARC questionnaire): mild cartoon peril, no blood, no gambling, fictional political themes, so most likely **PEGI 7 / ESRB E10+ / IARC 7+**. Answer the questionnaire honestly; if you add rewarded spins, check the gambling-style questions.
- Steam: fill in the **Content Survey**.

---

## 6. Legal and asset audit (before any release)

| Item | Status | Action |
|---|---|---|
| `Assets/png-clipart-voting-election-united-states-…png` | ⚠️ **Ripped from a clipart site, unknown licence, references the US** | **Remove in R0** (`ASSET_LICENSES.md`); nothing from the jam ships (GDD §19.3) |
| `image (1).png`, `image (2).png`, `images-removebg-preview.png`, `image-removebg-preview (4).png` | ⚠️ Unknown source | Find the source or replace |
| BrokenVector *Low Poly Tree Pack* | Unity Asset Store (Standard EULA) | OK to ship inside the game; don't redistribute the raw files |
| `low-poly-houses-pack`, `farm-house` | ⚠️ Probably Sketchfab or another free site; licence unknown | Check the licence. If it's CC-BY, add the author to the credits; if it's "non-commercial" (NC), **replace it** |
| LowPolyMedievalPropsLite | Asset Store, probably | Check the licence; add credit if required |
| TextMesh Pro example assets | Unity package | Delete `TextMesh Pro/Examples & Extras` from the build (it adds size) |
| Fonts in `Assets/Assets/Fonts` | ⚠️ Unknown | Check the licences or replace them with OFL fonts (see the Art Bible) |
| **AI-made content** (ElevenLabs voices and sound effects, Beatoven music, Layer/Grok/Ideogram images) | ⚠️ **Licence depends on your subscription plan** | Check that each tool's plan **allows commercial use** at the time each asset was made; keep receipts and generation records. **The shipping game uses Ludo-generated character voices, music and sound effects** (decision 2026-12-18); the jam's AI-made files listed here do not ship and are removed in R0. Disclose AI content wherever a store requires it; the Epic Games Store does not, as of 2026-12-19 (GDD §22) |
| `HuggingFaceTextToSpeech.cs` | ⚠️ Contains an API-key field | **Delete it** from the project; never ship API keys in a client |
| Game name "Signal State" | — | Search trademarks and store listings for conflicts before paying for marketing |
| Credits screen | Missing | Required: the maker, third-party licences (Ink: MIT; fonts: OFL), AI tools if their licences require credit, Unity splash (depends on Unity licence tier). Current list of what needs credit: `ASSET_LICENSES.md` |

---

## 7. Analytics and KPIs

> **Not in use (GDD §24):** there is no telemetry at launch. The game sends nothing. A build for testers may write a local log file that the tester chooses to share. The SDKs, events and KPI targets below are kept for the record only.

**SDK:** Unity Analytics (Unity Gaming Services) **or** Firebase Analytics, plus **Crashlytics** or Unity Cloud Diagnostics for crash reports. Turn analytics on only **after consent** where consent is required.

### Standard events (all concepts)
| Event | Parameters |
|---|---|
| `session_start` | platform, build_version, quality_tier |
| `tutorial_step` | step_id, duration |
| `mission_start` | mission_id, attempt, upgrades_hash |
| `mission_end` | mission_id, result (win / seized / timeout / fuel), votes, stars, duration, combo_max |
| `house_decided` | mission_id, voter_type, message, result, chance (sampled at 10%) |
| `patrol_alert` | mission_id, state, time_in_mission |
| `upgrade_bought` | upgrade_id, level, parts_spent |
| `ad_offer_shown` / `ad_watched` | placement, rewarded/interstitial, completed |
| `iap_view` / `iap_purchase` | sku, price, currency |
| `story_choice` | choice_id, value |
| `setting_changed` | setting, value |

### KPI targets (planning guesses; adjust after the soft launch)
| KPI | Mobile | Web | PC |
|---|---|---|---|
| Day 1 retention | ≥ 35% | ≥ 25% | n/a |
| Day 7 retention | ≥ 12% | ≥ 6% | n/a |
| Tutorial completion | ≥ 85% | ≥ 75% | ≥ 90% |
| Average session | 8–12 min | 10–15 min | 30–60 min |
| Rewarded ads per daily player | 2–4 | 1–3 | — |
| Crash-free sessions | ≥ 99.5% | ≥ 99% | ≥ 99.5% |
| Steam review score | — | — | ≥ 80% positive |

---

## 8. Technical requirements per platform

### 8.1 WebGL
- **Compression:** Brotli (fallback to Gzip if the host can't serve Brotli headers).
- **Size budget:** first download **under 20 MB** is ideal for portals (some portals reward very small first loads), and **under 40 MB** at most. Use **Addressables** to stream districts 2 and 3 after launch.
- **Textures:** 1024 px max; compression **ASTC or ETC2 for mobile browsers, DXT for desktop** (Unity 6 can build both).
- **Audio:** Vorbis, mono SFX, streamed music; start audio **only after the first click or tap** (browser autoplay rules).
- **Saving:** `PlayerPrefs` (stored in IndexedDB); call `PlayerPrefs.Save()` after every important change.
- **Input:** keyboard, mouse **and** touch in the same build; detect the active device automatically.
- **Hide** the Quit button; pause when the tab loses focus.
- **Test:** Chrome, Edge, Firefox, Safari (desktop and iOS), Android Chrome.

### 8.2 Android (Google Play)
- **Package name:** for example `com.shivancegames.signalstate`. **It can't be changed after the first upload**, so choose carefully.
- IL2CPP, **ARM64** (ARMv7 optional), **App Bundle (.aab)**, Play App Signing.
- **Target API level:** whatever Google requires at the time (API 35 / Android 15 was required for new apps from Aug 2025; expect a newer level for 2026 submissions).
- **Orientation:** landscape (left and right). Set the **minimum API** to something sensible (for example 24+).
- **New personal developer accounts** must run a **closed test with at least 12 testers for 14 days in a row** before production access. **Plan this into the schedule.**
- Store listing: Data safety form, content rating, target audience, ads declaration ("contains ads"), privacy policy URL.

### 8.3 iOS (App Store)
- Requires a Mac with Xcode (or a cloud build service) and an Apple Developer account.
- ATT prompt if using IDFA; SKAdNetwork IDs from the ad mediation tool; privacy manifest files (the SDKs must include theirs).
- **Restore Purchases** button required; no external payment links.
- Rejection risks: references to other platforms, broken IAP, missing privacy policy.

### 8.4 PC (Steam)

> **Not in use (decision 2026-12-19):** the game ships on the Epic Games Store only. No Steamworks, no Steam Deck target, no Steam Next Fest. The PC targets are in GDD §19.4 and the demo (the Prologue and all of Act I) in GDD §22; the store steps are in `../store/EPIC_STORE_KIT.md`.
- **Steamworks:** achievements, cloud saves, rich presence (optional), Steam Input (gamepad).
- **Store page:** published as "Coming Soon" **at least 2 weeks before launch** (start collecting wishlists as early as possible; many months is better).
- **Required:**
  - capsule images (see section 9)
  - at least 5 screenshots
  - a trailer (strongly recommended)
  - description and tags
  - system requirements
  - the Content Survey, including the AI disclosure
- **Steam Deck:** aim for "Verified": gamepad-only play, readable text at 1280×800, no launcher.
- A **demo** (the `SS_DEMO` build) should be ready for **Steam Next Fest**.
- **itch.io:** the same Windows build, pay-what-you-want with a minimum price, plus a free web demo on the same page.

---

## 9. Store asset checklist

> Sizes as currently documented by each store. Check them in the store's asset guide when you upload.

### Google Play
- App icon **512×512** PNG (32-bit)
- Feature graphic **1024×500**
- Phone screenshots: **2–8**, 16:9 landscape (for example 1920×1080)
- 7" and 10" tablet screenshots (recommended)
- Promo video (YouTube link, optional)
- Short description (≤ 80 characters) and full description (≤ 4,000 characters)

### App Store
- App icon **1024×1024**
- iPhone screenshots for the currently required large display size (6.9" class); iPad screenshots if the game supports iPad
- App preview video (optional, 15–30 s)
- Subtitle (≤ 30 characters), promotional text, keywords (≤ 100 characters)

### Steam
| Asset | Size |
|---|---|
| Header capsule | 920×430 |
| Small capsule | 462×174 |
| Main capsule | 1232×706 |
| Vertical capsule | 748×896 |
| Library capsule | 600×900 |
| Library hero | 3840×1240 |
| Library logo | 1280×720 (transparent PNG) |
| Page background | 1438×810 (optional) |
| Screenshots | ≥ 5 at 1920×1080 |

### Web portals
- Thumbnails / cover art at the sizes each portal requires (commonly 512×384, 512×512 and 1920×1080, varying by portal)
- A short gameplay video or GIF for portal featuring
- Game description, controls text and tags

### Shared marketing kit
- Press kit page: logo, key art, screenshots, GIFs, a fact sheet and the trailer
- A 15-second vertical (9:16) clip for Shorts, Reels and TikTok, showing the lanterns-lighting-up moment

---

## 10. Localization
- **Launch:** English.
- **Wave 1 (soon after launch):** Hindi, Spanish (LatAm), Brazilian Portuguese, Indonesian. These are large mobile and web markets.
- **Wave 2:** French, German, Russian, Turkish, Japanese.
- Use the **Unity Localization** package; keep all strings in string tables from day 1 (no hard-coded text).
- Fonts: choose ones with Devanagari and Latin-extended support (for example the Noto family as a fallback).

---

## 11. Accessibility (store featuring teams look for this)
- Colour-blind safe shapes and icons (see the Art Bible), plus an optional colour-blind palette.
- Subtitles for all voice lines; text-size option.
- Remappable controls (PC); left-handed touch layout (mobile).
- "Relaxed mode": the polls timer gets 50% longer and patrols are 25% slower. **No penalty** except a small marker on the leaderboard.
- Option to reduce screen shake and flashing.
- Pause anywhere; the timer stops when the app is in the background.

---

## 12. Quality assurance and launch checklist

### Before soft launch
- [ ] Every item in the legal/asset audit (section 6) resolved
- [ ] Privacy policy live; consent screen tested in the EU (use a VPN or the debug geography setting)
- [ ] Ads tested in **test mode** only. **Never click your own live ads.**
- [ ] IAP tested with sandbox / licence-tester accounts; Restore Purchases works
- [ ] Save, load and migration tested (start a new version over an old save)
- [ ] Performance: 60 fps on a mid-range Android phone and 30 fps on a low-end one; WebGL at 60 fps in desktop Chrome
- [ ] Interrupt tests: phone call, app switch, lock screen and tab switch all pause the game and stop the timer
- [ ] Offline play works (mobile)
- [ ] No debug logs or cheat menus in release builds (`Debug.Log` removed or stripped)

### Launch sequence

> **Not in use.** There is no web, mobile or Steam launch. No launch date is set before the R3 gate; the launch beats are counted back from that date (GDD §21, §22).
1. **Web soft launch** (itch.io + one portal): 2–4 weeks; tune difficulty and the tutorial from analytics.
2. **Google Play closed test** (12+ testers, 14+ days) → **open test** → **production**, rolled out in stages (10% → 50% → 100%).
3. **Steam:** "Coming Soon" page → demo → Next Fest → launch with a 10–20% launch discount.
4. **iOS:** once the Android build is stable.

### After launch (live operations)
- Weekly Rush-mode daily seeds; a monthly cosmetic drop.
- Read reviews daily for the first 2 weeks; ship a hotfix within 72 hours for crashes.
- Seasonal events (for example a winter "Lantern Festival": lanterns in a new colour, a limited boat skin).

---

## 13. Rough budget (solo or small team, USD)

> **Not in use.** There is no budget, funding or publisher step in the plan (decision 2026-12-17; GDD §21). The only store cost is Epic's per-title fee, paid by the user (`../store/EPIC_STORE_KIT.md` §1).

| Item | Cost |
|---|---|
| Google Play developer account | $25 one-time |
| Apple Developer Program | $99/year (optional at launch) |
| Steam Direct | $100 per app |
| Domain + privacy policy hosting | $0–15/year |
| Paid AI tool plans for commercial rights (voices, music) | Depends on each plan; check your current plans |
| Asset replacements (models, fonts) | $0–200 (prefer CC0 or Asset Store) |
| Marketing (trailer music, ads test) | $0–300 |
| **Minimum to launch on Web + Android + Steam** | **about $125 plus any tool subscriptions** |
