# Aegean Cities on Windows 11 and macOS

Use the same checkout for development on either host. Each host builds, runs and tests its own player. The Mac can also produce the two Windows ZIPs.

See [distribution](DISTRIBUTION.md) for version tags and the on-demand Mac and Zeus playtest command, `make prerelease TAG=vX.Y.Z`.

## Set up

Install the licensed Unity editor **6000.6.10f1** and Python 3.9 or newer. Use Git and a checkout with the repository's LF rules. Keep private imports outside the Unity project. Exact SHA-256 checks cover source files and Unity metadata. If an old Windows checkout has converted files to CRLF, preserve any local edits and use a fresh checkout. Do not regenerate manifest hashes to work around conversion.

Windows needs x64 Mono player support. The driver looks under `%ProgramFiles%\Unity\Hub\Editor` and `%LOCALAPPDATA%\Unity\Editors`. Set `$env:UNITY` to the full versioned `Editor\Unity.exe` path for a custom installation. Set `$env:PYTHON` to the Python executable if needed. Use PowerShell from the repository root. No Make, Bash or WSL is required.

On Mac install macOS support, command-line developer tools, Make and the Windows Mono module for cross-builds. Set `UNITY` and `PYTHON` to override executable paths. Keep the versioned editor directory.

| Action | Windows PowerShell | Mac |
| --- | --- | --- |
| Inspect prerequisites and content | `.\build.ps1 doctor` | `make doctor` |
| Open the scene | `.\build.ps1 editor` | `make editor` |
| Import and compile | `.\build.ps1 compile` | `make compile` |
| Check simulation initialization in Play mode | `.\build.ps1 play-check` | `python3 app/Tools/build.py play-check` |
| Build and check startup | `.\build.ps1 build` | `make build` |
| Run existing player and compare | `.\build.ps1 test` | `make test` |
| Rebuild and test | `.\build.ps1 validate` | `make validate` |
| Qualify a new candidate | `.\build.ps1 qualify` | `make qualify` |

Close the project in Unity before running batch commands on it. For rapid workflow tests run `python app/Tools/test_build.py` (use `python3` on Mac). The report corruption unit test uses a fixture. Native validation checks the actual player report. For ordinary tests set `REPORT` to override `app/Logs/self-test.json`. Check the exit code before using any report. A failed launch with no new report can leave the last run on disk.

## Outputs and troubleshooting

Windows publishes `app/Release/Aegean-Cities-Windows-x64.zip` and `app/Build/Aegean-Cities-Windows-x64-checks.zip`. Extract into separate empty directories. Launch `Aegean Cities.exe` from the release. Only the verification player includes the test suite and target sheet. Mac retains the universal app and separate Game.app. Use `make build-windows` on Mac for the existing cross-build.

See `app/Logs` for Unity build logs, player logs and the JSON report. Each `standalone/packages/<platform>-<flavor>` directory has the Unity report, packed objects, expected members and final inventory. Preserve all four files together. A failed check, missing measurement or wrong build ID blocks validation. The opening screenshot is `app/shots/now.png`. Inspect the first failing step in the fresh JSON. Negative save tests intentionally log invalid input and write failures.

## Release review

Start from a clean checkout of the intended revision and record `git rev-parse HEAD` and `git status --short`. A local development snapshot can include uncommitted edits. Match manifest hashes as well as the revision across hosts.

