# Lantern Hollow: Unity starter

The starting point for the class "Vibe Coding a 2D Game with an AI Agent" (Unity edition).
It is an empty Unity 6 project with one passing test. During the class the agent builds the game around it.

## Instructions

1. Install **Git** and **Unity Hub**, then install the editor **Unity 6000.6.10f1** from the Hub
   (add the module for your computer if the Hub asks, nothing else is needed).
2. Get the project: `git clone <URL of this repo>` into a folder whose path has no spaces or special letters.
   (On Windows the folder must be on an NTFS drive, not a network or cloud-synced folder.)
3. Open **Unity Hub > Add > Add project from disk** and pick the cloned folder.
   If the Hub says the editor version is missing, install the version it names.
   The first open imports everything and can take several minutes.
4. When the Console (Window > General > Console) shows no red errors, open
   **Window > General > Test Runner**, choose **EditMode**, and click **Run All**.
   You should see **1 passed** (`SmokeTests / Tuning_Has_Sane_Gravity`).
5. Do the **Unity MCP handout** (connects Cline to the editor). You do this once, at home.

If steps 4 and 5 work, you are ready.

## What is in the project

| Path | What it is |
|---|---|
| `Assets/Scripts/Tuning.cs` | All game numbers (MoveSpeed 2.2, Gravity 18, JumpSpeed 5.88). Units and seconds, Y points up. |
| `Assets/Scripts/LanternHollow.asmdef` | Puts the game code in its own assembly so the tests can see it. |
| `Assets/Tests/EditMode/` | The smoke test and its assembly definition. EditMode tests run without pressing Play. |
| `Assets/Scenes/Main.unity` | The level. Empty for now. |
| `AGENTS.md` | The map the agent reads at the start of every task. You add one rule in Ex 2. |

## Rules for git in Unity

- **Always commit the `.meta` files** together with their assets. Without them, scripts lose their connections.
- Never commit `Library/`, `Temp/`, `Logs/` or `UserSettings/` (the `.gitignore` already keeps them out).
- A GitHub check runs on every push and tells you if a `.meta` file is missing.

## Troubleshooting

| Symptom | Fix |
|---|---|
| "Open with a different version?" | Choose to install 6000.6.10f1. Do not upgrade the project to a newer editor in class. |
| The Test Runner shows no tests | Check that `Assets/Tests/EditMode/LanternHollow.Tests.EditMode.asmdef` exists with its `.meta`, then wait for the compile to finish. |
| Red errors in the Console right after cloning | Close Unity, delete the `Library/` folder, open the project again. |
| Scripts show "Missing" on objects | A `.meta` file was not committed. Restore it from git: `git restore .` |
| The project opens in Safe Mode | Read the first error in the dialog, fix it, then choose "Ignore" only if the Console is clean after. |
