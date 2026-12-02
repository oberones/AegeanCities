<!--
Sync Impact Report — temporary, remove after human review and before commit.
Version change: 1.1.0 → 2.0.0
Modified principles:
I. Evidence for city mechanics → I. Independently authored city balance
IV. Saved-city continuity → IV. Save compatibility begins at general availability
Sections added or removed: none.
Deferred placeholders: none.
-->

# Aegean Cities Constitution

## Core Principles

### I. Independently authored city balance

Designers MAY consult the original Zeus balance as a reference when considering pacing,
difficulty, or trade-offs. Aegean Cities MUST set its own balance targets. Record the
chosen values, units, and difficulty settings in `app/mechanics.json` and explain the
intended player outcome of balance changes in `app/MECHANICS.md`. Verify observed play
against those targets. Standalone builds and their verification MUST run without Zeus
assets, data tables, or expectations copied from them.

### II. Private media and asset provenance

Original game files MUST come from the owner's installation media through the local importer.
Imported files and builds containing them MUST remain private. Changes that add or adapt
source material MUST identify its origin and use in `app/CREDITS.md` so contributors can
distinguish imported material from artwork created for Aegean Cities.

### III. Modern graphics and independent simulation time

Contributors MUST generate all new artwork and models to match the existing visual style of
Aegean Cities. Use a comparable in-game asset as the reference for palette, proportions, and
level of detail. Check the match in the visual review screenshot at the scale players see.
Contributors SHOULD use Blender to create new 3D models so artists can work in a common
authoring tool.

Changes to the camera, interface, or display settings MUST keep building placement and inspection
usable in the affected window sizes and display modes. At a fixed simulation speed, changing the rendering
target MUST preserve the rate at which city time advances. A player choosing a higher refresh
rate must be able to manage the same city at the same pace.

### IV. Save compatibility begins at general availability

Aegean Cities is a greenfield application. Before general availability (GA), contributors
MAY change save formats, serialized field names, content identifiers, and maps freely.
Earlier development builds and private editions create no compatibility obligation.
Pre-GA changes require no migration, legacy reader, or cross-version save test. When
testing save and resume, create the city with the build under test and reopen it in that
same build.

The first GA release establishes the save compatibility baseline. Subsequent releases
MUST support saves from that baseline onward. Pre-GA saves remain outside that commitment.

### V. Standalone player verification

Release verification MUST exercise the universal macOS player built by `CraftBuild.Build`
and confirm that it launches. The separate verification player MUST produce a screenshot and
pass its standalone self-test. Run both checks from `app/` after each rebuild.

```sh
"Build/Game.app/Contents/MacOS/Aegean Cities" --self-test "$PWD/Logs/self-test.json"
python3 Tools/check_mechanics.py Logs/self-test.json
```

Both commands MUST succeed using the fresh report from that build. The report MUST contain
runtime `measurements` so the comparison can check observed behavior against the mechanics
sheet. New behavior checks MUST run from the player check sequence in `Assets/BuildChecks/`.

## Unity Project Structure

The Unity project lives in `app/`. The current build uses Unity 6000.6.10f1 with macOS build
support and the scene `Assets/Scenes/Aegean.unity`. Runtime changes MUST extend the code that
owns the behavior, including `CitySimulation` for city rules and `AegeanGame` for player
interaction. Editor import and build code belongs in `Assets/Editor/` and offline conversion
tools in `Tools/`. An asset MUST move with its `.meta` file so references to it keep resolving.

## Change Review

Feature plans MUST identify the principles affected and how the change will be checked.
Pull requests MUST describe the player-visible effect when applicable, report the checks run,
link a related issue when available, and include a screenshot for visual changes. Reviewers
MUST check claims about original mechanics against their cited evidence and release claims
against the standalone build results. `AGENTS.md` supplies the build and coding conventions.

## Governance

This constitution takes precedence over earlier feature specifications and contributor
guidance on balance parity and pre-GA backward compatibility. Planning and review MUST
apply Principles I and IV wherever earlier documents still require either.

A change to a principle MUST be proposed as an amendment identifying the rule, the reason
for the change, and any effect on existing saves, assets, or verification. The project
maintainer reviews and accepts amendments. A feature that conflicts with a principle MUST
either meet the existing rule or obtain an accepted amendment before merge.

Each amendment MUST retain the original ratification date and update the amendment date and
version. A major version removes or incompatibly redefines a rule. A minor version adds a
principle or section, or materially expands its requirements. A patch version clarifies
wording without changing what contributors must do.

**Version**: 2.0.0 | **Ratified**: 2026-11-29 | **Last Amended**: 2026-12-01
