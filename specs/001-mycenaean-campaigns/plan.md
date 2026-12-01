# Implementation plan for playable Mycenaean campaigns

**Git branch** `main` · **Spec Kit feature** `001-mycenaean-campaigns` · **Date** 2026-11-29

**Input** [Playable Mycenaean campaigns specification](spec.md)

## Summary

Ship *The Broken Route* and *The Coastal Watch* through **Found a city**. Each adventure keeps one settlement across three episodes and leaves the city playable after victory. In the Argolid, the player loses Alashiya as a bronze supplier and must keep a palace armor order moving. In Messenia, the player houses displaced families and decides whether four loads of food are worth a relief company for the coming Sea Peoples raid.

Use the existing Unity scene, city simulation and company orders. Introduce a shipped adventure catalogue, partner-specific trade offers and a small saved record for campaign progress. Capture achievements where goods, residents and companies actually change. Keep the original Greek catalogue, imported scenarios and v1 saves reachable through their existing map and mode identifiers.

## Technical context

| Area | Design |
| --- | --- |
| Language and runtime | C# with the project's Unity 6000.6.10f1 runtime. Python 3 for the existing importer, mechanics generator and comparison. |
| Platform and dependencies | Offline macOS desktop game, universal Intel/Apple silicon release. Use the existing Unity IMGUI, Resources, animation, audio, JSON serialization and screen capture modules. Keep the existing scene and build entry point. |
| Storage | Read locally imported terrain and Greek definitions plus a separately authored JSON resource. Persist additive city and campaign fields in a version 2 record at the existing save path. Read v1 and retain the previous-file rotation. |
| Verification | Build with `CraftBuild.Build`, run the separate check player's self-test, then compare its fresh measurements against the mechanics sheet. Exercise real title/menu/ledger entry, player controls and save recovery. Observe discoverability and play both campaign endings on Normal. |
| Performance and time | Retain fixed 30 Hz walker/company stepping and the eight-second city month at 100% speed. Campaign goals update at the action or month that changes them. Cache loaded definitions. Calculate remaining raid time from the saved city deadline. Compare pause, 60/120/144 and uncapped rendering at the same simulation speed. |
| Scope and constraints | Two civilizations, two new three-episode adventures, one player-controlled city at a time. Preserve seven named Greek adventures, the tutorial catalogue, colonies, open play and Kallipolis. Local importer inputs and builds containing original media stay private. |

## Constitution check

| Principle | Gate before research | Recheck after design |
| --- | --- | --- |
| I · Evidence for city mechanics | Pass. Reuse the difficulty tables, city time, recipes, housing and company ratings. Identify new campaign estimates separately. | Pass. The generator will read the new authored tuning alongside existing evidence. Record prices, reserve and population thresholds, displaced residents, raid delay, wave/relief sizes and other new numerical rules with units and source or estimated status. Explain which applications are estimates in `MECHANICS.md`. Exercise them through real runtime observations. |
| II · Private media and provenance | Pass. Use owner-imported Greek resources and local authored campaign content. | Pass. Bind the existing terrain resources by reference. Credit their use, original writing, setting sources and any new standards/models in the importer-preserved project artwork section of `CREDITS.md`. Preserve Unity asset and folder `.meta` files. |
| III · Visual style and independent time | Pass. Extend existing IMGUI panels and character presentation. Drive the warning and combat from city time. | Pass. Compare the new affiliations with the current hoplite/rabble at play scale, prefer Blender for new models, capture in-game screenshots, and test small-window/full-screen placement and inspection. Check countdown and company behavior at equivalent simulation times. |
| IV · Saved-city continuity | Pass. Retain field names and existing save location, load and previous-save behavior. | Pass. Identity is resolved before replacing the active city. Exercise active and completed pre-feature Greek saves, both bargain choices, partial countdown, combat and post-victory city changes, plus corrupt-latest and missing-content cases. |
| V · Standalone verification | Pass. Use the universal release launch check and the separate verification player. | Pass. Register new behavior checks in the existing player sequence, produce the screenshot and fresh measurements, and run both required commands. The quickstart also calls for ordinary-play and usability evidence. |

Both reviews pass at design time. Runtime and player acceptance evidence belongs to implementation. No constitutional amendment is required.

## Project structure

### Feature documentation

```text
specs/001-mycenaean-campaigns/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── contracts/
│   ├── player-interface.md
│   └── saved-city.md
└── quickstart.md
```

### Implementation locations

Paths below are relative to `app/`. Proposed new files are identified explicitly.

