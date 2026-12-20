# Aegean Cities Phase 6 release sign-off

20 December 2026 · Independent macOS review of the Windows return

**Accept the tested candidates for functional use. Hold public distribution.** This decision applies to the identified packages and four current starts. The older five-start checklist was superseded by the campaign refactor and [current qualification guide](../../../BUILDING.md).

| Decision | Status | Basis |
| --- | --- | --- |
| Functional cross-platform parity | PASSED | Exact save restoration, identical mechanics, equivalent campaign outcomes and timing within tolerance |
| Native release qualification | PASSED | Both native candidates passed their automated and eight-row review gates |
| Release candidate acceptance | PASSED | The independent audit and supplementary transfers reproduced the required behavior |
| Public distribution | BLOCKED | The Mac release has an ad hoc signature. Developer ID signing and notarization remain outstanding. Verify channel requirements, signing and final delivery packages before publishing. |

## Scope and provenance

Mac source `6d62d58194e401babc971f1c6b43b319f835493c`, Windows source `ceb0443f3203ac516544acf3e0457676186fa977` and reviewed main `f9df1577ac069149b814925169f9bf01869f5c47` differ only in BUILDING.md and review documents. Unity 6000.6.10f1 used manifest SHA-256 `f7b5f3e9f3df79a3174f5e6de4940901165ae160ce67ae75e439b570b5a1649f`. The audit checked 228 reviewed inputs, reconstructed packed-object origin records, matched Unity reports, expected files, inventories and candidate identities, and verified checks-only inclusion of the target sheet. No unreviewed contributions were found.

Mac digests cover canonical member maps including documents. Windows digests cover ZIP bytes.

| Player | Unity ID | Members | SHA-256 |
| --- | --- | ---: | --- |
| Mac release | 2aea2b32020f4f1e9d8afaa0f5619a5c | 161 | 1dabb9878ada0a291329bcb1ecd5dbcd6d675a78046a14d8e9b6725080db9bff |
| Mac checks | cef3b7cc987b46099cd02a4cb1e73cfb | 162 | f2f8568ae021d1e78dc47592bcf00cf172f8d28d42e4c6630a2e1c8e80a24601 |
| Mac-built Windows release | 2c9402a950d14a73b3cee98f467bbb25 | 159 | c19155a5ca6fa51a482aeb15ef6b9c0e91e73001adba4d60543df4c502261c7d |
| Mac-built Windows checks | bdd1ed4333984d29aae91ff0cb056ffc | 160 | e96d1f79e3e2adbd3aeaa553aa23b2558008d2c4eaa91cc0d155a6efe767ecde |
| Windows candidate release | 5b21888634ee42f59389a150f8c96fe8 | 159 | 8e925f7d0717810a8a16e7633864feefa9e3efa8dc296e7ea1fcf2d2bad1250a |
| Windows candidate checks | ba0f92969e3240e9bf3d8c18b299d2c4 | 160 | 56b07d37a2119fa0d8a46229385381ddba97f3528ce1098f1f181c87b840b844 |

I reran the Mac gate on a copy of macos-mg8z0rza and compared the copy with the original, including all 323 package files. Strict code signature verification passed for both bundles. The release is universal arm64 and x86_64. The checks launcher is arm64. Both signatures are ad hoc. The Mac-built Windows executables have empty embedded certificate tables. Native Windows signing was not independently established.

The original Mac-built Windows ZIPs passed CRC and full byte reconciliation using disposable receipts. I repeated the unexpected ZIP member rejection. For native Windows I verified the receipt chains and Windows execution records. Those ZIP bytes were absent from the return archive. Windows execution evidence comes from Windows 11 x64 build 22631. No Windows binary ran on the Mac.

The [Windows comparison](cross-platform-parity.md) satisfies the original return instructions. Windows doctor, clean validation, six workflow tests, both supplied players and both save sweeps passed. The first qualification exit of 2 corresponds to eight pending reviews. The completed gate exited 0. The Windows editor excerpt shows an exception in Unity Search startup indexing. The Play driver requires the scene initialization marker before building. The successful subsequent builds, startup, captures, self-tests and gate show no observed runtime impact. The excerpt omits the marker itself. Missing landscape and missing provenance probes failed as intended on both hosts, as did the extra ZIP member on Windows.

