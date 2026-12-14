# Astro Station (Unity)
2D drag-and-drop sorting puzzle. Unity 6 (6000.6.7f1), C# 9.
Built from the class starter "Lantern Hollow" (the namespace and assembly names LanternHollow are kept from the starter).

## The game
An explosion scattered inhabitants and objects across space. The player drags each of the 10 items
(5 inhabitants + 5 objects) onto the home planet that matches its aesthetic
(Cyberpunk, Steampunk, Bioluminescent, Candy, Crystal).
Wrong planet = lose 1 of 3 lives. 60 s time limit. Win = all 10 sorted. Lose = 0 lives or time out.
A start panel tells the story; "Play again" restarts.

## Commands (through the Coplay MCP tools)
- Compile check: read_console. 0 errors, 0 warnings.
- Test: run_tests (EditMode), then get_test_job until it finishes.
  Activate the testing group first: manage_tools, action activate, group testing.
- Never run Unity from the command line (no -batchmode) and never use dotnet.
  The Editor is already open: use the MCP tools.
- Play: a human presses Play.

## Map
- Assets/Scripts/Tuning.cs             all game numbers, texts, sizes and sprite names
- Assets/Scripts/AstroStationGame.cs   game manager: builds the scene and UI in code, drag and drop, lives, win/lose, restart
- Assets/Scripts/CountdownTimer.cs     pure C# 60 s timer (no Unity API)
- Assets/Scripts/SortingConfig.cs      inhabitant/object to planet pairs
- Assets/Resources/Sprites/            AI-generated sprites, loaded by name from Tuning.cs
- Assets/Resources/Fonts/              Orbitron-Bold font
- Assets/Tests/EditMode/               NUnit tests (CountdownTimerTests, GameRestartTests)
- Assets/Scenes/Main.unity             the only scene (almost empty: the UI is created by code)

## Rules
- All game numbers, texts and resource paths live in Assets/Scripts/Tuning.cs.
- The UI is built in code (no prefabs, no scene objects). Follow the style of the end panel.
- Load sprites and fonts with Resources.Load using the full path (e.g. "Fonts/Orbitron-Bold").
- Write normal C# string literals: never escaped quotes like \"text\".
- Never put new methods inside Awake().
- Never edit a test to make it pass.
- Keep changes small. Touch only files named in the task. Ask before adding a package.
- Unity compiles C# 9. Use block namespaces (namespace LanternHollow { }). Copy the style of Tuning.cs.
- After every change: read_console, then run the EditMode tests.
- If the same Console error appears after two fixes, stop and report it.
- Never delete assets or scenes. Keep every .meta file next to its asset.
- Do not run git commit: a human commits.

## Not now
No menus beyond the start and end panels, no save system, no score, no sound, no extra levels.