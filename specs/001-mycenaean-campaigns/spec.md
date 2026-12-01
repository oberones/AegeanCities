# Feature Specification: Playable Mycenaean campaigns

**Feature Branch**: `main` at specification time

**Created**: 2026-11-29

**Status**: Draft

**Input**: Play as the Mycenaeans during the Late Bronze Age collapse. Manage worsening trade, economic strain, and war with the Sea Peoples through the familiar Greek city-building game. Future civilizations are an internal design consideration.

## Clarifications

### Session 2026-11-29

- Q: When should the Sea Peoples attack after the lookout warns the player at the start of the final *Coastal Watch* episode? → A: The raid begins automatically after three in-game months. The episode goals show the time remaining.
- Q: If the Sea Peoples sack their target while a defending company is still standing, what should happen to the town? → A: The town falls even if defenders survive. Offer a fresh attempt at the adventure or a return to the last save.
- Q: While any of the 20 displaced residents in *More Mouths to Feed* are waiting for homes, who gets the next vacant housing space? → A: Waiting displaced residents fill vacancies first. Ordinary migrants can take any remaining spaces.
- Q: When Alashiya closes in *An Empty Berth*, how should the player gain access to the replacement bronze supplier? → A: Reveal the new partner by name in the ledger when Alashiya closes. The player must open its route before buying bronze.
- Q: After either Mycenaean adventure ends, what should the player be able to do with the completed city? → A: Continue governing under the final trade conditions. The ledger preserves the results recorded at victory, and completed events stay complete.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Govern a Mycenaean settlement (Priority: P1)

From **Found a city**, a player chooses the Mycenaeans and sees two adventures. One puts them in charge of the port serving a palace in the Argolid. The other puts them in charge of a Messenian coastal town whose households and defenders draw on the same food stores.

**Why this priority**: A returning Greek player can recognize both the people they govern and the tools they already know.

**Independent Test**: Start *The Broken Route* from the title screen. Lay a road, place housing, follow a delivery to storage, and use the City ledger to complete the opening trade.

**Acceptance Scenarios**

1. **Given** a fresh game, **when** the player opens **Found a city**, **then** the playable choices are Greek and Mycenaean. Each lists its own adventures. Both Mycenaean adventures show their premise and first objective and can be started immediately.
2. **Given** a Mycenaean port, **when** the player builds, pauses time, inspects a delivery, and opens trade, **then** the familiar controls work. The settlement name, palace orders, and ledger identify the player's community. Reports of hostile ships identify the Sea Peoples as the enemy.
3. **Given** an active Greek city, **when** the player browses Mycenaean adventures and cancels founding, **then** they return to the same city. Confirming a new adventure starts its own settlement and preserves the existing disk save until the player saves again.

### User Story 2 - Keep the palace workshops supplied (Priority: P1)

In *The Broken Route*, a Mycenaean port exports olive oil to pay for bronze. First the price of incoming metal rises. Then the direct route closes just as an allied harbor asks for armor to defend against the Sea Peoples. The player has to decide what to sell, what to stockpile, and how much food can safely leave the port.

**Why this priority**: A lost trading partner matters to the player when a bronzeworker runs out of material and the palace still has an order to fill.

**Independent Test**: Play these episodes in order on Normal difficulty. Compare the opening and shortage prices, inspect the workshop after existing bronze is exhausted, and complete the final order through the surviving route.

| Episode | What the player must accomplish | Observable consequence |
| --- | --- | --- |
| 1. The Last Cargo | Open the route to Alashiya, sell at least one load of olive oil, and buy at least one load of bronze at the opening price. | Oil leaves storage, the treasury records the sale and purchase, and bronze reaches the port. |
| 2. Fewer Sails | As fewer ships call, buy one bronze load at the higher price and produce one load of armor locally during the episode. | The ledger shows the increase before purchase. The same cargo now costs more, while previously purchased metal remains available at the workshop. |
| 3. An Empty Berth | After the direct route closes, receive at least one bronze load through an alternative coastal partner. Dispatch four loads of locally made armor to the threatened harbor and finish with four food loads at home. | Alashiya ceases supplying the port. The ledger reveals the new coastal partner by name. Once the player opens its route, the partner sells bronze and accepts either oil or surplus wheat. The ending records the armor delivered and the food retained. |

