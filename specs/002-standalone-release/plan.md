# Implementation plan for the Aegean Cities standalone release

**Feature** `002-standalone-release` · **Planning checkout** `aegean_cities_refactor` · **Date** 2026-12-01 · [Feature specification](spec.md)

## Summary

Ship The Broken Route first as an independently buildable Mycenaean adventure. Its milestone includes a closed-route save, a complete Normal playthrough on macOS, an installed Windows save/resume check, and a provenance review of both release and verification packages on each platform. Additional milestone starts are eligible individually once playable and cleared. The five-start public release adds the original tutorial, Kallipolis, open play and The Coastal Watch to the required set and establishes the save baseline.

## Technical context

| Area | Implementation choice |
| --- | --- |
| Application | C# desktop city builder in Unity 6000.6.10f1. Keep Assets/Scenes/Aegean.unity, the existing IMGUI, JsonUtility, simulation and rendering pipeline. |
| Toolchain | Existing Make, Python 3, shell, macOS command-line tools and Unity desktop playback modules. Use Windows Build Support (Mono) for x64. Blender is the preferred authoring tool for new models. Commit the runtime exports and .meta files. |
| Storage | Tracked standalone Resources for the catalogue, landscapes, starting towns, audiovisual assets and rules. Local JSON city with primary and backup generations. Human-reviewed provenance and mechanics targets live alongside the project. |
| Targets | Universal macOS release, Windows x64 release, and their separate verification players. Gameplay and saves operate offline. |
| Verification | CraftBuild, BuildChecks player sequence, Python mechanics comparison, clean input and final package reconciliation, installed-player acceptance and screenshots. |
| Performance and scale | Preserve elapsed-time simulation at a fixed game speed across display frame targets. Exercise supported window sizes and placement/inspection. Five starts, two three-episode campaigns, two native platforms. |

## Constitution check

| Principle | Before research | After design |
| --- | --- | --- |
| I. Independent balance | Pass. Select independent targets for city rules. | Pass. Reviewed targets include units and difficulty, observed through player operations and independently compared. Document design intent in app/MECHANICS.md. |
| II. Private media and provenance | Pass. Ship only independently cleared inputs. | Pass. Reconcile source and package inventories including executable constants and verification payloads, record credits and demonstrate a failing omission. |
| III. Graphics and simulation time | Pass. Match existing project-owned art and keep the clock independent of rendering. | Pass. Review against a comparable model at play scale, test text and interaction at display sizes and compare city time at fixed speed. |
| IV. Save continuity | Pass. Same-build pre-GA verification and a five-start GA baseline. | Pass. Separate slot, identity checks, valid predecessor recovery, staged install and GA reference saves. |
| V. Standalone verification | Pass. Keep CraftBuild.Build and the separate player check sequence. | Pass. Fresh measurements, release launch and screenshot are required after rebuild. Installed Windows checks supplement Mac qualification. |

Both reviews apply to the proposed design. Release acceptance requires the evidence in the quickstart.

## Project structure

Paths below are relative to the repository root.

| Location | Responsibility |
| --- | --- |
| Makefile, app/Tools/, app/.gitignore | Standalone prerequisites, clean build and inventory commands, standalone mechanics comparison, isolated private import outputs |
| app/Assets/Editor/CraftBuild.cs | Configure both targets, validate content references, capture packed asset reports and assemble each build from approved inputs |
| app/Assets/Resources/, app/Art/, app/Assets/Generated/ | Original source art, runtime exports, icon, authored terrain, towns, campaigns, rules, audio and lettering |
| app/Assets/Scripts/ | CityData and CampaignCatalogue resolve content identities. CitySimulation and CityCampaign own founding and rules. AegeanGame, PlayerMenu and TutorialTown own startup, save/load and lessons. CityInterface, CitySoundscape and MonumentPlan consume cleared resources. |
| app/Assets/BuildChecks/, app/Tools/check_mechanics.py | Standalone fixtures generated during checks, real process relaunch, observed gameplay and comparison |
| app/mechanics.json, app/MECHANICS.md, app/CREDITS.md, app/README.md | Targets and intent, content origin and player guide. Pair credits with a machine-readable manifest for reconciliation. |
| specs/002-standalone-release/ | [Research](research.md), [data model](data-model.md), [player contract](contracts/player.md), [packaging contract](contracts/package.md) and [validation guide](quickstart.md) |

## Delivery sequence

1. **Establish the clean build boundary (FR-002–005, FR-009).** Inventory tracked, ignored, generated and compiled inputs. Quarantine private material, update importer destinations, build prerequisites, documentation and verification injection. Create a reviewed manifest, original resource sets and independent target sheet. Fail on dangling references, unapproved inputs and unattributed final package members.
2. **Qualify The Broken Route (FR-001, FR-005–006, FR-008).** Integrate catalogue-driven startup, an original Argolid landscape, working town, trade chain and standalone slot. Preserve episode-specific orders and snapshot the ending. Gate the milestone on SC-001, package coverage, same-build save protection and fresh player evidence. Independently clear any additional menu entry.
3. **Qualify the remaining starts (FR-005–008).** Implement the result-driven tutorial, established Kallipolis, open founding terrain and the Messenian campaign. Carry the raid, bargain, defeat and recovery through the ordinary simulation. Exercise each start independently after the milestone gate passes.
4. **Establish GA (FR-001–009).** Rebuild and reconcile all four deliverables with five direct starts. Complete SC-002–006 and preserve representative GA saves with landscape revisions and package identifiers for future compatibility tests.
