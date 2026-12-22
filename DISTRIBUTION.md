# Aegean Cities distribution

An unsigned playtest is published as a **GitHub prerelease** after both desktop builds pass installation checks. It never becomes the latest stable release. Signed distribution is a separate manual process.

## On-demand playtest

1. Merge reviewed changes and start from a clean, up-to-date `main` on the Mac. With Commitizen 4 and `python3` on PATH, run `cz bump --dry-run` and then `cz bump --check-consistency --annotated-tag`. To select a patch explicitly, add `--increment PATCH` to both commands.
2. Review `git show --stat HEAD`. Commitizen updates `.cz.toml`, `CHANGELOG.md` and Unity’s `bundleVersion`. The [hook](app/Tools/bump_unity.py) increments the standalone build number and updates the reviewed settings hash. Review unrelated settings changes separately.
3. Push the commit and its tag. Wait for the [version workflow](.github/workflows/release.yml) to pass and create an empty draft. Keep `AEGEAN_NATIVE_RUNNERS` unset for on-demand builds.
4. With both desktops signed in and Unity closed, run the final command below. This publishes publicly when verification succeeds.

```sh
TAG=$(git describe --tags --exact-match HEAD)
git push origin main
git push origin "refs/tags/$TAG"
# After the tag workflow creates its draft
make prerelease TAG="$TAG"
```

The Mac needs authenticated GitHub CLI release access and noninteractive SSH and SCP access to `zeus`. Both hosts need the pinned Unity editor and [build prerequisites](BUILDING.md). The Mac checks the local tag, remote commit and draft before running both native release commands in parallel. Zeus builds in a fresh clone through a temporary task in the signed-in Windows desktop. The console prints the remote directory for troubleshooting. The task unregisters on completion. The checkout, logs and packages remain available for review.

Only the universal DMG, x64 ZIP, `release.json` and `SHA256SUMS` are published. Each package must match the same source, manifest and version. The publisher verifies GitHub’s asset hashes before and after publishing. A failed build leaves the draft unpublished. Preserve any existing `dist/$TAG` before rebuilding. If only the upload was interrupted and both verified packages and platform records are present, run `python3 app/Tools/playtest.py "$TAG"` from the same revision to resume. Changed assets or an already public release stop the upload.

## What runs on GitHub

| Event | Jobs | Result |
| --- | --- | --- |
| Pull request | [Unit tests](.github/workflows/tests.yml) on GitHub-hosted macOS and Windows | Read-only tests and reviewed content validation. No release, packaging, signing or upload. |
| Branch push | None | No release |
| New stable version tag | [Versioned release](.github/workflows/release.yml) on GitHub-hosted Linux | Validate tag, source, tests and content, then create a draft at that commit |
| Same tag with native runners enabled | Additional native builds followed by a hosted upload job | Verify both packages and publish a prerelease automatically |

Use tags of the form `v1.0.0`. Pre-release suffixes, leading zeroes, moved tags, deleted tags, tags outside main history and versions that differ from the reviewed Unity settings cannot start a new draft. Only the draft creation and publication jobs get write access. Configure repository rules to restrict creation of version tags to release maintainers and prevent moving or deleting them.

The default configuration needs no Unity credentials on GitHub. It creates an empty draft for locally validated packages. The two native machines must build the **same tagged commit**. On this public repository keep personal computers off the self-hosted runner pool. For optional automation use isolated disposable runners, restricted to trusted release workflows, with the `aegean-unity` label and the standard macOS/ARM64 or Windows/X64 labels. Provide a logged-in graphical session, licensed Unity 6000.6.10f1 and native support modules, Python 3.9+, Git, Bash and the [host prerequisites](BUILDING.md). The Windows graphics checks need an interactive desktop. Once both are available set the repository variable `AEGEAN_NATIVE_RUNNERS=true`. This path stages unsigned candidates using short-lived Actions artifacts. On a public repository those intermediate artifacts can be visible to signed-in users. Leave it disabled for private testing or signed releases.

## Manual packaging and signing

Keep Coastal Workshop, Aegean Cities and `local.coastal.aegeancities` unchanged for save continuity. A future identity change requires migration testing for named cities and the original `standalone/city.json` slot. Use fresh inventories for every build. Substitute the actual tag in the following examples.

