# Phase 6 platform comparison

The [independent Phase 6 sign-off](final-release-signoff.md) accepts the tested candidates and records the return-to-Mac sweeps. Public distribution remains on hold pending signing and final package verification.

**Full Phase 6 parity passed for the tested revisions and packages.** Both native qualifications, Windows execution of both Mac-built players and both directions of save compatibility passed. The comparison covers functional behavior. Independent simulations can make different random service visits.

December 20, 2026. Windows 11 x64 build 22631, Unity 6000.6.10f1 with Windows Mono, Python 3.13.13, PowerShell 7.6.3 and Git 2.49.0.windows.1. See the [Mac qualification](macos-native.md) and [original Windows review](windows-native.md).

## Source and handoff

Windows main fast-forwarded from `d2c9c4c2a4d7eab10c222ffc89556bd727ae2976` through `dbefa54` and `6d62d58` to `ceb0443f3203ac516544acf3e0457676186fa977`. Both main and the detached validation checkout at `D:/AC6/src` were clean. Only BUILDING.md and the Mac review changed after Mac source `6d62d58194e401babc971f1c6b43b319f835493c`. The LF manifest on both hosts hashes to `f7b5f3e9f3df79a3174f5e6de4940901165ae160ce67ae75e439b570b5a1649f`. No implementation changes required a Mac rebuild.

