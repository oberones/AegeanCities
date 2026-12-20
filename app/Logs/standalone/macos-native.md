# Native macOS Phase 6 review

December 20, 2026. macOS 27.2 arm64, Unity 6000.6.10f1, Python 3.15.2, Make 3.81 and Xcode command-line tools. The editor resolved its entitlement and updated its license. Both MacStandaloneSupport and Windows x64 Mono were installed.

## Source and inputs

The clean checkout advanced to Windows support commit `d2c9c4c2a4d7eab10c222ffc89556bd727ae2976`. No newer upstream changes were present. Evidence commit `bcd939367bbcd24008d20862e588f9583295b3b6` supplied Windows-Mac-handoff.zip with SHA-256 `ef84a26b68dc0c5b73ac6ab6633d6d0eb281179a56b1367ef409f96bed89501d`. ZIP integrity, report, inventory chains and all 30 input hashes checked out. That Windows snapshot reports a 5bec8f8 base plus working changes. Its manifest `b11e817ae3bd12b81c5c93e07e82241f7ab54890a5e9b5cf57b4c7273ee65576` matched d2c9c4c exactly.

The first build failed because the driver staged a temporary folder alongside Game.app. dbefa54 moved Mac staging to Logs and added checks-only transfer and restore actions. The first qualification then failed because lipo parsed the second architecture as another file. 6d62d58 verifies each slice independently. Final source `6d62d58194e401babc971f1c6b43b319f835493c` has manifest `f7b5f3e9f3df79a3174f5e6de4940901165ae160ce67ae75e439b570b5a1649f`. Only build.py, qualify.py and CampaignResumeChecks.cs needed new recorded hashes, including the expanded C# line range. No release gameplay, serialization, assets, expected measurements or package acceptance rules changed.

## Final evidence

A fresh detached worktree at .qualification/final passed make doctor, make validate, six workflow tests and make build-windows. Both ZIPs passed CRC checks. A separate make qualify snapshot at .qualification/macos-mg8z0rza passed Editor Play, launch, screenshot, both architecture probes, strict signing and inventory checks, 228 reviewed sources and the missing landscape and provenance rejection probes. Mac hashes cover the canonical package member map including documents. Windows hashes cover ZIP bytes.

| Package | Build ID | Members | SHA-256 |
| --- | --- | ---: | --- |
| Mac release | 2aea2b32020f4f1e9d8afaa0f5619a5c | 161 | 1dabb9878ada0a291329bcb1ecd5dbcd6d675a78046a14d8e9b6725080db9bff |
| Mac checks | cef3b7cc987b46099cd02a4cb1e73cfb | 162 | f2f8568ae021d1e78dc47592bcf00cf172f8d28d42e4c6630a2e1c8e80a24601 |
| Cross release | 2c9402a950d14a73b3cee98f467bbb25 | 159 | c19155a5ca6fa51a482aeb15ef6b9c0e91e73001adba4d60543df4c502261c7d |
| Cross checks | bdd1ed4333984d29aae91ff0cb056ffc | 160 | e96d1f79e3e2adbd3aeaa553aa23b2558008d2c4eaa91cc0d155a6efe767ecde |

In the candidate and handoff, app/Logs/self-test.json records 43 passing steps and 60 matches. Both 23.86 and 59.60 observed fps gave 0.12500 months per wall second over ten seconds. The 28 captures in app/Logs/standalone/ga/views and nameplates show the title, preview, town, adventure, history, ledger and harbor at 1280×720, 1600×960, 1920×1080 and 2560×1440. Panels and actions fit, with the construction rail beside the map. The player also checked picking, placement and dispatch. See app/Logs/standalone/packages for Mac receipts and cross/ in the handoff for the Windows cross-build.

## Saves and release review

The checks player loaded all 19 Windows checkpoints plus six manual primaries and five backups individually in clean profiles. Source builds were 9fbe2303b6434e919aced26093663fd3 and d5b660dc22d14da69ae000441a6f7293. Each installed city matched the entire input JSON, including residents, stores, difficulty, map, objectives, history, choices and clocks. After a one-second simulation advance and save, a fresh process reproduced the saved city, population, signature and projected event. The between-campaign result entered Two Sails and both completed accounts retained their endings. See transfers/results.json and its sibling profile directories.

The verification suite exercised all six episodes, four relief/cart combinations, five difficulties, Pylos retry, competing Continue, tutorial repair, delivery and reset, occupied Kallipolis expansion and Open play fishing. It rejected invalid saves and tested recovery and write interruptions. The packaged release used separate copies of Normal checkpoints at 1280×720. Mouse selection, F5, quit prompts and relaunch were exercised. Recorded system output contained music and the suite resolved 15 audio variants. No listening study was conducted.

- Mycenae resumed in April with 540 drachmas, 40 residents and the wheat objective, then advanced to May. One earlier trial lost focus at the quit prompt while a second release window was open. It required termination after F5. A full repeat in isolation saved, quit and reopened normally. The final feast reopened in Lower Tiryns with the grain and seed account and all six notes.
- The tutorial advanced from the repaired road and an incoming household to ten residents. July resumed at lesson 3 with 746 drachmas and eight loads.
- Kallipolis resumed with 88 residents, 2,452 drachmas and 19 loads, reaching 90 residents in July.
- Open play resumed with 40 residents, 2,516 drachmas and 13 loads. February showed 16 loads.
- A damaged primary reopened the January tutorial backup with an explicit recovery notice. Saving kept the predecessor byte-identical. Both private sentinels matched their original bytes. See interactive/ for screenshots and profiles.

## Remaining Windows work

The Windows baseline passed on its earlier snapshot. Run native Windows doctor, validate, workflow tests and qualify again on the new manifest, including player replay, report identity, package reconciliation, tamper probes and release reviews. Run reverse.md from the handoff against that checks player and confirm representative saves in the native release. Full parity remains pending. The Mac cross-build was inspected on Mac only.

The final AEGEAN_REVIEW make qualify invocation passed all eight review rows and rechecked candidate identity and rejection probes. See gate.log in the handoff.
