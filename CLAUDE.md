@AGENTS.md

## Claude Code only
- Everything shared lives in `AGENTS.md` (imported above) and `Docs/ai/`. Put new shared rules there, not here, so other AIs see them too.
- `.claude/settings.json` blocks reads and edits of Unity-generated folders and Unity YAML assets (scenes, prefabs, materials, `.asset`, `.meta`). If a task really needs one, ask the user instead of working around the block with shell commands.
- The `unity-mcp-skill` skill has MCP for Unity tool details. Load it before larger Unity editing tasks.
- The Unity MCP server is `UnityMCP` (`.mcp.json`). If its tools fail, check that the Unity Editor is open and the MCP for Unity window shows the server running.
