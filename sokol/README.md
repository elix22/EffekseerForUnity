# Effekseer for Sokol.NET

This branch (`sokol-dev`) is upstream EffekseerForUnity (`master` here mirrors github.com/effekseer/EffekseerForUnity)
plus what Sokol.NET needs: one native library built from upstream's sources, C# bindings, and the checks that keep both
honest. **No upstream file is changed**: everything Sokol.NET adds is under `sokol/`, `scripts/` (the `*effekseer*`,
`common.sh`, `build-all.sh` and `generate-bindings.sh` files), `bindings/` and `.github/workflows/sokol-*.yml`.
The Effekseer runtime itself is the submodule `Dev/Effekseer` (`../Effekseer.git`, so github.com/elix22/Effekseer here),
at the commit upstream pins.

The library runs the plugin's **CPU renderer**: Effekseer simulates the effects and, for each render pass, leaves vertex
buffers and one draw description per batch (`EffekseerRenderParameter`); Sokol.NET draws them with sokol_gfx on every
back end (Metal, D3D11, OpenGL, GLES3, WebGL2). Textures, models and materials are loaded by the application through
callbacks, so the library has no image decoder and no graphics API code.

| Path | What |
|---|---|
| `sokol/CMakeLists.txt` | the library `effekseer`: the runtime (`Dev/Effekseer/Dev/Cpp/Effekseer`, `EffekseerRendererCommon`), the plugin (`Dev/Cpp/common`, `Dev/Cpp/renderer`, `EffekseerPluginGraphicsUnity.cpp`), and the two files below. Shared on desktop and Android, a framework on iOS, `effekseer.a` for the web |
| `sokol/effekseer_sokol_graphics.cpp` | stands in for `Dev/Cpp/graphicsAPI/EffekseerPluginGraphics.cpp` (which needs every engine renderer): the same `Graphics` members, the CPU renderer only; and compile-time checks that every struct of the C header has its C++ layout |
| `sokol/effekseer_sokol.h` | the plugin's C API as plain C (what the C++ sources already export, nothing new): the input of the bindings |
| `sokol/effekseer_csharp_internal_wrappers.h` | generated: the web build cannot return structs by value through P/Invoke, so the bindings call `<name>_internal(result*, …)` there |
| `sokol/effekseer_csharp_extension.c` | compiles those wrappers into the library |
| `sokol/bindgen/` | `gen_csharp.py`, `gen_ir.py`, `gen_util.py` = copies of the public Sokol.NET generator; `gen_effekseer.py` = everything Effekseer-specific (blittable parameters: `bool` → `byte`, UTF-16 → `char*`, callbacks → `IntPtr`) |
| `bindings/csharp/Effekseer.cs` | the generated C# bindings (namespace `Sokol`, class `Effekseer`, library `effekseer`) |
| `scripts/` | `generate-bindings.sh`, `build-effekseer-<platform>` (macOS, iOS, Android, Linux, Windows, web), `build-all.sh` |
| `sokol/checks/` | `structcheck.py` (every struct the same size in C and C#, blittable), `exportcheck.py` (every C# entry point exported), `csprobe/` (loads, plays and renders an effect through the bindings) |
| `libs/` | committed by CI only (`.github/workflows/sokol-build-libs.yml`), never by hand |
| `.github/workflows/sokol-generate-bindings.yml` | run by hand (Actions tab): regenerates the bindings, checks them, commits them, starts `sokol-build-libs.yml` |

## Two libraries: game and editor

| Library | Where | What |
|---|---|---|
| game | `libs/<platform>/<arch>/release` (every platform) | What games ship. **No network code**: the plugin's network file is replaced by inert stand-ins (`sokol/effekseer_sokol_nonetwork.cpp`); CI checks every game library imports no socket function (`sokol/checks/nonetwork.py`). |
| editor | `libs/<macos\|linux\|windows>/<arch>/editor` | For the GameEditor only (`EFFEKSEER_SOKOL_LIVE_LINK=ON`): the live link with the Effekseer editor (its Network panel, or the editor started with `--connect host:port`, github.com/elix22/Effekseer branch sokol-dev). |

## Use from C#

```csharp
EffekseerInit(maxInstances, maxSquares, reversedDepth: 0, maintainGammaColor: 0, isRightHandedCoordinate: 1,
              threadCount /* 0 on the web */, (int)EffekseerRendererType.EffekseerRendererType_CPU);
EffekseerSetTextureLoaderEvent(load, unload, getId);   // [UnmanagedCallersOnly] function pointers
void* effect = EffekseerLoadEffectOnMemory(bytes, size, path, 1f);
int handle = EffekseerPlayEffect(effect, in parameters);
// each frame
EffekseerUpdate(frames); EffekseerUpdateTime(frames);   // 1 frame = 1/60 s
EffekseerSetProjectionMatrix(0, ref proj[0]); EffekseerSetCameraMatrix(0, ref view[0]);
EffekseerRenderBack(0);  /* draw GetUnityRenderParameter(0..GetUnityRenderParameterCount()) */
EffekseerRenderFront(0); /* the same, after copying the background for distortion */
```

The plugin's commands (play, move, stop) take effect when it renders (`EffekseerRenderBack` / `EffekseerRender`).

## Regenerate the bindings

```bash
./scripts/generate-bindings.sh                         # python3 + clang
python3 sokol/checks/structcheck.py --cc clang         # and --web; CI also runs both on win-x86 (32-bit)
```

## Update from upstream

```bash
git fetch upstream && git checkout master && git merge --ff-only upstream/master && git push origin master
git checkout sokol-dev && git merge master && git submodule update --init Dev/Effekseer
./scripts/generate-bindings.sh   # then push: CI rebuilds and commits libs/
```
