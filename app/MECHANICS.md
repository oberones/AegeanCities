# Aegean Cities mechanics

This is a city governor simulation. Movement means moving the map camera and dispatching road walkers. Combat is simulated at company level. There is no avatar, first-person aiming, magazine, jump, or respawn.

## Executable evidence

The unmodified disc program selects the building table at 0x568d40 and the figure table at 0x568f80 using the chosen difficulty. Its sanctuary dispatcher at 0x5178d0 associates twelve plans with structure IDs 84–95. Its diagnostics at 0x5578c0 and 0x558c40 inspect buildings, immigration and road networks. The static lifter recovered these accesses, but the indexed references did not establish the complete movement, injury or production algorithms. No decompiled implementation is included.

## Implemented values

Sourced entries describe original data. Estimated entries describe the game built here, including design choices made for this version. Fire and damage increments are sourced; their monthly application is estimated. Prices, jobs and desirability use the selected difficulty. The company simulation reads the figure ratings for the selected difficulty. Armor, melee and missile attack, defense and movement ratings feed an estimated company combat model. Scenario fields are read from original version-five adventure records. Tutorial snapshots supply original positions and roads for supported structures. Tiles are orthographic world units.

New common housing reserves beds at dispatch. The first cart leaves when a plot gains a reachable road. Each household enters from the closest map side that can reach its home, preferring a road entrance on that side. Subsequent households use the monthly immigration allowance. Occupancy takes effect after the cart arrives and unloads. Boundary approaches, travel timing and the waiting plot are project design choices.

