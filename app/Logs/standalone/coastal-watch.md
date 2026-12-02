# The Coastal Watch

## Town and campaign

Pylian Harbor opens on a 70 × 47 Messenian coast in February 1197 BC with 36 residents. The southern fishing cove has two wharves beside a ring of streets connecting the granary, Common agora, storehouse and trading post. The road through the fields reaches the northern boundary. The player can house the displaced families along the residential street. [Landscape](../../Assets/Resources/Landscapes/Messenia.json) · [Starting layout](../../Assets/Resources/Layouts/CoastalWatch.json) · [Adventure and prices](../../Assets/Resources/Campaigns/Mycenaean.json)

| Episode | Starting trade and obligations |
| --- | --- |
| The Harbor Stores | Fit a food vendor in the agora, house 40 residents, serve local fish to a household and buy wheat at 34 drachmas. Opening fleece costs 44. Methone buys olive oil for 52. |
| More Mouths to Feed | After Methone's harvest fails, it withdraws wheat. Fleece costs 49 and Methone buys oil for 47. House all 20 displaced residents, reach 60 housed, and accumulate four food. Send four food for one Arcadian company, or keep the provisions. |
| The Coastal Watch | The warning lasts three city months. Four Sea Peoples raiders land on the coast, and the harbor has 96 integrity. Sea orders stop during the attack. Local crews keep fishing. The paid five-soldier relief company marches from the inland road. After the defense, Methone sells fleece for 49. The ending requires 60 residents and four food. |

## Native Mac player

The combined story verification player, build `6e18e30b894648b994cdfbbe31946e3d`, passed all 27 steps and recorded 30 balance observations. The direct Coastal founding check passed its preview, cancellation, replacement, disk-slot protection, housing placement and arrival checks. The economic check traced a wharf catch through the granary to an occupied home, settled wheat at 34 drachmas, and housed all 20 displaced residents before testing both provisions choices. [Native Mac report](stories/macos-self-test.json)

| Normal branch | Recorded outcome |
| --- | --- |
| Send provisions | Local defenders and their arriving Arcadian company repelled the raid. The ending recorded 62 residents and 6 food. |
| Keep provisions | The local levy repelled the raid. The ending recorded 77 residents and 9 food. |
| Harbor sacked | The harbor reached 0 integrity while the surviving defenders had 1,000 HP and the attackers had 176 HP. Restart reopened the first episode. |
| Last company lost | Defender HP reached 0 while the attackers retained 113 HP and the harbor retained all 96 integrity. Load restored the previously saved city. |

The native suite reopened both victory records after continued play. Its 21 real-process save/quit/Continue checkpoints included the Coastal town, the pre-bargain save, both commitments, both late warnings, both active engagements and both endings. Each checkpoint passed the saved-state signature comparison. [Native results](stories/macos-self-test.json) · [Required checkpoint names](../../Assets/BuildChecks/CampaignResumeChecks.cs)

## Verification coverage

The pre-implementation verification compile identified missing records for fish landed by local crews and relief-company participation in combat. Both records now advance through production and engagement. A new case also exposed a stationary tower defeating the invasion without an engaged company. In this campaign a staffed tower supplies supporting fire when defenders join the engagement.

The actual simulation and standalone check methods were exercised with 100 repeatable walker seeds in a .NET host. Every difficulty founded successfully. Each Normal seed completed both victories and both defeats. All nine earned Coastal checkpoints reopened with identical serialized city records in this host. The native suite exercises them through separate player processes. [Economy checks](../../Assets/BuildChecks/CoastalEconomyChecks.cs) · [Raid checks](../../Assets/BuildChecks/CoastalRaidChecks.cs) · [Process replay](../../Assets/BuildChecks/CampaignResumeChecks.cs)

The checks reserve beds for displaced families, exercise the immigration blessing, trace local fish from granary to an inhabited house, and compare paid and retained commitments. They resume the warning just before landing and capture an active engagement from each branch. Both victories require rebuilding lost housing and food before the final report. Each ending survives further trade, a new month and reopening. The two independent defeats verify a sack despite surviving companies and the loss of the last defender with attackers still alive.

## Ordinary controls

Open the food stall at the Common agora at (20, 21) and open trade with Methone. The free housing lots at (43, 25), (45, 25), (13, 25) and (11, 25) adjoin the longest street. Save at the provisions choice to try each branch. The adventure ledger has **Muster levy**, **Rally at harbor** and **Locate harbor** during preparation and combat. Return to the city to let the countdown run. The landing lies at (12, 18), the defended harbor at (33, 20), and the relief approach at (42, 32).

To exercise a sack, muster the levy, inspect the palace at (29, 25), and choose **Send companies home**. For the final-company loss, keep the food, reduce housing to one occupied home before mustering, and order the remaining levy to defend. The defeat panel offers **Restart The Coastal Watch** and **Return to saved city**.
