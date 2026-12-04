#!/bin/bash
# Effekseer for Android: ./build-effekseer-android.sh [arm64-v8a|armeabi-v7a|x86_64] [Release|Debug]  (ANDROID_NDK or ANDROID_NDK_HOME)
#   ->  libs/android/<abi>/<release|debug>/libeffekseer.so   (16 KB page aligned on the 64-bit ABIs)
set -e
source "$(dirname "$0")/common.sh"
ABI="${1:-arm64-v8a}"; BUILD_TYPE="${2:-Release}"
NDK="${ANDROID_NDK:-$ANDROID_NDK_HOME}"; [ -d "$NDK" ] || { echo "set ANDROID_NDK"; exit 1; }
BUILD_DIR="$EFK_DIR/build-android-$ABI"
cmake -S "$EFK_DIR/sokol" -B "$BUILD_DIR" "${EFK_CMAKE_COMMON[@]}" -DCMAKE_BUILD_TYPE="$BUILD_TYPE" \
    -DCMAKE_TOOLCHAIN_FILE="$NDK/build/cmake/android.toolchain.cmake" -DANDROID_ABI="$ABI" -DANDROID_PLATFORM=android-26 \
    -DANDROID_STL=c++_static -DANDROID_SUPPORT_FLEXIBLE_PAGE_SIZES=ON -DCMAKE_SHARED_LINKER_FLAGS="-Wl,-z,max-page-size=16384"
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target effekseer -j 8
SRC=$(find "$BUILD_DIR" -name "libeffekseer.so" -type f | head -1)
OUT="$EFK_DIR/libs/android/$ABI/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; cp "$SRC" "$OUT/libeffekseer.so"
READELF=$(find "$NDK/toolchains/llvm/prebuilt" -name llvm-readelf | head -1)
echo "$OUT/libeffekseer.so: LOAD alignment $("$READELF" -l "$OUT/libeffekseer.so" | awk '/LOAD/ {print $NF; exit}'), SONAME $("$READELF" -d "$OUT/libeffekseer.so" | awk '/SONAME/ {print $NF}')"
