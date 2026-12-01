# Validate the Mycenaean adventures

Run this guide on the current Mac after implementation. Record the build revision, difficulty, test results and screenshots together. Use a disposable macOS user account or a backed-up save directory for manual tests that replace saves. The verification player's self-test already uses a temporary save directory.

## Build and run

From the repository root, enter `app/`. Use Unity 6000.6.10f1 with macOS build support. If imported resources are missing, run the local importer first with CMake, Python 3 and the owner's original media folder containing `data1.cab`. Keep the imported assets and both app bundles private.

```sh
cd app
# On a fresh checkout, substitute your installation-media folder.
# Tools/import_disc.sh "/path/to/Zeus"
UNITY="/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/MacOS/Unity"
"$UNITY" -batchmode -quit -projectPath . -executeMethod CraftBuild.Build
```

After the build exits successfully, run both commands from that same `app/` directory. Stop if the player exits with status 1 and inspect the failing step in the fresh report.

```sh
"Build/Game.app/Contents/MacOS/Aegean Cities" --self-test "$PWD/Logs/self-test.json"
python3 Tools/check_mechanics.py Logs/self-test.json
```

Expect a successful release launch check, a fresh `shots/now.png`, all player self-test steps passing, and a mechanics comparison reporting matching runtime measurements. Check the new campaign steps are present. Use `Logs/release-launch.log` and `Logs/player-capture.log` for launch and capture diagnostics. The build screenshot covers startup. Also capture the founding preview, a route transition, and the labeled companies and target at normal play scale during the campaign runs.

```sh
open "Release/Aegean Cities.app"
```

## 1. Founding and common controls · SC-001, SC-005

Give a player familiar with the Greek game a fresh title screen and the name of one new adventure. Time from showing the title until its first briefing. Repeat for the other adventure. Expect each start within two minutes. Without coaching, have the player connect a new home to a road, inspect a delivery and locate their episode goals. Compare the settlement, palace order and ledger names with the selected adventure.

From an active Greek city, save, open **Menu → Found a city**, preview both civilizations, begin replacement and cancel. Check the city, camera and disk save. Confirm a new adventure and use Load before saving. Expect the saved Greek city to return.

## 2. The Broken Route on Normal · SC-002, SC-003

1. In *The Last Cargo*, inspect the first bronze quote, open Alashiya, sell oil and buy bronze. Check each one-load change against the displayed price, treasury and actual storage. Follow a real delivery to its receiving shelf.
2. In *Fewer Sails*, compare the new quote at the same difficulty. Buy one bronze, staff and supply the armory, and watch a new armor load enter storage. Across the episode boundary, verify old metal remains available and previously made armor does not satisfy this episode's production goal.
3. Enter *An Empty Berth* with stockpiled bronze. Save and Continue. Check that Alashiya has closed, Kythera is named and unopened, and existing bronze does not count as a Kytheran delivery. Confirm Kythera has no expedition action and that a bronze order leaves stock, funds and delivery credit intact while the route is unopened. Exhaust reachable bronze, inspect the stalled workshop, open Kythera and buy bronze there. Verify the shop resumes. Try selling both oil and surplus wheat through that route.
4. With fewer than four armor, attempt dispatch and inspect the unchanged shelves and goal. Dispatch four with fewer than four food in town. Check that repeating the action spends nothing and the outstanding food goal remains visible. Restore four food and complete the ending. Separately try an unaffordable buy and a refusing or disconnected store, then fix the shortfall and retry.

## 3. The Coastal Watch on Normal · SC-002, SC-003

