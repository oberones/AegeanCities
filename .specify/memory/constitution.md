<!--
Sync Impact Report — temporary, remove after human review and before commit.
Version change: 1.0.0 → 1.1.0 (expanded art and model authoring guidance)
Modified principle: III. Modern graphics and independent simulation time (title retained).
Sections added: none.
Sections removed: none.
Deferred items: none.
-->

# Aegean Cities Constitution

## Core Principles

### I. Evidence for city mechanics

Changes to a city rule MUST preserve values established by the original game data, including
units and difficulty settings. A changed value MUST be traceable in `app/mechanics.json` to
its source or identified there as an estimate. When the data establishes a value but leaves
its application uncertain, `app/MECHANICS.md` MUST explain that distinction. For example, the
disc supplies fire-risk increments, while their monthly application is a project estimate.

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

### IV. Saved-city continuity

Save-model changes MUST preserve existing serialized field names and allow a previously saved
city to resume through the game's load action. When persistent state changes, verification MUST
load an existing save and check the affected state after saving and reopening the city.
Changes to save handling MUST preserve recovery from the previous save when the latest save
is damaged.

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

A change to a principle MUST be proposed as an amendment identifying the rule, the reason
for the change, and any effect on existing saves, assets, or verification. The project
maintainer reviews and accepts amendments. A feature that conflicts with a principle MUST
either meet the existing rule or obtain an accepted amendment before merge.

Each amendment MUST retain the original ratification date and update the amendment date and
version. A major version removes or incompatibly redefines a rule. A minor version adds a
principle or section, or materially expands its requirements. A patch version clarifies
wording without changing what contributors must do.

**Version**: 1.1.0 | **Ratified**: 2026-11-29 | **Last Amended**: 2026-11-29
