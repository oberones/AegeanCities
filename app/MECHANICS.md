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

## Five Cups campaign

A running city advances 30 steps per second at normal speed. The campaign gives harder cities less time to act, larger crews to feed and more workers to spare from ordinary jobs. The relief fare is charged once on departure. A stocked beacon advances the warning, and a crew eats only after its own arrival. The last cart must clear the exit before the fire cutoff. The upper neighborhood needs carriers to keep its longer supply road open.

| Difficulty | Ship fare (dr) | Repaired beacon lead (steps) | Food per crew | Fire cutoff (steps) | Upper road workers | Second winter ration opens (step) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Very easy | 8 | 299 | 1 | 1680 | 1 | 880 |
| Easy | 12 | 299 | 2 | 1590 | 1 | 830 |
| Normal | 16 | 240 | 2 | 1500 | 2 | 780 |
| Hard | 20 | 200 | 3 | 1410 | 2 | 750 |
| Impossible | 24 | 180 | 4 | 1320 | 3 | 730 |

On the two easiest settings a repaired beacon signals on the first city step. In winter the second ration window opens earlier on harder settings, so the first loads must reach the neighborhood sooner. The verification player pays the pilot, logs both coastal signals, feeds both crews, misses and retries an evacuation, and settles an upper neighborhood on each difficulty.
