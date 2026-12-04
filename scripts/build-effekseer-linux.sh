#!/bin/bash
# Effekseer for Linux x64: ./build-effekseer-linux.sh [Release|Debug]  ->  libs/linux/X64/<release|debug>/libeffekseer.so
set -e
source "$(dirname "$0")/common.sh"
BUILD_TYPE="${1:-Release}"
BUILD_DIR="$EFK_DIR/build-linux"
cmake -S "$EFK_DIR/sokol" -B "$BUILD_DIR" "${EFK_CMAKE_COMMON[@]}" -DCMAKE_BUILD_TYPE="$BUILD_TYPE"
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target effekseer -j "$(nproc)"
SRC=$(find "$BUILD_DIR" -name "libeffekseer.so" -type f | head -1)
OUT="$EFK_DIR/libs/linux/X64/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; cp "$SRC" "$OUT/libeffekseer.so"; file "$OUT/libeffekseer.so"
