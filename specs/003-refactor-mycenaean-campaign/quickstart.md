# Validate Five Cups at Tiryns

Run this guide on a candidate that implements the feature. The commands below use the repository root on the Mac unless indicated. Keep results from the same candidate together. The [player contract](contracts/player.md) defines the episode outcomes and the [saved-run contract](contracts/saved-run.md) defines what a relaunch must restore.

## 1. Build and run the standalone checks

Use Unity 6000.6.10f1 with macOS support, the Mac toolchain, Python 3 and tracked project content. For release qualification use a clean checkout with an empty Unity Library and build output. Install Windows Build Support (Mono) for the Windows packaging step.

```sh
make doctor
make content-review
make validate REPORT=app/Logs/five-cups/mac/self-test.json
lipo -archs "app/Release/Aegean Cities.app/Contents/MacOS/Aegean Cities"
```

Expect the release launch to succeed, both arm64 and x86_64 to be present, and the separate verification player to produce the opening screenshot in `app/shots/now.png`. The fresh JSON must include passing named steps for the new story and a `measurements` array that matches the build inventory, sheet hash, targets, units and difficulty. Preserve the report, screenshots and inventories. To repeat the player tests on an existing candidate run `make test REPORT=app/Logs/five-cups/mac/self-test.json`.

Register the episode, branch, loss/retry and relaunch checks below in `PlayerChecks.Test`. Require them in the report comparator. Use normal placement, dispatch and trading actions to reach outcomes. Include independent observations such as preparation time in city steps, meals received by named households and loads received at the oven. Retain housing, workforce, production, trade, hazards and defense coverage on all five difficulties. Replace the retired Broken Route bronze-price sample with a measured, independently priced transaction available in the new content.

Start the release in a fresh profile for a manual trial. Keep the printed directory to reopen the same slot. Create a separate profile for each participant. To fork a checkpoint for a paired test, quit the player, copy its profile into two fresh directories and launch each copy separately with the same executable.

```sh
campaign_profile=$(mktemp -d)
echo "$campaign_profile"
"app/Release/Aegean Cities.app/Contents/MacOS/Aegean Cities" --city-profile "$campaign_profile"
```

## 2. Enter and play the six maps

On the first integrated build and again on the final candidate, start from a fresh profile. Verify the production catalogue resolves all six episode openings, including the locked episodes and both finale variants, in the registered founding check. From the title follow New Game → Campaigns → civilization, verify exactly one public Mycenaean entry, inspect the reasons on both locked previews and choose The King's Measure on Normal. Verify the two old adventures no longer appear as independent starts. Browse again from the active city, cancel replacement, and return to the same city. Exercise the direct Tutorial, Kallipolis and Open play entries in their own profiles.

| Episode | Action and expected observation |
| --- | --- |
| Five Cups | Start fresh on Normal. Check the five occupied huts and build a granary anywhere along the village road. Grow wheat, staff a food vendor at the agora and provide water from a fountain. Check that the third shack unlocks sheep before the first payment. Send available stock to the gate and check what remains for the agora. Let the agora receive mutton, then grow three hovels. Add one house and check that bronze stays locked. Add a second, serve the new homes and wait for 125 residents. Check that the foundry, storehouse and workshop open. Follow the main road to the Lion Gate. The great hall should be visible beyond the court, and the carts should stop at the arch. Grow 20 wheat, raise 4 mutton for the palace and work local bronze into 5 cups. Check the treasury at each completed delivery. Deliver four cups, check the table and send the fifth. Record time from briefing to toast and any point where the next action was unclear. Target 10–15 minutes for a first-time player. |
| The Empty Berth | Locate the citadel, customs road, quay and outer beach. Send one cargo, see the other left behind, and follow the chosen departure to its named receiver. During a surge, show both the closed quay and a working headland haul. |
| Two Sails | Observe the inherited cargo's actual use before the alarm. Distinguish Doro's crew and cove from the hostile sail and landing. Compare beacon-ready warning time with local repair. Deliver food early and verify it stays in cove stock until a landed crew receives its ration. Land and feed all crews early and verify play continues until the tide. Hold with a late crew, see the raiders withdraw at the tide, then land and feed that crew. In a separate trial land every crew at an empty cove and hold through the tide. Observe the waiting crews, landed/fed counts and open objective. Deliver one full ration, save and reopen, then deliver the balance. Check one debit and receipt per crew and one closing scene on the final meal. Lose the watch before the tide with all crews safe and retry with the same cargo. |
| The Last Cart | Identify the closing steps, yard, narrow turn and inland road. Dispatch one group to staging, order the other while it travels and redirect the staged group to safety. Select and dispatch one loaded cart. Observe it using the turn and the other load left in the yard. Vary the first group. Let the fire reach the yard too soon once and confirm the explained loss and retry. A successful escape also loses the palace. |
| The Lion Road | Locate the den, spring, ridge and eastern camp. Complete both the flock lure and the staffed ridge/water-stop response in separate trials. Observe the price of each response and every group's route, the cart and the next meal arriving at camp. |
| A Place at the Table | Find the old rock and customs road and inspect the empty gate stores. Deliver along the inherited approach to occupied houses below the walls. Place streets, homes, stores and ovens, watch both groups settle, and see food delivered during high water. Sow the next crop and get flour to the communal oven before winter ends. Read both household credits at the feast. |

