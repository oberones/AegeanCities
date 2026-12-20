# Run from the repository root with the GNU Make supplied by macOS.
.DEFAULT_GOAL := help
# Unity and its verification player share the project, build products and logs.
.NOTPARALLEL:

UNITY_VERSION := $(shell awk '/^m_EditorVersion:/ {print $$2}' app/ProjectSettings/ProjectVersion.txt)
UNITY ?= /Applications/Unity/Hub/Editor/$(UNITY_VERSION)/Unity.app/Contents/MacOS/Unity
PYTHON ?= python3
DISC ?=
REPORT ?= app/Logs/self-test.json
SCREENSHOT ?= app/shots/now.png
export UNITY PYTHON DISC REPORT SCREENSHOT

PLAYER := app/Build/Game.app/Contents/MacOS/Aegean Cities
RELEASE := app/Release/Aegean Cities.app

.PHONY: help doctor content-review reconcile private-import editor compile build build-windows run self-test mechanics test validate screenshot characters private-mechanics clean
help: ## Show commands and configurable paths
	@awk 'BEGIN {FS=":.*## "} /^[a-z][a-z-]*:.*## / {printf "  %-16s %s\n", $$1, $$2}' Makefile
	@printf '\n%s\n' 'Overrides: UNITY, PYTHON, DISC, REPORT, SCREENSHOT. Relative paths start at the repository root.'

doctor: ## Check the pinned editor, macOS toolchain and standalone inputs
	@test -x "$$UNITY" || { echo "Unity $(UNITY_VERSION) executable missing: $$UNITY" >&2; exit 1; }
	@test -d "$$(dirname "$$UNITY")/../../../PlaybackEngines/MacStandaloneSupport" || { echo "Install Unity macOS build support." >&2; exit 1; }
	@test "$$(/usr/libexec/PlistBuddy -c 'Print :CFBundleShortVersionString' "$$(dirname "$$UNITY")/../Info.plist")" = "Unity version $(UNITY_VERSION)" || { echo "Expected Unity $(UNITY_VERSION)." >&2; exit 1; }
	@command -v "$$PYTHON" >/dev/null && "$$PYTHON" --version
	@xcrun --find clang++
	@for tool in /usr/bin/lipo /usr/bin/codesign /usr/libexec/PlistBuddy /usr/bin/zip; do test -x "$$tool" || { echo "Missing $$tool" >&2; exit 1; }; done
	@for asset in Starts.json Landscapes/Argolid.json Landscapes/Mycenae.json Layouts/PalaceVillage.json Landscapes/Tiryns.json Layouts/EmptyBerth.json Layouts/PlaceAtTheTable.json Landscapes/WatchCoast.json Layouts/TwoSails.json Landscapes/Pylos.json Layouts/LastCart.json Landscapes/ArgolidPass.json Layouts/LionRoad.json Tutorials.json Layouts/TutorialTown.json Landscapes/Kallipolis.json Layouts/Kallipolis.json Landscapes/OpenPlay.json Layouts/OpenPlay.json Campaigns/Mycenaean.json CityRules.json CityType.png TypeMetrics.json AmbientGroups.json MonumentPlans.json; do \
		test -s "app/Assets/Resources/$$asset" || { echo "Missing standalone resource $$asset." >&2; exit 1; }; \
	done
	@for file in Assets/Generated/AegeanIcon.png content-manifest.json CREDITS.md mechanics.json; do test -s "app/$$file" || { echo "Missing standalone input $$file." >&2; exit 1; }; done
	@echo "Build prerequisites found for Unity $(UNITY_VERSION)."

content-review: ## Validate build inputs against their provenance records
	@"$$PYTHON" app/Tools/check_content.py

reconcile: ## Verify a final ARTIFACT using the matching RECEIPT path (expected.json)
	@test -n "$(RECEIPT)" && test -n "$(ARTIFACT)" || { echo "Set RECEIPT and ARTIFACT to the matching build evidence and package." >&2; exit 1; }
	@"$$PYTHON" app/Tools/check_content.py --reconcile "$(RECEIPT)" --artifact "$(ARTIFACT)"

