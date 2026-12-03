# Qualify a standalone build

Use this guide on the implemented candidate. Milestone acceptance ends after the clean build, content review, save protection checks and The Broken Route platform checks. At GA repeat those checks on the final packages and exercise all five starts.

## Build and inspect the packages

1. Use a Mac build account/environment without private media or extracted files. Install Unity 6000.6.10f1 with macOS and Windows Build Support (Mono), macOS command-line tools, Make, Python 3 and ZIP tools. Clone the candidate revision into a new directory. Begin without a project Library, prior players, generated imports, or private fixtures. Record the revision and installed tools.
2. From the clean repository root run the following. Keep logs and inventories from each invocation alongside the exact artifacts under review.

   ```sh
   make doctor
   make validate
   make build-windows
   ```

3. Check the Mac release architectures with `lipo -archs "app/Release/Aegean Cities.app/Contents/MacOS/Aegean Cities"`. Expect arm64 and x86_64, a successful release launch, a fresh verification screenshot in app/shots/now.png, and a passing player report in app/Logs/self-test.json. Confirm measurements cover housing, workforce, production, trade, hazards and defense. Inspect their units, difficulty and observed results against app/mechanics.json and its design notes.
4. Reconcile release and verification packages separately for macOS and Windows, including their accompanying documents. Verify every actual member and packed asset has reviewed origin evidence, including content inaccessible from a menu. In two disposable copies of the candidate, remove (a) the required Broken Route landscape and (b) only its provenance record. Rerun qualification in each. Expect nonzero status and the missing item identified in each log. Keep the successful candidate intact. [Package contract](contracts/package.md)
5. At both the milestone and GA, confirm the finished Windows release ZIP passes final reconciliation. Add a harmless file named `unreviewed-content-probe.txt` to a disposable copy of that ZIP. Run final reconciliation directly on the modified ZIP against the same approved content records. Require a nonzero exit and a diagnostic identifying `unreviewed-content-probe.txt` as unaccounted for. Keep both the clean and modified ZIP results with the build evidence.

## Install and exercise The Broken Route

- **macOS release.** Copy the packaged release and accompanying material onto a Mac with no private inputs. Open Aegean Cities, found The Broken Route on Normal and use ordinary city controls. Sell one oil and receive one bronze at Alashiya, then buy at the increased price and make one armor locally. At closure, save, quit completely and continue. Confirm the same port, stocks, episode and closed route. Inspect an out-of-bronze workshop, open the named replacement route, receive bronze, dispatch four locally produced armor and retain four food. Check a dispatch while below the food goal counts once. At victory record the shipment and reserve, then change the reserve, save, relaunch and compare the ledger with the live stock.
- **Windows release.** Transfer app/Release/Aegean-Cities-Windows-x64.zip to a Windows x64 machine without private media. Extract into a fresh directory, run Aegean Cities.exe, start The Broken Route, make an identifiable city change, record the landscape, episode and stocks, save and quit. Relaunch the installed player and select **Load Saved Game**. Compare the restored city with the record.
- **Windows verification.** Extract app/Build/Aegean-Cities-Windows-x64-checks.zip to its own directory. Run the verification player there in PowerShell.

  ```powershell
  $p = Start-Process ".\Aegean Cities.exe" -ArgumentList '--self-test self-test.json -logFile self-test.log' -Wait -PassThru
  if ($p.ExitCode -ne 0) { throw "Player checks failed ($($p.ExitCode))" }
  ```

  Copy the new report to the matching Mac checkout. Run `make mechanics REPORT=/path/to/windows-self-test.json` using its actual location. Keep Windows evidence distinct from the Mac report.

## Check save protection and presentation

- In an isolated user profile put a synthetic sentinel at the private edition’s slot and backup paths. Record hashes. Create two distinct standalone generations with this build, quit, damage the latest in the test profile, then select **Load Saved Game**. Expect the predecessor’s distinctive state. Save again and confirm recovery remains possible. Compare both private hashes after the standalone save/load cycle.
- Through the separate verification player, attempt to load a city with an unknown landscape and then a slot with both generations invalid. Confirm a reported failure when no valid candidate can load. Compare the active city before and after. Use temporary save paths for automated checks.
- Inspect the menu, town, objectives and ledger at the supported 1280×720, 1920×1080 and 2560×1440 presets and default 1600×960 window. Check lettering, placement, inspection and palette/proportions against a comparable cleared building at normal zoom. Exercise audio selections and confirm every configured reference resolves. Retain screenshots.
- In the verification player, run `TestSimulationRateAcrossRenderTargets` from the same Broken Route save at the same simulation speed for each render target. Measure 10 wall-clock seconds per run. Record the requested target, observed frame rate and fractional city-time advance per wall-clock second. Require two distinct observed frame rates and city-time rates within 2% of one another. Verify the named check passed in the fresh report. If the result is missing or the two observed frame rates are identical, record timing as unverified.

## Qualify the five-start public release

Use **New Game** to select each campaign and free-play start, choose a difficulty and select **Found City**. Launch **Tutorial** directly from the title. For each start, save an identifiable state, quit and resume with **Load Saved Game** on **both** operating systems. Compare start, landscape, stocks and mode progress for each row. Complete the full campaign outcomes on **macOS at Normal**.

| Start | Evidence beyond title and resume |
| --- | --- |
| The Broken Route | Repeat the milestone journey on the final build. Check displayed and settled prices, final trade conditions and the immutable ending. |
| Tutorial | Use only the lesson instructions. Inspect a disconnected plot, fix its road, observe the first resident and actual food delivery. Save mid-lesson and complete after relaunch. Restart and check that instructions and occupancy reset. |
| Kallipolis | Inspect residents and services in the established town. Extend a road, house one additional household and inspect the occupied home. |
| Open play | Choose the first neighborhood, attract residents and maintain a working food supply across several months and a relaunch. Verify no lesson or campaign goal appears. |
| The Coastal Watch | House 40, deliver local fish to market and import wheat. After withdrawal, house the 20 displaced residents and reach 60. From a pre-bargain save, play each choice. Verify four food paid and one relief company for the paid choice, and retained food and local defense for the other. Save and resume after each commitment, during the three-month warning and during the raid. Win both ways, recover to 60 housed and four food, then verify continued play and the sealed ending. In separate attempts demonstrate a sack while defenders survive and loss of all defenders with attackers remaining. Verify retry and load actions. |

Record the accepted build IDs, outcomes, report paths, package digests, screenshots and review results. Archive representative saves from the accepted five-start build with expected identities and state summaries for verification by later releases. [Player contract](contracts/player.md) · [Data model](data-model.md)