| Location | Responsibility |
| --- | --- |
| `Assets/Resources/Campaigns/Mycenaean.json` (new) | Authored definitions, two starter layouts, offers, text, objectives, encounter and presentation references. The existing `Maps/`, `Scenarios.json` and `CityRules.json` supply terrain and Greek source data. |
| `Assets/Scripts/CityData.cs`, `CityAdventure.cs`, new campaign partials in `Assets/Scripts/` | Serializable catalogue and save fields, Greek compatibility binding, founding, phase entry, one-time effects and goal evaluation. Preserve the Greek colony and tutorial paths in `AegeanGame.cs` and `TutorialTown.cs`. |
| `Assets/Scripts/CitySimulation.cs`, `CityStorage.cs`, `CityDiplomacy.cs`, `CityCompanies.cs` | Accepted transactions, production and vendor receipts, housing priority, provisions, scoped trade permissions and combat outcomes. Keep inventory, road, workforce and company ownership here. |
| `Assets/Scripts/CityInterface.cs`, `AdventureInterface.cs`, `PlayerMenu.cs`, `AegeanGame.cs` | Founding preview and confirmation, HUD, partner orders, goal/ending views, inspection and load errors. Use `CityCharacterView.cs` and `CityCharacters.cs` for company affiliation and delivery presentation. |
| `Assets/Resources/Characters/`, `Tools/characters/`, `CREDITS.md` | Art references, any new campaign variants and editable sources. Preserve character animation and import conventions. |
| `Tools/write_mechanics.py`, `mechanics.json`, `MECHANICS.md`, `Tools/check_mechanics.py` | Generate and compare sourced mechanics and authored estimates. Include the new required numeric observations in comparisons so missing samples fail verification. |
| `Assets/BuildChecks/`, `Assets/Editor/CraftBuild.cs` | Add campaign `Test<Behavior>` methods and invoke them from `PlayerChecks.Test`. Use the existing build, launch, capture and self-test entry points. |

## Phase 0 · Research

The [research decisions](research.md) cover terrain, campaign identity, trade attribution, stock provenance, resettlement, combat, save migration and visual references. Stockpiled bronze, calendar rollover, route changes and a fresh adventure all have explicit ownership. Remaining tuning work is measurable in the existing player.

## Phase 1 · Design and implementation sequence

1. **Founding and continuity foundation** (FR-001, FR-003, FR-008, FR-009). Capture active and completed Greek v1 saves before changing the writer. Preserve the victory writer's one-past-final episode index through migration and relaunch. Build the catalogue and version-aware reader first. Resolve Greek entries by map and mode, preserving imported episode counts and the procedural Kallipolis entry. Resolve Mycenaean entries by their stable IDs. Apply the three-episode catalogue check only to the two Mycenaean adventure IDs. Preview either new settlement without instantiating it. Construct the city only on confirmation. Check all seven Greek starts, including their existing episode or colony logic, and a tutorial excursion from a Mycenaean city and back.
2. **Two playable starting towns** (FR-002, FR-003, FR-007). Use two distinct layouts. The Argolid port needs a road-served stream of olives and oil, a trading post, storehouse, armory, food storage and accessible wheat meadow. Enable the full chain and allow expansion, staffing and tax income. In Messenia, start below 40 housed residents, with access to a legal fishing footprint, granary, agora, housing expansion, water, culture and a palace for local muster. Locate the coastal landing, target and inland entry on traversable land. Provide maintenance and sufficient starting funds. Prove both layouts through placement, service, recruitment and ledger actions at Normal difficulty before final tuning.
3. **The Broken Route** (FR-002, FR-004, FR-005, FR-007). Implement opening trade with Alashiya, the higher bronze quote with local armor production, then the closed route and four-armor relief order. Reveal Kythera by name and require opening the route and taking delivery there. Reject expeditions against authored trade partners before they can create a treaty. Tie every receipt to its actual operation. Take the shipment independently of the live food reserve. Capture the armor and food result at final completion.
4. **The Coastal Watch** (FR-002, FR-004, FR-005, FR-006, FR-007). Connect the market goal to local fish actually used by the vendor. Withdraw wheat, give the 20 newcomers priority in ordinary and blessing-driven housing admissions, and preflight the four-food bargain. On entry to episode three show the lookout warning and both defeat conditions. Suspend sea orders only during the encounter. Guard the invader-removal blessings during the raid, including monthly retries after loading. Resolve the encounter with the existing company movement, orders and combat, plus a saved target outcome and one-time overland relief. On victory restore the reduced market, allow recovery to 60 housed and four food, then snapshot the ending.
5. **Regression and qualification** (FR-001–FR-009, SC-001–SC-005). Check failed, repeated and restored actions at their mutation points. Compare equivalent Greek and Mycenaean construction, delivery and orders. Win the coastal defense once with relief and once without. Exercise both defeat conditions and continue governing each town after its own victory. Verify the UI at play scale, fresh release launch, screenshot, self-test, mechanics comparison and a timed, uncoached player run.

The [data model](data-model.md) defines each transition and its save invariants. The [player interface](contracts/player-interface.md) and [saved-city contract](contracts/saved-city.md) describe what callers and players can rely on. The [quickstart](quickstart.md) supplies the build commands, playthroughs and acceptance evidence.