Fetched [Mac evidence](https://github.com/oberones/AegeanCities/tree/b3ca2668bbb8335dfaf192a2cfe1506842166c74) at `b3ca2668bbb8335dfaf192a2cfe1506842166c74` separately. All three ZIPs passed Get-FileHash SHA-256 and Python testzip before extraction. Mac-Windows-handoff.zip contained 405 entries and hashed to `8a056dccb0b640e690ddf3d408eec13d6cdd009cd3861a1e43e00648de0fa992`. The Mac candidate, gate, eight reviews, report and inventory chains were checked from the handoff. Mac hashes below cover canonical member maps. Windows hashes cover ZIP bytes.

| Player | Unity ID | Members | SHA-256 |
| --- | --- | ---: | --- |
| Mac release | 2aea2b32020f4f1e9d8afaa0f5619a5c | 161 | 1dabb9878ada0a291329bcb1ecd5dbcd6d675a78046a14d8e9b6725080db9bff |
| Mac checks | cef3b7cc987b46099cd02a4cb1e73cfb | 162 | f2f8568ae021d1e78dc47592bcf00cf172f8d28d42e4c6630a2e1c8e80a24601 |
| Mac-built Windows release | 2c9402a950d14a73b3cee98f467bbb25 | 159 | c19155a5ca6fa51a482aeb15ef6b9c0e91e73001adba4d60543df4c502261c7d |
| Mac-built Windows checks | bdd1ed4333984d29aae91ff0cb056ffc | 160 | e96d1f79e3e2adbd3aeaa553aa23b2558008d2c4eaa91cc0d155a6efe767ecde |
| Windows candidate release | 5b21888634ee42f59389a150f8c96fe8 | 159 | 8e925f7d0717810a8a16e7633864feefa9e3efa8dc296e7ea1fcf2d2bad1250a |
| Windows candidate checks | ba0f92969e3240e9bf3d8c18b299d2c4 | 160 | 56b07d37a2119fa0d8a46229385381ddba97f3528ce1098f1f181c87b840b844 |

## Qualification and execution

Doctor confirmed 228 reviewed sources. Clean validation built release `3861b8ccc5314879ad7eefe127c6faeb` and checks `f9f72bdc4a41417682728da84a3dc938`. All six workflow tests passed. The separate candidate at `D:/AC6/src/.qualification/windows-22j76png` passed Editor Play, release startup, screenshot, package reconciliation and player tests. Removing the landscape or its provenance and inserting an unexpected ZIP member each failed as expected. Qualification returned 2 with pending reviews. After all eight reviews the AEGEAN_REVIEW gate repeated identity and rejection checks and returned 0. Unity Search logged an internal indexing exception during Editor Play startup, also seen on the prior Windows baseline. Play initialized and the players passed.

All four reports passed 43 steps, reopened 19 checkpoints and produced identical arrays of 60 matched observations. Each rate sample ran at least ten seconds. The largest within-run difference was below 0.01%, within the 2% limit.

| Report in evidence | Observed fps | Months per wall second |
| --- | --- | --- |
| mac/app/Logs/self-test.json | 23.86 / 59.60 | 0.12500 / 0.12500 |
| development/app/Logs/self-test.json | 23.92 / 59.62 | 0.12500 / 0.12500 |
| candidate/app/Logs/self-test.json | 24.00 / 59.65 | 0.12500 / 0.12500 |
| cross/self-test.json | 23.76 / 59.22 | 0.12501 / 0.12500 |

Both supplied Windows archives reconciled against disposable receipt copies. Every member matched its inventory and extracted bytes. The Mac-built checks executable in `D:/AC6/checks` exited 0 under Start-Process with a fresh Windows report. The mechanics comparison used the Mac handoff's windows-checks inventory and exited 0.

The Mac-built release in `D:/AC6/release` and native candidate in `D:/AC6/native` each loaded copies of Normal Mac checkpoints for all four starts at 1280×720. Scripted mouse and keyboard input advanced play, saved with F5, closed through the quit prompt, relaunched, loaded and saved again. Mycenae retained 540 drachmas and 40 residents. Tutorial resumed at lesson two with eight food loads. Kallipolis grew from 80 to 82 and then 83 residents at the saves. Open play retained 13 loads and 40 residents. Both players' audio session peaks went from 0.081 to below 0.000001 on mute and back to 0.077. This measured output without a listening panel.

The native release also continued The Empty Berth into Two Sails, resumed relief under sail, reopened the grain and seed ending and The Lion Road note, and advanced a Windows-origin Mac save into April. A damaged February tutorial primary recovered January. F5 retained the valid backup and private sentinels. Visual review covered welcome, preview, town, adventure, history, ledger and harbor at 1280×720, 1600×960, 1920×1080 and 2560×1440. The controls and panels fit at each size.

The checks player covered the six episodes, all four relief/cart combinations, five difficulties, inheritance, Pylos retry, competing and interrupted transitions, six notes, tutorial road repair, arrival, delivery and restart, housing growth and food supply. See candidate/review.md for the distinction between release trials and checks automation. An early cross-release click during startup missed the title. The harness waited for the title and the full tutorial repeat passed. The archive retains the early trial and a separate harness invocation error that occurred before launch.

## Save exchange

The original Windows release `9fbe2303b6434e919aced26093663fd3` and checks `d5b660dc22d14da69ae000441a6f7293` supplied 19 checkpoints, six primary saves and five backups. The earlier Windows manifest and revisions are recorded in mac/windows-source.json. Between the Windows baseline and Mac qualification, changes were confined to build tooling, checks-only replay and the manifest. The runtime and save format were unchanged. The Mac gate and all 30 Windows-to-Mac results were reviewed from supplied evidence. Their initial or backup bytes matched the Windows references and their saved hashes matched the return inputs.

| Destination | Mac checkpoints | Mac release profiles | Windows → Mac → Windows | Exit |
| --- | ---: | ---: | ---: | ---: |
| Native Windows checks | 19/19 | 6/6 | 30/30 | 0 |
| Mac-built Windows checks | 19/19 | 6/6 | 30/30 | 0 |

Both results.json key sets matched save-states.json exactly. Each input was copied into its own profile, opened through the title and compared in full. The player advanced one simulated second, saved and exited. Another process restored that generation. Every saved city, resident count and expected signature including the projected event matched its restore. Full JSON comparisons include identity, schema, revision, clocks, map, difficulty, treasury, goods, sites, objectives, choices, orders, cargo, receipts, warnings, lessons and endings. The pending result entered Two Sails once with two outcomes. Completed histories remained intact. All 55 source hashes still matched after both runs.

An additional comparison of the independently advanced states found 52 identical cities after excluding generated revision tokens. Three differed only in walker services. Two Kallipolis saves differed in maintenance risk and wear, and one returning wheat shipment differed in a house's water service (11 versus 12). CitySimulation.Spawn, CreateWalker and Walk use random selection and timing. Serve resets these fields. Eight additional trials per executable on the same Kallipolis input all passed. The Mac-built executable retained risk 4 and wear 2 in repeats and cleared them in its original run. These differences occurred after the matching initial loads. No restore mismatches occurred.

## Evidence

[Download Windows-Phase6-Parity-Evidence.zip](https://github.com/oberones/AegeanCities/raw/aa14c30da06645d0ea8b88bd18ae01c61a887723/Windows-Phase6-Parity-Evidence.zip) from `codex/windows-phase6-parity`. All 2,037 entries passed CRC validation. SHA-256 is `8a306c31a2ab36e8822a0c6f454bf3dd4661cc5acc775b6ccbef49d6313faa0f`.

See final-audit.log, compare.log, comparison.json, native-return/results.json, cross-return/results.json, candidate/native-review/comparison.json and release-review/comparison.json. The archive includes per-process sidecars and logs, selected Editor log excerpts, original native review captures and cross-build previews. The original Mac evidence and executable packages remain separate. Repeat qualification for runtime, serialization, content or tooling changes.
