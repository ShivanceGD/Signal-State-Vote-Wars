# Code map

> **Generated** by `CodeMapGenerator` after every compile. **Do not edit by hand.** Summaries come from `/// <summary>` comments (rules: AGENTS.md §7). Architecture and intent: [ARCHITECTURE.md](ARCHITECTURE.md).

171 files, 199 types.

## `Assets/Tests/EditMode/`

**BoatAndCrewTests.cs**
- `class SignalState.Tests.BoatAndCrewTests`: P1 rules for the boat, gadgets, crew stations, custody choices and quote corrections (GDD §6.2, §6.7, §7.1a, §7.5–7.7, §10.6).
  - `void Modules_CostParts_AndStopAtTheRefitCap()`
  - `void Modules_NeedEnoughParts()`
  - `void Antenna_LowersBroadcastHeat()`
  - `void Gadgets_HaveDailyUses_AndRechargeAtDawn()`
  - `void Crew_AtMostTwoAboard_AndLenaCountsAsCrew()`
  - `void LenaAtTheRecorder_LowersExposureRisk()`
  - `void Custody_NoteEscapeAndWait()`
  - `void CustodyWait_RaisesTrustWhereLanternIsKnown()`
  - `void Tea_RestoresVoice_AndCorrectionRaisesIntegrity()`
  - `void Hull_MinesAndReefsDamageIt_ItLeaksBelow30_AndIsRepairedOvernightWithParts()`
  - `void Hull_TheHullModuleAndIronwoodTakeDamageOff()`

**BroadcastTests.cs**
- `class SignalState.Tests.BroadcastTests`: the broadcast formula, Voice, Heat and Integrity rules (GDD §6.1–6.5).
  - `void SupportDelta_MatchesGddFormula()`
  - `void ToneFit_StaysInGddRange()`
  - `void Headroom_ShrinksGainsNearFullSupport()`
  - `void Broadcast_SpendsVoice_AddsHeat_AndSendsDfBoats()`
  - `void Hoarse_BelowForty_CutsImpact()`
  - `void Fabrication_CostsIntegrity_AndIsRecordedForTheFactDesk()`
  - `void Broadcast_WithoutTheCard_IsRefused()`
  - `void Anticipation_AfterOneQuietDay()`

**CampaignTests.cs**
- `class SignalState.Tests.CampaignTests`: whole-campaign properties: save round trip, determinism, and the balance bot's exit-gate claim (Production Roadmap P0).
  - `void SaveRoundTrip_ReplaysTheSameFuture()`
  - `void Save_KeepsTheHourAndBoatPoseOfAMidDaySave()`
  - `void Save_WithoutMidDayFields_LoadsAsADawnSave()`
  - `void Save_FromANewerVersion_IsRefused()`
  - `void WholeCampaign_IsDeterministic()`
  - `void BalanceBot_SeatsAreWinnableAndLosable()`
  - `void Winnable_AfterLosingFifteenDays()`
  - `void ConfigAssets_MatchTheCodeDefaults()`
  - `void TuningAsset_MatchesTheCodeDefaults()`

**ElectionTests.cs**
- `class SignalState.Tests.ElectionTests`: turnout, fraud, Poll Watchers, registration and the count (GDD §4).
  - `void Turnout_FollowsTheGddFormula()`
  - `void FullSupport_WinsEverySeat_EvenWithFraud()`
  - `void Fraud_OnlyWithoutTwoWatchers()`
  - `void OneWatcher_HalvesTheFraud()`
  - `void Tie_GoesToTheIronTide()`
  - `void RegistrationDrive_StopsWhenTheRegisterCloses()`
  - `void Clock_KnowsTheCalendar()`
  - `void Newspaper_ComesOutOnSundays()`

**OpinionSimTests.cs**
- `class SignalState.Tests.OpinionSimTests`: island generation and overnight changes (GDD §4.2, §5.1, §5.3).
  - `void Generator_BuildsTheGddIsland()`
  - `void Generator_IsDeterministic()`
  - `void WordOfMouth_MovesTenPercentTowardLinks()`
  - `void Fear_DecaysUnlessTheRegimeAddedFear()`
  - `void WinningAnInfluencer_BoostsTheirNetwork()`
  - `void NightUpdate_IsUnderFiftyMilliseconds()`
  - `void HouseInspection_SaysWhoLivesThereAndWhyTheyChanged()`

**RegimeAndWarRoomTests.cs**
- `class SignalState.Tests.RegimeAndWarRoomTests`: Awareness, the regime turn, the Fact Desk, custody and War Room costs (GDD §6.4, §9, §10).
  - `void Stance_FollowsAwareness()`
  - `void RegimeMakesMoreMovesWhenAware()`
  - `void FactDesk_Chances_ByKindLenaAndDifficulty()`
  - `void FactDesk_IsShutBeforeItsOpeningNight()`
  - `void FactDesk_ChecksOneClaimANight_TheMostHeardFirst()`
  - `void FactDesk_ASurvivorGoesCold_AndSoDoesAClaimNobodyReached()`
  - `void Retract_TakesTheClaimOutOfTheFile_AndOnlyTakesBackWhatItGave()`
  - `void Bury_FactsOnTheSameIssue_LowerTheChanceTenPointsEach()`
  - `void Hardline_ASurvivorIsReopenedOnce_ThenGoesCold()`
  - `void Exposure_TakesBackTheSupport_AndCostsTrustAndIntegrity()`
  - `void Awareness_FromABroadcast_IsTheHeatOverTwentyFive()`
  - `void Awareness_FallsEachNight_TwiceAsFastAfterAQuietDay()`
  - `void LieLow_DropsToTheStanceBelow()`
  - `void Heat_CoolsInRealTime_FasterOnceWrenHasLeft()`
  - `void FactDesk_RollsAreSeeded()`
  - `void Custody_LastsTwoToSixDays_AndCutsActionPoints()`
  - `void WarRoom_ChargesCosts_AndRefusesWithoutResources()`
  - `void Leaflets_LandAtDawn()`
  - `void PollWatchers_ComeFromVolunteers()`

**SimRandomTests.cs**
- `class SignalState.Tests.SimRandomTests`: prove that simulation rolls are deterministic and saveable (GDD §6.4: seeded rolls; reloading must not change outcomes).
  - `void SameSeed_GivesSameSequence()`
  - `void RestoredState_ContinuesExactSequence()`
  - `void Range_StaysInBounds()`
  - `void NextDouble_IsInUnitInterval()`
  - `void Chance_RespectsExtremes()`
  - `void ZeroSeed_IsValid()`

**SimTestUtil.cs**
- `class SignalState.Tests.SimTestUtil`: shared helpers for simulation tests.
  - `static Campaign NewCampaign(ulong seed = 7, Difficulty difficulty = Difficulty.Campaign)`
  - `static SimConfig GddConfig()`: a config with the balance levers (headroom, state radio, nightly Awareness decay) switched off, so each formula can be tested on its own.
  - `static Household FirstOfType(CampaignState s, VoterType t)`

**StoryTests.cs**
- `class SignalState.Tests.StoryTests`: the compiled Ink story keeps the contract (Docs/Narrative/INK_CONTRACT.md): every entry knot exists and plays to the end without runtime errors, whichever choices are made; the beat scheduler picks the right scenes.
  - `void EveryKnot_PlaysToTheEnd_WithFirstAndLastChoices([Values(false, true)] bool pickLast)`
  - `void Story_CountsKnotVisits()`
  - `void VoiceKeys_MatchTheManifest()`
- `class SignalState.Tests.ManifestLine`
- `class SignalState.Tests.Manifest`

## `Assets/_Game/Scripts/Audio/`

**GameplayAudio.cs**
- `class SignalState.Audio.GameplayAudio` : `MonoBehaviour`: the sound of play between story scenes: adaptive music (day sailing, patrol chase, night, cell), sea ambience by time of day, the Lantern's engine, and event sounds (on air, sign-off, salvage, reef, gadgets, patrol al...

## `Assets/_Game/Scripts/Boat/`

**BoatCamera.cs**
- `class SignalState.Boat.BoatCamera` : `MonoBehaviour`: a smooth chase camera for the grey-box: sits behind the boat and turns with it, so "left" on the stick is always left on screen (Cinemachine replaces it in P1).
  - `void SetTarget(Transform t)`

**BoatFoam.cs**
- `class SignalState.Boat.BoatFoam` : `MonoBehaviour`: a boat's foam: the wake behind it and the spray at its bow (Art Bible §11: flat shapes that shrink away, no soft particles).
  - `void Configure(ParticleSystem wakeSystem, ParticleSystem spraySystem)`: set by the art tool when it adds the particle systems to a boat prefab.

**BoatRefitVisuals.cs**
- `class SignalState.Boat.BoatRefitVisuals` : `MonoBehaviour`: shows the parts each refit adds to the Lantern (GDD §7.5): the boat looks like its refit stage.
- `struct SignalState.Boat.Part`: One switchable part of the boat and the refit that brings it.
  - `GameObject target`
  - `int fromStage`

**ChaseCameraControl.cs**
- `class SignalState.Boat.ChaseCameraControl` : `MonoBehaviour`: applies the player's camera settings (field of view, distance, GDD §18.3) to the sea chase camera and adds free look round the Lantern.

**LanternBoatController.cs**
- `class SignalState.Boat.LanternBoatController` : `MonoBehaviour, IStealthTarget`: sails the Lantern: hold-to-drive engine with three speed notches (Slow, Cruise, Full), brake and reverse, a silent fuel-free sail, steering, fuel and engine noise (GDD §7.1, controls §16).
- `enum SignalState.Boat.Drive`: Engine state shown on the HUD.

**ReefHazard.cs**
- `class SignalState.Boat.ReefHazard` : `MonoBehaviour`: a hidden reef: running over it stops the boat hard and costs fuel for the repair. Pell spots it from the lookout (GDD §7.7).
  - `static event System.Action Scraped`: Raised when the Lantern scrapes a reef (HUD message).
  - `void Configure(GameSession s, GameObject marker)`