1. Run `make release TAG=v1.0.0` on Mac and `.\build.ps1 release -Tag v1.0.0` in Windows PowerShell. Both commands run unit tests, Editor Play, native validation, packaging and installation verification. They do not create tags, upload packages or change credentials. For tests alone use `make unit` or `.\build.ps1 unit`.
2. After native validation use `make package TAG=v1.0.0` or `.\build.ps1 package -Tag v1.0.0` for packaging only. Use `verify-release` with the same arguments to repeat installation checks. Existing outputs are protected against accidental replacement. For a new trial use a fresh checkout or the Python command's `--out` option.
3. Collect the DMG and `macos.json` from the Mac, and the ZIP and `windows.json` from Windows, in one `dist/v1.0.0/` directory. Run `python3 app/Tools/release.py assemble v1.0.0` from that exact source revision, then `(cd dist/v1.0.0 && shasum -a 256 -c SHA256SUMS)`. The two platform records are local inputs. The four files for GitHub are the DMG, ZIP, release.json and SHA256SUMS. Keep all players, credentials and generated assets out of Git.

Both packages include the root `README.md` as `Player Guide.md` and the Unity third-party notices PDF for that platform. The Mac DMG carries the universal release. Installation verification mounts the image read-only, copies it into an empty folder, validates architectures and signatures, and reconciles the contents. The Windows ZIP carries the x64 Mono release. Verification compares all member hashes and extracted bytes. Both launch the installed executable with a disposable profile, check startup and stop the smoke-test process. These tests do not simulate a browser download. Retain native logs, reports and inventories with the candidate. The package names and release.json use the game version. The stock Windows Unity bootstrap executable can report the engine version in its PE metadata.

## Manual draft upload

Use a fresh version to fix a failed pushed tag. With native automation disabled, use a current authenticated GitHub CLI and run `python3 app/Tools/release.py upload v1.0.0` for an internal draft or add `--signed` for a signed draft. The helper requires the remote tag and draft target to match HEAD. It validates both records, uploads only the four allowlisted files and checks GitHub's SHA-256 digests. It can resume a partial upload with identical assets. A changed asset or a published release stops the upload. Keep the draft empty until signed files are ready if you intend to ship that version. Never publish a draft that still has unsigned files.

## Signing handoff

Use a clean build on each trusted signing machine. The opt-in commands below stage copies in `dist/signed/v1.0.0/`. They do not edit the original inventories. First reconcile the native build and then allow changes only to the named executable, Mac framework libraries and Mac code signature resources. The platform records carry the original artifact digest and changed member hashes. The final package hash in release.json covers the delivered bytes.

- On Mac set `AEGEAN_DEVELOPER_ID` to the complete Developer ID Application identity, `AEGEAN_ENTITLEMENTS` to a reviewed release plist compatible with Unity Mono, and `AEGEAN_NOTARY_PROFILE` to a configured notarytool Keychain profile. Run `python3 app/Tools/release.py package v1.0.0 --signed`. This signs nested libraries and the app with hardened runtime and timestamps, signs the image, submits it to Apple, waits for acceptance and staples the ticket. Verify Gatekeeper, notarization and startup on a separate Mac. See [Apple's notarization workflow](https://developer.apple.com/documentation/security/customizing-the-notarization-workflow).
- On Windows provide Windows SDK SignTool on PATH, a current-user code-signing certificate with its private key, `AEGEAN_CERT_THUMBPRINT` for certificate selection and `AEGEAN_TIMESTAMP_URL` for the RFC 3161 service. Run `python app/Tools/release.py package v1.0.0 --signed`. The tool signs Aegean Cities.exe using SHA-256 and checks Authenticode, the signer and timestamp. A cloud signing provider would need its own integration.
- Repeat with `verify` in place of `package` on each host. Assemble the signed pair with `--signed`. Keep credentials in the native stores. Real signing and Apple submission have not been exercised without credentials.

## Stable release review

- Complete the [native qualification and save exchange](BUILDING.md) for the actual release revision. Use the installed players and disposable copies of real test checkpoints. Check a clean profile, upgrade from the prior version, F5, full exit, relaunch, backup recovery and removal without losing saves.
- Test actual downloaded packages on clean machines with default Gatekeeper and Defender/SmartScreen settings. Confirm supported OS versions and hardware, including Intel Mac support before advertising it. Record warnings. Do not instruct players to disable protections.
- Review publisher identity, Unity redistribution rights and notices, credits, support contact, privacy disclosures and license terms. Confirm the player guide matches the version. Do not include private imports, verification players or development evidence.
- Replace the draft notes with player-facing changes, system requirements, installation and save information, known limitations and support details. Verify checksums and native signing again before manual publication. Record the release URL and final hashes. Use a new version for fixes.
- The candidate metadata is for GitHub downloads. MG Launcher additionally requires its own registered publisher, signed descriptor and component inventories. Do not announce launcher availability based on these files alone.
