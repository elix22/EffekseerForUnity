#!/bin/bash
# Build every Effekseer library this machine can (CI builds them all: .github/workflows/build-libs.yml).
# Local builds are for debugging: libs/ is committed by CI only.
set -e
D="$(dirname "$0")"
case "$(uname -s)" in
    Darwin*) "$D/build-effekseer-macos.sh" arm64; "$D/build-effekseer-macos.sh" x86_64; "$D/build-effekseer-ios.sh" ;;
    Linux*)  "$D/build-effekseer-linux.sh" ;;
esac
if [ -n "$ANDROID_NDK$ANDROID_NDK_HOME" ]; then "$D/build-effekseer-android-all.sh"; fi
if command -v emcmake > /dev/null; then "$D/build-effekseer-web.sh"; fi
