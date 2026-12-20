#!/bin/sh
# Compatibility entry point for existing Mac build scripts.
set -eu
exec "${PYTHON:-python3}" -X utf8 "$(dirname "$0")/build.py" build-windows
