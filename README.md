# Astro Station

A 2D drag-and-drop sorting puzzle made in Unity 6 for the course "Vibe Coding a 2D Game with an AI Agent" (final delivery W14).

An explosion in space scattered the inhabitants and their objects across the universe. Help the sorter robot bring them home: drag each of the 10 items (5 inhabitants + 5 objects) onto the planet that matches its style (Cyberpunk, Steampunk, Bioluminescent, Candy, Crystal).

## How to play
- Press **Play** on the start screen.
- Drag the item in the center onto its home planet with the mouse.
- Wrong planet: you lose 1 of your 3 lives.
- **Win**: all 10 items sorted. **Lose**: 0 lives or the 60 s timer runs out.
- Press **Play again** to restart.
- One round lasts up to 60 s; a new player usually needs 2–3 rounds (about 2–3 minutes) to sort everything correctly.

## Run steps
1. Install **Git** and **Unity Hub**, then install the editor **Unity 6000.6.7f1** from the Hub.
2. `git clone https://github.com/saraaltamura/ArtificialIntelligence.git` into a folder whose path has no spaces or special letters (not a cloud-synced folder).
3. Unity Hub > **Add > Add project from disk** and pick the cloned folder. The first import can take several minutes.
4. Open **Assets/Scenes/Main.unity** and press **Play**.
5. Packaged build (alternative): unzip `Build.zip` and run `AstroStation.exe`.

## Tests
Window > General > Test Runner > **EditMode** > **Run All**. Expected: 2 passed.
- **Test that can fail**: `GameRestartTests` checks that restart resets lives to 3 and the item index to 0. Change `StartingLives` in `Assets/Scripts/Tuning.cs` from 3 to 4 and the test fails; set it back to 3 and it passes.
- `CountdownTimerTests` is weak (see placeholders).

## Starting point
**Your own game**, built on the class starter project (Lantern Hollow). I wrote my own prompts in the class format, following my game briefing: [Game briefing folder (first assignment)](https://drive.google.com/drive/folders/1OnpjskWTs9llrbVlqXq3_U4MWOmMcbuV?usp=sharing).

## System built with the coding agent
The sorting game manager (`AstroStationGame.cs`), built with Cline.
**Agent type: model-based reflex agent**, because it reacts to each drop with fixed condition-action rules but keeps an internal state (lives, remaining items, timer) to decide win or lose.

## Tools
- Coding: Cline in VS Code (model nvidia/nemotron-3.5-lightning-free), connected to Unity through the Coplay MCP.
- Prompts: Gemini Notebook (NotebookLM) with the course slides and my briefing.
- Images: Gemini (Nano Banana). All AI images, rejected ones included, are in `Assets_generated/`.
- Tutor and debugging help: Claude (chat in AI_chat_log/AI(Claude)_chat_log.pdf)

## Placeholders and known limits
- UI is built in code with Unity's legacy Text and plain white buttons (no custom UI art).
- No sound, no music, no animations, one level only.
- If the Orbitron font is not found, the text falls back to Arial.
- Namespace and assembly names are still `LanternHollow`, from the class starter.
- `CountdownTimerTests` only checks its own arithmetic: it stays green if its time limit is changed (checked with 5 instead of 60). I kept it and declare it here.
- `GameRestartTests` tests `ResetGameState()` directly, not the whole Play again flow (panels, queue, sprites).