# Research for Five Cups at Tiryns

## 1. What owns a campaign start and an episode?

**Decision.** Give Mycenaeans one sequence entry in `Starts.json`. Define three ordered campaigns, each with two episodes, in `Campaigns/Mycenaean.json`. Each episode resolves its own landscape revision, founding layout, opening calendar and cast. The catalogue supplies the title backdrop, previews, locks, startup and save resolution from the same content.

**Rationale.** In `app/Assets/Scripts/CampaignCatalogue.cs`, `StartDefinition.NewCity` copies one start's landscape, `Current` checks a fixed list of five public starts, and `Validate` requires three episodes per adventure. `CityCampaign.FoundStart` places that start's roads, residents and stock. Advancing the current adventure changes the chapter in the same city. The six places in this story each require a fresh economy and map. Tutorial still loads the Argolid landscape with its own TutorialTown layout.

**Alternatives considered.** Six public starts would expose locked episodes. Adding text and chapter IDs to the two current starts would leave the player on the same ground. Keep Tutorial, Kallipolis and Open play as direct, independent starts.

## 2. What can survive a move to another town?

**Decision.** Keep one run record inside the existing single save slot. Give each episode an immutable copy of its entry inheritance. Found the new city from its layout and that inheritance. Commit an outcome, its choice receipts and the one available successor together. Persist the outcome before offering Continue. Retry rebuilds the failed opening from its entry inheritance. A deliberate new run gets empty history.

**Rationale.** `CityData.cs` stores the current city, and `PlayerMenu.cs` already locks the slot, writes a temporary file, validates a candidate and replaces the primary with backup protection. `AegeanGame.InstallCity` installs the simulation and view together. The current restart founds a whole adventure and the existing save command dismisses its panel. Reuse the protected writer with a candidate state and let the result screen control its own lifetime. Use stable receipts shared by the relief ship's arrival scene and the coast opening so reopening either cannot unload a second cargo.

**Alternatives considered.** A separate unlocks file could commit out of step with the city. Carrying the entire previous settlement would import its roads, population, money and calendar into another place. The spec and Constitution IV explicitly establish same-build pre-GA acceptance. The current catalogue's `ga` packaging label and older 002 fixtures do not establish shipping history.

## 3. How can geography change deliveries, rescues and available labor?

**Decision.** Attach named places and traversable routes to the episode layout. Put stable IDs on physical recipients, dispatch orders and unloading receipts. Use the ordinary road search and site storage for land deliveries, explicit water approaches for boats, and the household cart's saved path/index/fraction pattern for travelers. Store cargo in transit and apply effects at the named destination. Render from that state.

**Rationale.** `CityStorage.Deliver/Withdraw` can allocate loads across staffed stores on a connected network in one call. Neither aggregate stock nor the last transfer proves that a particular family ate, that a cart passed the narrow turn or that a store on the household side supplied anyone during high water. `HouseholdRoads` and `CityHouseholds` already support road edits and saved trips to homes. Ambient walkers in `CitySimulation` are recreated and take random steps. Use one effective route rule for network connectivity, pathfinding, congestion, building access and rendering. Cache routes until relevant roads or hazards change. Keep workers and their loads occupied until the corresponding job finishes.

**Alternatives considered.** Counting a click or animating a cart after settlement makes blocking a road immaterial. Free movement to an arbitrary coordinate would allow evacuation through the closed court or unloading on either shore. Two authored Tiryns layouts can share citadel and road anchors while applying exactly one usable departure-route feature to the finale. Copying the whole harbor town would compromise the authored return.

## 4. Which clock and encounter rules determine success?

**Decision.** Resolve campaign movement and events in the existing simulation loop with a saved episode-local fixed-step count. Express the UI's time remaining in city time. Make tie ordering explicit, keep one receipt per event, and freeze the clock while reading notes or reviewing an outcome. Use separate watch and rescue conditions. At Pylos, give the player two independent group orders, a loaded cart order and one narrow-turn reservation. Treat the shrine keepers as the seed-keeper party serving the hearth shrine, which makes the specified two-group choice visible in the UI.

**Rationale.** `AegeanGame.AdvanceCityTime` advances walkers at 30 steps per city second and the calendar every eight city seconds at 100% speed. It already pauses modal pages. `CityCompanies` and `CityCampaign` currently resolve the old battle based on combat outcomes. `CityFaith` has generic prayer effects, including effects on raiders, and the general pantheon does not include Hera. Scope the authored vows and creatures to these episodes. The watch can receive help, but player staffing, the announced tide and civilian arrivals must still decide Two Sails. A new episode has its own story date, so cross-episode timing uses the new local origin.

**Alternatives considered.** Frame callbacks, wall-clock deadlines or ambient random movement could reorder an unloading and a warning after a reload. A single raid-victory flag cannot express either an early civilian landing or the rescue that remains open after the tide.

## 5. How can both finale economies work?

