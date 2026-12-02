# Installed macOS release qualification

The installed universal player passed all five Normal starts. The playthrough completed all six campaign episodes, won both Coastal Watch defense branches, recovered from both defeat conditions, and reopened the three campaign endings after continued play.

## Installation and controls

Release `9ce65ff1d59a473ab0df1ba65c588160` ran on macOS 27.2 (26B118), arm64, using the Apple M5 Ultra Metal renderer. The installed app, player guide, credits and runtime notice matched all 161 qualified members. Strict signature verification passed. The installed artifact digest was `9f137cddc0dff57c6fd57ab6c7a6fcb394ffa7cc4256097dc819a3c02a2bed4a`. [Installed hashes](macos/installed-inventory.json) · [Host](macos/host.json)

The release ran from a fresh installation with an independent save profile for each story. The Seatbelt profile denied access to owner media, project sources, build directories and Unity caches. macOS captured the game window and delivered normal mouse clicks to its title, construction, inspection, ledger and quit controls. Each Continue opened a newly launched release process. Separate branches started from byte-identical copies of saves earned in the release. [Sandbox profile](macos/installed-player.sb) · [Checkpoint observations](macos/native-observations.jsonl)

## Tutorial and towns

| Start | Observations from the installed release |
| --- | --- |
| Tutorial | The marked plot reported **Needs road access**. One road tile connected it. The [mid-lesson save](macos/tutorial-mid.json) contained 1 incoming household and 0 residents. After Continue the cart unloaded, the food vendor opened, and its peddler delivered wheat to the occupied home. Restart restored step 1, 0 residents and 8 wheat. [Disconnected plot](macos/tutorial-disconnected.png) · [Occupied and supplied home](macos/tutorial-fed-house.png) · [Completed lesson](macos/tutorial-complete.png) |
| Kallipolis | The fountain had 2 of 2 workers and road access. The player extended the quay road to (34, 25) and added common housing at (34, 23). The new home contained 8 residents at save and 10 after continuing. [Fountain](macos/kallipolis-staffed.png) · [Added home](macos/kallipolis-new-home.png) · [Reopened home](macos/kallipolis-reopened-home.png) · [Town save](macos/kallipolis-grown.json) |
| Open play | The vacant inlet supported first homes at (35, 30) and (32, 19). The local fishery and granary supplied their residents. In July 1195 BC, the city held 24 residents and 4 fish. After relaunch the city continued through November 1195 BC with 38 residents and 16 fish, without a lesson, episode or scripted ending. [Unsettled waterfront](macos/open-waterfront.png) · [First neighborhood](macos/open-first-home.png) · [Reopened granary](macos/open-reopened-granary.png) · [Continued city](macos/open-play-continued.json) |

## The Broken Route

The player opened Alashiya, sold olive oil and bought bronze before the shortage. The second bronze cost 112 drachmas. The route closed in March 1198 BC with 3,791 drachmas, 0 bronze and 2 armor. The market remained closed after Continue and the staffed armory reported it was waiting for bronze. Kythera supplied replacement bronze. The city delivered four armor and retained 16 food at victory. A later wheat sale left 15 food, while the reopened ending still showed four armor and 16 food. [Shortage prices](macos/broken-shortage.png) · [Closure save](macos/broken-closure.json) · [Reopened armory](macos/broken-dry-armory.png) · [Victory](macos/broken-victory.png) · [Sealed ending](macos/broken-reopened-ending.png)

In a separate branch the player sold wheat before dispatching the armor. A second dispatch was refused. The save credited 4 armor, held 2 food and kept the episode open. [Below the reserve](macos/broken-below-goal.png) · [Repeated shipment](macos/broken-repeat-refused.png) · [Branch save](macos/broken-repeat-refused.json)

## The Coastal Watch

The four founding homes grew from 36 to 40 residents. A food vendor served locally landed fish and the open Methone route supplied wheat for 34 drachmas. After Methone withdrew wheat, the player built homes beside the street. At the [common bargain checkpoint](macos/coastal-bargain.json), 108 people were housed, all 20 displaced residents had settled, and 23 food remained. [Opening objectives](macos/coastal-opening.png) · [Choice of provisions](macos/coastal-bargain.png)

