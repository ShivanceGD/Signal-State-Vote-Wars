# Code map

> **Generated** by `CodeMapGenerator` after every compile. **Do not edit by hand.** Summaries come from `/// <summary>` comments (rules: AGENTS.md §7). Architecture and intent: [ARCHITECTURE.md](ARCHITECTURE.md).

13 files, 13 types.

## `Assets/`

**GameManager.cs**
- `class GameManager` : `MonoBehaviour`
  - `Slider fuelSlider`
  - `int startingFuel`
  - `Slider votesSlider`
  - `int maxVotes`
  - `Image timerRadialFill`
  - `float levelDuration`
  - `GameObject LevelCompletePanel`
  - `GameObject GameOverPanel`
  - `string NextLevel`
  - `void PauseGame()`
  - `void ResumeGame()`
  - `void MainMenuButton()`
  - `void EndGame()`
  - `void RestartLevel()`
  - `void Nextlevel()`

## `Assets/Prefabs/UiClamp/`

**ClampUIWithinSafeArea.cs**
- `class ClampUIWithinSafeArea` : `MonoBehaviour`
  - `void ClampUi()`

## `Assets/Scripts/`

**CameraFollow.cs**
- `class CameraFollow` : `MonoBehaviour`
  - `float smoothing`

## `Assets/Scripts/Enemy Script/`

**EnemyMover.cs**
- `class EnemyMover` : `MonoBehaviour`
  - `float patrolTolerance`
  - `int minPatrols`
  - `int maxPatrols`
  - `float chaseRange`
  - `float chaseCooldown`
  - `float scrambleDuration`
  - `Transform[] patrolPoints`
  - `AudioClip chaseSound`
  - `GameManager gamemanager`
  - `static bool isGameOver`
  - `void Scramble()`

## `Assets/Scripts/Generic Scripts/`

**MainMenu.cs**
- `class MainMenu` : `MonoBehaviour`
  - `void OnPlayButton(string SceneName)`
  - `void OnExitButton()`

## `Assets/Scripts/Houses Scripts/`

**HouseManager.cs**
- `class HouseManager` : `MonoBehaviour`
  - `GameObject ringsObject`
  - `Material GreenMaterial`
  - `Material RedMaterial`
  - `static int VoteCount`
  - `GameObject successSoundObject`
  - `GameObject failSoundObject`

## `Assets/Scripts/Player Scripts/`

**BoatController.cs**
- `class BoatController` : `MonoBehaviour`
  - `float speed`
  - `float reverseSpeed`
  - `float torque`
  - `float speedIncrease`
  - `float setSpeedTimer`
  - `AudioSource boostSound`
  - `float maxFuel`
  - `float currentFuel`
  - `float fuelConsumptionPerUnit`
  - `AudioSource[] Speeches`
  - `static bool canPlaySpeech`

## `Assets/Scripts/Spwanner/`

**PickupSpwanner.cs**
- `class PickupSpawner` : `MonoBehaviour`
  - `GameObject fuelPrefab`
  - `GameObject speedPrefab`
  - `Transform[] spawnPoints`
  - `float minSpawnInterval`
  - `float maxSpawnInterval`

## `Assets/Tests/EditMode/`

**SimRandomTests.cs**
- `class SignalState.Tests.SimRandomTests`: prove that simulation rolls are deterministic and saveable (GDD §6.4: seeded rolls; reloading must not change outcomes).
  - `void SameSeed_GivesSameSequence()`
  - `void RestoredState_ContinuesExactSequence()`
  - `void Range_StaysInBounds()`
  - `void NextDouble_IsInUnitInterval()`
  - `void Chance_RespectsExtremes()`
  - `void ZeroSeed_IsValid()`

## `Assets/_Game/Scripts/Core/`

**GameInfo.cs**
- `class SignalState.Core.GameInfo`: one place for the game's version and build label (title screen, crash reports, save files).
  - `static string Version`: the version string from Player Settings, e.g. "0.0.1".
  - `static string VersionLabel`: the version plus "dev" in development builds and the Editor, e.g. "0.0.1-dev".

## `Assets/_Game/Scripts/Editor/`

**BuildScript.cs**
- `class SignalState.Editor.BuildScript`: one-command, versioned Windows builds (Production Roadmap, Phase F and P5).
  - `static void BuildWindowsDevelopment()`
  - `static void BuildWindowsRelease()`
  - `static void BuildWindowsReleaseCli()`: command-line entry point for batch-mode release builds; exits with code 1 on failure.
  - `static bool BuildWindows(bool development)`: build a Windows 64-bit player.

**CodeMapGenerator.cs**
- `class SignalState.Editor.CodeMapGenerator`: writes Docs/ai/CODEMAP.md, a one-page map of every game script (types, public members, their doc summaries), so AIs don't have to open every file.
  - `static void GenerateFromMenu()`: manual trigger from the menu; logs the result.
  - `static void Generate(bool log)`: build the markdown and write it if it changed.

## `Assets/_Game/Scripts/Simulation/`

**SimRandom.cs**
- `class SignalState.Simulation.SimRandom`: deterministic, seedable random numbers for every simulation roll (Fact Desk exposure, rumour mutation, vote noise).
  - `SimRandom(ulong seed)`: create a generator from a seed.
  - `ulong State`: the internal state, for save files.
  - `ulong NextULong()`: next raw 64-bit value; the base of every other method.
  - `double NextDouble()`: uniform double in [0, 1).
  - `int Range(int minInclusive, int maxExclusive)`: An integer in [minInclusive, maxExclusive).
  - `bool Chance(double probability)`: true with the given probability (e.g. a 0.35 exposure chance).

