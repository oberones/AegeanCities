# Saved city contract

**Consumers.** Menu Save, F5, Save and quit, Load, F9, title-screen Continue, defeat recovery and returns from a tutorial or colony.

**Format.** One Unity `JsonUtility` city record in `Application.persistentDataPath/city-v1.json`. Keep this existing filename when writing version 2. Arrays and serializable field-based records carry new state. The compatibility reader accepts version 1 and version 2. Use explicit normalization for legacy missing fields. Load once into a candidate, resolve its content and validate it before exposing the city.

| Input at Load or Continue | Observable outcome |
| --- | --- |
| Valid v1 Greek save, without civilization or adventure fields | Resolve the existing numeric map and mode flags, including map −1 for Kallipolis. Preserve city, tutorial/colony and episode progress. Save and reopen yields the same Greek session in v2. |
| Valid v2 Greek save | Restore the recorded Greek entry, including its mode, map and nested return cities. |
| Completed Greek adventure in v1 or v2 | Accept `won == true` with `episode == episodes.Length`. Preserve the stored index and victory through Load, Save and relaunch via Continue. The ledger shows the last imported episode and the adventure-complete state. |
| Valid v2 Mycenaean save | Restore the named adventure, its city and consequential state. Rebuild offers from the definition and saved commitments. Resume settlement, countdown, active fighting, recovery or governance at the point recorded. |
| Valid latest names unavailable civilization or adventure | Identify the saved name or ID in the load message. Retain the open city and both files, including when a valid predecessor exists. |
| Latest missing or damaged and predecessor valid | Restore the predecessor's own civilization and state. Identify the recovery to the player. On the next explicit save preserve the good backup. |
| No usable city | Explain the failure. If a candidate references missing content, report the identifier. Preserve files and active city. |

Save serializes the current city and camera through the existing temporary file and replace/move sequence. Failed writes keep the live city available for retry. Founding, canceling, restarting after defeat and reading a save do not rotate either file. Saving a city during an episode captures committed actions and elapsed simulation time together. Reopening dialogs, continuing a city, or entering a tutorial and returning cannot dispatch goods, charge provisions, add residents, create a second relief company or restart combat by itself.

Keep the field-level invariants and phase transitions in the [campaign data model](../data-model.md).
