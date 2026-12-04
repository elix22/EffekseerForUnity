# Shared settings for the Effekseer library builds (sourced by build-effekseer-*.sh).
EFK_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
EFK_CMAKE_COMMON=(
    -DCMAKE_PLATFORM_NO_VERSIONED_SONAME=ON
)
lower() { echo "$1" | tr '[:upper:]' '[:lower:]'; }
[ -f "$EFK_DIR/Dev/Effekseer/Dev/Cpp/Effekseer/Effekseer.h" ] || { echo "Dev/Effekseer is empty: git submodule update --init Dev/Effekseer"; exit 1; }
