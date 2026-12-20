# Complete Aegean Cities Phase 6 on Windows 11

Work autonomously in oberones/AegeanCities. Repeat native Windows qualification on updated main, verify all reverse saves, and run both exact Windows packages built on the Mac. Investigate failures, fix regressions and rerun affected checks. Preserve local changes, personal saves, prior candidates and all supplied evidence. Stop only for genuine blockers.

## 1. Establish the baseline

Inspect Git status, fetch origin and fast-forward main safely. Use a fresh worktree if necessary. Confirm main includes d2c9c4c (Windows support), dbefa54 (Mac staging and transfer actions), 6d62d58 (architecture checks) and ceb0443f3203ac516544acf3e0457676186fa977 (documentation). Compare subsequent changes with Mac qualified source 6d62d58194e401babc971f1c6b43b319f835493c. Record HEAD, clean status, manifest and any differences that require Mac retesting.

Read AGENTS.md, BUILDING.md, app/Logs/standalone/{windows-native,macos-native}.md, specs/002-standalone-release/quickstart.md, specs/003-refactor-mycenaean-campaign/{quickstart.md,contracts/saved-run.md}, app/Tools/{build,qualify,test_build}.py and CampaignResumeChecks.cs.

Expected qualified app/content-manifest.json SHA-256 is f7b5f3e9f3df79a3174f5e6de4940901165ae160ce67ae75e439b570b5a1649f. Preserve exact hashes and LF rules. If main has moved, use an additional clean checkout of the qualified revision for cross-package comparisons where necessary.

## 2. Retrieve all three mandatory archives

Use the following GitHub downloads or fetch codex/mac-handoff-phase6 without merging it. For authenticated Git retrieval, run git fetch origin codex/mac-handoff-phase6, record git rev-parse FETCH_HEAD and use git archive --format=zip --output=<new-outer-zip> <recorded-commit> Mac-Windows-handoff.zip Aegean-Cities-Windows-x64.zip Aegean-Cities-Windows-x64-checks.zip. Extract the outer ZIP to a new short path. The earlier evidence commit 4b73a4a contains only the handoff.

