#!/bin/bash
# Effekseer for Linux x64: ./build-effekseer-linux.sh [Release|Debug] [game|editor]
#   ->  libs/linux/X64/<release|debug>/libeffekseer.so (game: no network code), libs/linux/X64/editor/libeffekseer.so (editor: live link)
set -e
source "$(dirname "$0")/common.sh"
BUILD_TYPE="${1:-Release}"; VARIANT="${2:-game}"
BUILD_DIR="$EFK_DIR/build-linux-$VARIANT"
cmake -S "$EFK_DIR/sokol" -B "$BUILD_DIR" "${EFK_CMAKE_COMMON[@]}" -DCMAKE_BUILD_TYPE="$BUILD_TYPE" -DEFFEKSEER_SOKOL_LIVE_LINK=$([ "$VARIANT" = editor ] && echo ON || echo OFF)
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target effekseer -j "$(nproc)"
SRC=$(find "$BUILD_DIR" -name "libeffekseer.so" -type f | head -1)
OUT="$EFK_DIR/libs/linux/X64/$(lower "$BUILD_TYPE")"
[ "$VARIANT" = editor ] && OUT="${OUT%/*}/editor"
mkdir -p "$OUT"; cp "$SRC" "$OUT/libeffekseer.so"; file "$OUT/libeffekseer.so"
