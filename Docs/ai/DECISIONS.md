# Decisions log

> Append-only. One entry per decision the user agreed to: date, decision, why, and where it's documented. Newest at the bottom.

| Date | Decision | Why | Details |
|---|---|---|---|
| 2026-12 (design phase) | **PC-only premium release** (no mobile or web), aiming for indie game of the year | Depth of systems needs PC; premium, no ads | GDD §1, §22 |
| 2026-12 (design phase) | **Pitch: "your only and best weapon is voice"**; 60-day countdown to the election; hidden regime gambits (fake interrogations, custody) steal days | Theme and tension | GDD §1, §3, §10 |
| 2026-12 (design phase) | **Election made concrete:** 21 seats, 11 to win, registration, turnout, Poll Watchers, fraud | Keep the election at the heart of the game | GDD §4 |
| 2026-12 (design phase) | **Boat as a main character:** 4 refits, 9 modules × 5 levels, gadgets, crew stations, cosmetics | User request: "boat theme and upgrades" | GDD §7 |
| 2026-12-17 | **Master docs:** `SIGNAL_STATE_GDD.md` (rules and numbers) + `SIGNAL_STATE_BIBLE.md` (meaning and glossary); older GDDs archived | One source of truth | Docs/GDD/README.md |
| 2026-12-17 | **13 headline endings + 6 layers** (incl. 7 boat fates) | User request: multiple endings | GDD §13 |
| 2026-12-17 | **Art style: Clear-Line Noir with Returning Colour** | Chosen after comparing reference images of 5 styles | `SIGNAL_STATE_ART_BIBLE.md`, `Docs/ArtRefs/` |
| 2026-12-17 | **AI workflow:** `AGENTS.md` as the shared context for all AIs, `CLAUDE.md` imports it, `Docs/ai/` for status, architecture and decisions; standard XML doc comments instead of the Unity-AI-Context package; pro-workflow not adopted | Works with any AI, no extra dependencies | AGENTS.md |
| 2026-12-17 | **MCP for Unity embedded** in `Packages/` (was a path in Downloads); `.mcp.json` added to the repo | Project must work on any machine and for any AI | AGENTS.md §3 |
| 2026-12-17 | **Scenes are built in the Unity Editor and saved, never generated at runtime;** runtime `Instantiate` only for dynamic objects from prefabs | User rule; scenes must be visible and editable in the Editor | AGENTS.md §6 rules 6–11, ARCHITECTURE §3 |
| 2026-12-17 | **Production roadmap:** phases F, P0–P6 with exit gates; about 33–40 months to launch | User request | `Docs/PRODUCTION_ROADMAP.md` |
| 2026-12-17 | **Project identity:** product name "Signal State", ID `com.ShivanceGames.SignalState`, version 0.0.1 (0.0.x during Phase F); Mono for development, IL2CPP for release | Matches the game's title and the roadmap's versioning | ProjectSettings, roadmap P5 |
| 2026-12-17 | **No player builds unless the user asks**; build script exists but is run only on request | User instruction ("dont make a windows build") | AGENTS.md §6 rule 5 |
| 2026-12-17 | **Input:** keep "both" input systems until `BoatController` is rewritten in P0; new code uses the Input System only | The jam boat uses the old `Input` class | AGENTS.md §7 |
| 2026-12-17 | **Token guards:** AIs never read or edit Unity YAML or generated folders; they use the MCP instead | Biggest token cost in Unity projects; prevents corrupted assets | AGENTS.md §6, `.claude/settings.json`, `.cursorignore` |