**Acceptance Scenarios**

1. **Given** the same difficulty and one load of bronze, **when** the player compares the first two episodes, **then** the second unit price is higher and the treasury reflects the displayed price. When the direct route closes, its metal is unavailable even to a player who can afford it.
2. **Given** a staffed workshop with road access and no bronze left after the closure, **when** the player inspects the workshop and the trade ledger, **then** they can identify the shortage, identify the new supplier by name, use **Open trade** to open its route, and resume production after buying bronze from that partner.
3. **Given** four locally made armor loads and fewer than four food loads, **when** the player sends the armor, **then** the shipment counts once and the food goal stays open. Meeting the reserve and replacement-delivery goals makes the ending available.

### User Story 3 - Hold the Messenian coast (Priority: P1)

In *The Coastal Watch*, the player governs a Mycenaean fishing town. A trading partner keeps its grain after a poor harvest. Families displaced from nearby settlements arrive as the town's stores come under strain. An inland ally offers a relief company in exchange for provisions, and a coastal lookout warns that Sea Peoples raiders are approaching.

**Why this priority**: Feeding newcomers, provisioning an ally, and defending the harbor compete for resources the player can see and manage.

**Independent Test**: Start this adventure directly. From a save before the provisions decision, play each choice through the raid and the town's recovery. Compare food on hand and companies present.

| Episode | What the player must accomplish | Observable consequence |
| --- | --- | --- |
| 1. The Harbor Stores | House 40 residents, bring at least one load of local fish to market, and import one load of wheat from the coastal partner. | The player can trace two food supplies from shore and ship into the town. The ledger shows the partner's grain offer. |
| 2. More Mouths to Feed | After wheat exports stop, house the 20 arrivals and reach at least 60 housed residents in total. Accumulate four food loads, then send them to the inland ally or keep them for the town. | The partner withdraws wheat after its poor harvest. The new households need housing and food through the usual city rules. Sending provisions deducts four loads and secures a relief company. Keeping them leaves the town to muster its own defense. |
| 3. The Coastal Watch | Repel the announced Sea Peoples raid with local companies and any promised relief. Afterward, house at least 60 residents and restore a reserve of four food loads. | Sea trade is suspended during the raid. Local fishing continues and promised relief arrives overland. Once the harbor is secure, surviving sea trade resumes under the partner's reduced offer. The ending records the bargain, defense, population housed, and food reserve. |

**Acceptance Scenarios**

1. **Given** the grain partner's poor harvest, **when** the player checks the ledger and prepares housing, **then** wheat is unavailable, other offered goods can still be traded, and the displaced households can settle and receive food. Existing grain stays in storage until used.
2. **Given** four food loads, **when** the player reviews the ally's offer, **then** the cost and promised company are visible before commitment. Either choice advances the adventure, and both paths can reach its ending on Normal difficulty.
3. **Given** either bargain outcome, **when** the final episode opens, **then** the lookout warns the player and the episode goals show three in-game months until the raid. The reduced sea trade offer remains available during preparation. When three in-game months have elapsed, the raid begins automatically.
4. **Given** either bargain outcome, **when** the Sea Peoples attack, **then** sea orders are unavailable and the player can muster and order local companies with the familiar controls. The promised company joins once if the town sent provisions. Winning restores surviving trade and leaves outstanding housing or food goals visible until met.

### User Story 4 - Return to the right city (Priority: P2)

A returning player can continue the city they saved, whether it is a Mycenaean settlement or a Greek city founded before civilizations were selectable.

**Why this priority**: Progress spans several episodes, and an existing player's Greek city may be their first contact with the update.

**Independent Test**: Resume an older Greek save, save it again, and reopen it. Repeat with a Mycenaean save taken after a consequential choice.

**Acceptance Scenarios**

