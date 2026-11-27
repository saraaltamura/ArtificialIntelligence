# Lantern Hollow (Unity)
2D platformer. Unity 6 (6000.6), C# 9.

## Commands (through the Coplay MCP tools)
- Compile check: read_console. 0 errors, 0 warnings.
- Test: run_tests (EditMode), then get_test_job until it finishes.
  Activate the testing group first: manage_tools, action activate, group testing.
- Never run Unity from the command line (no -batchmode) and never use dotnet.
  The Editor is already open: use the MCP tools.
- Play: a human presses Play

## Map
- Assets/Scripts/Tuning.cs        all game numbers (Unity units and seconds, Y points up)
- Assets/Scripts/                 game code (assembly LanternHollow)
- Assets/Tests/EditMode/          NUnit tests (assembly LanternHollow.Tests.EditMode)
- Assets/Scenes/Main.unity        the level

## Rules
- All game numbers live in Assets/Scripts/Tuning.cs.
- Never edit a test to make it pass.
- Keep changes small. Touch only files named
  in the task. Ask before adding a package.
- Unity compiles C# 9. Use block namespaces (namespace LanternHollow { }), never namespace LanternHollow;. Copy the style of Tuning.cs.
- After every change: read_console, then run the EditMode tests.
- If the same Console error appears after two fixes, stop and report it.
- Never delete assets or scenes. Keep every .meta file next to its asset.
- Do not run git commit: a human commits.

## Not now
No menus, no save system, no multiplayer.
