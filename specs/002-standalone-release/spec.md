# Feature Specification: Aegean Cities standalone release

**Feature** `002-standalone-release`  
**Created** 2026-12-01  
**Status** Draft  
**Input** Ship Kallipolis, both Mycenaean adventures, an original tutorial, and open play. Make The Broken Route the first milestone and require a clean build with no Zeus assets or data.

## Clarifications

### Session 2026-12-01

- Q: Which platforms must pass The Broken Route’s three-episode playthrough before the first milestone is accepted? → A: Complete all three episodes on macOS. On Windows, install the package, start The Broken Route, save, quit, and resume that city.
- Q: Which release should establish the baseline for save compatibility, so later releases must continue to load cities saved in that version? → A: The five-start public release establishes the baseline. Reopen milestone saves in the same build for verification.
- Q: Which playable starts should appear in the first milestone’s menu? → A: Offer The Broken Route and any other starts that are already playable and pass the content checks.
- Q: For the five-start public release, which campaign outcomes must testers verify on Windows? → A: Verify every campaign outcome on macOS. On Windows, launch and resume all five starts.

## User Scenarios & Testing

### User Story 1 — Restore the bronze trade in The Broken Route (P1, first milestone)

A player with only the standalone game can govern a Mycenaean port through a bronze shortage. This is the first milestone because one complete adventure tests terrain, production, trade, presentation, saves, and packaging together.

**Independent test.** Build the milestone under FR-002, install it on a Mac without Zeus, and play all three episodes on Normal using ordinary city controls. On Windows, install the clean package, start The Broken Route, save, quit, and resume the saved city.

1. Given a new port, when the player opens trade with Alashiya, sells one load of oil and receives one load of bronze, the first episode completes. Buying bronze at the increased price and making armor locally advances the second.
2. Given the direct route has closed, when the player saves and relaunches, stocks and route status persist. Opening the named replacement route and receiving its bronze, delivering four loads of locally made armor, and retaining four food loads earns the ending.
3. Given victory, when the player continues governing, changes the reserve, and reopens the ending, the recorded delivery and reserve still describe the moment of victory.

### User Story 2 — Learn to govern in an original tutorial (P2)

A first-time player learns the basic city loop in a purpose-built lesson. This gives new players a route into all four unguided starts.

**Independent test.** Starting from the title screen, follow only the in-game instructions through the first household arrival and food delivery.

1. Given the tutorial opening, when the player connects housing to a road, houses a household, and supplies food, the guide advances on each observed result and explains how to inspect it.
2. Given a disconnected plot, when the player inspects it or reads the current instruction, they can identify and repair the missing connection. The lesson remains available until completed and can be restarted.

### User Story 3 — Govern Kallipolis or found an open-play city (P2)

Players can explore an operating port or build a settlement of their own, without first completing an adventure.

**Independent test.** Start each option directly and develop it through a save and relaunch.

1. Given Kallipolis, when the player enters, they find an established coastal town with residents and working services. They can extend a road, house an additional household, and inspect the new home.
2. Given open play, when the player founds a settlement on an original landscape, they can choose their first neighborhood, attract residents, and sustain a food supply. The town continues across months without a campaign objective or scripted ending.

### User Story 4 — Defend the town in The Coastal Watch (P2)

The second adventure tests the same independent city rules under a food shortage and a timed raid.

**Independent test.** Start the adventure directly on Normal. Play from the provisions decision through defense and recovery with each choice.

1. Given the opening fishing town, when the player houses 40 residents, supplies local fish to market, and imports wheat, the story advances. After wheat exports stop, the town can house 20 displaced residents and reach 60 housed in total.
2. Given four food loads, when the player sends or retains them, the town receives the promised relief company only for the paid bargain. Saving and relaunching during the three-month warning preserves the choice and remaining time.
3. Given either choice, when the player repels the Sea Peoples and restores housing for 60 and four food loads, they can review the ending and continue. A sack or loss of all defenders with attackers remaining offers retry or load.

### Edge Cases

- Installed private media, old build products, and cached imports can mask missing replacements. Qualification starts with none available. An unresolved content reference or unknown source fails the milestone even if the main menu opens.
- A player may already own a private-edition city on a retired map. The standalone edition must preserve that save and never silently open it on replacement terrain. A damaged standalone save recovers its last valid predecessor when available.
- A closed trade route, full storehouse, or depleted reserve can delay a goal. Progress must reflect actual deliveries and stocks, including after reload. Restarting a lesson or founding a town must not carry over another city's objectives.

## Requirements

### Functional Requirements