| Group | Mechanic | Value | Evidence |
|---|---|---|---|
| VeryEasy buildings | Road cost | 2 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ROAD; loader 0x568d40 |
| VeryEasy buildings | Road jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ROAD; loader 0x568d40 |
| VeryEasy buildings | Road appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ROAD; loader 0x568d40 |
| VeryEasy buildings | Road step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ROAD; loader 0x568d40 |
| VeryEasy buildings | Road change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ROAD; loader 0x568d40 |
| VeryEasy buildings | Road reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ROAD; loader 0x568d40 |
| VeryEasy buildings | Road fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ROAD; loader 0x568d40 |
| VeryEasy buildings | Road damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ROAD; loader 0x568d40 |
| VeryEasy buildings | Common housing cost | 10 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| VeryEasy buildings | Common housing jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| VeryEasy buildings | Common housing appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| VeryEasy buildings | Common housing step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| VeryEasy buildings | Common housing change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| VeryEasy buildings | Common housing reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| VeryEasy buildings | Common housing fire | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| VeryEasy buildings | Common housing damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| VeryEasy buildings | Fountain cost | 16 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| VeryEasy buildings | Fountain jobs | 4 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| VeryEasy buildings | Fountain appeal | 4 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| VeryEasy buildings | Fountain step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| VeryEasy buildings | Fountain change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| VeryEasy buildings | Fountain reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| VeryEasy buildings | Fountain fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| VeryEasy buildings | Fountain damage | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| VeryEasy buildings | Maintenance office cost | 10 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Maintenance office jobs | 5 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Maintenance office appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Maintenance office step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Maintenance office change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Maintenance office reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Maintenance office fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Maintenance office damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Roadblock cost | 2 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| VeryEasy buildings | Roadblock jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| VeryEasy buildings | Roadblock appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| VeryEasy buildings | Roadblock step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| VeryEasy buildings | Roadblock change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| VeryEasy buildings | Roadblock reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| VeryEasy buildings | Roadblock fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| VeryEasy buildings | Roadblock damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| VeryEasy buildings | Avenue cost | 10 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AVENUE; loader 0x568d40 |
| VeryEasy buildings | Avenue jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AVENUE; loader 0x568d40 |
| VeryEasy buildings | Avenue appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AVENUE; loader 0x568d40 |
| VeryEasy buildings | Avenue step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AVENUE; loader 0x568d40 |
| VeryEasy buildings | Avenue change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AVENUE; loader 0x568d40 |
| VeryEasy buildings | Avenue reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AVENUE; loader 0x568d40 |
| VeryEasy buildings | Avenue fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AVENUE; loader 0x568d40 |
| VeryEasy buildings | Avenue damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AVENUE; loader 0x568d40 |
| VeryEasy buildings | Gardens cost | 6 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GARDENS; loader 0x568d40 |
| VeryEasy buildings | Gardens jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GARDENS; loader 0x568d40 |
| VeryEasy buildings | Gardens appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GARDENS; loader 0x568d40 |
| VeryEasy buildings | Gardens step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GARDENS; loader 0x568d40 |
| VeryEasy buildings | Gardens change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GARDENS; loader 0x568d40 |
| VeryEasy buildings | Gardens reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GARDENS; loader 0x568d40 |
| VeryEasy buildings | Gardens fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GARDENS; loader 0x568d40 |
| VeryEasy buildings | Gardens damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GARDENS; loader 0x568d40 |
| VeryEasy buildings | Clear land cost | 1 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DIG; loader 0x568d40 |
| VeryEasy buildings | Clear land jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DIG; loader 0x568d40 |
| VeryEasy buildings | Clear land appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DIG; loader 0x568d40 |
| VeryEasy buildings | Clear land step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DIG; loader 0x568d40 |
| VeryEasy buildings | Clear land change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DIG; loader 0x568d40 |
| VeryEasy buildings | Clear land reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DIG; loader 0x568d40 |
| VeryEasy buildings | Clear land fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DIG; loader 0x568d40 |
| VeryEasy buildings | Clear land damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DIG; loader 0x568d40 |
| VeryEasy buildings | Wheat farm cost | 20 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Wheat farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Wheat farm appeal | -3 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Wheat farm step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Wheat farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Wheat farm reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Wheat farm fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Wheat farm damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Onion farm cost | 20 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| VeryEasy buildings | Onion farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| VeryEasy buildings | Onion farm appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| VeryEasy buildings | Onion farm step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| VeryEasy buildings | Onion farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| VeryEasy buildings | Onion farm reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| VeryEasy buildings | Onion farm fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| VeryEasy buildings | Onion farm damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| VeryEasy buildings | Carrot farm cost | 20 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| VeryEasy buildings | Carrot farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| VeryEasy buildings | Carrot farm appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| VeryEasy buildings | Carrot farm step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| VeryEasy buildings | Carrot farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| VeryEasy buildings | Carrot farm reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| VeryEasy buildings | Carrot farm fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| VeryEasy buildings | Carrot farm damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| VeryEasy buildings | Granary cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRANARY; loader 0x568d40 |
| VeryEasy buildings | Granary jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRANARY; loader 0x568d40 |
| VeryEasy buildings | Granary appeal | -12 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRANARY; loader 0x568d40 |
| VeryEasy buildings | Granary step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRANARY; loader 0x568d40 |
| VeryEasy buildings | Granary change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRANARY; loader 0x568d40 |
| VeryEasy buildings | Granary reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRANARY; loader 0x568d40 |
| VeryEasy buildings | Granary fire | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRANARY; loader 0x568d40 |
| VeryEasy buildings | Granary damage | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRANARY; loader 0x568d40 |
| VeryEasy buildings | Common agora cost | 25 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| VeryEasy buildings | Common agora jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| VeryEasy buildings | Common agora appeal | 12 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| VeryEasy buildings | Common agora step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| VeryEasy buildings | Common agora change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| VeryEasy buildings | Common agora reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| VeryEasy buildings | Common agora fire | 6 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| VeryEasy buildings | Common agora damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| VeryEasy buildings | Fishing wharf cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| VeryEasy buildings | Fishing wharf jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| VeryEasy buildings | Fishing wharf appeal | -15 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| VeryEasy buildings | Fishing wharf step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| VeryEasy buildings | Fishing wharf change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| VeryEasy buildings | Fishing wharf reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| VeryEasy buildings | Fishing wharf fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| VeryEasy buildings | Fishing wharf damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| VeryEasy buildings | Carding shed cost | 16 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| VeryEasy buildings | Carding shed jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| VeryEasy buildings | Carding shed appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| VeryEasy buildings | Carding shed step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| VeryEasy buildings | Carding shed change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| VeryEasy buildings | Carding shed reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| VeryEasy buildings | Carding shed fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| VeryEasy buildings | Carding shed damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| VeryEasy buildings | Sheep pasture cost | 4 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP; loader 0x568d40 |
| VeryEasy buildings | Sheep pasture jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP; loader 0x568d40 |
| VeryEasy buildings | Sheep pasture appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP; loader 0x568d40 |
| VeryEasy buildings | Sheep pasture step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP; loader 0x568d40 |
| VeryEasy buildings | Sheep pasture change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP; loader 0x568d40 |
| VeryEasy buildings | Sheep pasture reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP; loader 0x568d40 |
| VeryEasy buildings | Sheep pasture fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP; loader 0x568d40 |
| VeryEasy buildings | Sheep pasture damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SHEEP; loader 0x568d40 |
| VeryEasy buildings | Olive grove cost | 3 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| VeryEasy buildings | Olive grove jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| VeryEasy buildings | Olive grove appeal | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| VeryEasy buildings | Olive grove step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| VeryEasy buildings | Olive grove change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| VeryEasy buildings | Olive grove reach | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| VeryEasy buildings | Olive grove fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| VeryEasy buildings | Olive grove damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| VeryEasy buildings | Growers’ lodge cost | 25 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| VeryEasy buildings | Growers’ lodge jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| VeryEasy buildings | Growers’ lodge appeal | -3 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| VeryEasy buildings | Growers’ lodge step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| VeryEasy buildings | Growers’ lodge change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| VeryEasy buildings | Growers’ lodge reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| VeryEasy buildings | Growers’ lodge fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| VeryEasy buildings | Growers’ lodge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| VeryEasy buildings | Olive press cost | 45 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| VeryEasy buildings | Olive press jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| VeryEasy buildings | Olive press appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| VeryEasy buildings | Olive press step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| VeryEasy buildings | Olive press change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| VeryEasy buildings | Olive press reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| VeryEasy buildings | Olive press fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| VeryEasy buildings | Olive press damage | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| VeryEasy buildings | Storehouse cost | 25 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| VeryEasy buildings | Storehouse jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| VeryEasy buildings | Storehouse appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| VeryEasy buildings | Storehouse step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| VeryEasy buildings | Storehouse change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| VeryEasy buildings | Storehouse reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| VeryEasy buildings | Storehouse fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| VeryEasy buildings | Storehouse damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| VeryEasy buildings | Trading post cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| VeryEasy buildings | Trading post jobs | 24 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| VeryEasy buildings | Trading post appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| VeryEasy buildings | Trading post step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| VeryEasy buildings | Trading post change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| VeryEasy buildings | Trading post reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| VeryEasy buildings | Trading post fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| VeryEasy buildings | Trading post damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| VeryEasy buildings | Tax office cost | 25 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Tax office jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Tax office appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Tax office step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Tax office change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Tax office reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Tax office fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Tax office damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| VeryEasy buildings | Timber mill cost | 35 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| VeryEasy buildings | Timber mill jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| VeryEasy buildings | Timber mill appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| VeryEasy buildings | Timber mill step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| VeryEasy buildings | Timber mill change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| VeryEasy buildings | Timber mill reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| VeryEasy buildings | Timber mill fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| VeryEasy buildings | Timber mill damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| VeryEasy buildings | Marble quarry cost | 75 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| VeryEasy buildings | Marble quarry jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| VeryEasy buildings | Marble quarry appeal | -6 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| VeryEasy buildings | Marble quarry step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| VeryEasy buildings | Marble quarry change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| VeryEasy buildings | Marble quarry reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| VeryEasy buildings | Marble quarry fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| VeryEasy buildings | Marble quarry damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| VeryEasy buildings | College cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_COLLEGE; loader 0x568d40 |
| VeryEasy buildings | College jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_COLLEGE; loader 0x568d40 |
| VeryEasy buildings | College appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_COLLEGE; loader 0x568d40 |
| VeryEasy buildings | College step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_COLLEGE; loader 0x568d40 |
| VeryEasy buildings | College change | -3 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_COLLEGE; loader 0x568d40 |
| VeryEasy buildings | College reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_COLLEGE; loader 0x568d40 |
| VeryEasy buildings | College fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_COLLEGE; loader 0x568d40 |
| VeryEasy buildings | College damage | 6 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_COLLEGE; loader 0x568d40 |
| VeryEasy buildings | Podium cost | 15 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PODIUM; loader 0x568d40 |
| VeryEasy buildings | Podium jobs | 4 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PODIUM; loader 0x568d40 |
| VeryEasy buildings | Podium appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PODIUM; loader 0x568d40 |
| VeryEasy buildings | Podium step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PODIUM; loader 0x568d40 |
| VeryEasy buildings | Podium change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PODIUM; loader 0x568d40 |
| VeryEasy buildings | Podium reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PODIUM; loader 0x568d40 |
| VeryEasy buildings | Podium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PODIUM; loader 0x568d40 |
| VeryEasy buildings | Podium damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PODIUM; loader 0x568d40 |
| VeryEasy buildings | Infirmary cost | 35 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| VeryEasy buildings | Infirmary jobs | 11 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| VeryEasy buildings | Infirmary appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| VeryEasy buildings | Infirmary step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| VeryEasy buildings | Infirmary change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| VeryEasy buildings | Infirmary reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| VeryEasy buildings | Infirmary fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| VeryEasy buildings | Infirmary damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Demeter cost | 840 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Demeter jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Demeter appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Demeter step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Demeter change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Demeter reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Demeter fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Demeter damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| VeryEasy buildings | Palace cost | 125 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PALACE; loader 0x568d40 |
| VeryEasy buildings | Palace jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PALACE; loader 0x568d40 |
| VeryEasy buildings | Palace appeal | 18 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PALACE; loader 0x568d40 |
| VeryEasy buildings | Palace step | 3 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PALACE; loader 0x568d40 |
| VeryEasy buildings | Palace change | -3 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PALACE; loader 0x568d40 |
| VeryEasy buildings | Palace reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PALACE; loader 0x568d40 |
| VeryEasy buildings | Palace fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PALACE; loader 0x568d40 |
| VeryEasy buildings | Palace damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_PALACE; loader 0x568d40 |
| VeryEasy buildings | Watchpost cost | 20 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| VeryEasy buildings | Watchpost jobs | 6 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| VeryEasy buildings | Watchpost appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| VeryEasy buildings | Watchpost step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| VeryEasy buildings | Watchpost change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| VeryEasy buildings | Watchpost reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| VeryEasy buildings | Watchpost fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| VeryEasy buildings | Watchpost damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| VeryEasy buildings | City wall cost | 2 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WALL; loader 0x568d40 |
| VeryEasy buildings | City wall jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WALL; loader 0x568d40 |
| VeryEasy buildings | City wall appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WALL; loader 0x568d40 |
| VeryEasy buildings | City wall step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WALL; loader 0x568d40 |
| VeryEasy buildings | City wall change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WALL; loader 0x568d40 |
| VeryEasy buildings | City wall reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WALL; loader 0x568d40 |
| VeryEasy buildings | City wall fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WALL; loader 0x568d40 |
| VeryEasy buildings | City wall damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WALL; loader 0x568d40 |
| VeryEasy buildings | Defense tower cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TOWER; loader 0x568d40 |
| VeryEasy buildings | Defense tower jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TOWER; loader 0x568d40 |
| VeryEasy buildings | Defense tower appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TOWER; loader 0x568d40 |
| VeryEasy buildings | Defense tower step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TOWER; loader 0x568d40 |
| VeryEasy buildings | Defense tower change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TOWER; loader 0x568d40 |
| VeryEasy buildings | Defense tower reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TOWER; loader 0x568d40 |
| VeryEasy buildings | Defense tower fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TOWER; loader 0x568d40 |
| VeryEasy buildings | Defense tower damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_TOWER; loader 0x568d40 |
| VeryEasy buildings | Armory cost | 40 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ARMORY; loader 0x568d40 |
| VeryEasy buildings | Armory jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ARMORY; loader 0x568d40 |
| VeryEasy buildings | Armory appeal | -8 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ARMORY; loader 0x568d40 |
| VeryEasy buildings | Armory step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ARMORY; loader 0x568d40 |
| VeryEasy buildings | Armory change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ARMORY; loader 0x568d40 |
| VeryEasy buildings | Armory reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ARMORY; loader 0x568d40 |
| VeryEasy buildings | Armory fire | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ARMORY; loader 0x568d40 |
| VeryEasy buildings | Armory damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ARMORY; loader 0x568d40 |
| VeryEasy buildings | Foundry cost | 60 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| VeryEasy buildings | Foundry jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| VeryEasy buildings | Foundry appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| VeryEasy buildings | Foundry step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| VeryEasy buildings | Foundry change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| VeryEasy buildings | Foundry reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| VeryEasy buildings | Foundry fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| VeryEasy buildings | Foundry damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| VeryEasy buildings | Bridge cost | 8 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| VeryEasy buildings | Bridge jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| VeryEasy buildings | Bridge appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| VeryEasy buildings | Bridge step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| VeryEasy buildings | Bridge change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| VeryEasy buildings | Bridge reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| VeryEasy buildings | Bridge fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| VeryEasy buildings | Bridge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| VeryEasy buildings | Elite housing cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| VeryEasy buildings | Elite housing jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| VeryEasy buildings | Elite housing appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| VeryEasy buildings | Elite housing step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| VeryEasy buildings | Elite housing change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| VeryEasy buildings | Elite housing reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| VeryEasy buildings | Elite housing fire | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| VeryEasy buildings | Elite housing damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| VeryEasy buildings | Dairy cost | 16 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Dairy jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Dairy appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Dairy step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Dairy change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Dairy reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Dairy fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Dairy damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| VeryEasy buildings | Goat pasture cost | 4 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT; loader 0x568d40 |
| VeryEasy buildings | Goat pasture jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT; loader 0x568d40 |
| VeryEasy buildings | Goat pasture appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT; loader 0x568d40 |
| VeryEasy buildings | Goat pasture step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT; loader 0x568d40 |
| VeryEasy buildings | Goat pasture change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT; loader 0x568d40 |
| VeryEasy buildings | Goat pasture reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT; loader 0x568d40 |
| VeryEasy buildings | Goat pasture fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT; loader 0x568d40 |
| VeryEasy buildings | Goat pasture damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GOAT; loader 0x568d40 |
| VeryEasy buildings | Hunting lodge cost | 20 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| VeryEasy buildings | Hunting lodge jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| VeryEasy buildings | Hunting lodge appeal | -6 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| VeryEasy buildings | Hunting lodge step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| VeryEasy buildings | Hunting lodge change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| VeryEasy buildings | Hunting lodge reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| VeryEasy buildings | Hunting lodge fire | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| VeryEasy buildings | Hunting lodge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| VeryEasy buildings | Urchin quay cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| VeryEasy buildings | Urchin quay jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| VeryEasy buildings | Urchin quay appeal | -15 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| VeryEasy buildings | Urchin quay step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| VeryEasy buildings | Urchin quay change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| VeryEasy buildings | Urchin quay reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| VeryEasy buildings | Urchin quay fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| VeryEasy buildings | Urchin quay damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| VeryEasy buildings | Grapevines cost | 3 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| VeryEasy buildings | Grapevines jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| VeryEasy buildings | Grapevines appeal | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| VeryEasy buildings | Grapevines step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| VeryEasy buildings | Grapevines change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| VeryEasy buildings | Grapevines reach | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| VeryEasy buildings | Grapevines fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| VeryEasy buildings | Grapevines damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| VeryEasy buildings | Winery cost | 45 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WINERY; loader 0x568d40 |
| VeryEasy buildings | Winery jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WINERY; loader 0x568d40 |
| VeryEasy buildings | Winery appeal | 4 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WINERY; loader 0x568d40 |
| VeryEasy buildings | Winery step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WINERY; loader 0x568d40 |
| VeryEasy buildings | Winery change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WINERY; loader 0x568d40 |
| VeryEasy buildings | Winery reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WINERY; loader 0x568d40 |
| VeryEasy buildings | Winery fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WINERY; loader 0x568d40 |
| VeryEasy buildings | Winery damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WINERY; loader 0x568d40 |
| VeryEasy buildings | Sculpture studio cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| VeryEasy buildings | Sculpture studio jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| VeryEasy buildings | Sculpture studio appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| VeryEasy buildings | Sculpture studio step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| VeryEasy buildings | Sculpture studio change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| VeryEasy buildings | Sculpture studio reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| VeryEasy buildings | Sculpture studio fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| VeryEasy buildings | Sculpture studio damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| VeryEasy buildings | Mint cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MINT; loader 0x568d40 |
| VeryEasy buildings | Mint jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MINT; loader 0x568d40 |
| VeryEasy buildings | Mint appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MINT; loader 0x568d40 |
| VeryEasy buildings | Mint step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MINT; loader 0x568d40 |
| VeryEasy buildings | Mint change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MINT; loader 0x568d40 |
| VeryEasy buildings | Mint reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MINT; loader 0x568d40 |
| VeryEasy buildings | Mint fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MINT; loader 0x568d40 |
| VeryEasy buildings | Mint damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_MINT; loader 0x568d40 |
| VeryEasy buildings | Theater cost | 60 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_THEATRE; loader 0x568d40 |
| VeryEasy buildings | Theater jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_THEATRE; loader 0x568d40 |
| VeryEasy buildings | Theater appeal | 6 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_THEATRE; loader 0x568d40 |
| VeryEasy buildings | Theater step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_THEATRE; loader 0x568d40 |
| VeryEasy buildings | Theater change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_THEATRE; loader 0x568d40 |
| VeryEasy buildings | Theater reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_THEATRE; loader 0x568d40 |
| VeryEasy buildings | Theater fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_THEATRE; loader 0x568d40 |
| VeryEasy buildings | Theater damage | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_THEATRE; loader 0x568d40 |
| VeryEasy buildings | Drama school cost | 16 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| VeryEasy buildings | Drama school jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| VeryEasy buildings | Drama school appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| VeryEasy buildings | Drama school step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| VeryEasy buildings | Drama school change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| VeryEasy buildings | Drama school reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| VeryEasy buildings | Drama school fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| VeryEasy buildings | Drama school damage | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| VeryEasy buildings | Stadium cost | 200 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STADIUM; loader 0x568d40 |
| VeryEasy buildings | Stadium jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STADIUM; loader 0x568d40 |
| VeryEasy buildings | Stadium appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STADIUM; loader 0x568d40 |
| VeryEasy buildings | Stadium step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STADIUM; loader 0x568d40 |
| VeryEasy buildings | Stadium change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STADIUM; loader 0x568d40 |
| VeryEasy buildings | Stadium reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STADIUM; loader 0x568d40 |
| VeryEasy buildings | Stadium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STADIUM; loader 0x568d40 |
| VeryEasy buildings | Stadium damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_STADIUM; loader 0x568d40 |
| VeryEasy buildings | Gymnasium cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| VeryEasy buildings | Gymnasium jobs | 7 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| VeryEasy buildings | Gymnasium appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| VeryEasy buildings | Gymnasium step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| VeryEasy buildings | Gymnasium change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| VeryEasy buildings | Gymnasium reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| VeryEasy buildings | Gymnasium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| VeryEasy buildings | Gymnasium damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| VeryEasy buildings | Hero’s hall cost | 0 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| VeryEasy buildings | Hero’s hall jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| VeryEasy buildings | Hero’s hall appeal | 15 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| VeryEasy buildings | Hero’s hall step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| VeryEasy buildings | Hero’s hall change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| VeryEasy buildings | Hero’s hall reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| VeryEasy buildings | Hero’s hall fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| VeryEasy buildings | Hero’s hall damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| VeryEasy buildings | Horse ranch cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| VeryEasy buildings | Horse ranch jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| VeryEasy buildings | Horse ranch appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| VeryEasy buildings | Horse ranch step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| VeryEasy buildings | Horse ranch change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| VeryEasy buildings | Horse ranch reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| VeryEasy buildings | Horse ranch fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| VeryEasy buildings | Horse ranch damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| VeryEasy buildings | Trireme wharf cost | 75 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| VeryEasy buildings | Trireme wharf jobs | 100 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| VeryEasy buildings | Trireme wharf appeal | -12 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| VeryEasy buildings | Trireme wharf step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| VeryEasy buildings | Trireme wharf change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| VeryEasy buildings | Trireme wharf reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| VeryEasy buildings | Trireme wharf fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| VeryEasy buildings | Trireme wharf damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Zeus cost | 2920 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Zeus jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Zeus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Zeus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Zeus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Zeus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Zeus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Zeus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Poseidon cost | 2480 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Poseidon jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Poseidon appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Poseidon step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Poseidon change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Poseidon reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Poseidon fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Poseidon damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Apollo cost | 920 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Apollo jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Apollo appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Apollo step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Apollo change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Apollo reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Apollo fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Apollo damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Artemis cost | 1520 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Artemis jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Artemis appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Artemis step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Artemis change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Artemis reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Artemis fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Artemis damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Ares cost | 960 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Ares jobs | 50 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Ares appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Ares step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Ares change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Ares reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Ares fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Ares damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Aphrodite cost | 720 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Aphrodite jobs | 50 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Aphrodite appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Aphrodite step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Aphrodite change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Aphrodite reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Aphrodite fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Aphrodite damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hermes cost | 640 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hermes jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hermes appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hermes step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hermes change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hermes reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hermes fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hermes damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Athena cost | 2160 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Athena jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Athena appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Athena step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Athena change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Athena reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Athena fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Athena damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hephaestus cost | 760 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hephaestus jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hephaestus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hephaestus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hephaestus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hephaestus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hephaestus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hephaestus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Dionysus cost | 400 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Dionysus jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Dionysus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Dionysus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Dionysus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Dionysus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Dionysus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Dionysus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hades cost | 1320 drachmas | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hades jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hades appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hades step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hades change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hades reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hades fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| VeryEasy buildings | Sanctuary of Hades damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_VeryEasy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Easy buildings | Road cost | 2 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ROAD; loader 0x568d40 |
| Easy buildings | Road jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ROAD; loader 0x568d40 |
| Easy buildings | Road appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ROAD; loader 0x568d40 |
| Easy buildings | Road step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ROAD; loader 0x568d40 |
| Easy buildings | Road change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ROAD; loader 0x568d40 |
| Easy buildings | Road reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ROAD; loader 0x568d40 |
| Easy buildings | Road fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ROAD; loader 0x568d40 |
| Easy buildings | Road damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ROAD; loader 0x568d40 |
| Easy buildings | Common housing cost | 15 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Easy buildings | Common housing jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Easy buildings | Common housing appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Easy buildings | Common housing step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Easy buildings | Common housing change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Easy buildings | Common housing reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Easy buildings | Common housing fire | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Easy buildings | Common housing damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Easy buildings | Fountain cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Easy buildings | Fountain jobs | 4 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Easy buildings | Fountain appeal | 4 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Easy buildings | Fountain step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Easy buildings | Fountain change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Easy buildings | Fountain reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Easy buildings | Fountain fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Easy buildings | Fountain damage | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Easy buildings | Maintenance office cost | 16 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Easy buildings | Maintenance office jobs | 5 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Easy buildings | Maintenance office appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Easy buildings | Maintenance office step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Easy buildings | Maintenance office change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Easy buildings | Maintenance office reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Easy buildings | Maintenance office fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Easy buildings | Maintenance office damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Easy buildings | Roadblock cost | 3 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Easy buildings | Roadblock jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Easy buildings | Roadblock appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Easy buildings | Roadblock step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Easy buildings | Roadblock change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Easy buildings | Roadblock reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Easy buildings | Roadblock fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Easy buildings | Roadblock damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Easy buildings | Avenue cost | 16 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AVENUE; loader 0x568d40 |
| Easy buildings | Avenue jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AVENUE; loader 0x568d40 |
| Easy buildings | Avenue appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AVENUE; loader 0x568d40 |
| Easy buildings | Avenue step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AVENUE; loader 0x568d40 |
| Easy buildings | Avenue change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AVENUE; loader 0x568d40 |
| Easy buildings | Avenue reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AVENUE; loader 0x568d40 |
| Easy buildings | Avenue fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AVENUE; loader 0x568d40 |
| Easy buildings | Avenue damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AVENUE; loader 0x568d40 |
| Easy buildings | Gardens cost | 10 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GARDENS; loader 0x568d40 |
| Easy buildings | Gardens jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GARDENS; loader 0x568d40 |
| Easy buildings | Gardens appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GARDENS; loader 0x568d40 |
| Easy buildings | Gardens step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GARDENS; loader 0x568d40 |
| Easy buildings | Gardens change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GARDENS; loader 0x568d40 |
| Easy buildings | Gardens reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GARDENS; loader 0x568d40 |
| Easy buildings | Gardens fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GARDENS; loader 0x568d40 |
| Easy buildings | Gardens damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GARDENS; loader 0x568d40 |
| Easy buildings | Clear land cost | 2 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DIG; loader 0x568d40 |
| Easy buildings | Clear land jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DIG; loader 0x568d40 |
| Easy buildings | Clear land appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DIG; loader 0x568d40 |
| Easy buildings | Clear land step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DIG; loader 0x568d40 |
| Easy buildings | Clear land change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DIG; loader 0x568d40 |
| Easy buildings | Clear land reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DIG; loader 0x568d40 |
| Easy buildings | Clear land fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DIG; loader 0x568d40 |
| Easy buildings | Clear land damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DIG; loader 0x568d40 |
| Easy buildings | Wheat farm cost | 36 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Easy buildings | Wheat farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Easy buildings | Wheat farm appeal | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Easy buildings | Wheat farm step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Easy buildings | Wheat farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Easy buildings | Wheat farm reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Easy buildings | Wheat farm fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Easy buildings | Wheat farm damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Easy buildings | Onion farm cost | 36 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Easy buildings | Onion farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Easy buildings | Onion farm appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Easy buildings | Onion farm step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Easy buildings | Onion farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Easy buildings | Onion farm reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Easy buildings | Onion farm fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Easy buildings | Onion farm damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Easy buildings | Carrot farm cost | 36 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Easy buildings | Carrot farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Easy buildings | Carrot farm appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Easy buildings | Carrot farm step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Easy buildings | Carrot farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Easy buildings | Carrot farm reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Easy buildings | Carrot farm fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Easy buildings | Carrot farm damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Easy buildings | Granary cost | 80 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRANARY; loader 0x568d40 |
| Easy buildings | Granary jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRANARY; loader 0x568d40 |
| Easy buildings | Granary appeal | -12 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRANARY; loader 0x568d40 |
| Easy buildings | Granary step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRANARY; loader 0x568d40 |
| Easy buildings | Granary change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRANARY; loader 0x568d40 |
| Easy buildings | Granary reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRANARY; loader 0x568d40 |
| Easy buildings | Granary fire | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRANARY; loader 0x568d40 |
| Easy buildings | Granary damage | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRANARY; loader 0x568d40 |
| Easy buildings | Common agora cost | 40 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Easy buildings | Common agora jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Easy buildings | Common agora appeal | 12 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Easy buildings | Common agora step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Easy buildings | Common agora change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Easy buildings | Common agora reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Easy buildings | Common agora fire | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Easy buildings | Common agora damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Easy buildings | Fishing wharf cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Easy buildings | Fishing wharf jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Easy buildings | Fishing wharf appeal | -15 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Easy buildings | Fishing wharf step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Easy buildings | Fishing wharf change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Easy buildings | Fishing wharf reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Easy buildings | Fishing wharf fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Easy buildings | Fishing wharf damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Easy buildings | Carding shed cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Easy buildings | Carding shed jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Easy buildings | Carding shed appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Easy buildings | Carding shed step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Easy buildings | Carding shed change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Easy buildings | Carding shed reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Easy buildings | Carding shed fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Easy buildings | Carding shed damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Easy buildings | Sheep pasture cost | 7 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP; loader 0x568d40 |
| Easy buildings | Sheep pasture jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP; loader 0x568d40 |
| Easy buildings | Sheep pasture appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP; loader 0x568d40 |
| Easy buildings | Sheep pasture step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP; loader 0x568d40 |
| Easy buildings | Sheep pasture change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP; loader 0x568d40 |
| Easy buildings | Sheep pasture reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP; loader 0x568d40 |
| Easy buildings | Sheep pasture fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP; loader 0x568d40 |
| Easy buildings | Sheep pasture damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SHEEP; loader 0x568d40 |
| Easy buildings | Olive grove cost | 5 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Easy buildings | Olive grove jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Easy buildings | Olive grove appeal | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Easy buildings | Olive grove step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Easy buildings | Olive grove change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Easy buildings | Olive grove reach | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Easy buildings | Olive grove fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Easy buildings | Olive grove damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Easy buildings | Growers’ lodge cost | 40 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Easy buildings | Growers’ lodge jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Easy buildings | Growers’ lodge appeal | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Easy buildings | Growers’ lodge step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Easy buildings | Growers’ lodge change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Easy buildings | Growers’ lodge reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Easy buildings | Growers’ lodge fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Easy buildings | Growers’ lodge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Easy buildings | Olive press cost | 72 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Easy buildings | Olive press jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Easy buildings | Olive press appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Easy buildings | Olive press step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Easy buildings | Olive press change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Easy buildings | Olive press reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Easy buildings | Olive press fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Easy buildings | Olive press damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Easy buildings | Storehouse cost | 40 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Easy buildings | Storehouse jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Easy buildings | Storehouse appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Easy buildings | Storehouse step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Easy buildings | Storehouse change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Easy buildings | Storehouse reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Easy buildings | Storehouse fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Easy buildings | Storehouse damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Easy buildings | Trading post cost | 160 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Easy buildings | Trading post jobs | 24 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Easy buildings | Trading post appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Easy buildings | Trading post step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Easy buildings | Trading post change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Easy buildings | Trading post reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Easy buildings | Trading post fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Easy buildings | Trading post damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Easy buildings | Tax office cost | 40 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Easy buildings | Tax office jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Easy buildings | Tax office appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Easy buildings | Tax office step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Easy buildings | Tax office change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Easy buildings | Tax office reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Easy buildings | Tax office fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Easy buildings | Tax office damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Easy buildings | Timber mill cost | 60 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Easy buildings | Timber mill jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Easy buildings | Timber mill appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Easy buildings | Timber mill step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Easy buildings | Timber mill change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Easy buildings | Timber mill reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Easy buildings | Timber mill fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Easy buildings | Timber mill damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Easy buildings | Marble quarry cost | 120 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Easy buildings | Marble quarry jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Easy buildings | Marble quarry appeal | -6 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Easy buildings | Marble quarry step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Easy buildings | Marble quarry change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Easy buildings | Marble quarry reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Easy buildings | Marble quarry fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Easy buildings | Marble quarry damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Easy buildings | College cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_COLLEGE; loader 0x568d40 |
| Easy buildings | College jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_COLLEGE; loader 0x568d40 |
| Easy buildings | College appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_COLLEGE; loader 0x568d40 |
| Easy buildings | College step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_COLLEGE; loader 0x568d40 |
| Easy buildings | College change | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_COLLEGE; loader 0x568d40 |
| Easy buildings | College reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_COLLEGE; loader 0x568d40 |
| Easy buildings | College fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_COLLEGE; loader 0x568d40 |
| Easy buildings | College damage | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_COLLEGE; loader 0x568d40 |
| Easy buildings | Podium cost | 24 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PODIUM; loader 0x568d40 |
| Easy buildings | Podium jobs | 4 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PODIUM; loader 0x568d40 |
| Easy buildings | Podium appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PODIUM; loader 0x568d40 |
| Easy buildings | Podium step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PODIUM; loader 0x568d40 |
| Easy buildings | Podium change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PODIUM; loader 0x568d40 |
| Easy buildings | Podium reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PODIUM; loader 0x568d40 |
| Easy buildings | Podium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PODIUM; loader 0x568d40 |
| Easy buildings | Podium damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PODIUM; loader 0x568d40 |
| Easy buildings | Infirmary cost | 56 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Easy buildings | Infirmary jobs | 11 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Easy buildings | Infirmary appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Easy buildings | Infirmary step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Easy buildings | Infirmary change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Easy buildings | Infirmary reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Easy buildings | Infirmary fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Easy buildings | Infirmary damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Easy buildings | Sanctuary of Demeter cost | 840 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Easy buildings | Sanctuary of Demeter jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Easy buildings | Sanctuary of Demeter appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Easy buildings | Sanctuary of Demeter step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Easy buildings | Sanctuary of Demeter change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Easy buildings | Sanctuary of Demeter reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Easy buildings | Sanctuary of Demeter fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Easy buildings | Sanctuary of Demeter damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Easy buildings | Palace cost | 175 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PALACE; loader 0x568d40 |
| Easy buildings | Palace jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PALACE; loader 0x568d40 |
| Easy buildings | Palace appeal | 18 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PALACE; loader 0x568d40 |
| Easy buildings | Palace step | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PALACE; loader 0x568d40 |
| Easy buildings | Palace change | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PALACE; loader 0x568d40 |
| Easy buildings | Palace reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PALACE; loader 0x568d40 |
| Easy buildings | Palace fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PALACE; loader 0x568d40 |
| Easy buildings | Palace damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_PALACE; loader 0x568d40 |
| Easy buildings | Watchpost cost | 32 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Easy buildings | Watchpost jobs | 6 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Easy buildings | Watchpost appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Easy buildings | Watchpost step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Easy buildings | Watchpost change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Easy buildings | Watchpost reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Easy buildings | Watchpost fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Easy buildings | Watchpost damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Easy buildings | City wall cost | 3 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WALL; loader 0x568d40 |
| Easy buildings | City wall jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WALL; loader 0x568d40 |
| Easy buildings | City wall appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WALL; loader 0x568d40 |
| Easy buildings | City wall step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WALL; loader 0x568d40 |
| Easy buildings | City wall change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WALL; loader 0x568d40 |
| Easy buildings | City wall reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WALL; loader 0x568d40 |
| Easy buildings | City wall fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WALL; loader 0x568d40 |
| Easy buildings | City wall damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WALL; loader 0x568d40 |
| Easy buildings | Defense tower cost | 80 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TOWER; loader 0x568d40 |
| Easy buildings | Defense tower jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TOWER; loader 0x568d40 |
| Easy buildings | Defense tower appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TOWER; loader 0x568d40 |
| Easy buildings | Defense tower step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TOWER; loader 0x568d40 |
| Easy buildings | Defense tower change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TOWER; loader 0x568d40 |
| Easy buildings | Defense tower reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TOWER; loader 0x568d40 |
| Easy buildings | Defense tower fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TOWER; loader 0x568d40 |
| Easy buildings | Defense tower damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_TOWER; loader 0x568d40 |
| Easy buildings | Armory cost | 65 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ARMORY; loader 0x568d40 |
| Easy buildings | Armory jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ARMORY; loader 0x568d40 |
| Easy buildings | Armory appeal | -8 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ARMORY; loader 0x568d40 |
| Easy buildings | Armory step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ARMORY; loader 0x568d40 |
| Easy buildings | Armory change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ARMORY; loader 0x568d40 |
| Easy buildings | Armory reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ARMORY; loader 0x568d40 |
| Easy buildings | Armory fire | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ARMORY; loader 0x568d40 |
| Easy buildings | Armory damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ARMORY; loader 0x568d40 |
| Easy buildings | Foundry cost | 105 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Easy buildings | Foundry jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Easy buildings | Foundry appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Easy buildings | Foundry step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Easy buildings | Foundry change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Easy buildings | Foundry reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Easy buildings | Foundry fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Easy buildings | Foundry damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Easy buildings | Bridge cost | 12 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Easy buildings | Bridge jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Easy buildings | Bridge appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Easy buildings | Bridge step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Easy buildings | Bridge change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Easy buildings | Bridge reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Easy buildings | Bridge fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Easy buildings | Bridge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Easy buildings | Elite housing cost | 150 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Easy buildings | Elite housing jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Easy buildings | Elite housing appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Easy buildings | Elite housing step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Easy buildings | Elite housing change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Easy buildings | Elite housing reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Easy buildings | Elite housing fire | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Easy buildings | Elite housing damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Easy buildings | Dairy cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Easy buildings | Dairy jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Easy buildings | Dairy appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Easy buildings | Dairy step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Easy buildings | Dairy change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Easy buildings | Dairy reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Easy buildings | Dairy fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Easy buildings | Dairy damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Easy buildings | Goat pasture cost | 7 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT; loader 0x568d40 |
| Easy buildings | Goat pasture jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT; loader 0x568d40 |
| Easy buildings | Goat pasture appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT; loader 0x568d40 |
| Easy buildings | Goat pasture step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT; loader 0x568d40 |
| Easy buildings | Goat pasture change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT; loader 0x568d40 |
| Easy buildings | Goat pasture reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT; loader 0x568d40 |
| Easy buildings | Goat pasture fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT; loader 0x568d40 |
| Easy buildings | Goat pasture damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GOAT; loader 0x568d40 |
| Easy buildings | Hunting lodge cost | 32 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Easy buildings | Hunting lodge jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Easy buildings | Hunting lodge appeal | -6 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Easy buildings | Hunting lodge step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Easy buildings | Hunting lodge change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Easy buildings | Hunting lodge reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Easy buildings | Hunting lodge fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Easy buildings | Hunting lodge damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Easy buildings | Urchin quay cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Easy buildings | Urchin quay jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Easy buildings | Urchin quay appeal | -15 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Easy buildings | Urchin quay step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Easy buildings | Urchin quay change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Easy buildings | Urchin quay reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Easy buildings | Urchin quay fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Easy buildings | Urchin quay damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Easy buildings | Grapevines cost | 5 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Easy buildings | Grapevines jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Easy buildings | Grapevines appeal | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Easy buildings | Grapevines step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Easy buildings | Grapevines change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Easy buildings | Grapevines reach | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Easy buildings | Grapevines fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Easy buildings | Grapevines damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Easy buildings | Winery cost | 72 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WINERY; loader 0x568d40 |
| Easy buildings | Winery jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WINERY; loader 0x568d40 |
| Easy buildings | Winery appeal | 4 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WINERY; loader 0x568d40 |
| Easy buildings | Winery step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WINERY; loader 0x568d40 |
| Easy buildings | Winery change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WINERY; loader 0x568d40 |
| Easy buildings | Winery reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WINERY; loader 0x568d40 |
| Easy buildings | Winery fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WINERY; loader 0x568d40 |
| Easy buildings | Winery damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WINERY; loader 0x568d40 |
| Easy buildings | Sculpture studio cost | 160 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Easy buildings | Sculpture studio jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Easy buildings | Sculpture studio appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Easy buildings | Sculpture studio step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Easy buildings | Sculpture studio change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Easy buildings | Sculpture studio reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Easy buildings | Sculpture studio fire | 2 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Easy buildings | Sculpture studio damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Easy buildings | Mint cost | 160 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MINT; loader 0x568d40 |
| Easy buildings | Mint jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MINT; loader 0x568d40 |
| Easy buildings | Mint appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MINT; loader 0x568d40 |
| Easy buildings | Mint step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MINT; loader 0x568d40 |
| Easy buildings | Mint change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MINT; loader 0x568d40 |
| Easy buildings | Mint reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MINT; loader 0x568d40 |
| Easy buildings | Mint fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MINT; loader 0x568d40 |
| Easy buildings | Mint damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_MINT; loader 0x568d40 |
| Easy buildings | Theater cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_THEATRE; loader 0x568d40 |
| Easy buildings | Theater jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_THEATRE; loader 0x568d40 |
| Easy buildings | Theater appeal | 6 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_THEATRE; loader 0x568d40 |
| Easy buildings | Theater step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_THEATRE; loader 0x568d40 |
| Easy buildings | Theater change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_THEATRE; loader 0x568d40 |
| Easy buildings | Theater reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_THEATRE; loader 0x568d40 |
| Easy buildings | Theater fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_THEATRE; loader 0x568d40 |
| Easy buildings | Theater damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_THEATRE; loader 0x568d40 |
| Easy buildings | Drama school cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Easy buildings | Drama school jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Easy buildings | Drama school appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Easy buildings | Drama school step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Easy buildings | Drama school change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Easy buildings | Drama school reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Easy buildings | Drama school fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Easy buildings | Drama school damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Easy buildings | Stadium cost | 320 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STADIUM; loader 0x568d40 |
| Easy buildings | Stadium jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STADIUM; loader 0x568d40 |
| Easy buildings | Stadium appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STADIUM; loader 0x568d40 |
| Easy buildings | Stadium step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STADIUM; loader 0x568d40 |
| Easy buildings | Stadium change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STADIUM; loader 0x568d40 |
| Easy buildings | Stadium reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STADIUM; loader 0x568d40 |
| Easy buildings | Stadium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STADIUM; loader 0x568d40 |
| Easy buildings | Stadium damage | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_STADIUM; loader 0x568d40 |
| Easy buildings | Gymnasium cost | 60 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Easy buildings | Gymnasium jobs | 7 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Easy buildings | Gymnasium appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Easy buildings | Gymnasium step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Easy buildings | Gymnasium change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Easy buildings | Gymnasium reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Easy buildings | Gymnasium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Easy buildings | Gymnasium damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Easy buildings | Hero’s hall cost | 0 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Easy buildings | Hero’s hall jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Easy buildings | Hero’s hall appeal | 15 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Easy buildings | Hero’s hall step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Easy buildings | Hero’s hall change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Easy buildings | Hero’s hall reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Easy buildings | Hero’s hall fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Easy buildings | Hero’s hall damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Easy buildings | Horse ranch cost | 160 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Easy buildings | Horse ranch jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Easy buildings | Horse ranch appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Easy buildings | Horse ranch step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Easy buildings | Horse ranch change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Easy buildings | Horse ranch reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Easy buildings | Horse ranch fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Easy buildings | Horse ranch damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Easy buildings | Trireme wharf cost | 125 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Easy buildings | Trireme wharf jobs | 100 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Easy buildings | Trireme wharf appeal | -12 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Easy buildings | Trireme wharf step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Easy buildings | Trireme wharf change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Easy buildings | Trireme wharf reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Easy buildings | Trireme wharf fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Easy buildings | Trireme wharf damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Easy buildings | Sanctuary of Zeus cost | 2920 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Zeus jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Zeus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Zeus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Zeus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Zeus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Zeus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Zeus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Poseidon cost | 2480 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Easy buildings | Sanctuary of Poseidon jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Easy buildings | Sanctuary of Poseidon appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Easy buildings | Sanctuary of Poseidon step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Easy buildings | Sanctuary of Poseidon change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Easy buildings | Sanctuary of Poseidon reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Easy buildings | Sanctuary of Poseidon fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Easy buildings | Sanctuary of Poseidon damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Easy buildings | Sanctuary of Apollo cost | 920 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Easy buildings | Sanctuary of Apollo jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Easy buildings | Sanctuary of Apollo appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Easy buildings | Sanctuary of Apollo step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Easy buildings | Sanctuary of Apollo change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Easy buildings | Sanctuary of Apollo reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Easy buildings | Sanctuary of Apollo fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Easy buildings | Sanctuary of Apollo damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Easy buildings | Sanctuary of Artemis cost | 1520 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Easy buildings | Sanctuary of Artemis jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Easy buildings | Sanctuary of Artemis appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Easy buildings | Sanctuary of Artemis step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Easy buildings | Sanctuary of Artemis change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Easy buildings | Sanctuary of Artemis reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Easy buildings | Sanctuary of Artemis fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Easy buildings | Sanctuary of Artemis damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Easy buildings | Sanctuary of Ares cost | 960 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Easy buildings | Sanctuary of Ares jobs | 50 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Easy buildings | Sanctuary of Ares appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Easy buildings | Sanctuary of Ares step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Easy buildings | Sanctuary of Ares change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Easy buildings | Sanctuary of Ares reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Easy buildings | Sanctuary of Ares fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Easy buildings | Sanctuary of Ares damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Easy buildings | Sanctuary of Aphrodite cost | 720 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Easy buildings | Sanctuary of Aphrodite jobs | 50 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Easy buildings | Sanctuary of Aphrodite appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Easy buildings | Sanctuary of Aphrodite step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Easy buildings | Sanctuary of Aphrodite change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Easy buildings | Sanctuary of Aphrodite reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Easy buildings | Sanctuary of Aphrodite fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Easy buildings | Sanctuary of Aphrodite damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Easy buildings | Sanctuary of Hermes cost | 640 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hermes jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hermes appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hermes step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hermes change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hermes reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hermes fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hermes damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Easy buildings | Sanctuary of Athena cost | 2160 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Easy buildings | Sanctuary of Athena jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Easy buildings | Sanctuary of Athena appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Easy buildings | Sanctuary of Athena step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Easy buildings | Sanctuary of Athena change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Easy buildings | Sanctuary of Athena reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Easy buildings | Sanctuary of Athena fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Easy buildings | Sanctuary of Athena damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Easy buildings | Sanctuary of Hephaestus cost | 760 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Hephaestus jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Hephaestus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Hephaestus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Hephaestus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Hephaestus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Hephaestus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Hephaestus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Dionysus cost | 400 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Dionysus jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Dionysus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Dionysus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Dionysus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Dionysus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Dionysus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Dionysus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Easy buildings | Sanctuary of Hades cost | 1320 drachmas | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hades jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hades appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hades step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hades change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hades reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hades fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Easy buildings | Sanctuary of Hades damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Easy.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Normal buildings | Road cost | 3 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ROAD; loader 0x568d40 |
| Normal buildings | Road jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ROAD; loader 0x568d40 |
| Normal buildings | Road appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ROAD; loader 0x568d40 |
| Normal buildings | Road step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ROAD; loader 0x568d40 |
| Normal buildings | Road change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ROAD; loader 0x568d40 |
| Normal buildings | Road reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ROAD; loader 0x568d40 |
| Normal buildings | Road fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ROAD; loader 0x568d40 |
| Normal buildings | Road damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ROAD; loader 0x568d40 |
| construction | Road footprint | 1 × 1 tiles | estimated |
| Normal buildings | Common housing cost | 20 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Normal buildings | Common housing jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Normal buildings | Common housing appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Normal buildings | Common housing step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Normal buildings | Common housing change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Normal buildings | Common housing reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Normal buildings | Common housing fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Normal buildings | Common housing damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| construction | Common housing footprint | 2 × 2 tiles | estimated |
| Normal buildings | Fountain cost | 35 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Normal buildings | Fountain jobs | 4 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Normal buildings | Fountain appeal | 4 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Normal buildings | Fountain step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Normal buildings | Fountain change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Normal buildings | Fountain reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Normal buildings | Fountain fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Normal buildings | Fountain damage | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| construction | Fountain footprint | 2 × 2 tiles | estimated |
| Normal buildings | Maintenance office cost | 20 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Normal buildings | Maintenance office jobs | 5 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Normal buildings | Maintenance office appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Normal buildings | Maintenance office step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Normal buildings | Maintenance office change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Normal buildings | Maintenance office reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Normal buildings | Maintenance office fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Normal buildings | Maintenance office damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| construction | Maintenance office footprint | 2 × 2 tiles | estimated |
| Normal buildings | Roadblock cost | 4 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Normal buildings | Roadblock jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Normal buildings | Roadblock appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Normal buildings | Roadblock step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Normal buildings | Roadblock change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Normal buildings | Roadblock reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Normal buildings | Roadblock fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Normal buildings | Roadblock damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| construction | Roadblock footprint | 1 × 1 tiles | estimated |
| Normal buildings | Avenue cost | 20 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AVENUE; loader 0x568d40 |
| Normal buildings | Avenue jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AVENUE; loader 0x568d40 |
| Normal buildings | Avenue appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AVENUE; loader 0x568d40 |
| Normal buildings | Avenue step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AVENUE; loader 0x568d40 |
| Normal buildings | Avenue change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AVENUE; loader 0x568d40 |
| Normal buildings | Avenue reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AVENUE; loader 0x568d40 |
| Normal buildings | Avenue fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AVENUE; loader 0x568d40 |
| Normal buildings | Avenue damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AVENUE; loader 0x568d40 |
| construction | Avenue footprint | 1 × 1 tiles | estimated |
| Normal buildings | Gardens cost | 12 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GARDENS; loader 0x568d40 |
| Normal buildings | Gardens jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GARDENS; loader 0x568d40 |
| Normal buildings | Gardens appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GARDENS; loader 0x568d40 |
| Normal buildings | Gardens step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GARDENS; loader 0x568d40 |
| Normal buildings | Gardens change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GARDENS; loader 0x568d40 |
| Normal buildings | Gardens reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GARDENS; loader 0x568d40 |
| Normal buildings | Gardens fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GARDENS; loader 0x568d40 |
| Normal buildings | Gardens damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GARDENS; loader 0x568d40 |
| construction | Gardens footprint | 1 × 1 tiles | estimated |
| Normal buildings | Clear land cost | 2 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DIG; loader 0x568d40 |
| Normal buildings | Clear land jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DIG; loader 0x568d40 |
| Normal buildings | Clear land appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DIG; loader 0x568d40 |
| Normal buildings | Clear land step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DIG; loader 0x568d40 |
| Normal buildings | Clear land change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DIG; loader 0x568d40 |
| Normal buildings | Clear land reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DIG; loader 0x568d40 |
| Normal buildings | Clear land fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DIG; loader 0x568d40 |
| Normal buildings | Clear land damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DIG; loader 0x568d40 |
| construction | Clear land footprint | 1 × 1 tiles | estimated |
| Normal buildings | Wheat farm cost | 45 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Normal buildings | Wheat farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Normal buildings | Wheat farm appeal | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Normal buildings | Wheat farm step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Normal buildings | Wheat farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Normal buildings | Wheat farm reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Normal buildings | Wheat farm fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Normal buildings | Wheat farm damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| construction | Wheat farm footprint | 3 × 3 tiles | estimated |
| Normal buildings | Onion farm cost | 45 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Normal buildings | Onion farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Normal buildings | Onion farm appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Normal buildings | Onion farm step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Normal buildings | Onion farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Normal buildings | Onion farm reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Normal buildings | Onion farm fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Normal buildings | Onion farm damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ONION_FARM; loader 0x568d40 |
| construction | Onion farm footprint | 3 × 3 tiles | estimated |
| Normal buildings | Carrot farm cost | 45 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Normal buildings | Carrot farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Normal buildings | Carrot farm appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Normal buildings | Carrot farm step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Normal buildings | Carrot farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Normal buildings | Carrot farm reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Normal buildings | Carrot farm fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Normal buildings | Carrot farm damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| construction | Carrot farm footprint | 3 × 3 tiles | estimated |
| Normal buildings | Granary cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRANARY; loader 0x568d40 |
| Normal buildings | Granary jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRANARY; loader 0x568d40 |
| Normal buildings | Granary appeal | -12 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRANARY; loader 0x568d40 |
| Normal buildings | Granary step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRANARY; loader 0x568d40 |
| Normal buildings | Granary change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRANARY; loader 0x568d40 |
| Normal buildings | Granary reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRANARY; loader 0x568d40 |
| Normal buildings | Granary fire | 16 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRANARY; loader 0x568d40 |
| Normal buildings | Granary damage | 16 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRANARY; loader 0x568d40 |
| construction | Granary footprint | 3 × 3 tiles | estimated |
| Normal buildings | Common agora cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Normal buildings | Common agora jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Normal buildings | Common agora appeal | 12 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Normal buildings | Common agora step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Normal buildings | Common agora change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Normal buildings | Common agora reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Normal buildings | Common agora fire | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Normal buildings | Common agora damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| construction | Common agora footprint | 3 × 3 tiles | estimated |
| Normal buildings | Fishing wharf cost | 65 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Normal buildings | Fishing wharf jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Normal buildings | Fishing wharf appeal | -15 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Normal buildings | Fishing wharf step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Normal buildings | Fishing wharf change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Normal buildings | Fishing wharf reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Normal buildings | Fishing wharf fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Normal buildings | Fishing wharf damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| construction | Fishing wharf footprint | 2 × 2 tiles | estimated |
| Normal buildings | Carding shed cost | 35 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Normal buildings | Carding shed jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Normal buildings | Carding shed appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Normal buildings | Carding shed step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Normal buildings | Carding shed change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Normal buildings | Carding shed reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Normal buildings | Carding shed fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Normal buildings | Carding shed damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| construction | Carding shed footprint | 2 × 2 tiles | estimated |
| Normal buildings | Sheep pasture cost | 8 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP; loader 0x568d40 |
| Normal buildings | Sheep pasture jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP; loader 0x568d40 |
| Normal buildings | Sheep pasture appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP; loader 0x568d40 |
| Normal buildings | Sheep pasture step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP; loader 0x568d40 |
| Normal buildings | Sheep pasture change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP; loader 0x568d40 |
| Normal buildings | Sheep pasture reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP; loader 0x568d40 |
| Normal buildings | Sheep pasture fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP; loader 0x568d40 |
| Normal buildings | Sheep pasture damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SHEEP; loader 0x568d40 |
| construction | Sheep pasture footprint | 1 × 1 tiles | estimated |
| Normal buildings | Olive grove cost | 6 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Normal buildings | Olive grove jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Normal buildings | Olive grove appeal | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Normal buildings | Olive grove step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Normal buildings | Olive grove change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Normal buildings | Olive grove reach | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Normal buildings | Olive grove fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Normal buildings | Olive grove damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| construction | Olive grove footprint | 1 × 1 tiles | estimated |
| Normal buildings | Growers’ lodge cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Normal buildings | Growers’ lodge jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Normal buildings | Growers’ lodge appeal | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Normal buildings | Growers’ lodge step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Normal buildings | Growers’ lodge change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Normal buildings | Growers’ lodge reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Normal buildings | Growers’ lodge fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Normal buildings | Growers’ lodge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| construction | Growers’ lodge footprint | 2 × 2 tiles | estimated |
| Normal buildings | Olive press cost | 90 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Normal buildings | Olive press jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Normal buildings | Olive press appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Normal buildings | Olive press step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Normal buildings | Olive press change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Normal buildings | Olive press reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Normal buildings | Olive press fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Normal buildings | Olive press damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| construction | Olive press footprint | 2 × 2 tiles | estimated |
| Normal buildings | Storehouse cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Normal buildings | Storehouse jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Normal buildings | Storehouse appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Normal buildings | Storehouse step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Normal buildings | Storehouse change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Normal buildings | Storehouse reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Normal buildings | Storehouse fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Normal buildings | Storehouse damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| construction | Storehouse footprint | 3 × 3 tiles | estimated |
| Normal buildings | Trading post cost | 200 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Normal buildings | Trading post jobs | 24 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Normal buildings | Trading post appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Normal buildings | Trading post step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Normal buildings | Trading post change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Normal buildings | Trading post reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Normal buildings | Trading post fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Normal buildings | Trading post damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TRADING_POST; loader 0x568d40 |
| construction | Trading post footprint | 3 × 3 tiles | estimated |
| Normal buildings | Tax office cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Normal buildings | Tax office jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Normal buildings | Tax office appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Normal buildings | Tax office step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Normal buildings | Tax office change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Normal buildings | Tax office reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Normal buildings | Tax office fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Normal buildings | Tax office damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| construction | Tax office footprint | 2 × 2 tiles | estimated |
| Normal buildings | Timber mill cost | 75 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Normal buildings | Timber mill jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Normal buildings | Timber mill appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Normal buildings | Timber mill step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Normal buildings | Timber mill change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Normal buildings | Timber mill reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Normal buildings | Timber mill fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Normal buildings | Timber mill damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| construction | Timber mill footprint | 2 × 2 tiles | estimated |
| Normal buildings | Marble quarry cost | 150 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Normal buildings | Marble quarry jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Normal buildings | Marble quarry appeal | -6 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Normal buildings | Marble quarry step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Normal buildings | Marble quarry change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Normal buildings | Marble quarry reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Normal buildings | Marble quarry fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Normal buildings | Marble quarry damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| construction | Marble quarry footprint | 2 × 2 tiles | estimated |
| Normal buildings | College cost | 65 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_COLLEGE; loader 0x568d40 |
| Normal buildings | College jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_COLLEGE; loader 0x568d40 |
| Normal buildings | College appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_COLLEGE; loader 0x568d40 |
| Normal buildings | College step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_COLLEGE; loader 0x568d40 |
| Normal buildings | College change | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_COLLEGE; loader 0x568d40 |
| Normal buildings | College reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_COLLEGE; loader 0x568d40 |
| Normal buildings | College fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_COLLEGE; loader 0x568d40 |
| Normal buildings | College damage | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_COLLEGE; loader 0x568d40 |
| construction | College footprint | 3 × 3 tiles | estimated |
| Normal buildings | Podium cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PODIUM; loader 0x568d40 |
| Normal buildings | Podium jobs | 4 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PODIUM; loader 0x568d40 |
| Normal buildings | Podium appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PODIUM; loader 0x568d40 |
| Normal buildings | Podium step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PODIUM; loader 0x568d40 |
| Normal buildings | Podium change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PODIUM; loader 0x568d40 |
| Normal buildings | Podium reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PODIUM; loader 0x568d40 |
| Normal buildings | Podium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PODIUM; loader 0x568d40 |
| Normal buildings | Podium damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PODIUM; loader 0x568d40 |
| construction | Podium footprint | 2 × 2 tiles | estimated |
| Normal buildings | Infirmary cost | 70 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Normal buildings | Infirmary jobs | 11 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Normal buildings | Infirmary appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Normal buildings | Infirmary step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Normal buildings | Infirmary change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Normal buildings | Infirmary reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Normal buildings | Infirmary fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Normal buildings | Infirmary damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_INFIRMARY; loader 0x568d40 |
| construction | Infirmary footprint | 2 × 2 tiles | estimated |
| Normal buildings | Sanctuary of Demeter cost | 840 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Normal buildings | Sanctuary of Demeter jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Normal buildings | Sanctuary of Demeter appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Normal buildings | Sanctuary of Demeter step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Normal buildings | Sanctuary of Demeter change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Normal buildings | Sanctuary of Demeter reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Normal buildings | Sanctuary of Demeter fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Normal buildings | Sanctuary of Demeter damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| construction | Sanctuary of Demeter footprint | 12 × 18 tiles | Model/Sanctuary_DEMETER.txt tile coordinates |
| Normal buildings | Palace cost | 250 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PALACE; loader 0x568d40 |
| Normal buildings | Palace jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PALACE; loader 0x568d40 |
| Normal buildings | Palace appeal | 18 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PALACE; loader 0x568d40 |
| Normal buildings | Palace step | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PALACE; loader 0x568d40 |
| Normal buildings | Palace change | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PALACE; loader 0x568d40 |
| Normal buildings | Palace reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PALACE; loader 0x568d40 |
| Normal buildings | Palace fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PALACE; loader 0x568d40 |
| Normal buildings | Palace damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_PALACE; loader 0x568d40 |
| construction | Palace footprint | 6 × 9 tiles | Model/palace.txt tile coordinates |
| Normal buildings | Watchpost cost | 40 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Normal buildings | Watchpost jobs | 6 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Normal buildings | Watchpost appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Normal buildings | Watchpost step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Normal buildings | Watchpost change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Normal buildings | Watchpost reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Normal buildings | Watchpost fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Normal buildings | Watchpost damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GUARDPOST; loader 0x568d40 |
| construction | Watchpost footprint | 2 × 2 tiles | estimated |
| Normal buildings | City wall cost | 5 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WALL; loader 0x568d40 |
| Normal buildings | City wall jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WALL; loader 0x568d40 |
| Normal buildings | City wall appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WALL; loader 0x568d40 |
| Normal buildings | City wall step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WALL; loader 0x568d40 |
| Normal buildings | City wall change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WALL; loader 0x568d40 |
| Normal buildings | City wall reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WALL; loader 0x568d40 |
| Normal buildings | City wall fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WALL; loader 0x568d40 |
| Normal buildings | City wall damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WALL; loader 0x568d40 |
| construction | City wall footprint | 1 × 1 tiles | estimated |
| Normal buildings | Defense tower cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TOWER; loader 0x568d40 |
| Normal buildings | Defense tower jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TOWER; loader 0x568d40 |
| Normal buildings | Defense tower appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TOWER; loader 0x568d40 |
| Normal buildings | Defense tower step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TOWER; loader 0x568d40 |
| Normal buildings | Defense tower change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TOWER; loader 0x568d40 |
| Normal buildings | Defense tower reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TOWER; loader 0x568d40 |
| Normal buildings | Defense tower fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TOWER; loader 0x568d40 |
| Normal buildings | Defense tower damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_TOWER; loader 0x568d40 |
| construction | Defense tower footprint | 2 × 2 tiles | estimated |
| Normal buildings | Armory cost | 85 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ARMORY; loader 0x568d40 |
| Normal buildings | Armory jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ARMORY; loader 0x568d40 |
| Normal buildings | Armory appeal | -8 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ARMORY; loader 0x568d40 |
| Normal buildings | Armory step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ARMORY; loader 0x568d40 |
| Normal buildings | Armory change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ARMORY; loader 0x568d40 |
| Normal buildings | Armory reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ARMORY; loader 0x568d40 |
| Normal buildings | Armory fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ARMORY; loader 0x568d40 |
| Normal buildings | Armory damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ARMORY; loader 0x568d40 |
| construction | Armory footprint | 2 × 2 tiles | estimated |
| Normal buildings | Foundry cost | 120 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Normal buildings | Foundry jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Normal buildings | Foundry appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Normal buildings | Foundry step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Normal buildings | Foundry change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Normal buildings | Foundry reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Normal buildings | Foundry fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Normal buildings | Foundry damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_FOUNDRY; loader 0x568d40 |
| construction | Foundry footprint | 2 × 2 tiles | estimated |
| Normal buildings | Bridge cost | 15 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Normal buildings | Bridge jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Normal buildings | Bridge appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Normal buildings | Bridge step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Normal buildings | Bridge change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Normal buildings | Bridge reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Normal buildings | Bridge fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Normal buildings | Bridge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| construction | Bridge footprint | 1 × 1 tiles | estimated |
| Normal buildings | Elite housing cost | 200 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Normal buildings | Elite housing jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Normal buildings | Elite housing appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Normal buildings | Elite housing step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Normal buildings | Elite housing change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Normal buildings | Elite housing reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Normal buildings | Elite housing fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Normal buildings | Elite housing damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| construction | Elite housing footprint | 4 × 4 tiles | estimated |
| Normal buildings | Dairy cost | 35 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Normal buildings | Dairy jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Normal buildings | Dairy appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Normal buildings | Dairy step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Normal buildings | Dairy change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Normal buildings | Dairy reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Normal buildings | Dairy fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Normal buildings | Dairy damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| construction | Dairy footprint | 2 × 2 tiles | estimated |
| Normal buildings | Goat pasture cost | 8 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT; loader 0x568d40 |
| Normal buildings | Goat pasture jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT; loader 0x568d40 |
| Normal buildings | Goat pasture appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT; loader 0x568d40 |
| Normal buildings | Goat pasture step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT; loader 0x568d40 |
| Normal buildings | Goat pasture change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT; loader 0x568d40 |
| Normal buildings | Goat pasture reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT; loader 0x568d40 |
| Normal buildings | Goat pasture fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT; loader 0x568d40 |
| Normal buildings | Goat pasture damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GOAT; loader 0x568d40 |
| construction | Goat pasture footprint | 1 × 1 tiles | estimated |
| Normal buildings | Hunting lodge cost | 40 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Normal buildings | Hunting lodge jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Normal buildings | Hunting lodge appeal | -6 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Normal buildings | Hunting lodge step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Normal buildings | Hunting lodge change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Normal buildings | Hunting lodge reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Normal buildings | Hunting lodge fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Normal buildings | Hunting lodge damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| construction | Hunting lodge footprint | 2 × 2 tiles | estimated |
| Normal buildings | Urchin quay cost | 65 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Normal buildings | Urchin quay jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Normal buildings | Urchin quay appeal | -15 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Normal buildings | Urchin quay step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Normal buildings | Urchin quay change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Normal buildings | Urchin quay reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Normal buildings | Urchin quay fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Normal buildings | Urchin quay damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| construction | Urchin quay footprint | 2 × 2 tiles | estimated |
| Normal buildings | Grapevines cost | 6 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Normal buildings | Grapevines jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Normal buildings | Grapevines appeal | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Normal buildings | Grapevines step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Normal buildings | Grapevines change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Normal buildings | Grapevines reach | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Normal buildings | Grapevines fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Normal buildings | Grapevines damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| construction | Grapevines footprint | 1 × 1 tiles | estimated |
| Normal buildings | Winery cost | 90 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WINERY; loader 0x568d40 |
| Normal buildings | Winery jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WINERY; loader 0x568d40 |
| Normal buildings | Winery appeal | 4 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WINERY; loader 0x568d40 |
| Normal buildings | Winery step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WINERY; loader 0x568d40 |
| Normal buildings | Winery change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WINERY; loader 0x568d40 |
| Normal buildings | Winery reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WINERY; loader 0x568d40 |
| Normal buildings | Winery fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WINERY; loader 0x568d40 |
| Normal buildings | Winery damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WINERY; loader 0x568d40 |
| construction | Winery footprint | 2 × 2 tiles | estimated |
| Normal buildings | Sculpture studio cost | 200 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Normal buildings | Sculpture studio jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Normal buildings | Sculpture studio appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Normal buildings | Sculpture studio step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Normal buildings | Sculpture studio change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Normal buildings | Sculpture studio reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Normal buildings | Sculpture studio fire | 2 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Normal buildings | Sculpture studio damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| construction | Sculpture studio footprint | 3 × 3 tiles | estimated |
| Normal buildings | Mint cost | 200 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MINT; loader 0x568d40 |
| Normal buildings | Mint jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MINT; loader 0x568d40 |
| Normal buildings | Mint appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MINT; loader 0x568d40 |
| Normal buildings | Mint step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MINT; loader 0x568d40 |
| Normal buildings | Mint change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MINT; loader 0x568d40 |
| Normal buildings | Mint reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MINT; loader 0x568d40 |
| Normal buildings | Mint fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MINT; loader 0x568d40 |
| Normal buildings | Mint damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_MINT; loader 0x568d40 |
| construction | Mint footprint | 2 × 2 tiles | estimated |
| Normal buildings | Theater cost | 120 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_THEATRE; loader 0x568d40 |
| Normal buildings | Theater jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_THEATRE; loader 0x568d40 |
| Normal buildings | Theater appeal | 6 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_THEATRE; loader 0x568d40 |
| Normal buildings | Theater step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_THEATRE; loader 0x568d40 |
| Normal buildings | Theater change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_THEATRE; loader 0x568d40 |
| Normal buildings | Theater reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_THEATRE; loader 0x568d40 |
| Normal buildings | Theater fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_THEATRE; loader 0x568d40 |
| Normal buildings | Theater damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_THEATRE; loader 0x568d40 |
| construction | Theater footprint | 4 × 4 tiles | estimated |
| Normal buildings | Drama school cost | 35 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Normal buildings | Drama school jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Normal buildings | Drama school appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Normal buildings | Drama school step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Normal buildings | Drama school change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Normal buildings | Drama school reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Normal buildings | Drama school fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Normal buildings | Drama school damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| construction | Drama school footprint | 2 × 2 tiles | estimated |
| Normal buildings | Stadium cost | 400 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STADIUM; loader 0x568d40 |
| Normal buildings | Stadium jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STADIUM; loader 0x568d40 |
| Normal buildings | Stadium appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STADIUM; loader 0x568d40 |
| Normal buildings | Stadium step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STADIUM; loader 0x568d40 |
| Normal buildings | Stadium change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STADIUM; loader 0x568d40 |
| Normal buildings | Stadium reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STADIUM; loader 0x568d40 |
| Normal buildings | Stadium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STADIUM; loader 0x568d40 |
| Normal buildings | Stadium damage | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_STADIUM; loader 0x568d40 |
| construction | Stadium footprint | 5 × 4 tiles | estimated |
| Normal buildings | Gymnasium cost | 75 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Normal buildings | Gymnasium jobs | 7 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Normal buildings | Gymnasium appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Normal buildings | Gymnasium step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Normal buildings | Gymnasium change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Normal buildings | Gymnasium reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Normal buildings | Gymnasium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Normal buildings | Gymnasium damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| construction | Gymnasium footprint | 3 × 3 tiles | estimated |
| Normal buildings | Hero’s hall cost | 0 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Normal buildings | Hero’s hall jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Normal buildings | Hero’s hall appeal | 15 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Normal buildings | Hero’s hall step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Normal buildings | Hero’s hall change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Normal buildings | Hero’s hall reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Normal buildings | Hero’s hall fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Normal buildings | Hero’s hall damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| construction | Hero’s hall footprint | 4 × 4 tiles | estimated |
| Normal buildings | Horse ranch cost | 200 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Normal buildings | Horse ranch jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Normal buildings | Horse ranch appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Normal buildings | Horse ranch step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Normal buildings | Horse ranch change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Normal buildings | Horse ranch reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Normal buildings | Horse ranch fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Normal buildings | Horse ranch damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| construction | Horse ranch footprint | 3 × 3 tiles | estimated |
| Normal buildings | Trireme wharf cost | 150 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Normal buildings | Trireme wharf jobs | 100 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Normal buildings | Trireme wharf appeal | -12 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Normal buildings | Trireme wharf step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Normal buildings | Trireme wharf change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Normal buildings | Trireme wharf reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Normal buildings | Trireme wharf fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Normal buildings | Trireme wharf damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| construction | Trireme wharf footprint | 3 × 3 tiles | estimated |
| Normal buildings | Sanctuary of Zeus cost | 2920 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Zeus jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Zeus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Zeus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Zeus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Zeus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Zeus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Zeus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| construction | Sanctuary of Zeus footprint | 16 × 24 tiles | Model/Sanctuary_ZEUS.txt tile coordinates |
| Normal buildings | Sanctuary of Poseidon cost | 2480 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Normal buildings | Sanctuary of Poseidon jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Normal buildings | Sanctuary of Poseidon appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Normal buildings | Sanctuary of Poseidon step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Normal buildings | Sanctuary of Poseidon change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Normal buildings | Sanctuary of Poseidon reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Normal buildings | Sanctuary of Poseidon fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Normal buildings | Sanctuary of Poseidon damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| construction | Sanctuary of Poseidon footprint | 14 × 21 tiles | Model/Sanctuary_POSEIDON.txt tile coordinates |
| Normal buildings | Sanctuary of Apollo cost | 920 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Normal buildings | Sanctuary of Apollo jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Normal buildings | Sanctuary of Apollo appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Normal buildings | Sanctuary of Apollo step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Normal buildings | Sanctuary of Apollo change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Normal buildings | Sanctuary of Apollo reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Normal buildings | Sanctuary of Apollo fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Normal buildings | Sanctuary of Apollo damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| construction | Sanctuary of Apollo footprint | 10 × 16 tiles | Model/Sanctuary_APOLLO.txt tile coordinates |
| Normal buildings | Sanctuary of Artemis cost | 1520 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Normal buildings | Sanctuary of Artemis jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Normal buildings | Sanctuary of Artemis appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Normal buildings | Sanctuary of Artemis step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Normal buildings | Sanctuary of Artemis change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Normal buildings | Sanctuary of Artemis reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Normal buildings | Sanctuary of Artemis fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Normal buildings | Sanctuary of Artemis damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| construction | Sanctuary of Artemis footprint | 10 × 16 tiles | Model/Sanctuary_ARTEMIS.txt tile coordinates |
| Normal buildings | Sanctuary of Ares cost | 960 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Normal buildings | Sanctuary of Ares jobs | 50 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Normal buildings | Sanctuary of Ares appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Normal buildings | Sanctuary of Ares step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Normal buildings | Sanctuary of Ares change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Normal buildings | Sanctuary of Ares reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Normal buildings | Sanctuary of Ares fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Normal buildings | Sanctuary of Ares damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| construction | Sanctuary of Ares footprint | 8 × 13 tiles | Model/Sanctuary_ARES.txt tile coordinates |
| Normal buildings | Sanctuary of Aphrodite cost | 720 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Normal buildings | Sanctuary of Aphrodite jobs | 50 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Normal buildings | Sanctuary of Aphrodite appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Normal buildings | Sanctuary of Aphrodite step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Normal buildings | Sanctuary of Aphrodite change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Normal buildings | Sanctuary of Aphrodite reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Normal buildings | Sanctuary of Aphrodite fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Normal buildings | Sanctuary of Aphrodite damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| construction | Sanctuary of Aphrodite footprint | 6 × 14 tiles | Model/Sanctuary_APHRODITE.txt tile coordinates |
| Normal buildings | Sanctuary of Hermes cost | 640 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hermes jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hermes appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hermes step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hermes change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hermes reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hermes fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hermes damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| construction | Sanctuary of Hermes footprint | 6 × 12 tiles | Model/Sanctuary_HERMES.txt tile coordinates |
| Normal buildings | Sanctuary of Athena cost | 2160 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Normal buildings | Sanctuary of Athena jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Normal buildings | Sanctuary of Athena appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Normal buildings | Sanctuary of Athena step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Normal buildings | Sanctuary of Athena change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Normal buildings | Sanctuary of Athena reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Normal buildings | Sanctuary of Athena fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Normal buildings | Sanctuary of Athena damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| construction | Sanctuary of Athena footprint | 12 × 16 tiles | Model/Sanctuary_ATHENA.txt tile coordinates |
| Normal buildings | Sanctuary of Hephaestus cost | 760 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Hephaestus jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Hephaestus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Hephaestus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Hephaestus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Hephaestus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Hephaestus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Hephaestus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| construction | Sanctuary of Hephaestus footprint | 8 × 13 tiles | Model/Sanctuary_HEPHAISTOS.txt tile coordinates |
| Normal buildings | Sanctuary of Dionysus cost | 400 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Dionysus jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Dionysus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Dionysus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Dionysus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Dionysus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Dionysus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Normal buildings | Sanctuary of Dionysus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| construction | Sanctuary of Dionysus footprint | 6 × 10 tiles | Model/Sanctuary_DIONYSUS.txt tile coordinates |
| Normal buildings | Sanctuary of Hades cost | 1320 drachmas | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hades jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hades appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hades step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hades change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hades reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hades fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Normal buildings | Sanctuary of Hades damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Normal.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| construction | Sanctuary of Hades footprint | 14 × 21 tiles | Model/Sanctuary_HADES.txt tile coordinates |
| Hard buildings | Road cost | 4 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ROAD; loader 0x568d40 |
| Hard buildings | Road jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ROAD; loader 0x568d40 |
| Hard buildings | Road appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ROAD; loader 0x568d40 |
| Hard buildings | Road step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ROAD; loader 0x568d40 |
| Hard buildings | Road change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ROAD; loader 0x568d40 |
| Hard buildings | Road reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ROAD; loader 0x568d40 |
| Hard buildings | Road fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ROAD; loader 0x568d40 |
| Hard buildings | Road damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ROAD; loader 0x568d40 |
| Hard buildings | Common housing cost | 25 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Hard buildings | Common housing jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Hard buildings | Common housing appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Hard buildings | Common housing step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Hard buildings | Common housing change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Hard buildings | Common housing reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Hard buildings | Common housing fire | 18 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Hard buildings | Common housing damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Hard buildings | Fountain cost | 42 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Hard buildings | Fountain jobs | 4 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Hard buildings | Fountain appeal | 4 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Hard buildings | Fountain step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Hard buildings | Fountain change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Hard buildings | Fountain reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Hard buildings | Fountain fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Hard buildings | Fountain damage | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Hard buildings | Maintenance office cost | 24 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Hard buildings | Maintenance office jobs | 5 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Hard buildings | Maintenance office appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Hard buildings | Maintenance office step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Hard buildings | Maintenance office change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Hard buildings | Maintenance office reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Hard buildings | Maintenance office fire | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Hard buildings | Maintenance office damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Hard buildings | Roadblock cost | 5 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Hard buildings | Roadblock jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Hard buildings | Roadblock appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Hard buildings | Roadblock step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Hard buildings | Roadblock change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Hard buildings | Roadblock reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Hard buildings | Roadblock fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Hard buildings | Roadblock damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Hard buildings | Avenue cost | 25 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AVENUE; loader 0x568d40 |
| Hard buildings | Avenue jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AVENUE; loader 0x568d40 |
| Hard buildings | Avenue appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AVENUE; loader 0x568d40 |
| Hard buildings | Avenue step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AVENUE; loader 0x568d40 |
| Hard buildings | Avenue change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AVENUE; loader 0x568d40 |
| Hard buildings | Avenue reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AVENUE; loader 0x568d40 |
| Hard buildings | Avenue fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AVENUE; loader 0x568d40 |
| Hard buildings | Avenue damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AVENUE; loader 0x568d40 |
| Hard buildings | Gardens cost | 15 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GARDENS; loader 0x568d40 |
| Hard buildings | Gardens jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GARDENS; loader 0x568d40 |
| Hard buildings | Gardens appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GARDENS; loader 0x568d40 |
| Hard buildings | Gardens step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GARDENS; loader 0x568d40 |
| Hard buildings | Gardens change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GARDENS; loader 0x568d40 |
| Hard buildings | Gardens reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GARDENS; loader 0x568d40 |
| Hard buildings | Gardens fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GARDENS; loader 0x568d40 |
| Hard buildings | Gardens damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GARDENS; loader 0x568d40 |
| Hard buildings | Clear land cost | 2 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DIG; loader 0x568d40 |
| Hard buildings | Clear land jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DIG; loader 0x568d40 |
| Hard buildings | Clear land appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DIG; loader 0x568d40 |
| Hard buildings | Clear land step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DIG; loader 0x568d40 |
| Hard buildings | Clear land change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DIG; loader 0x568d40 |
| Hard buildings | Clear land reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DIG; loader 0x568d40 |
| Hard buildings | Clear land fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DIG; loader 0x568d40 |
| Hard buildings | Clear land damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DIG; loader 0x568d40 |
| Hard buildings | Wheat farm cost | 55 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Hard buildings | Wheat farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Hard buildings | Wheat farm appeal | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Hard buildings | Wheat farm step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Hard buildings | Wheat farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Hard buildings | Wheat farm reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Hard buildings | Wheat farm fire | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Hard buildings | Wheat farm damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Hard buildings | Onion farm cost | 55 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Hard buildings | Onion farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Hard buildings | Onion farm appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Hard buildings | Onion farm step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Hard buildings | Onion farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Hard buildings | Onion farm reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Hard buildings | Onion farm fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Hard buildings | Onion farm damage | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Hard buildings | Carrot farm cost | 55 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Hard buildings | Carrot farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Hard buildings | Carrot farm appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Hard buildings | Carrot farm step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Hard buildings | Carrot farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Hard buildings | Carrot farm reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Hard buildings | Carrot farm fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Hard buildings | Carrot farm damage | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Hard buildings | Granary cost | 120 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRANARY; loader 0x568d40 |
| Hard buildings | Granary jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRANARY; loader 0x568d40 |
| Hard buildings | Granary appeal | -12 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRANARY; loader 0x568d40 |
| Hard buildings | Granary step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRANARY; loader 0x568d40 |
| Hard buildings | Granary change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRANARY; loader 0x568d40 |
| Hard buildings | Granary reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRANARY; loader 0x568d40 |
| Hard buildings | Granary fire | 16 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRANARY; loader 0x568d40 |
| Hard buildings | Granary damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRANARY; loader 0x568d40 |
| Hard buildings | Common agora cost | 60 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Hard buildings | Common agora jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Hard buildings | Common agora appeal | 12 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Hard buildings | Common agora step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Hard buildings | Common agora change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Hard buildings | Common agora reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Hard buildings | Common agora fire | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Hard buildings | Common agora damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Hard buildings | Fishing wharf cost | 76 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Hard buildings | Fishing wharf jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Hard buildings | Fishing wharf appeal | -15 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Hard buildings | Fishing wharf step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Hard buildings | Fishing wharf change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Hard buildings | Fishing wharf reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Hard buildings | Fishing wharf fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Hard buildings | Fishing wharf damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Hard buildings | Carding shed cost | 42 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Hard buildings | Carding shed jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Hard buildings | Carding shed appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Hard buildings | Carding shed step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Hard buildings | Carding shed change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Hard buildings | Carding shed reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Hard buildings | Carding shed fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Hard buildings | Carding shed damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Hard buildings | Sheep pasture cost | 10 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP; loader 0x568d40 |
| Hard buildings | Sheep pasture jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP; loader 0x568d40 |
| Hard buildings | Sheep pasture appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP; loader 0x568d40 |
| Hard buildings | Sheep pasture step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP; loader 0x568d40 |
| Hard buildings | Sheep pasture change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP; loader 0x568d40 |
| Hard buildings | Sheep pasture reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP; loader 0x568d40 |
| Hard buildings | Sheep pasture fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP; loader 0x568d40 |
| Hard buildings | Sheep pasture damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SHEEP; loader 0x568d40 |
| Hard buildings | Olive grove cost | 7 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Hard buildings | Olive grove jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Hard buildings | Olive grove appeal | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Hard buildings | Olive grove step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Hard buildings | Olive grove change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Hard buildings | Olive grove reach | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Hard buildings | Olive grove fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Hard buildings | Olive grove damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Hard buildings | Growers’ lodge cost | 63 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Hard buildings | Growers’ lodge jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Hard buildings | Growers’ lodge appeal | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Hard buildings | Growers’ lodge step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Hard buildings | Growers’ lodge change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Hard buildings | Growers’ lodge reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Hard buildings | Growers’ lodge fire | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Hard buildings | Growers’ lodge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Hard buildings | Olive press cost | 105 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Hard buildings | Olive press jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Hard buildings | Olive press appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Hard buildings | Olive press step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Hard buildings | Olive press change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Hard buildings | Olive press reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Hard buildings | Olive press fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Hard buildings | Olive press damage | 18 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Hard buildings | Storehouse cost | 60 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Hard buildings | Storehouse jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Hard buildings | Storehouse appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Hard buildings | Storehouse step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Hard buildings | Storehouse change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Hard buildings | Storehouse reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Hard buildings | Storehouse fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Hard buildings | Storehouse damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Hard buildings | Trading post cost | 240 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Hard buildings | Trading post jobs | 24 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Hard buildings | Trading post appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Hard buildings | Trading post step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Hard buildings | Trading post change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Hard buildings | Trading post reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Hard buildings | Trading post fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Hard buildings | Trading post damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Hard buildings | Tax office cost | 60 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Hard buildings | Tax office jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Hard buildings | Tax office appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Hard buildings | Tax office step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Hard buildings | Tax office change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Hard buildings | Tax office reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Hard buildings | Tax office fire | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Hard buildings | Tax office damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Hard buildings | Timber mill cost | 90 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Hard buildings | Timber mill jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Hard buildings | Timber mill appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Hard buildings | Timber mill step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Hard buildings | Timber mill change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Hard buildings | Timber mill reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Hard buildings | Timber mill fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Hard buildings | Timber mill damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Hard buildings | Marble quarry cost | 180 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Hard buildings | Marble quarry jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Hard buildings | Marble quarry appeal | -6 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Hard buildings | Marble quarry step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Hard buildings | Marble quarry change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Hard buildings | Marble quarry reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Hard buildings | Marble quarry fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Hard buildings | Marble quarry damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Hard buildings | College cost | 75 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_COLLEGE; loader 0x568d40 |
| Hard buildings | College jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_COLLEGE; loader 0x568d40 |
| Hard buildings | College appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_COLLEGE; loader 0x568d40 |
| Hard buildings | College step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_COLLEGE; loader 0x568d40 |
| Hard buildings | College change | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_COLLEGE; loader 0x568d40 |
| Hard buildings | College reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_COLLEGE; loader 0x568d40 |
| Hard buildings | College fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_COLLEGE; loader 0x568d40 |
| Hard buildings | College damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_COLLEGE; loader 0x568d40 |
| Hard buildings | Podium cost | 35 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PODIUM; loader 0x568d40 |
| Hard buildings | Podium jobs | 4 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PODIUM; loader 0x568d40 |
| Hard buildings | Podium appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PODIUM; loader 0x568d40 |
| Hard buildings | Podium step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PODIUM; loader 0x568d40 |
| Hard buildings | Podium change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PODIUM; loader 0x568d40 |
| Hard buildings | Podium reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PODIUM; loader 0x568d40 |
| Hard buildings | Podium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PODIUM; loader 0x568d40 |
| Hard buildings | Podium damage | 7 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PODIUM; loader 0x568d40 |
| Hard buildings | Infirmary cost | 85 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Hard buildings | Infirmary jobs | 11 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Hard buildings | Infirmary appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Hard buildings | Infirmary step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Hard buildings | Infirmary change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Hard buildings | Infirmary reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Hard buildings | Infirmary fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Hard buildings | Infirmary damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Hard buildings | Sanctuary of Demeter cost | 840 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Hard buildings | Sanctuary of Demeter jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Hard buildings | Sanctuary of Demeter appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Hard buildings | Sanctuary of Demeter step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Hard buildings | Sanctuary of Demeter change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Hard buildings | Sanctuary of Demeter reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Hard buildings | Sanctuary of Demeter fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Hard buildings | Sanctuary of Demeter damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Hard buildings | Palace cost | 300 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PALACE; loader 0x568d40 |
| Hard buildings | Palace jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PALACE; loader 0x568d40 |
| Hard buildings | Palace appeal | 18 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PALACE; loader 0x568d40 |
| Hard buildings | Palace step | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PALACE; loader 0x568d40 |
| Hard buildings | Palace change | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PALACE; loader 0x568d40 |
| Hard buildings | Palace reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PALACE; loader 0x568d40 |
| Hard buildings | Palace fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PALACE; loader 0x568d40 |
| Hard buildings | Palace damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_PALACE; loader 0x568d40 |
| Hard buildings | Watchpost cost | 48 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Hard buildings | Watchpost jobs | 6 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Hard buildings | Watchpost appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Hard buildings | Watchpost step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Hard buildings | Watchpost change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Hard buildings | Watchpost reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Hard buildings | Watchpost fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Hard buildings | Watchpost damage | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Hard buildings | City wall cost | 6 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WALL; loader 0x568d40 |
| Hard buildings | City wall jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WALL; loader 0x568d40 |
| Hard buildings | City wall appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WALL; loader 0x568d40 |
| Hard buildings | City wall step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WALL; loader 0x568d40 |
| Hard buildings | City wall change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WALL; loader 0x568d40 |
| Hard buildings | City wall reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WALL; loader 0x568d40 |
| Hard buildings | City wall fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WALL; loader 0x568d40 |
| Hard buildings | City wall damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WALL; loader 0x568d40 |
| Hard buildings | Defense tower cost | 120 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TOWER; loader 0x568d40 |
| Hard buildings | Defense tower jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TOWER; loader 0x568d40 |
| Hard buildings | Defense tower appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TOWER; loader 0x568d40 |
| Hard buildings | Defense tower step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TOWER; loader 0x568d40 |
| Hard buildings | Defense tower change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TOWER; loader 0x568d40 |
| Hard buildings | Defense tower reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TOWER; loader 0x568d40 |
| Hard buildings | Defense tower fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TOWER; loader 0x568d40 |
| Hard buildings | Defense tower damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_TOWER; loader 0x568d40 |
| Hard buildings | Armory cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ARMORY; loader 0x568d40 |
| Hard buildings | Armory jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ARMORY; loader 0x568d40 |
| Hard buildings | Armory appeal | -8 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ARMORY; loader 0x568d40 |
| Hard buildings | Armory step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ARMORY; loader 0x568d40 |
| Hard buildings | Armory change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ARMORY; loader 0x568d40 |
| Hard buildings | Armory reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ARMORY; loader 0x568d40 |
| Hard buildings | Armory fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ARMORY; loader 0x568d40 |
| Hard buildings | Armory damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ARMORY; loader 0x568d40 |
| Hard buildings | Foundry cost | 120 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Hard buildings | Foundry jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Hard buildings | Foundry appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Hard buildings | Foundry step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Hard buildings | Foundry change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Hard buildings | Foundry reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Hard buildings | Foundry fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Hard buildings | Foundry damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Hard buildings | Bridge cost | 16 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Hard buildings | Bridge jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Hard buildings | Bridge appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Hard buildings | Bridge step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Hard buildings | Bridge change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Hard buildings | Bridge reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Hard buildings | Bridge fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Hard buildings | Bridge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Hard buildings | Elite housing cost | 250 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Hard buildings | Elite housing jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Hard buildings | Elite housing appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Hard buildings | Elite housing step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Hard buildings | Elite housing change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Hard buildings | Elite housing reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Hard buildings | Elite housing fire | 18 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Hard buildings | Elite housing damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Hard buildings | Dairy cost | 42 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Hard buildings | Dairy jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Hard buildings | Dairy appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Hard buildings | Dairy step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Hard buildings | Dairy change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Hard buildings | Dairy reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Hard buildings | Dairy fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Hard buildings | Dairy damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Hard buildings | Goat pasture cost | 10 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT; loader 0x568d40 |
| Hard buildings | Goat pasture jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT; loader 0x568d40 |
| Hard buildings | Goat pasture appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT; loader 0x568d40 |
| Hard buildings | Goat pasture step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT; loader 0x568d40 |
| Hard buildings | Goat pasture change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT; loader 0x568d40 |
| Hard buildings | Goat pasture reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT; loader 0x568d40 |
| Hard buildings | Goat pasture fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT; loader 0x568d40 |
| Hard buildings | Goat pasture damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GOAT; loader 0x568d40 |
| Hard buildings | Hunting lodge cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Hard buildings | Hunting lodge jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Hard buildings | Hunting lodge appeal | -6 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Hard buildings | Hunting lodge step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Hard buildings | Hunting lodge change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Hard buildings | Hunting lodge reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Hard buildings | Hunting lodge fire | 18 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Hard buildings | Hunting lodge damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Hard buildings | Urchin quay cost | 76 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Hard buildings | Urchin quay jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Hard buildings | Urchin quay appeal | -15 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Hard buildings | Urchin quay step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Hard buildings | Urchin quay change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Hard buildings | Urchin quay reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Hard buildings | Urchin quay fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Hard buildings | Urchin quay damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Hard buildings | Grapevines cost | 7 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Hard buildings | Grapevines jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Hard buildings | Grapevines appeal | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Hard buildings | Grapevines step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Hard buildings | Grapevines change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Hard buildings | Grapevines reach | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Hard buildings | Grapevines fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Hard buildings | Grapevines damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Hard buildings | Winery cost | 105 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WINERY; loader 0x568d40 |
| Hard buildings | Winery jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WINERY; loader 0x568d40 |
| Hard buildings | Winery appeal | 4 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WINERY; loader 0x568d40 |
| Hard buildings | Winery step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WINERY; loader 0x568d40 |
| Hard buildings | Winery change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WINERY; loader 0x568d40 |
| Hard buildings | Winery reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WINERY; loader 0x568d40 |
| Hard buildings | Winery fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WINERY; loader 0x568d40 |
| Hard buildings | Winery damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WINERY; loader 0x568d40 |
| Hard buildings | Sculpture studio cost | 240 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Hard buildings | Sculpture studio jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Hard buildings | Sculpture studio appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Hard buildings | Sculpture studio step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Hard buildings | Sculpture studio change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Hard buildings | Sculpture studio reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Hard buildings | Sculpture studio fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Hard buildings | Sculpture studio damage | 22 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Hard buildings | Mint cost | 240 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MINT; loader 0x568d40 |
| Hard buildings | Mint jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MINT; loader 0x568d40 |
| Hard buildings | Mint appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MINT; loader 0x568d40 |
| Hard buildings | Mint step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MINT; loader 0x568d40 |
| Hard buildings | Mint change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MINT; loader 0x568d40 |
| Hard buildings | Mint reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MINT; loader 0x568d40 |
| Hard buildings | Mint fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MINT; loader 0x568d40 |
| Hard buildings | Mint damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_MINT; loader 0x568d40 |
| Hard buildings | Theater cost | 145 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_THEATRE; loader 0x568d40 |
| Hard buildings | Theater jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_THEATRE; loader 0x568d40 |
| Hard buildings | Theater appeal | 6 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_THEATRE; loader 0x568d40 |
| Hard buildings | Theater step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_THEATRE; loader 0x568d40 |
| Hard buildings | Theater change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_THEATRE; loader 0x568d40 |
| Hard buildings | Theater reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_THEATRE; loader 0x568d40 |
| Hard buildings | Theater fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_THEATRE; loader 0x568d40 |
| Hard buildings | Theater damage | 18 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_THEATRE; loader 0x568d40 |
| Hard buildings | Drama school cost | 42 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Hard buildings | Drama school jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Hard buildings | Drama school appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Hard buildings | Drama school step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Hard buildings | Drama school change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Hard buildings | Drama school reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Hard buildings | Drama school fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Hard buildings | Drama school damage | 18 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Hard buildings | Stadium cost | 500 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STADIUM; loader 0x568d40 |
| Hard buildings | Stadium jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STADIUM; loader 0x568d40 |
| Hard buildings | Stadium appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STADIUM; loader 0x568d40 |
| Hard buildings | Stadium step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STADIUM; loader 0x568d40 |
| Hard buildings | Stadium change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STADIUM; loader 0x568d40 |
| Hard buildings | Stadium reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STADIUM; loader 0x568d40 |
| Hard buildings | Stadium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STADIUM; loader 0x568d40 |
| Hard buildings | Stadium damage | 12 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_STADIUM; loader 0x568d40 |
| Hard buildings | Gymnasium cost | 90 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Hard buildings | Gymnasium jobs | 7 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Hard buildings | Gymnasium appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Hard buildings | Gymnasium step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Hard buildings | Gymnasium change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Hard buildings | Gymnasium reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Hard buildings | Gymnasium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Hard buildings | Gymnasium damage | 7 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Hard buildings | Hero’s hall cost | 0 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Hard buildings | Hero’s hall jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Hard buildings | Hero’s hall appeal | 15 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Hard buildings | Hero’s hall step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Hard buildings | Hero’s hall change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Hard buildings | Hero’s hall reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Hard buildings | Hero’s hall fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Hard buildings | Hero’s hall damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Hard buildings | Horse ranch cost | 240 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Hard buildings | Horse ranch jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Hard buildings | Horse ranch appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Hard buildings | Horse ranch step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Hard buildings | Horse ranch change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Hard buildings | Horse ranch reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Hard buildings | Horse ranch fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Hard buildings | Horse ranch damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Hard buildings | Trireme wharf cost | 200 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Hard buildings | Trireme wharf jobs | 100 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Hard buildings | Trireme wharf appeal | -12 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Hard buildings | Trireme wharf step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Hard buildings | Trireme wharf change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Hard buildings | Trireme wharf reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Hard buildings | Trireme wharf fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Hard buildings | Trireme wharf damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Hard buildings | Sanctuary of Zeus cost | 2920 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Zeus jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Zeus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Zeus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Zeus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Zeus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Zeus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Zeus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Poseidon cost | 2480 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Hard buildings | Sanctuary of Poseidon jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Hard buildings | Sanctuary of Poseidon appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Hard buildings | Sanctuary of Poseidon step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Hard buildings | Sanctuary of Poseidon change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Hard buildings | Sanctuary of Poseidon reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Hard buildings | Sanctuary of Poseidon fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Hard buildings | Sanctuary of Poseidon damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Hard buildings | Sanctuary of Apollo cost | 920 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Hard buildings | Sanctuary of Apollo jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Hard buildings | Sanctuary of Apollo appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Hard buildings | Sanctuary of Apollo step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Hard buildings | Sanctuary of Apollo change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Hard buildings | Sanctuary of Apollo reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Hard buildings | Sanctuary of Apollo fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Hard buildings | Sanctuary of Apollo damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Hard buildings | Sanctuary of Artemis cost | 1520 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Hard buildings | Sanctuary of Artemis jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Hard buildings | Sanctuary of Artemis appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Hard buildings | Sanctuary of Artemis step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Hard buildings | Sanctuary of Artemis change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Hard buildings | Sanctuary of Artemis reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Hard buildings | Sanctuary of Artemis fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Hard buildings | Sanctuary of Artemis damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Hard buildings | Sanctuary of Ares cost | 960 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Hard buildings | Sanctuary of Ares jobs | 50 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Hard buildings | Sanctuary of Ares appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Hard buildings | Sanctuary of Ares step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Hard buildings | Sanctuary of Ares change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Hard buildings | Sanctuary of Ares reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Hard buildings | Sanctuary of Ares fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Hard buildings | Sanctuary of Ares damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Hard buildings | Sanctuary of Aphrodite cost | 720 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Hard buildings | Sanctuary of Aphrodite jobs | 50 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Hard buildings | Sanctuary of Aphrodite appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Hard buildings | Sanctuary of Aphrodite step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Hard buildings | Sanctuary of Aphrodite change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Hard buildings | Sanctuary of Aphrodite reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Hard buildings | Sanctuary of Aphrodite fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Hard buildings | Sanctuary of Aphrodite damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Hard buildings | Sanctuary of Hermes cost | 640 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hermes jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hermes appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hermes step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hermes change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hermes reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hermes fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hermes damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Hard buildings | Sanctuary of Athena cost | 2160 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Hard buildings | Sanctuary of Athena jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Hard buildings | Sanctuary of Athena appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Hard buildings | Sanctuary of Athena step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Hard buildings | Sanctuary of Athena change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Hard buildings | Sanctuary of Athena reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Hard buildings | Sanctuary of Athena fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Hard buildings | Sanctuary of Athena damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Hard buildings | Sanctuary of Hephaestus cost | 760 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Hephaestus jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Hephaestus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Hephaestus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Hephaestus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Hephaestus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Hephaestus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Hephaestus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Dionysus cost | 400 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Dionysus jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Dionysus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Dionysus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Dionysus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Dionysus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Dionysus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Dionysus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Hard buildings | Sanctuary of Hades cost | 1320 drachmas | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hades jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hades appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hades step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hades change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hades reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hades fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Hard buildings | Sanctuary of Hades damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Hard.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Impossible buildings | Road cost | 5 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ROAD; loader 0x568d40 |
| Impossible buildings | Road jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ROAD; loader 0x568d40 |
| Impossible buildings | Road appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ROAD; loader 0x568d40 |
| Impossible buildings | Road step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ROAD; loader 0x568d40 |
| Impossible buildings | Road change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ROAD; loader 0x568d40 |
| Impossible buildings | Road reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ROAD; loader 0x568d40 |
| Impossible buildings | Road fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ROAD; loader 0x568d40 |
| Impossible buildings | Road damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ROAD; loader 0x568d40 |
| Impossible buildings | Common housing cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Impossible buildings | Common housing jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Impossible buildings | Common housing appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Impossible buildings | Common housing step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Impossible buildings | Common housing change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Impossible buildings | Common housing reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Impossible buildings | Common housing fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Impossible buildings | Common housing damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HOUSE1_HUT; loader 0x568d40 |
| Impossible buildings | Fountain cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Impossible buildings | Fountain jobs | 4 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Impossible buildings | Fountain appeal | 4 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Impossible buildings | Fountain step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Impossible buildings | Fountain change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Impossible buildings | Fountain reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Impossible buildings | Fountain fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Impossible buildings | Fountain damage | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNTAIN; loader 0x568d40 |
| Impossible buildings | Maintenance office cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Impossible buildings | Maintenance office jobs | 5 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Impossible buildings | Maintenance office appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Impossible buildings | Maintenance office step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Impossible buildings | Maintenance office change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Impossible buildings | Maintenance office reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Impossible buildings | Maintenance office fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Impossible buildings | Maintenance office damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SUPER_OFFICE; loader 0x568d40 |
| Impossible buildings | Roadblock cost | 10 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Impossible buildings | Roadblock jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Impossible buildings | Roadblock appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Impossible buildings | Roadblock step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Impossible buildings | Roadblock change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Impossible buildings | Roadblock reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Impossible buildings | Roadblock fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Impossible buildings | Roadblock damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_NO_ACCESS; loader 0x568d40 |
| Impossible buildings | Avenue cost | 30 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AVENUE; loader 0x568d40 |
| Impossible buildings | Avenue jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AVENUE; loader 0x568d40 |
| Impossible buildings | Avenue appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AVENUE; loader 0x568d40 |
| Impossible buildings | Avenue step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AVENUE; loader 0x568d40 |
| Impossible buildings | Avenue change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AVENUE; loader 0x568d40 |
| Impossible buildings | Avenue reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AVENUE; loader 0x568d40 |
| Impossible buildings | Avenue fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AVENUE; loader 0x568d40 |
| Impossible buildings | Avenue damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AVENUE; loader 0x568d40 |
| Impossible buildings | Gardens cost | 20 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GARDENS; loader 0x568d40 |
| Impossible buildings | Gardens jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GARDENS; loader 0x568d40 |
| Impossible buildings | Gardens appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GARDENS; loader 0x568d40 |
| Impossible buildings | Gardens step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GARDENS; loader 0x568d40 |
| Impossible buildings | Gardens change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GARDENS; loader 0x568d40 |
| Impossible buildings | Gardens reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GARDENS; loader 0x568d40 |
| Impossible buildings | Gardens fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GARDENS; loader 0x568d40 |
| Impossible buildings | Gardens damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GARDENS; loader 0x568d40 |
| Impossible buildings | Clear land cost | 3 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DIG; loader 0x568d40 |
| Impossible buildings | Clear land jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DIG; loader 0x568d40 |
| Impossible buildings | Clear land appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DIG; loader 0x568d40 |
| Impossible buildings | Clear land step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DIG; loader 0x568d40 |
| Impossible buildings | Clear land change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DIG; loader 0x568d40 |
| Impossible buildings | Clear land reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DIG; loader 0x568d40 |
| Impossible buildings | Clear land fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DIG; loader 0x568d40 |
| Impossible buildings | Clear land damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DIG; loader 0x568d40 |
| Impossible buildings | Wheat farm cost | 65 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Impossible buildings | Wheat farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Impossible buildings | Wheat farm appeal | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Impossible buildings | Wheat farm step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Impossible buildings | Wheat farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Impossible buildings | Wheat farm reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Impossible buildings | Wheat farm fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Impossible buildings | Wheat farm damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WHEAT_FARM; loader 0x568d40 |
| Impossible buildings | Onion farm cost | 65 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Impossible buildings | Onion farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Impossible buildings | Onion farm appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Impossible buildings | Onion farm step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Impossible buildings | Onion farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Impossible buildings | Onion farm reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Impossible buildings | Onion farm fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Impossible buildings | Onion farm damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ONION_FARM; loader 0x568d40 |
| Impossible buildings | Carrot farm cost | 65 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Impossible buildings | Carrot farm jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Impossible buildings | Carrot farm appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Impossible buildings | Carrot farm step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Impossible buildings | Carrot farm change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Impossible buildings | Carrot farm reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Impossible buildings | Carrot farm fire | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Impossible buildings | Carrot farm damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_CARROT_FARM; loader 0x568d40 |
| Impossible buildings | Granary cost | 150 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRANARY; loader 0x568d40 |
| Impossible buildings | Granary jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRANARY; loader 0x568d40 |
| Impossible buildings | Granary appeal | -12 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRANARY; loader 0x568d40 |
| Impossible buildings | Granary step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRANARY; loader 0x568d40 |
| Impossible buildings | Granary change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRANARY; loader 0x568d40 |
| Impossible buildings | Granary reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRANARY; loader 0x568d40 |
| Impossible buildings | Granary fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRANARY; loader 0x568d40 |
| Impossible buildings | Granary damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRANARY; loader 0x568d40 |
| Impossible buildings | Common agora cost | 75 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Impossible buildings | Common agora jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Impossible buildings | Common agora appeal | 12 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Impossible buildings | Common agora step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Impossible buildings | Common agora change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Impossible buildings | Common agora reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Impossible buildings | Common agora fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Impossible buildings | Common agora damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_AGORA_SMALL; loader 0x568d40 |
| Impossible buildings | Fishing wharf cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Impossible buildings | Fishing wharf jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Impossible buildings | Fishing wharf appeal | -15 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Impossible buildings | Fishing wharf step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Impossible buildings | Fishing wharf change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Impossible buildings | Fishing wharf reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Impossible buildings | Fishing wharf fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Impossible buildings | Fishing wharf damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FISHING_WHARF; loader 0x568d40 |
| Impossible buildings | Carding shed cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Impossible buildings | Carding shed jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Impossible buildings | Carding shed appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Impossible buildings | Carding shed step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Impossible buildings | Carding shed change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Impossible buildings | Carding shed reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Impossible buildings | Carding shed fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Impossible buildings | Carding shed damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP_FARM; loader 0x568d40 |
| Impossible buildings | Sheep pasture cost | 15 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP; loader 0x568d40 |
| Impossible buildings | Sheep pasture jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP; loader 0x568d40 |
| Impossible buildings | Sheep pasture appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP; loader 0x568d40 |
| Impossible buildings | Sheep pasture step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP; loader 0x568d40 |
| Impossible buildings | Sheep pasture change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP; loader 0x568d40 |
| Impossible buildings | Sheep pasture reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP; loader 0x568d40 |
| Impossible buildings | Sheep pasture fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP; loader 0x568d40 |
| Impossible buildings | Sheep pasture damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SHEEP; loader 0x568d40 |
| Impossible buildings | Olive grove cost | 10 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Impossible buildings | Olive grove jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Impossible buildings | Olive grove appeal | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Impossible buildings | Olive grove step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Impossible buildings | Olive grove change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Impossible buildings | Olive grove reach | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Impossible buildings | Olive grove fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Impossible buildings | Olive grove damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OLIVE_TREE; loader 0x568d40 |
| Impossible buildings | Growers’ lodge cost | 75 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Impossible buildings | Growers’ lodge jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Impossible buildings | Growers’ lodge appeal | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Impossible buildings | Growers’ lodge step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Impossible buildings | Growers’ lodge change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Impossible buildings | Growers’ lodge reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Impossible buildings | Growers’ lodge fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Impossible buildings | Growers’ lodge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GROWERS_LODGE; loader 0x568d40 |
| Impossible buildings | Olive press cost | 135 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Impossible buildings | Olive press jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Impossible buildings | Olive press appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Impossible buildings | Olive press step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Impossible buildings | Olive press change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Impossible buildings | Olive press reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Impossible buildings | Olive press fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Impossible buildings | Olive press damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_OIL_PRESS; loader 0x568d40 |
| Impossible buildings | Storehouse cost | 75 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Impossible buildings | Storehouse jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Impossible buildings | Storehouse appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Impossible buildings | Storehouse step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Impossible buildings | Storehouse change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Impossible buildings | Storehouse reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Impossible buildings | Storehouse fire | 18 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Impossible buildings | Storehouse damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STOREHOUSE; loader 0x568d40 |
| Impossible buildings | Trading post cost | 300 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Impossible buildings | Trading post jobs | 24 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Impossible buildings | Trading post appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Impossible buildings | Trading post step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Impossible buildings | Trading post change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Impossible buildings | Trading post reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Impossible buildings | Trading post fire | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Impossible buildings | Trading post damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TRADING_POST; loader 0x568d40 |
| Impossible buildings | Tax office cost | 75 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Impossible buildings | Tax office jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Impossible buildings | Tax office appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Impossible buildings | Tax office step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Impossible buildings | Tax office change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Impossible buildings | Tax office reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Impossible buildings | Tax office fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Impossible buildings | Tax office damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TAX_OFFICE; loader 0x568d40 |
| Impossible buildings | Timber mill cost | 125 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Impossible buildings | Timber mill jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Impossible buildings | Timber mill appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Impossible buildings | Timber mill step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Impossible buildings | Timber mill change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Impossible buildings | Timber mill reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Impossible buildings | Timber mill fire | 25 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Impossible buildings | Timber mill damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TIMBER_MILL; loader 0x568d40 |
| Impossible buildings | Marble quarry cost | 225 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Impossible buildings | Marble quarry jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Impossible buildings | Marble quarry appeal | -6 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Impossible buildings | Marble quarry step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Impossible buildings | Marble quarry change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Impossible buildings | Marble quarry reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Impossible buildings | Marble quarry fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Impossible buildings | Marble quarry damage | 25 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MARBLE_QUARRY; loader 0x568d40 |
| Impossible buildings | College cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_COLLEGE; loader 0x568d40 |
| Impossible buildings | College jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_COLLEGE; loader 0x568d40 |
| Impossible buildings | College appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_COLLEGE; loader 0x568d40 |
| Impossible buildings | College step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_COLLEGE; loader 0x568d40 |
| Impossible buildings | College change | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_COLLEGE; loader 0x568d40 |
| Impossible buildings | College reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_COLLEGE; loader 0x568d40 |
| Impossible buildings | College fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_COLLEGE; loader 0x568d40 |
| Impossible buildings | College damage | 18 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_COLLEGE; loader 0x568d40 |
| Impossible buildings | Podium cost | 45 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PODIUM; loader 0x568d40 |
| Impossible buildings | Podium jobs | 4 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PODIUM; loader 0x568d40 |
| Impossible buildings | Podium appeal | 3 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PODIUM; loader 0x568d40 |
| Impossible buildings | Podium step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PODIUM; loader 0x568d40 |
| Impossible buildings | Podium change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PODIUM; loader 0x568d40 |
| Impossible buildings | Podium reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PODIUM; loader 0x568d40 |
| Impossible buildings | Podium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PODIUM; loader 0x568d40 |
| Impossible buildings | Podium damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PODIUM; loader 0x568d40 |
| Impossible buildings | Infirmary cost | 105 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Impossible buildings | Infirmary jobs | 11 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Impossible buildings | Infirmary appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Impossible buildings | Infirmary step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Impossible buildings | Infirmary change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Impossible buildings | Infirmary reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Impossible buildings | Infirmary fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Impossible buildings | Infirmary damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_INFIRMARY; loader 0x568d40 |
| Impossible buildings | Sanctuary of Demeter cost | 840 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Impossible buildings | Sanctuary of Demeter jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Impossible buildings | Sanctuary of Demeter appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Impossible buildings | Sanctuary of Demeter step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Impossible buildings | Sanctuary of Demeter change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Impossible buildings | Sanctuary of Demeter reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Impossible buildings | Sanctuary of Demeter fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Impossible buildings | Sanctuary of Demeter damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DEMETER; loader 0x568d40 |
| Impossible buildings | Palace cost | 400 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PALACE; loader 0x568d40 |
| Impossible buildings | Palace jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PALACE; loader 0x568d40 |
| Impossible buildings | Palace appeal | 18 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PALACE; loader 0x568d40 |
| Impossible buildings | Palace step | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PALACE; loader 0x568d40 |
| Impossible buildings | Palace change | -3 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PALACE; loader 0x568d40 |
| Impossible buildings | Palace reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PALACE; loader 0x568d40 |
| Impossible buildings | Palace fire | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PALACE; loader 0x568d40 |
| Impossible buildings | Palace damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_PALACE; loader 0x568d40 |
| Impossible buildings | Watchpost cost | 60 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Impossible buildings | Watchpost jobs | 6 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Impossible buildings | Watchpost appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Impossible buildings | Watchpost step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Impossible buildings | Watchpost change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Impossible buildings | Watchpost reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Impossible buildings | Watchpost fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Impossible buildings | Watchpost damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GUARDPOST; loader 0x568d40 |
| Impossible buildings | City wall cost | 8 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WALL; loader 0x568d40 |
| Impossible buildings | City wall jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WALL; loader 0x568d40 |
| Impossible buildings | City wall appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WALL; loader 0x568d40 |
| Impossible buildings | City wall step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WALL; loader 0x568d40 |
| Impossible buildings | City wall change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WALL; loader 0x568d40 |
| Impossible buildings | City wall reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WALL; loader 0x568d40 |
| Impossible buildings | City wall fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WALL; loader 0x568d40 |
| Impossible buildings | City wall damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WALL; loader 0x568d40 |
| Impossible buildings | Defense tower cost | 150 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TOWER; loader 0x568d40 |
| Impossible buildings | Defense tower jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TOWER; loader 0x568d40 |
| Impossible buildings | Defense tower appeal | -4 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TOWER; loader 0x568d40 |
| Impossible buildings | Defense tower step | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TOWER; loader 0x568d40 |
| Impossible buildings | Defense tower change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TOWER; loader 0x568d40 |
| Impossible buildings | Defense tower reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TOWER; loader 0x568d40 |
| Impossible buildings | Defense tower fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TOWER; loader 0x568d40 |
| Impossible buildings | Defense tower damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_TOWER; loader 0x568d40 |
| Impossible buildings | Armory cost | 125 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ARMORY; loader 0x568d40 |
| Impossible buildings | Armory jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ARMORY; loader 0x568d40 |
| Impossible buildings | Armory appeal | -8 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ARMORY; loader 0x568d40 |
| Impossible buildings | Armory step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ARMORY; loader 0x568d40 |
| Impossible buildings | Armory change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ARMORY; loader 0x568d40 |
| Impossible buildings | Armory reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ARMORY; loader 0x568d40 |
| Impossible buildings | Armory fire | 25 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ARMORY; loader 0x568d40 |
| Impossible buildings | Armory damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ARMORY; loader 0x568d40 |
| Impossible buildings | Foundry cost | 180 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Impossible buildings | Foundry jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Impossible buildings | Foundry appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Impossible buildings | Foundry step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Impossible buildings | Foundry change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Impossible buildings | Foundry reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Impossible buildings | Foundry fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Impossible buildings | Foundry damage | 25 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_FOUNDRY; loader 0x568d40 |
| Impossible buildings | Bridge cost | 20 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Impossible buildings | Bridge jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Impossible buildings | Bridge appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Impossible buildings | Bridge step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Impossible buildings | Bridge change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Impossible buildings | Bridge reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Impossible buildings | Bridge fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Impossible buildings | Bridge damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_BRIDGE; loader 0x568d40 |
| Impossible buildings | Elite housing cost | 300 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Impossible buildings | Elite housing jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Impossible buildings | Elite housing appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Impossible buildings | Elite housing step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Impossible buildings | Elite housing change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Impossible buildings | Elite housing reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Impossible buildings | Elite housing fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Impossible buildings | Elite housing damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_ELITE_VACANT; loader 0x568d40 |
| Impossible buildings | Dairy cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Impossible buildings | Dairy jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Impossible buildings | Dairy appeal | -5 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Impossible buildings | Dairy step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Impossible buildings | Dairy change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Impossible buildings | Dairy reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Impossible buildings | Dairy fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Impossible buildings | Dairy damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT_FARM; loader 0x568d40 |
| Impossible buildings | Goat pasture cost | 15 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT; loader 0x568d40 |
| Impossible buildings | Goat pasture jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT; loader 0x568d40 |
| Impossible buildings | Goat pasture appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT; loader 0x568d40 |
| Impossible buildings | Goat pasture step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT; loader 0x568d40 |
| Impossible buildings | Goat pasture change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT; loader 0x568d40 |
| Impossible buildings | Goat pasture reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT; loader 0x568d40 |
| Impossible buildings | Goat pasture fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT; loader 0x568d40 |
| Impossible buildings | Goat pasture damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GOAT; loader 0x568d40 |
| Impossible buildings | Hunting lodge cost | 60 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Impossible buildings | Hunting lodge jobs | 8 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Impossible buildings | Hunting lodge appeal | -6 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Impossible buildings | Hunting lodge step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Impossible buildings | Hunting lodge change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Impossible buildings | Hunting lodge reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Impossible buildings | Hunting lodge fire | 25 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Impossible buildings | Hunting lodge damage | 5 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HUNTING_LODGE; loader 0x568d40 |
| Impossible buildings | Urchin quay cost | 100 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Impossible buildings | Urchin quay jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Impossible buildings | Urchin quay appeal | -15 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Impossible buildings | Urchin quay step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Impossible buildings | Urchin quay change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Impossible buildings | Urchin quay reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Impossible buildings | Urchin quay fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Impossible buildings | Urchin quay damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_URCHIN_COLLECTOR; loader 0x568d40 |
| Impossible buildings | Grapevines cost | 10 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Impossible buildings | Grapevines jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Impossible buildings | Grapevines appeal | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Impossible buildings | Grapevines step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Impossible buildings | Grapevines change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Impossible buildings | Grapevines reach | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Impossible buildings | Grapevines fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Impossible buildings | Grapevines damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GRAPEVINE; loader 0x568d40 |
| Impossible buildings | Winery cost | 135 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WINERY; loader 0x568d40 |
| Impossible buildings | Winery jobs | 12 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WINERY; loader 0x568d40 |
| Impossible buildings | Winery appeal | 4 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WINERY; loader 0x568d40 |
| Impossible buildings | Winery step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WINERY; loader 0x568d40 |
| Impossible buildings | Winery change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WINERY; loader 0x568d40 |
| Impossible buildings | Winery reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WINERY; loader 0x568d40 |
| Impossible buildings | Winery fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WINERY; loader 0x568d40 |
| Impossible buildings | Winery damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WINERY; loader 0x568d40 |
| Impossible buildings | Sculpture studio cost | 300 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Impossible buildings | Sculpture studio jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Impossible buildings | Sculpture studio appeal | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Impossible buildings | Sculpture studio step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Impossible buildings | Sculpture studio change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Impossible buildings | Sculpture studio reach | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Impossible buildings | Sculpture studio fire | 8 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Impossible buildings | Sculpture studio damage | 25 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_SCULPTURE_STUDIO; loader 0x568d40 |
| Impossible buildings | Mint cost | 300 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MINT; loader 0x568d40 |
| Impossible buildings | Mint jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MINT; loader 0x568d40 |
| Impossible buildings | Mint appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MINT; loader 0x568d40 |
| Impossible buildings | Mint step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MINT; loader 0x568d40 |
| Impossible buildings | Mint change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MINT; loader 0x568d40 |
| Impossible buildings | Mint reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MINT; loader 0x568d40 |
| Impossible buildings | Mint fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MINT; loader 0x568d40 |
| Impossible buildings | Mint damage | 25 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_MINT; loader 0x568d40 |
| Impossible buildings | Theater cost | 180 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_THEATRE; loader 0x568d40 |
| Impossible buildings | Theater jobs | 18 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_THEATRE; loader 0x568d40 |
| Impossible buildings | Theater appeal | 6 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_THEATRE; loader 0x568d40 |
| Impossible buildings | Theater step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_THEATRE; loader 0x568d40 |
| Impossible buildings | Theater change | -1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_THEATRE; loader 0x568d40 |
| Impossible buildings | Theater reach | 3 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_THEATRE; loader 0x568d40 |
| Impossible buildings | Theater fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_THEATRE; loader 0x568d40 |
| Impossible buildings | Theater damage | 22 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_THEATRE; loader 0x568d40 |
| Impossible buildings | Drama school cost | 50 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Impossible buildings | Drama school jobs | 10 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Impossible buildings | Drama school appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Impossible buildings | Drama school step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Impossible buildings | Drama school change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Impossible buildings | Drama school reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Impossible buildings | Drama school fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Impossible buildings | Drama school damage | 18 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_DRAMA_SCHOOL; loader 0x568d40 |
| Impossible buildings | Stadium cost | 600 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STADIUM; loader 0x568d40 |
| Impossible buildings | Stadium jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STADIUM; loader 0x568d40 |
| Impossible buildings | Stadium appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STADIUM; loader 0x568d40 |
| Impossible buildings | Stadium step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STADIUM; loader 0x568d40 |
| Impossible buildings | Stadium change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STADIUM; loader 0x568d40 |
| Impossible buildings | Stadium reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STADIUM; loader 0x568d40 |
| Impossible buildings | Stadium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STADIUM; loader 0x568d40 |
| Impossible buildings | Stadium damage | 15 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_STADIUM; loader 0x568d40 |
| Impossible buildings | Gymnasium cost | 120 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Impossible buildings | Gymnasium jobs | 7 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Impossible buildings | Gymnasium appeal | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Impossible buildings | Gymnasium step | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Impossible buildings | Gymnasium change | 0 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Impossible buildings | Gymnasium reach | 0 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Impossible buildings | Gymnasium fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Impossible buildings | Gymnasium damage | 10 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_GYMNASIUM; loader 0x568d40 |
| Impossible buildings | Hero’s hall cost | 0 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Impossible buildings | Hero’s hall jobs | 0 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Impossible buildings | Hero’s hall appeal | 15 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Impossible buildings | Hero’s hall step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Impossible buildings | Hero’s hall change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Impossible buildings | Hero’s hall reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Impossible buildings | Hero’s hall fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Impossible buildings | Hero’s hall damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HEROES_HALL; loader 0x568d40 |
| Impossible buildings | Horse ranch cost | 300 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Impossible buildings | Horse ranch jobs | 15 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Impossible buildings | Horse ranch appeal | -10 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Impossible buildings | Horse ranch step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Impossible buildings | Horse ranch change | 1 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Impossible buildings | Horse ranch reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Impossible buildings | Horse ranch fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Impossible buildings | Horse ranch damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_HORSE_RANCH; loader 0x568d40 |
| Impossible buildings | Trireme wharf cost | 225 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Impossible buildings | Trireme wharf jobs | 100 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Impossible buildings | Trireme wharf appeal | -12 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Impossible buildings | Trireme wharf step | 2 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Impossible buildings | Trireme wharf change | 2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Impossible buildings | Trireme wharf reach | 4 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Impossible buildings | Trireme wharf fire | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Impossible buildings | Trireme wharf damage | 20 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_WARSHIP_WHARF; loader 0x568d40 |
| Impossible buildings | Sanctuary of Zeus cost | 2920 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Zeus jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Zeus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Zeus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Zeus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Zeus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Zeus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Zeus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ZEUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Poseidon cost | 2480 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Impossible buildings | Sanctuary of Poseidon jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Impossible buildings | Sanctuary of Poseidon appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Impossible buildings | Sanctuary of Poseidon step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Impossible buildings | Sanctuary of Poseidon change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Impossible buildings | Sanctuary of Poseidon reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Impossible buildings | Sanctuary of Poseidon fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Impossible buildings | Sanctuary of Poseidon damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_POSEIDON; loader 0x568d40 |
| Impossible buildings | Sanctuary of Apollo cost | 920 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Impossible buildings | Sanctuary of Apollo jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Impossible buildings | Sanctuary of Apollo appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Impossible buildings | Sanctuary of Apollo step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Impossible buildings | Sanctuary of Apollo change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Impossible buildings | Sanctuary of Apollo reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Impossible buildings | Sanctuary of Apollo fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Impossible buildings | Sanctuary of Apollo damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APOLLO; loader 0x568d40 |
| Impossible buildings | Sanctuary of Artemis cost | 1520 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Artemis jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Artemis appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Artemis step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Artemis change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Artemis reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Artemis fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Artemis damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARTEMIS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Ares cost | 960 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Ares jobs | 50 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Ares appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Ares step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Ares change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Ares reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Ares fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Ares damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ARES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Aphrodite cost | 720 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Impossible buildings | Sanctuary of Aphrodite jobs | 50 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Impossible buildings | Sanctuary of Aphrodite appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Impossible buildings | Sanctuary of Aphrodite step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Impossible buildings | Sanctuary of Aphrodite change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Impossible buildings | Sanctuary of Aphrodite reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Impossible buildings | Sanctuary of Aphrodite fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Impossible buildings | Sanctuary of Aphrodite damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_APHRODITE; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hermes cost | 640 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hermes jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hermes appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hermes step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hermes change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hermes reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hermes fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hermes damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HERMES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Athena cost | 2160 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Impossible buildings | Sanctuary of Athena jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Impossible buildings | Sanctuary of Athena appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Impossible buildings | Sanctuary of Athena step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Impossible buildings | Sanctuary of Athena change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Impossible buildings | Sanctuary of Athena reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Impossible buildings | Sanctuary of Athena fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Impossible buildings | Sanctuary of Athena damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_ATHENA; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hephaestus cost | 760 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hephaestus jobs | 60 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hephaestus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hephaestus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hephaestus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hephaestus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hephaestus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hephaestus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HEPHAESTUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Dionysus cost | 400 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Dionysus jobs | 45 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Dionysus appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Dionysus step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Dionysus change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Dionysus reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Dionysus fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Dionysus damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_DIONYSUS; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hades cost | 1320 drachmas | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hades jobs | 75 people | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hades appeal | 20 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hades step | 1 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hades change | -2 desirability | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hades reach | 6 tiles | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hades fire | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| Impossible buildings | Sanctuary of Hades damage | 0 risk increment | data1.cab/Executable/Model/Zeus_Model_Impossible.txt, BUILD_LARGE_SANC_HADES; loader 0x568d40 |
| VeryEasy housing | Hut capacity | 8  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut low | -99  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut high | -10  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut culture | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut water | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut food | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut fleece | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut oil | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut wine | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut armor | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut horses | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut education | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut soldiers | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Hut tax | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| VeryEasy housing | Shack capacity | 16  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack low | -12  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack high | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack culture | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack water | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack food | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack fleece | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack oil | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack wine | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack armor | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack horses | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack education | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack soldiers | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Shack tax | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| VeryEasy housing | Hovel capacity | 24  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel low | -2  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel high | 10  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel culture | 15  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel water | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel food | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel fleece | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel oil | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel wine | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel armor | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel horses | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel education | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel soldiers | 20  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Hovel tax | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| VeryEasy housing | Homestead capacity | 32  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead low | -2  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead high | 10  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead culture | 15  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead water | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead food | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead fleece | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead oil | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead wine | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead armor | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead horses | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead education | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead soldiers | 20  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Homestead tax | 2  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| VeryEasy housing | Tenement capacity | 40  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement low | 5  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement high | 20  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement culture | 35  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement water | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement food | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement fleece | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement oil | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement wine | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement armor | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement horses | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement education | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement soldiers | 25  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Tenement tax | 2  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| VeryEasy housing | Apartment capacity | 48  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment low | 15  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment high | 30  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment culture | 35  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment water | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment food | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment fleece | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment oil | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment wine | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment armor | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment horses | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment education | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment soldiers | 25  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Apartment tax | 2  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| VeryEasy housing | Townhouse capacity | 60  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse low | 25  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse high | 100  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse culture | 45  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse water | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse food | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse fleece | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse oil | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse wine | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse armor | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse horses | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse education | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse soldiers | 25  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Townhouse tax | 2  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| VeryEasy housing | Residence capacity | 6  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence low | 36  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence high | 50  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence culture | 40  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence water | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence food | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence fleece | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence oil | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence wine | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence armor | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence horses | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence education | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence soldiers | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Residence tax | 22  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| VeryEasy housing | Mansion capacity | 10  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion low | 46  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion high | 60  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion culture | 50  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion water | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion food | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion fleece | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion oil | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion wine | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion armor | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion horses | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion education | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion soldiers | 20  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Mansion tax | 22  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| VeryEasy housing | Manor capacity | 16  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor low | 56  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor high | 70  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor culture | 60  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor water | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor food | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor fleece | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor oil | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor wine | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor armor | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor horses | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor education | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor soldiers | 25  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Manor tax | 22  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| VeryEasy housing | Estate capacity | 20  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate low | 66  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate high | 100  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate culture | 70  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate water | 0  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate food | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate fleece | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate oil | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate wine | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate armor | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate horses | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate education | 1  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate soldiers | 20  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| VeryEasy housing | Estate tax | 22  | Model/Zeus_Model_VeryEasy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Hut capacity | 8  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut low | -99  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut high | -10  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut culture | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut water | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut food | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut fleece | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut oil | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut wine | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut armor | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut horses | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut education | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut soldiers | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Hut tax | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Easy housing | Shack capacity | 16  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack low | -12  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack high | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack culture | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack water | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack food | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack fleece | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack oil | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack wine | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack armor | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack horses | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack education | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack soldiers | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Shack tax | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Easy housing | Hovel capacity | 24  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel low | -2  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel high | 10  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel culture | 15  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel water | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel food | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel fleece | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel oil | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel wine | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel armor | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel horses | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel education | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel soldiers | 20  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Hovel tax | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Easy housing | Homestead capacity | 32  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead low | -2  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead high | 10  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead culture | 15  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead water | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead food | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead fleece | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead oil | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead wine | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead armor | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead horses | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead education | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead soldiers | 20  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Homestead tax | 2  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Easy housing | Tenement capacity | 40  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement low | 5  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement high | 20  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement culture | 35  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement water | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement food | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement fleece | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement oil | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement wine | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement armor | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement horses | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement education | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement soldiers | 25  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Tenement tax | 2  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Easy housing | Apartment capacity | 48  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment low | 15  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment high | 30  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment culture | 35  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment water | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment food | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment fleece | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment oil | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment wine | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment armor | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment horses | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment education | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment soldiers | 25  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Apartment tax | 2  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Easy housing | Townhouse capacity | 60  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse low | 25  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse high | 100  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse culture | 45  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse water | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse food | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse fleece | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse oil | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse wine | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse armor | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse horses | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse education | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse soldiers | 25  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Townhouse tax | 2  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Easy housing | Residence capacity | 6  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence low | 42  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence high | 56  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence culture | 50  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence water | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence food | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence fleece | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence oil | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence wine | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence armor | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence horses | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence education | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence soldiers | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Residence tax | 18  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Easy housing | Mansion capacity | 10  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion low | 52  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion high | 66  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion culture | 60  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion water | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion food | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion fleece | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion oil | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion wine | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion armor | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion horses | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion education | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion soldiers | 20  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Mansion tax | 18  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Easy housing | Manor capacity | 16  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor low | 62  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor high | 76  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor culture | 70  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor water | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor food | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor fleece | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor oil | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor wine | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor armor | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor horses | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor education | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor soldiers | 25  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Manor tax | 18  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Easy housing | Estate capacity | 20  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate low | 72  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate high | 100  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate culture | 80  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate water | 0  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate food | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate fleece | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate oil | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate wine | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate armor | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate horses | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate education | 1  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate soldiers | 20  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Easy housing | Estate tax | 18  | Model/Zeus_Model_Easy.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Hut capacity | 8  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut low | -99  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut high | -10  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut culture | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut water | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut food | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut fleece | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut oil | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut wine | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut armor | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut horses | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut education | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut soldiers | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Hut tax | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Normal housing | Shack capacity | 16  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack low | -12  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack high | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack culture | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack water | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack food | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack fleece | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack oil | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack wine | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack armor | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack horses | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack education | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack soldiers | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Shack tax | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Normal housing | Hovel capacity | 24  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel low | -2  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel high | 10  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel culture | 15  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel water | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel food | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel fleece | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel oil | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel wine | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel armor | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel horses | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel education | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel soldiers | 20  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Hovel tax | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Normal housing | Homestead capacity | 32  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead low | -2  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead high | 10  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead culture | 15  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead water | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead food | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead fleece | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead oil | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead wine | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead armor | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead horses | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead education | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead soldiers | 20  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Homestead tax | 2  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Normal housing | Tenement capacity | 40  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement low | 5  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement high | 20  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement culture | 35  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement water | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement food | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement fleece | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement oil | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement wine | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement armor | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement horses | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement education | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement soldiers | 25  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Tenement tax | 2  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Normal housing | Apartment capacity | 48  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment low | 15  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment high | 30  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment culture | 35  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment water | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment food | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment fleece | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment oil | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment wine | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment armor | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment horses | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment education | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment soldiers | 25  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Apartment tax | 2  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Normal housing | Townhouse capacity | 60  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse low | 25  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse high | 100  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse culture | 45  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse water | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse food | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse fleece | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse oil | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse wine | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse armor | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse horses | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse education | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse soldiers | 25  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Townhouse tax | 2  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Normal housing | Residence capacity | 6  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence low | 46  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence high | 60  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence culture | 50  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence water | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence food | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence fleece | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence oil | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence wine | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence armor | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence horses | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence education | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence soldiers | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Residence tax | 16  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Normal housing | Mansion capacity | 10  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion low | 56  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion high | 70  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion culture | 60  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion water | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion food | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion fleece | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion oil | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion wine | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion armor | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion horses | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion education | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion soldiers | 20  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Mansion tax | 16  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Normal housing | Manor capacity | 16  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor low | 66  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor high | 80  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor culture | 70  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor water | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor food | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor fleece | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor oil | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor wine | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor armor | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor horses | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor education | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor soldiers | 25  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Manor tax | 16  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Normal housing | Estate capacity | 20  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate low | 76  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate high | 100  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate culture | 80  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate water | 0  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate food | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate fleece | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate oil | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate wine | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate armor | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate horses | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate education | 1  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate soldiers | 20  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Normal housing | Estate tax | 16  | Model/Zeus_Model_Normal.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Hut capacity | 8  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut low | -99  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut high | -10  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut culture | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut water | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut food | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut fleece | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut oil | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut wine | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut armor | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut horses | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut education | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut soldiers | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Hut tax | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Hard housing | Shack capacity | 16  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack low | -12  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack high | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack culture | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack water | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack food | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack fleece | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack oil | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack wine | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack armor | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack horses | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack education | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack soldiers | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Shack tax | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Hard housing | Hovel capacity | 24  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel low | -2  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel high | 10  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel culture | 15  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel water | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel food | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel fleece | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel oil | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel wine | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel armor | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel horses | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel education | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel soldiers | 20  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Hovel tax | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Hard housing | Homestead capacity | 32  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead low | -2  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead high | 10  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead culture | 15  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead water | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead food | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead fleece | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead oil | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead wine | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead armor | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead horses | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead education | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead soldiers | 20  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Homestead tax | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Hard housing | Tenement capacity | 40  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement low | 5  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement high | 20  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement culture | 35  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement water | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement food | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement fleece | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement oil | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement wine | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement armor | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement horses | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement education | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement soldiers | 25  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Tenement tax | 2  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Hard housing | Apartment capacity | 48  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment low | 15  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment high | 40  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment culture | 35  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment water | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment food | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment fleece | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment oil | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment wine | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment armor | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment horses | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment education | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment soldiers | 25  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Apartment tax | 2  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Hard housing | Townhouse capacity | 60  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse low | 35  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse high | 100  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse culture | 45  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse water | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse food | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse fleece | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse oil | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse wine | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse armor | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse horses | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse education | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse soldiers | 25  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Townhouse tax | 2  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Hard housing | Residence capacity | 6  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence low | 46  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence high | 60  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence culture | 50  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence water | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence food | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence fleece | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence oil | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence wine | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence armor | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence horses | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence education | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence soldiers | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Residence tax | 14  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Hard housing | Mansion capacity | 10  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion low | 56  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion high | 70  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion culture | 60  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion water | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion food | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion fleece | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion oil | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion wine | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion armor | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion horses | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion education | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion soldiers | 20  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Mansion tax | 14  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Hard housing | Manor capacity | 16  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor low | 66  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor high | 80  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor culture | 70  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor water | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor food | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor fleece | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor oil | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor wine | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor armor | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor horses | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor education | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor soldiers | 25  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Manor tax | 14  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Hard housing | Estate capacity | 20  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate low | 76  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate high | 100  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate culture | 80  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate water | 0  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate food | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate fleece | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate oil | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate wine | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate armor | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate horses | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate education | 1  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate soldiers | 20  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Hard housing | Estate tax | 14  | Model/Zeus_Model_Hard.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Hut capacity | 8  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut low | -99  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut high | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut culture | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut water | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut food | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut fleece | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut oil | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut wine | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut armor | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut horses | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut education | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut soldiers | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Hut tax | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hut; loader 0x568d40 |
| Impossible housing | Shack capacity | 16  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack low | -2  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack high | 10  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack culture | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack water | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack food | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack fleece | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack oil | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack wine | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack armor | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack horses | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack education | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack soldiers | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Shack tax | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Shack; loader 0x568d40 |
| Impossible housing | Hovel capacity | 24  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel low | -2  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel high | 10  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel culture | 15  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel water | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel food | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel fleece | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel oil | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel wine | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel armor | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel horses | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel education | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel soldiers | 15  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Hovel tax | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Hovel; loader 0x568d40 |
| Impossible housing | Homestead capacity | 32  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead low | 5  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead high | 20  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead culture | 15  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead water | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead food | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead fleece | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead oil | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead wine | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead armor | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead horses | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead education | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead soldiers | 15  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Homestead tax | 2  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Homestead; loader 0x568d40 |
| Impossible housing | Tenement capacity | 40  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement low | 15  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement high | 30  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement culture | 35  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement water | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement food | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement fleece | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement oil | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement wine | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement armor | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement horses | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement education | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement soldiers | 20  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Tenement tax | 2  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Tenement; loader 0x568d40 |
| Impossible housing | Apartment capacity | 48  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment low | 25  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment high | 40  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment culture | 35  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment water | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment food | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment fleece | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment oil | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment wine | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment armor | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment horses | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment education | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment soldiers | 20  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Apartment tax | 2  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Apartment; loader 0x568d40 |
| Impossible housing | Townhouse capacity | 60  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse low | 35  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse high | 100  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse culture | 45  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse water | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse food | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse fleece | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse oil | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse wine | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse armor | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse horses | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse education | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse soldiers | 20  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Townhouse tax | 2  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Townhouse; loader 0x568d40 |
| Impossible housing | Residence capacity | 6  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence low | 50  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence high | 65  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence culture | 50  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence water | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence food | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence fleece | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence oil | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence wine | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence armor | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence horses | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence education | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence soldiers | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Residence tax | 12  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Residence; loader 0x568d40 |
| Impossible housing | Mansion capacity | 10  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion low | 60  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion high | 75  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion culture | 60  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion water | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion food | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion fleece | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion oil | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion wine | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion armor | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion horses | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion education | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion soldiers | 20  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Mansion tax | 12  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Mansion; loader 0x568d40 |
| Impossible housing | Manor capacity | 16  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor low | 70  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor high | 85  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor culture | 70  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor water | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor food | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor fleece | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor oil | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor wine | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor armor | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor horses | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor education | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor soldiers | 25  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Manor tax | 12  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Manor; loader 0x568d40 |
| Impossible housing | Estate capacity | 20  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate low | 80  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate high | 100  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate culture | 80  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate water | 0  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate food | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate fleece | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate oil | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate wine | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate armor | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate horses | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate education | 1  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate soldiers | 20  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| Impossible housing | Estate tax | 12  | Model/Zeus_Model_Impossible.txt, ALL HOUSES / Estate; loader 0x568d40 |
| controls | Speed adjustment | 10 percent | ReadMe.txt, Additional Hotkeys |
| controls | Decrease game speed | [  | ReadMe.txt, Additional Hotkeys |
| controls | Increase game speed | ]  | ReadMe.txt, Additional Hotkeys |
| controls | Panel navigation | Mouse wheel over sidebar  | ReadMe.txt, III |
| walkers | Culture destination | College to podium via connected roads, including roadblocks  | ReadMe.txt, Using Culture Venues |
| walkers | Service roadblocks | Roaming service workers turn back  | ReadMe.txt, Lay out roads carefully |
| VeryEasy units | Immigrant speed | 6 model rating | Model/Figure_model_veryeasy.txt, Immigrant; loader 0x568f80 |
| VeryEasy units | Rabble hp | 100 model rating | Model/Figure_model_veryeasy.txt, Rabble; loader 0x568f80 |
| VeryEasy units | Rabble attack | 5 model rating | Model/Figure_model_veryeasy.txt, Rabble; loader 0x568f80 |
| VeryEasy units | Rabble armor | 2 model rating | Model/Figure_model_veryeasy.txt, Rabble; loader 0x568f80 |
| VeryEasy units | Rabble missileArmor | 4 model rating | Model/Figure_model_veryeasy.txt, Rabble; loader 0x568f80 |
| VeryEasy units | Rabble missile | 6 model rating | Model/Figure_model_veryeasy.txt, Rabble; loader 0x568f80 |
| VeryEasy units | Rabble range | 10 model rating | Model/Figure_model_veryeasy.txt, Rabble; loader 0x568f80 |
| VeryEasy units | Rabble rate | 70 model rating | Model/Figure_model_veryeasy.txt, Rabble; loader 0x568f80 |
| VeryEasy units | Rabble speed | 8 model rating | Model/Figure_model_veryeasy.txt, Rabble; loader 0x568f80 |
| VeryEasy units | Hoplite hp | 180 model rating | Model/Figure_model_veryeasy.txt, Hoplite; loader 0x568f80 |
| VeryEasy units | Hoplite attack | 15 model rating | Model/Figure_model_veryeasy.txt, Hoplite; loader 0x568f80 |
| VeryEasy units | Hoplite armor | 8 model rating | Model/Figure_model_veryeasy.txt, Hoplite; loader 0x568f80 |
| VeryEasy units | Hoplite missileArmor | 6 model rating | Model/Figure_model_veryeasy.txt, Hoplite; loader 0x568f80 |
| VeryEasy units | Hoplite missile | 0 model rating | Model/Figure_model_veryeasy.txt, Hoplite; loader 0x568f80 |
| VeryEasy units | Hoplite range | 0 model rating | Model/Figure_model_veryeasy.txt, Hoplite; loader 0x568f80 |
| VeryEasy units | Hoplite rate | 0 model rating | Model/Figure_model_veryeasy.txt, Hoplite; loader 0x568f80 |
| VeryEasy units | Hoplite speed | 6 model rating | Model/Figure_model_veryeasy.txt, Hoplite; loader 0x568f80 |
| VeryEasy units | Horseman hp | 300 model rating | Model/Figure_model_veryeasy.txt, Horseman; loader 0x568f80 |
| VeryEasy units | Horseman attack | 18 model rating | Model/Figure_model_veryeasy.txt, Horseman; loader 0x568f80 |
| VeryEasy units | Horseman armor | 7 model rating | Model/Figure_model_veryeasy.txt, Horseman; loader 0x568f80 |
| VeryEasy units | Horseman missileArmor | 5 model rating | Model/Figure_model_veryeasy.txt, Horseman; loader 0x568f80 |
| VeryEasy units | Horseman missile | 0 model rating | Model/Figure_model_veryeasy.txt, Horseman; loader 0x568f80 |
| VeryEasy units | Horseman range | 0 model rating | Model/Figure_model_veryeasy.txt, Horseman; loader 0x568f80 |
| VeryEasy units | Horseman rate | 0 model rating | Model/Figure_model_veryeasy.txt, Horseman; loader 0x568f80 |
| VeryEasy units | Horseman speed | 12 model rating | Model/Figure_model_veryeasy.txt, Horseman; loader 0x568f80 |
| VeryEasy units | Actor speed | 6 model rating | Model/Figure_model_veryeasy.txt, Actor; loader 0x568f80 |
| VeryEasy units | Peddler speed | 6 model rating | Model/Figure_model_veryeasy.txt, Peddler; loader 0x568f80 |
| VeryEasy units | Water Bearer speed | 6 model rating | Model/Figure_model_veryeasy.txt, Water Bearer; loader 0x568f80 |
| VeryEasy units | Non Player Greek Hoplite hp | 150 model rating | Model/Figure_model_veryeasy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| VeryEasy units | Non Player Greek Hoplite attack | 15 model rating | Model/Figure_model_veryeasy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| VeryEasy units | Non Player Greek Hoplite armor | 6 model rating | Model/Figure_model_veryeasy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| VeryEasy units | Non Player Greek Hoplite missileArmor | 2 model rating | Model/Figure_model_veryeasy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| VeryEasy units | Non Player Greek Hoplite missile | 0 model rating | Model/Figure_model_veryeasy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| VeryEasy units | Non Player Greek Hoplite range | 0 model rating | Model/Figure_model_veryeasy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| VeryEasy units | Non Player Greek Hoplite rate | 0 model rating | Model/Figure_model_veryeasy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| VeryEasy units | Non Player Greek Hoplite speed | 6 model rating | Model/Figure_model_veryeasy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| VeryEasy units | Non Player Greek Rabble speed | 6 model rating | Model/Figure_model_veryeasy.txt, Non Player Greek Rabble; loader 0x568f80 |
| Easy units | Immigrant speed | 6 model rating | Model/Figure_model_easy.txt, Immigrant; loader 0x568f80 |
| Easy units | Rabble hp | 90 model rating | Model/Figure_model_easy.txt, Rabble; loader 0x568f80 |
| Easy units | Rabble attack | 4 model rating | Model/Figure_model_easy.txt, Rabble; loader 0x568f80 |
| Easy units | Rabble armor | 1 model rating | Model/Figure_model_easy.txt, Rabble; loader 0x568f80 |
| Easy units | Rabble missileArmor | 2 model rating | Model/Figure_model_easy.txt, Rabble; loader 0x568f80 |
| Easy units | Rabble missile | 6 model rating | Model/Figure_model_easy.txt, Rabble; loader 0x568f80 |
| Easy units | Rabble range | 10 model rating | Model/Figure_model_easy.txt, Rabble; loader 0x568f80 |
| Easy units | Rabble rate | 75 model rating | Model/Figure_model_easy.txt, Rabble; loader 0x568f80 |
| Easy units | Rabble speed | 8 model rating | Model/Figure_model_easy.txt, Rabble; loader 0x568f80 |
| Easy units | Hoplite hp | 160 model rating | Model/Figure_model_easy.txt, Hoplite; loader 0x568f80 |
| Easy units | Hoplite attack | 14 model rating | Model/Figure_model_easy.txt, Hoplite; loader 0x568f80 |
| Easy units | Hoplite armor | 6 model rating | Model/Figure_model_easy.txt, Hoplite; loader 0x568f80 |
| Easy units | Hoplite missileArmor | 6 model rating | Model/Figure_model_easy.txt, Hoplite; loader 0x568f80 |
| Easy units | Hoplite missile | 0 model rating | Model/Figure_model_easy.txt, Hoplite; loader 0x568f80 |
| Easy units | Hoplite range | 0 model rating | Model/Figure_model_easy.txt, Hoplite; loader 0x568f80 |
| Easy units | Hoplite rate | 0 model rating | Model/Figure_model_easy.txt, Hoplite; loader 0x568f80 |
| Easy units | Hoplite speed | 6 model rating | Model/Figure_model_easy.txt, Hoplite; loader 0x568f80 |
| Easy units | Horseman hp | 260 model rating | Model/Figure_model_easy.txt, Horseman; loader 0x568f80 |
| Easy units | Horseman attack | 16 model rating | Model/Figure_model_easy.txt, Horseman; loader 0x568f80 |
| Easy units | Horseman armor | 6 model rating | Model/Figure_model_easy.txt, Horseman; loader 0x568f80 |
| Easy units | Horseman missileArmor | 4 model rating | Model/Figure_model_easy.txt, Horseman; loader 0x568f80 |
| Easy units | Horseman missile | 0 model rating | Model/Figure_model_easy.txt, Horseman; loader 0x568f80 |
| Easy units | Horseman range | 0 model rating | Model/Figure_model_easy.txt, Horseman; loader 0x568f80 |
| Easy units | Horseman rate | 0 model rating | Model/Figure_model_easy.txt, Horseman; loader 0x568f80 |
| Easy units | Horseman speed | 12 model rating | Model/Figure_model_easy.txt, Horseman; loader 0x568f80 |
| Easy units | Actor speed | 6 model rating | Model/Figure_model_easy.txt, Actor; loader 0x568f80 |
| Easy units | Peddler speed | 6 model rating | Model/Figure_model_easy.txt, Peddler; loader 0x568f80 |
| Easy units | Water Bearer speed | 6 model rating | Model/Figure_model_easy.txt, Water Bearer; loader 0x568f80 |
| Easy units | Non Player Greek Hoplite hp | 150 model rating | Model/Figure_model_easy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Easy units | Non Player Greek Hoplite attack | 15 model rating | Model/Figure_model_easy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Easy units | Non Player Greek Hoplite armor | 6 model rating | Model/Figure_model_easy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Easy units | Non Player Greek Hoplite missileArmor | 2 model rating | Model/Figure_model_easy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Easy units | Non Player Greek Hoplite missile | 0 model rating | Model/Figure_model_easy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Easy units | Non Player Greek Hoplite range | 0 model rating | Model/Figure_model_easy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Easy units | Non Player Greek Hoplite rate | 0 model rating | Model/Figure_model_easy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Easy units | Non Player Greek Hoplite speed | 6 model rating | Model/Figure_model_easy.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Easy units | Non Player Greek Rabble speed | 6 model rating | Model/Figure_model_easy.txt, Non Player Greek Rabble; loader 0x568f80 |
| Normal units | Immigrant speed | 6 model rating | Model/Figure_model_normal.txt, Immigrant; loader 0x568f80 |
| Normal units | Rabble hp | 80 model rating | Model/Figure_model_normal.txt, Rabble; loader 0x568f80 |
| Normal units | Rabble attack | 4 model rating | Model/Figure_model_normal.txt, Rabble; loader 0x568f80 |
| Normal units | Rabble armor | 0 model rating | Model/Figure_model_normal.txt, Rabble; loader 0x568f80 |
| Normal units | Rabble missileArmor | 1 model rating | Model/Figure_model_normal.txt, Rabble; loader 0x568f80 |
| Normal units | Rabble missile | 6 model rating | Model/Figure_model_normal.txt, Rabble; loader 0x568f80 |
| Normal units | Rabble range | 10 model rating | Model/Figure_model_normal.txt, Rabble; loader 0x568f80 |
| Normal units | Rabble rate | 80 model rating | Model/Figure_model_normal.txt, Rabble; loader 0x568f80 |
| Normal units | Rabble speed | 8 model rating | Model/Figure_model_normal.txt, Rabble; loader 0x568f80 |
| Normal units | Hoplite hp | 140 model rating | Model/Figure_model_normal.txt, Hoplite; loader 0x568f80 |
| Normal units | Hoplite attack | 12 model rating | Model/Figure_model_normal.txt, Hoplite; loader 0x568f80 |
| Normal units | Hoplite armor | 6 model rating | Model/Figure_model_normal.txt, Hoplite; loader 0x568f80 |
| Normal units | Hoplite missileArmor | 5 model rating | Model/Figure_model_normal.txt, Hoplite; loader 0x568f80 |
| Normal units | Hoplite missile | 0 model rating | Model/Figure_model_normal.txt, Hoplite; loader 0x568f80 |
| Normal units | Hoplite range | 0 model rating | Model/Figure_model_normal.txt, Hoplite; loader 0x568f80 |
| Normal units | Hoplite rate | 0 model rating | Model/Figure_model_normal.txt, Hoplite; loader 0x568f80 |
| Normal units | Hoplite speed | 6 model rating | Model/Figure_model_normal.txt, Hoplite; loader 0x568f80 |
| Normal units | Horseman hp | 240 model rating | Model/Figure_model_normal.txt, Horseman; loader 0x568f80 |
| Normal units | Horseman attack | 15 model rating | Model/Figure_model_normal.txt, Horseman; loader 0x568f80 |
| Normal units | Horseman armor | 4 model rating | Model/Figure_model_normal.txt, Horseman; loader 0x568f80 |
| Normal units | Horseman missileArmor | 4 model rating | Model/Figure_model_normal.txt, Horseman; loader 0x568f80 |
| Normal units | Horseman missile | 0 model rating | Model/Figure_model_normal.txt, Horseman; loader 0x568f80 |
| Normal units | Horseman range | 0 model rating | Model/Figure_model_normal.txt, Horseman; loader 0x568f80 |
| Normal units | Horseman rate | 0 model rating | Model/Figure_model_normal.txt, Horseman; loader 0x568f80 |
| Normal units | Horseman speed | 12 model rating | Model/Figure_model_normal.txt, Horseman; loader 0x568f80 |
| Normal units | Actor speed | 6 model rating | Model/Figure_model_normal.txt, Actor; loader 0x568f80 |
| Normal units | Peddler speed | 6 model rating | Model/Figure_model_normal.txt, Peddler; loader 0x568f80 |
| Normal units | Water Bearer speed | 6 model rating | Model/Figure_model_normal.txt, Water Bearer; loader 0x568f80 |
| Normal units | Non Player Greek Hoplite hp | 150 model rating | Model/Figure_model_normal.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Normal units | Non Player Greek Hoplite attack | 15 model rating | Model/Figure_model_normal.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Normal units | Non Player Greek Hoplite armor | 6 model rating | Model/Figure_model_normal.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Normal units | Non Player Greek Hoplite missileArmor | 2 model rating | Model/Figure_model_normal.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Normal units | Non Player Greek Hoplite missile | 0 model rating | Model/Figure_model_normal.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Normal units | Non Player Greek Hoplite range | 0 model rating | Model/Figure_model_normal.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Normal units | Non Player Greek Hoplite rate | 0 model rating | Model/Figure_model_normal.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Normal units | Non Player Greek Hoplite speed | 6 model rating | Model/Figure_model_normal.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Normal units | Non Player Greek Rabble speed | 6 model rating | Model/Figure_model_normal.txt, Non Player Greek Rabble; loader 0x568f80 |
| Hard units | Immigrant speed | 6 model rating | Model/Figure_model_hard.txt, Immigrant; loader 0x568f80 |
| Hard units | Rabble hp | 80 model rating | Model/Figure_model_hard.txt, Rabble; loader 0x568f80 |
| Hard units | Rabble attack | 4 model rating | Model/Figure_model_hard.txt, Rabble; loader 0x568f80 |
| Hard units | Rabble armor | 0 model rating | Model/Figure_model_hard.txt, Rabble; loader 0x568f80 |
| Hard units | Rabble missileArmor | 1 model rating | Model/Figure_model_hard.txt, Rabble; loader 0x568f80 |
| Hard units | Rabble missile | 6 model rating | Model/Figure_model_hard.txt, Rabble; loader 0x568f80 |
| Hard units | Rabble range | 10 model rating | Model/Figure_model_hard.txt, Rabble; loader 0x568f80 |
| Hard units | Rabble rate | 85 model rating | Model/Figure_model_hard.txt, Rabble; loader 0x568f80 |
| Hard units | Rabble speed | 8 model rating | Model/Figure_model_hard.txt, Rabble; loader 0x568f80 |
| Hard units | Hoplite hp | 120 model rating | Model/Figure_model_hard.txt, Hoplite; loader 0x568f80 |
| Hard units | Hoplite attack | 12 model rating | Model/Figure_model_hard.txt, Hoplite; loader 0x568f80 |
| Hard units | Hoplite armor | 6 model rating | Model/Figure_model_hard.txt, Hoplite; loader 0x568f80 |
| Hard units | Hoplite missileArmor | 5 model rating | Model/Figure_model_hard.txt, Hoplite; loader 0x568f80 |
| Hard units | Hoplite missile | 0 model rating | Model/Figure_model_hard.txt, Hoplite; loader 0x568f80 |
| Hard units | Hoplite range | 0 model rating | Model/Figure_model_hard.txt, Hoplite; loader 0x568f80 |
| Hard units | Hoplite rate | 0 model rating | Model/Figure_model_hard.txt, Hoplite; loader 0x568f80 |
| Hard units | Hoplite speed | 6 model rating | Model/Figure_model_hard.txt, Hoplite; loader 0x568f80 |
| Hard units | Horseman hp | 200 model rating | Model/Figure_model_hard.txt, Horseman; loader 0x568f80 |
| Hard units | Horseman attack | 15 model rating | Model/Figure_model_hard.txt, Horseman; loader 0x568f80 |
| Hard units | Horseman armor | 4 model rating | Model/Figure_model_hard.txt, Horseman; loader 0x568f80 |
| Hard units | Horseman missileArmor | 4 model rating | Model/Figure_model_hard.txt, Horseman; loader 0x568f80 |
| Hard units | Horseman missile | 0 model rating | Model/Figure_model_hard.txt, Horseman; loader 0x568f80 |
| Hard units | Horseman range | 0 model rating | Model/Figure_model_hard.txt, Horseman; loader 0x568f80 |
| Hard units | Horseman rate | 0 model rating | Model/Figure_model_hard.txt, Horseman; loader 0x568f80 |
| Hard units | Horseman speed | 12 model rating | Model/Figure_model_hard.txt, Horseman; loader 0x568f80 |
| Hard units | Actor speed | 6 model rating | Model/Figure_model_hard.txt, Actor; loader 0x568f80 |
| Hard units | Peddler speed | 6 model rating | Model/Figure_model_hard.txt, Peddler; loader 0x568f80 |
| Hard units | Water Bearer speed | 6 model rating | Model/Figure_model_hard.txt, Water Bearer; loader 0x568f80 |
| Hard units | Non Player Greek Hoplite hp | 150 model rating | Model/Figure_model_hard.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Hard units | Non Player Greek Hoplite attack | 15 model rating | Model/Figure_model_hard.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Hard units | Non Player Greek Hoplite armor | 6 model rating | Model/Figure_model_hard.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Hard units | Non Player Greek Hoplite missileArmor | 2 model rating | Model/Figure_model_hard.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Hard units | Non Player Greek Hoplite missile | 0 model rating | Model/Figure_model_hard.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Hard units | Non Player Greek Hoplite range | 0 model rating | Model/Figure_model_hard.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Hard units | Non Player Greek Hoplite rate | 0 model rating | Model/Figure_model_hard.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Hard units | Non Player Greek Hoplite speed | 6 model rating | Model/Figure_model_hard.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Hard units | Non Player Greek Rabble speed | 6 model rating | Model/Figure_model_hard.txt, Non Player Greek Rabble; loader 0x568f80 |
| Impossible units | Immigrant speed | 6 model rating | Model/Figure_model_impossible.txt, Immigrant; loader 0x568f80 |
| Impossible units | Rabble hp | 80 model rating | Model/Figure_model_impossible.txt, Rabble; loader 0x568f80 |
| Impossible units | Rabble attack | 3 model rating | Model/Figure_model_impossible.txt, Rabble; loader 0x568f80 |
| Impossible units | Rabble armor | 0 model rating | Model/Figure_model_impossible.txt, Rabble; loader 0x568f80 |
| Impossible units | Rabble missileArmor | 1 model rating | Model/Figure_model_impossible.txt, Rabble; loader 0x568f80 |
| Impossible units | Rabble missile | 6 model rating | Model/Figure_model_impossible.txt, Rabble; loader 0x568f80 |
| Impossible units | Rabble range | 10 model rating | Model/Figure_model_impossible.txt, Rabble; loader 0x568f80 |
| Impossible units | Rabble rate | 90 model rating | Model/Figure_model_impossible.txt, Rabble; loader 0x568f80 |
| Impossible units | Rabble speed | 8 model rating | Model/Figure_model_impossible.txt, Rabble; loader 0x568f80 |
| Impossible units | Hoplite hp | 110 model rating | Model/Figure_model_impossible.txt, Hoplite; loader 0x568f80 |
| Impossible units | Hoplite attack | 12 model rating | Model/Figure_model_impossible.txt, Hoplite; loader 0x568f80 |
| Impossible units | Hoplite armor | 6 model rating | Model/Figure_model_impossible.txt, Hoplite; loader 0x568f80 |
| Impossible units | Hoplite missileArmor | 5 model rating | Model/Figure_model_impossible.txt, Hoplite; loader 0x568f80 |
| Impossible units | Hoplite missile | 0 model rating | Model/Figure_model_impossible.txt, Hoplite; loader 0x568f80 |
| Impossible units | Hoplite range | 0 model rating | Model/Figure_model_impossible.txt, Hoplite; loader 0x568f80 |
| Impossible units | Hoplite rate | 0 model rating | Model/Figure_model_impossible.txt, Hoplite; loader 0x568f80 |
| Impossible units | Hoplite speed | 6 model rating | Model/Figure_model_impossible.txt, Hoplite; loader 0x568f80 |
| Impossible units | Horseman hp | 180 model rating | Model/Figure_model_impossible.txt, Horseman; loader 0x568f80 |
| Impossible units | Horseman attack | 15 model rating | Model/Figure_model_impossible.txt, Horseman; loader 0x568f80 |
| Impossible units | Horseman armor | 4 model rating | Model/Figure_model_impossible.txt, Horseman; loader 0x568f80 |
| Impossible units | Horseman missileArmor | 4 model rating | Model/Figure_model_impossible.txt, Horseman; loader 0x568f80 |
| Impossible units | Horseman missile | 0 model rating | Model/Figure_model_impossible.txt, Horseman; loader 0x568f80 |
| Impossible units | Horseman range | 0 model rating | Model/Figure_model_impossible.txt, Horseman; loader 0x568f80 |
| Impossible units | Horseman rate | 0 model rating | Model/Figure_model_impossible.txt, Horseman; loader 0x568f80 |
| Impossible units | Horseman speed | 12 model rating | Model/Figure_model_impossible.txt, Horseman; loader 0x568f80 |
| Impossible units | Actor speed | 6 model rating | Model/Figure_model_impossible.txt, Actor; loader 0x568f80 |
| Impossible units | Peddler speed | 6 model rating | Model/Figure_model_impossible.txt, Peddler; loader 0x568f80 |
| Impossible units | Water Bearer speed | 6 model rating | Model/Figure_model_impossible.txt, Water Bearer; loader 0x568f80 |
| Impossible units | Non Player Greek Hoplite hp | 150 model rating | Model/Figure_model_impossible.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Impossible units | Non Player Greek Hoplite attack | 15 model rating | Model/Figure_model_impossible.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Impossible units | Non Player Greek Hoplite armor | 6 model rating | Model/Figure_model_impossible.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Impossible units | Non Player Greek Hoplite missileArmor | 2 model rating | Model/Figure_model_impossible.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Impossible units | Non Player Greek Hoplite missile | 0 model rating | Model/Figure_model_impossible.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Impossible units | Non Player Greek Hoplite range | 0 model rating | Model/Figure_model_impossible.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Impossible units | Non Player Greek Hoplite rate | 0 model rating | Model/Figure_model_impossible.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Impossible units | Non Player Greek Hoplite speed | 6 model rating | Model/Figure_model_impossible.txt, Non Player Greek Hoplite; loader 0x568f80 |
| Impossible units | Non Player Greek Rabble speed | 6 model rating | Model/Figure_model_impossible.txt, Non Player Greek Rabble; loader 0x568f80 |
| VeryEasy market | Vendor installation | 10 drachmas | Model/Zeus_Model_VeryEasy.txt, BUILD_FOOD_VENDOR |
| Easy market | Vendor installation | 16 drachmas | Model/Zeus_Model_Easy.txt, BUILD_FOOD_VENDOR |
| Normal market | Vendor installation | 20 drachmas | Model/Zeus_Model_Normal.txt, BUILD_FOOD_VENDOR |
| Hard market | Vendor installation | 24 drachmas | Model/Zeus_Model_Hard.txt, BUILD_FOOD_VENDOR |
| Impossible market | Vendor installation | 30 drachmas | Model/Zeus_Model_Impossible.txt, BUILD_FOOD_VENDOR |
| markets | Vendor staffing | 4 people | Model/Zeus_Model_Normal.txt, BUILD_FOOD_VENDOR |
| treasury | Tax bracket 1 | 0 percent | Model/Tax_Sentiment_Model.txt |
| treasury | Tax bracket 2 | 3 percent | Model/Tax_Sentiment_Model.txt |
| treasury | Tax bracket 3 | 7 percent | Model/Tax_Sentiment_Model.txt |
| treasury | Tax bracket 4 | 9 percent | Model/Tax_Sentiment_Model.txt |
| treasury | Tax bracket 5 | 11 percent | Model/Tax_Sentiment_Model.txt |
| treasury | Tax bracket 6 | 15 percent | Model/Tax_Sentiment_Model.txt |
| treasury | Tax bracket 7 | 20 percent | Model/Tax_Sentiment_Model.txt |
| controls | Company group binding | Ctrl + 1–5  | ReadMe.txt, Additional Hotkeys and company selection |
| controls | Select company group | Alt + 1–5  | ReadMe.txt, Additional Hotkeys and company selection |
| controls | Multi-company selection | Shift + click  | ReadMe.txt, Additional Hotkeys and company selection |
| camera | Camera tilt | 34 degrees | estimated |
| camera | Camera pan | 1.2 orthographic half-heights/s | estimated |
| camera | Minimum zoom | 5 tiles | estimated |
| camera | Maximum zoom | 28 tiles | estimated |
| walkers | Walker speed | 1.12 tiles/s | estimated |
| walkers | Walker updates | 30 Hz | estimated |
| walkers | Walk cycle | 9 frames/s | estimated |
| walkers | Walk limit | 48 steps | estimated |
| walkers | Spawn attempt interval | 12 walker updates | estimated |
| time | Month duration at 100% | 8 seconds | estimated |
| time | Game speed minimum | 10 percent | estimated |
| time | Game speed maximum | 100 percent | estimated |
| economy | Available workers at standard wages | 45 percent of population | estimated |
| housing | Base monthly immigration | 4 people/house | estimated |
| housing | Immigration sensitivity | maximum of 1 and 4 + difficulty-specific tax sentiment people/house/month | estimated |
| economy | Starter port treasury | 4250 drachmas | estimated |
| economy | Sandbox grant | 100000 drachmas | estimated |
| time | Starting year in starter port | 700 BC | estimated |
| production | Wheat harvest | 12 loads in July | estimated |
| production | Onion harvest | 9 loads in April | estimated |
| production | Carrot harvest | 9 loads in October | estimated |
| production | Fishing production | 2 loads/month | estimated |
| production | Grove collection radius | 8 Manhattan tiles | estimated |
| production | Storage capacity per good | 32 loads/connected storage building | estimated |
| production | Fleece and olives | 2 loads/month | estimated |
| production | Oil and armor conversion | 1 input per output | estimated |
| economy | Monthly wage divisor at standard wages | 8 staff/drachma | estimated |
| economy | Tax calculation | population × tax percent × housing multiplier / 100 monthly | estimated |
| walkers | Water and food coverage | 12 months | estimated |
| walkers | Fleece and oil coverage | 16 months | estimated |
| city hazards | Civic risk failure threshold | 500 risk points | estimated |
| faith | Prayer cooldown | 12 months | estimated |
| defense | Raid period | 24 months | estimated |
| settlement | Goal 1 | 320 residents | estimated |
| settlement | Goal 2 | 32 food loads | estimated |
| settlement | Goal 3 | 6000 drachmas | estimated |
| graphics | Display target | 120 frames/s | estimated |
| housing | Household unloading time | 1400 simulation milliseconds | estimated |
| Zeus and Europa | Starting treasury | 5000 drachmas | data1.cab/Executable/Adventures/#Zeus and Europa.pak offset 7172 |
| Zeus and Europa | Starting year | 1150 BC | data1.cab/Executable/Adventures/#Zeus and Europa.pak offset 7140 |
| Zeus and Europa | Founding of Thebes goal 1 | 1000 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 1 |
| Zeus and Europa | The Serpent goal 1 | 48 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 1 |
| Zeus and Europa | Ares' City goal 1 | 1 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 1 |
| Zeus and Europa | Ares' City goal 2 | 50 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 2 |
| Zeus and Europa | Ares' City goal 3 | 30 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 3 |
| Zeus and Europa | Ares' City goal 4 | 25 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 4 |
| Zeus and Europa | The Wedding Present goal 1 | 1 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 1 |
| Zeus and Europa | The Wedding Present goal 2 | 2 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 2 |
| Zeus and Europa | The Wine Crisis goal 1 | 1 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 1 |
| Zeus and Europa | The Wine Crisis goal 2 | 3 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 2 |
| Zeus and Europa | The Maenads' Rampage goal 1 | 11 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 1 |
| Zeus and Europa | The Maenads' Rampage goal 2 | 1 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 2 |
| Zeus and Europa | The Maenads' Rampage goal 3 | 2000 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 3 |
| Zeus and Europa | The Maenads' Rampage goal 4 | 4000 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 4 |
| Zeus and Europa | The Pretender to the Throne goal 1 | 1 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 1 |
| Zeus and Europa | The Pretender to the Throne goal 2 | 1 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 2 |
| Zeus and Europa | The Pretender to the Throne goal 3 | 1 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 3 |
| Zeus and Europa | The Pretender to the Throne goal 4 | 4 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 4 |
| Zeus and Europa | The Pretender to the Throne goal 5 | 100 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 5 |
| Zeus and Europa | Wheat price | 30 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 7 |
| Zeus and Europa | Fleece price | 60 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 13 |
| Zeus and Europa | Olives price | 38 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 12 |
| Zeus and Europa | Olive oil price | 145 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 17 |
| Zeus and Europa | Timber price | 75 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 8 |
| Zeus and Europa | Marble price | 84 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 10 |
| Zeus and Europa | Bronze price | 110 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 9 |
| Zeus and Europa | Armor price | 200 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 15 |
| Zeus and Europa | Grapes price | 42 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 11 |
| Zeus and Europa | Wine price | 160 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 18 |
| Zeus and Europa | Sculpture price | 640 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 16 |
| Zeus and Europa | Fish price | 36 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 2 |
| Zeus and Europa | Cheese price | 45 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 4 |
| Zeus and Europa | Onions price | 40 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 6 |
| Zeus and Europa | Carrots price | 40 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 5 |
| Zeus and Europa | Meat price | 45 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 3 |
| Zeus and Europa | Sea urchins price | 36 dr/load | data1.cab/Executable/Adventures/#Zeus and Europa.pak parent MAPS block 21, index 1 |
| Zeus and Europa colony 1 | Starting treasury | 5000 drachmas | data1.cab/Executable/Adventures/#Zeus and Europa.pak offset 7172 |
| Zeus and Europa colony 1 | Starting year | 1150 BC | data1.cab/Executable/Adventures/#Zeus and Europa.pak offset 7140 |
| Zeus and Europa colony 1 | The Cretan Princess goal 1 | 30 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 1 |
| Zeus and Europa colony 1 | The Cretan Princess goal 2 | 30 goal units | data1.cab/Executable/Adventures/#Zeus and Europa.pak V5 episode goal record 2 |
| Perseus and Medusa | Starting treasury | 10000 drachmas | data1.cab/Executable/Adventures/&Perseus and Medusa.pak offset 7172 |
| Perseus and Medusa | Starting year | 3000 BC | data1.cab/Executable/Adventures/&Perseus and Medusa.pak offset 7140 |
| Perseus and Medusa | A New Way of Life goal 1 | 500 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 1 |
| Perseus and Medusa | A New Way of Life goal 2 | 20 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 2 |
| Perseus and Medusa | A New Way of Life goal 3 | 500 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 3 |
| Perseus and Medusa | The City Grows goal 1 | 640 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 1 |
| Perseus and Medusa | The City Grows goal 2 | 48 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 2 |
| Perseus and Medusa | The City Grows goal 3 | 12 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 3 |
| Perseus and Medusa | The Hero Perseus goal 1 | 1 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 1 |
| Perseus and Medusa | The Hero Perseus goal 2 | 1 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 2 |
| Perseus and Medusa | The Hero Perseus goal 3 | 48 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 3 |
| Perseus and Medusa | The Hero Perseus goal 4 | 24 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 4 |
| Perseus and Medusa | The Gorgon, or The Bad Hair Day goal 1 | 4 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 1 |
| Perseus and Medusa | The Gorgon, or The Bad Hair Day goal 2 | 4500 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 2 |
| Perseus and Medusa | The Gorgon, or The Bad Hair Day goal 3 | 10000 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 3 |
| Perseus and Medusa | The Gorgon, or The Bad Hair Day goal 4 | 16 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 4 |
| Perseus and Medusa | The Gorgon, or The Bad Hair Day goal 5 | 32 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 5 |
| Perseus and Medusa | The Gorgon, or The Bad Hair Day goal 6 | 1 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 6 |
| Perseus and Medusa | Wheat price | 30 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 7 |
| Perseus and Medusa | Fleece price | 60 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 13 |
| Perseus and Medusa | Olives price | 38 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 12 |
| Perseus and Medusa | Olive oil price | 145 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 17 |
| Perseus and Medusa | Timber price | 75 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 8 |
| Perseus and Medusa | Marble price | 84 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 10 |
| Perseus and Medusa | Bronze price | 110 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 9 |
| Perseus and Medusa | Armor price | 200 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 15 |
| Perseus and Medusa | Grapes price | 42 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 11 |
| Perseus and Medusa | Wine price | 160 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 18 |
| Perseus and Medusa | Sculpture price | 640 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 16 |
| Perseus and Medusa | Fish price | 36 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 2 |
| Perseus and Medusa | Cheese price | 45 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 4 |
| Perseus and Medusa | Onions price | 40 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 6 |
| Perseus and Medusa | Carrots price | 40 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 5 |
| Perseus and Medusa | Meat price | 45 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 3 |
| Perseus and Medusa | Sea urchins price | 36 dr/load | data1.cab/Executable/Adventures/&Perseus and Medusa.pak parent MAPS block 21, index 1 |
| Perseus and Medusa colony 1 | Starting treasury | 10000 drachmas | data1.cab/Executable/Adventures/&Perseus and Medusa.pak offset 7172 |
| Perseus and Medusa colony 1 | Starting year | 3000 BC | data1.cab/Executable/Adventures/&Perseus and Medusa.pak offset 7140 |
| Perseus and Medusa colony 1 | Artemis' Revenge goal 1 | 1 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 1 |
| Perseus and Medusa colony 1 | Artemis' Revenge goal 2 | 1 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 2 |
| Perseus and Medusa colony 1 | Artemis' Revenge goal 3 | 500 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 3 |
| Perseus and Medusa colony 1 | Artemis' Revenge goal 4 | 8 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 4 |
| Perseus and Medusa colony 2 | Starting treasury | 10000 drachmas | data1.cab/Executable/Adventures/&Perseus and Medusa.pak offset 7172 |
| Perseus and Medusa colony 2 | Starting year | 3000 BC | data1.cab/Executable/Adventures/&Perseus and Medusa.pak offset 7140 |
| Perseus and Medusa colony 2 | The Eastern Frontier goal 1 | 1 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 1 |
| Perseus and Medusa colony 2 | The Eastern Frontier goal 2 | 1 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 2 |
| Perseus and Medusa colony 2 | The Eastern Frontier goal 3 | 1 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 3 |
| Perseus and Medusa colony 2 | The Eastern Frontier goal 4 | 16 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 4 |
| Perseus and Medusa colony 2 | The Eastern Frontier goal 5 | 24 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 5 |
| Perseus and Medusa colony 2 | The Eastern Frontier goal 6 | 8 goal units | data1.cab/Executable/Adventures/&Perseus and Medusa.pak V5 episode goal record 6 |
| Athens through the Ages | Starting treasury | 15000 drachmas | data1.cab/Executable/Adventures/@Athens through the Ages.pak offset 7172 |
| Athens through the Ages | Starting year | 800 BC | data1.cab/Executable/Adventures/@Athens through the Ages.pak offset 7140 |
| Athens through the Ages | Unlikely Beginnings goal 1 | 12 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 1 |
| Athens through the Ages | Unlikely Beginnings goal 2 | 12 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 2 |
| Athens through the Ages | Unlikely Beginnings goal 3 | 500 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 3 |
| Athens through the Ages | Breaking the Bonds goal 1 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 1 |
| Athens through the Ages | Breaking the Bonds goal 2 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 2 |
| Athens through the Ages | Breaking the Bonds goal 3 | 4 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 3 |
| Athens through the Ages | Breaking the Bonds goal 4 | 10 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 4 |
| Athens through the Ages | Revolt in Ionia goal 1 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 1 |
| Athens through the Ages | Revolt in Ionia goal 2 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 2 |
| Athens through the Ages | Revolt in Ionia goal 3 | 3 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 3 |
| Athens through the Ages | Revolt in Ionia goal 4 | 960 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 4 |
| Athens through the Ages | Revolt in Ionia goal 5 | 480 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 5 |
| Athens through the Ages | Vengeance goal 1 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 1 |
| Athens through the Ages | Vengeance goal 2 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 2 |
| Athens through the Ages | Vengeance goal 3 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 3 |
| Athens through the Ages | A Bride for a Hero goal 1 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 1 |
| Athens through the Ages | A Bride for a Hero goal 2 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 2 |
| Athens through the Ages | A Bride for a Hero goal 3 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 3 |
| Athens through the Ages | A Bride for a Hero goal 4 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 4 |
| Athens through the Ages | A Bride for a Hero goal 5 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 5 |
| Athens through the Ages | A Bride for a Hero goal 6 | 960 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 6 |
| Athens through the Ages | The Hero's Habit goal 1 | 3 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 1 |
| Athens through the Ages | The Hero's Habit goal 2 | 5000 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 2 |
| Athens through the Ages | The Hero's Habit goal 3 | 200 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 3 |
| Athens through the Ages | The Hero's Habit goal 4 | 2400 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 4 |
| Athens through the Ages | The Hero's Habit goal 5 | 2500 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 5 |
| Athens through the Ages | The Hero's Habit goal 6 | 1 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 6 |
| Athens through the Ages | Wheat price | 30 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 7 |
| Athens through the Ages | Fleece price | 60 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 13 |
| Athens through the Ages | Olives price | 38 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 12 |
| Athens through the Ages | Olive oil price | 145 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 17 |
| Athens through the Ages | Timber price | 75 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 8 |
| Athens through the Ages | Marble price | 84 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 10 |
| Athens through the Ages | Bronze price | 110 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 9 |
| Athens through the Ages | Armor price | 200 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 15 |
| Athens through the Ages | Grapes price | 42 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 11 |
| Athens through the Ages | Wine price | 160 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 18 |
| Athens through the Ages | Sculpture price | 640 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 16 |
| Athens through the Ages | Fish price | 36 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 2 |
| Athens through the Ages | Cheese price | 45 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 4 |
| Athens through the Ages | Onions price | 40 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 6 |
| Athens through the Ages | Carrots price | 40 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 5 |
| Athens through the Ages | Meat price | 45 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 3 |
| Athens through the Ages | Sea urchins price | 36 dr/load | data1.cab/Executable/Adventures/@Athens through the Ages.pak parent MAPS block 21, index 1 |
| Athens through the Ages colony 1 | Starting treasury | 15000 drachmas | data1.cab/Executable/Adventures/@Athens through the Ages.pak offset 7172 |
| Athens through the Ages colony 1 | Starting year | 800 BC | data1.cab/Executable/Adventures/@Athens through the Ages.pak offset 7140 |
| Athens through the Ages colony 1 | The Silver Mines goal 1 | 7500 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 1 |
| Athens through the Ages colony 1 | The Silver Mines goal 2 | 1500 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 2 |
| Athens through the Ages colony 1 | The Silver Mines goal 3 | 8 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 3 |
| Athens through the Ages colony 2 | Starting treasury | 15000 drachmas | data1.cab/Executable/Adventures/@Athens through the Ages.pak offset 7172 |
| Athens through the Ages colony 2 | Starting year | 800 BC | data1.cab/Executable/Adventures/@Athens through the Ages.pak offset 7140 |
| Athens through the Ages colony 2 | Land of Plenty goal 1 | 12 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 1 |
| Athens through the Ages colony 2 | Land of Plenty goal 2 | 16 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 2 |
| Athens through the Ages colony 2 | Land of Plenty goal 3 | 16 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 3 |
| Athens through the Ages colony 2 | Land of Plenty goal 4 | 24 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 4 |
| Athens through the Ages colony 2 | Land of Plenty goal 5 | 24 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 5 |
| Athens through the Ages colony 2 | Land of Plenty goal 6 | 32 goal units | data1.cab/Executable/Adventures/@Athens through the Ages.pak V5 episode goal record 6 |
| The Voyages of Jason | Starting treasury | 5000 drachmas | data1.cab/Executable/Adventures/[The Voyages of Jason.pak offset 7172 |
| The Voyages of Jason | Starting year | 1409 BC | data1.cab/Executable/Adventures/[The Voyages of Jason.pak offset 7140 |
| The Voyages of Jason | Rescuing a Hero goal 1 | 1 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 1 |
| The Voyages of Jason | Rescuing a Hero goal 2 | 1 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 2 |
| The Voyages of Jason | Rescuing a Hero goal 3 | 3000 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 3 |
| The Voyages of Jason | Return of Theseus goal 1 | 1 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 1 |
| The Voyages of Jason | Return of Theseus goal 2 | 1 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 2 |
| The Voyages of Jason | A New Hero Arrives goal 1 | 1 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 1 |
| The Voyages of Jason | A New Hero Arrives goal 2 | 5000 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 2 |
| The Voyages of Jason | A New Hero Arrives goal 3 | 24 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 3 |
| The Voyages of Jason | A New Hero Arrives goal 4 | 24 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 4 |
| The Voyages of Jason | A New Hero Arrives goal 5 | 24 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 5 |
| The Voyages of Jason | Iolcus Thrives goal 1 | 4 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 1 |
| The Voyages of Jason | Iolcus Thrives goal 2 | 1 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 2 |
| The Voyages of Jason | Iolcus Thrives goal 3 | 4000 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 3 |
| The Voyages of Jason | Iolcus Thrives goal 4 | 10000 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 4 |
| The Voyages of Jason | Iolcus Thrives goal 5 | 72 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 5 |
| The Voyages of Jason | Wheat price | 30 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 7 |
| The Voyages of Jason | Fleece price | 60 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 13 |
| The Voyages of Jason | Olives price | 38 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 12 |
| The Voyages of Jason | Olive oil price | 145 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 17 |
| The Voyages of Jason | Timber price | 75 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 8 |
| The Voyages of Jason | Marble price | 84 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 10 |
| The Voyages of Jason | Bronze price | 110 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 9 |
| The Voyages of Jason | Armor price | 200 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 15 |
| The Voyages of Jason | Grapes price | 42 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 11 |
| The Voyages of Jason | Wine price | 160 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 18 |
| The Voyages of Jason | Sculpture price | 640 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 16 |
| The Voyages of Jason | Fish price | 36 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 2 |
| The Voyages of Jason | Cheese price | 45 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 4 |
| The Voyages of Jason | Onions price | 40 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 6 |
| The Voyages of Jason | Carrots price | 40 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 5 |
| The Voyages of Jason | Meat price | 45 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 3 |
| The Voyages of Jason | Sea urchins price | 36 dr/load | data1.cab/Executable/Adventures/[The Voyages of Jason.pak parent MAPS block 21, index 1 |
| The Voyages of Jason colony 1 | Starting treasury | 5000 drachmas | data1.cab/Executable/Adventures/[The Voyages of Jason.pak offset 7172 |
| The Voyages of Jason colony 1 | Starting year | 1409 BC | data1.cab/Executable/Adventures/[The Voyages of Jason.pak offset 7140 |
| The Voyages of Jason colony 1 | The Way of the Sickle goal 1 | 1 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 1 |
| The Voyages of Jason colony 1 | The Way of the Sickle goal 2 | 32 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 2 |
| The Voyages of Jason colony 1 | The Way of the Sickle goal 3 | 32 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 3 |
| The Voyages of Jason colony 1 | The Way of the Sickle goal 4 | 16 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 4 |
| The Voyages of Jason colony 2 | Starting treasury | 5000 drachmas | data1.cab/Executable/Adventures/[The Voyages of Jason.pak offset 7172 |
| The Voyages of Jason colony 2 | Starting year | 1409 BC | data1.cab/Executable/Adventures/[The Voyages of Jason.pak offset 7140 |
| The Voyages of Jason colony 2 | The Way of the Sword goal 1 | 2 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 1 |
| The Voyages of Jason colony 2 | The Way of the Sword goal 2 | 12 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 2 |
| The Voyages of Jason colony 2 | The Way of the Sword goal 3 | 36 goal units | data1.cab/Executable/Adventures/[The Voyages of Jason.pak V5 episode goal record 3 |
| Hercules Labors | Starting treasury | 9500 drachmas | data1.cab/Executable/Adventures/]Hercules Labors.pak offset 7172 |
| Hercules Labors | Starting year | 500 BC | data1.cab/Executable/Adventures/]Hercules Labors.pak offset 7140 |
| Hercules Labors | The Labors Begin goal 1 | 30 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 1 |
| Hercules Labors | The Labors Begin goal 2 | 250 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 2 |
| Hercules Labors | The Labors Begin goal 3 | 7500 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 3 |
| Hercules Labors | Gods in the World goal 1 | 1 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 1 |
| Hercules Labors | Gods in the World goal 2 | 1 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 2 |
| Hercules Labors | War with the Centaurs goal 1 | 8 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 1 |
| Hercules Labors | War with the Centaurs goal 2 | 2500 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 2 |
| Hercules Labors | The Tables Have Turned goal 1 | 3000 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 1 |
| Hercules Labors | The Tables Have Turned goal 2 | 1 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 2 |
| Hercules Labors | The Tables Have Turned goal 3 | 1 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 3 |
| Hercules Labors | The Tables Have Turned goal 4 | 40 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 4 |
| Hercules Labors | Wheat price | 30 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 7 |
| Hercules Labors | Fleece price | 60 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 13 |
| Hercules Labors | Olives price | 38 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 12 |
| Hercules Labors | Olive oil price | 145 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 17 |
| Hercules Labors | Timber price | 75 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 8 |
| Hercules Labors | Marble price | 72 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 10 |
| Hercules Labors | Bronze price | 105 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 9 |
| Hercules Labors | Armor price | 195 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 15 |
| Hercules Labors | Grapes price | 42 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 11 |
| Hercules Labors | Wine price | 160 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 18 |
| Hercules Labors | Sculpture price | 640 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 16 |
| Hercules Labors | Fish price | 36 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 2 |
| Hercules Labors | Cheese price | 45 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 4 |
| Hercules Labors | Onions price | 40 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 6 |
| Hercules Labors | Carrots price | 40 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 5 |
| Hercules Labors | Meat price | 45 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 3 |
| Hercules Labors | Sea urchins price | 36 dr/load | data1.cab/Executable/Adventures/]Hercules Labors.pak parent MAPS block 21, index 1 |
| Hercules Labors colony 1 | Starting treasury | 9500 drachmas | data1.cab/Executable/Adventures/]Hercules Labors.pak offset 7172 |
| Hercules Labors colony 1 | Starting year | 500 BC | data1.cab/Executable/Adventures/]Hercules Labors.pak offset 7140 |
| Hercules Labors colony 1 | The Amazon World goal 1 | 1 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 1 |
| Hercules Labors colony 1 | The Amazon World goal 2 | 18 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 2 |
| Hercules Labors colony 1 | The Amazon World goal 3 | 8 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 3 |
| Hercules Labors colony 2 | Starting treasury | 9500 drachmas | data1.cab/Executable/Adventures/]Hercules Labors.pak offset 7172 |
| Hercules Labors colony 2 | Starting year | 500 BC | data1.cab/Executable/Adventures/]Hercules Labors.pak offset 7140 |
| Hercules Labors colony 2 | The Hydra goal 1 | 1 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 1 |
| Hercules Labors colony 2 | The Hydra goal 2 | 1 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 2 |
| Hercules Labors colony 3 | Starting treasury | 9500 drachmas | data1.cab/Executable/Adventures/]Hercules Labors.pak offset 7172 |
| Hercules Labors colony 3 | Starting year | 500 BC | data1.cab/Executable/Adventures/]Hercules Labors.pak offset 7140 |
| Hercules Labors colony 3 | The Fallen God goal 1 | 2000 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 1 |
| Hercules Labors colony 3 | The Fallen God goal 2 | 1 goal units | data1.cab/Executable/Adventures/]Hercules Labors.pak V5 episode goal record 2 |
| The Peloponnesian War | Starting treasury | 7500 drachmas | data1.cab/Executable/Adventures/^The Peloponnesian War.pak offset 7172 |
| The Peloponnesian War | Starting year | 500 BC | data1.cab/Executable/Adventures/^The Peloponnesian War.pak offset 7140 |
| The Peloponnesian War | A Kingdom Reborn goal 1 | 800 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 1 |
| The Peloponnesian War | Sparta on the Rise goal 1 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 1 |
| The Peloponnesian War | Sparta on the Rise goal 2 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 2 |
| The Peloponnesian War | War with Persia goal 1 | 20 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 1 |
| The Peloponnesian War | War with Persia goal 2 | 20 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 2 |
| The Peloponnesian War | War with Persia goal 3 | 2 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 3 |
| The Peloponnesian War | War with Persia goal 4 | 80 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 4 |
| The Peloponnesian War | All Out War goal 1 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 1 |
| The Peloponnesian War | All Out War goal 2 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 2 |
| The Peloponnesian War | All Out War goal 3 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 3 |
| The Peloponnesian War | All Out War goal 4 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 4 |
| The Peloponnesian War | All Out War goal 5 | 50 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 5 |
| The Peloponnesian War | Wheat price | 40 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 7 |
| The Peloponnesian War | Fleece price | 60 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 13 |
| The Peloponnesian War | Olives price | 38 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 12 |
| The Peloponnesian War | Olive oil price | 145 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 17 |
| The Peloponnesian War | Timber price | 75 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 8 |
| The Peloponnesian War | Marble price | 84 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 10 |
| The Peloponnesian War | Bronze price | 110 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 9 |
| The Peloponnesian War | Armor price | 200 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 15 |
| The Peloponnesian War | Grapes price | 42 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 11 |
| The Peloponnesian War | Wine price | 160 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 18 |
| The Peloponnesian War | Sculpture price | 640 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 16 |
| The Peloponnesian War | Fish price | 36 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 2 |
| The Peloponnesian War | Cheese price | 45 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 4 |
| The Peloponnesian War | Onions price | 40 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 6 |
| The Peloponnesian War | Carrots price | 40 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 5 |
| The Peloponnesian War | Meat price | 45 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 3 |
| The Peloponnesian War | Sea urchins price | 36 dr/load | data1.cab/Executable/Adventures/^The Peloponnesian War.pak parent MAPS block 21, index 1 |
| The Peloponnesian War colony 1 | Starting treasury | 7500 drachmas | data1.cab/Executable/Adventures/^The Peloponnesian War.pak offset 7172 |
| The Peloponnesian War colony 1 | Starting year | 500 BC | data1.cab/Executable/Adventures/^The Peloponnesian War.pak offset 7140 |
| The Peloponnesian War colony 1 | The First Skirmishes goal 1 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 1 |
| The Peloponnesian War colony 1 | The First Skirmishes goal 2 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 2 |
| The Peloponnesian War colony 2 | Starting treasury | 7500 drachmas | data1.cab/Executable/Adventures/^The Peloponnesian War.pak offset 7172 |
| The Peloponnesian War colony 2 | Starting year | 500 BC | data1.cab/Executable/Adventures/^The Peloponnesian War.pak offset 7140 |
| The Peloponnesian War colony 2 | The First Skirmishes goal 1 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 1 |
| The Peloponnesian War colony 2 | The First Skirmishes goal 2 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 2 |
| The Peloponnesian War colony 2 | The First Skirmishes goal 3 | 1 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 3 |
| The Peloponnesian War colony 2 | The First Skirmishes goal 4 | 2 goal units | data1.cab/Executable/Adventures/^The Peloponnesian War.pak V5 episode goal record 4 |
| bigcity | Tutorial - Big City Parent intro 1 goal 1 | 8 goal units | data1.cab/Executable/Adventures/bigcity.pak V5 tutorial episode goal record 1 |
| colony | Tutorial: Preparing for the Colony goal 1 | 8 goal units | data1.cab/Executable/Adventures/colony.pak V5 tutorial episode goal record 1 |
| colony | Tutorial - Colonies Parent intro 2 goal 1 | 4 goal units | data1.cab/Executable/Adventures/colony.pak V5 tutorial episode goal record 1 |
| colony colony 1 | Tutorial: Establishing the Colony goal 1 | 16 goal units | data1.cab/Executable/Adventures/colony.pak V5 tutorial episode goal record 1 |
| colony colony 1 | Tutorial: Establishing the Colony goal 2 | 8 goal units | data1.cab/Executable/Adventures/colony.pak V5 tutorial episode goal record 2 |
| colony colony 1 | Tutorial: Establishing the Colony goal 3 | 100 goal units | data1.cab/Executable/Adventures/colony.pak V5 tutorial episode goal record 3 |
| firstcity | Tutorial: Build a City goal 1 | 50 goal units | data1.cab/Executable/Adventures/firstcity.pak V5 tutorial episode goal record 1 |
| palace | Tutorial: The Palace goal 1 | 1 goal units | data1.cab/Executable/Adventures/palace.pak V5 tutorial episode goal record 1 |
| peacewar | Tutorial - Peace and War Parent intro 1 goal 1 | 8 goal units | data1.cab/Executable/Adventures/peacewar.pak V5 tutorial episode goal record 1 |
| peacewar | Tutorial - Peace and War Parent intro 1 goal 1 | 1 goal units | data1.cab/Executable/Adventures/peacewar.pak V5 tutorial episode goal record 1 |
| sanctuary | Mythology: Building a Sanctuary goal 1 | 1 goal units | data1.cab/Executable/Adventures/sanctuary.pak V5 tutorial episode goal record 1 |
| sanctuary | Mythology: Building a Sanctuary goal 1 | 1 goal units | data1.cab/Executable/Adventures/sanctuary.pak V5 tutorial episode goal record 1 |
| trade | Tutorial - Trade Parent intro 1 goal 1 | 500 goal units | data1.cab/Executable/Adventures/trade.pak V5 tutorial episode goal record 1 |
| warrior | Tutorial: The Warrior Society goal 1 | 1 goal units | data1.cab/Executable/Adventures/warrior.pak V5 tutorial episode goal record 1 |
| The Trojan War | Starting treasury | 4000 drachmas | data1.cab/Executable/Adventures/{The Trojan War.pak offset 7172 |
| The Trojan War | Starting year | 1239 BC | data1.cab/Executable/Adventures/{The Trojan War.pak offset 7140 |
| The Trojan War | The Oath goal 1 | 64 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 1 |
| The Trojan War | The Oath goal 2 | 16 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 2 |
| The Trojan War | The Oath goal 3 | 1000 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 3 |
| The Trojan War | The Oath goal 4 | 5000 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 4 |
| The Trojan War | The Beauty Contest goal 1 | 32 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 1 |
| The Trojan War | The Beauty Contest goal 2 | 16 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 2 |
| The Trojan War | The Beauty Contest goal 3 | 16 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 3 |
| The Trojan War | The Beauty Contest goal 4 | 64 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 4 |
| The Trojan War | The Beauty Contest goal 5 | 12 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 5 |
| The Trojan War | The Beauty Contest goal 6 | 15000 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 6 |
| The Trojan War | The Hero Odysseus goal 1 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 1 |
| The Trojan War | The Hero Odysseus goal 2 | 16 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 2 |
| The Trojan War | The Hero Odysseus goal 3 | 32 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 3 |
| The Trojan War | The Hero Odysseus goal 4 | 16 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 4 |
| The Trojan War | The Hero Odysseus goal 5 | 64 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 5 |
| The Trojan War | The Hero Odysseus goal 6 | 24 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 6 |
| The Trojan War | The Ingenious Plot goal 1 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 1 |
| The Trojan War | The Ingenious Plot goal 2 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 2 |
| The Trojan War | The Ingenious Plot goal 3 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 3 |
| The Trojan War | The Ingenious Plot goal 4 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 4 |
| The Trojan War | The Ingenious Plot goal 5 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 5 |
| The Trojan War | The Ingenious Plot goal 6 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 6 |
| The Trojan War | Wheat price | 30 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 7 |
| The Trojan War | Fleece price | 60 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 13 |
| The Trojan War | Olives price | 38 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 12 |
| The Trojan War | Olive oil price | 145 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 17 |
| The Trojan War | Timber price | 75 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 8 |
| The Trojan War | Marble price | 84 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 10 |
| The Trojan War | Bronze price | 110 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 9 |
| The Trojan War | Armor price | 200 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 15 |
| The Trojan War | Grapes price | 42 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 11 |
| The Trojan War | Wine price | 160 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 18 |
| The Trojan War | Sculpture price | 640 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 16 |
| The Trojan War | Fish price | 36 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 2 |
| The Trojan War | Cheese price | 45 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 4 |
| The Trojan War | Onions price | 40 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 6 |
| The Trojan War | Carrots price | 40 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 5 |
| The Trojan War | Meat price | 45 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 3 |
| The Trojan War | Sea urchins price | 36 dr/load | data1.cab/Executable/Adventures/{The Trojan War.pak parent MAPS block 21, index 1 |
| The Trojan War colony 1 | Starting treasury | 4000 drachmas | data1.cab/Executable/Adventures/{The Trojan War.pak offset 7172 |
| The Trojan War colony 1 | Starting year | 1239 BC | data1.cab/Executable/Adventures/{The Trojan War.pak offset 7140 |
| The Trojan War colony 1 | Achilles the Warrior goal 1 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 1 |
| The Trojan War colony 1 | Achilles the Warrior goal 2 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 2 |
| The Trojan War colony 1 | Achilles the Warrior goal 3 | 32 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 3 |
| The Trojan War colony 1 | Achilles the Warrior goal 4 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 4 |
| The Trojan War colony 1 | Achilles the Warrior goal 5 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 5 |
| The Trojan War colony 2 | Starting treasury | 4000 drachmas | data1.cab/Executable/Adventures/{The Trojan War.pak offset 7172 |
| The Trojan War colony 2 | Starting year | 1239 BC | data1.cab/Executable/Adventures/{The Trojan War.pak offset 7140 |
| The Trojan War colony 2 | The Great God Zeus goal 1 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 1 |
| The Trojan War colony 2 | The Great God Zeus goal 2 | 1 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 2 |
| The Trojan War colony 2 | The Great God Zeus goal 3 | 2000 goal units | data1.cab/Executable/Adventures/{The Trojan War.pak V5 episode goal record 3 |
| Open Play Economic | Starting treasury | 15000 drachmas | data1.cab/Executable/Adventures/}Open Play Economic.pak offset 7172 |
| Open Play Economic | Starting year | 1200 BC | data1.cab/Executable/Adventures/}Open Play Economic.pak offset 7140 |
| Open Play Economic | The Emporium goal 1 | 8 goal units | data1.cab/Executable/Adventures/}Open Play Economic.pak V5 episode goal record 1 |
| Open Play Economic | The Emporium goal 2 | 8 goal units | data1.cab/Executable/Adventures/}Open Play Economic.pak V5 episode goal record 2 |
| Open Play Economic | Growing Prosperity goal 1 | 8 goal units | data1.cab/Executable/Adventures/}Open Play Economic.pak V5 episode goal record 1 |
| Open Play Economic | Growing Prosperity goal 2 | 8 goal units | data1.cab/Executable/Adventures/}Open Play Economic.pak V5 episode goal record 2 |
| Open Play Economic | Wheat price | 30 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 7 |
| Open Play Economic | Fleece price | 60 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 13 |
| Open Play Economic | Olives price | 38 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 12 |
| Open Play Economic | Olive oil price | 145 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 17 |
| Open Play Economic | Timber price | 75 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 8 |
| Open Play Economic | Marble price | 84 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 10 |
| Open Play Economic | Bronze price | 110 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 9 |
| Open Play Economic | Armor price | 200 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 15 |
| Open Play Economic | Grapes price | 42 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 11 |
| Open Play Economic | Wine price | 160 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 18 |
| Open Play Economic | Sculpture price | 640 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 16 |
| Open Play Economic | Fish price | 36 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 2 |
| Open Play Economic | Cheese price | 45 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 4 |
| Open Play Economic | Onions price | 40 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 6 |
| Open Play Economic | Carrots price | 40 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 5 |
| Open Play Economic | Meat price | 45 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 3 |
| Open Play Economic | Sea urchins price | 36 dr/load | data1.cab/Executable/Adventures/}Open Play Economic.pak parent MAPS block 21, index 1 |
| Open Play Economic colony 1 | Starting treasury | 15000 drachmas | data1.cab/Executable/Adventures/}Open Play Economic.pak offset 7172 |
| Open Play Economic colony 1 | Starting year | 1200 BC | data1.cab/Executable/Adventures/}Open Play Economic.pak offset 7140 |
| Open Play Economic colony 1 | The Shining City goal 1 | 8 goal units | data1.cab/Executable/Adventures/}Open Play Economic.pak V5 episode goal record 1 |
| Open Play Economic colony 2 | Starting treasury | 15000 drachmas | data1.cab/Executable/Adventures/}Open Play Economic.pak offset 7172 |
| Open Play Economic colony 2 | Starting year | 1200 BC | data1.cab/Executable/Adventures/}Open Play Economic.pak offset 7140 |
| Open Play Economic colony 2 | The Breadbasket goal 1 | 8 goal units | data1.cab/Executable/Adventures/}Open Play Economic.pak V5 episode goal record 1 |
| Open Play Military | Starting treasury | 15000 drachmas | data1.cab/Executable/Adventures/}Open Play Military.pak offset 7172 |
| Open Play Military | Starting year | 1000 BC | data1.cab/Executable/Adventures/}Open Play Military.pak offset 7140 |
| Open Play Military | The Upstart goal 1 | 12 goal units | data1.cab/Executable/Adventures/}Open Play Military.pak V5 episode goal record 1 |
| Open Play Military | The Upstart goal 2 | 12 goal units | data1.cab/Executable/Adventures/}Open Play Military.pak V5 episode goal record 2 |
| Open Play Military | Wheat price | 30 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 7 |
| Open Play Military | Fleece price | 60 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 13 |
| Open Play Military | Olives price | 38 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 12 |
| Open Play Military | Olive oil price | 145 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 17 |
| Open Play Military | Timber price | 75 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 8 |
| Open Play Military | Marble price | 84 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 10 |
| Open Play Military | Bronze price | 110 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 9 |
| Open Play Military | Armor price | 200 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 15 |
| Open Play Military | Grapes price | 42 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 11 |
| Open Play Military | Wine price | 160 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 18 |
| Open Play Military | Sculpture price | 640 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 16 |
| Open Play Military | Fish price | 36 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 2 |
| Open Play Military | Cheese price | 45 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 4 |
| Open Play Military | Onions price | 40 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 6 |
| Open Play Military | Carrots price | 40 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 5 |
| Open Play Military | Meat price | 45 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 3 |
| Open Play Military | Sea urchins price | 36 dr/load | data1.cab/Executable/Adventures/}Open Play Military.pak parent MAPS block 21, index 1 |
| Open Play Military colony 1 | Starting treasury | 15000 drachmas | data1.cab/Executable/Adventures/}Open Play Military.pak offset 7172 |
| Open Play Military colony 1 | Starting year | 1000 BC | data1.cab/Executable/Adventures/}Open Play Military.pak offset 7140 |
| Open Play Military colony 1 | The Great Forest goal 1 | 12 goal units | data1.cab/Executable/Adventures/}Open Play Military.pak V5 episode goal record 1 |
| Open Play Sandbox | Starting treasury | 15000 drachmas | data1.cab/Executable/Adventures/}Open Play Sandbox.pak offset 7172 |
| Open Play Sandbox | Starting year | 1000 BC | data1.cab/Executable/Adventures/}Open Play Sandbox.pak offset 7140 |
| Open Play Sandbox | Wheat price | 30 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 7 |
| Open Play Sandbox | Fleece price | 60 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 13 |
| Open Play Sandbox | Olives price | 38 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 12 |
| Open Play Sandbox | Olive oil price | 145 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 17 |
| Open Play Sandbox | Timber price | 75 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 8 |
| Open Play Sandbox | Marble price | 84 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 10 |
| Open Play Sandbox | Bronze price | 110 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 9 |
| Open Play Sandbox | Armor price | 200 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 15 |
| Open Play Sandbox | Grapes price | 42 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 11 |
| Open Play Sandbox | Wine price | 160 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 18 |
| Open Play Sandbox | Sculpture price | 640 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 16 |
| Open Play Sandbox | Fish price | 36 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 2 |
| Open Play Sandbox | Cheese price | 45 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 4 |
| Open Play Sandbox | Onions price | 40 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 6 |
| Open Play Sandbox | Carrots price | 40 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 5 |
| Open Play Sandbox | Meat price | 45 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 3 |
| Open Play Sandbox | Sea urchins price | 36 dr/load | data1.cab/Executable/Adventures/}Open Play Sandbox.pak parent MAPS block 21, index 1 |
| simulation | Soldiers per tactical group | 8 units | estimated |
| simulation | Monthly risk cap | 500 risk | estimated |
| simulation | Defense tower range | 7 tiles | estimated |
| simulation | Hero petition population | 160 people | estimated |
| simulation | Hero petition cost | 200 dr | estimated |
| simulation | Hero provisions | 4 food loads | estimated |
| simulation | Gift and request amount cap | 5000 units | estimated |
| simulation | Melee reach | 1.4 tiles | estimated |
| simulation | Company combat interval | 1 second | estimated |
| simulation | Economic storage radius for materials | 5 tiles | estimated |
| simulation | Healthy home recovery | 2 health/month | estimated |
| simulation | Unsupplied home decline | 3 health/month | estimated |
| simulation | Ambience sampling interval | 3 seconds | estimated |
| movement | Speed rating 0 | 0 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 1 | 0.25 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 2 | 0.3333333333333333 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 3 | 0.5 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 4 | 0.6666666666666666 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 5 | 0.75 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 6 | 1 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 7 | 1.25 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 8 | 1.3333333333333333 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 9 | 1.5 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 10 | 1.6666666666666667 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 11 | 1.75 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 12 | 2 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 13 | 2.25 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 14 | 2.3333333333333335 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 15 | 2.5 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 16 | 2.6666666666666665 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 17 | 2.75 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| movement | Speed rating 18 | 3 normal walking speed | Model/Figure_model_normal.txt, section 5 |
| patron prayer | Repel an invading army | True  | Zeus_Text.eng, group 132 entry 22 |
| patron prayer | Seafood | True  | Zeus_Text.eng, group 132 entry 23 |
| patron prayer | A granary of grain | True  | Zeus_Text.eng, group 132 entry 24 |
| patron prayer | Heal the city | True  | Zeus_Text.eng, group 132 entry 25 |
| patron prayer | Meat | True  | Zeus_Text.eng, group 132 entry 26 |
| patron prayer | Join a military expedition | True  | Zeus_Text.eng, group 132 entry 27 |
| patron prayer | Fill empty housing | True  | Zeus_Text.eng, group 132 entry 28 |
| patron prayer | Fulfill a supply request | True  | Zeus_Text.eng, group 132 entry 29 |
| patron prayer | Olives and olive oil | True  | Zeus_Text.eng, group 132 entry 30 |
| patron prayer | Defend the city with Talos | True  | Zeus_Text.eng, group 132 entry 31 |
| patron prayer | Wine | True  | Zeus_Text.eng, group 132 entry 32 |
| patron prayer | Drachmas | True  | Zeus_Text.eng, group 132 entry 33 |
| patron prayer | Patron cooldown | 12  | estimated |
| patron prayer | Hades treasury gift | 500  | estimated |
| patron prayer | Craft or wine gift | 12  | estimated |
| patron prayer | Military expedition bonus | 240  | estimated |
| patron prayer | Temple food capacity | 32  | estimated |
| workforce | Staffing sectors | 8 sectors | Zeus_Text.eng, group 50 entries 1–8 |
| workforce | Sector priority settings | None, very low, low, moderate, high, very high  | Zeus_Text.eng, group 50 entries 23–28 |
| workforce | Wage effect | Higher wages attract more workers from the existing population  | ReadMe.txt, Shift labor |
| workforce | Crew release | 100 jobs per trireme wharf | ReadMe.txt, Send your Trireme Workers Home |
| workforce | Participation by wage level | 35, 40, 45, 50, 55 percent of population | estimated |
| workforce | Payroll by wage level | 50, 75, 100, 125, 150 percent of standard payroll | estimated |
| workforce | Staffing during shortages | Fill connected jobs in priority order and share workers proportionally within each priority  | estimated |
| storage | Storage orders | Refuse all incoming goods or adjust each good individually  | ReadMe.txt, General Game Issues |
| diplomacy | Preferred gifts | Goods the recipient needs or buys have more effect  | ReadMe.txt, Hints and Tips |
| diplomacy | Gift types | Goods or drachmas  | ReadMe.txt, Hints and Tips |
| diplomacy | Supply request types | Drachmas, troops and food have resource codes 19, 20 and 21  | Zeus_Text.eng, group 23 entries 19–21 |
| diplomacy | Goods gift favor | One favor per load or two for a preferred good, up to ten loads  | estimated |
| diplomacy | Money gift favor | One favor per 25 drachmas, with a minimum of one and a maximum of twenty  | estimated |
| diplomacy | Aid threshold | 65 favor | estimated |
| diplomacy | Aid shipment | Up to four loads, spending two favor per load received  | estimated |
| diplomacy | Fulfilled request | 8 favor | estimated |
| diplomacy | Relief expedition duration | 3 months | estimated |
| The Broken Route | Founding treasury | 4500 drachmas | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Founding year | 1200 BC | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Starting Olive oil | 3 loads | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Starting Wheat | 8 loads | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Alashiya Bronze · episode 1 | 110 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| Mycenaean campaign observations | Opening bronze | 110 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Alashiya Bronze · episode 2 | 130 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| Mycenaean campaign observations | Shortage bronze | 130 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Alashiya Olive oil · episode 1 | 145 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Alashiya Olive oil · episode 2 | 145 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Kythera Bronze · episode 3 | 130 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| Mycenaean campaign observations | Replacement bronze | 130 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Kythera Olive oil · episode 3 | 145 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Kythera Wheat · episode 3 | 30 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | The Last Cargo · Open Alashiya | 1 route | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | The Last Cargo · Sell oil to Alashiya | 1 load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | The Last Cargo · Buy Alashiyan bronze | 1 load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Fewer Sails · Buy at the higher price | 1 load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | Fewer Sails · Produce local armor | 1 load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | An Empty Berth · Receive Kytheran bronze | 1 load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | An Empty Berth · Dispatch local armor | 4 loads | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| Mycenaean campaign observations | Armor shipment | 4 loads | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Broken Route | An Empty Berth · Keep food at home | 4 loads | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | Founding treasury | 4500 drachmas | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | Founding year | 1200 BC | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | Methone Wheat · episode 1 | 30 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | Methone Fleece · episode 1 | 60 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | Methone Fleece · episode 2 | 60 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | Methone Fleece · episode 3 | 60 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | Methone Olive oil · episode 1 | 145 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | Methone Olive oil · episode 2 | 145 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | Methone Olive oil · episode 3 | 145 drachmas/load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | The Harbor Stores · House residents | 40 residents | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | The Harbor Stores · Serve local fish through the agora | 1 load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | The Harbor Stores · Import coastal wheat | 1 load | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | More Mouths to Feed · House displaced residents | 20 residents | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | More Mouths to Feed · House residents | 60 residents | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | More Mouths to Feed · Gather provisions | 4 loads | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| Mycenaean campaign observations | Provisions sent | 4 loads | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | The Coastal Watch · Repel the Sea Peoples | 1 raid | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | The Coastal Watch · House residents | 60 residents | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| The Coastal Watch | The Coastal Watch · Restore food reserves | 4 loads | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| Mycenaean campaign observations | Displaced wave | 20 residents | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| Mycenaean campaign observations | Lookout warning | 3 city months | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| Mycenaean campaign observations | Sea Peoples landing | 2 soldiers | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| Mycenaean campaign observations | Inland relief | 4 soldiers | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
| Mycenaean campaign observations | Harbor integrity | 100 points | Authored estimate in Assets/Resources/Campaigns/Mycenaean.json |
