# Installed Mac milestone playthrough

The Broken Route passed all three episodes on Normal in the installed universal Mac release. The victory ledger recorded four armor delivered and 31 food retained. After another sale, a full quit and Continue, live stock was 30 food and the ledger still showed 31.

## Installation

Release build `75f05e54afaf4730b25b86d28c277495` ran on the Apple M5 Ultra under Darwin 27.2.0. The app, guide, credits and Unity runtime notice were copied to an empty directory beside a fresh standalone save profile. All 161 installed members matched the T027 inventory and strict code-signature verification passed. The package digest was `b940ba768f4990ab1a4ecb00e052acd5174520897b05496ef1bccbbc3876df6a`. [Installed member hashes](macos/installed-inventory.json)

The host also serves as the private-edition development machine. The installed player ran in a separate macOS sandbox with reads of the owner's media, checkout, quarantine, Unity editor and cache, source snapshots and qualifying build directory denied. Network access was denied. The test used macOS window capture and native mouse events to operate the release UI, with separate process launches for each Continue. [Sandbox profile](macos/installed-player.sb) · [First launch](macos/installed.log) · [Closure relaunch](macos/resumed.log) · [Victory relaunch](macos/continued.log)

## Ordinary controls and observed state

| Action | Installed release result |
| --- | --- |
| Start The Broken Route from the title and found the city on Normal. | Asine opened with 78 residents, 16 food and 3,900 drachmas. The first briefing showed the Alashiya objectives. [Title](macos/title-1600.png) · [Objectives](macos/objectives-1600.png) |
| Open Alashiya, sell one olive oil and buy one bronze. Continue the adventure, buy an additional bronze at the shortage price and return to town. | Orders settled at 51 drachmas for the oil, 76 for the first bronze and 112 for the second. The local armory produced two armor. [Opening orders](macos/initial-orders.png) · [Shortage order](macos/shortage-order.png) · [Town](macos/town-1600.png) |
| Advance to the third episode, save at route closure, quit and choose Continue in a new process. | The March 1198 BC save identified Broken Route and Argolid revision 1. The city held 3,791 drachmas, 10 wheat, 8 olives, 7 oil, zero bronze and 2 armor. Alashiya remained closed and Kythera unopened. Inspection showed 3 of 3 workers at the connected armory and the message “Waiting for bronze on this road network.” [Closure save](macos/closure.json) · [Reopened routes](macos/resumed-trade.png) · [Armory inspection](macos/stalled-armory.png) |
| Open Kythera, buy four bronze, sell surplus wheat, run the city and dispatch four local armor. | Bronze cost 98 per load. Kythera offered 57 for oil and 22 for wheat. The harvest restored the food reserve. Victory in July 1198 BC recorded 4 armor, 31 food and 105 residents. [Kythera offers](macos/kythera-low-reserve.png) · [Victory](macos/victory.png) |
| Continue governing, sell another wheat, save and quit. Relaunch, Continue and reopen the ending. | The city had 3,684 drachmas, 30 food and 2 unshipped armor. The ledger showed the original delivered quantity and reserve. [City ledger](macos/ledger-1600.png) · [Continued save](macos/victory-continued.json) · [Reopened ending](macos/reopened-ending.png) |

## Shipment while short of food

A separate profile started from a byte-for-byte copy of the March closure save. Through the trade panel, the player opened Kythera, bought two more bronze and let the armory work. After selling eight wheat, the June town held two food. Dispatch credited four local armor. A second click reported “The harbor already received its armor.” The ledger still showed 4/4 armor and 2/4 food, with completion unavailable. [First dispatch](macos/dispatch-under-goal.png) · [Second attempt](macos/dispatch-repeat.png)

The player extended the founding road to (50, 23) for four drachmas, cancelled the road tool and inspected the new tile. Its sheet showed connected road access. Placement and inspection triggered the build and ambient cues. The player also used Mute and Unmute in Settings. [Road inspection](macos/road-inspection.png)

The next harvest lifted the reserve. The player completed this branch with four armor recorded and 32 food, saved and quit. All four release processes exited with status 0. [Branch ending](macos/dispatch-branch-win.png) · [Branch save](macos/dispatch-branch.json)

## Presentation and timing

The fresh verification player from the same package set, `c076daf9f37741d8aedb52e61528dbf0`, verified the 15 configured audio variants and 162 character motions. The native review covers the town, title, objectives and ledger at 1280×720, 1600×960, 1920×1080 and 2560×1440. The accompanying player report exercises picking at each size. At fixed simulation speed, 24 and 60 requested fps yielded 23.78 and 59.70 observed fps. Both ten-second samples advanced 0.12500 city months per wall-clock second. [Sixteen reviewed views](views/visual-review.md) · [Native player report](reports/self-test.json)
