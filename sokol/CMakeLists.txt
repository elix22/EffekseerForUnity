# Effekseer for Sokol.NET: upstream's runtime (Dev/Effekseer, the Effekseer submodule) and EffekseerForUnity's plugin
# (Dev/Cpp: its C API and CPU renderer), compiled unchanged, plus sokol/effekseer_sokol_graphics.cpp (the plugin's
# graphics factory, the CPU renderer only) and the C# bindings' web wrappers. One library, "effekseer":
#   shared on macOS, Linux, Windows and Android; a framework on iOS; a static effekseer.a for the web.
#   cmake -S sokol -B build ...   (the scripts/build-effekseer-<platform> scripts set the rest)
cmake_minimum_required(VERSION 3.18)
project(effekseer LANGUAGES C CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_POSITION_INDEPENDENT_CODE ON)

get_filename_component(EFK_ROOT "${CMAKE_CURRENT_SOURCE_DIR}/.." ABSOLUTE)
set(EFK_CPP "${EFK_ROOT}/Dev/Effekseer/Dev/Cpp")      # the Effekseer runtime (submodule Dev/Effekseer)
set(EFK_PLUGIN "${EFK_ROOT}/Dev/Cpp")                 # EffekseerForUnity's plugin
if(NOT EXISTS "${EFK_CPP}/Effekseer/Effekseer.h")
    message(FATAL_ERROR "Dev/Effekseer is empty: git submodule update --init Dev/Effekseer")
endif()

file(GLOB_RECURSE EFK_RUNTIME CONFIGURE_DEPENDS "${EFK_CPP}/Effekseer/*.cpp")
file(GLOB EFK_RENDERER_COMMON CONFIGURE_DEPENDS "${EFK_CPP}/EffekseerRendererCommon/EffekseerRendererCommon/*.cpp")
# images are decoded by the application (its texture loader callback), as in upstream's WebGL build
list(FILTER EFK_RENDERER_COMMON EXCLUDE REGEX ".*/EffekseerRenderer\\.(DDS|Png)TextureLoader\\.cpp$")
file(GLOB EFK_PLUGIN_SOURCES CONFIGURE_DEPENDS "${EFK_PLUGIN}/common/*.cpp" "${EFK_PLUGIN}/renderer/*.cpp")
option(EFFEKSEER_SOKOL_LIVE_LINK "Build the editor library: the live link's network code (desktop only)" OFF)
if(EFFEKSEER_SOKOL_LIVE_LINK)
    message(STATUS "effekseer: the EDITOR library (live link, network code)")
else()
    message(STATUS "effekseer: the GAME library (no network code)")
endif()
if(NOT EFFEKSEER_SOKOL_LIVE_LINK)
    # the game library: the plugin's network file is replaced by inert stand-ins (no socket code at all)
    list(FILTER EFK_PLUGIN_SOURCES EXCLUDE REGEX ".*/EffekseerPluginNetwork\\.cpp$")
    list(APPEND EFK_PLUGIN_SOURCES "${CMAKE_CURRENT_SOURCE_DIR}/effekseer_sokol_nonetwork.cpp")
endif()
set(EFK_SOURCES
    ${EFK_RUNTIME}
    ${EFK_RENDERER_COMMON}
    ${EFK_PLUGIN_SOURCES}
    "${EFK_PLUGIN}/graphicsAPI/EffekseerPluginGraphicsUnity.cpp"
    "${CMAKE_CURRENT_SOURCE_DIR}/effekseer_sokol_graphics.cpp"
    "${CMAKE_CURRENT_SOURCE_DIR}/effekseer_sokol_network.cpp"
    "${CMAKE_CURRENT_SOURCE_DIR}/effekseer_csharp_extension.c")

if(EMSCRIPTEN)
    add_library(effekseer STATIC ${EFK_SOURCES})
    set_target_properties(effekseer PROPERTIES PREFIX "" SUFFIX ".a")   # effekseer.a, as the other web libraries
else()
    add_library(effekseer SHARED ${EFK_SOURCES})
endif()

target_include_directories(effekseer PRIVATE
    "${EFK_CPP}"
    "${EFK_CPP}/Effekseer"
    "${EFK_CPP}/EffekseerRendererCommon"
    # Dev/Cpp/common/EffekseerPlugin.cpp includes the OpenGL (and on Windows the DirectX) renderer's header; nothing of
    # those renderers is compiled or called
    "${EFK_CPP}/EffekseerRendererGL"
    "${EFK_CPP}/EffekseerRendererDX11"
    "${EFK_CPP}/EffekseerRendererDX9"
    "${EFK_CPP}/3rdParty/flatbuffers/include"     # the live link's messages
    "${CMAKE_CURRENT_SOURCE_DIR}")
target_compile_definitions(effekseer PRIVATE __EFFEKSEER_FROM_MAIN_CMAKE__ __DISABLED_DEFAULT_TEXTURE_LOADER__)
# The live link with the Effekseer editor (its Network panel) and EffekseerSokolLiveLinkSend: only in the editor's
# library (libs/<desktop>/<arch>/editor, the GameEditor). The game library (release) has no network code at all: its
# StartNetwork reports off, and CI checks that it imports no socket function.
if(EFFEKSEER_SOKOL_LIVE_LINK)
    if(EMSCRIPTEN OR ANDROID OR IOS)
        message(FATAL_ERROR "EFFEKSEER_SOKOL_LIVE_LINK is for the desktop editor library only")
    endif()
    target_compile_definitions(effekseer PRIVATE __EFFEKSEER_NETWORK_ENABLED__)
endif()
if(ANDROID OR EMSCRIPTEN)
    target_compile_definitions(effekseer PRIVATE __EFFEKSEER_RENDERER_GLES3__)   # GLES3/gl3.h, not GL/gl.h
endif()
if(APPLE)
    target_compile_definitions(effekseer PRIVATE GL_SILENCE_DEPRECATION)
endif()

if(MSVC)
    target_compile_options(effekseer PRIVATE /W1 /utf-8 /MP)
    target_compile_definitions(effekseer PRIVATE _CRT_SECURE_NO_WARNINGS NOMINMAX)
else()
    target_compile_options(effekseer PRIVATE -w)
endif()

if(NOT APPLE AND NOT MSVC AND NOT EMSCRIPTEN)
    target_link_options(effekseer PRIVATE "$<$<CONFIG:Release>:-s>")   # stripped (the exported symbols stay)
endif()

if(ANDROID)
    # 16 KB pages (Android 15+): every native library aligned (the scripts also pass -z max-page-size=16384)
    target_link_options(effekseer PRIVATE "-Wl,-z,max-page-size=16384")
    target_link_libraries(effekseer PRIVATE log)
endif()

if(IOS)
    # loaded by the app as @rpath/effekseer.framework/effekseer
    set_target_properties(effekseer PROPERTIES
        FRAMEWORK TRUE
        FRAMEWORK_VERSION A
        MACOSX_FRAMEWORK_IDENTIFIER com.effekseer.effekseer
        XCODE_ATTRIBUTE_IPHONEOS_DEPLOYMENT_TARGET "15.0")
endif()

if(WIN32)
    target_link_libraries(effekseer PRIVATE shlwapi)
    if(EFFEKSEER_SOKOL_LIVE_LINK)
        target_link_libraries(effekseer PRIVATE ws2_32)
    endif()
endif()

if(UNIX AND NOT APPLE AND NOT ANDROID AND NOT EMSCRIPTEN)
    find_package(Threads REQUIRED)
    target_link_libraries(effekseer PRIVATE Threads::Threads)
endif()