For each map capture the ordinary-scale view and demonstrate one route, placement or staffing change that changes a measured delivery, arrival, delay or supply. In one timed episode open its historical note, read it, close it and compare remaining city time. At the ending reopen all six notes. Confirm the Egyptian Year Eight comparison, the unknown cause at Pylos and the excavation find behind the final five cups.

## 3. Exercise choices, inheritance and difficulty

**Four full Normal runs (SC-002 and SC-003).** Use the following sweep to cover both cargo axes and both relief routes. In each run verify the named coast recipient, the cart's actual use at Tiryns and two corresponding household credits. Continue through all six episodes in order.

| Relief cargo | Departure | Last cart | Expected inherited advantages |
| --- | --- | --- | --- |
| Grain | Sheltered quay | Seed jars | Coastal food reserve, quay ramp, immediate sowing |
| Grain | Outer beach | Millstones | Coastal food reserve, headland track, immediate milling |
| Bronze tools | Outer beach | Seed jars | Repaired beacon, headland track, immediate sowing |
| Bronze tools | Sheltered quay | Millstones | Repaired beacon, quay ramp, immediate milling |

- In episode six observe delivery on each inherited approach across the runs. Exactly one earlier route feature is usable in each version. Fork one Normal finale opening with identical inheritance, funds, stores and occupied houses. Finish once near the fields using a household-side store stocked before high water, and once on higher ground with a staffed longer route. In each case record both groups housed and their meals through winter, the sown plot and the flour delivery. Check the source of winter grain and the trade or milling work required by the chosen cart.
- On Very Easy, Easy, Hard and Impossible, as well as Normal, complete the entire sequence at the originally selected difficulty. Record preparation time and a viable player response before each critical cutoff. The first campaign introduces distribution and trade, the second overlaps provisioning and defense with evacuation, and the third combines movement and winter supply.
- For SC-004 complete four vow trials, honoring and breaking each god's promise, and four beast trials, taking both routes for each creature. Record the warning, cost, affected map area, result, agreed remedy where applicable and eventual episode completion. Include an accepted Hera vow broken on the **first dispatch** before reserving the five household shares, and a sold first oil jar followed by a replacement offering. A broken vow's remedy must leave the recorded feast outcome intact.
- At the Pylos alarm, test honored, declined and broken feast outcomes. Honor gives lamps before any order. From each of the latter two openings send the shrine keepers first and observe early light. Fork the same openings and send the millers first to observe scouting. Confirm either order remains winnable.

## 4. Interrupt play and retry (SC-006)

For each row use Save and quit, start a separate process, then Load Saved Game from the title. Compare the actual city, calendar and fractional time, objective progress, difficulty, commitments, receipts, route conditions and next action against an uninterrupted copy. Require five passing cases out of five.

