This build contains the original game's own files, for the private use of the person who owns the game, on their own computer. It must not be shared or published.

# Aegean Cities

Open **Game** in the **Build** folder. The game starts in Kallipolis, an established coastal town created for this edition. For a first build, extend one of its roads, place common housing alongside it and let a month pass. Right-click to put down the tool, then click the house to see who moved in and which services reach it.

Choose **Menu → Found a city** to start over. Pick an adventure, an original tutorial town, an open-play landscape or a colony. The game includes the terrain from 44 maps, including the seven named adventures. Adventure mode uses episode objectives, available buildings, dates, starting funds and trade prices read from the game files. The selected difficulty changes construction costs, labor requirements, housing and figure ratings. The military and sandbox options also work on other landscapes. Starting a new city requires a second click and leaves the disk save available through **Load saved city**.

## Running a city

- Use the construction tabs on the right. Drag a road or avenue to preview its path. Teal paving shows where it will be built when you release. Red marks tiles you cannot build on or afford. For other buildings, choose a building and click its footprint on the map. Road access connects residents, workplaces and storage. Farms need meadow, wharves need water and resource workers need a source nearby.
- Link a producer, granary and agora by road. Inspect the agora to install vendors. Water bearers and peddlers serve the streets they walk. Roadblocks can keep roaming workers in a neighborhood.
- Inspect a granary or storehouse to see the loads on its shelves. Click a good to switch between accepting and refusing it, or use **Refuse all** and select just the goods you want. Refusing new deliveries leaves existing stock available. Farms, workshops, markets and trading posts use staffed storage on their own road network.
- Open **City ledger** to change taxes and trade goods. Adventures also let you open routes, dispatch expeditions, petition a hero and follow the objectives for the current episode. The **Hear episode account** button plays the original narration in the seven named adventures.
- In an adventure, open **City ledger → Other cities → Gifts & aid** to send goods or drachmas. The recipient gains more favor for goods it buys or has requested. At 65 favor you can ask for up to four loads of an export. In the adventure ledger, a request for troops sends mustered companies away for three months.
- Open **Industry → Workforce** to see vacant jobs and unemployment. During a shortage, raise a sector’s hiring priority to move workers there. Raising wages attracts more workers and increases the monthly payroll. Inspect a trireme wharf to send its crew home or call it back.
- Inspect a staffed sanctuary to ask its patron for help. Inspect the palace to muster defenders, select a company and click a destination. Shift-click adds or removes a company. Ctrl and a number from 1 through 5 assigns a group, and Option with the same number selects it.
- Click **Menu → Save city** to keep your settlement. The save includes the campaign, current episode, treasury, companies, goods and camera position.

## Controls and display

| Action | Control |
|---|---|
| Pan the view | Hold the right mouse button on the map and move the pointer in the direction you want to travel. Release to stop. Arrow keys, WASD, middle-button drag and the screen edges also pan. |
| Jump to a location | Click the overview map |
| Zoom | Scroll over the map or use the zoom buttons |
| Browse construction categories | Scroll over the sidebar |
| Place or inspect | Left-click |
| Cancel the active tool | Right-click or Escape |
| Rotate a building | R with a building selected |
| Choose roads or housing | R with no tool selected, or H for housing |
| Pause or resume | Space or P |
| Change simulation speed by 10 percentage points | Left and right square brackets |
| Save or load | F5 or F9 |

**Menu → Settings** offers windowed and full-screen display, resolution presets through 2560 × 1440, and 60, 120, 144 or uncapped rendering. You can resize the window freely. macOS limits a window to the available screen area. Simulation time runs independently of the rendering target.

## Fidelity and verification

When asked how the city’s economy, walkers and military encounters felt compared with the original, the player replied, “it all feels very accurate.”

The map terrain and elevation, original walker frames, bitmap lettering, music, narration and sound effects come from the private installation. The town architecture, vegetation, water, interface and lighting are new Unity artwork. Both requested fal.ai generation tools required approval unavailable to this session. No generation costs were incurred.

The original executable was examined statically. Its difficulty tables, scenario records and written rules anchor the simulation. This version estimates month length, the absolute speed of walkers, industrial output, labor allocation and combat timing. Hero petitions, raids, disasters, sanctuary construction, relations between cities and tutorial guidance are simplified. The tutorials restore supported structures, roads, population, treasury and date. The original running program and gameplay pictures were unavailable for a side-by-side comparison. A complete playthrough of every episode is still unverified.

[Mechanics and evidence](MECHANICS.md) distinguishes sourced values from estimates. [Asset inventory](CREDITS.md) identifies the originals and conversion tools. The project can be opened with Unity 6000.6.10f1. Its build entry point is CraftBuild.Build. The standalone player accepts a screenshot destination with `--screenshot` and a playtest report destination with `--self-test`. Both modes run in the background and exit after writing the result.

The original disc’s ReadMe describes individual storage orders, gifts of goods or money, and neighbors’ preferences. This edition uses the scenario’s starting favor for each city. Gift bonuses, the aid threshold, and the duration of relief expeditions are estimates. Cities from older saves keep their goods. Loads awaiting storage move onto shelves as space becomes available.

The self-test records the treasury before and after building roads, fountains and common housing at all five difficulties. Run `python3 Tools/check_mechanics.py path/to/self-test.json` from the project to compare those 15 charges with the mechanics sheet.

The importer in Tools can regenerate the private resources from the owner's copy. It requires Python 3.9 or later, CMake 3.27 or later and a C compiler. Run `sh Tools/import_disc.sh` from the project to read the default installation, or pass the original installation folder as its argument. The packaged Mac game runs independently of the importer and the Unity editor.