A separate clean macOS 27.2 arm64 checkout at the reviewed main passed doctor, validate, all six post-build workflow tests and build-windows. Its release/checks IDs are `7566da66a7a64828b9121e05b1bd6fdf` and `f8f58654ba8046e5b166c3cc07522e97`. Its cross-build IDs are `ef870b23c84c4ae8a7bfed38c3d1a8f3` and `77ef7f54cd1d4577bcbec5333e1a17f1`. These are build verification outputs only. The fresh cross-build ZIPs passed member and CRC checks and have no Windows execution claim.

## Mechanics and timing

The repository comparator matched each report to its own checks inventory, platform, ruleset and sheet. All five reports passed 43 steps, 19 title replays and the same ordered array of 60 unique measurements. Each sample lasted at least ten seconds. All rates agreed within 2%.

| Report | Measured fps at 24 / 60 | Months per wall second |
| --- | --- | --- |
| Mac candidate | 23.86 / 59.60 | 0.12500 / 0.12500 |
| Windows development | 23.92 / 59.62 | 0.12500 / 0.12500 |
| Windows candidate | 24.00 / 59.65 | 0.12500 / 0.12500 |
| Mac-built checks on Windows | 23.76 / 59.22 | 0.12501 / 0.12500 |
| Clean Mac rerun | 23.90 / 59.50 | 0.12500 / 0.12500 |

## Save exchange

| Direction | Passed | Scope |
| --- | ---: | --- |
| Windows → Mac | 30/30 | 19 original checkpoints, six primaries, five backups |
| Mac → native Windows | 55/55 | 19 Mac checkpoints, six release profiles, 30 resaved Windows cities |
| Mac → Mac-built Windows | 55/55 | Same inputs, separate processes and profiles |
| Windows → Mac → native Windows | 30/30 | Included in the first 55 |
| Windows → Mac → Mac-built Windows | 30/30 | Included in the second 55 |
| Native Windows return → Mac | 55/55 | Supplementary, including all 30 Windows-origin cities |
| Mac-built Windows return → Mac | 55/55 | Supplementary, including all 30 Windows-origin cities |

I matched the original Windows sources to the pinned baseline archive and the Mac handoff to the retained candidate. Every result key and source hash matched. I checked process logs, full title-load JSON, clocks, revision changes, advanced snapshots, saved generations, second-process reloads, resident counts and byte-identical signatures including projected events. Full comparisons cover schema, stores, sites, households, tutorial, objectives, inheritance, orders, cargo, warnings, choices and receipts. Sources were rechecked afterward.

The pending result entered Two Sails once, retaining two outcomes. Each Windows sweep retained all four ending histories with their accounts and choices. The supplementary Mac runs preserved those endings and the already advanced successor. The 110 returns used 220 fresh Mac checks processes.

Of 55 independent Windows advances, 52 matched apart from revision tokens. Two Kallipolis cities varied only in site risk and wear. A returning wheat shipment differed only in water service at one house, 11 versus 12. Spawn selects a random source, CreateWalker randomizes starting phase and Walk can choose a random road. Serve clears wear and risk or restores water to 12. All 16 repeated Kallipolis transfers restored exactly. The same cross-built executable also retained wear on repeats after clearing it in its first run. No differences involved inventory, cargo, objectives or progression. Independent simulations can diverge after load. No gameplay change was warranted.

## Gameplay and presentation

The checks suites cover six episodes, all four relief and cart combinations, five difficulties, inherited Pylos retry, six notes and the ending, interrupted saves and competing Continue. They also exercise road repair, household arrival, food delivery and tutorial restart, Kallipolis growth and Open play food supply.

I compared eight native Windows release trials and four Mac-built Windows release trials to their inputs and relaunch files. Both used scripted mouse and keyboard input, F5, the quit prompt and separate processes. The native recovery trial retained the predecessor and private sentinels. Both Windows audio sessions measured about 0.081 before mute, below 0.000001 muted and 0.077 restored. The checks resolved 15 audio variants. The initial premature cross-release click and harness argument error remain documented. Corrected trials passed.