1. In *The Harbor Stores*, house 40, staff a shoreline fishing wharf and a connected granary, and install a food vendor at the agora. Follow fish from the wharf into storage and then through the vendor. Buy coastal wheat. Check that fish in a granary alone and wheat served by the vendor each leave the fish-to-market goal open.
2. On entry to *More Mouths to Feed*, verify that the partner withdrew wheat, its other offer still works, and existing grain stays in stock until used. Start with 20 waiting and open exactly six eligible spaces. Check six housed and 14 waiting after settlement, save and reopen, then open enough space for the rest and verify normal migration can use the surplus. Check food service and total population of at least 60. The standalone resettlement check repeats the six-space case through an immediate immigration blessing and a pending blessing after reload.
3. Accumulate four food loads and save before the bargain. With the player closed, copy the disposable profile’s `city-v1.json` from `~/Library/Application Support/Coastal Workshop/Aegean Cities/`. Restore that checkpoint with the game closed before starting the second path. Read both consequences, then send food on one run and keep it on the other. Expect a debit of four or zero respectively. Record the defending companies before and after the promised arrival.
4. In the final briefing locate the harbor target and both loss conditions. Observe the three-month countdown while the reduced sea route still trades. Pause, use different render targets at fixed game speed, and reload partway through preparation. Expect the attack at the same simulation deadline. During combat check that buying and selling by sea fail, local fishing can still put fish into storage, and only the sent branch receives one inland company. The standalone raid check also exercises direct prayers and pending invader-removal blessings after reload while the Sea Peoples are on the map.
5. On both runs use the palace and company orders to repel the Sea Peoples. Confirm the surviving fleece offer resumes while wheat stays withdrawn. Restore ≥60 housed residents and ≥4 food and open the ending. Verify that the bargain, defense and recovery values match the run.
6. From disposable pre-attack saves exercise both losses separately. Leave a surviving company away from the harbor until the raiders sack it. On another attempt let the last defending company fall while raiders still stand. Check the stated cause, restart from episode one, and test returning to the last save. A temporary food or housing shortfall after a win must leave recovery playable.

## 4. Save and regression checks · SC-004, SC-005

Use Save and quit and relaunch through **Continue saved city** for the following checkpoints. Set up the isolated recovery files in the automated check's temporary directory when file damage is required.

| Checkpoint | Compare before and after reopening |
| --- | --- |
| Closure, and after a shipment | Named route states, price, treasury, shelves and receipt count. A repeated dispatch has no effect. |
| Each provisions choice, partway through the warning, and mid-raid | Choice, stock, deadline including partial month, attackers' HP and position, target integrity, company affiliations, HP and orders. Advance time and count the attack and promised arrival once. |
| After each ending | Record victory values. Continue governing, change food and a building, save and reopen. Check new city values, original ending values, final trade offers and no repeated events. |
| Authentic pre-feature Greek v1 city | Before implementing, capture a disposable save using the pre-feature player, with a known building, shelf stock, treasury, map and episode. Load into the new player, explicitly save, relaunch and compare those values. |
| Completed pre-feature Greek v1 adventure | Before changing the writer, capture a victory through the pre-feature player's episode completion and Save actions. Record its map and final title. Load the original bytes and check the ledger, explicitly save as v2, relaunch and Continue. At both reads expect the final title, **Adventure complete**, and the original stored `won == true` and `episode == episodes.Length`. |
| Damaged latest, valid predecessor of a different civilization | Load the predecessor, explicitly save again, and verify the good backup still recovers. Also exercise an unavailable civilization or adventure ID beside a valid predecessor. Expect the identifier to be reported and verify both files are unchanged. |

On the first catalogue load verify that *Zeus and Europa* has seven episodes and the Greek food tutorial has one. Start the seven named Greek adventures individually. Exercise a representative tutorial's start, advancement and return, a colony transition and return, economic/military/sandbox open play, and direct Kallipolis entry. At equal difficulty, stocks, staffing, road layout and speed, compare a road and home purchase, a delivery and a mustered company order across civilizations. Check placement, inspection and ledger controls in a small window and full-screen. Pass the usability and balance criteria on observed player actions. Fixtures for rare failure cases complement the full ordinary-play runs.

Use the [player interface contract](contracts/player-interface.md), [save contract](contracts/saved-city.md) and [data model](data-model.md) to diagnose mismatches.

## Pre-feature baseline and fixture values

