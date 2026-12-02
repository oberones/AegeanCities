# The first household

The Tutorial starts directly from the title on Argolid revision 1. The authored village has eight road tiles, a vacant housing plot, a closed agora and eight loads of wheat in its granary. The camera opens over the road that joins these buildings.

| Check | What to do in the player | What to observe |
| --- | --- | --- |
| Inspect the plot | Choose **Tutorial**, **Start city**, then **Return to city**. Click the brass marker on the housing plot. | The inspector shows **Needs road access**, **Road access — Disconnected**, and zero residents. |
| Repair the road | Press **R** and click the marked gap between the street and the plot. | A single new road tile connects the plot. The objective becomes **Watch the household move in**. The inspector reports **Household on the way** while the house is still vacant. |
| Resume the incoming cart | Choose **Menu**, **Quit game**, and **Save and quit**. Reopen with the same profile and choose **Continue saved city**. | The repaired street, reserved beds and in-flight cart return together with the arrival objective. |
| Receive the household | Leave the clock running and inspect the plot when the cart unloads. Right-click empty ground once to put away the road tool if necessary. | The residents count rises and the plot becomes a home. The next objective asks for a food stall. |
| Feed the home | Click the marked **Agora** and select **Food vendor · 26 dr**. Let the clock run and inspect the occupied home. | The peddler delivers one load from the granary to the home. **Water / Food** shows **Yes** for food. The objective becomes **The first household has been fed**. |
| Restart | Open the lower-left objective and click **Restart tutorial**. | The guide returns to the first instruction. The road gap, vacant plot, closed food stall, eight stored loads and original funds are restored. |

## Verification

A local simulation harness exercised the same town, city rules, household routing, vendor and storage code used by the player for 100 walker seeds. Each trial saved and restored its incoming cart, observed occupancy, kept the stall closed for another simulated month, then opened the stall and waited for food service. Every trial completed. The first cart arrived after 16.57 simulation seconds. The food delivery took 4.43–9.27 simulation seconds after opening the stall. The completed save restored both the supplied home and the final instruction.

The clean-02 macOS verification player, build `6e18e30b894648b994cdfbbe31946e3d`, passed direct founding and all four tutorial checks. The housing inspector and road repair used map clicks. The agora inspector opened the food vendor for 26 dr. The arrival check saw eight residents before the stall opened. Restart restored the opening situation, and founding The Broken Route cleared the lesson fields.

Two separate child players opened each saved checkpoint through **Continue saved city**, **Save and quit**, and a second launch. The five-start report matched all 21 checkpoints. The tutorial checkpoints contained the following observed values.

| Reopened checkpoint | Lesson step | Residents at marked home | Wheat loads | Food service at home | Incoming carts | Observed events |
| --- | --- | --- | --- | --- | --- | --- |
| `tutorial-incoming` | 1 | 0 | 8 | 0 | 1 | Road connected |
| `tutorial-fed` | 3 | 10 | 7 | 11 | 0 | Road connected, household arrived, food delivered, tutorial complete |

The report records direct founding, the four tutorial checks and the cross-process save comparison. [macOS five-start self-test](stories/macos-self-test.json)