I reviewed welcome, preview, town, adventure, history, ledger and harbor captures at 1280×720, 1600×960, 1920×1080 and 2560×1440. Actions stayed inside panels, the build rail left the map visible and harbor labels remained in view. The cross-build archive provides reduced previews. Native sets include original sizes. These observations and the [Mac review](macos-native.md) support functional acceptance. First-time pacing, the five-person usability criteria and subjective listening quality remain unverified.

The copied Mac release passed eight scripted two-launch trials with 16 clean exits. Seven used native Windows resaves covering Mycenae, tutorial, grown Kallipolis, fed Open play, a coastal warning, the returned successor and the ending. A separate native Windows checkpoint supplied the still-pending result. Continue opened the watch coast with 1,750 drachmas and 16 residents and reload retained two outcomes. Each first F5 save matched the second launch input byte for byte. The ending retained all six outcomes.

## Evidence

The final audit ZIP has 1,511 entries. CRC checks and all 1,510 listed SHA-256 checks passed. The Windows return has 84,864,718 bytes and 2,037 entries. All CRCs and all 2,036 listed file hashes passed, with no extra files or duplicate paths. The three Mac handoff archives also passed independent SHA-256 and CRC checks.

| Archive | Evidence commit | ZIP SHA-256 |
| --- | --- | --- |
| [Mac-Phase6-Final-Signoff-Evidence.zip](https://github.com/oberones/AegeanCities/raw/404f3fbdadcee5c21dd084f76dd491257f043e57/Mac-Phase6-Final-Signoff-Evidence.zip) | `404f3fbdadcee5c21dd084f76dd491257f043e57` | `d6cce090bb883846c8de1c0a5bb37c9742cf21707f83df7a18c2979c83f51dce` |
| [Windows-Phase6-Parity-Evidence.zip](https://github.com/oberones/AegeanCities/raw/aa14c30da06645d0ea8b88bd18ae01c61a887723/Windows-Phase6-Parity-Evidence.zip) | `aa14c30da06645d0ea8b88bd18ae01c61a887723` | `8a306c31a2ab36e8822a0c6f454bf3dd4661cc5acc775b6ccbef49d6313faa0f` |
| [Mac-Windows-handoff.zip](https://github.com/oberones/AegeanCities/raw/b3ca2668bbb8335dfaf192a2cfe1506842166c74/Mac-Windows-handoff.zip) | `b3ca2668bbb8335dfaf192a2cfe1506842166c74` | `8a056dccb0b640e690ddf3d408eec13d6cdd009cd3861a1e43e00648de0fa992` |
| [Aegean-Cities-Windows-x64.zip](https://github.com/oberones/AegeanCities/raw/b3ca2668bbb8335dfaf192a2cfe1506842166c74/Aegean-Cities-Windows-x64.zip) | `b3ca2668bbb8335dfaf192a2cfe1506842166c74` | `c19155a5ca6fa51a482aeb15ef6b9c0e91e73001adba4d60543df4c502261c7d` |
| [Aegean-Cities-Windows-x64-checks.zip](https://github.com/oberones/AegeanCities/raw/b3ca2668bbb8335dfaf192a2cfe1506842166c74/Aegean-Cities-Windows-x64-checks.zip) | `b3ca2668bbb8335dfaf192a2cfe1506842166c74` | `e96d1f79e3e2adbd3aeaa553aa23b2558008d2c4eaa91cc0d155a6efe767ecde` |
| [Windows-Mac-handoff.zip](https://github.com/oberones/AegeanCities/raw/bcd939367bbcd24008d20862e588f9583295b3b6/Windows-Mac-handoff.zip) | `bcd939367bbcd24008d20862e588f9583295b3b6` | `ef84a26b68dc0c5b73ac6ab6633d6d0eb281179a56b1367ef409f96bed89501d` |

Keep evidence branches separate. Repeat affected qualification after changes to implementation, content, save format or packaging. Reconcile and test the final signed artifacts before distribution.
