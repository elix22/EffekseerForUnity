#!/bin/bash
# Effekseer for the web (static, linked into the .NET WebAssembly app): ./build-effekseer-web.sh [Release|Debug]
#   ->  libs/emscripten/x86/<release|debug>/effekseer.a
# Needs emcmake on PATH (CI: setup-emsdk 3.1.56, the version .NET 10's WebAssembly runtime uses). No threads (the .NET
# module has none): the apps pass threadCount 0 to EffekseerInit on the web.
set -e
source "$(dirname "$0")/common.sh"
BUILD_TYPE="${1:-Release}"
command -v emcmake > /dev/null || { echo "emcmake not on PATH (source emsdk_env.sh)"; exit 1; }
BUILD_DIR="$EFK_DIR/build-emscripten"
emcmake cmake -S "$EFK_DIR/sokol" -B "$BUILD_DIR" -DCMAKE_BUILD_TYPE="$BUILD_TYPE"
cmake --build "$BUILD_DIR" --target effekseer -j 8
SRC=$(find "$BUILD_DIR" -name "effekseer.a" -type f | head -1)
OUT="$EFK_DIR/libs/emscripten/x86/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; cp "$SRC" "$OUT/effekseer.a"; ls -l "$OUT/effekseer.a"