1. **Given** a Greek save from before this feature, **when** the player loads, saves, and relaunches, **then** the city opens as Greek with its map, buildings, treasury, goods, and episode progress intact. A completed Greek adventure still displays its final episode and victory after Continue.
2. **Given** a Mycenaean save following the route closure or provisions bargain, **when** the player relaunches and selects **Continue saved city**, **then** the same city, episode, stocks, companies, route status, and commitments return. Continuing play applies each pending consequence once.
3. **Given** a damaged latest save and a valid previous save, **when** the player loads, **then** the previous city's own civilization and progress are restored.
4. **Given** a completed Mycenaean adventure, **when** the player keeps building or trading, saves, and selects **Continue saved city**, **then** the city resumes with those later changes and its final trade conditions. The ledger still shows the results recorded at victory, and completed shipments, bargains, and raids do not repeat.

### Edge Cases

- A player stockpiling bronze before the route closes keeps that stock. Completing the final episode of *The Broken Route* requires a delivery through the new partner even if the player anticipated the closure and still has bronze. Mycenaean trade partners are ineligible for military expeditions. Only **Open trade** opens their routes.
- During *More Mouths to Feed*, waiting displaced residents fill vacant housing before ordinary migrants. If all 20 are waiting and six spaces open, six displaced residents move in and 14 remain on the waiting list. Aphrodite’s immediate and pending immigration blessings follow the same priority. Ordinary migrants can fill the vacancies left once the waiting list is empty. Reopening the save preserves the numbers housed and still waiting.
- An unaffordable purchase or understocked shipment explains the shortfall, leaves the unspent goods and funds in place, and can be retried after replenishment.
- In the final defense of *The Coastal Watch*, the town falls if the raiders sack their target, even if defenders survive. The town also falls if the engagement ends with attackers still standing and no defending company left. Company combat resolves this encounter. Zeus and Hephaestus cannot dismiss the Sea Peoples through an immediate or previously promised blessing. The briefing explains both defeat conditions before the attack. Defeat offers a fresh attempt at the adventure or a return to the last save. A temporary shortage leaves the episode playable.
- If a save names an unavailable civilization or adventure, loading identifies the missing content and preserves the save for recovery.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**. Players MUST be able to choose the shipped Greek or Mycenaean adventures through **Found a city** from both the title screen and the city menu, preview the first objective, and confirm or cancel before replacing an active city.
- **FR-002**. In both adventures, the player MUST govern a Mycenaean community. Briefings, objectives, company affiliations, and endings MUST distinguish its households and allies from the hostile Sea Peoples. The economic adventure MUST identify the Sea Peoples force threatening the allied harbor that requested armor. The coastal adventure MUST put that enemy on the city map in the announced engagement. New art MUST match comparable Aegean Cities assets in palette, proportions, and detail at normal play scale.
- **FR-003**. Both civilizations MUST share the existing controls and behavior for camera, time, placement, road access, housing, walkers, storage, workforce, trade, inspection, and company orders. A Mycenaean-specific rule or presentation change MUST serve a named setting need or episode objective. Shared rules retain their established difficulty values.
- **FR-004**. The two adventures MUST each support a fresh start, three ordered episodes as specified above, progression earned through ordinary city play, and a distinct ending. Within each adventure the city, treasury, stocks, and outstanding commitments carry forward. One adventure's events and accomplishments apply only to that playthrough. After victory the player MUST be able to keep governing under the final trade conditions and reopen the ending in the ledger. The ending MUST retain the results recorded at victory as the city changes, and completed events MUST run only once.
- **FR-005**. The trade ledger and city inspections MUST show the rising bronze price, subsequent route closure, and effect of missing bronze on the workshop. The ledger MUST reveal the replacement supplier when Alashiya closes. Players MUST open the new route before buying bronze from it. In the coastal adventure, players MUST see the grain withdrawal, the later suspension of all sea trade, and which goods return after the raid. Trade, production, and dispatch objectives MUST count completed transactions, goods produced, or shipments delivered as their wording specifies.
- **FR-006**. The provisions bargain MUST show both consequences before commitment, honor the chosen cost and military outcome, and leave the final defense winnable through either choice. The ending MUST reflect the actual result of the player's defense and recovery.
- **FR-007**. Each Mycenaean episode MUST show its goals, quantities where applicable, current progress, and completion or defeat conditions. The city, partners, and construction choices available in that episode MUST make every required goal attainable.
- **FR-008**. Save, Load, Continue, and previous-save recovery MUST preserve civilization, adventure, episode, and consequential city state. Existing Greek cities MUST survive a load–save–reopen cycle. An unavailable adventure MUST be reported by name or saved identifier.
- **FR-009**. The seven named Greek adventures, tutorials, open play, colonies, and direct entry to Kallipolis MUST remain reachable with their existing content, rules, and progression.

