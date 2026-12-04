/* effekseer_sokol.h - the C API of the Effekseer plugin (Dev/Cpp/common, Dev/Cpp/renderer) as plain C, for Sokol.NET.

   The library is upstream's plugin unchanged, run with its CPU renderer (EffekseerInit(..., rendererType = 1)): Effekseer
   simulates the effects and, after EffekseerRenderBack / EffekseerRenderFront, leaves vertex buffers and one
   EffekseerRenderParameter per draw for the application to draw (Sokol.NET: sokol_gfx). This header only declares what the
   C++ sources already export, with C types of the same layout (sokol/effekseer_sokol_graphics.cpp checks every struct
   against its C++ original at compile time). Strings are UTF-16 (char16_t on the C++ side).

   Bindings: sokol/bindgen/gen_effekseer.py reads this header and writes bindings/csharp/Effekseer.cs. */
#ifndef EFFEKSEER_SOKOL_H
#define EFFEKSEER_SOKOL_H

#include <stdint.h>
#include <stdbool.h>

#if defined(_WIN32)
#define EFFEKSEER_SOKOL_API __declspec(dllexport)
#else
#define EFFEKSEER_SOKOL_API __attribute__((visibility("default")))
#endif

#ifdef __cplusplus
extern "C" {
#endif

/* ---- types ------------------------------------------------------------------------------------------------------- */

/* EffekseerRenderer::RendererShaderType */
typedef enum EffekseerMaterialType {
    EffekseerMaterialType_Unlit = 0,
    EffekseerMaterialType_Lit = 1,
    EffekseerMaterialType_BackDistortion = 2,
    EffekseerMaterialType_AdvancedUnlit = 3,
    EffekseerMaterialType_AdvancedLit = 4,
    EffekseerMaterialType_AdvancedBackDistortion = 5,
    EffekseerMaterialType_Material = 6,
} EffekseerMaterialType;

/* EffekseerPlugin::ExternalTextureType */
typedef enum EffekseerExternalTextureType {
    EffekseerExternalTextureType_Background = 0,
    EffekseerExternalTextureType_Depth = 1,
} EffekseerExternalTextureType;

/* EffekseerPlugin::RendererType: Sokol.NET always passes CPU (the plugin's CPU renderer) */
typedef enum EffekseerRendererType {
    EffekseerRendererType_Native = 0,
    EffekseerRendererType_CPU = 1,
} EffekseerRendererType;

/* MultiThreadedEffekseerManager::PlayEffectParameters */
typedef struct EffekseerPlayEffectParameters {
    float Position[3];
    float Rotation[4];    /* axis x y z and angle (radians): (0, 1, 0, 0) = none */
    float Scale[3];
    int32_t Visible;
    float Speed;
    float DynamicInputs[4];
    int32_t DynamicInputFlags;
} EffekseerPlayEffectParameters;

/* StrideBufferParameter: one vertex buffer of the frame, all vertices of one stride */
typedef struct EffekseerStrideBufferParameter {
    int32_t Stride;
    int32_t Size;
    void* Ptr;
} EffekseerStrideBufferParameter;

typedef struct EffekseerFlipbookParameters {
    int32_t Enable;
    int32_t LoopType;
    int32_t DivideX;
    int32_t DivideY;
    float OneSizeX;
    float OneSizeY;
    float OffsetX;
    float OffsetY;
} EffekseerFlipbookParameters;

typedef struct EffekseerEdgeParameters {
    float Color[4];
    float Threshold;
    float ColorScaling;
} EffekseerEdgeParameters;

typedef struct EffekseerFalloffParameter {
    int32_t ColorBlendType;
    float BeginColor[4];
    float EndColor[4];
    float Pow;
} EffekseerFalloffParameter;

/* UnityRenderParameter: one draw. RenderMode 0 = sprites (ElementCount quads at VertexBufferOffset of the stride buffer
   VertexBufferStride), 1 = model instances (ElementCount EffekseerModelParameter1 at VertexBufferOffset and
   EffekseerModelParameter2 at AdvancedBufferOffset of the info buffer). */
typedef struct EffekseerRenderParameter {
    int32_t RenderMode;
    int32_t MaterialType; /* EffekseerMaterialType */
    int32_t VertexBufferOffset;
    int32_t AdvancedBufferOffset;
    int32_t VertexBufferStride;
    int32_t CustomData1BufferOffset;
    int32_t CustomData2BufferOffset;
    int32_t UniformBufferOffset;
    int32_t ElementCount;
    EffekseerFlipbookParameters FlipbookParams;
    float UVDistortionIntensity;
    int32_t TextureBlendType;
    float BlendUVDistortionIntensity;
    int32_t EnableFalloff;
    EffekseerFalloffParameter FalloffParam;
    float EmissiveScaling;
    EffekseerEdgeParameters EdgeParams;
    float SoftParticleParam[4];
    float ReconstructionParam1[4];
    float ReconstructionParam2[4];
    float PredefinedUniform[4];
    int32_t ZTest;
    int32_t ZWrite;
    int32_t Blend;   /* 0 opacity, 1 blend, 2 add, 3 sub, 4 mul */
    int32_t Culling; /* 0 back, 1 front, 2 none */
    float DistortionIntensity;
    int32_t IsRefraction;
    void* TexturePtrs[8];
    int32_t TextureFilterTypes[8]; /* 0 nearest, 1 linear */
    int32_t TextureWrapTypes[8];   /* 0 repeat, 1 clamp, 2 mirror */
    int32_t TextureCount;
    void* MaterialPtr;
    void* ModelPtr;
} EffekseerRenderParameter;

/* UnityVertex: an unlit sprite vertex (36 bytes) */
typedef struct EffekseerVertex {
    float Pos[3];
    float UV[2];
    float Col[4];
} EffekseerVertex;

/* UnityDynamicVertex: a lit / distortion / material sprite vertex */
typedef struct EffekseerDynamicVertex {
    float Pos[3];
    float Col[4];
    float Normal[3];
    float Tangent[3];
    float UV1[2];
    float UV2[2];
    float ParticleTime[2];
} EffekseerDynamicVertex;

/* AdvancedVertexParameter: the advanced (alpha / distortion / blend) data of a sprite vertex, its own stride buffer */
typedef struct EffekseerAdvancedVertexParameter {
    float AlphaUV[2];
    float UVDistortionUV[2];
    float BlendUV[2];
    float BlendAlphaUV[2];
    float BlendUVDistortionUV[2];
    float FlipbookIndexAndNextRate;
    float AlphaThreshold;
} EffekseerAdvancedVertexParameter;

/* UnityModelParameter1 (renderer/EffekseerRendererImplemented.cpp): one model instance */
typedef struct EffekseerModelParameter1 {
    float Matrix[16];
    float UV[4];
    float VColor[4];
    int32_t Time;
} EffekseerModelParameter1;

/* UnityModelParameter2: the advanced data of one model instance */
typedef struct EffekseerModelParameter2 {
    float AlphaUV[4];
    float DistortionUV[4];
    float BlendUV[4];
    float BlendAlphaUV[4];
    float BlendDistortionUV[4];
    float FlipbookIndexAndNextRate;
    float AlphaThreshold;
    float ViewOffsetDistance;
    float ParticleTime[2];
} EffekseerModelParameter2;

/* Effekseer::Model::Vertex / Face: a procedural model handed to the generator callback */
typedef struct EffekseerModelVertex {
    float Position[3];
    float Normal[3];
    float Binormal[3];
    float Tangent[3];
    float UV1[2];
    float UV2[2];
    uint8_t VColor[4];
} EffekseerModelVertex;

typedef struct EffekseerModelFace {
    int32_t Indexes[3];
} EffekseerModelFace;

/* Loader and player callbacks (the application's): paths are UTF-16. A load returns the application's own handle for
   the resource; Effekseer hands it back in EffekseerRenderParameter.TexturePtrs / ModelPtr / MaterialPtr. */
typedef int32_t EffekseerGetIdFromPathFn(const uint16_t* path);
typedef void* EffekseerTextureLoadFn(const uint16_t* path, int32_t* width, int32_t* height, int32_t* format, int32_t* mipLevels);
typedef void EffekseerTextureUnloadFn(int32_t id, void* nativePtr);
/* model / curve / material loads: copy into data when dataSize is enough, else set *requiredDataSize and return NULL */
typedef void* EffekseerModelLoadFn(const uint16_t* path, void* data, int32_t dataSize, int32_t* requiredDataSize);
typedef void EffekseerModelUnloadFn(int32_t id, void* modelPtr);
typedef void* EffekseerCurveLoadFn(const uint16_t* path, void* data, int32_t dataSize, int32_t* requiredDataSize);
typedef void EffekseerCurveUnloadFn(int32_t id, void* curvePtr);
typedef void* EffekseerMaterialLoadFn(const uint16_t* path, void* materialBuffer, int32_t materialBufferSize, int32_t* requiredMaterialBufferSize,
                                      void* cachedMaterialBuffer, int32_t cachedMaterialBufferSize, int32_t* requiredCachedMaterialBufferSize);
typedef void EffekseerMaterialUnloadFn(int32_t id, void* materialPtr);
typedef void* EffekseerProceduralModelGenerateFn(EffekseerModelVertex* vertices, int32_t vertexCount, EffekseerModelFace* faces, int32_t faceCount);
typedef void EffekseerProceduralModelUngenerateFn(void* modelPtr);
typedef uintptr_t EffekseerSoundLoadFn(const uint16_t* path);
typedef void EffekseerSoundUnloadFn(uintptr_t nativePtr);
typedef void EffekseerSoundPlayFn(void* tag, uintptr_t data, float volume, float pan, float pitch, bool mode3D, float x, float y, float z, float distance);
typedef void EffekseerSoundStopTagFn(void* tag);
typedef void EffekseerSoundPauseTagFn(void* tag, bool pause);
typedef bool EffekseerSoundCheckPlayingTagFn(void* tag);
typedef void EffekseerSoundStopAllFn(void);

#ifndef EFFEKSEER_SOKOL_TYPES_ONLY

/* ---- lifetime (common/EffekseerPlugin.cpp) ------------------------------------------------------------------------ */

/* rendererType: EffekseerRendererType_CPU. threadCount >= 2 starts worker threads (not on the web). */
EFFEKSEER_SOKOL_API void EffekseerInit(int32_t maxInstances, int32_t maxSquares, int32_t reversedDepth, int32_t maintainGammaColor,
                                       int32_t isRightHandedCoordinate, int32_t threadCount, int32_t rendererType);
EFFEKSEER_SOKOL_API void EffekseerTerm(void);

/* ---- time and update (common/EffekseerPluginCommon.cpp); frames are 1/60 s -------------------------------------------- */

EFFEKSEER_SOKOL_API void EffekseerUpdateTime(float deltaFrame);
EFFEKSEER_SOKOL_API void EffekseerResetTime(void);
EFFEKSEER_SOKOL_API void EffekseerUpdate(float deltaFrame);
EFFEKSEER_SOKOL_API void EffekseerUpdateHandle(int32_t handle, float deltaFrame);
EFFEKSEER_SOKOL_API void EffekseerUpdateHandleToMoveToFrame(int32_t handle, float frame);
EFFEKSEER_SOKOL_API void EffekseerSetTimeScaleByGroup(int64_t groupMask, float timeScale);

/* ---- effects ---------------------------------------------------------------------------------------------------------- */

EFFEKSEER_SOKOL_API void* EffekseerLoadEffect(const uint16_t* path, float magnification);
EFFEKSEER_SOKOL_API void* EffekseerLoadEffectOnMemory(void* data, int32_t size, const uint16_t* path, float magnification);
EFFEKSEER_SOKOL_API void EffekseerReleaseEffect(void* effect);
EFFEKSEER_SOKOL_API void EffekseerReloadResources(void* effect);
EFFEKSEER_SOKOL_API void EffekseerUnloadResources(void* effect);
EFFEKSEER_SOKOL_API float EffekseerGetEffectMagnification(void* effect);

/* ---- playing instances (a handle) ------------------------------------------------------------------------------------ */

EFFEKSEER_SOKOL_API int32_t EffekseerPlayEffect(void* effect, const EffekseerPlayEffectParameters* param);
EFFEKSEER_SOKOL_API void EffekseerStopEffect(int32_t handle);
EFFEKSEER_SOKOL_API void EffekseerStopRoot(int32_t handle);
EFFEKSEER_SOKOL_API void EffekseerStopAllEffects(void);
EFFEKSEER_SOKOL_API void EffekseerSetPausedToAllEffects(int32_t paused);
EFFEKSEER_SOKOL_API int32_t EffekseerExists(int32_t handle);
EFFEKSEER_SOKOL_API int32_t EffekseerGetShown(int32_t handle);
EFFEKSEER_SOKOL_API void EffekseerSetShown(int32_t handle, int32_t shown);
EFFEKSEER_SOKOL_API int32_t EffekseerGetPaused(int32_t handle);
EFFEKSEER_SOKOL_API void EffekseerSetPaused(int32_t handle, int32_t paused);
EFFEKSEER_SOKOL_API float EffekseerGetSpeed(int32_t handle);
EFFEKSEER_SOKOL_API void EffekseerSetSpeed(int32_t handle, float speed);
EFFEKSEER_SOKOL_API void EffekseerSetLocation(int32_t handle, float x, float y, float z);
EFFEKSEER_SOKOL_API void EffekseerSetRotation(int32_t handle, float x, float y, float z, float angle);
EFFEKSEER_SOKOL_API void EffekseerSetScale(int32_t handle, float x, float y, float z);
EFFEKSEER_SOKOL_API void EffekseerSetAllColor(int32_t handle, int32_t r, int32_t g, int32_t b, int32_t a);
EFFEKSEER_SOKOL_API void EffekseerSetTargetLocation(int32_t handle, float x, float y, float z);
EFFEKSEER_SOKOL_API float EffekseerGetDynamicInput(int32_t handle, int32_t index);
EFFEKSEER_SOKOL_API void EffekseerSetDynamicInput(int32_t handle, int32_t index, float value);
EFFEKSEER_SOKOL_API void EffekseerSendTrigger(int32_t handle, int32_t index);
EFFEKSEER_SOKOL_API void EffekseerSetLayer(int32_t handle, int32_t layer);
EFFEKSEER_SOKOL_API void EffekseerSetGroupMask(int32_t handle, int64_t groupMask);
EFFEKSEER_SOKOL_API int32_t EffekseerGetInstanceCount(int32_t handle);
EFFEKSEER_SOKOL_API int32_t EffekseerGetRestInstancesCount(void);
EFFEKSEER_SOKOL_API int32_t EffekseerGetCameraCullingMaskToShowAllEffects(void);
EFFEKSEER_SOKOL_API const uint16_t* Effekseer_Manager_GetName(int32_t handle);
EFFEKSEER_SOKOL_API int32_t Effekseer_Manager_GetEffectHandles(int32_t* dst, int32_t count);

/* ---- lights, cameras, render paths ------------------------------------------------------------------------------------ */

EFFEKSEER_SOKOL_API void EffekseerSetLightDirection(float x, float y, float z);
EFFEKSEER_SOKOL_API void EffekseerSetLightColor(int32_t r, int32_t g, int32_t b);
EFFEKSEER_SOKOL_API void EffekseerSetLightAmbientColor(int32_t r, int32_t g, int32_t b);
/* 16 floats, column-major (m00 m10 m20 m30 m01 ...) */
EFFEKSEER_SOKOL_API void EffekseerSetProjectionMatrix(int32_t renderId, float* matrixArray);
EFFEKSEER_SOKOL_API void EffekseerSetCameraMatrix(int32_t renderId, float* matrixArray);
EFFEKSEER_SOKOL_API void EffekseerSetRenderSettings(int32_t renderId, bool renderIntoTexture);
EFFEKSEER_SOKOL_API void EffekseerSetRenderingCameraCullingMask(int32_t renderId, int32_t cameraCullingMask);
/* texture: the application's handle (as a loaded texture's); EffekseerExternalTextureType */
EFFEKSEER_SOKOL_API void EffekseerSetExternalTexture(int32_t renderId, int32_t type, void* texture);
EFFEKSEER_SOKOL_API void EffekseerSetIsTextureFlipped(int32_t isFlipped);
EFFEKSEER_SOKOL_API void EffekseerSetIsBackgroundTextureFlipped(int32_t isFlipped);
EFFEKSEER_SOKOL_API void EffekseerAddRemovingRenderPath(int32_t renderId);

/* Fills the CPU renderer's buffers for render path renderId: Back = the effects behind distortion (draw first), Front = the
   distortion and what is drawn after it. After each, read the buffers below and draw them. */
EFFEKSEER_SOKOL_API void EffekseerRenderBack(int32_t renderId);
EFFEKSEER_SOKOL_API void EffekseerRenderFront(int32_t renderId);
/* Both at once (no distortion split). */
EFFEKSEER_SOKOL_API void EffekseerRender(int32_t renderId);

/* ---- the CPU renderer's buffers (renderer/EffekseerRendererImplemented.cpp) ------------------------------------------ */

EFFEKSEER_SOKOL_API int32_t GetUnityRenderParameterCount(void);
EFFEKSEER_SOKOL_API void GetUnityRenderParameter(EffekseerRenderParameter* dst, int32_t index);
EFFEKSEER_SOKOL_API void* GetUnityRenderInfoBuffer(void);
EFFEKSEER_SOKOL_API int32_t GetUnityStrideBufferCount(void);
EFFEKSEER_SOKOL_API EffekseerStrideBufferParameter GetUnityStrideBufferParameter(int32_t index);

/* ---- resource loaders (the application's callbacks) ------------------------------------------------------------------- */

EFFEKSEER_SOKOL_API void EffekseerSetTextureLoaderEvent(EffekseerTextureLoadFn* load, EffekseerTextureUnloadFn* unload, EffekseerGetIdFromPathFn* getId);
EFFEKSEER_SOKOL_API void EffekseerSetModelLoaderEvent(EffekseerModelLoadFn* load, EffekseerModelUnloadFn* unload, EffekseerGetIdFromPathFn* getId);
EFFEKSEER_SOKOL_API void EffekseerSetMaterialLoaderEvent(EffekseerMaterialLoadFn* load, EffekseerMaterialUnloadFn* unload, EffekseerGetIdFromPathFn* getId);
EFFEKSEER_SOKOL_API void EffekseerSetCurveLoaderEvent(EffekseerCurveLoadFn* load, EffekseerCurveUnloadFn* unload, EffekseerGetIdFromPathFn* getId);
EFFEKSEER_SOKOL_API void EffekseerSetProceduralModelGeneratorEvent(EffekseerProceduralModelGenerateFn* generate, EffekseerProceduralModelUngenerateFn* ungenerate);
EFFEKSEER_SOKOL_API void EffekseerSetSoundLoaderEvent(EffekseerSoundLoadFn* load, EffekseerSoundUnloadFn* unload, EffekseerGetIdFromPathFn* getId);
EFFEKSEER_SOKOL_API void EffekseerSetSoundPlayerEvent(EffekseerSoundPlayFn* play, EffekseerSoundStopTagFn* stopTag, EffekseerSoundPauseTagFn* pauseTag,
                                                      EffekseerSoundCheckPlayingTagFn* checkPlayingTag, EffekseerSoundStopAllFn* stopAll);

/* ---- live link with the Effekseer editor: ONLY in the editor library ---------------------------------------------------
   The game library (libs/<platform>/.../release, what games ship) has no network code: these do nothing there (StartNetwork
   returns 0, EffekseerSokolLiveLinkSend returns 0; sokol/effekseer_sokol_nonetwork.cpp) and CI checks that it imports no
   socket function. The editor library (libs/<desktop>/<arch>/editor, EFFEKSEER_SOKOL_LIVE_LINK=ON) is for the GameEditor. */

/* A server for the editor's Network panel (port 60000 there by default): effects loaded while it runs are registered under
   their name (the file name without extension, as the editor sends), and an edit sent by the editor replaces the effect
   in place. Returns 1 when listening. */
EFFEKSEER_SOKOL_API int32_t StartNetwork(int32_t port);
EFFEKSEER_SOKOL_API void StopNetwork(void);
/* Applies what the editor sent; call once a frame while the link runs. */
EFFEKSEER_SOKOL_API void UpdateNetwork(void);
/* Sends an effect to a running link (host:port) under key, as the editor does: for tools (pushing an effect to a game on a
   phone) and tests (sokol/effekseer_sokol_network.cpp). Returns 1 when it was sent. */
EFFEKSEER_SOKOL_API int32_t EffekseerSokolLiveLinkSend(const char* host, int32_t port, const uint16_t* key, void* data, int32_t size);

#endif /* EFFEKSEER_SOKOL_TYPES_ONLY */

#ifdef __cplusplus
}
#endif

#endif /* EFFEKSEER_SOKOL_H */
