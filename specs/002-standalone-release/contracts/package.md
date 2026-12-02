# Build inputs, outputs and evidence

The commands below specify the intended standalone interfaces after implementation. Run them from the repository root.

| Command | Required result |
| --- | --- |
| make doctor | Check the pinned editor, Mac module, compiler/launcher tools, Python and committed standalone inputs. Identify missing replacements by name. |
| make validate | Build and launch the universal Mac release, assemble its guide and credits, capture a verification-player screenshot, run its complete self-test and compare the fresh measurements with the standalone sheet. Include content reconciliation in acceptance. |
| make build-windows | Require Windows Mono build support. Build separate x64 release and verification ZIPs with all required accompanying files. Inventory and qualify the final archive contents. |
| make mechanics REPORT=/path/to/self-test.json | Reject a failed/incomplete report, missing or duplicate required observations, wrong units or mismatched values. Use the matching build’s sheet and verify build identity when collecting evidence. |

**Inputs.** Version the start catalogue, sources or runtime exports, .meta files, independent target sheet, credit/provenance manifest and locked Unity packages. Check the complete Resources tree, scene and dependency closure, StreamingAssets and build processors before building. Resolve dynamic resource keys for every permitted start. Fail on extra local private inputs in build roots. Keep private importer outputs, private fixtures and historical parity data outside the dependency graph.

**Origin review.** Require authorship or permission evidence for every asset or identifiable collection. Review how generated tables, terrain/elevations, settlements, lessons, events, prices, taxes, combat values, palace/sanctuary layouts, audio choice tables, glyph metrics, character metadata, icon and gameplay/test literals were produced. Identify the source files or ranges for compiled material. Include retained third-party notices and Unity/runtime dependencies by version. Record the actual members covered by a collection.

**Reconciliation.** Record Unity’s detailed packed assets and their source identifiers for each player. Link generated assemblies and native components to reviewed source inputs or versioned vendor components. Inspect the completed Mac bundles and adjacent guide/credit files after launcher replacement/signing. Enumerate both Windows ZIPs after archiving, including nested Unity data, StreamingAssets, Mono, notices and guide. Associate outer package digests and member hashes with that player’s build report. Fail on unresolved references, unaccounted members, unapproved inputs or missing required payloads. A familiar filename or a matching hash alone cannot establish independent origin.

**Evidence.** Retain the source revision, toolchain, clean-build logs, content records, four inventories and review results, fresh reports containing measurements, target comparison, player screenshots and installed-platform playthrough records. Bind each record to the build under test. In a disposable checkout omit a required asset, then independently omit a content record, and demonstrate that each candidate fails qualification with an actionable diagnostic.