- **FR-001** The first accepted milestone MUST be a clean, packaged, end-to-end version of The Broken Route. Its menu MUST offer The Broken Route and every other start in the candidate that passes its start-specific playability check and the content reviews in FR-003 and FR-004. Only The Broken Route requires a full three-episode milestone playthrough. The milestone MUST pass Story 1 and the content and build gates below before the remaining starts count toward release completion. The public release MUST offer all five starts directly from its menus, with no entries leading to retired adventures, tutorials, or missing content.
- **FR-002** From a fresh checkout with documented build prerequisites, a maintainer MUST be able to build and verify the standalone players without a Zeus installation, disc, importer run, extracted files, private fixtures, prior build, or populated project cache. Players MUST install, start, save, and resume with no Zeus dependency.
- **FR-003** Every milestone and final package, including verification players and accompanying materials, MUST contain zero Zeus assets or data. This includes renamed, converted, embedded, adapted, and unused copies. Review must cover audio and its selection tables, glyphs and widths, graphics and icons, terrain and elevations, starting towns, map indexes, lesson and scenario text, events, objectives, prices, difficulty and figure tables, tax settings, monument layouts, and sourced constants in code or test expectations.
- **FR-004** Each shipped content item or identifiable collection MUST have a record of its source, authorship or redistribution permission, and applicable credit. Release review MUST reconcile that record with actual package contents, including bundled resources that menus never load. A missing replacement, unknown origin, or private input blocks acceptance.
- **FR-005** All five starts MUST use independently authored landscapes, settlements, and gameplay data or documented shared standalone content. Rules for housing, workforce, production, trade, hazards and defense MUST have independently established values and verifiable gameplay outcomes. The palace and available sanctuaries MUST use independently designed layouts. Replacement art MUST fit the existing palette, proportions, and detail at play scale; lettering MUST be legible in menus, objectives, and ledgers.
- **FR-006** Both adventures MUST preserve their original Aegean Cities storylines, fixed episode goals, consequential choices, defeat and victory behavior, and post-victory play on their replacement landscapes. The campaign-specific acceptance scenarios in the [Mycenaean campaign specification](../001-mycenaean-campaigns/spec.md) apply to these journeys. Its private Greek catalogue, disc-derived balance values, and imported terrain are outside this release.
- **FR-007** The tutorial MUST use independently written instructions, progression, and starting conditions. Kallipolis MUST provide an established town, and open play MUST provide at least one original founding landscape with resources sufficient for housing and food. Each MUST satisfy its own story independently of campaign unlocks.
- **FR-008** A standalone save MUST restore the correct landscape, buildings, stocks, and mode-specific progress across relaunches, including tutorial steps, episode commitments, and recorded endings. The five-start public release establishes the save compatibility baseline. Subsequent releases MUST load cities saved from that baseline onward. Standalone save and load operations MUST leave existing private save files intact. An unsuccessful load MUST preserve the player's current city.
- **FR-009** Release evidence MUST include clean build results, package inventories and provenance review, fresh standalone gameplay measurements against standalone targets, and a screenshot for visual review. The final macOS and Windows players MUST each launch and exercise the five starts on their target platform.

### Key Entities

- **Playable start** identifies a town or landscape, its starting conditions, and any tutorial or adventure progress.
- **Standalone city save** identifies the edition, landscape, city state, and consequences already earned.
- **Content record** ties distributed media, authored data, or shared dependencies to their origin, permitted use, and package contents.

## Success Criteria

### Measurable Outcomes

- **SC-001 — First milestone.** From a clean build, complete all three Broken Route episodes on Normal on macOS, including a save at route closure, a relaunch, victory, and continued play. On Windows, install the package, start The Broken Route, save, quit, and verify the same city and adventure progress resume. Package review finds zero Zeus-derived items and zero items of unresolved origin.
- **SC-002 — Content independence.** For each final release and verification package, account for 100% of distributed content under FR-003 and FR-004. Demonstrate a failed qualification when a required replacement or its provenance record is omitted.
- **SC-003 — Release breadth.** On macOS and Windows, launch all five starts and resume a saved city from each with the same landscape and progress. Complete the tutorial using only its instructions, grow Kallipolis by a household, and establish an open-play food supply that continues after relaunch.
- **SC-004 — Campaign outcomes.** On macOS at Normal difficulty, earn all six episodes in sequence across the two adventures, win Coastal Watch with and without allied relief, and demonstrate both defeat conditions. Reopening a completed adventure preserves its recorded ending.
- **SC-005 — Save protection.** Create both save generations with the build under test. Damage the latest standalone save and verify recovery of its valid predecessor. With a private save present, complete a standalone save/load cycle and verify the private save remains intact.
- **SC-006 — Replacement presentation and rules.** Review at least one view of the town, menu, ledger and objectives at supported display sizes. Verify readable text, resolved art and audio references, and passing measurements for housing, workforce, production, trade, hazards and defense against the standalone balance record.

## Assumptions

- Launch targets are the existing universal macOS and Windows x64 players. One original tutorial and one open-play landscape are sufficient for launch. Independently licensed presentation assets may supplement project-authored work. Full voice-over and one-for-one replacements for retired clips or maps are outside scope.
- The private edition and its historical records may remain separate. The release requires independent build inputs, validation inputs and distributable packages. The original Aegean Cities simulation, art, and campaign writing may be reused where their provenance supports it.
- Under constitution v2.0.0, standalone balance targets are independently authored. The Broken Route milestone is pre-GA. Verify its saves within the same build. Cross-version loading of private or milestone saves is outside the release scope.
