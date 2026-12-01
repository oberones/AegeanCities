# Research for the Mycenaean adventures

The following decisions resolve how the six episodes can run inside the existing city. The terrain observations come from the current checkout. Prices, names assigned to fictional partners, starter layouts and encounter strength are campaign design choices to qualify in the player.

## 1. Bind an adventure independently of its terrain

**Decision.** Resolve a shipped civilization and adventure before constructing the simulation. Adapt the existing Greek catalogue from its map and scenario tables. Load the two Mycenaean definitions from a separate authored Unity resource. Each owns its episodes, starting sites, offers, identity and ending. Reuse terrain 38 for the Argolid port and 41 for the Messenian coast.

**Rationale.** `CityAdventure.LoadScenario` indexes the Greek scenario by `data.map`. Founding, tutorial restoration, place names, narration and colony transitions also consult that map. Both selected terrains belong to existing Greek open-play entries. A read of their 228 × 228 terrain flags and heights found 2,005 level 3 × 3 plots containing meadow on map 38 and 599 level 2 × 2 shoreline plots on map 41. This establishes terrain suitability. Staffing, connected storage, an accessible landing and both encounter outcomes need player checks on the finished layouts. For Mycenaean starts use only the terrain from the imported map, then apply the adventure's own starting layout. Preserve the Greek map and mode bindings, including the direct procedural port.

**Alternatives considered.** Adding entries to the imported tables would couple new save identities to array order and to the local importer, which rewrites both files. Using map −1 as an adventure identifier would also select the Kallipolis founding routine. A separate scene and simulation would duplicate the workforce, economy and controls. The importer is `app/Tools/import_city.py`. Runtime owners include `CityData.cs`, `CitySimulation.cs`, `TutorialTown.cs` and `AegeanGame.cs` under `app/Assets/Scripts/`.

## 2. Make a quote belong to a partner

**Decision.** Use one effective offer for display, opening the route and executing a partner-specific order. It combines the authored goods and prices with the current episode, the player's opened routes and any temporary sea closure. Use Kythera as the replacement supplier. Use 110 and 130 drachmas per bronze load as the opening and shortage tuning values. Keep the shortage price at Kythera as the initial balance choice. The same governor and difficulty must see the actual charge before buying.

**Rationale.** The Greek `CanTrade` takes the union of all signed treaties. `WorldPanel` and `RequestAid` separately read the original neighbor's export list. `Trade` already transfers exactly one load at a staffed post with accessible storage, then adjusts coins and profit. Pass the selected partner through this successful path and record the result there. Re-evaluate availability when the action runs. Apply the same route restrictions to any sea deliveries available through diplomacy. A generic gift cannot count as a campaign dispatch.

**Alternatives considered.** Mutating the cached scenario would leak restrictions into a fresh city. Disabling buttons alone would leave other order and diplomacy paths available. Inferring the supplier from a change in stock could also credit a gift. The owners are `CityAdventure.cs`, `AdventureInterface.cs`, `CityDiplomacy.cs` and `CityStorage.cs`.

## 3. Observe deliveries where the city actually moves the goods

**Decision.** Record qualifying receipts against the current episode when a trade settles, an armor workshop successfully stores output, or a staffed agora food vendor draws a fish load for service. Keep the armor dispatch as one all-or-nothing four-load delivery to the allied harbor. Food at home is read from the current city total. Retain previous-episode armor stock for the final order.

**Rationale.** Production already checks staffing and same-network inputs, shelves output and then spends the input. Annual production rolls over in January. `SetAside` accepts partial stock. `Serve` calls `WithdrawFood`, which may withdraw wheat before fish. Capture the actual good, amount and destination on these paths. In these two adventures source attribution can be guaranteed by content validation. All armor enters the Argolid economy through local workshops, and all Messenian fish comes from local fishing. Exclude competing starting stocks, partner offers, divine gifts and scripted grants for those two goods. Exclude local bronze extraction in the Argolid. Preserve the shared recipes, storage behavior and vendor consumption order.

**Alternatives considered.** Annual totals or inventory deltas lose episode and source information. Tracking the origin of every inventory lot would add save and storage complexity for goods with a single possible source. Existing roaming workers do not carry the simulation's monthly production. Show the real source and receiving shelf in inspections and let the player follow that delivery to the storage building. This avoids introducing a second transfer when the visual is inspected. See `CitySimulation.TickMonth`, `Serve`, `CityStorage.Deliver` and `CityFaith.Grant`.

## 4. Settle displaced families using the housing system

**Decision.** Introduce the 20 arrivals once on entering the second coastal episode. Allocate eligible housing vacancies to them first at the normal housing update, then run ordinary immigration on remaining capacity. Settled residents are included in each house's existing population and receive the usual walker services. While the resettlement objective is open, keep a per-house displaced count so losing occupied housing can put those residents back on the waiting list.

