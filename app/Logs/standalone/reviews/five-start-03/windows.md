# Windows qualification of the five-start release

The final Windows release opened and resumed all five starts on ZEUS on December 2, 2026, using 64-bit Windows build 22631. The user confirmed the original game and disc were unavailable on this machine. The final build came from the clean checkout at `6f904217e47d7cc57f3499664c0542bb96702a2d`. The ZIP hashes matched the Mac inventories before transfer and the Windows copies before extraction. The release and verification ZIPs were installed into separate new directories. [Build review](build-review.md) · [Verified package identities](windows/run-02/hashes.json)

| Windows x64 package | Build ID | ZIP SHA-256 |
| --- | --- | --- |
| Release | `8b2db2a89537489db82bd762f361dbf6` | `9ecfa9565ed9c708ebf0a5231406f66aa81fbac35477abf30c05fe02dd33b137` |
| Verification | `096ea25d54fb4c64b70950b28759dd46` | `8007e4fc30aa7411ff186e87cbbae12ed456f834daafa0e4fd48170d20a72310` |

## Installed release

Each run used the unlocked Windows console, a 1280 × 720 client window, a new save profile and the Normal difficulty. Native mouse and keyboard input selected the title entry, founded the city, lowered the tax rate from 12% to 8% through the City ledger, saved with F5 and quit through the game dialog. A second process used **Continue saved city**, then saved the restored city and exited normally. All five retained the 8% tax change. The two fractional city clocks were the only fields that differed between each complete pair of saved JSON records. [Save digests and field comparison](windows/run-02/save-comparison.json)

| Start and landscape | Restored city and progress | Evidence |
| --- | --- | --- |
| The Broken Route, Argolid rev. 1 | 78 residents, 57 sites, 3,900 drachmas, 16 wheat, 4 olives, 6 olive oil. The Last Cargo, Alashiya unopened. | [Before](windows/run-02/broken-route-before.json) · [After](windows/run-02/broken-route-after.json) · [Restored town](windows/run-02/broken-route-restored.png) |
| The Coastal Watch, Messenia rev. 1 | 36 residents, 127 sites, 4,250 drachmas, 3 olive oil. The Harbor Stores, Methone unopened and the raid dormant. | [Before](windows/run-02/coastal-watch-before.json) · [After](windows/run-02/coastal-watch-after.json) · [Restored port](windows/run-02/coastal-watch-restored.png) |
| Tutorial, Argolid rev. 1 | 0 residents, 11 sites, 750 drachmas and 8 wheat. The original lesson reopened at its first objective with the disconnected housing plot. | [Before](windows/run-02/tutorial-before.json) · [After](windows/run-02/tutorial-after.json) · [Restored lesson](windows/run-02/tutorial-restored.png) |
| Kallipolis, Kallipolis rev. 1 | 48 residents, 29 sites, 2,450 drachmas and 8 wheat. The established town resumed in unguided play. | [Before](windows/run-02/kallipolis-before.json) · [After](windows/run-02/kallipolis-after.json) · [Restored town](windows/run-02/kallipolis-restored.png) |
| Open play, OpenPlay rev. 1 | 0 residents, 19 sites, 2,600 drachmas and empty stores. The fresh settlement resumed in open play. | [Before](windows/run-02/open-play-before.json) · [After](windows/run-02/open-play-after.json) · [Restored coast](windows/run-02/open-play-restored.png) |

Site counts include road tiles. The evidence directory also holds each title, founding preview, changed City ledger, and both process logs. [Installed-release evidence](windows/run-02)

## Native verification

The independently installed Windows verification player exited with code 0 and passed all 26 Windows steps. Its separate player processes opened 21 saved checkpoints. All 30 observations matched the target sheet and Windows verification build on the matching Mac checkout. At requested rates of 24 and 60 fps the Windows run observed 24.00 and 59.67 fps. Both advanced 0.12500 city months per wall-clock second. [Player report](windows/independent-checks/self-test.json) · [Exit status](windows/independent-checks/checks-exit.txt) · [Mac comparison](windows/independent-checks/mechanics-comparison.txt)

The checks player in the five-start installation repeated the full run. It also exited with code 0, passed all 26 steps and matched all 30 observations. [Five-start run and exit status](windows/run-02/native-outcome.json) · [Second player report](windows/run-02/self-test.json) · [Mac comparison](windows/run-02/mechanics-comparison.txt)

The first input attempt stopped at the Windows lock screen. The user unlocked the console before the successful five-start release run. [Initial outcome](windows/run-01/outcome.txt) · [Console diagnostic](windows/independent-checks/desktop.txt)