On 2026-11-30, revision `b418646` built and launched a universal x86_64/arm64 release on the current Mac. The verification player captured its startup frame, passed 37 checks, and matched 1,247 runtime measurements. A temporary verification driver then used the original player at Normal difficulty to found the directly selectable Cydonia colony of *Zeus and Europa* (map 1). It built a road, five houses and a storehouse, advanced four months and obtained timber and wine from Knossos. Both records are the original Save output from a disposable slot.

| Fixture under `app/Assets/BuildChecks/Fixtures/` | Stored episode | Won | Treasury | Residents | Store at (114, 101) |
| --- | ---: | --- | ---: | ---: | --- |
| greek-v1.json | 0 | false | 4,301 | 40 | 32 timber, 32 wine |
| greek-v1-won.json | 1 | true | 4,301 | 40 | 2 timber, 2 wine |

The final title is *The Cretan Princess*. The old player set aside 30 of each good, completed the episode through the ledger action and saved the one-past-final index. Both files use campaign mode with free play and military mode off.

## Opening-trade qualification · 2026-11-30

The working tree based on `b418646` built and launched the universal macOS release. The separate verification player passed all 41 standalone checks. The mechanics comparison matched 1,247 observations against the 4,040-entry sheet. Both fixture files in the verification bundle matched the original Save bytes. The release bundle excluded the fixtures.

| Observed in the verification player | Result |
| --- | --- |
| Title and city menu | Both towns opened their own briefings. Changing the selected town cleared replacement confirmation. Cancel preserved the Greek city and camera. Founding preserved the disk save. |
| Normal opening trade through rendered buttons | Asine sold one oil to Alashiya for 145 dr and paid 110 dr for one bronze. The same city advanced to *Fewer Sails*. A separate check inspected locally pressed oil at its actual receiving shelf. |
| Failed orders | Insufficient money, unstaffed post, full or refusing shelf, and disconnected storage produced zero debit or goal credit. Restoring capacity allowed retry. |
| Legacy and recovery | Both Cydonia fixtures survived a v2 save and reopen. Missing or damaged latest recovered its predecessor. An unknown adventure beside a valid backup preserved the live city, camera and both files. A tutorial excursion restored the partial city month. |

Private evidence from this build lives in `app/Logs/self-test.json`, `app/Logs/mycenaean-mvp-build.log`, `app/Logs/release-launch.log`, `app/Logs/founding-preview.png`, `app/Logs/argolid-shortage.png` and `app/shots/now.png`. The rendered-button run used scripted pointer input in the verification player.

**Asine playtest.** The player reported connecting a house, inspecting a delivery and completing the opening trade goal in under two minutes. Asine advanced to *Fewer Sails*. The reported time covers the sequence as a whole.

**Coastal Watch playtest.** After the fish-service fix, the player reported that the adventure advanced as expected in under two minutes. This is the reported progression time. A separate stopwatch reading for the first briefing was not taken.

## Coastal fish delivery · 2026-11-30

The player reported fish accumulating in the granary. The earlier build served household food without recording which good the agora withdrew. The rebuilt macOS player records each local fish load when a staffed agora serves it to an occupied home. Inspecting the agora or that home shows the good and the source granary.

The standalone check resumed a Normal town with a local catch and imported wheat, opened the food vendor, and followed its peddler. Serving wheat left the fish goal open. Serving one fish credited one load, the credit survived Save and Load, and the city advanced to *More Mouths to Feed*. All 42 checks passed and all 1,247 mechanics measurements matched. The private report is `app/Logs/self-test.json`.

## Argolid ending on Normal · 2026-11-30

The verification player completed Asine on the working tree based on `b418646`. It paid 110 dr per bronze in *The Last Cargo* and 130 dr in *Fewer Sails*. Stored metal carried over. Fresh armor production and the higher-price receipt survived the year change. The staffed armory ran out of reachable bronze when Alashiya closed. Opening Kythera and buying one bronze for 130 dr restarted production. Kythera bought both oil and wheat. An attempted expedition left the closed route and the city intact.

