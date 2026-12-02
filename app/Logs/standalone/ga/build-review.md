# Five-start release build

The archived source revision is `fb72031d49c73044c456abb1a7fc4ee41e8ef3d0`. The qualification clone had a clean Git status and contained no Library, prior product, test report or private media. The archived process sandbox denied access to the working project, private media directories and prior source and build checkouts. The build used Unity 6000.6.10f1, Python 3.15.2 and Apple clang 21 on macOS 27.2.

`make doctor`, `make validate` and `make build-windows` passed. The Mac release launched successfully and its executable contains x86_64 and arm64. [Screenshot](reports/opening.png) · [Native report](reports/self-test.json)

180 files have individual source records. All four deliverables include the player guide, project credits and the pinned platform-specific Unity Mono notices. Mac package digests include the signed bundle and accompanying files. Windows digests cover the ZIP bytes. Each inventory links the final member hashes to the unmodified Unity report and the object-by-object origin review.

| Platform and player | Unity build ID | Members | Packed objects | Package SHA-256 |
| --- | --- | ---: | ---: | --- |
| macos-checks | `c714f455a6e8489ea2676747acbb432d` | 162 | 1629 | `6f7ec62301870464a39dc27c591386f0714733b619cb7b3018b0ee1ae44758b2` |
| macos-release | `9ce65ff1d59a473ab0df1ba65c588160` | 161 | 1629 | `9f137cddc0dff57c6fd57ab6c7a6fcb394ffa7cc4256097dc819a3c02a2bed4a` |
| windows-checks | `23831a71978d4fc2b832878529add28d` | 160 | 1629 | `555092f3adbfbc0925bca8464978e7890a250435aaaa2f9d5bdda438e7aa870f` |
| windows-release | `baf71a88446d4188a3305e904ce6e8ee` | 159 | 1629 | `e53d4c30a2613f473106c99309e3dd910da641360886ad0c6a1769e73b960266` |

## Native verification

The Mac verification player passed 27 steps and matched 30 observed outcomes across five difficulties. 21 checkpoints opened in separate verification players through the title and quit menus. Recovered the previous city twice, preserved the running city and private files, and resumed a household while its cart unloaded.

Observed render rates and city-time advances per wall second were 24 requested, 23.84 fps, 0.12500 months per wall second over 10.026s and 60 requested, 59.89 fps, 0.12500 months per wall second over 10.001s.

## Content omission and ZIP probes

Independently removing the Argolid landscape and removing only its provenance entry each returned exit 1 and named the missing asset. The finished Windows release ZIP passed reconciliation. A copy with the extra member `unreviewed-content-probe.txt` failed with exit 1 and named that file. [Probe outputs](negative-checks.json)

The source bundle, four package inventories, packed reports, build logs, tested saves, opening screenshot and four-size views are retained beside this record. The two distribution archives preserve each Mac bundle, its accompanying materials and the corresponding Windows ZIP.

The finished builds contain the corrected nameplate. Image inspection confirmed the complete “Pylian Harbor” inscription at all four resolutions. Twelve modified copies of the fresh report also failed the independent checks for identity, completeness or outcome. [Nameplate and panel review](views/visual-review.md) · [Measurement tests](measurement-review.json)
