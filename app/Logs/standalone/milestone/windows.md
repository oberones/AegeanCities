# Windows milestone qualification

T029 passed on ZEUS, a 64-bit Windows machine running build 22631 with a Radeon RX 7900 XTX. The installed release ran at 1280 × 720. Both ZIPs came from clean candidate `23dd53b85b7598177178f821804957c46946556a`. The Mac and Windows checked their SHA-256 digests before installation. The release and verification player were extracted into separate, new directories. [Archive identities](windows/console/hashes.json)

| Package | Unity build ID | ZIP SHA-256 |
| --- | --- | --- |
| Windows x64 release | `7c9b412eecdc46cfb7be6b67a15fd523` | `7e28ff2d36825c3712c0065750d535234862dceb5d07461bdbdb8261e48eb2ce` |
| Windows x64 checks | `d0eb85f3320c4099b838ee62bb68cfff` | `2e0a0258644cc42e445c51d6fd2a0397dc2679f9bc5fa3312fc814921c054565` |

## Installed release

Native mouse clicks selected **The Broken Route**, kept **Normal**, and founded Asine from the title in a new save profile. In **Other cities**, the player opened Alashiya, sold one olive oil at 51 drachmas, and bought one bronze at 76. The treasury went from 3,900 to 3,875. The later receipt identified delivery to the storehouse at (19, 24). [Title](windows/console/title.png) · [Founding preview](windows/console/founding.png) · [Objectives](windows/console/objectives.png) · [Trade ledger](windows/console/trade.png)

The run saved with F5 and exited through the game's quit dialog. A second release process opened the same profile. **Continue saved city** restored Asine and the completed opening orders. A second F5 recorded the restored city. Both processes exited normally. [Continue on title](windows/console/continue-title.png) · [Restored town](windows/console/restored.png) · [First process log](windows/console/release-new.log) · [Relaunch log](windows/console/release-continue.log)

| City record | Before quit | After Continue |
| --- | --- | --- |
| Start and terrain | broken-route, Argolid revision 1 | broken-route, Argolid revision 1 |
| Episode and date | The Last Cargo, January 1198 BC | The Last Cargo, January 1198 BC |
| Population and placed sites, including roads | 78 residents, 57 sites | 78 residents, 57 sites |
| Treasury and trade | 3,875 drachmas, Alashiya open, one oil sale and one bronze receipt | 3,875 drachmas, Alashiya open, one oil sale and one bronze receipt |
| Stock in loads | 16 wheat, 4 olives, 5 olive oil, 1 bronze | 16 wheat, 4 olives, 5 olive oil, 1 bronze |

All other goods had zero stock. A field-by-field comparison found that only the two fractional simulation clocks had advanced between the snapshots. [Before quit](windows/console/before-quit.json) · [After Continue](windows/console/after-continue.json) · [Native run summary](windows/console/native-outcome.json)

## Installed verification player

The separate Windows player exited with code 0. All 14 steps passed and all 30 gameplay observations matched the target sheet on the candidate Mac checkout. The timing check observed 24.00 and 59.69 frames per second, with 0.12500 city months per wall-clock second in both runs. [Windows self-test](windows/console/self-test.json) · [Player log](windows/console/self-test.log) · [Mac comparison](windows/console/mechanics-comparison.txt)

An initial attempt stopped when the Windows lock screen held the foreground. The user unlocked the console before the release run above. An independent run of the checks player also passed while the console was locked. [Initial console diagnostic](windows/locked-console/desktop.txt) · [Independent player outcome](windows/independent-checks/outcome.txt)