- [Mac reports, profiles and transfer runner](https://github.com/oberones/AegeanCities/raw/refs/heads/codex/mac-handoff-phase6/Mac-Windows-handoff.zip)
  SHA-256 8a056dccb0b640e690ddf3d408eec13d6cdd009cd3861a1e43e00648de0fa992
- [Mac-built Windows x64 release](https://github.com/oberones/AegeanCities/raw/refs/heads/codex/mac-handoff-phase6/Aegean-Cities-Windows-x64.zip)
  SHA-256 c19155a5ca6fa51a482aeb15ef6b9c0e91e73001adba4d60543df4c502261c7d
  Build ID 2c9402a950d14a73b3cee98f467bbb25, 159 members
- [Mac-built Windows x64 checks](https://github.com/oberones/AegeanCities/raw/refs/heads/codex/mac-handoff-phase6/Aegean-Cities-Windows-x64-checks.zip)
  SHA-256 e96d1f79e3e2adbd3aeaa553aa23b2558008d2c4eaa91cc0d155a6efe767ecde
  Build ID bdd1ed4333984d29aae91ff0cb056ffc, 160 members

Before executing anything, verify each ZIP with Get-FileHash -Algorithm SHA256 and Python zipfile.testzip(). Extract into three distinct empty directories. Keep native Windows outputs separate from these identically named cross-build ZIPs. Never run a mismatched package.

Inspect candidate.json, reviews.json, gate.log, macos-native.md, reverse.md, transfer.py, save-states.json, transfers/results.json, app/Logs/self-test.json, screenshots and inventories. Verify the Mac release ID 2aea2b32020f4f1e9d8afaa0f5619a5c and checks ID cef3b7cc987b46099cd02a4cb1e73cfb. Confirm the 30 Windows-to-Mac results, all 55 return save hashes and the report and inventory chains.

## 3. Run both Mac-built Windows packages on Windows

Compare every ZIP member and digest against the corresponding handoff cross/windows-release or cross/windows-checks inventory. Use app/Tools/check_content.py --reconcile with disposable copies of the matching receipt directories and --artifact pointing to the original ZIP. Keep source evidence read-only.

Run the extracted Mac-built checks executable with --self-test and -logFile using Start-Process -Wait -PassThru, fresh absolute paths and a separate output tree. Require exit 0, a fresh report with platform windows and build ID bdd1ed4333984d29aae91ff0cb056ffc, all 43 steps, 19 checkpoints and 60 matched observations. From the qualified repository root run

    python app/Tools/check_mechanics.py <fresh-cross-report> --inventory <handoff>/cross/windows-checks/inventory.json

Launch the extracted Mac-built release with isolated absolute --city-profile paths. Exercise all four starts, audio and controls, F5, complete exit, relaunch and reload. Include a transferred Mac save. Capture screenshots, states and logs. Record failures separately from native builds. Do not substitute a locally rebuilt executable for either downloaded package.

## 4. Repeat native Windows qualification

Confirm Windows 11 x64, licensed Unity 6000.6.10f1, Windows x64 Mono support, Python 3.9+, PowerShell and Git. Use clean Library and output directories. Run from the repository root

    .\build.ps1 doctor
    .\build.ps1 validate
    python app/Tools/test_build.py
    .\build.ps1 qualify

Inspect exit codes. Initial qualification exit 2 means pending reviews only when the pending message and both candidate.json and reviews.json exist. Require fresh release and checks packages, startup, screenshot, inventory reconciliation, 43 steps, 60 measurements, 19 checkpoints, missing landscape, missing provenance and unexpected ZIP member rejection, save protection, interrupted and competing transitions. Verify simulation rates within 2% at distinct observed fps over ten seconds.

Review the candidate's own extracted native release using separate Normal profiles. Play, change, save, quit fully, reopen and compare Mycenaeans, Tutorial, Kallipolis and Open play. Cover six episodes, four relief/cart combinations, inheritance, Pylos retry, ending and notes, tutorial repair, delivery and restart, Kallipolis growth, Open play food, backup recovery and private sentinels. Check mouse, keyboard, quit prompts, audio and mute restoration. Review welcome, preview, town, adventure, history, ledger and harbor at 1280×720, 1600×960, 1920×1080 and 2560×1440. Distinguish automated coverage from interactive observations.

Record real evidence inside the candidate. Complete only supported reviews.json rows. Set $env:AEGEAN_REVIEW to the candidate path, rerun .\build.ps1 qualify and require exit 0. Clear the variable afterward.

## 5. Verify Mac-to-Windows compatibility and round trips

Use the newly qualified native Windows checks player for the primary sweep. From the handoff directory run the equivalent of

    python transfer.py "C:\AC6NativeChecks\Aegean Cities.exe" . C:\AC6NativeResults

Use fresh absolute paths and a nonexistent results directory. Repeat with the Mac-built Windows checks executable and a separate new output directory. Require exit zero and an exact match between results.json keys and all 55 save-states.json entries for each sweep. Require 19 Mac checkpoints, six Mac release profiles and 30 Windows → Mac → Windows generations, with no skipped or failed rows.

Verify isolated copies, title load, full state comparison, simulation advance, save, process exit, independent restore and expected versus observed signatures. Check identity, schema, revision, calendar, map, difficulty, treasury, goods, residents, buildings, objectives, choices, orders, cargo, receipts, warnings, tutorial, endings and projected events. Confirm Two Sails is entered once from the pending result and completed histories remain intact. Inspect sidecars and logs on discrepancies. Recheck original hashes afterward.

Also use the extracted native Windows release for active campaign, transition, cargo or warning, ending, tutorial, grown Kallipolis, fed Open play and Windows-origin Mac-resaved examples. Copy each to standalone/city.json under its own --city-profile. Advance, F5, quit, relaunch and compare. Record screenshots and expected versus actual state.

## 6. Resolve, document and publish

Preserve gameplay, serialization, exact provenance, shared Python tooling, Make and PowerShell. Never weaken gates or change expected measurements to pass. Preserve failed evidence. Repeat affected runs after fixes and identify any necessary Mac requalification.

Write app/Logs/standalone/cross-platform-parity.md and update BUILDING.md as needed. Include source and evidence revisions, hashes, build IDs, paths, review results, timing, both directions, round trips, and separate results for both Mac-built Windows packages. Commit and push source and documentation to main. Keep generated evidence and packages out of main.

Archive reports, inventories, reviews, screenshots, logs and representative saves as Windows-Phase6-Parity-Evidence.zip. Verify integrity and SHA-256. Commit and push it on codex/windows-phase6-parity. Verify both remote tips and provide the download link.

Return a concise passed, failed, blocked or pending table for native development, qualification on each host, cross-build and Windows execution, both save directions, round trips, gameplay, mechanics, presentation, controls and content integrity. State any residual risks. Declare full parity only when the evidence supports equivalent implementation revisions, both native qualifications, both save directions and successful Windows execution of the supplied Mac-built packages.
