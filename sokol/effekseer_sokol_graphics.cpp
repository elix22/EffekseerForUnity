// effekseer_sokol_graphics.cpp - Sokol.NET's stand-in for Dev/Cpp/graphicsAPI/EffekseerPluginGraphics.cpp.
//
// Upstream's file creates a renderer for each engine back end (OpenGL, D3D11, D3D12, consoles) and so needs those
// renderers' libraries. Sokol.NET draws with sokol_gfx from C#, so the plugin always runs its CPU renderer
// (GraphicsUnity, Dev/Cpp/graphicsAPI/EffekseerPluginGraphicsUnity.cpp, compiled unchanged): this file gives the
// Graphics base class the same members as upstream's, with only that renderer behind Graphics::Create.
// It also checks, at compile time, that every struct of sokol/effekseer_sokol.h (the C API the C# bindings use) has the
// layout of its C++ original.

#include "../Dev/Cpp/graphicsAPI/EffekseerPluginGraphics.h"
#include "../Dev/Cpp/graphicsAPI/EffekseerPluginGraphicsUnity.h"
#include "../Dev/Cpp/renderer/EffekseerRendererImplemented.h"

#include <EffekseerRendererCommon/EffekseerRenderer.Renderer.h>

#include <cstddef>

#define EFFEKSEER_SOKOL_TYPES_ONLY
#include "effekseer_sokol.h"

namespace EffekseerPlugin
{

Graphics* Graphics::Create(UnityGfxRenderer renderer, bool isUnityRenderer, bool doFallback)
{
	// the CPU renderer whatever was asked: there is no other back end in this library
	return new GraphicsUnity();
}

void Graphics::SetBackGroundTextureToRenderer(EffekseerRenderer::Renderer* renderer, Effekseer::Backend::TextureRef backgroundTexture)
{
	renderer->SetBackground(backgroundTexture);
}

void Graphics::SetDepthTextureToRenderer(EffekseerRenderer::Renderer* renderer,
										 const Effekseer::Matrix44& projectionMatrix,
										 Effekseer::Backend::TextureRef depthTexture)
{
	if (depthTexture == nullptr)
	{
		renderer->SetDepth(nullptr, EffekseerRenderer::DepthReconstructionParameter{});
		return;
	}

	EffekseerRenderer::DepthReconstructionParameter param;
	param.DepthBufferScale = 1.0f;
	param.DepthBufferOffset = 0.0f;
	param.ProjectionMatrix33 = projectionMatrix.Values[2][2];
	param.ProjectionMatrix43 = projectionMatrix.Values[2][3];
	param.ProjectionMatrix34 = projectionMatrix.Values[3][2];
	param.ProjectionMatrix44 = projectionMatrix.Values[3][3];
	renderer->SetDepth(depthTexture, param);
}

Effekseer::ProceduralModelGeneratorRef Graphics::Create(ProceduralModelGeneratorGenerate generate,
														ProceduralModelGeneratorUngenerate ungenerate)
{
	return Effekseer::MakeRefPtr<ProceduralModelGenerator>();
}

} // namespace EffekseerPlugin

// EffekseerPlugin.cpp's RegisterPlugin calls the host engine's static-plugin registration on iOS and the web, where the engine links the
// plugin into the player. Nothing registers here (Sokol.NET calls EffekseerInit itself); these keep the link complete.
#if defined(__APPLE__)
#include <TargetConditionals.h>
#endif
#if (defined(__APPLE__) && (TARGET_OS_IPHONE || TARGET_IPHONE_SIMULATOR)) || defined(__EMSCRIPTEN__)
typedef void(UNITY_INTERFACE_API* PluginLoadFunc)(IUnityInterfaces* unityInterfaces);
typedef void(UNITY_INTERFACE_API* PluginUnloadFunc)();
extern "C" void UnityRegisterRenderingPlugin(PluginLoadFunc, PluginUnloadFunc) {}
extern "C" void UnityRegisterRenderingPluginV5(PluginLoadFunc, PluginUnloadFunc) {}
#endif

// ---- the C API's structs have the C++ layouts --------------------------------------------------------------------------

#define EFK_SAME_SIZE(c, cpp) static_assert(sizeof(c) == sizeof(cpp), #c " is not the size of " #cpp)
#define EFK_SAME_OFFSET(c, cf, cpp, cppf) static_assert(offsetof(c, cf) == offsetof(cpp, cppf), #c "." #cf " is not at " #cpp "." #cppf)

