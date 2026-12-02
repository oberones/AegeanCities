# The Broken Route milestone build

Candidate source revision `23dd53b85b7598177178f821804957c46946556a` is archived in `candidate.bundle` beside this record. It contains the reviewed working sources, independent assets, tools and feature specification. The qualification clone started with a clean Git status and no Library, extracted private assets, previous player or report. The working project and Downloads were denied to the build and player processes by the archived macOS sandbox profile `private-inputs.sb`.

On macOS 27.2 (26B118), Unity 6000.6.10f1, Apple clang 21.0.0 and Python 3.15.2, `make doctor`, `make validate` and `make build-windows` each exited 0. The release executable reports x86_64 and arm64. Its launch reached the first scene and the separate verification player generated a new 1920×1080 opening screenshot at `app/shots/now.png`. An archived copy of the opening screenshot, build, test and launch logs lives in `reports/`.

## Finished packages

The manifest covers 168 reviewed source files. Each package directory under `packages/` retains the Unity report, resolved packed-object list, expected members and final inventory. The macOS digest covers the sorted member names and SHA-256 hashes of the signed bundle and neighboring documents. The Windows digest covers the final ZIP bytes. Each set includes the guide, credits and the applicable versioned Unity Player notice. The four copies in the working project passed a second reconciliation. The archives `distributions-release.tar` and `distributions-checks.tar` preserve the corresponding Mac bundles, documents and Windows ZIPs.

| Platform and player | Build ID | Files | SHA-256 |
| --- | --- | ---: | --- |
| macos checks | `c076daf9f37741d8aedb52e61528dbf0` | 162 | `979f29a4ad52c65ec9a8da1515dd5497709e5d621d0f2c6162fece4a64807d68` |
| macos release | `75f05e54afaf4730b25b86d28c277495` | 161 | `b940ba768f4990ab1a4ecb00e052acd5174520897b05496ef1bccbbc3876df6a` |
| windows checks | `d0eb85f3320c4099b838ee62bb68cfff` | 160 | `2e0a0258644cc42e445c51d6fd2a0397dc2679f9bc5fa3312fc814921c054565` |
| windows release | `7c9b412eecdc46cfb7be6b67a15fd523` | 159 | `7e28ff2d36825c3712c0065750d535234862dceb5d07461bdbdb8261e48eb2ce` |

## Native Mac verification

All 15 steps passed. Thirty measured housing, workforce, production, trade, hazard and defense outcomes matched the independent targets over five difficulties. Four checkpoints reopened in separate processes, including route closure and victory. The save-protection checks recovered the predecessor, saved again, preserved private sentinel hashes and exercised invalid states. See `reports/self-test.json` and `reports/self-test.log`.

The same Broken Route save and speed yielded 24 requested, 23.78 fps, 0.12500 months per wall second over 10.006s and 60 requested, 59.70 fps, 0.12500 months per wall second over 10.000s.

The player captured the town, title, objectives and ledger at 1280×720, 1600×960, 1920×1080 and 2560×1440. macOS reserved part of the desktop in windowed mode at the largest size. Fullscreen produced the requested 2560×1440 drawable. The trading post was picked correctly at every size. The sixteen PNGs are in `views/`. The presentation check resolved all 15 audio variants, 26 capitals, 47 figures and 162 motions.

## Independent failure cases

Each disposable clone first passed its unmodified review. Removing the Argolid landscape failed with exit 1 and named `Assets/Resources/Landscapes/Argolid.json`. Removing only its source record failed with exit 1 and named the same path as lacking a reviewed content record. The unmodified Windows release ZIP passed with 159 files. Adding `unreviewed-content-probe.txt` to a copy returned exit 1 and reported that exact path as an unaccounted ZIP member. Outputs are in `negative-checks.json`.

The matching Mac report passed its independent comparison. Nine disposable report copies were rejected for a different build or target sheet, a failed or missing step, a missing or duplicate observation, or an incorrect unit, scope or value. Outputs are in `measurement-review.json`.
