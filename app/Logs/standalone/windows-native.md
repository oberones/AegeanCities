# Native Windows 11 release review

On December 20, 2026 the local Windows 11 x64 host (build 22631) built both players with Unity 6000.6.10f1 and Python 3.13.13. The candidate used an isolated project with fresh Library and output directories. Its source was the working tree based on `5bec8f8f0cdf7fa10ab14e4ca205060e91d8fed7` plus the uncommitted Windows changes. Match the content manifest SHA-256 `b11e817ae3bd12b81c5c93e07e82241f7ab54890a5e9b5cf57b4c7273ee65576` when comparing platforms.

| Package | Unity build ID | Files | ZIP SHA-256 |
| --- | --- | --- | --- |
| Release | `9fbe2303b6434e919aced26093663fd3` | 159 | `8db39cdb1eb72a0a52d9ddbd152145e8c5003774a3c4279f783b41c1e62cc622` |
| Checks | `d5b660dc22d14da69ae000441a6f7293` | 160 | `d48f5ae247ecfe87861c7094b0157e5ab459a588c235909bd9aa7ef5a3f7338a` |

The original five-start release record predates the campaign refactor. This review covers all four starts in the current catalogue, including the six episodes of Mycenaeans. It combines interactive checks of the extracted release with the separate verification player's scenario tests. It does not establish Mac compatibility or include an external player study.

## Installed game

I used isolated profiles and the 1280×720 window. Each test ended with a new process loading the saved city.

- **Mycenaeans.** Started The King’s Measure on Normal, accepted Hera’s vow in Five Cups, saved and quit. On reload Mycenae had 540 drachmas and 40 residents. The ledger offered to reserve five wheat for the households, retaining the choice.
- **Tutorial.** Inspected the disconnected plot, pressed R, built the missing road and saved with F5. Save and quit made a second generation. The May city resumed at lesson 2 with 746 drachmas and eight food loads. Ten residents moved in. Opening the vendor for 26 drachmas led to delivery, seven loads remaining and completion. Restart restored lesson 1, 750 drachmas and zero residents.
- **Kallipolis.** Opened a copy of the grown-town verification checkpoint. Lowered taxes from 12% to 8%. The new release save reopened with 87 residents, 2,439 drachmas and 15 loads. The ledger retained 8% as the population rose to 90.
- **Open play.** Started from the fed-town verification checkpoint. Food rose from 16 to 19 loads. February reopened with 40 residents, 2,515 drachmas and 19 loads. Food reached 25 by April without campaign objectives.
- **Recovery.** With a damaged primary in a disposable tutorial profile the release explicitly reported recovery and reopened the April predecessor. Saving again left two readable generations. Both private slot sentinel hashes matched their originals.
- **Controls and audio.** Mouse picking, keyboard road placement, F5, Alt+F4 and the save prompt worked. Mute changed to Unmute and back. Music was audible after restoring the original setting. The player suite checked 15 audio variants.

## Campaign, presentation and validation evidence

The verification player exercised all four grain/tools and seed/millstones combinations, five difficulty levels, a missed fire cutoff and retry from the inherited Pylos opening. It reopened 19 checkpoints in separate processes. I loaded a copy of the final feast in the release. The Lower Tiryns account named the millers’ relief grain and the seed jars, displayed all six notes and opened the Pylos note. Branch sweeps and retry used the automated player.

I reviewed the welcome, preview, town, adventure, history, ledger and harbor captures at 1280×720, 1600×960, 1920×1080 and 2560×1440. The panels fit the viewport, with actions visible and the city controls beside the map. The player exercised dispatch, home placement and granary picking at each size. The checks player measured 0.12500 months per wall second at both 24.00 and 59.33 fps.

All 43 steps passed and 60 observations matched. Removing the Mycenae landscape, removing its provenance entry and inserting an extra ZIP member each failed as expected. The editor logged an internal Unity Search indexing exception during batch Play startup. The simulation initialized, and both player builds and their checks completed.

The local candidate is `.qualification/windows-w1h_tua_`. Its `app/Logs` contains the JSON report, standalone inventories, captures and checkpoint saves. The [Mac verification procedure](../../../BUILDING.md) requires fresh native results and save transfers in both directions before parity sign-off.