| Bargain | Commitment and defense | Recovery, ending and continued play |
| --- | --- | --- |
| Paid Arcadian relief | The player saved with 19 food after committing, reopened the warning, mustered the levy and rallied at the harbor. Another save reopened the active attack with 176 enemy health and one relief company. Methone suspended sea orders during combat. [Wartime trade](macos/coastal-sent-suspension.png) · [Active raid](macos/coastal-sent-raid.json) | After the raid the town was tested at 49 residents and 0 food. Rebuilt homes and fishing restored 70 housed residents and 5 food at victory. Fleece trade resumed. The ending survived a further save and relaunch. [Recovery goals](macos/coastal-sent-shortfall.png) · [Victory](macos/coastal-sent-ending.png) · [Reopened ending](macos/coastal-sent-reopened.png) |
| Kept food for local defense | The player saved with 23 food after committing, reopened the warning, mustered the levy and rallied at the harbor. Another save reopened the active attack with 176 enemy health and no relief companies. Methone suspended sea orders during combat. [Wartime trade](macos/coastal-kept-suspension.png) · [Active raid](macos/coastal-kept-raid.json) | After the raid the town was tested at 40 residents and 0 food. Rebuilt homes and fishing restored 64 housed residents and 9 food at victory. Fleece trade resumed. The ending survived a further save and relaunch. [Recovery goals](macos/coastal-kept-shortfall.png) · [Victory](macos/coastal-kept-ending.png) · [Reopened ending](macos/coastal-kept-reopened.png) |

The **sack** branch stood the mustered companies down at the palace. The landing snapshot still showed 1120 defending health and 176 attacking health. The Sea Peoples sacked the harbor while the levy survived. **Restart The Coastal Watch** restored the first episode. [Landing with surviving defenders](macos/coastal-sack-live.png) · [Sacked harbor](macos/coastal-sacked-defeat.png) · [Restarted campaign](macos/coastal-sacked-recovery.json)

The **last-company loss** branch cleared all but one occupied home before mustering. Its single defending company entered the field with 80 health. The defeat panel reported that the last company fell with the raiders still holding the field. **Return to saved city** restored the earlier playable defense. [Last-company defeat](macos/coastal-defenders-lost-defeat.png) · [Recovered save](macos/coastal-defenders-lost-recovery.json)

## Presentation and timing

The installed release exercised build and inspection cues and the **Mute** and **Unmute** controls. The terrain, new waterfronts, buildings, letters and character appearances were visible in the release captures above. The companion checks player `c714f455a6e8489ea2676747acbb432d` verified cue selection, resources, character motions, placement and picking. The review covers all five title choices, the town, objectives and ledger at 1280 × 720, 1600 × 960, 1920 × 1080 and 2560 × 1440. [Muted](macos/settings-muted.png) · [Sound enabled](macos/settings-sound-on.png) · [Sixteen reviewed views](views/visual-review.md)

At a fixed game speed, the companion player measured 24 requested, 23.84 fps, 0.12500 months per wall second over 10.026s and 60 requested, 59.89 fps, 0.12500 months per wall second over 10.001s. [Native player report](reports/self-test.json)

## Installed display review

The corrected harbor name fit inside the town plate at the default window and all three supported presets. The final **OR** remained visible. Native text recognition read **PYLIAN HARBOR** in each installed screenshot. Each row captures one layout from the release, including the macOS title bar. [Default-size town plate](macos/pylian-harbor-name.png)

| Game area | Town plate | Title | Town | Objectives | Ledger |
| --- | --- | --- | --- | --- | --- |
| 1280 × 720 | PYLIAN HARBOR | [Title](macos/1280x720-title.png) | [Town](macos/1280x720-town.png) | [Objectives](macos/1280x720-objectives.png) | [Ledger](macos/1280x720-ledger.png) |
| 1600 × 960 | PYLIAN HARBOR | [Title](macos/1600x960-title.png) | [Town](macos/1600x960-town.png) | [Objectives](macos/1600x960-objectives.png) | [Ledger](macos/1600x960-ledger.png) |
| 1920 × 1080 | PYLIAN HARBOR | [Title](macos/1920x1080-title.png) | [Town](macos/1920x1080-town.png) | [Objectives](macos/1920x1080-objectives.png) | [Ledger](macos/1920x1080-ledger.png) |
| 2560 × 1440 | PYLIAN HARBOR | [Title](macos/2560x1440-title.png) | [Town](macos/2560x1440-town.png) | [Objectives](macos/2560x1440-objectives.png) | [Ledger](macos/2560x1440-ledger.png) |

While the harbor was still fighting, locally landed fish increased from 45 to 51 loads with paid relief and from 45 to 51 loads with local defense. Both trade panels showed the sea route suspended. [Timestamped save observations](macos/native-observations.jsonl)

The 26 installed player logs each recorded an orderly input-system shutdown. Metal reported the requested render surface for every display review. [Release launch records](macos/release-launch-review.json)
