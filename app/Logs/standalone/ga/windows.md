# Windows qualification of the corrected five-start release

The installed Windows release opened and resumed all five starts on ZEUS on December 2, 2026. The console ran 64-bit Windows build 22631, and the game client measured 1280 × 720. The user confirmed that the original game and disc were unavailable on this machine. The packages came from the clean candidate `fb72031d49c73044c456abb1a7fc4ee41e8ef3d0`. Both ZIPs matched the Mac inventories and their Windows copies before they were extracted into separate new directories. [Build review](build-review.md) · [Verified package identities](windows/native/hashes.json)

| Windows x64 package | Build ID | ZIP SHA-256 |
| --- | --- | --- |
| Release | `baf71a88446d4188a3305e904ce6e8ee` | `e53d4c30a2613f473106c99309e3dd910da641360886ad0c6a1769e73b960266` |
| Verification | `23831a71978d4fc2b832878529add28d` | `555092f3adbfbc0925bca8464978e7890a250435aaaa2f9d5bdda438e7aa870f` |

## Installed release

Each start used its own empty save profile. Native Windows mouse and keyboard input selected the title entry, founded the city on Normal, lowered taxes from 12% to 8% in the City ledger, saved with F5 and quit through the game dialog. A new release process used **Continue saved city**, recorded the restored city and exited normally. The tax change survived all five relaunches. Only the two fractional simulation clocks advanced between the paired saves. [Ten save digests and field comparison](windows/native/save-comparison.json) · [Native run summary](windows/native/native-outcome.json)

| Start and landscape | Residents | Sites | Drachmas | Stock in loads | Mode progress | Evidence |
| --- | ---: | ---: | ---: | --- | --- | --- |
| The Broken Route, Argolid rev. 1 | 78 | 57 | 3,900 | 16 wheat, 4 olives, 6 olive oil | The Last Cargo, Alashiya unopened | [Before](windows/native/broken-route-before.json) · [After](windows/native/broken-route-after.json) · [Restored](windows/native/broken-route-restored.png) |
| The Coastal Watch, Messenia rev. 1 | 36 | 127 | 4,250 | 3 olive oil | The Harbor Stores, Methone unopened and the raid dormant | [Before](windows/native/coastal-watch-before.json) · [After](windows/native/coastal-watch-after.json) · [Restored](windows/native/coastal-watch-restored.png) |
| Tutorial, Argolid rev. 1 | 0 | 11 | 750 | 8 wheat | first objective of the First Household lesson | [Before](windows/native/tutorial-before.json) · [After](windows/native/tutorial-after.json) · [Restored](windows/native/tutorial-restored.png) |
| Kallipolis, Kallipolis rev. 1 | 48 | 29 | 2,450 | 8 wheat | unguided town | [Before](windows/native/kallipolis-before.json) · [After](windows/native/kallipolis-after.json) · [Restored](windows/native/kallipolis-restored.png) |
| Open play, OpenPlay rev. 1 | 0 | 19 | 2,600 | empty stores | open founding | [Before](windows/native/open-play-before.json) · [After](windows/native/open-play-after.json) · [Restored](windows/native/open-play-restored.png) |

Site counts include road tiles. At 1280 × 720, all five restored city names fit inside their nameplates, including the complete **PYLIAN HARBOR** label. [Coastal Watch screenshot](windows/native/coastal-watch-restored.png)

The evidence directory contains all five title screens, founding previews, changed ledgers and restored windows, plus both process logs for each start. [Installed-release evidence](windows/native)

## Native verification

The separate verification player exited with code 0 and passed all 26 Windows steps. 21 checkpoints opened in separate verification players through the title and quit menus. All 30 balance observations matched the target sheet and Windows checks build on the candidate Mac checkout. With targets of 24 and 60 fps, the Windows player observed 24.00 and 59.68 fps. The corresponding simulation rates were 0.12500 and 0.12500 city months per wall-clock second. [Native report](windows/native/self-test.json) · [Player log](windows/native/self-test.log) · [Mac comparison](windows/native/mechanics-comparison.txt)

An initial release attempt stopped at the Windows lock screen. The user unlocked the console for the successful release run. A separate extraction of the checks player also exited 0, passed its 26 Windows steps and matched all 30 observations. [Console diagnostic](windows/checks/desktop.txt) · [Initial attempt](windows/lock-before-release/outcome.txt) · [Independent report](windows/checks/self-test.json) · [Independent Mac comparison](windows/checks/mechanics-comparison.txt)