**SalvagePickup.cs**
- `class SignalState.Boat.SalvagePickup` : `MonoBehaviour`: floating salvage (crates, a drifting buoy, a wreck's tackle) that gives Parts when the Lantern comes alongside (GDD §11.3).
  - `const float LookoutRange`
  - `static event System.Action<int> Taken`: Raised on pickup with the Parts gained (HUD message).
  - `void Configure(GameSession s, string salvageId, int amount, GameObject beacon, GameObject body)`

**SeaMine.cs**
- `class SignalState.Boat.SeaMine` : `MonoBehaviour`: a sea mine (GDD §7.3): hard to see until the boat is close, or from further with Pell on lookout; touching it damages the hull and throws the boat back.
  - `static event System.Action Struck`: Raised when the Lantern strikes a mine (HUD message, sound).
  - `void Configure(GameSession s, GameObject shown)`

**WindSystem.cs**
- `class SignalState.Boat.WindSystem` : `MonoBehaviour`: the district's wind: direction and strength drifting slowly over time (GDD §7.1 sail, §7.2 weather).
  - `Vector3 Direction`: World direction the wind blows toward (flat).
  - `float Strength`
  - `float SailFactor(Vector3 heading, float noGoDegrees)`: how well a boat heading this way can sail (0 in the no-go zone into the wind).

## `Assets/_Game/Scripts/Broadcast/`

**BroadcastStation.cs**
- `class SignalState.Broadcast.BroadcastStation` : `MonoBehaviour`: the Lantern's radio studio: works out who can hear Wren from the boat's position and airs live broadcasts while the boat keeps sailing (GDD §6.1).
  - `bool OnAir`: True while a broadcast is on air.
  - `float AirProgress`: 0..1 through the current broadcast.
  - `BroadcastPlan CurrentPlan`
  - `BroadcastPlan LastPlan`: The last broadcast that went on air (for "repeat last").
  - `bool ShowReach`: Set by the radio desk while it is open: houses in range glow so the player sees who will hear.
  - `event Action<BroadcastPlan> AirStarted`
  - `event Action<BroadcastResult, List<HouseDelta>> AirEnded`
  - `event Action<string> AirCancelled`
  - `float Range`
  - `int DistrictIndex`
  - `void Configure(GameSession s, HouseRegistry r, DistrictInfo d)`
  - `HouseView NearestHouse(float maxDistance, Predicate<HouseView> filter = null)`: the closest house within a distance (for talking to the people who live there).
  - `List<ReachEntry> CurrentReach()`
  - `(float min, float max)[] Preview(BroadcastPlan plan)`
  - `string StartAir(BroadcastPlan plan)`: go on air. The effect lands when the broadcast ends.
  - `void CancelAir(string why)`: stop the broadcast early with no effect (seizure, curfew, or the player pulls the plug).

**ColourFlowDemo.cs**
- `class SignalState.Broadcast.ColourFlowDemo` : `MonoBehaviour`: style-test helper: loops one house's colour from grey to full and back so the colour-flow animation can be judged (Art Bible §15).

**HouseDelta.cs**
- `struct SignalState.Broadcast.HouseDelta`: how much one house's Support changed in a broadcast (for the floating numbers).
  - `HouseView house`
  - `float delta`
  - `HouseDelta(HouseView house, float delta)`

**HouseRegistry.cs**
- `class SignalState.Broadcast.HouseRegistry` : `MonoBehaviour`: the district's list of houses; answers "which households hear a broadcast from here, and how clearly".
  - `IReadOnlyList<HouseView> Houses`
  - `void SetHouses(List<HouseView> list)`
  - `List<ReachEntry> Reach(Vector3 from, float range)`: households within range, with Clarity falling off with distance (1 at the boat, 0 at the edge).

**HouseView.cs**
- `class SignalState.Broadcast.HouseView` : `MonoBehaviour`: shows one household's opinion on its house: Returning Colour, the porch lantern and shutters (GDD §5.4, Art Bible §4).
  - `int HouseholdId`
  - `void Configure(GameSession gameSession, int id, Renderer bodyRenderer, Renderer lanternRenderer, GameObject shutterObject, Color colour)`: set by the authoring tool when the house is placed.
  - `void SetPreview(float saturation, bool lanternLit, bool shuttersClosed)`: store the Edit Mode look (authoring tool: Day 1 Support and Fear).
  - `static float SaturationFor(float support, float fear)`: the Art Bible §4.1 rule from Support and Fear to saturation.
  - `void SetHighlight(float clarity)`: glow while the house is inside the broadcast range (radio desk open or on air).
  - `void SetTargetSaturation(float saturation)`: drive the colour without a campaign (style test, previews). The campaign overrides it on its next refresh.
  - `void SetSaturationNow(float saturation)`: set the shown colour immediately (Edit Mode previews and screenshots).
  - `void DrainColour(float seconds = 1.5f)`: a searchlight passes: colour drops by half for 1.5 s (Art Bible §4.3).

## `Assets/_Game/Scripts/Core/`

**AntiAliasingMode.cs**
- `enum SignalState.Core.AntiAliasingMode`: the camera's edge smoothing (GDD §18.3, Graphics).

**CampaignRunner.cs**
- `class SignalState.Core.CampaignRunner` : `MonoBehaviour`: runs the campaign in play: owns the , the day clock (06:00–21:00), the night, custody skips and dawn autosaves.
  - `Campaign Campaign`
  - `float Hour`
  - `bool IsNight`
  - `bool Paused`: True while anything holds the clock (War Room, dialogue, menus, focus loss). See .
  - `float DisplayHour`: Hour shown by the lighting; a story scene can override it (e.g. the night Prologue).
  - `float HourOverride`: −1 = follow the clock. Set by the story for scenes at another time of day.
  - `float FogOverride`: Fog end distance forced by a set piece (the fog chase), or −1 for the normal fog.
  - `bool CustodyDay`: True on a day Wren spends in custody (GDD §10.6): the boat is idle and the day is played in the cell.
  - `bool SliceFinished`
  - `int LastPlayableDay`: The last day this build can play; the HUD shows it once the slice has ended.
  - `NightReport LastNight`
  - `int PresentDistrict`: The simulation district the Lantern is in (set by the district scene's boat), or −1. Heat cools more slowly there (GDD §6.5).
  - `event Action Changed`: Raised after any change to the campaign state (houses, HUD and lens refresh on it).
  - `event Action<BroadcastResult, Vector3, int> Broadcasted`
  - `event Action NightStarted`
  - `event Action<NightReport> Dawned`
  - `event Action<int> Captured`
  - `event Action CustodyDawn`: Raised at dawn of each custody day, after .
  - `void Hold(object key)`: stop the clock and the boat until is called with the same key.
  - `void Release(object key)`
  - `BroadcastResult Broadcast(BroadcastPlan plan, IReadOnlyList<ReachEntry> reach, int district, Vector3 from)`: air a broadcast from a world position and raise events (Heat makes DF boats react).
  - `void Capture()`: a patrol seized the Lantern: custody starts and the day ends (GDD §7.3, §10.6).
  - `event Action Towed`: Raised when the hull gives out and the Lantern is towed home (GDD §7.1).
  - `void TowHome()`: the hull is at 0 (GDD §7.1): the boat does not sink; it is towed home, which costs the rest of the day.
  - `void BeginNight()`: curfew: the day phase ends and the War Room opens.
  - `NightReport EndNight()`: after the War Room: the regime turn, the overnight simulation and dawn.
  - `void SaveNow()`: save part-way through a day (quit to title): the hour and where the Lantern is go into the save, so Continue resumes there.
  - `void NotifyChanged()`: tell listeners the campaign changed outside a broadcast (War Room orders, influencers).

**ColourBlindMode.cs**
- `enum SignalState.Core.ColourBlindMode`: colour-blind palettes for Support colours and the opinion lens (GDD §15).

**DistrictInfo.cs**
- `class SignalState.Core.DistrictInfo` : `MonoBehaviour`: marks a district scene: which simulation district it is, and where the safehouse is.
  - `int DistrictIndex`
  - `Transform Safehouse`

**FigureIdle.cs**
- `class SignalState.Core.FigureIdle` : `MonoBehaviour`: gives a still figure a little life until characters are rigged: a slow breathing sway, and a turn to face the Lantern when it comes close.
  - `void Configure(GameSession s)`

**FrameRateProbe.cs**
- `class SignalState.Core.FrameRateProbe` : `MonoBehaviour`: technical risk test helper: measures average frame time after a warm-up and logs it (Production Roadmap P0: 600 lanterns at target frame rate).
  - `bool Done`
  - `float AverageMs`
  - `float WorstMs`

**GameBootstrap.cs**
- `class SignalState.Core.GameBootstrap` : `MonoBehaviour`: the Boot scene's job: wait for the title screen, then load the authored scenes additively in order (Core → UI → district).
  - `event System.Action Loaded`: Raised when the game scenes have loaded (the title hides).
  - `void Begin(bool continueTape)`: start loading the game: a new tape (campaign) or the autosaved one.

**GameInfo.cs**
- `class SignalState.Core.GameInfo`: one place for the game's version and build label (title screen, crash reports, save files).
  - `static string Version`: the version string from Player Settings, e.g. "0.0.1".
  - `static string VersionLabel`: the version plus "dev" in development builds and the Editor, e.g. "0.0.1-dev".

**GameSession.cs**
- `class SignalState.Core.GameSession` : `ScriptableObject`: the shared handle that lets objects in different additive scenes (district, UI) reach the live in the Core scene.
  - `GameplayTuning Tuning`: The real-time tuning asset; the code defaults if none is linked (test scenes).
  - `CampaignRunner Runner`
  - `LensMode Lens`
  - `GameObject PlayerBoat`: The player's boat (district scene), for the UI in another scene.
  - `event Action<CampaignRunner> RunnerReady`: Raised when the Core scene's runner has created or loaded the campaign.
  - `event Action<LensMode> LensChanged`
  - `void Register(CampaignRunner runner)`
  - `void Unregister(CampaignRunner runner)`
  - `void RegisterPlayerBoat(GameObject boat)`
  - `GameSettings Settings`: Player preferences, loaded from disk on first use.
  - `event Action<GameSettings> SettingsChanged`
  - `void SaveSettings()`: write the settings to disk and tell listeners (UI scale, outlines, palettes, bindings).
  - `IStoryPlayer Story`: The story player in the Core scene (Ink), or null in test scenes.
  - `void RegisterStory(IStoryPlayer story)`
  - `System.Collections.Generic.IReadOnlyList<WorldLabel> Labels`: World labels (seat names, influencer flags) currently in loaded scenes, for the UI overlay.
  - `event Action LabelsChanged`
  - `void RegisterLabel(WorldLabel label)`
  - `void UnregisterLabel(WorldLabel label)`
  - `void SetLens(LensMode mode)`
  - `void WhenReady(Action<CampaignRunner> action)`: call now if the runner exists, otherwise when it arrives.

**GameSettings.cs**
- `class SignalState.Core.GameSettings`: player preferences: display, graphics, camera, controls, audio and accessibility (GDD §15, §18.3). Saved as JSON next to the save files, never inside a campaign save.
  - `const string FileName`
  - `WindowMode windowMode`
  - `int resolutionWidth`
  - `int resolutionHeight`
  - `bool vSync`
  - `int frameLimit`
  - `GraphicsQuality graphics`
  - `bool graphicsCustom`
  - `AntiAliasingMode antiAliasing`
  - `ShadowLevel shadows`
  - `bool postProcessing`
  - `bool invertLookY`
  - `bool invertLookX`
  - `bool cameraShake`
  - `bool reducedMotion`
  - `string bindingOverrides`
  - `bool toggleInsteadOfHold`
  - `bool subtitles`
  - `bool speakerNames`
  - `bool dyslexiaFont`
  - `bool highContrast`
  - `ColourBlindMode colourBlind`
  - `bool relaxedTimers`
  - `bool pauseOnFocusLoss`
  - `void ResetTab(SettingsTab tab)`: put one tab of the settings screen back to its defaults (GDD §18.3), leaving the other tabs alone.
  - `static string FilePath`
  - `static GameSettings Load()`
  - `void Save()`

**GameplayTuning.cs**
- `class SignalState.Core.GameplayTuning` : `ScriptableObject`: the tuning source for everything that runs in real time: the day clock, the Lantern's handling, patrol senses, gadgets, air times and the duel timer.
- `class SignalState.Core.DayTuning`: The day clock (GDD §3.2).
  - `float realMinutesPerDay`
  - `float dayStartHour`
  - `float curfewHour`
  - `int lastPlayableDay`
- `class SignalState.Core.BoatTuning`: The Lantern's engine, rudder and sail (GDD §7.1). Arrays are indexed by speed notch: Slow, Cruise, Full.
  - `float[] gearSpeed`
  - `float[] gearNoise`
  - `float[] gearFuelPerSecond`
  - `float reverseSpeed`
  - `float reverseNoise`
  - `float reverseFuelPerSecond`
  - `float acceleration`
  - `float brakeAcceleration`
  - `float coastDrag`
  - `float turnDegreesPerSecond`
  - `float lateralGrip`
  - `float sailMaxSpeed`
  - `float noGoDegrees`
  - `float reefFuelCost`
  - `float reefCooldown`
  - `float talkDistance`
- `class SignalState.Core.PatrolTuning`: Patrol senses, speeds and the Seize meter (GDD §7.3), and the DF boats' aim.
  - `float coneDegrees`
  - `float dayRange`
  - `float nightRange`
  - `float duskHour`
  - `float patrolSpeed`
  - `float chaseSpeed`
  - `float suspicionSeconds`
  - `float loseAfterSeconds`
  - `float seizeDistance`
  - `float seizeSeconds`
  - `float wantedSightFactor`
  - `float fogSightFactor`
  - `float dfError`
  - `float lockdownSuspicionStart`
- `class SignalState.Core.MineTuning`: Sea mines (GDD §7.3).
  - `float visibleRange`
  - `float lookoutRange`
  - `float kick`
- `class SignalState.Core.TowerTuning`: Harbour searchlight towers (GDD §7.3).
  - `float range`
  - `float coneDegrees`
  - `float sweepDegrees`
  - `float sweepsPerMinute`
  - `float tiltDegrees`
  - `float turnSeconds`
  - `float reportEverySeconds`
- `class SignalState.Core.GadgetTuning`: Deck gadgets (GDD §7.7).
  - `float decoyRadius`
  - `float decoySeconds`
  - `float decoyLifetime`
  - `float jamRange`
  - `float jamSeconds`
- `class SignalState.Core.AirTuning`: Going on air (GDD §6.1) and the Tea Duel (GDD §10.7).
  - `float range`
  - `float[] airSeconds`
  - `float teaStepSeconds`
- `class SignalState.Core.CameraTuning`: The chase camera's free look at sea (GDD §18.3).
  - `float mouseDegreesPerPixel`
  - `float stickDegreesPerSecond`
  - `float pitchDown`
  - `float pitchUp`
  - `float returnDelay`
  - `float returnDegreesPerSecond`

**GraphicsQuality.cs**
- `enum SignalState.Core.GraphicsQuality`: the player's graphics tier (GDD §19.4): Low is the Minimum-spec target, High the Recommended one.
- `class SignalState.Core.GraphicsQualityLevels`: the Unity quality level (Project Settings > Quality) behind each .
  - `static readonly string[] Names`
  - `static void ApplyPreset(GameSettings settings)`: write the preset's own values into the detail rows (render scale, anti-aliasing, shadows) of (GDD §18.3).
  - `static float ShadowShare(ShadowLevel level)`: The share (0..1) of the preset's shadow distance that draws.
  - `static int IndexOf(GraphicsQuality tier)`: The index of the tier's quality level, or -1 if the project has no level of that name.

**IStealthTarget.cs**
- `interface SignalState.Core.IStealthTarget`: what patrols need to know about the thing they hunt (the Lantern), without depending on the boat code.

**IStoryPlayer.cs**
- `interface SignalState.Core.IStoryPlayer`: what gameplay code needs from the story player (Ink, in the Narrative assembly) without depending on it.

**LensMode.cs**
- `enum SignalState.Core.LensMode`: what the opinion lens paints on houses (GDD §5.4 opinion lens; debug overlay in P0).

**LensPalette.cs**
- `class SignalState.Core.LensPalette`: the two-ended colour pairs used by the opinion lens, per colour-blind mode (GDD §15). Never red against green.
  - `static (Color positive, Color negative) Pair(ColourBlindMode mode)`: (for, against) colours: Support for/against Lantern Radio, registered/unregistered.

**SaveSystem.cs**
- `class SignalState.Core.SaveSystem`: versioned JSON saves of the campaign (GDD §19.1–19.2).
  - `const string Extension`
  - `static string ToJson(CampaignState state)`
  - `static CampaignState FromJson(string json)`
  - `static string PathFor(string slot)`
  - `static void Save(CampaignState state, string slot)`
  - `static bool TryLoad(string slot, out CampaignState state)`

**SettingsTab.cs**
- `enum SignalState.Core.SettingsTab`: the tabs of the settings screen (GDD §18.3); also the unit of "Restore defaults".

**ShadowLevel.cs**
- `enum SignalState.Core.ShadowLevel`: how far shadows are drawn, as a share of the graphics preset's own distance (GDD §18.3, Graphics).

**SimConfigAsset.cs**
- `class SignalState.Core.SimConfigAsset` : `ScriptableObject`: the tuning source for the simulation: a ScriptableObject wrapping .
  - `SimConfig Config`
  - `SimConfig CreateRuntimeCopy()`: a deep copy, so a running campaign can't change the asset on disk.
  - `void ResetTo(Difficulty difficulty)`: fill the GDD defaults for a difficulty (used by the editor when creating assets).

**SkyDome.cs**
- `class SignalState.Core.SkyDome` : `MonoBehaviour`: keeps the banded sky dome (SignalState/Sky shader) centred on the camera, so the sky never gets closer.

**TimeOfDayLighting.cs**
- `class SignalState.Core.TimeOfDayLighting` : `MonoBehaviour`: dawn / day / dusk / night lighting from the campaign hour (Art Bible §6): sun colour and angle, ambient, fog, sky bands, clouds, sea tones, night emissives and the night post-processing blend.
  - `float PreviewHour`
  - `Volume NightVolume`: The Volume whose weight follows the night amount (set by the scene builder).
  - `void UseDefaultPalette()`: fill the gradients with the Art Bible palette (also used by the scene builder).
  - `void Apply(float hour)`: light the scene for an hour of the day (06:00 = 0, 21:00+ = night).

**WindowMode.cs**
- `enum SignalState.Core.WindowMode`: how the game window is shown (GDD §18.3, Display).

**WorldLabel.cs**
- `class SignalState.Core.WorldLabel` : `MonoBehaviour`: marks a point in the world that the UI labels on screen: a seat (constituency) name with its current lean, or an influencer's flag house.
- `enum SignalState.Core.Kind`

## `Assets/_Game/Scripts/Editor/`

**ArtKit.cs**
- `class SignalState.Editor.ArtKit`: procedural, vertex-coloured models in the Clear-Line Noir style (Art Bible §3, §5): house variants, island terrain, shore foam, the pier and props, boat hulls. Saved as mesh assets so scenes and prefabs reference them.
  - `const string MeshDir`
  - `static readonly Color Wall`
  - `static readonly Color RoofRed`
  - `static readonly Color DoorBlue`
  - `static readonly Color Trim`
  - `static readonly Color Leaf`
  - `static readonly Color Sand`
  - `static readonly Color Wood`
  - `static readonly Color Ink`
  - `static readonly Color Paper`
- `class SignalState.Editor.Builder`: collects flat-shaded faces with vertex colours and writes a Mesh.
  - `Matrix4x4 Transform`
  - `bool Inverted`: Reverse the winding of the faces that follow (for shapes listed inside-out).
  - `void Face(Color col, params Vector3[] p)`: A flat polygon (convex; listed so that Cross(p1 - p0, p2 - p0) points outward).
  - `int Vertex(Vector3 p, Vector3 n, Color col)`: A smooth vertex (terrain): add vertices, then triangles by index.
  - `void Triangle(int a, int b, int c)`
  - `void Box(Vector3 centre, Vector3 size, Color col, Color? top = null)`
  - `void Gable(Vector3 baseCentre, float width, float depth, float rise, float thickness, Color roof, Color gable, bool ridgeAlongZ, int tileSeed = -1)`: A gable roof: ridge along x (gables at ±x) or along z when .
  - `void Prism(Vector3 baseCentre, float radius, float height, int sides, Color col, float topScale = 1f, Color? cap = null, bool? smooth = null)`: An n-sided prism (posts, trunks, barrels), optionally tapering to .
  - `void Blob(Vector3 centre, Vector3 radii, Color col, int seed, int segs = 12, int rings = 7, float lumps = 0.34f)`: A smooth, slightly lumpy ball (tree crowns, bushes): rounded normals, one flat colour.
  - `void Bar(Vector3 from, Vector3 to, float thickness, Color col)`: A thin square bar between two points (rigging, braces, rails).
  - `void Crate(Vector3 baseCentre, float size, Color col, float yaw = 0f)`: A wooden crate standing on , with corner posts and edge slats.
  - `void Barrel(Vector3 baseCentre, float radius, float height, Color col)`: A barrel standing on : bulged staves and two dark hoops.
  - `Mesh Save(string name)`
- `struct SignalState.Editor.Win`

**AudioLinker.cs**
- `class SignalState.Editor.AudioLinker`: links generated or recorded audio files to the game: cue clips by file name into AudioCues.asset, voice lines by key into VoiceLines.asset, and sets import settings per kind.
  - `const string AudioRoot`
  - `const string CuesPath`
  - `const string VoicesPath`
  - `static string LinkAll()`

**BalanceBotRunner.cs**
- `class SignalState.Editor.BalanceBotRunner`: runs the balance bot from the Editor and writes Docs/reports/BALANCE_REPORT.md.
  - `const int RunsPerStrategy`
  - `const string ReportPath`
  - `static void RunFromMenu()`
  - `static string Run(int runs)`: The report text (also written to disk).

**BuildScript.cs**
- `class SignalState.Editor.BuildScript`: one-command, versioned Windows builds (Production Roadmap, Phase F and P5).
  - `static void BuildWindowsDevelopment()`
  - `static void BuildWindowsRelease()`
  - `static void BuildWindowsReleaseCli()`: command-line entry point for batch-mode release builds; exits with code 1 on failure.
  - `static bool BuildWindows(bool development)`: build a Windows 64-bit player.

**CastSceneSetup.cs**
- `class SignalState.Editor.CastSceneSetup`: puts the named people of Act I into the saved scenes: each influencer of Fisher's Reach outside their flag house, Amos by the map table in the lighthouse, and the live seat flags on that table (GDD §9.1).
  - `static void RunOnSavedScenes()`
  - `static void District()`: stand each influencer beside their own door, on the side away from the flag, facing the channel the boat comes from.
  - `static void Lighthouse()`: Amos by the map table, and the seat flags on the chart with the that colours them.

**CodeMapGenerator.cs**
- `class SignalState.Editor.CodeMapGenerator`: writes Docs/ai/CODEMAP.md, a one-page map of every game script (types, public members, their doc summaries), so AIs don't have to open every file.
  - `static void GenerateFromMenu()`: manual trigger from the menu; logs the result.
  - `static void Generate(bool log)`: build the markdown and write it if it changed.

**FishersReachArt.cs**
- `class SignalState.Editor.FishersReachArt`: the Fisher's Reach art pass (Art Bible §3–§7): art materials, prop prefabs, house variants, island terrain with beaches and hills, shore foam, piers, moored boats, trees, rocks, quay clutter, lamp posts and the banded...
  - `const string Mats`
  - `const string PrefabDir`
  - `static readonly Vector3 LighthousePoint`
  - `static Material Kit(string name, float outline, bool vertexColour = true, Color? emission = null, bool nightOnly = false, string shader = "SignalState/Toon")`
  - `static void Materials()`: create or update every art material (house body uses M_House so HouseView's tint and saturation drive it).
  - `static Material M(string name)`
  - `static GameObject HouseRoot(Material lanternMat, Material shutterMat)`: the house prefab's art: body (variant 0), glowing windows, porch lantern and shutters, with the child names HouseView and HouseholdAuthoring look up.
  - `static void ApplyVariant(HouseView view, int variant)`: give a placed house one of the variants (prefab override of the body and window meshes).
  - `static void BuildPrefabs()`: the set-dressing prefabs (pier, dinghies, trees, rocks, quay clutter, lamp post).
  - `static void BuildLandmarkPrefabs()`: the town landmark prefabs that places (meeting hall, windmill, net loft, well, market stall, net rack, quay).
  - `static void BuildCoverPrefabs()`: the ground-cover prefabs (bushes, grass clumps, field fence) that scatters.
  - `static GameObject Place(string prefab, Transform parent, Vector3 pos, Quaternion rot, float scale = 1f)`
  - `static float[] Island(string name, Transform parent, Vector3 centre, float radius, IList<Vector3> flat, int seed)`: one island: terrain mesh (collider, not walkable for regime boats), foam band, and its record for dressing.
  - `static void Dress(Transform parent, Vector3 centre, float[] coast, IList<Vector3> houses, int seed, bool pier)`: dress one island: a pier with moored dinghies and lamps facing the channel, quay clutter, lamp posts among the houses, trees on open ground and rocks on the shore.
  - `static void GroundCover(Transform island, Vector3 centre, float[] coast, IList<Vector3> houses, int seed)`: scatter bushes (beside houses and in the open), clumps of long grass and a few lengths of field fence over one island, clear of houses and of the island's other dressing.
  - `static int KindAt(Vector3 centre)`: which of the four Fisher's Reach island shapes stands at a position (ArtKit island kinds: 0 Lighthouse Point, 1 Gull Haven, 2 Netmakers' Row, 3 Kettle Isle).
  - `static void BuildIsland(Transform world, string name, Vector3 centre, float radius, IList<Vector3> houses, int meshSeed, int dressSeed)`: build or rebuild one town island in the open scene: its shaped terrain with lanes, foam, dressing, ground cover and landmarks.
  - `static void RebakeSeaNavMesh()`: bake the sea NavMesh the regime boats sail on again, after the islands' coasts have changed, and store it at the same asset path.
  - `static void ReshapeIslands()`: give the islands of the open district scene their shapes (arms, spits, ridges, lanes) and landmarks without rebuilding the scene or moving a house.
  - `static void AddColourDetails(GameObject house)`: add the three parts that appear as a home's colour returns (Art Bible §4.2) to a house root, and hand them to its HouseView.
  - `static void BuildCastPrefabs()`: one prefab per named character of Act I (), named Cast_&lt;name&gt;, with the idle behaviour; the islander prefabs get the same behaviour.
  - `static void AddWren(Transform boat)`: stand Wren on the Lantern's foredeck (a still figure until characters are rigged).
  - `static void AddRefitParts(Transform boat, GameSession session)`: give the Lantern its refit parts (GDD §7.5) and the that shows them by stage.
  - `static void BuildSeaPrefabs()`: the sea-dressing prefabs: the wreck that marks a salvage ground and the regime's searchlight tower.
  - `static void AddBoatFoam(Transform boat, float halfBeam, float sternZ, float bowZ)`: give a boat its foam: a wake of flat foam patches behind the stern and spray at the bow (Art Bible §11), driven by .
  - `static void UpgradePrefabs()`: bring the saved house and boat prefabs up to the current art kit without rebuilding the scenes: colour-stage details on the house, Wren on the Lantern, wake and spray on every boat.
  - `static void RefreshIslands()`: bring the open district scene up to the current art kit without rebuilding it: repaint every island's ground masks, switch the islands to the island material, and re-scatter the ground cover.
  - `const string NightProfilePath`
  - `static void PostFX(Camera cam)`: switch a world camera to the game's look: post-processing on (the base profile is the URP asset's default volume profile, PP_Base) and SMAA.
  - `static Volume NightVolume()`: the global Volume with the night look (PP_Night); TimeOfDayLighting fades its weight in as night falls.
  - `static void SkyDome(Camera cam)`: the banded sky dome that follows the camera (one per scene with a world camera).

**HouseholdAuthoring.cs**
- `class SignalState.Editor.HouseholdAuthoring`: Edit Mode tool that places a district's households as house prefabs, links each to its simulation household, and validates the result (Production Roadmap P0 "HouseholdAuthoring").
  - `const string HousePrefabPath`
  - `const string SessionPath`
  - `const ulong DefaultSeed`
  - `static void PlaceInOpenScene()`
  - `static void ValidateOpenScene()`
  - `static List<HouseView> Place(DistrictInfo district, ulong seed, float innerRadius, float outerRadius)`: place one house per household around the constituency anchors (golden-angle spiral between two radii).
  - `static bool Validate(DistrictInfo district)`: check every household of the district has exactly one house, ids are in range, and houses stand on land.

**InteriorArt.cs**
- `class SignalState.Editor.InteriorArt`: modelled interiors in the Clear-Line Noir style (Art Bible §5, §7): room shells (plank floors, wainscot, beams, windows) and furniture, as vertex-coloured mesh assets.
  - `static readonly Color Plaster`
  - `static readonly Color Panel`
  - `static readonly Color PlankA`
  - `static readonly Color RegimeLow`
  - `static readonly Color StoneA`
- `enum SignalState.Editor.Style`: The three looks a room shell can have.

**P0SceneBuilder.cs**
- `class SignalState.Editor.P0SceneBuilder`: Edit Mode generator for the P0 grey-box: materials, prefabs, data assets and the Boot / Core / UI / District_FishersReach / Test_StyleTest / Test_LanternStress scenes.
  - `static readonly string[] SceneNames`: The scenes this builder generates.
  - `static void BuildAll()`
  - `static bool Build(HashSet<string> build, bool rebuildPrefabs)`: generate the named grey-box scenes, and the prefabs they are made of when asked or when one is missing.

**QualityTierSetup.cs**
- `class SignalState.Editor.QualityTierSetup`: makes the Low and Medium graphics tiers (GDD §19.4): a render pipeline asset for each, copied from the PC one, and a quality level that uses it.
- `struct SignalState.Editor.Tier`

**RegimeSceneSetup.cs**
- `class SignalState.Editor.RegimeSceneSetup`: adds the regime's fixed pieces to a district scene (GDD §6.5, §7.3): searchlight towers on the harbour shores, the Lockdown posts on the sea exits, and the that links them to the boats.
  - `static void RunOnSavedScene()`
  - `static void District(int districtIndex)`

**SceneBuildChoice.cs**
- `class SignalState.Editor.SceneBuildChoice`: decides which generated scenes a builder run may write, so a rebuild never wipes hand edits by accident.
  - `const string Scenes`
  - `static bool Exists(string scene)`
  - `static HashSet<string> Missing(IEnumerable<string> scenes)`: The scenes of the list that are not on disk yet.
  - `static HashSet<string> All(IEnumerable<string> scenes)`
  - `static bool Ask(IReadOnlyList<string> scenes, out HashSet<string> build, out bool rebuildPrefabs)`: ask the user what a full build may write.
  - `static bool ConfirmOne(string scene)`: True if the user agreed to replace one scene.

**SettingsSceneSetup.cs**
- `class SignalState.Editor.SettingsSceneSetup`: adds the objects the settings screen needs (GDD §18.3) to authored scenes: the title's settings panel (Boot), the brightness volume (UI) and the chase camera control (district).
  - `static void RunOnSavedScenes()`
  - `static void Boot()`: the title screen gets its own settings panel and a display-only applier.
  - `static void UI()`: a global volume whose post exposure is the Brightness setting, linked on the UI scene's applier.
  - `static void District()`: the sea chase camera gets the control that applies field of view, distance and free look.

**SimConfigAssetCreator.cs**
- `class SignalState.Editor.SimConfigAssetCreator`: creates one SimConfig asset per difficulty with the GDD defaults.
  - `const string Folder`
  - `static void CreateAll()`
  - `const string TuningPath`
  - `static GameplayTuning LinkTuning(GameSession session)`: make sure the real-time tuning asset exists and the session asset points at it.
  - `static void ResetAll()`: write the C# defaults (the GDD's numbers) into every SimConfig asset, discarding any tuning in them.

**StoreMedia.cs**
- `class SignalState.Editor.StoreMedia`: store-page media from the running game (in-game shots only: user decision 2026-12-19): stills at Epic's sizes, the title logo, and the district's look (hour, lanterns).
  - `const string OutDir`
  - `const int OverlayLayer`
  - `static readonly Color Amber`
  - `static readonly Color Paper`
  - `static string FullPath(string file)`
  - `static void SetHour(float hour)`: stop the clock (no dawn, no autosave) and light the world for an hour (22+ = night).
  - `static void ReleaseClock()`
  - `static int SetSupport(float share)`: make a share of the district support Wren (colour returns, porch lanterns light), chosen evenly by house id.
  - `static string Still(string file, int width, int height, Vector3 position, Vector3 lookAt, float fov, string title = null, string subtitle = null, float titleScale = 1f)`: render the game camera from a viewpoint to a file at an exact size (2× supersampled), optionally with the title lettering.
  - `static string Logo(string file = "logo_960x540.png", int width = 960, int height = 540)`: the product logo: title lettering on a transparent background (Epic: 960×540 PNG).
  - `static GameObject Lettering(Camera cam, int width, int height, string title, string subtitle, float scale, bool band)`: a canvas drawn by the given camera: title, subtitle and (for photos) a soft dark band behind them.
  - `static void Style(TextMeshProUGUI t, string text, float size, Color colour, FontStyles style, float spacing)`
  - `static void Stretch(RectTransform rt, float centreY, float height, float width)`: a full-width strip centred at a height (0 = bottom, 1 = top).
  - `static Texture2D Render(Camera cam, int width, int height, int supersample, bool alpha)`: render a camera to a texture of the exact size; renders larger and filters down.
- `class SignalState.Editor.CameraOverride` : `System.IDisposable`: take the main camera for a shot and give it back afterwards (Cinemachine brain off meanwhile).
  - `CameraOverride(Camera cam, Vector3 position, Vector3 lookAt, float fov)`
  - `void Place(Vector3 position, Vector3 lookAt, float fov)`
  - `void Dispose()`

**StoryCompiler.cs**
- `class SignalState.Editor.StoryCompiler`: compiles the Ink story (SignalState.ink and its INCLUDEs) to SignalState.json, which the StoryDirector plays.
  - `const string InkFolder`
  - `const string MasterFile`
  - `const string JsonPath`
  - `static bool Compile()`

**TrailerRecorder.cs**
- `class SignalState.Editor.TrailerRecorder`: records a trailer from the running game, shot by shot, to an MP4 at Epic's carousel spec (1920×1080, 30 fps, H.264 + AAC stereo 48 kHz).
- `class SignalState.Editor.Shot`: One shot: a camera move over , with the world's hour and support, an optional boat move and an optional caption or title card.
  - `float seconds`
  - `Vector3 camFrom, camTo, lookFrom, lookTo`
  - `float fov`
  - `float hour`
  - `float supportFrom`
  - `bool moveBoat`
  - `Vector3 boatFrom, boatTo`
  - `string caption`
  - `string title, subtitle`
  - `bool black`

**VerticalSliceBuilder.cs**
- `class SignalState.Editor.VerticalSliceBuilder`: Edit Mode generator for the P1 vertical slice. It runs the P0 grey-box build, then adds the story systems, the title screen, the settings menu, the Cinemachine chase camera, the Act I set pieces (lighthouse, cave, buo...
  - `static readonly int[] WreckAt`: Wrecks: which salvage ground each one marks, where it lies from the flotsam, and its heading.
  - `static readonly Vector3[] WreckOffset`
  - `static readonly float[] WreckYaw`
  - `const float PrologueStartOut`: The Prologue start: metres out from the cave mouth, and the bow's heading (west-south-west, along the shore toward the first buoy).
  - `static readonly Vector3 PrologueStartHeading`
  - `static IReadOnlyList<string> SceneNames`: Every scene the P1 build generates: the grey-box scenes and the interiors.
  - `static void BuildAll()`
  - `static void Build(HashSet<string> build, bool rebuildPrefabs)`: generate the named scenes (grey-box layer, then the vertical-slice layer on top) and leave every other scene untouched.
  - `static void BuildLandmarkInteriors()`: add the landmark interiors to a project that is already built, without rebuilding the other scenes: build Int_Landmarks, add it to the build list, and teach the Core scene's InteriorDirector its three spots.

## `Assets/_Game/Scripts/Narrative/`

**ActOneBeats.cs**
- `class SignalState.Narrative.ActOneBeats`: decides which Ink knots play for a trigger in the Prologue and Act I (Docs/Narrative/INK_CONTRACT.md).
  - `static readonly Dictionary<string, string> FirstMeeting`: First-meeting knot for each Fisher's Reach constituency's influencer.
  - `static List<string> Pick(StoryTrigger trigger, int day, Func<string, int> played, bool shaken = false, int captures = 0, string talkConstituency = "")`: the knots to play now.

**AudioCueLibrary.cs**
- `class SignalState.Narrative.AudioCueLibrary` : `ScriptableObject`: audio clips for story cues (#music:, #sfx:, #vo: tags), by id.
- `struct SignalState.Narrative.Cue`

**ComicPanelLibrary.cs**
- `class SignalState.Narrative.ComicPanelLibrary` : `ScriptableObject`: the art for comic story panels (#panel:&lt;id&gt; tags), by id.
- `struct SignalState.Narrative.Entry`

**InteriorDirector.cs**
- `class SignalState.Narrative.InteriorDirector` : `MonoBehaviour`: shows interiors behind the story and the War Room: the lighthouse at night, the cell in custody, the interrogation room, the 2008 archive, and the town landmarks (meeting hall, windmill, net loft).
- `struct SignalState.Narrative.Mapping`

**InteriorSet.cs**
- `class SignalState.Narrative.InteriorSet` : `MonoBehaviour`: the camera spots of an interior scene (Int_Lighthouse, Int_InterrogationRoom, Int_Archive, Int_Landmarks), by the names the story uses in #scene: tags.
- `struct SignalState.Narrative.Spot`

**SetPieceDirector.cs**
- `class SignalState.Narrative.SetPieceDirector` : `MonoBehaviour`: the district side of story set pieces: sailing objectives (), the Prologue's night start at the cave, the fog chase with Varro's cutter, and the first-broadcast event.
  - `void Configure(GameSession s, StoryGoal[] storyGoals, Transform start, PatrolAI varro)`

**StoryAudio.cs**
- `class SignalState.Narrative.StoryAudio` : `MonoBehaviour`: plays story audio: music cues (cross-faded), effects, and the voice of each spoken line, at the player's volume settings.
  - `bool MusicActive`: True while a story music cue is playing (gameplay music stays quiet).

**StoryChoice.cs**
- `struct SignalState.Narrative.StoryChoice`: a choice as the UI shows it, with its Voice cost and duel answer type from choice tags (Ink contract).
  - `readonly int index`
  - `readonly string text`
  - `readonly int voiceCost`
  - `readonly string answer`: "truthful", "evasive", "defiant", "lie" or "" (GDD §10.7).
  - `readonly bool enabled`
  - `StoryChoice(int index, string text, int voiceCost, string answer, bool enabled)`
  - `static StoryChoice From(int index, string text, IReadOnlyList<string> tags, float voice)`

**StoryDirector.cs**
- `class SignalState.Narrative.StoryDirector` : `MonoBehaviour, IStoryPlayer`: plays the Ink story: picks scenes for campaign moments (), steps through lines and choices, runs the external functions and raises presentation tags.
  - `IReadOnlyDictionary<string, string> StickyTags`: Tags still in force in the open scene, for listeners that start after the story does (district set pieces).
  - `bool IsPlaying`
  - `int EndedFrame`
  - `bool Waiting`
  - `string CurrentKnot`
  - `string WaitingFor`: The event the story is waiting for while suspended (e.g. "arrived_bay"), or "".
  - `bool DuelActive`
  - `float TeaCooling`: 0..1 how cold the tea is within the current step (for the tea timer UI).
  - `int Pressure`
  - `int Composure`
  - `event Action<string> SceneStarted`
  - `event Action<StoryLine> LineShown`
  - `event Action<IReadOnlyList<StoryChoice>> ChoicesShown`
  - `event Action<string, string> TagRaised`: Presentation tags (key, value): card, title, panel, scene, sail, fog, credits, duel, sfx, music, vo, objective.
  - `event Action Hidden`: The story paused for the player (sailing objective) or finished: hide the dialogue.
  - `event Action<string> SceneEnded`
  - `void WriteSave()`: put the open scene (if any) into the campaign state, so a save made now resumes it.
  - `void TalkToInfluencer(int influencerId)`: talk to an influencer: their first scene, or the general conversation.
  - `void RaiseEvent(string name)`: the world tells the story something happened; resumes a matching #wait:.
  - `void Play(string knot)`: play a knot now, or after the current scene.
  - `void Advance()`: the player moves on from the current line.
  - `void Choose(int index)`: pick a choice (ignored if it costs more Voice than Wren has).

**StoryGoal.cs**
- `class SignalState.Narrative.StoryGoal` : `MonoBehaviour`: a place the story sends the boat to (the bay in the Prologue, the cave in the fog chase, the reeds fuel dump). Reaching it raises a story event.
  - `string EventName`
  - `void Configure(string evt, float r, bool stop, GameObject markerObject)`
  - `void SetActive(bool active)`
  - `bool Reached(Vector3 boat, float speed)`: True when the boat is inside the goal (and stopped if required).

**StoryLine.cs**
- `struct SignalState.Narrative.StoryLine`: one line of the story as the UI shows it: speaker (empty for narration), text and tags.
  - `readonly string speaker`
  - `readonly string text`
  - `readonly IReadOnlyList<string> tags`
  - `StoryLine(string speaker, string text, IReadOnlyList<string> tags)`
  - `bool IsNarration`
  - `static StoryLine Parse(string raw, IReadOnlyList<string> tags)`: split "Name: text" into speaker and text (Ink contract, "Lines").

**StoryTags.cs**
- `class SignalState.Narrative.StoryTags`: parse Ink tags of the form "key:value" or "key" (Ink contract, "Tags").
  - `static (string key, string value) Split(string tag)`

**StoryTrigger.cs**
- `enum SignalState.Narrative.StoryTrigger`: moments when the story may start a scene (Ink contract, "Knots the game calls").

**VoiceKey.cs**
- `class SignalState.Narrative.VoiceKey`: the stable key of a spoken story line, used to find its voice clip without line IDs in the Ink files.
  - `static string For(string speaker, string text)`

**VoiceLibrary.cs**
- `class SignalState.Narrative.VoiceLibrary` : `ScriptableObject`: voice clips for story lines, by .
- `struct SignalState.Narrative.Line`

**WarRoomTable.cs**
- `class SignalState.Narrative.WarRoomTable` : `MonoBehaviour`: the 3D map on the War Room table (GDD §9.1): one flag per seat of the district, coloured by the last published newspaper poll.
  - `void Configure(GameSession gameSession, Renderer[] seatFlags, int[] seatIds)`

## `Assets/_Game/Scripts/Regime/`

**DFBoat.cs**
- `class SignalState.Regime.DFBoat` : `MonoBehaviour`: a direction-finding boat: cannot see Wren, but hears broadcasts and goes to the triangulated position (GDD §6.5, §7.3).
  - `void Configure(GameSession s, int districtIndex, int dfOrder)`

**GadgetLauncher.cs**
- `class SignalState.Regime.GadgetLauncher` : `MonoBehaviour`: fires the Lantern's deck gadgets: the Decoy Buoy and the Jammer (GDD §7.7). Uses per day come from the campaign.
  - `event Action<string> Fired`: Raised with a short message for the HUD ("Decoy Buoy dropped", "No uses left today").
  - `Gadget? InSlot(int slot)`: The unlocked gadget in a mount slot (0-based), or null.
  - `void Fire(int slot)`: fire the gadget in a mount slot.
  - `static string Name(Gadget g)`

**PatrolAI.cs**
- `class SignalState.Regime.PatrolAI` : `MonoBehaviour`: a regime patrol cutter: NavMesh route, vision cone, hearing, alert states and the Seize meter (GDD §7.3).
  - `PatrolState State`
  - `float Suspicion`: 0..1, for the "?" / "!" icon and the Seize meter UI.
  - `float SeizeProgress`
  - `bool LockdownAlert`: Set by the dispatcher during a Lockdown: sight alone starts a patrol well on the way to a chase (GDD §6.5).
  - `void HoldPost(Vector3 position)`: leave the route and sit at a position (a district exit during a Lockdown) until .
  - `void ReleasePost()`: go back to the route after .
  - `void Configure(GameSession s, Transform[] route, MonoBehaviour target, HouseRegistry registry, Transform light)`
  - `void Investigate(Vector3 position)`: go and search a position (DF boat triangulation, noise).
  - `void Investigate(Vector3 position, float searchSeconds)`: search a position for a given time once there.
  - `bool Jammed`: True while a Jammer has this patrol's searchlight and radio dark (GDD §7.7).
  - `void Distract(Vector3 position, float seconds)`: a Decoy Buoy: the patrol goes to look at it and ignores Wren while it does (GDD §7.7).
  - `void Jam(float seconds)`: a Jammer: searchlight and radio dark for a few seconds (GDD §7.7).

**PatrolState.cs**
- `enum SignalState.Regime.PatrolState`: a patrol's alert state (GDD §7.3): Patrol → Suspicious (?) → Chase (!) → Lost (…).

**RegimeDispatcher.cs**
- `class SignalState.Regime.RegimeDispatcher` : `MonoBehaviour`: the district's regime radio room: turns Heat into movement (GDD §6.5). At Heat 70 the nearest patrol cutter heads for the broadcast and the searchlight towers turn to it; in Lockdown every boat takes a post on the dis...
  - `bool Locked`

**SearchlightTower.cs**
- `class SignalState.Regime.SearchlightTower` : `MonoBehaviour`: a fixed searchlight tower in a harbour (GDD §7.3): its cone sweeps back and forth; if the Lantern is caught in it the tower reports the spot, and at Heat 70 it turns toward the last broadcast (GDD §6.5).
  - `event Action<SearchlightTower, Vector3> Spotted`: Raised with the Lantern's position when the cone catches it.
  - `void Configure(GameSession s, int districtIndex, MonoBehaviour target)`
  - `void TurnToward(Vector3 point, float seconds)`: stop sweeping and hold the beam on a point for a while (Heat 70, GDD §6.5).

## `Assets/_Game/Scripts/Simulation/Bot/`

**BalanceBot.cs**
- `class SignalState.Simulation.BalanceBot`: plays whole 60-day campaigns with simple strategies and reports seat results (GDD §19.1, Production Roadmap P0).
  - `static IBotStrategy[] DefaultStrategies()`
  - `static BotRunResult Run(IBotStrategy strategy, ulong seed, BotOptions options, SimConfig config = null)`
  - `static Dictionary<string, List<BotRunResult>> RunAll(IBotStrategy[] strategies, int runs, ulong firstSeed, BotOptions options)`: run every strategy over the same seeds.
  - `static string ToMarkdown(IBotStrategy[] strategies, Dictionary<string, List<BotRunResult>> all, BotOptions options, string title)`: the Markdown report written to Docs/reports/BALANCE_REPORT.md.

**BalancedStrategy.cs**
- `class SignalState.Simulation.BalancedStrategy` : `HonestStrategy`: what a good player does: honest broadcasts sized to Heat, influencers, relays, rallies, registration, Watchers, and revisiting weak districts in Act IV.
  - `override string Name`
  - `override string Description`
  - `override void PlayDay(BotContext ctx)`
  - `override void PlayNight(BotContext ctx)`
  - `override ElectionDayPlan PlanElection(BotContext ctx)`

**BotContext.cs**
- `class SignalState.Simulation.BotContext`: what a bot strategy can see and do on a given day: the campaign, a decision generator, and helpers.
  - `Campaign Campaign`
  - `BotOptions Options`
  - `SimRandom Rng`: Separate from the campaign's generator, so bot choices never shift simulation rolls.
  - `bool CapturedToday`
  - `int Exposures`
  - `BotContext(Campaign campaign, BotOptions options, ulong seed)`
  - `CampaignState S`
  - `SimConfig C`
  - `int District`
  - `void NewDay()`
  - `BroadcastResult Broadcast(int constituency, BroadcastPlan plan)`: broadcast at a constituency with the abstract reach, then roll the bot's capture model.
  - `IEnumerable<int> Seats(int district)`: Constituency ids of a district.
  - `int SwingSeat(int district, float winLine = 15f)`: the seat in a district that is closest to flipping (lowest average Support that is still below the win line, else the weakest).
  - `BroadcastPlan HonestPlan(int constituency, BroadcastLength length)`: an honest plan that fits the seat's most common voter type.
  - `void AddEvidence(BroadcastPlan plan, EvidenceKind kind)`
  - `VoterType MainType(int constituency)`
  - `void TalkToInfluencer(int district)`: try to win the district's most persuadable influencer (one conversation a day).
  - `bool Try(WarRoomActionKind kind, int constituency = -1, int district = -1, int influencer = -1)`: try a War Room order; ignores failures.
  - `ElectionDayPlan WatchersOnClosestRaces(bool gotvEverywhere)`: put 2 Poll Watchers on the closest races until they run out.

**BotOptions.cs**
- `class SignalState.Simulation.BotOptions`: how the balance bot abstracts the real-time day it cannot play (proposed model, not GDD rules).
  - `Difficulty difficulty`
  - `int daysLostToGambits`: Days lost to gambits, spread over the campaign (GDD §10.4: 6–12 typical; must stay winnable at 15).
  - `float captureChanceAtHighHeat`: Chance per broadcast of being seized once Heat reaches the two-DF-boat level.
  - `float captureChancePerPatrolLevel`
  - `float scoutedCaptureReduction`
  - `float testimonyPerDay`: Chances per day of finding evidence on foot.
  - `float rumourPerDay`
  - `float factPerDay`
  - `int daysPerLocalIssue`: A local issue is discovered every this many days in a district.

**BotRunResult.cs**
- `class SignalState.Simulation.BotRunResult`: one bot campaign's outcome.
  - `ulong seed`
  - `int seats`
  - `float nationalShare`
  - `ElectionBand band`
  - `int captures`
  - `int claimsExposed`
  - `float finalIntegrity`
  - `float finalAwareness`
  - `int[] seatsByDistrict`: Lantern seats by district, in district order.
  - `int[] newspaperSeats`: Lantern-led seats in the Sunday newspapers, in order.

**FabricatorStrategy.cs**
- `class SignalState.Simulation.FabricatorStrategy` : `HonestStrategy`: like the honest broadcaster but airs Calder's Fabrications and every Rumour it can (GDD §6.3–6.4 risk test).
  - `override string Name`
  - `override string Description`
  - `override void PlayDay(BotContext ctx)`

**HonestStrategy.cs**
- `class SignalState.Simulation.HonestStrategy` : `IBotStrategy`: two honest Standard broadcasts a day at the act's swing seat; leaflets at night; no registration or Poll Watchers.
  - `virtual string Name`
  - `virtual string Description`
  - `virtual void PlayDay(BotContext ctx)`
  - `virtual void PlayNight(BotContext ctx)`
  - `virtual ElectionDayPlan PlanElection(BotContext ctx)`

**IBotStrategy.cs**
- `interface SignalState.Simulation.IBotStrategy`: one way of playing the campaign, for the balance bot.

**LoudStrategy.cs**
- `class SignalState.Simulation.LoudStrategy` : `HonestStrategy`: two Long broadcasts a day, ignoring Heat: tests capture, custody and Awareness pressure.
  - `override string Name`
  - `override string Description`
  - `override void PlayDay(BotContext ctx)`
  - `override void PlayNight(BotContext ctx)`

**PassiveStrategy.cs**
- `class SignalState.Simulation.PassiveStrategy` : `IBotStrategy`: never broadcasts or organises. Should always lose (the regime wins by default).
  - `string Name`
  - `string Description`
  - `void PlayDay(BotContext ctx)`
  - `void PlayNight(BotContext ctx)`
  - `ElectionDayPlan PlanElection(BotContext ctx)`

**WatchersFirstStrategy.cs**
- `class SignalState.Simulation.WatchersFirstStrategy` : `HonestStrategy`: one honest broadcast a day; every spare night goes to registration and Poll Watchers.
  - `override string Name`
  - `override string Description`
  - `override void PlayDay(BotContext ctx)`
  - `override void PlayNight(BotContext ctx)`
  - `override ElectionDayPlan PlanElection(BotContext ctx)`

## `Assets/_Game/Scripts/Simulation/Campaign/`

**Campaign.cs**
- `class SignalState.Simulation.Campaign`: the one entry point to the simulation: day actions (broadcasts, influencers), the War Room night, dawn, and Election Day.
  - `SimConfig Config`
  - `CampaignState State`
  - `Campaign(SimConfig config, CampaignState state)`
  - `static Campaign New(SimConfig config, ulong seed)`: start a new campaign on Day 1 (the Prologue, Day 0, is a story scene).
  - `bool InCustody`
  - `bool Hoarse`
  - `RegimeStance Stance`
  - `int Act`
  - `int ActDistrict`
  - `string CanBroadcast(BroadcastPlan plan, int district)`: check whether a broadcast is allowed right now.
  - `(float min, float max)[] Preview(BroadcastPlan plan, IReadOnlyList<ReachEntry> reach, int district)`: the Composer's preview: expected Support change per constituency as a range (GDD §6.1).
  - `BroadcastResult Broadcast(BroadcastPlan plan, IReadOnlyList<ReachEntry> reach, int district)`: air a broadcast to the given households.
  - `float Anticipation(int district)`: Anticipation multiplier for a district after 1–2 quiet days that followed a strong broadcast (GDD §6.6).
  - `bool TryWinInfluencer(int influencer, out string reason)`: win an influencer over in conversation; their network gets a one-off boost (GDD §5.3 step 2).
  - `void DiscoverLocalIssue(int localIssue)`: a local issue was learned in conversation; it becomes an Issue card (GDD §5.2).
  - `void GainEvidence(EvidenceKind kind, int count = 1)`: add evidence cards found on foot, from quests or from crew (GDD §6.1).
  - `int Capture()`: Wren is seized by a patrol (GDD §7.3) or a gambit: custody starts tonight.
  - `NightReport LieLow()`: Lie Low instead of a full day: Awareness down, Voice fully restored (GDD §3.2).
  - `void CoolHeat(float realSeconds, int presentDistrict)`: Heat falls in real time, faster in areas Wren has left (GDD §6.5).
  - `int ActionPoints`: Action Points available tonight (GDD §9.1); reduced while Wren is in custody (§10.6).
  - `WarRoomOutcome Order(WarRoomOrder o)`
  - `NightReport EndDay()`: end the day: quiet-day check, regime turn, Fact Desk, overnight opinion changes, income, sleep, then dawn of the next day.
  - `ElectionResult HoldElection(ElectionDayPlan plan)`: Election Day: assign Poll Watchers from the plan and hold the vote (GDD §4.8–4.9).
  - `float AverageSupport(int constituency)`

**CampaignBoatAndStory.cs**
- `class SignalState.Simulation.Campaign`
  - `int ModuleLevel(BoatModule m)`
  - `int LevelCap`: Highest module level the current refit allows.
  - `int NextModuleCost(BoatModule m)`: Parts needed for the next level, or −1 at level 5.
  - `string CanUpgrade(BoatModule m)`: why a module can't be upgraded now, or "" if it can.
  - `string UpgradeModule(BoatModule m)`: buy the next level of a module with Parts (Amos's workshop).
  - `bool TakeSalvage(string id, int parts)`: a story refit raises the module level cap (GDD §7.5).
  - `bool SalvageTaken(string id)`
  - `void Refit(int stage)`
  - `float SpeedMultiplier(bool sail)`: Speed multiplier from the Engine (engine) or Sail &amp; Rigging (sail) modules, cut while the hull leaks (GDD §7.1).
  - `bool Leaking`: True while the hull is below the leak line (GDD §7.1): speed is cut.
  - `bool DamageHull(float amount)`: the hull strikes a reef or a mine (GDD §7.1). The Hull module takes a share off; Ironwood Planking halves what is left.
  - `float RangeMultiplier`
  - `float HeatMultiplier`
  - `float NoiseMultiplier`
  - `float FuelUseMultiplier`
  - `float NightVisibilityMultiplier`
  - `int GadgetMounts`
  - `bool GadgetUnlocked(Gadget g)`
  - `int GadgetUses(Gadget g)`
  - `void UnlockGadget(Gadget g)`
  - `bool UseGadget(Gadget g)`: spend one use of a gadget today.
  - `bool HasJoined(CrewMember c)`
  - `bool IsAboard(CrewMember c)`
  - `void AddCrew(CrewMember c)`: a companion joins; they take a free station if there is one.
  - `string SetAboard(CrewMember c, bool aboard)`: put a joined companion at their station, or send them ashore.
  - `bool UseTea()`: drink a Tea with honey: +Voice.
  - `bool SpendVoice(float amount)`: spend Voice on a Conviction option in dialogue (GDD §8.4).
  - `void ChangeIntegrity(float amount)`
  - `Quote LatestMutatedQuote()`: The newest mutated, uncorrected quote, or null.
  - `bool CorrectLatestQuote(int district)`: Wren corrects a misquote in conversation: +Integrity, a little Trust in the district (GDD §6.7).
  - `void Recover()`: a recovery scene clears Shaken (GDD §6.2).
  - `void Interrogated()`: an interrogation leaves Wren Shaken for the day (GDD §6.2).
  - `void CustodyNote()`: A note smuggled to the crew through a guard: +1 War Room action tonight.
  - `void CustodyEscape()`: Escape: custody ends now; Awareness rises and Wren is wanted for a few days.
  - `void CustodyWait()`: Wait it out: Integrity stays clean and towns that know Lantern Radio trust it more (Prisoner of Conscience).

**CampaignClock.cs**
- `class SignalState.Simulation.CampaignClock`: calendar rules: acts, Sundays, register close, Election Eve and Day (GDD §3.1).
  - `static bool IsSunday(SimConfig c, int day)`
  - `static bool RegisterOpen(SimConfig c, int day)`
  - `static bool IsElectionEve(CampaignState s)`
  - `static bool IsElectionDay(CampaignState s)`
  - `static int ActDistrict(SimConfig c, int day)`: The district index whose act contains this day (0 for the Prologue).
  - `static int Act(SimConfig c, CampaignState s)`: The act number: 0 = Prologue, 1–4 = Acts I–IV, 5 = Election Day.

**NightReport.cs**
- `class SignalState.Simulation.NightReport`: what happened overnight, for the War Room telegrams, the newspaper and the bot.
  - `int dayEnded`
  - `List<RegimeMove> regimeMoves`
  - `List<string> telegrams`
  - `int claimsExposed`
  - `List<PollRow> newspaper`: The Sunday newspaper poll (GDD §9.3), or null on other days.
  - `int newspaperSeats`

**WarRoomOrder.cs**
- `class SignalState.Simulation.WarRoomOrder`: one crew assignment on the War Room board (GDD §9.2).
  - `WarRoomActionKind kind`
  - `int constituency`
  - `int district`
  - `int influencer`
  - `int claim`: For Investigate: an aired claim id, or −1 to turn a Rumour card in hand into a Fact.

**WarRoomOutcome.cs**
- `class SignalState.Simulation.WarRoomOutcome`: the result of a War Room order.
  - `bool success`
  - `string message`
  - `PollRow poll`: Canvass result, otherwise null.

## `Assets/_Game/Scripts/Simulation/Config/`

**BoatConfig.cs**
- `class SignalState.Simulation.BoatConfig`: boat upgrades, gadgets, crew and P1 custody numbers (GDD §6.2, §7.1a, §7.5–7.7, §10.6).
  - `int[] moduleCost`: Parts for levels 1..5 (GDD §7.6).
  - `int[] levelCapByRefit`: Module level cap by refit stage (GDD §7.5).
  - `float engineSpeedPerLevel`
  - `float sailSpeedPerLevel`
  - `float fuelPerLevel`
  - `float fuelUsePerLevel`
  - `float transmitterRangePerLevel`
  - `float antennaHeatPerLevel`
  - `float silentNoisePerLevel`
  - `float lightsVisibilityPerLevel`
  - `int[] gadgetUsesPerDay`: Uses per day, indexed by (GDD §7.7).
  - `int mountsEarly`: Gadget mounts before / from Refit II (GDD §7.7).
  - `int maxCrewAboard`
  - `float teaVoice`: Voice from a Tea with honey (GDD §6.2).
  - `float lenaStationExposureCut`: Lena at the Recorder station: exposure risk cut for claims aired that day (GDD §7.1a).
  - `float escapeAwareness`: Escape from custody: Awareness gain and days wanted (GDD §10.6).
  - `int wantedDays`
  - `float conscienceTrust`: Waiting custody out: Trust gained in districts that know Lantern Radio (proposed).
  - `float correctionIntegrity`: Correcting a misquote (GDD §6.7): Integrity gain, and Trust gain in that district (proposed).
  - `float correctionTrust`
  - `float hullMax`
  - `float hullLeakBelow`: Below this the hull leaks and the boat is slower.
  - `float hullLeakSpeedFactor`
  - `float reefHullDamage`: Hull lost to a reef and to a mine (proposed: the GDD names the causes, not the amounts).
  - `float mineHullDamage`
  - `float hullModuleResistance`: Hull module level 1: share of reef and mine damage it takes off (GDD §7.5: +20% resistance).
  - `float ironwoodDamageFactor`: Ironwood Planking (Hull module level 3): mine and reef damage factor (GDD §7.5: −50%).
  - `int hullRepairParts`: Parts for a night's hull repair at the Lighthouse (proposed).
  - `float hullTowPatch`: What the yard patches a towed boat up to when there are no Parts for a repair (proposed: the leak line, so the boat can sail but stays slow).

**BroadcastConfig.cs**
- `class SignalState.Simulation.BroadcastConfig`: tuning for broadcasts, Voice, Integrity, the Fact Desk, Heat and silence (GDD §6.1–6.6).
  - `float[] baseImpact`
  - `float[] voiceCost`
  - `float[] heat`
  - `float[] evidenceBonus`
  - `float[] evidenceIntegrityCost`
  - `int maxEvidence`
  - `bool evidenceScalesWithClarity`: proposed: evidence bonus is scaled by Clarity so distant houses don't get the full bonus.
  - `float fearfulToneFear`
  - `float hopefulToneFear`
  - `float interestPerBroadcast`
  - `float trustPerTrueBroadcast`
  - `float voiceTrustMin`
  - `float localVoiceMultiplier`
  - `float toneLiked`: proposed: tone fit for liked / other tones, plus a bonus when tone and mood match.
  - `float toneOther`
  - `float toneMoodMatch`
  - `float toneMin`
  - `float toneMax`
  - `float voiceMax`
  - `float voiceSleep`
  - `float voiceSleepAboard`
  - `float hoarseBelow`
  - `float hoarseMultiplier`
  - `float longNeedsVoice`
  - `float anticipationMultiplier`
  - `int anticipationMinDays`
  - `int anticipationMaxDays`
  - `int rumoursOfCaptureDays`
  - `float rumoursOfCaptureFear`
  - `float integrityStart`
  - `float integrityExposed`
  - `float integrityVerified`: Integrity gained when an aired Rumour is investigated and proves true (GDD §6.4).
  - `float influencersRefuseBelow`
  - `int factDeskOpensDay`: The night the Fact Desk opens; nothing is checked before it.
  - `int factDeskChecksPerNight`
  - `int factDeskPressExtraChecks`: Extra checks on a night the regime presses the Fact Desk (GDD §10.2).
  - `float factDeskFabricationChance`
  - `float factDeskRumourChance`: For a Rumour that is false; a true Rumour is never exposed.
  - `float factDeskLenaCut`
  - `float factDeskMinChance`: Floor of the chance after every reduction.
  - `float factDeskChanceFactor`: Multiplier on every exposure chance, set by the difficulty (GDD §14.1).
  - `int factDeskColdAfterNights`: Nights in the file after which an unchecked claim goes cold; −1 = never (Hardline).
  - `float factDeskBuryCut`: Points off a claim's exposure chance for each Fact broadcast that buries it (GDD §6.4).
  - `bool factDeskReopenSurvivors`: Hardline: a claim that survives its roll stays in the file for one more (GDD §14.1).
  - `float integrityRetracted`: Integrity gained and Trust given to each household in range when a lie is retracted on air (GDD §6.3, §6.4).
  - `float retractTrust`
  - `float exposureBacklash`: Share of the Support a claim gave that exposure takes back.
  - `float exposureTrustLoss`
  - `float rumourTrueChance`: proposed: chance that a Rumour card is true (the GDD gives the rule, not the odds).
  - `float heatDfBoat`
  - `float heatTwoDfBoats`
  - `float heatLockdown`
  - `float heatMax`
  - `float heatDecayPerMinute`: Heat lost per real minute while Wren is in the area, and once Wren has left it (GDD §6.5).
  - `float heatDecayAwayPerMinute`
  - `float relayHeatShare`: proposed: share of Heat that stays local when the district has a relay tower.

**Difficulty.cs**
- `enum SignalState.Simulation.Difficulty`: difficulty presets (GDD §14.1).

**DistrictSetup.cs**
- `class SignalState.Simulation.DistrictSetup`: how the generator builds one district (GDD §4.2, §5.2).
  - `string name`
  - `string[] constituencies`
  - `int households`
  - `float startLean`: Average starting Support.
  - `float[] voterTypeMix`: Relative share of each voter type, indexed by .
  - `string[] localIssues`
  - `string[] influencerNames`: Story names of each constituency's influencer, in constituency order; empty or missing entries fall back to a generic name.
  - `int actStartDay`: First campaign day of this district's act.

**ElectionConfig.cs**
- `class SignalState.Simulation.ElectionConfig`: tuning for registration, polls, Poll Watchers and Election Day (GDD §4).
  - `int seatsToWin`
  - `int landslideSeats`
  - `int clearWinSeats`
  - `float turnoutBase`
  - `float turnoutInterest`
  - `float turnoutFear`
  - `float watcherFearFactor`: Fear's weight on turnout with two or more Poll Watchers, and with exactly one (GDD §4.4).
  - `float oneWatcherFearFactor`
  - `float gotvBonus`
  - `float ferryPenalty`
  - `float turnoutMin`
  - `float turnoutMax`
  - `float choiceNoise`
  - `float fraudRate`
  - `int watchersToStopFraud`
  - `float oneWatcherFraudFactor`: Share of the fraud that still gets through with fewer watchers than that, but at least one.
  - `float pollMargin`
  - `float canvassMargin`
  - `int registerCloseDay`
  - `float registrationDrive`
  - `string[] islandConstituencies`

**OpinionConfig.cs**
- `class SignalState.Simulation.OpinionConfig`: tuning for households and overnight changes (GDD §4.3, §5).
  - `float wordOfMouthRate`
  - `float trustWeightBase`: proposed: link weight = base + trust/100 when averaging neighbours.
  - `float influencerWinBonus`
  - `float influencerNightly`
  - `float influencerArrestFear`
  - `int influencerNetworkSize`: proposed: households in an influencer's network.
  - `int rumourNights`
  - `float rumourMutationChance`
  - `float rumourSupportPerStep`: proposed: Support each rumour step gives the households it reaches.
  - `float rationsSupport`
  - `int rationsNights`
  - `float fearDecayPerNight`
  - `float localIssueWeight`
  - `float issueFitMin`
  - `float issueFitMax`
  - `float shutterFear`
  - `float lanternSupport`
  - `float startRegistered`
  - `int minVoters`
  - `int maxVoters`
  - `int minLinks`
  - `int maxLinks`
  - `float crossConstituencyLinkChance`: proposed: chance a link goes to another constituency of the same district.
  - `float supportSpread`: proposed: spread of starting Support around the district lean.
  - `float startInterest`: proposed: starting Interest and Trust (mean, spread).
  - `float startInterestSpread`
  - `float startTrust`
  - `float startTrustSpread`
  - `float startFearSpread`
  - `float persuasionHeadroomExponent`: Headroom: positive broadcast effects shrink as Support nears +100: ΔSupport × ((100 − Support) / 200) ^ exponent (GDD §6.1). 0 = off.
  - `float stateRadioPull`: State radio's nightly pull toward the Iron Tide, reduced by Trust: −pull × (1 − Trust/200) (GDD §5.3). 0 = off.

**RegimeConfig.cs**
- `class SignalState.Simulation.RegimeConfig`: tuning for Awareness, the regime turn and custody (GDD §10.1, §10.2, §10.6).
  - `float concernedAt`
  - `float huntingAt`
  - `float crackdownAt`
  - `int[] movesPerStance`: Moves per night, indexed by .
  - `float nightlyAwarenessDecayShare`: Awareness falls every night by this share of its value, and by at least (GDD §10.1). Both 0 = off.
  - `float nightlyAwarenessDecayMin`
  - `float quietDayDecayFactor`: The nightly fall is multiplied by this after a quiet day.
  - `float lieLowAwareness`: A Lie Low day drops Awareness by this, or to the top of the stance below if that is lower.
  - `float broadcastAwarenessHeatDivisor`: A broadcast adds the area's Heat after it, divided by this and rounded down.
  - `float lockdownAwareness`
  - `float leafletAwareness`
  - `float rallyAwareness`
  - `float escapeAwareness`
  - `float captureAwareness`: proposed
  - `float counterBroadcastSupport`: proposed
  - `float intimidateFear`: proposed
  - `float curfewFear`: proposed
  - `float emergencyFear`: proposed
  - `float moveNoise`: proposed: chance a move targets a random place instead of the best one.
  - `int custodyMinDays`
  - `int custodyMaxDays`
  - `float custodySupportLossPerNight`
  - `float custodyAutopilotEfficiency`

**SimConfig.cs**
- `class SignalState.Simulation.SimConfig`: every tunable number of the simulation in one serializable object.
  - `Difficulty difficulty`
  - `int campaignDays`
  - `int eveDay`
  - `int sundayEvery`
  - `OpinionConfig opinion`
  - `BroadcastConfig broadcast`
  - `ElectionConfig election`
  - `RegimeConfig regime`
  - `WarRoomConfig warRoom`
  - `BoatConfig boat`
  - `VoterTypeProfile[] voterTypes`
  - `DistrictSetup[] districts`
  - `static SimConfig CreateDefault(Difficulty difficulty = Difficulty.Campaign)`: the GDD's default island (4 districts, 21 seats, 640 households) at the given difficulty.
  - `static void ApplyDifficulty(SimConfig c)`: apply a difficulty preset's modifiers (GDD §14.1).
  - `float AwarenessGrowth`: multiplier on Awareness growth for the difficulty (GDD §14.1).

**VoterTypeProfile.cs**
- `class SignalState.Simulation.VoterTypeProfile`: what a voter type cares about and which tones it likes (GDD §5.2).
  - `VoterType type`
  - `float[] values`: Weight per national issue, indexed by .
  - `Tone[] likedTones`
  - `float startFear`

**WarRoomConfig.cs**
- `class SignalState.Simulation.WarRoomConfig`: War Room costs and effects, and nightly resource income (GDD §9, §11.3).
  - `int[] apCost`
  - `int[] paperCost`
  - `int[] partsCost`
  - `int[] fundsCost`
  - `float leafletSupport`
  - `float rallySupport`
  - `float rallyInterest`
  - `float canvassInterest`
  - `int watchersPerTraining`
  - `int volunteersPerAp`
  - `int maxVolunteerAp`
  - `int crewAp`: proposed: AP from the crew in Act I (Wren's crew grows later).
  - `int smuggleFuel`: proposed: Smuggle supplies gives this much of each.
  - `int smugglePaper`
  - `int smuggleParts`
  - `int fundsPerLedSeat`: proposed: nightly income per constituency the Lantern leads.
  - `int volunteersPerLedSeat`
  - `float startFuel`: proposed: starting resources.
  - `int startPaper`
  - `int startParts`
  - `int startFunds`
  - `int startVolunteers`
  - `int startFacts`
  - `int sabotageDays`

## `Assets/_Game/Scripts/Simulation/Election/`

**ConstituencyResult.cs**
- `class SignalState.Simulation.ConstituencyResult`: one constituency's count on Count Night (GDD §4.4, §4.10).
  - `int constituency`
  - `int lanternVotes`
  - `int ironTideVotes`
  - `int fraudVotes`
  - `int turnoutVoters`
  - `int eligibleVoters`
  - `bool lanternWins`
  - `bool recount`

**ElectionDayPlan.cs**
- `class SignalState.Simulation.ElectionDayPlan`: the player's Election Day choices (GDD §4.8, §4.9).
  - `Dictionary<int, int> watchers`: Poll Watchers per constituency id.
  - `HashSet<int> gotv`: Constituencies that heard a get-out-the-vote broadcast.
  - `HashSet<int> ferried`: Island constituencies whose voters Wren ferried.
  - `bool ferriesCancelled`

**ElectionResult.cs**
- `class SignalState.Simulation.ElectionResult`: the whole election's outcome (GDD §4.5).
  - `List<ConstituencyResult> constituencies`
  - `int lanternSeats`
  - `float nationalShare`
  - `ElectionBand band`
  - `bool Won`

**ElectionSystem.cs**
- `class SignalState.Simulation.ElectionSystem`: registration, polls, Poll Watchers and the Election Day vote and count (GDD §4).
  - `static float Turnout(SimConfig c, Household h, int watchers, bool gotv, bool ferriesCancelled, bool ferried)`: The chance this registered household goes to vote (GDD §4.4 step 1).
  - `static float ExpectedShare(CampaignState s, SimConfig c, int constituency)`: the expected Lantern share among likely voters (no randomness); basis for polls and the bot.
  - `static List<PollRow> Poll(CampaignState s, SimConfig c, SimRandom rng, float margin)`: a poll of every constituency with the given margin of error (GDD §4.7, §9.3).
  - `static PollRow PollOne(CampaignState s, SimConfig c, SimRandom rng, int constituency, float margin)`
  - `static int ProjectedSeats(List<PollRow> poll)`: Projected Lantern seats from a poll.
  - `static int RegistrationDrive(CampaignState s, SimConfig c, int constituency)`: register more households in a constituency (Registration Drive, GDD §4.6). Does nothing after the register closes.
  - `static float RegisteredShare(CampaignState s, int constituency)`
  - `static ElectionResult Hold(CampaignState s, SimConfig c, SimRandom rng, ElectionDayPlan plan)`: hold the election: turnout, choice, fraud, count (GDD §4.4–4.5).

**PollRow.cs**
- `class SignalState.Simulation.PollRow`: one constituency's line in a poll (GDD §4.7).
  - `int constituency`
  - `float lanternShare`: Estimated Lantern vote share in percent, with the margin's noise applied.
  - `float margin`
  - `bool LanternAhead`

## `Assets/_Game/Scripts/Simulation/Model/`

**AiredClaim.cs**
- `class SignalState.Simulation.AiredClaim`: a Rumour or Fabrication that went on air; checked nightly by the Fact Desk (GDD §6.4).
  - `int id`
  - `EvidenceKind kind`
  - `int dayAired`
  - `bool exposed`
  - `bool verified`
  - `bool cold`: Out of the file for good: it survived its check, was dropped as true, or was never reached in time.
  - `bool isTrue`: A Rumour that happens to be true: the Fact Desk can find nothing against it.
  - `int[] households`
  - `float[] supportGiven`
  - `string text`
  - `bool lenaRecorded`: Aired with Lena at the Recorder station (lower exposure risk, GDD §7.1a).
  - `int issue`: The issue it was aired on (an value), and the local issue id or −1: Facts on the same issue bury it (GDD §6.4).
  - `int localIssue`
  - `int buried`: How many Fact broadcasts on the same issue to the same constituency have buried it.
  - `bool retracted`: Withdrawn on air with a Correction: out of the file.
  - `bool reopened`: Hardline: it survived one roll and was kept in the file for a second.
  - `int lastCheckedDay`: The day of its last roll, so one night never rolls a claim twice.

**BoatModule.cs**
- `enum SignalState.Simulation.BoatModule`: the Lantern's nine upgradeable modules (GDD §7.6). Used as an index into .

**BoatState.cs**
- `class SignalState.Simulation.BoatState`: the Lantern's refit stage, module levels, gadgets and crew (GDD §7.1a, §7.5–7.7).
  - `int refit`: 0 = the Marigold (Prologue), 1 = Refit I (the Lantern), 2 = Dockyard Refit, 3 = Last Transmitter.
  - `float hull`: Hull condition, 0–100 (GDD §7.1): reefs and mines lower it; below the leak line the boat is slower; at 0 it is towed home.
  - `int[] moduleLevels`
  - `bool[] gadgetUnlocked`
  - `int[] gadgetUsesLeft`
  - `List<CrewMember> joined`: Companions who have joined (whether or not they are aboard).
  - `List<CrewMember> aboard`: Companions at a station on the boat (at most two, GDD §7.1a).

**BroadcastLength.cs**
- `enum SignalState.Simulation.BroadcastLength`: broadcast length card (GDD §6.1); sets impact, Voice cost and Heat.

**CampaignResources.cs**
- `class SignalState.Simulation.CampaignResources`: the campaign's stock of resources (GDD §11.3).
  - `float fuel`
  - `int paper`
  - `int parts`
  - `int funds`
  - `int volunteers`
  - `int pollWatchersUnassigned`
  - `int teaWithHoney`
  - `int[] evidence`: Evidence cards in hand, indexed by .

**CampaignState.cs**
- `class SignalState.Simulation.CampaignState`: everything that changes during a campaign, in one serializable object (the save file content).
  - `const int CurrentVersion`
  - `int version`
  - `long seed`
  - `long rngState`: SimRandom state (stored as long because JsonUtility is safest with signed types).
  - `int day`
  - `int electionDay`
  - `bool electionHeld`
  - `float voice`
  - `float integrity`
  - `float awareness`
  - `bool shaken`: True on the day of an interrogation, until a recovery scene or the night (GDD §6.2).
  - `int custodyDaysLeft`
  - `int captures`
  - `bool lenaInCrew`
  - `int lastBroadcastDay`
  - `int broadcastsToday`
  - `int daysLostToGambits`
  - `int apUsedTonight`
  - `bool loudNight`: A rally or leaflets were ordered tonight (the day is not "quiet" for Awareness).
  - `bool sleepingAboard`
  - `float clockHour`: Hour of the day when the game was saved part-way through a day, or −1 for a dawn save (the day starts at its normal hour).
  - `bool hasBoatPose`: True when , and hold where the Lantern was at a mid-day save.
  - `float boatX`
  - `float boatZ`
  - `float boatHeading`: Compass heading in degrees (rotation about the vertical axis).
  - `CampaignResources resources`
  - `BoatState boat`
  - `string storyState`: Ink story state (JSON), saved with the campaign.
  - `string storyKnot`: The story scene (Ink knot) that was open when the game was saved, or "" when none was.
  - `string storyWaitFor`: The event that scene was waiting for (a sailing objective), or "" if it was showing dialogue.
  - `List<string> storyQueue`: Scenes queued behind the open one at the save.
  - `List<string> storyTags`: Presentation tags still in force in the open scene ("key:value": fog, sail, scene, duel), replayed on load.
  - `string storyLine`: The line that was on screen when the game was saved (raw Ink text) and its tags, so a continued tape shows it again instead of skipping to the next.
  - `List<string> storyLineTags`
  - `string objective`: HUD objective line set by the story.
  - `int extraApTonight`: Extra War Room actions tonight (e.g. a note smuggled out of custody, GDD §10.6).
  - `int wantedDays`: Days left "wanted" after escaping custody (GDD §10.6).
  - `List<District> districts`
  - `List<Constituency> constituencies`
  - `List<Household> households`
  - `List<Influencer> influencers`
  - `List<LocalIssue> localIssues`
  - `List<AiredClaim> claims`
  - `List<RumourWave> rumours`
  - `List<Quote> quotes`
  - `List<string> salvageTaken`: Ids of salvage already picked up (authored pickups stay gone after a load).
  - `List<PollRow> lastNewspaper`: The last Sunday newspaper poll Wren has read (GDD §9.3), or null before the first; the War Room table shows it.
  - `List<string> log`: Messages for today's telegrams and newspaper; cleared at dawn.
  - `int nextClaimId`
  - `int nextQuoteId`

**Constituency.cs**
- `class SignalState.Simulation.Constituency`: one of the 21 seats (GDD §4.2); a group of households.
  - `int id`
  - `string name`
  - `int district`
  - `int firstHousehold`
  - `int householdCount`
  - `int pollWatchers`
  - `float rationsRemaining`: Regime rations: Support offset still to fade back, and nights left (GDD §5.3 step 4).
  - `int rationsNights`
  - `float pendingSupport`: Leaflets or a rally planned for tomorrow (GDD §9.2).
  - `float pendingInterest`
  - `bool curfewTomorrow`

**CrewMember.cs**
- `enum SignalState.Simulation.CrewMember`: companions who can join Wren and take a station on the boat (GDD §7.1a, §11.2).

**District.cs**
- `class SignalState.Simulation.District`: one of the four districts (GDD §3.1, §4.2); holds the per-district day state.
  - `int id`
  - `string name`
  - `int firstConstituency`
  - `int constituencyCount`
  - `float heat`: Heat from broadcasts today (GDD §6.5).
  - `bool lockdown`
  - `int relays`
  - `int patrolLevel`
  - `bool scouted`
  - `bool knowsLantern`: Has ever heard Lantern Radio (for Rumours of Capture, GDD §6.6).
  - `int lastBroadcastDay`
  - `bool strongBroadcastRecently`: Strongest broadcast impact here, to decide if silence builds Anticipation.
  - `int sabotagedUntilDay`

**ElectionBand.cs**
- `enum SignalState.Simulation.ElectionBand`: the result band of an election (GDD §4.5).

**EvidenceKind.cs**
- `enum SignalState.Simulation.EvidenceKind`: evidence cards (GDD §6.1). Rumours and Fabrications are checked by the Fact Desk (§6.4).

**Gadget.cs**
- `enum SignalState.Simulation.Gadget`: deck-mounted gadgets (GDD §7.7). Used as an index into gadget arrays.

**Household.cs**
- `class SignalState.Simulation.Household`: one household of the opinion simulation; maps 1:1 to a house in the world (GDD §5.1).
  - `int id`
  - `int constituency`
  - `int district`
  - `VoterType voterType`
  - `Mood mood`
  - `float support`: −100 (fully Iron Tide) … +100 (fully Lantern).
  - `float fear`
  - `float interest`
  - `float trust`
  - `float[] values`: Weight per national issue, indexed by .
  - `int[] links`
  - `int influencer`: Index into CampaignState.influencers, or −1.
  - `bool registered`
  - `int voters`
  - `bool island`: Lives on a small island with no polling station (GDD §4.9).
  - `bool fearAddedTonight`: The regime added fear here tonight, so fear does not decay (GDD §5.3).
  - `string lastReason`: Why it last changed, for the house inspection panel (GDD §5.4).
  - `int lastBroadcastDay`

**Influencer.cs**
- `class SignalState.Simulation.Influencer`: a named islander whose network listens to them (GDD §5.1, §5.3 step 2).
  - `int id`
  - `string name`
  - `int household`
  - `int constituency`
  - `bool won`
  - `bool arrested`
  - `bool protectedTonight`
  - `int[] network`

**Issue.cs**
- `enum SignalState.Simulation.Issue`: the four national issues a broadcast can be about (GDD §6.1). Local issues use ids instead.

**LocalIssue.cs**
- `class SignalState.Simulation.LocalIssue`: a district's local issue, discovered in conversation (GDD §5.2); weighs heavily for the households it affects.
  - `int id`
  - `string name`
  - `int district`
  - `int[] affectedConstituencies`
  - `bool discovered`

**Mood.cs**
- `enum SignalState.Simulation.Mood`: a household's current mood; changes how tones land (GDD §5.1).

**Quote.cs**
- `class SignalState.Simulation.Quote`: an aired line, kept for the Echo effect, the newspaper and Marr's duel (GDD §6.7).
  - `int id`
  - `int day`
  - `string text`
  - `int mutations`
  - `bool corrected`

**RegimeMoveKind.cs**
- `enum SignalState.Simulation.RegimeMoveKind`: the regime's nightly moves (GDD §10.2).

**RegimeStance.cs**
- `enum SignalState.Simulation.RegimeStance`: the regime's stance, derived from Awareness (GDD §10.1).

**RumourWave.cs**
- `class SignalState.Simulation.RumourWave`: a rumour spreading along household links for a few nights (GDD §5.3 step 3, §6.7).
  - `int quoteId`
  - `int nightsLeft`
  - `float supportPerStep`
  - `int[] frontier`
  - `bool mutated`

**Tone.cs**
- `enum SignalState.Simulation.Tone`: broadcast tone cards (GDD §6.1).

**VoiceSource.cs**
- `enum SignalState.Simulation.VoiceSource`: whose voice carries the broadcast (GDD §6.1).

**VoterType.cs**
- `enum SignalState.Simulation.VoterType`: the six voter types (GDD §5.2).

**WarRoomActionKind.cs**
- `enum SignalState.Simulation.WarRoomActionKind`: War Room night actions (GDD §9.2).

## `Assets/_Game/Scripts/Simulation/Regime/`

**RegimeAI.cs**
- `class SignalState.Simulation.RegimeAI`: Awareness, the regime's stance, and its nightly utility-AI moves (GDD §10.1–10.2).
  - `static RegimeStance Stance(SimConfig c, float awareness)`
  - `static void AddAwareness(CampaignState s, SimConfig c, float amount)`: raise Awareness, scaled by the difficulty's growth (GDD §14.1).
  - `static List<RegimeMove> ChooseMoves(CampaignState s, SimConfig c, SimRandom rng)`: pick tonight's moves, best utility first, one of each kind.
  - `static int Apply(CampaignState s, SimConfig c, RegimeMove m)`: carry out one move; sets its telegram text.
  - `static void NightlyDecay(CampaignState s, SimConfig c, bool quietDay)`: the nightly fall of Awareness: a share of its value with a floor, doubled after a quiet day (GDD §10.1).
  - `static void LieLow(CampaignState s, SimConfig c)`: a Lie Low day: Awareness drops by a fixed amount, or to the top of the stance below if that is lower (GDD §10.1).
  - `static int CustodyDays(CampaignState s, SimConfig c)`: Custody length in days, from Awareness and the difficulty's range (GDD §10.6).

**RegimeMove.cs**
- `class SignalState.Simulation.RegimeMove`: one regime move chosen tonight and its target (GDD §10.2).
  - `RegimeMoveKind kind`
  - `int constituency`
  - `int district`
  - `int influencer`
  - `float score`
  - `string telegram`: The telegram line shown in the War Room.
  - `bool blocked`

## `Assets/_Game/Scripts/Simulation/`

**SimRandom.cs**
- `class SignalState.Simulation.SimRandom`: deterministic, seedable random numbers for every simulation roll (Fact Desk exposure, rumour mutation, vote noise).
  - `SimRandom(ulong seed)`: create a generator from a seed.
  - `ulong State`: the internal state, for save files.
  - `ulong NextULong()`: next raw 64-bit value; the base of every other method.
  - `double NextDouble()`: uniform double in [0, 1).
  - `int Range(int minInclusive, int maxExclusive)`: An integer in [minInclusive, maxExclusive).
  - `bool Chance(double probability)`: true with the given probability (e.g. a 0.35 exposure chance).

## `Assets/_Game/Scripts/Simulation/Systems/`

**BroadcastPlan.cs**
- `class SignalState.Simulation.BroadcastPlan`: the cards the player put together in the Broadcast Composer (GDD §6.1).
  - `Issue issue`
  - `int localIssue`: A discovered local issue id, or −1 to use .
  - `Tone tone`
  - `List<EvidenceKind> evidence`
  - `VoiceSource voice`
  - `int influencer`: The influencer whose recorded voice is used, when is LocalInfluencer.
  - `BroadcastLength length`
  - `string text`
  - `int correctionOf`: The id of an aired claim this broadcast retracts (the Correction card, GDD §6.4), or −1 for a normal broadcast.
  - `bool OnlyTrueClaims`: true if every evidence card is true (Fact or Testimony); earns Trust.

**BroadcastResolver.cs**
- `class SignalState.Simulation.BroadcastResolver`: the broadcast effect formula for one household (GDD §6.1).
  - `static float SupportDelta(CampaignState s, SimConfig c, Household h, BroadcastPlan plan, float clarity, float voiceCondition, float anticipation)`: ΔSupport for one household.
  - `static float IssueFit(CampaignState s, SimConfig c, Household h, BroadcastPlan plan)`
  - `static float ToneFit(SimConfig c, Household h, Tone tone)`
  - `static float VoiceTrust(CampaignState s, SimConfig c, Household h, BroadcastPlan plan)`
  - `static float FearDelta(SimConfig c, Tone tone)`: ΔFear from the tone (GDD §6.1).

**BroadcastResult.cs**
- `class SignalState.Simulation.BroadcastResult`: what a broadcast did, for the HUD, the preview and the bot.
  - `bool success`
  - `string failReason`
  - `int householdsReached`
  - `float[] supportByConstituency`: Average Support change per constituency (0 where not reached).
  - `float heatAfter`
  - `int dfBoats`: 0, 1 or 2 DF boats sent (GDD §6.5).
  - `bool lockdown`
  - `int claimsBuried`: Older claims this broadcast buried a step (GDD §6.4).
  - `bool retracted`: True for a Correction that withdrew a claim.
  - `float integrityChange`
  - `static BroadcastResult Fail(string reason)`

**FactDesk.cs**
- `class SignalState.Simulation.FactDesk`: the regime's Fact Desk: a file of aired Rumours and Fabrications, a limited number of investigations each night, and what exposure costs (GDD §6.4).
  - `static float ExposureChance(CampaignState s, SimConfig c, AiredClaim claim)`: The chance that an investigation exposes this claim (0 for a Rumour that is true).
  - `static bool IsOpen(CampaignState s, SimConfig c)`: True once the Fact Desk is working: from its opening night, and never on Election Day or Count Night.
  - `static bool InFile(AiredClaim claim)`: True for a claim still in the file.
  - `static bool RumourIsTrue(CampaignState s, SimConfig c, int claimId)`: whether a Rumour aired as claim is true.
  - `static int RunChecks(CampaignState s, SimConfig c, SimRandom rng, int extraChecks = 0)`: tonight's investigations: the most-heard claims in the file get one roll each; a claim that survives, or waits too long, goes cold.
  - `static void Expose(CampaignState s, SimConfig c, AiredClaim claim)`: take back the Support the claim gave, cost those households Trust, cost Integrity, and log the rebuttal.
  - `static float[] Retract(CampaignState s, SimConfig c, AiredClaim claim, System.Collections.Generic.IReadOnlyList<int> inRange)`: withdraw a claim on air (the Correction card, GDD §6.4): it leaves the file; the households in range lose the Support it gave them, and no more, and gain a little Trust; Integrity rises.
  - `static int Bury(CampaignState s, int issue, int localIssue, System.Collections.Generic.IReadOnlyList<int> reached)`: a Fact broadcast buries every claim in the file on the same issue that reached one of the same constituencies (GDD §6.4).
  - `static AiredClaim Find(CampaignState s, int claimId)`: The claim with this id, or null.
  - `static string Rebuttal(AiredClaim claim)`: the state radio's mocking rebuttal line for an exposed claim (shown in telegrams and the newspaper).

**HouseInspection.cs**
- `class SignalState.Simulation.HouseInspection`: what the player reads when inspecting a house: family name, voter type, values, mood, Trust, registration, the last broadcast heard and why it last changed (GDD §5.4).
  - `static string FamilyName(CampaignState s, int household)`: The household's family name.
  - `static string Title(CampaignState s, int household)`: The card's heading: the family and where they live.
  - `static string Body(CampaignState s, int household)`: The card's lines, one fact per line.

**IslandGenerator.cs**
- `class SignalState.Simulation.IslandGenerator`: build a new campaign's island (districts, constituencies, households, links, influencers) from the config and a seed.
  - `static CampaignState Create(SimConfig config, ulong seed)`

**OpinionSim.cs**
- `class SignalState.Simulation.OpinionSim`: the overnight opinion update for all households (GDD §5.3).
  - `static void RunNight(CampaignState s, SimConfig c, SimRandom rng)`
  - `static void WordOfMouth(CampaignState s, SimConfig c)`: each household moves toward the trust-weighted average Support of its links.
  - `static void AddRegimeFear(Household h, float amount, string reason)`: add Fear from a regime move and stop tonight's decay there.

**ReachEntry.cs**
- `struct SignalState.Simulation.ReachEntry`: one household a broadcast reaches, with the signal Clarity there (0..1).
  - `readonly int household`
  - `readonly float clarity`
  - `ReachEntry(int household, float clarity)`

**ReachModel.cs**
- `class SignalState.Simulation.ReachModel`: an abstract broadcast reach for when there is no 3D world (balance bot, tests, War Room previews).
  - `const float TargetClarity`
  - `const float NeighbourClarity`
  - `const float NeighbourClarityWithRelay`
  - `static List<ReachEntry> ForConstituency(CampaignState s, int constituency)`

**SimMath.cs**
- `class SignalState.Simulation.SimMath`: small math helpers shared by the simulation (clamps and seeded Gaussian noise).
  - `static float Clamp(float v, float min, float max)`
  - `static float ClampSupport(float v)`
  - `static float Clamp100(float v)`
  - `static float Gaussian(SimRandom rng, float mean, float spread)`: normally distributed noise (Box-Muller) from the seeded generator.
  - `static float Uniform(SimRandom rng, float min, float max)`: A uniform float in [min, max).

## `Assets/_Game/Scripts/UI/`

**ComposerPanel.cs**
- `class SignalState.UI.ComposerPanel` : `MonoBehaviour`: the radio desk: a strip at the bottom of the screen for picking issue, tone, length, evidence and voice cards, then going on air live while the boat keeps sailing (GDD §6.1).
  - `bool IsOpen`: True while the radio desk is open.
  - `int ClosedFrame`: Frame on which the desk was last closed (so the same Esc press doesn't also open the pause menu).
  - `void Open()`
  - `void Close()`

**DebugOverlay.cs**
- `class SignalState.UI.DebugOverlay` : `MonoBehaviour`: the P0 debug overlay: opinion lens on houses (L cycles Support / Fear / Registration) and live readouts of Heat, Awareness, patrols and seats (F1).

**DialoguePanel.cs**
- `class SignalState.UI.DialoguePanel` : `MonoBehaviour`: shows the story: subtitles with speaker names, choices (Voice costs shown, unaffordable ones greyed), the interrogation duel bars, episode and title cards, comic panels and the opening credits.

**HouseInspectPanel.cs**
- `class SignalState.UI.HouseInspectPanel` : `MonoBehaviour`: house inspection (GDD §5.4): point at a house to read who lives there, what they care about and why they last changed.

**HudPanel.cs**
- `class SignalState.UI.HudPanel` : `MonoBehaviour`: the day HUD (day, time, Voice, Integrity, Heat, Awareness, fuel, boat state), the talk prompt, and the day-phase keys: talk (E) and end the day (N).
  - `void ShowMessage(string text, float seconds = 6f)`

**SettingsApplier.cs**
- `class SignalState.UI.SettingsApplier` : `MonoBehaviour`: applies the player settings that live outside the UI (GDD §18.3): window and resolution, V-Sync and frame limit, the graphics preset and its detail rows, brightness, ink outline width, saved bindings and master volume.
- `struct SignalState.UI.PipelineValues`

**SettingsPanel.cs**
- `class SignalState.UI.SettingsPanel` : `MonoBehaviour`: the settings screen (GDD §18.3): seven tabs (Display, Graphics, Camera, Controls, Audio, Accessibility, Game), keyboard and gamepad rebinding, and "Restore defaults" per tab. In the game it is also the pause menu.
- `struct SignalState.UI.Binding`

**TitleMenu.cs**
- `class SignalState.UI.TitleMenu` : `MonoBehaviour`: the title screen in the Boot scene (Lantern Tapes framing, GDD §17.1): continue the autosaved tape, start a new one, open the settings, or quit.

**UiSounds.cs**
- `class SignalState.UI.UiSounds` : `MonoBehaviour`: typewriter clicks for every button in a UI document (AUDIO_DIRECTION §8).

**WarRoomPanel.cs**
- `class SignalState.UI.WarRoomPanel` : `MonoBehaviour`: the grey-box War Room night: spend Action Points on crew orders, end the night, read the regime's telegrams, then the Sunday newspaper and the Day 14 summary (GDD §9, §10.2).

**WorkshopSection.cs**
- `class SignalState.UI.WorkshopSection`: the War Room's workshop and crew column: buy module levels with Parts (GDD §7.5) and choose who is aboard tomorrow (GDD §7.7).
  - `WorkshopSection(VisualElement root, GameSession session, Action changed)`
  - `void Refresh()`

**WorldOverlay.cs**
- `class SignalState.UI.WorldOverlay` : `MonoBehaviour`: draws world-anchored UI: seat names with their current lean over each island, and floating +/− Support numbers over houses when a broadcast lands.
- `struct SignalState.UI.Floater`