The allied harbor received four armor once. After replenishing the reserve, Asine ended with 12 food. Building, trading, advancing the month and reopening the save preserved that tally. The route transition is captured in `app/Logs/argolid-replacement.png`. All 44 standalone checks passed and all 1,247 mechanics observations matched.

## Coastal defense and save qualification · 2026-11-30

The verification player ran both provision choices on Normal from the same eligible town. Actual monthly housing and food production supplied the town. A separate sanctuary check provided exactly six vacancies for the displaced wave, then verified the waiting count after demolition, capacity loss, and a saved pending blessing. During the warning, Methone still offered fleece. Once the ships landed, sea orders closed and the wharf continued to catch fish. After the repulse, fleece returned and the wheat offer stayed closed.

The local levy marched under ordinary company orders in both defenses. Sending four food brought four inland Arcadians. Keeping the provisions brought no allied company. Two failure cases used the same saved raid. A sack ended play with defenders alive elsewhere. The loss of the last engaged company also ended play while the attackers survived. Restart preserved the disk save. Returning to that save restored the battle.

Private screenshots in `app/Logs/` show `coastal-companies`, `coastal-ledger`, `coastal-placement` and `argolid-delivery`, each with `-window.png` (960 × 640) and `-fullscreen.png` (2560 × 1440) variants. The screenshots show the local levy, inland Arcadians, Sea Peoples and fixed harbor target, the raid ledger, the new roadside house and the trading post’s actual bronze receipt.

The verification suite includes the seven named Greek adventures, the original tutorials and colony handoff, the three open-play settings, and Kallipolis. Under matching city conditions, the same road and house purchases, storage transfer and company order gave the same results. The simulation was replayed at four fixed update intervals. A separate check exercised the actual 60, 120, 144 and uncapped rendering settings. It measured 58.3, 119.0, 144.0 and 1,141.4 frames per second respectively. Company movement remained between 1.48 and 1.49 tiles per city second, and pausing held the countdown and companies still.

### Final Mac player results

On 2026-11-30 the working tree based on `b418646` produced and launched the universal release in `app/Release/Aegean Cities.app` and captured `app/shots/now.png`. The companion verification player passed **56 of 56** checks. All **1,257** runtime measurements matched the 4,087-entry mechanics sheet. Removing, duplicating or changing the reported shortage price in disposable copies of the final report made the comparison fail in all three cases.

| Normal playthrough | Observed result |
| --- | --- |
| Asine | Four armor delivered and 12 food retained. |
| Pylian Harbor, send provisions | Four food sent. Thirteen local defenders and four Arcadians repelled the raid. The ending recorded 168 residents and four food. |
| Pylian Harbor, keep provisions | Zero food sent. Thirteen local defenders repelled the raid without relief. The ending recorded 188 residents and four food. |

The two coastal branches began from the same earned resettlement save. The checks used separate city copies for the six-space prayer case, the exact BC year rollover, and the last-company loss. Both defeat screens offered working restart and saved-city actions. An empty slot showed the missing-save message. Thirteen checkpoints survived actual **Save and quit → relaunch → Continue** through the rendered menus. These included eleven campaign checkpoints and both original Greek fixtures. The city retained new building and food changes after victory while its recorded ending remained stable.

The private final evidence is in `app/Logs/self-test.json`, `app/Logs/mycenaean-mvp-build.log`, the screenshots above and `app/shots/now.png`. The two opening times come from the player's reports. The later endings and recovery results come from the standalone verification player.

### Player confirmation · SC-003

At Pylian Harbor, the player explained that Methone stopped selling wheat after a poor harvest. They tried both provisions choices. Sending supplies cost four food and brought the Arcadians. Keeping the food left them with only local defenders.

The player reported that the Asine playthrough also proceeded as expected. The standalone run documented the opening bronze price of 110 drachmas, the increase to 130, the closure of Alashiya’s route, and the armory resuming production after a purchase from Kythera.