private-import: ## Extract owner media into .private-edition/import (requires DISC and CMake)
	@test -n "$$DISC" && test -f "$$DISC/data1.cab" || { echo "Set DISC to the installation folder containing data1.cab." >&2; exit 1; }
	@app/Tools/import_disc.sh "$$DISC"

editor: ## Open the Aegean scene in the Unity Editor
	@"$$UNITY" -projectPath "$$PWD/app" -openfile "$$PWD/app/Assets/Scenes/Aegean.unity"

compile: ## Import the project and compile scripts in Unity batch mode
	@mkdir -p app/Logs
	@"$$UNITY" -batchmode -quit -projectPath "$$PWD/app" -logFile "$$PWD/app/Logs/compile.log"

build: doctor content-review ## Build both Mac players, verify release startup and capture the opening view
	@mkdir -p app/Logs
	@"$$UNITY" -batchmode -quit -projectPath "$$PWD/app" -buildTarget OSXUniversal -executeMethod CraftBuild.Build -logFile "$$PWD/app/Logs/build.log"

build-windows: doctor content-review ## Cross-build and zip the Windows x64 Mono release and verification player
	@test -d "$$(dirname "$$UNITY")/../../../PlaybackEngines/WindowsStandaloneSupport/Variations/win64_player_nondevelopment_mono" || { echo "Install Unity Windows Build Support (Mono) for x64." >&2; exit 1; }
	@cd app && /bin/sh Tools/build_windows.sh

run: ## Launch the existing macOS release
	@open "$(RELEASE)"

self-test: ## Run the existing verification player and write REPORT
	@test -x "$(PLAYER)" || { echo "Verification player missing. Run make build." >&2; exit 1; }
	@mkdir -p "$$(dirname "$$REPORT")" app/Logs
	@report="$$REPORT"; case "$$report" in /*) ;; *) report="$$PWD/$$report";; esac; \
		fresh=$$(mktemp "$$report.XXXXXX") || exit 1; \
		"$(PLAYER)" --self-test "$$fresh" -logFile "$$PWD/app/Logs/self-test.log"; result=$$?; \
		if test -s "$$fresh"; then mv -f "$$fresh" "$$report" || exit 1; else rm -f "$$fresh"; exit 1; fi; exit $$result

mechanics: ## Compare an existing REPORT against the mechanics sheet
	@"$$PYTHON" app/Tools/check_mechanics.py "$$REPORT"

test: self-test ## Run the player suite, then compare its fresh measurements
	@$(MAKE) mechanics

validate: build ## Rebuild from source, then run the complete verification sequence
	@$(MAKE) test

screenshot: ## Capture the opening view with the existing verification player
	@test -x "$(PLAYER)" || { echo "Verification player missing. Run make build." >&2; exit 1; }
	@mkdir -p "$$(dirname "$$SCREENSHOT")" app/Logs
	@shot="$$SCREENSHOT"; case "$$shot" in /*) ;; *) shot="$$PWD/$$shot";; esac; \
		"$(PLAYER)" -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 --screenshot "$$shot" -logFile "$$PWD/app/Logs/screenshot.log"

characters: ## Regenerate the character models, animations and cast catalogue
	@"$$PYTHON" app/Tools/characters/generate.py

private-mechanics: ## Regenerate the historical parity sheet inside .private-edition/import
	@"$$PYTHON" app/Tools/write_mechanics.py

clean: ## Remove generated player bundles, packaged guide, launcher and default screenshot
	@rm -rf "app/Release/Aegean Cities.app" app/Build/Game.app
	@rm -f "app/Release/Player Guide.md" app/Build/CityLauncher app/shots/now.png
	@rm -f "app/Build/Player Guide.md" app/Build/Credits.md app/Release/Credits.md app/Build/Player-macOS-Mono-$(UNITY_VERSION).pdf app/Release/Player-macOS-Mono-$(UNITY_VERSION).pdf
	@rm -f app/Release/Aegean-Cities-Windows-x64.zip app/Build/Aegean-Cities-Windows-x64-checks.zip
