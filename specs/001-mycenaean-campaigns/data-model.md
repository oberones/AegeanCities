# Campaign data model

This design adds shipped content and persistent playthrough state to the Unity city. Field names below for new data are proposed. Existing `CitySave`, `Site` and `Company` field names retain their meanings.

## Shipped definitions

| Entity | Fields and relationships | Validation on catalogue load |
| --- | --- | --- |
| Civilization | Stable ID, display name, presentation references, adventure IDs. Shipped IDs are `greek` and `mycenaean`. | IDs are unique. Every selectable entry belongs to exactly one civilization. The Greek adapter also exposes its existing tutorials, modes and colony starts. |
| Adventure | Stable ID, owning civilization, settlement name, premise, terrain map, founding layout, start date and funds, partners, ordered episodes and ending text. Mycenaean IDs are `broken-route` and `coastal-watch`. | `broken-route` and `coastal-watch` each require exactly three ordered episodes and a first-goal preview. Greek scenarios use their imported episode counts and mode-specific previews. Kallipolis uses its procedural start. Its terrain resolves even when the underlying Greek open-play scenario has different rules. |
| Founding layout | Camera start, road and site placements, initial occupants and stock, expansion plots. Coastal content also defines landing, inland entry and harbor target tile. | Validate footprints, overlaps, ground, road connectivity, service access and resource sites against the real terrain. Both coastal entries have a traversable path to the target. Check initial units, stocks and services against the single-source goods constraints. |
| Partner and offer | Stable partner ID scoped to adventure, display name, role, transport, goods bought/sold and unit prices by episode. Each authored order identifies direction from the player's perspective. | Resolve goods to the shared inventory and resource codes. Quote positive whole drachmas per load. Only **Open trade** records an opened route for a Mycenaean trade partner. Those partners are ineligible for expeditions. Kythera is hidden until the direct route closes. The coastal partner offers wheat and fleece at first and retains fleece after the poor harvest. Land relief has no dependency on a sea order. |
| Episode and goal | Stable ID, ordinal, briefing, available buildings, opening effects, goal definitions, completion and defeat text. A goal has a named kind, target quantity, unit and any good or partner filter. | Every goal has a simulation source, visible progress and a reachable action. Check construction keys and all references. Preserve the imported numeric goal and event formats for Greece. |
| Presentation | Settlement and company affiliation names, figure/standard references, existing figure-rating key, optional narration reference. | Resolve each figure and its actions. Leave the voice reference empty for a text-only briefing. Greek narrated episodes keep their original voice references. |

## Saved records and invariants

| Record | Stored state | Rules |
| --- | --- | --- |
| City identity | Existing `map`, `campaign`, `freePlay`, `military`, difficulty, date, `episode` and ordinary city fields. Add `civilizationId` and `adventureId`. | The pair selects content. For Greek entries use stable keys mapped to the existing map ID, including Kallipolis. Retain the exact legacy mode flags and current colony map. For Mycenaeans the map must match the declared terrain. The current city remains authoritative for stock, treasury, population, roads, service levels, companies and position. |
| Mycenaean progress | Lifecycle (active, victorious, defeated), current episode via the existing zero-based index, partner IDs whose routes were explicitly opened, and a small set of counters for the six authored goals. | One record per founded city. Episode changes retain city and continuing commitments, reset only the previous episode's action counters, and apply entry effects once. Loading validates existing state without entering the episode again. Terminal records retain the final episode for display. Keep `won` consistent with victory for existing UI callers. |
| Trade and production progress | Episode counts of settled Alashiya oil sales and bronze purchases, qualifying armor output, Kythera bronze deliveries, coastal wheat imports and local fish supplied through the agora. | Increment by actual successful loads in the matching episode, direction and partner or production/service path. Year rollover does not reset the counts. Stale quotes, other routes, prayer, gifts, failed deliveries and canceled actions award zero. Use ordinary stock for the four armor on hand because all armor in this adventure is locally made. |
| Armor shipment | Loads delivered to the threatened harbor, initially 0 and then 4. | Preflight all four loads and debit the same stock used for eligibility before recording delivery. Failed or repeated dispatch leaves stock and credit intact. The four-food reserve is a separate live condition. |
| Resettlement | Before arrival the wave is inactive. While settling, store the waiting count and displaced occupants in each eligible `Site`. | Issue 20 once. Waiting plus displaced housed equals 20 while this objective is open. Displaced housed is a subset of `Site.people`. Admit waiting residents before ordinary migrants at every allocation, including immediate and pending immigration blessings. On demolition or loss of occupied capacity, reconcile departures and return displaced residents who lost space to the queue. At completion retain the number settled as history. All residents continue to use normal housing and food rules. |
| Bargain | One of undecided, sent or kept. A sent promise and a delivered relief company are distinct facts. | Both options require the housing goals and four food loads at decision time. Sent withdraws four once. Kept withdraws zero. Resolve the choice and episode advancement together, so sending the provisions cannot make the just-completed episode fail its own reserve check. |
| Raid | Stage (dormant, preparing, fighting, repelled, sacked or defenders lost), deadline in city time, fractional city month, target integrity, engagement started and relief delivered. Reuse existing `raiders`, `enemyHp`, invader position/placement, `combatTime`, company HP, destinations, groups and positions. Add affiliation to a company. | At warning, set deadline to the same point in the city month three months later, including BC year rollover. Compare against the simulation clock on each advance and cross the deadline once. Deliver promised relief at most once, even if it subsequently dies. Preserve a unique orderable ID for each company within the selection mask and retain surviving allies and their orders when mustering locals. |
| Ending | Adventure ID and a write-once result. Broken Route records armor delivered and food retained. Coastal Watch records sent/kept, defense result, actual relief participation, housed population and food at victory. | Capture on final completion after rechecking live goals. The ledger reads the snapshot after building, trading, month changes or reloads. Final route restrictions derive from the finished adventure and outcome. |

