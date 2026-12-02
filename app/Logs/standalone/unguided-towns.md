# Kallipolis and open play

Kallipolis opens on a 58 × 48 south-facing coast with 48 residents in four occupied homes. Fishing and wheat farming supply a granary and a food vendor on the quay. Open play begins on a separate 52 × 52 tidal inlet. Its fishing wharf, granary, food vendor and fountain await their first workers. The player starts with 2,600 drachmas, no residents and no food. Both landscapes have three independently reachable boundary entrances. [Kallipolis coast](../../Assets/Resources/Landscapes/Kallipolis.json) · [Kallipolis layout](../../Assets/Resources/Layouts/Kallipolis.json) · [Open-play coast](../../Assets/Resources/Landscapes/OpenPlay.json) · [Open-play layout](../../Assets/Resources/Layouts/OpenPlay.json)

| Start | Ordinary controls | What to observe |
| --- | --- | --- |
| Kallipolis | Choose **Kallipolis**, then **Start city**. Right-click empty ground to put down the road tool. Inspect the fountain at (24, 23) and the occupied homes along the quay. Choose **Road** and extend its eastern end by one tile to (34, 25). Place **Common housing** at (34, 23). | The fountain has workers and road access. The additional home receives its own household. Right-click to put down the housing tool and click the home to inspect its residents. |
| Open play | Choose **Open play**, then **Start city**. Place the first house on the seaward plot at (35, 30) or the meadow-side plot at (32, 19). Both adjoin the landing road. Add a house on the other side and let the clock run. | New arrivals staff the fishery and granary. Fish appear in local storage and the food vendor serves the homes. The city advances across months without an objective or ending. |
| Continue | Use **Menu**, **Quit game**, and **Save and quit**. Reopen the same player and choose **Continue saved city**. | The same homes, road, residents and stored food return. Open-play crews continue landing new fish after the relaunch. |

## Simulation results

The resources passed an independent check of every building footprint, road connection, shoreline fishery, fertile farm, empty housing plot and arrival route. Both Normal checks then ran with 100 walker seeds in a .NET host using the same C# simulation and town-check methods as the verification player. All five difficulties also founded successfully. [Town checks](../../Assets/BuildChecks/HouseholdChecks.cs)

In all 100 trials, Kallipolis’s existing vendor served an occupied home and the family on the road extension settled four residents. Both open-play first neighborhoods independently received a family. With both neighborhoods occupied, each town landed 5–6 catches in nine months, stored 13–16 fish loads and housed 38–40 residents. Both town checkpoints round-tripped through serialized saves. Local fish production continued for another four-month observation after each open-play restore.

## Built-player result

The combined macOS verification build `6e18e30b894648b994cdfbbe31946e3d` passed all 27 steps. From both title entries it exercised preview, replacement confirmation and cancellation, slot preservation, and plot inspection with a household on the way. Kallipolis’s fifth home received four residents on the new quay extension. Open play housed 40 residents across the two neighborhoods, recorded five catches in nine months and held 13 fish loads. Its resumed process landed another catch. The player opened all 21 saved checkpoints through separate native processes, including both identified town states. [Combined native report](stories/macos-self-test.json)
