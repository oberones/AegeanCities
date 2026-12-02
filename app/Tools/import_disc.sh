#!/bin/sh
set -eu
project=$(CDPATH= cd -- "$(dirname -- "$0")/.." && pwd)
private="$project/../.private-edition/import"
disc_root=${1:-}
if [ ! -f "$disc_root/data1.cab" ]; then
    echo "The original installation folder must contain data1.cab." >&2
    exit 1
fi
disc_root=$(CDPATH= cd -- "$disc_root" && pwd)
cmake -S "$project/Tools/unshield-src" -B "$private/unshield-build" -DUSE_OUR_OWN_MD5=ON
cmake --build "$private/unshield-build" --target unshield
mkdir -p "$private/disc"
"$private/unshield-build/src/unshield" -d "$private/disc" x "$disc_root/data1.cab"
AEGEAN_DISC="$disc_root" python3 "$project/Tools/import_city.py"
python3 "$project/Tools/write_mechanics.py"
