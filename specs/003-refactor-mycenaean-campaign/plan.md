# Implementation plan for Five Cups at Tiryns

**Git branch** `campaign_refactor` · **Spec Kit feature** `003-refactor-mycenaean-campaign` · **Date** 2026-12-04 · [Feature specification](spec.md)

## Summary

A player chooses the Mycenaeans, builds the farms and workshops for a five-household feast at Mycenae, and follows the people who supplied the palace through three campaigns to a winter below the walls of Tiryns. Build six authored episode openings in the existing Unity scene. Each opens its own city. One saved run carries the two cargo decisions, the relief ship's departure route, Hera's feast vow and the outcomes the player has earned.

Make routes and recipients part of the simulation. The first wheat cart settles Hera’s promise when it leaves. A family counts as safe when it reaches the inland road. Flour counts toward the winter objective when a carrier brings it to the communal oven. The same state drives the map, objectives, save file and final credits.

## Technical context

| Area | Choice |
| --- | --- |
| Runtime and build | Unity 6000.6.10f1, C#, built-in IMGUI and JsonUtility, existing Aegean scene and Mono standalone build. Keep Python 3 for package and mechanics checks. Use Blender for new editable 3D artwork. |
| Platforms | Universal macOS player and Windows x64 Mono. Run generic qualification on the Mac and native Windows package checks on Windows. |
| Content and storage | Project-authored JSON and Unity resources, revisioned terrain/layout references, original models with their metadata. One local JSON slot with backup and a current-build campaign schema. Each successful write records a fresh revision token. Compare the expected revision with the current valid save under the slot lock before replacement. |
| Simulation and performance | Existing 30 fixed movement steps per city second and eight city seconds per month at full speed. Schedule warnings and receipts on this clock. Invalidate path caches on actual topology changes. Keep the measured city-time rate within the existing 2% tolerance across distinct achieved render rates. |
| Scope | One playable campaign civilization, three campaigns, six episode maps, two vows, two beasts, four cargo pairings, two departure routes and five existing difficulty settings. Tutorial, Kallipolis and Open play keep their independent entry points. Offline play and notes. |
| Verification | Standalone checks via `PlayerChecks.Test`, same-build process relaunches, comparison of fresh measurements with the mechanics sheet, package content review, ordinary-scale map captures and five first-time player observations. [Validation guide](quickstart.md) |

## Constitution check

| Principle | Before research | After design |
| --- | --- | --- |
| I. Independently authored balance | Pass. Use project-owned trade, food, movement and difficulty rules. | Pass. Author quantities, staffing costs, travel times and warning intervals with units by difficulty. Record targets in `app/mechanics.json` and pacing intent in `app/MECHANICS.md`. Observe actual delivery, warning and survival in the player. |
| II. Provenance | Pass. Research informs original campaign writing and visual design. | Pass. Map notes to the historical sources, document uses in `app/CREDITS.md` and update hashes, Unity GUIDs and dependencies in `app/content-manifest.json`. Reconcile Mac and Windows packages against their own receipts. |
| III. Graphics and simulation time | Pass. Reuse the city renderer, input and fixed simulation loop. | Pass. Compare original landmarks, divine signs and beasts beside the existing house, Trading Post, Naval Wharf and Watchpost at play scale. Exercise picking, placement and inspection at supported sizes and check city time across frame rates. |
| IV. Saved-city continuity | Pass. The feature is pre-GA and uses current-build saves. | Pass. Validate the active map, inherited decisions and in-flight work before installation. Use the protected single slot, immutable retry inputs, durable results, and five independent relaunch cases. Also exercise a stale Continue from a second process after the first has saved a change in the successor city. |
| V. Standalone verification | Pass. Use `CraftBuild.Build` and the separate verification player. | Pass. Update obsolete start/check identities together, verify release startup and capture the checks build. Require a fresh passing self-test with runtime measurements and compare them against the same build's inventory. |

Both reviews pass for the proposed design. Build, balance and player acceptance evidence is collected during implementation. The design requires no constitution exception.

## Project structure

