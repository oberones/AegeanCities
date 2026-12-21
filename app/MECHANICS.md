# Coastal city balance

The standalone ruleset is `aegean-coast-1`. A month is eight seconds at full speed. A household arrives by cart and occupies its reserved beds upon unloading. The following outcomes define the independent balance across the five difficulties.

| Difficulty | People on the first cart at normal tax | Workers per 100 residents at standard wages | Construction cost as % of base | Unpatrolled risk limit |
| --- | ---: | ---: | ---: | ---: |
| Very easy | 6 | 60 | 76 | 280 |
| Easy | 5 | 56 | 88 | 250 |
| Normal | 4 | 52 | 100 | 220 |
| Hard | 3 | 48 | 116 | 190 |
| Impossible | 2 | 44 | 136 | 160 |

A basic dwelling has 10 beds. Water and food support the next tier, where 15 residents can live together. Wages change labor participation by four percentage points per setting. Each treasury tax step adds four percentage points. A tax above the central setting draws smaller households.

A summer wheat harvest brings 15 loads. A staffed wharf brings in three loads of fish per production cycle. A shelf accepts 36 loads of each eligible good. An armory converts one bronze into one armor.

An armory gains three fire-risk points each unpatrolled month. Maintenance clears accumulated risk. At 100 residents in common housing the palace can muster 25 levy soldiers. The levy has 40 health points per soldier, the armored infantry 62 and the mounted company 74. Strength, travel time and the approach to the harbor give the governor time to form a defense.

The six system checks in the verification player exercise a housing plot, workforce assignment, an actual workshop delivery, a settled trade order, a month of building wear and a palace muster. Compare the scoped observations to the separate acceptance targets in mechanics.json.

A staffed Kallipolis trading post buys one bronze load for 81 drachmas on each difficulty. The warehouse must accept the shipment before the city pays. This gives the armory a predictable first input while labor and construction costs still vary.

## Mycenae grand campaign

Each expedition consumes the listed cargo and a fixed fee at dispatch. Orders resolve once after a voyage measured in simulation steps. At full speed, 30 steps take one second. The player can continue to build and produce goods while a mission travels. The map and campaign panel pause time.

| Difficulty | Fee in drachmas | Journey in steps | Landing deadline in steps |
| --- | ---: | ---: | ---: |
| Very easy | 20 | 90 | 10,800 |
| Easy | 30 | 120 | 9,000 |
| Normal | 40 | 150 | 7,200 |
| Hard | 55 | 180 | 6,000 |
| Impossible | 70 | 210 | 4,800 |

Higher difficulties leave less time to settle and make dispatches more expensive. Two extra loads extend a landing by 900 steps. A landing that completes its last goal on the deadline succeeds. Retrying restores the starting settlement. Retreat restores the departure city before the cargo reservation. Each successful homecoming spends the reserved cargo and grants 300 drachmas once.

Thebes must clear its spring to enable quarry production. Its harbor policy determines whether Athens can buy its release from Knossos or must break a blockade. The Eretrian charter later determines whether Sparta sends wine to the council or armor to the garrison. Both histories end at Troy.

The verification player measures the fee, actual travel time and missed landing deadline on each difficulty. It uses connected homes and household arrivals for the 5,000 population check.

## Atlantis

| Difficulty | Timber per landing | Landing seconds | Minimum safe arrivals |
| --- | ---: | ---: | ---: |
| Very easy | 2 | 360 | 60 |
| Easy | 2 | 320 | 70 |
| Normal | 3 | 280 | 80 |
| Hard | 3 | 240 | 90 |
| Impossible | 4 | 200 | 100 |

Reinforcement costs two extra timber for 60 seconds. The capital pauses while a landing runs. Its roads, buildings, stocks and worship return on homecoming. Each new era adds households once. Worship is local. A staffed sanctuary plus two offerings or one festival seeds one point of devotion in a new city.

Each hull carries ten people per crossing. A cargo of three wheat or one sculpture replaces ten passengers. Knossos, Salamis and Thera have 50, 45 and 35 berths respectively. Evenestus has 20, or 40 with an escort. Each crossing takes 270 simulation steps. Boarding removes residents from connected homes. A crossing only counts after arrival. The ending records all destinations and losses.

Free Play receives one founding settler per three survivors, rounded down and bounded to 16–45. Each rescued sculpture grants an heirloom and 100 drachmas. The terraced fields add three wheat to rescued grain, with a twelve-load cap. The new save tracks pending arrivals and keeps its own prayer timers.