**Decision.** Use ordinary housing, streets, granaries, wheat, workforce and trade as the foundations. Add the placeable working oven and local batch records for seed, flour and milling. Seed jars permit immediate sowing and require trading for milling time until the stones are cut. Millstones permit immediate grinding of the arrival ration and require a seed exchange. Each household's winter meals must arrive from carried or traded grain. Sowing earns the next crop, with its harvest occurring after the winter test.

**Rationale.** `CitySimulation.Goods` includes wheat and olive oil. It has no flour or seed-jar entry. `TickMonth` produces wheat in a harvest month, and ordinary granary totals have no provenance for a named convoy. Bind story inputs and outputs to local sites, loads and trips. Let a low settlement stock its near-side store before high water. Let an upland settlement assign additional carriers for the longer route. Keep the starting layout, supplies and difficulty identical when testing these alternatives.

**Alternatives considered.** A flat production multiplier or a scripted winter donation would make layout and inheritance incidental. A global expansion of the commodity market for every story object would also alter Tutorial and Free Play.

## 6. What can the historical notes claim?

**Decision.** Write a short note for each episode with a source, an attested detail, the limit of that evidence and the episode's inventions. Keep notes available offline, on a paused panel, including after victory. Credit research and original art separately in `app/CREDITS.md` and review packaged inputs in `app/content-manifest.json`.

| Episode | Use of evidence and limit on the story |
| --- | --- |
| Five Cups | The fortifications establish the Lion Gate setting. The household list, Maira's cups, Iasos and Hera's promise are authored for this story. [Mycenae and Tiryns site description](https://whc.unesco.org/en/list/941/) |
| The Empty Berth | The coast near Tiryns changed over time. The channel, customs road, quay, beach, pilot, offering and kētos are designed for play. [Maran on Tiryns](https://academic.oup.com/edited-volume/28133/chapter-abstract/212355793) |
| Two Sails | Use the modern collective term “Sea Peoples” when explaining groups named in Egyptian accounts. Distinguish Doro's civilian landing and the fictional local raid from the pharaoh's account of fighting in the eastern Mediterranean. [Epigraphic Survey, Medinet Habu I](https://isac.uchicago.edu/publications/medinet-habu-volume-i-earlier-historical-records) |
| The Last Cart | Pylian tablets and archive rooms ground the work of scribes. The fire destroys the palace. Its cause remains unknown and the escape route, keeper parties and Hera's lamps are inventions. [Pylos excavation records](https://classics.uc.edu/humanities/classics/archives) · [Tablet-makers of Pylos](https://www.cambridge.org/core/journals/annual-of-the-british-school-at-athens/article/tabletmakers-of-pylos-an-experimental-investigation-into-the-production-of-linear-b-tablets/51DD3CD1D244D71072115EE4DD0D2FC6) |
| The Lion Road | Movement back to the Argolid is the family's fictional journey toward the attested rebuilding. Mark the den, route, lure and Nemean Lion as creative uses of later myth. [DAI excavation report](https://publications.dainst.org/journals/efb/article/view/1628) |
| A Place at the Table | The excavators describe rebuilding north of the citadel. The 2015 report records five drinking cups in an oven in a later occupation horizon. The family, winter, meal and occasion are inventions. Pair the visiting pilot's news of Ramesses III's Year Eight record at Medinet Habu in Egypt with Doro's invented testimony from Messenia. The Egyptian source cannot identify who burned Pylos. [DAI excavation report](https://publications.dainst.org/journals/efb/article/view/1628) · [2015 lower-city report, fig. 12](https://chronique.efa.gr/?id=5591&kroute=report) · [Year Eight inscription, plate 46](https://oi.uchicago.edu/sites/default/files/uploads/shared/docs/oip8.pdf) |

**Rationale.** The sources support identifiable places and finds. A note can let a player discover why the final five cups matter while preserving uncertainty about the people who placed them there.

**Alternatives considered.** A single bibliography at the end gives the player little help distinguishing a local event from evidence while playing. Use original words, geometry and depictions throughout.

## 7. How can the team qualify the new sequence?

**Decision.** Replace obsolete campaign expectations wherever they are enforced. Keep independent economic, visual, installation and save-protection coverage. Add player-path checks in `Assets/BuildChecks`, require the new step identities in `app/Tools/check_mechanics.py`, and measure independently authored balance by difficulty. Use separate player processes for reloads and first-time participants for recognition and perceived challenge.

**Rationale.** `PlayerChecks.Test` registers the standalone suite. The title backdrop, catalogue validation, founding, old trade/raid checks, process-relaunch labels and some unrelated presentation/measurement fixtures currently select the retired campaigns. The root `Makefile`, `app/Tools/check_content.py`, manifest and packaged guide also contain assumptions about the old inputs. Update those dependencies together. The existing art references, Blender sources, package receipts and fresh report comparison remain applicable.

**Alternatives considered.** A green Editor run would miss public navigation, installed-player reloads, packaged assets and font or camera issues. A scripted run can demonstrate a reachable route but cannot determine whether a first-time player recognizes Tiryns.
