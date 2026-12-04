#!/bin/bash
# Effekseer for macOS: ./build-effekseer-macos.sh [arm64|x86_64] [Release|Debug] [game|editor]
#   ->  libs/macos/<arm64|X64>/<release|debug>/libeffekseer.dylib (game: no network code)
#   ->  libs/macos/<arm64|X64>/editor/libeffekseer.dylib (editor: the live link with the Effekseer editor)
set -e
source "$(dirname "$0")/common.sh"
ARCH="${1:-arm64}"; BUILD_TYPE="${2:-Release}"; VARIANT="${3:-game}"
ARCH_DIR="$ARCH"; [ "$ARCH" = "x86_64" ] && ARCH_DIR="X64"
BUILD_DIR="$EFK_DIR/build-macos-$ARCH-$VARIANT"
cmake -S "$EFK_DIR/sokol" -B "$BUILD_DIR" "${EFK_CMAKE_COMMON[@]}" -DCMAKE_BUILD_TYPE="$BUILD_TYPE" -DEFFEKSEER_SOKOL_LIVE_LINK=$([ "$VARIANT" = editor ] && echo ON || echo OFF) \
    -DCMAKE_OSX_ARCHITECTURES="$ARCH" -DCMAKE_OSX_DEPLOYMENT_TARGET=11.0
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target effekseer -j 8
SRC=$(find "$BUILD_DIR" -name "libeffekseer*.dylib" -type f | head -1)
OUT="$EFK_DIR/libs/macos/$ARCH_DIR/$(lower "$BUILD_TYPE")"
[ "$VARIANT" = editor ] && OUT="${OUT%/*}/editor"
mkdir -p "$OUT"; rm -f "$OUT"/libeffekseer*.dylib
cp "$SRC" "$OUT/libeffekseer.dylib"
install_name_tool -id "@loader_path/libeffekseer.dylib" "$OUT/libeffekseer.dylib"
codesign --force --sign - "$OUT/libeffekseer.dylib"
file "$OUT/libeffekseer.dylib"
