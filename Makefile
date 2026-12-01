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

.PHONY: help doctor import editor compile build build-windows run self-test mechanics test validate screenshot characters mechanics-data clean
help: ## Show commands and configurable paths
	@awk 'BEGIN {FS=":.*## "} /^[a-z][a-z-]*:.*## / {printf "  %-16s %s\n", $$1, $$2}' Makefile
	@printf '\n%s\n' 'Overrides: UNITY, PYTHON, DISC, REPORT, SCREENSHOT. Relative paths start at the repository root.'

doctor: ## Check the editor, Mac build support, build tools and imported resources
	@test -x "$$UNITY" || { echo "Unity $(UNITY_VERSION) executable missing: $$UNITY" >&2; exit 1; }
	@test -d "$$(dirname "$$UNITY")/../../../PlaybackEngines/MacStandaloneSupport" || { echo "Install Unity macOS build support." >&2; exit 1; }
	@command -v "$$PYTHON" >/dev/null && "$$PYTHON" --version
	@xcrun --find clang++
	@for asset in Maps/index.json Maps/map0.bytes Scenarios.json CityRules.json; do \
		test -s "app/Assets/Resources/$$asset" || { echo "Missing $$asset. Run make import DISC='/path/to/Zeus'." >&2; exit 1; }; \
	done
	@echo "Build prerequisites found for Unity $(UNITY_VERSION)."

import: ## Import original media and regenerate mechanics (requires DISC, CMake and python3)
	@test -n "$$DISC" && test -f "$$DISC/data1.cab" || { echo "Set DISC to the installation folder containing data1.cab." >&2; exit 1; }
	@app/Tools/import_disc.sh "$$DISC"

editor: ## Open the Aegean scene in the Unity Editor
	@"$$UNITY" -projectPath "$$PWD/app" -openfile "$$PWD/app/Assets/Scenes/Aegean.unity"

compile: ## Import the project and compile scripts in Unity batch mode
	@mkdir -p app/Logs
	@"$$UNITY" -batchmode -quit -projectPath "$$PWD/app" -logFile "$$PWD/app/Logs/compile.log"

build: ## Build both Mac players, verify release startup and capture the opening view
	@mkdir -p app/Logs
	@"$$UNITY" -batchmode -quit -projectPath "$$PWD/app" -buildTarget OSXUniversal -executeMethod CraftBuild.Build -logFile "$$PWD/app/Logs/build.log"

build-windows: ## Cross-build and zip the Windows x64 Mono release and verification player
	@cd app && /bin/sh Tools/build_windows.sh

run: ## Launch the existing macOS release
	@open "$(RELEASE)"

self-test: ## Run the existing verification player and write REPORT
	@test -x "$(PLAYER)" || { echo "Verification player missing. Run make build." >&2; exit 1; }
	@mkdir -p "$$(dirname "$$REPORT")" app/Logs
	@report="$$REPORT"; case "$$report" in /*) ;; *) report="$$PWD/$$report";; esac; \
		"$(PLAYER)" --self-test "$$report" -logFile "$$PWD/app/Logs/self-test.log"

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

mechanics-data: ## Regenerate mechanics.json and MECHANICS.md from the project data
	@"$$PYTHON" app/Tools/write_mechanics.py

clean: ## Remove generated player bundles, packaged guide, launcher and default screenshot
	@rm -rf "app/Release/Aegean Cities.app" app/Build/Game.app
	@rm -f "app/Release/Player Guide.md" app/Build/CityLauncher app/shots/now.png
	@rm -f app/Release/Aegean-Cities-Windows-x64.zip app/Build/Aegean-Cities-Windows-x64-checks.zip
