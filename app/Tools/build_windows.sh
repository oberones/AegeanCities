#!/bin/sh
# Called by make build-windows from the Unity project directory.
set -eu
mkdir -p Logs Release Build
AEGEAN_WINDOWS_BUILD_DIR=$(mktemp -d "$PWD/Build/windows-x64.XXXXXX")
export AEGEAN_WINDOWS_BUILD_DIR
trap 'rm -rf "$AEGEAN_WINDOWS_BUILD_DIR"' EXIT

"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget Win64 \
    -executeMethod CraftBuild.BuildWindows -logFile "$PWD/Logs/build-windows.log"

package_player() {
    player_dir=$1
    archive=$2
    flavor=$3
    evidence="$PWD/Logs/standalone/packages/windows-$flavor/expected.json"
    "${PYTHON:-python3}" Tools/check_content.py --install-docs "$evidence" --destination "$AEGEAN_WINDOWS_BUILD_DIR/$player_dir"
    (cd "$AEGEAN_WINDOWS_BUILD_DIR/$player_dir" &&
        test -f 'Aegean Cities.exe' && test -f UnityPlayer.dll &&
        test -f MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll &&
        zip -qr "$AEGEAN_WINDOWS_BUILD_DIR/$archive" . \
            -x '*_BackUpThisFolder_ButDontShipItWithYourGame/*' '*_BurstDebugInformation_DoNotShip/*')
    "${PYTHON:-python3}" Tools/check_content.py --reconcile "$evidence" --artifact "$AEGEAN_WINDOWS_BUILD_DIR/$archive"
}
package_player Release Aegean-Cities-Windows-x64.zip release
package_player Checks Aegean-Cities-Windows-x64-checks.zip checks
mv -f "$AEGEAN_WINDOWS_BUILD_DIR/Aegean-Cities-Windows-x64.zip" Release/
mv -f "$AEGEAN_WINDOWS_BUILD_DIR/Aegean-Cities-Windows-x64-checks.zip" Build/
