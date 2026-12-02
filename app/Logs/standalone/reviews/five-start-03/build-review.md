# Five-start release build

The archived source revision is `6f904217e47d7cc57f3499664c0542bb96702a2d`. The qualification clone had a clean Git status and contained no Library, prior product, test report or private media. The archived process sandbox denied access to the working project, private media directories and prior source and build checkouts. The build used Unity 6000.6.10f1, Python 3.15.2 and Apple clang 21 on macOS 27.2.

`make doctor`, `make validate` and `make build-windows` passed. The Mac release launched successfully and its executable contains x86_64 and arm64. [Screenshot](reports/opening.png) · [Native report](reports/self-test.json)

180 files have individual source records. All four deliverables include the player guide, project credits and the pinned platform-specific Unity Mono notices. Mac package digests include the signed bundle and accompanying files. Windows digests cover the ZIP bytes. Each inventory links the final member hashes to the unmodified Unity report and the object-by-object origin review.

| Platform and player | Unity build ID | Members | Packed objects | Package SHA-256 |
| --- | --- | ---: | ---: | --- |
| macos-checks | `4300f33137b040db9dfbe76ed8cd815e` | 162 | 1629 | `2bf305cbee316253f4e7edca917b543696834fe747dc1ec6d62c4abca45fe87c` |
| macos-release | `f792d34ff3af4223a2b81062b07e635f` | 161 | 1629 | `44bb15b267fef275796205ba27fe22c14038143136105f62de81b44a81cfa19f` |
| windows-checks | `096ea25d54fb4c64b70950b28759dd46` | 160 | 1629 | `8007e4fc30aa7411ff186e87cbbae12ed456f834daafa0e4fd48170d20a72310` |
| windows-release | `8b2db2a89537489db82bd762f361dbf6` | 159 | 1629 | `9ecfa9565ed9c708ebf0a5231406f66aa81fbac35477abf30c05fe02dd33b137` |

## Native verification

The Mac verification player passed 27 steps and matched 30 observed outcomes across five difficulties. 21 checkpoints opened in separate verification players through the title and quit menus. Recovered the previous city twice, preserved the running city and private files, and resumed a household while its cart unloaded.

Observed render rates and city-time advances per wall second were 24 requested, 23.84 fps, 0.12500 months per wall second over 10.027s and 60 requested, 59.80 fps, 0.12500 months per wall second over 10.000s.

## Content omission and ZIP probes

Independently removing the Argolid landscape and removing only its provenance entry each returned exit 1 and named the missing asset. The finished Windows release ZIP passed reconciliation. A copy with the extra member `unreviewed-content-probe.txt` failed with exit 1 and named that file. [Probe outputs](negative-checks.json)

The source bundle, four package inventories, packed reports, build logs, tested saves, opening screenshot and four-size views are retained beside this record. The two distribution archives preserve each Mac bundle, its accompanying materials and the corresponding Windows ZIP.

Twelve disposable copies of the fresh Mac report failed the comparator for wrong build/sheet, missing or duplicated steps, failed results, or missing, duplicated, mis-scoped, incorrectly valued or mislabeled observations. [Report tests](measurement-review.json) · [Display review](views/visual-review.md)
