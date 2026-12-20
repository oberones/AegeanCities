# Repository Guidelines

## Project Structure

`app/` is the Unity project for Aegean Cities. Open `Assets/Scenes/Aegean.unity` and press Play to run the game in the Editor. Paths below are relative to `app/`.

- `Assets/Scripts/` contains runtime C#. Extend the relevant partial class, such as `CitySimulation` for city rules or `AegeanGame` for player interaction.
- `Assets/Resources/` holds maps, rules, models, shaders, and audio. Keep each Unity asset with its `.meta` file to preserve references.
- `Assets/Editor/` contains import and build code. `Tools/` contains the disc importer, character generators, and mechanics comparison script. Standalone player checks live in `Assets/BuildChecks/`.

## Local Setup and Build

See [BUILDING.md](BUILDING.md) for both hosts, qualification evidence and cross-platform save checks. Use Unity 6000.6.10f1. On Windows 11 run `.\build.ps1 doctor` from the repository root, then `.\build.ps1 validate` to build and test the x64 Mono players locally. Use `.\build.ps1 build` for routine builds, `.\build.ps1 test` to verify an existing build and `.\build.ps1 qualify` for a fresh release candidate.

On macOS run `make help` from the repository root to list commands. Use `make doctor` to check build prerequisites, `make build` to rebuild both players, and `make validate` for a rebuild followed by the standalone tests and mechanics comparison. Use `make test` to verify an existing build and `make qualify` for a fresh release candidate.

For the underlying commands below, run `cd app` from the repository root. Use Unity 6000.6.10f1 with macOS build support. Use the tracked standalone content on a fresh checkout. Qualify from an empty Library and build directory with `make doctor`, `make validate` and `make build-windows`. Follow the native install and content reconciliation steps in `specs/002-standalone-release/quickstart.md`. Historical imports are optional and private. `make private-import DISC="/path/to/Zeus"` extracts owner media under `.private-edition/import/` outside the Unity project.

```sh
UNITY="/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/MacOS/Unity"
"$UNITY" -batchmode -quit -projectPath . -executeMethod CraftBuild.Build
open "Release/Aegean Cities.app"
```

The build produces a universal macOS release, checks that it launches, and captures a screenshot from the separate verification player in `Build/Game.app`.

With **Windows Build Support (Mono)** installed for the same Mac editor, `make build-windows` creates `app/Release/Aegean-Cities-Windows-x64.zip` and `app/Build/Aegean-Cities-Windows-x64-checks.zip`. Extract each to its own folder on Windows. In PowerShell, run the verification player with `$p = Start-Process ".\Aegean Cities.exe" -ArgumentList '--self-test self-test.json -logFile self-test.log' -Wait -PassThru` and check `$p.ExitCode`. Copy the report back to the Mac and run `make mechanics REPORT=/path/to/self-test.json`.

## Coding Style

Use four-space indentation. Follow the surrounding C# style with opening braces on the declaration line, PascalCase types and methods, and camelCase locals. Use snake_case for Python functions and scripts. Preserve serialized field names when editing save models.

## Testing

After rebuilding, run the standalone self-test and compare its measurements with `mechanics.json`.

```sh
"Build/Game.app/Contents/MacOS/Aegean Cities" --self-test "$PWD/Logs/self-test.json"
python3 Tools/check_mechanics.py Logs/self-test.json
```

The player exits with status 1 if a step fails. Inspect that step in the fresh JSON report. The mechanics comparison requires its `measurements` array, which some archived reports omit. Add behavior checks as `Test<Behavior>` methods in the relevant `*Checks.cs` file and call them from the player check sequence.

## Commits and Pull Requests

Recent commits use lowercase, imperative subjects such as `feat: add character inspection` and `refactor: player facing release readiness`. In a pull request, describe the player-visible change and report the checks run. Link a related issue when available and include a screenshot for visual changes.