1. Run the native qualify command. It creates a unique `.qualification/<host>-…/app` project from reviewed inputs without previous players, Library or private media. Keep that candidate directory. The Editor Play check imports it, then validation builds and runs the native players. The workflow tests missing landscape data, missing origin records and, on Windows, an unexpected file in a disposable ZIP. It leaves the original packages intact.
2. After automation, the driver returns **2** for pending reviews. Make also reports its own errors as 2, so check for the pending message and both `candidate.json` and `reviews.json`. A failed build or check must be resolved before review. Use the candidate's own logs, screenshot and packages for all remaining checks.
3. Extract the release and use a separate, empty profile per start. For example, from the Windows release folder run `& '.\Aegean Cities.exe' --city-profile "$PWD\profiles\tutorial"`. Use Normal and save an identifiable change with F5. Quit, relaunch with the same profile, load and compare landscape, stocks, progress and the change. Archive copies of the slot and expected state. On Mac pass the same flag to the executable inside the release bundle.
4. Follow the [current campaign checklist](specs/003-refactor-mycenaean-campaign/quickstart.md) for Mycenae’s seven chapters and fourteen episodes. Review the [Atlantis orders](app/Assets/Resources/Campaigns/Atlantis.json) and the player captures under `app/Logs/standalone/ga/atlantis`. Check both colony orders, the west crossing, landing and evacuation retries, and the independent refugee save. Exercise branches, retry and ending. Verify tutorial repair, delivery and reset, Kallipolis housing growth, and Open play food supply after relaunch. The current [catalogue](app/Assets/Resources/Starts.json) supersedes the older five-start list. Use the [standalone guide](specs/002-standalone-release/quickstart.md) for backup recovery, private slot isolation, audio and presentation. Use copies and isolated profiles for damage tests. Review the six panels under `app/Logs/standalone/ga/views` and harbor captures at 1280×720, 1600×960, 1920×1080 and 2560×1440. Confirm time advances within 2% at distinct measured frame rates.
5. Put review notes and supporting evidence inside the candidate. For each completed row in `reviews.json`, set `status` to `passed` and `evidence` to a nonempty file path relative to the candidate. Keep failures and omissions visible. Set `$env:AEGEAN_REVIEW` to the candidate directory and repeat `.\build.ps1 qualify` to verify it without rebuilding. Clear the variable with `Remove-Item Env:AEGEAN_REVIEW` afterward. On Mac use `AEGEAN_REVIEW=/absolute/path/to/candidate make qualify`. The final check verifies package and report identities, reruns probes and checks for evidence files. Reviewers judge their contents.

## Mac handoff and parity

Repeat doctor, validate, Windows cross-build and native qualification on a Mac at the same source and manifest revision. Verify arm64 and x86_64 with `lipo -archs "app/Release/Aegean Cities.app/Contents/MacOS/Aegean Cities"`. Keep inventories and results separate by host and build ID.

Exchange copies of the representative saves under each candidate's `app/Logs/standalone/ga/saves` and manual review profiles. Keep each named `city-<id>.json` with its matching `.bak` in the profile’s `standalone` directory. To exercise the legacy path for each start, place a copy at `standalone/city.json` inside an empty destination profile. Load, compare the recorded state, advance, save, quit and resume. Repeat in reverse with Mac-created saves. Preserve the originals and record source and destination build IDs, hashes and observations. Native qualification alone does not establish cross-platform parity.

## Phase 6 transfer verification

The [independent Phase 6 sign-off](app/Logs/standalone/final-release-signoff.md) accepts the tested candidates and records the return-to-Mac sweeps. Public distribution remains on hold pending signing and final package verification.

The [Phase 6 comparison](app/Logs/standalone/cross-platform-parity.md) records the qualified revisions, Windows execution of the Mac-built ZIPs, transfer results and evidence archive. Match the build IDs before reusing a report. For a repeat run, retain each host's original ZIPs separately, verify SHA-256 and CRCs, and reconcile disposable receipt copies against the original archives. Run the transfer sweep separately for each checks executable. Compare the initial load to the source and each restored city to its own saved state. Service walkers can take different routes on independent advances.

See the [Mac review](app/Logs/standalone/macos-native.md) and [Windows baseline](app/Logs/standalone/windows-native.md). The [Mac handoff](https://github.com/oberones/AegeanCities/raw/refs/heads/codex/mac-handoff-phase6/Mac-Windows-handoff.zip) contains reverse.md, transfer.py and expected states. Use a freshly qualified checks player from the corrected sources. Older checks players do not recognize the transfer actions.

Run `python transfer.py "<absolute checks executable>" "<extracted handoff>" "<new output directory>"` on Windows or use python3 on Mac. Keep all three paths separate. For each save, the runner checks the supplied hash and summary, copies it into an isolated profile, then invokes the checks player with `--campaign-slot` and `--campaign-replay transfer`. The player loads through the title, captures the installed city, follows a pending successor if present, advances one simulation second and saves. A second process uses `--campaign-replay restore`. The runner compares the full restored city, population, campaign signature and projected next event. Review every row of results.json and retain the destination inventory with the results. Repeat representative saves in the release. Only native runs in both directions can establish parity.