| Save point | Comparison after relaunch |
| --- | --- |
| During the first wheat delivery and after its payment | Resume each snapshot in a fresh player process. The loaded cart arrives once, the palace pays once, and the five reserved household shares retain their status. |
| Active warning in Two Sails | Same landing, civilian boats, preparations and time until tide. Advance through a warning coincident with a shipment and confirm the same event order and one arrival. |
| After the relief cargo and route are committed | Same hold, actual departure and unchosen load. Reach the receiver once and confirm one resulting reserve or beacon repair. |
| After dispatching the last cart at Pylos | Same cargo and destination, group positions, staging and lane state, current bottleneck and time left. Complete the rescue and check one inherited load. |
| Between campaigns at the result screen | Reopen the result before Continue, then found the one eligible successor with the expected local city and inheritance. Reopen again to confirm the reward remains single. |
| After the final feast | Same occupied lower town, credits for both cargoes, six completed episodes, readable ending and historical notes. |

In additional trials reopen during a broken vow, a beast response and high water. Retry a failed Pylos evacuation after spending resources and dispatching a group. Expect the opening clock, groups, resources, feast vow and inherited coastal shipment, with a fresh choice for the last cart. Test unreadable primary/valid backup and interrupted or repeated transition writes using disposable profiles. The previous usable city or committed result must be available.

For the competing Continue trial use one shared disposable profile. Start two verification players and wait for both to load the same between-campaign result. In A, Continue and save an identifiable change to the new city. Record the primary and backup contents. In B, press Continue and verify the newer-save message and load offer. Compare both files byte-for-byte, then reopen in a fresh process. Expect the successor city, A’s change and one inherited cargo benefit. Record this trial separately from the five SC-006 relaunches.

## 5. Observe first-time players and review presentation

Use five first-time players on Normal. Give each a fresh profile and withhold route hints for the recognition questions. Record each person's elapsed time, answer and result separately.

| Criterion | Passing evidence |
| --- | --- |
| SC-001 | At least four of five start within two minutes of opening New Game and identify Mycenae, 1200 BCE and the people waiting for the meal. |
| SC-003 | At least four of five recognize Tiryns from the earlier visit and identify the new delivery destination. Keep ordinary-scale screenshots from both visits alongside their responses. |
| SC-005 | At least four of five finishers on the same difficulty rank III above II above I and name an added responsibility at each step. At least four of five also explain a choice's effect on a named person and distinguish a historical event from an invention. |

Check campaign previews, notes, map picking, dispatch, building placement and inspection at the existing view sizes from 1280×720 to 2560×1440 and available fullscreen mode. Compare landmark silhouettes, beast ranges and divine signs with adjacent city assets at normal zoom. Require `TestSimulationRateAcrossRenderTargets` on the same warning checkpoint at the same game speed, with distinct observed render rates at the 24/60 fps targets and city-time rates within 2%. Keep human observations alongside the automated report.

## 6. Qualify the Windows package

Run `make build-windows` on the Mac. Keep the matching receipts under `app/Logs/standalone/packages/`. Extract `app/Release/Aegean-Cities-Windows-x64.zip` and `app/Build/Aegean-Cities-Windows-x64-checks.zip` into separate fresh Windows directories. From the release, open the Mycenaean sequence, save an identifiable city change and reopen it after relaunch. Use PowerShell in the extracted checks directory to run the verification player.

```powershell
$p = Start-Process ".\Aegean Cities.exe" -ArgumentList '--self-test self-test.json -logFile self-test.log' -Wait -PassThru
$p.ExitCode
```

Expect exit code 0. Copy the fresh JSON to `app/Logs/five-cups/windows/self-test.json` on the Mac checkout that produced the package and compare it against that build's targets.

```sh
make mechanics REPORT=app/Logs/five-cups/windows/self-test.json
```

Confirm the Mac and Windows release and checks artifacts each reconcile against their own receipt. Review the updated packaged guide, original maps, notes and artwork against their provenance records. Retain the Windows install result separately from the generic Mac checks.