### Existing serialized fields

Preserve these fields when writing v2. Their declarations are in [CityData.cs](../../app/Assets/Scripts/CityData.cs).

| Fields | Meaning on load and save |
| --- | --- |
| `CitySave.version` | Read formats 1 and 2. An explicit save writes 2. |
| `CitySave.won`, `CitySave.episode` | A completed Greek adventure may store `won == true` and `episode == episodes.Length`. Preserve both values across v1 and v2. Display the last imported episode. An active Greek adventure with episodes requires an index inside its episode list. |
| `CitySave.tutorialStep` | Current tutorial step. Resume at the saved step. |
| `CitySave.goods`, `Site.stored` | Total city loads and the loads on each storage site's shelves, indexed by good. Reconstruct unshelved surplus from the city total minus the shelf sum. Keep it in the total until eligible storage accepts it. |
| `Company.id`, `Company.hp` | Orderable company ID and current hit points. Group membership follows the saved ID. |
| `Company.tx`, `Company.tz` | Ordered destination tile. |
| `Company.x`, `Company.z` | Current position, including progress toward the destination. |
| `CitySave.bindings` | Saved company selection masks for the player's groups. |
| `CitySave.raiders`, `CitySave.enemyHp` | Raider count and remaining enemy hit points. |
| `CitySave.invaderPlaced`, `CitySave.invaderX`, `CitySave.invaderZ` | Whether the attackers have landed and their current position. |
| `CitySave.combatTime` | Elapsed time accumulated toward the next combat update. Resume from the saved fraction. |

## Transitions

| Entry or trigger | Apply once | Continue when |
| --- | --- | --- |
| Broken Route 1 · The Last Cargo | Show Alashiya, route unopened, at opening prices. | Alashiya route opened, ≥1 oil sold and ≥1 bronze bought there. |
| Broken Route 2 · Fewer Sails | Increase the displayed bronze quote immediately. Carry stock, city and route forward. | ≥1 bronze purchased at the higher quote and ≥1 armor produced in this episode. |
| Broken Route 3 · An Empty Berth | Close Alashiya, reveal Kythera unopened, issue the allied harbor's armor request. | ≥1 bronze received from Kythera, four local armor delivered and current food ≥4. Record victory. |
| Coastal Watch 1 · The Harbor Stores | Offer coastal wheat and fleece. Make local fishing, housing and a market available. | Population ≥40, ≥1 locally caught fish actually drawn for the market's food service, ≥1 wheat bought from the partner. |
| Coastal Watch 2 · More Mouths to Feed | Withdraw wheat and introduce 20 displaced residents. Existing wheat stays in town. | All 20 housed, current population ≥60 and four food in stock. A confirmed sent/kept choice advances to the warning. |
| Coastal Watch 3 · The Coastal Watch | Warn immediately, show the harbor target and both loss conditions. Leave the reduced sea offer available during the three-month countdown. | At deadline enter fighting and suspend every sea order. If promised, relief enters overland once. Resolve combat through company actions. Immediate and pending invader-removal blessings leave the campaign attackers and raid stage intact. |
| Repelled / recovery | Reopen surviving sea offers, including fleece. Wheat stays withdrawn. | Population ≥60 and current food ≥4 qualify for the coastal ending. Leave any unmet goal visible. |
| Sacked / defenders lost | Record the cause and stop campaign play. A sack is decisive even with living defenders. A fought engagement ending with raiders alive and zero defending companies is also terminal. | Restart founds a fresh copy of this adventure. Return to save uses ordinary loading and recovery. Neither action automatically writes the lost city. |
| Victorious | Freeze the corresponding ending and stop scheduling campaign effects. | City time, building, trade, Save and Continue remain available. |

## Load and recovery

Keep the public save path and rotation sequence. Version 1 uses the legacy map/mode mapping with Greek identity when the new identity fields are absent. Preserve pre-existing fields, shelf surplus handling, tutorial position and serialized `motherSave` and `tutorialReturn` records. Resolve those nested cities through the same compatibility path on return. Use the current committed city clock when capturing a return city. The first explicit save writes version 2. Fresh version 2 Mycenaean games require known IDs, a valid episode and consistent commitments. Recognized legacy defaults apply only to their original format.

Validate a candidate before swapping the active city or view. A missing or damaged latest file tries the previous file with its own identity. Report unknown named content separately, keep both files byte-for-byte and retain the city on screen. An unreadable pair produces a load error. Saving a recovered predecessor must retain the known-good backup until a new good latest save exists.