### Key Entities

- **Civilization** groups the settlements, names, visual identity, and adventures presented to the player.
- **Adventure** belongs to one civilization and binds its starting city, trading partners, ordered episodes, and ending.
- **Episode** defines the pressures on the city, actions available to the player, and conditions for advancing or losing.
- **Campaign commitment** records a change with continuing consequences, such as a lost supplier, a shipment already sent, or promised military relief.
- **Saved city** preserves a particular playthrough, including its civilization, adventure, commitments, and current settlement.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**. A player familiar with the Greek game can start either Mycenaean adventure within two minutes of opening the title screen. Without coaching, they can connect housing to a road, inspect a delivery, and find the episode goal using the controls they already know.
- **SC-002**. On Normal difficulty, both adventures reach their distinct endings through ordinary play, with all six episodes earned in sequence. The defense can be won once with relief and once without it. A sack with a defending company still standing and a defeat with no defending company left each offer a fresh attempt at the adventure or a return to the last save.
- **SC-003**. A player using the game alone can demonstrate all three bronze-market conditions in order (opening price, higher price, closed direct route) and restart a stalled workshop. In the coastal adventure they can explain why grain disappeared before the raid, feed the displaced families, and verify the food and company consequences of each bargain choice across two attempts.
- **SC-004**. Saves taken at the supplier closure, after each bargain choice, during raid preparation, during the raid, and after an ending all restore the recorded state and progress. Resuming during preparation preserves the time remaining until the attack. After victory, changing the food reserve and reopening the save restores the new reserve in the city and the victory reserve in the ending. Both active and completed pre-feature Greek adventures survive saving and reopening, and a damaged latest save restores its valid predecessor.
- **SC-005**. All seven named Greek adventures can still be started. Representative Greek tutorial, open-play, colony, and Kallipolis sessions retain their existing entry and play behavior. At the same difficulty and simulation speed, shared construction, deliveries, and company orders give the same results under equivalent conditions in both civilizations.

## Assumptions

- The scope is two independently selectable campaigns of three episodes each. “Adventure” is the game's player-facing term. Episode titles are working titles. The quantities in the episode tables and the three-month warning are fixed acceptance criteria. Balance tuning may adjust starting stocks and funds, town layouts, bronze prices within the required price progression, and encounter strength. Changing an objective quantity requires revising its acceptance criteria.
- The two settlements and their encounters around 1200 BCE are historical fiction. The Sea Peoples are the military enemy in these stories. The neighboring poor harvest and the loss of commercial partners have distinct causes in play. Palace administration and the vulnerability of local crops to rainfall inform the setting. Research at Pylos places a dry interval before the palace's destruction and further drying afterward. [Finné et al., study of Pylos and its agricultural economy](https://doi.org/10.1371/journal.pone.0189447)
- The game uses its familiar bronze inventory and workshop to represent reliance on imported metal. The copper and tin cargo excavated at Uluburun provides a period reference for that trade. [Institute of Nautical Archaeology, Uluburun excavation](https://nauticalarch.org/projects/uluburun-late-bronze-age-shipwreck-excavation/)
- Sections 6–10 of the neighboring BronzeTide project's `PROPOSAL.md` inspire the interrupted trade, relief requests, and survival outcomes. Aegean Cities supplies the city tools, clock, difficulty settings, and company-scale warfare. Original Greek media follows the project's private-media and credit requirements, and new setting material is credited separately.
- **Internal design guidance for maintainers.** Keep civilization-specific identity and adventure content separate from shared city rules so the team can ship another civilization later. Players select from adventures supplied with the game. Creating, importing, installing, or editing civilizations through the game is outside the feature scope.