EFK_SAME_SIZE(EffekseerPlayEffectParameters, EffekseerPlugin::MultiThreadedEffekseerManager::PlayEffectParameters);
EFK_SAME_OFFSET(EffekseerPlayEffectParameters, DynamicInputFlags, EffekseerPlugin::MultiThreadedEffekseerManager::PlayEffectParameters, DynamicInputFlags);

EFK_SAME_SIZE(EffekseerStrideBufferParameter, StrideBufferParameter);
EFK_SAME_OFFSET(EffekseerStrideBufferParameter, Ptr, StrideBufferParameter, Ptr);
EFK_SAME_SIZE(EffekseerFlipbookParameters, FlipbookParameters);
EFK_SAME_SIZE(EffekseerEdgeParameters, EdgeParameters);
EFK_SAME_SIZE(EffekseerFalloffParameter, FalloffParameter);

EFK_SAME_SIZE(EffekseerRenderParameter, UnityRenderParameter);
EFK_SAME_OFFSET(EffekseerRenderParameter, ElementCount, UnityRenderParameter, ElementCount);
EFK_SAME_OFFSET(EffekseerRenderParameter, FlipbookParams, UnityRenderParameter, FlipbookParams);
EFK_SAME_OFFSET(EffekseerRenderParameter, FalloffParam, UnityRenderParameter, FalloffParam);
EFK_SAME_OFFSET(EffekseerRenderParameter, EdgeParams, UnityRenderParameter, EdgeParams);
EFK_SAME_OFFSET(EffekseerRenderParameter, SoftParticleParam, UnityRenderParameter, SoftParticleParam);
EFK_SAME_OFFSET(EffekseerRenderParameter, PredefinedUniform, UnityRenderParameter, PredefinedUniform);
EFK_SAME_OFFSET(EffekseerRenderParameter, ZTest, UnityRenderParameter, ZTest);
EFK_SAME_OFFSET(EffekseerRenderParameter, IsRefraction, UnityRenderParameter, IsRefraction);
EFK_SAME_OFFSET(EffekseerRenderParameter, TexturePtrs, UnityRenderParameter, TexturePtrs);
EFK_SAME_OFFSET(EffekseerRenderParameter, TextureFilterTypes, UnityRenderParameter, TextureFilterTypes);
EFK_SAME_OFFSET(EffekseerRenderParameter, TextureWrapTypes, UnityRenderParameter, TextureWrapTypes);
EFK_SAME_OFFSET(EffekseerRenderParameter, TextureCount, UnityRenderParameter, TextureCount);
EFK_SAME_OFFSET(EffekseerRenderParameter, MaterialPtr, UnityRenderParameter, MaterialPtr);
EFK_SAME_OFFSET(EffekseerRenderParameter, ModelPtr, UnityRenderParameter, ModelPtr);
static_assert(Effekseer::TextureSlotMax == 8, "EffekseerRenderParameter has 8 texture slots");

EFK_SAME_SIZE(EffekseerVertex, EffekseerRendererUnity::UnityVertex);
EFK_SAME_SIZE(EffekseerDynamicVertex, EffekseerRendererUnity::UnityDynamicVertex);
EFK_SAME_OFFSET(EffekseerDynamicVertex, UV1, EffekseerRendererUnity::UnityDynamicVertex, UV1);
EFK_SAME_SIZE(EffekseerAdvancedVertexParameter, EffekseerRendererUnity::AdvancedVertexParameter);

EFK_SAME_SIZE(EffekseerModelVertex, Effekseer::Model::Vertex);
EFK_SAME_OFFSET(EffekseerModelVertex, VColor, Effekseer::Model::Vertex, VColor);
EFK_SAME_SIZE(EffekseerModelFace, Effekseer::Model::Face);

// UnityModelParameter1 / 2 live in EffekseerRendererImplemented.cpp (not in a header): their layout is restated here.
static_assert(sizeof(EffekseerModelParameter1) == sizeof(Effekseer::Matrix44) + sizeof(Effekseer::RectF) + 4 * sizeof(float) + sizeof(int32_t),
			  "EffekseerModelParameter1 is not UnityModelParameter1");
static_assert(sizeof(EffekseerModelParameter2) == 5 * sizeof(Effekseer::RectF) + 5 * sizeof(float), "EffekseerModelParameter2 is not UnityModelParameter2");