| Location from repository root | Responsibility |
| --- | --- |
| `app/Assets/Resources/` | Public entries in `Starts.json`, sequence and text in `Campaigns/Mycenaean.json`, terrain in `Landscapes/`, and named places, settlements and routes in `Layouts/`. Preserve Tutorial's shared Argolid landscape. |
| `app/Assets/Scripts/CampaignCatalogue.cs`, `CityData.cs`, `CityCampaign.cs` | Validate and resolve episode content, save records, progression, transfers between towns, retry and ending. |
| `app/Assets/Scripts/CitySimulation.cs`, `CityStorage.cs`, `CityHouseholds.cs`, `HouseholdRoads.cs`, `CityWorkforce.cs`, `CityCompanies.cs`, `CityFaith.cs` | Extend the owning simulation partials and route logic for jobs, local deliveries, flood/fire closures, coastal defense and vows. |
| `app/Assets/Scripts/AegeanGame.cs`, `PlayerMenu.cs`, `CityInterface.cs`, `AdventureInterface.cs`, `CityView.cs`, `CityMesh.cs` | Title backdrop, navigation, protected save/load, dispatch controls, objective and history panels, playable map presentation. |
| `app/Art/`, `app/Assets/Resources/`, `app/Assets/Editor/` | Editable art, runtime assets and existing import/build pipeline. Keep Unity resources and their `.meta` files together. |
| `app/Assets/BuildChecks/`, `app/Tools/check_mechanics.py`, `app/Tools/check_content.py`, `Makefile` | Standalone player checks and required report steps, source and package checks, prerequisite inventory. Update the player guide in `app/README.md` with the new public path. |

Use the existing Unity project and partial-class ownership. The planning outputs are [research](research.md), [data model](data-model.md), [player and episode contract](contracts/player.md), [save and progression contract](contracts/saved-run.md) and [quickstart](quickstart.md).

## Phase 0 findings

The current catalogue binds an adventure to its opening map. The existing city save can already preserve a household cart in transit, and site storage can report a real withdrawal. Those are the starting points for episode-specific cities and named deliveries. The release checks also depend on retired IDs outside the campaign code. The research records the affected consumers, alternatives and historical evidence. [Research](research.md)

## Phase 1 design and delivery order

During foundation, author the terrain and layouts, implement the new catalogue records and validators, and exercise founding, save/restore and delivery with a verification fixture. Verify the existing title still launches.

1. **Play Five Cups through the public entry.** Found the five households with a short road and enough funds to supply three huts. Build the granary, wheat farms, agora and fountain. Grow three shacks for sheep, then three hovels and 125 residents for the foundry, bronze storehouse and cup workshop. Two added homes must receive real arrivals. Align the main street, the palace arch and the great hall across the courtyard. Exercise court receipts, payments, the optional harvest vow, and save/resume up to the toast. Covers FR-001–004, FR-006 and FR-010.
2. **Carry the first choice across the sea.** Build the Tiryns landmarks and both departures, Poseidon's warning and recoverable closure, then the first cross-town transaction. Supply or repair the coast from the inherited cargo. Give civilian boats, the landing and the watch separate state. Track each crew’s landing and meal separately. Keep early deliveries in cove stock and issue one full difficulty-sized ration to each landed crew. Test victory after the watch holds through the tide and all crews have landed and eaten, including when the last meal arrives after the tide. Covers FR-003–008 and FR-010.
3. **Evacuate Pylos and cross the pass.** Reuse the dispatch path for two waiting groups and the last cart. Add staging, the single-cart turn, fire deadline, lamp or scout access and retry. Carry the selected load through the spring route or the staffed ridge to the eastern camp. Covers FR-003–007 and FR-010.
4. **Settle lower Tiryns and finish the account.** Reuse the harbor's fixed landmarks, apply one inherited road feature and start occupied homes on an expandable map. Exercise real street, housing, food store and oven placement in both districts. Connect arrivals, sowing, local milling and flour deliveries to the winter checks. Commit the ending with both credited households. Covers FR-003–005, FR-010 and FR-011.
5. **Review content and qualify the sequence.** Write and review each historical note with its episode, expose it in the paused history panel, and include the final Year Eight comparison. Review art at ordinary zoom. Replace the old independent-adventure requirements in the current build, player guide, manifest, checks and measurement comparator. Exercise all difficulties, four Normal inheritances, both winter layouts, interruptions, notes and first-time player thresholds. Covers FR-001–011 and SC-001–006.

Balance work starts with the paced response each difficulty must permit. Measure the shortest feasible route, staffing and action time using ordinary player inputs, set the warning window with response time to spare, then lock the independent targets and rerun. No timer runs out on the opening feast. The source of added pressure in Campaign II is shared labor plus evacuation deadlines. In Campaign III it is moving the groups and their supplies together, then maintaining winter deliveries while a route closes.

The contracts give the observable rules and valid state transitions. The validation guide identifies which claims require human observation. Task generation follows this design phase.