**Rationale.** Both common and eligible elite housing already calculate capacity from level and access. A settlement tally independent of those houses could count an empty or demolished home toward the objective. An allocation of six actual spaces must admit six of the waiting families' residents and leave 14 waiting. Existing workers, food consumption and recruitment then use the real population.

**Alternatives considered.** Increasing the migration rate would admit unrelated residents and change difficulty behavior. A scripted population bonus could exceed the city's capacity. Implement the priority at the existing housing and site-removal boundaries in `CitySimulation.cs` and `CityStorage.cs`.

## 5. Schedule one raid and resolve it inside company combat

**Decision.** On entry to the final coastal episode, set the attack deadline three full city months after the warning and show the remaining months. Save the deadline and elapsed fraction of the current month. Use the running simulation clock for the crossing, including after Continue. At the crossing, suspend sea routes, place the Sea Peoples at a checked coastal landing, and deliver any promised company once at a walkable inland entry. Use a fixed, marked harbor target. Route combat damage to its saved integrity during this encounter. This keeps the objective locatable if a nearby building is cleared.

**Rationale.** `AegeanGame.Update` advances months every eight scaled seconds at 100% and runs walkers and companies at 30 simulation steps per second. `StartCity` resets the fractional clock. In `CityCompanies.StepCompanies` either repelling raiders or their sacking a target clears the same count. Emit a specific result at the combat decision. A surviving attacker that sacks the objective wins even if defenders survive elsewhere. End a fought engagement in defeat when attackers survive the loss of the last defending company. Allow preparation and initial muster. Resolve pledged arrivals before evaluating defeat. `Muster` currently clears home companies or refuses to run with any company fielded. Rebuild only eligible local companies and keep the ally's distinct ID, orders and affiliation.

**Alternatives considered.** A real-time timer would run through pause or menus. The existing three-month relief code sends the player's own troops away. A generic invasion or an automatic score calculation would lose the target outcome and the player's company orders. On Normal, huts and shacks contribute zero soldiers, while hovels contribute 20% of their residents. Provide a palace, services and building options that let the player muster a viable local force before the warning. Tune the size and approach of the campaign force on each provisions path using the existing figure ratings.

## 6. Preserve the city and the result it earned

**Decision.** Keep the current file path, temporary-file replacement and previous-save handling. Read legacy version 1, migrate in memory, and write version 2 on the next explicit save. Resolve both identity and progress before replacing the live city. A damaged latest file tries its predecessor. An explicit unavailable content ID gets a named error and preserves both files. Save ending results once, in the same transition that marks victory. Subsequent city ticks use the final market and skip completed campaign events.

**Rationale.** `PlayerMenu.TryLoadCity` currently accepts only version 1 and reports all failures alike. `SaveGame` already preserves a valid backup on the first write following backup recovery. Greek tutorials and colonies embed serialized return cities. `EndEpisode` clears its event list and advancement clamps the displayed episode to the last one, so a final calendar left active can replay events. Explicit lifecycle state lets the player govern afterward and reopen the original ending.

**Alternatives considered.** Silently coercing an unknown ID to Greek can open a plausible but different city. Reconstructing victory from live stock changes the ending after another sale. Preserve a genuine pre-feature save before implementation and exercise the disk and nested return paths alongside new saves.

## 7. Credit the setting and keep the verification reproducible

**Decision.** Use original briefings and ledger text for each fictional town. Give local, allied and hostile companies readable affiliation labels and visually distinct standards or figure variants. Use the current hoplite and rabble as scale, palette and animation references. Prefer Blender for a new model and retain an editable source. Keep authored data outside importer output and add its origins under the project-artwork portion of `app/CREDITS.md`. Log campaign tuning as design estimates through `app/Tools/write_mechanics.py`, which generates both mechanics documents.

**Rationale.** The current enemy renderer selects the `greek-hoplite` figure directly. Original narration belongs to the imported Greek episodes. The Pylos climate record documents agricultural exposure and a dry period preceding palace destruction. The Uluburun cargo provides evidence of a seaborne copper and tin trade. The campaign's particular harvest failure, agreements and encounters are fiction. Sections 6–10 of the neighboring BronzeTide proposal inform the trade disruption, relief decision and ending results. [Finné et al. on Pylos](https://journals.plos.org/plosone/article?id=10.1371/journal.pone.0189447) · [Institute of Nautical Archaeology on Uluburun](https://nauticalarch.org/projects/uluburun-late-bronze-age-shipwreck-excavation/)

**Alternatives considered.** Reusing a Greek voice introduction under new text would misidentify the episode. Rebalancing shared difficulty tables would change legacy cities. Standalone checks can verify trades, saves and combat outcomes. A player unfamiliar with these new adventures must demonstrate discoverability and readability in the released interface.
