# Standalone input review

Pre-change working tree at c45e7e57de082ae00b36d46440c3926f3ccc4112. Counts below include actual asset files, excluding paired Unity metadata. Metadata participates in GUID resolution.

| Input | Present | Tracked | Producer and decision |
|---|---:|---:|---|
| Assets/BuildChecks | 15 | 15 | Review. Compiled with AEGEAN_BUILD_CHECK. MechanicsChecks, PlayerChecks, TutorialChecks, CampaignFoundingChecks, and CityEconomyChecks embed parity and copied expectations. Disabled calls alone do not remove those literals. |
| Assets/BuildChecks/Fixtures | 2 | 2 | Isolate. Two private Greek saves injected by PackageMechanicsSheet into StreamingAssets for checks. |
| Assets/Editor | 2 | 2 | Review. CraftBuild configures the icon and scene, injects mechanics and private saves. CityCharacterImporter emits meshes and animation into asset dependencies. |
| Assets/Generated | 1 | 1 | Replace. CREDITS identifies an adaptation in the original AegeanIcon.png. |
| Assets/Resources/Ambient | 178 | 0 | Isolate. Cabinet WAVs, category weights and dynamically resolved variants in CitySoundscape. |
| Assets/Resources/AmbientGroups.json | 1 | 0 | Replace. cabinet ambient selection and weights from private edition. |
| Assets/Resources/Buildings | 4 | 4 | Retain. Four vertex-painted exports from the matching Art/Buildings Blender sources. |
| Assets/Resources/Campaigns | 1 | 1 | Revise. Project-authored Mycenaean writing and towns refer to private landscapes 38 and 41. Replace map coupling and review trade terms. |
| Assets/Resources/CharacterPortrait.shader | 1 | 1 | Review project-authored shader and its scene dependency. |
| Assets/Resources/Characters | 133 | 133 | Review. GLB geometry, colors and motion from Tools/characters. Independently select the roster and remove derived index/role metadata. CityCharacterImporter converts the GLBs during import. |
| Assets/Resources/CityRules.json | 1 | 0 | Replace. disc difficulty, building, house and figure models from private edition. |
| Assets/Resources/CitySprite.shader | 1 | 1 | Review project-authored shader and its scene dependency. |
| Assets/Resources/CitySurface.shader | 1 | 1 | Review project-authored shader and its scene dependency. |
| Assets/Resources/CityType.png | 1 | 0 | Replace. SG3/555 glyphs from private edition. |
| Assets/Resources/Maps | 61 | 0 | Replace. import_city.py extracts terrain flags, heights, old roads, town saves and the index from cabinet scenarios. |
| Assets/Resources/MonumentPlans.json | 1 | 0 | Replace. palace and sanctuary tile placements from private edition. |
| Assets/Resources/Music | 17 | 0 | Isolate. Disc MP3s and music selection in AegeanGame. |
| Assets/Resources/Narration | 101 | 0 | Isolate. Disc campaign voices, including clips never reached from the menu. |
| Assets/Resources/Scenarios.json | 1 | 0 | Replace. episode, trade, event, city and deity tables from private edition. |
| Assets/Resources/Sound | 22 | 0 | Isolate. Disc/cabinet effects, voices, patron cues and victory tracks. |
| Assets/Resources/Tutorials.json | 1 | 1 | Replace. adapted lessons from private edition. |
| Assets/Resources/TypeMetrics.json | 1 | 0 | Replace. SG3 glyph widths from private edition. |
| Assets/Scenes | 1 | 1 | Retain project-authored Aegean scene, audit serialized references in the Unity report. |
| Assets/Scripts | 27 | 27 | Review. Unity compiles the full simulation and UI including unused scenarios. CityAdventure: price IDs and scenario data; CitySimulation: vendor charges and housing; CityWorkforce: tax/sentiment; CityCompanies: figure ratings; CityFaith: blessing selection; AegeanGame and CitySoundscape: playlist and effect selection; TutorialTown: scenario save schema. |

## Build and final package inputs

- Makefile doctor previously required Maps/index.json, map0.bytes, Scenarios.json and CityRules.json. The importer and historical writer overwrite the active project’s Resources, credits and target sheet.
- app/mechanics.json and MECHANICS.md include historical source tables. Tools/write_mechanics.py consumes converted resources and a private credits inventory. Isolate the originals and establish independent targets.
- Both BuildPipeline builds compile Scripts, import the Aegean scene and pack every Resources asset. Retain the pinned Unity editor, seven built-in modules in Packages/packages-lock.json, scene and ProjectSettings with review. Keep Library and Temp out of reproducible inputs.
- Both verification players also embed the sheet and private Greek fixtures. Remove fixture injection and review the full verification assembly.
- On Mac, CraftBuild copies README.md beside the release. Tools/package_launcher.sh compiles QuietLaunch.mm for the check player architectures, replaces its executable and ad-hoc signs the bundle. Reconcile the post-signature bundle and adjacent documents.
- Tools/build_windows.sh stages the release and Mono check player separately, adds the guide to the release, excludes Unity debug/backup folders, then ZIPs each tree. Reconcile the completed archives.
- Existing app/Build and app/Release products and app/shots/now.png predate standalone qualification. Isolate them before the first public build. Private owners’ media and historical source tools stay outside shipped roots.
