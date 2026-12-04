#!/bin/bash
# Effekseer for iOS (device): ./build-effekseer-ios.sh [Release|Debug]  ->  libs/ios/<release|debug>/effekseer.framework
set -e
source "$(dirname "$0")/common.sh"
BUILD_TYPE="${1:-Release}"
BUILD_DIR="$EFK_DIR/build-ios"
rm -rf "$BUILD_DIR"
cmake -S "$EFK_DIR/sokol" -B "$BUILD_DIR" -G Xcode "${EFK_CMAKE_COMMON[@]}" -DCMAKE_BUILD_TYPE="$BUILD_TYPE" \
    -DCMAKE_SYSTEM_NAME=iOS -DCMAKE_OSX_ARCHITECTURES=arm64 -DCMAKE_OSX_DEPLOYMENT_TARGET=15.0 \
    -DCMAKE_XCODE_ATTRIBUTE_CODE_SIGNING_ALLOWED=NO -DCMAKE_XCODE_ATTRIBUTE_DEVELOPMENT_TEAM=""
cmake --build "$BUILD_DIR" --config "$BUILD_TYPE" --target effekseer -- -quiet
FW=$(find "$BUILD_DIR" -name "effekseer.framework" -type d | head -1)
[ -n "$FW" ] || { echo "effekseer.framework not found"; exit 1; }
OUT="$EFK_DIR/libs/ios/$(lower "$BUILD_TYPE")"
mkdir -p "$OUT"; rm -rf "$OUT/effekseer.framework"; cp -R "$FW" "$OUT/effekseer.framework"
/usr/libexec/PlistBuddy -c "Set :MinimumOSVersion 15.0" "$OUT/effekseer.framework/Info.plist" 2>/dev/null \
  || /usr/libexec/PlistBuddy -c "Add :MinimumOSVersion string 15.0" "$OUT/effekseer.framework/Info.plist"
file "$OUT/effekseer.framework/effekseer"
