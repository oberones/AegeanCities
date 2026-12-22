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

.PHONY: help doctor content-review reconcile private-import editor compile build build-windows run self-test mechanics test validate qualify screenshot characters private-mechanics clean
help: ## Show commands and configurable paths
	@awk 'BEGIN {FS=":.*## "} /^[a-z][a-z-]*:.*## / {printf "  %-16s %s\n", $$1, $$2}' Makefile
	@printf '\n%s\n' 'Overrides: UNITY, PYTHON, DISC, REPORT, SCREENSHOT. Relative paths start at the repository root.'

doctor: ## Check the pinned editor, toolchain and standalone inputs
	@"$$PYTHON" -X utf8 app/Tools/build.py $@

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

build: ## Build both Mac players and verify startup and capture
	@"$$PYTHON" -X utf8 app/Tools/build.py $@

build-windows: ## Cross-build and package Windows x64 Mono players
	@"$$PYTHON" -X utf8 app/Tools/build.py $@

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

test: ## Run the player suite and compare fresh measurements
	@"$$PYTHON" -X utf8 app/Tools/build.py $@

validate: ## Rebuild and test both players
	@"$$PYTHON" -X utf8 app/Tools/build.py $@

qualify: ## Validate a clean release and prepare the evidence checklist
	@"$$PYTHON" -X utf8 app/Tools/build.py $@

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

.PHONY: unit package verify-release release
unit: ## Run fast unit tests without Unity or signing credentials
	@"$$PYTHON" -X utf8 -m unittest discover -s app/Tools -p 'test_*.py' -v

export TAG
package: ## Create the unsigned distribution DMG after native validation (TAG=v1.0.0)
	@"$$PYTHON" app/Tools/release.py package "$$TAG"

verify-release: ## Recheck a packaged candidate against its native build (TAG=v1.0.0)
	@"$$PYTHON" app/Tools/release.py verify "$$TAG"

release: ## Validate, package and verify locally without publishing (TAG=v1.0.0)
	@"$$PYTHON" app/Tools/release.py check-tag "$$TAG"
	@$(MAKE) unit
	@"$$PYTHON" -X utf8 app/Tools/build.py play-check
	@$(MAKE) validate package verify-release

.PHONY: prerelease
prerelease: ## Build on Mac and Zeus, verify and publish the pushed tag as a playtest (TAG=vX.Y.Z)
	@"$$PYTHON" -X utf8 app/Tools/desktop_playtest.py "$$TAG"
