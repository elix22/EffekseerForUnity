// machine generated, do not edit
using System;
using System.Runtime.InteropServices;
using M = System.Runtime.InteropServices.MarshalAsAttribute;
using U = System.Runtime.InteropServices.UnmanagedType;

namespace Sokol
{
public static unsafe partial class Effekseer
{
public enum EffekseerMaterialType
{
    EffekseerMaterialType_Unlit = 0,
    EffekseerMaterialType_Lit = 1,
    EffekseerMaterialType_BackDistortion = 2,
    EffekseerMaterialType_AdvancedUnlit = 3,
    EffekseerMaterialType_AdvancedLit = 4,
    EffekseerMaterialType_AdvancedBackDistortion = 5,
    EffekseerMaterialType_Material = 6,
}
public enum EffekseerExternalTextureType
{
    EffekseerExternalTextureType_Background = 0,
    EffekseerExternalTextureType_Depth = 1,
}
public enum EffekseerRendererType
{
    EffekseerRendererType_Native = 0,
    EffekseerRendererType_CPU = 1,
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerPlayEffectParameters
{
    #pragma warning disable 169
    public struct PositionCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private float _item0;
        private float _item1;
        private float _item2;
    }
    #pragma warning restore 169
    public PositionCollection Position;
    #pragma warning disable 169
    public struct RotationCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public RotationCollection Rotation;
    #pragma warning disable 169
    public struct ScaleCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private float _item0;
        private float _item1;
        private float _item2;
    }
    #pragma warning restore 169
    public ScaleCollection Scale;
    public int Visible;
    public float Speed;
    #pragma warning disable 169
    public struct DynamicInputsCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public DynamicInputsCollection DynamicInputs;
    public int DynamicInputFlags;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerStrideBufferParameter
{
    public int Stride;
    public int Size;
    public void* Ptr;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerFlipbookParameters
{
    public int Enable;
    public int LoopType;
    public int DivideX;
    public int DivideY;
    public float OneSizeX;
    public float OneSizeY;
    public float OffsetX;
    public float OffsetY;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerEdgeParameters
{
    #pragma warning disable 169
    public struct ColorCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public ColorCollection Color;
    public float Threshold;
    public float ColorScaling;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerFalloffParameter
{
    public int ColorBlendType;
    #pragma warning disable 169
    public struct BeginColorCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public BeginColorCollection BeginColor;
    #pragma warning disable 169
    public struct EndColorCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public EndColorCollection EndColor;
    public float Pow;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerRenderParameter
{
    public int RenderMode;
    public int MaterialType;
    public int VertexBufferOffset;
    public int AdvancedBufferOffset;
    public int VertexBufferStride;
    public int CustomData1BufferOffset;
    public int CustomData2BufferOffset;
    public int UniformBufferOffset;
    public int ElementCount;
    public EffekseerFlipbookParameters FlipbookParams;
    public float UVDistortionIntensity;
    public int TextureBlendType;
    public float BlendUVDistortionIntensity;
    public int EnableFalloff;
    public EffekseerFalloffParameter FalloffParam;
    public float EmissiveScaling;
    public EffekseerEdgeParameters EdgeParams;
    #pragma warning disable 169
    public struct SoftParticleParamCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public SoftParticleParamCollection SoftParticleParam;
    #pragma warning disable 169
    public struct ReconstructionParam1Collection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public ReconstructionParam1Collection ReconstructionParam1;
    #pragma warning disable 169
    public struct ReconstructionParam2Collection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public ReconstructionParam2Collection ReconstructionParam2;
    #pragma warning disable 169
    public struct PredefinedUniformCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public PredefinedUniformCollection PredefinedUniform;
    public int ZTest;
    public int ZWrite;
    public int Blend;
    public int Culling;
    public float DistortionIntensity;
    public int IsRefraction;
    public IntPtr TexturePtr0;
    public IntPtr TexturePtr1;
    public IntPtr TexturePtr2;
    public IntPtr TexturePtr3;
    public IntPtr TexturePtr4;
    public IntPtr TexturePtr5;
    public IntPtr TexturePtr6;
    public IntPtr TexturePtr7;
    public IntPtr GetTexturePtr(int i) { fixed (IntPtr* p = &TexturePtr0) return (uint)i < 8 ? p[i] : IntPtr.Zero; }
    #pragma warning disable 169
    public struct TextureFilterTypesCollection
    {
        public ref int this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private int _item0;
        private int _item1;
        private int _item2;
        private int _item3;
        private int _item4;
        private int _item5;
        private int _item6;
        private int _item7;
    }
    #pragma warning restore 169
    public TextureFilterTypesCollection TextureFilterTypes;
    #pragma warning disable 169
    public struct TextureWrapTypesCollection
    {
        public ref int this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 8)[index];
        private int _item0;
        private int _item1;
        private int _item2;
        private int _item3;
        private int _item4;
        private int _item5;
        private int _item6;
        private int _item7;
    }
    #pragma warning restore 169
    public TextureWrapTypesCollection TextureWrapTypes;
    public int TextureCount;
    public void* MaterialPtr;
    public void* ModelPtr;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerVertex
{
    #pragma warning disable 169
    public struct PosCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private float _item0;
        private float _item1;
        private float _item2;
    }
    #pragma warning restore 169
    public PosCollection Pos;
    #pragma warning disable 169
    public struct UVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public UVCollection UV;
    #pragma warning disable 169
    public struct ColCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public ColCollection Col;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerDynamicVertex
{
    #pragma warning disable 169
    public struct PosCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private float _item0;
        private float _item1;
        private float _item2;
    }
    #pragma warning restore 169
    public PosCollection Pos;
    #pragma warning disable 169
    public struct ColCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public ColCollection Col;
    #pragma warning disable 169
    public struct NormalCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private float _item0;
        private float _item1;
        private float _item2;
    }
    #pragma warning restore 169
    public NormalCollection Normal;
    #pragma warning disable 169
    public struct TangentCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private float _item0;
        private float _item1;
        private float _item2;
    }
    #pragma warning restore 169
    public TangentCollection Tangent;
    #pragma warning disable 169
    public struct UV1Collection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public UV1Collection UV1;
    #pragma warning disable 169
    public struct UV2Collection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public UV2Collection UV2;
    #pragma warning disable 169
    public struct ParticleTimeCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public ParticleTimeCollection ParticleTime;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerAdvancedVertexParameter
{
    #pragma warning disable 169
    public struct AlphaUVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public AlphaUVCollection AlphaUV;
    #pragma warning disable 169
    public struct UVDistortionUVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public UVDistortionUVCollection UVDistortionUV;
    #pragma warning disable 169
    public struct BlendUVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public BlendUVCollection BlendUV;
    #pragma warning disable 169
    public struct BlendAlphaUVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public BlendAlphaUVCollection BlendAlphaUV;
    #pragma warning disable 169
    public struct BlendUVDistortionUVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public BlendUVDistortionUVCollection BlendUVDistortionUV;
    public float FlipbookIndexAndNextRate;
    public float AlphaThreshold;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerModelParameter1
{
    #pragma warning disable 169
    public struct MatrixCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 16)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
        private float _item4;
        private float _item5;
        private float _item6;
        private float _item7;
        private float _item8;
        private float _item9;
        private float _item10;
        private float _item11;
        private float _item12;
        private float _item13;
        private float _item14;
        private float _item15;
    }
    #pragma warning restore 169
    public MatrixCollection Matrix;
    #pragma warning disable 169
    public struct UVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public UVCollection UV;
    #pragma warning disable 169
    public struct VColorCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public VColorCollection VColor;
    public int Time;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerModelParameter2
{
    #pragma warning disable 169
    public struct AlphaUVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public AlphaUVCollection AlphaUV;
    #pragma warning disable 169
    public struct DistortionUVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public DistortionUVCollection DistortionUV;
    #pragma warning disable 169
    public struct BlendUVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public BlendUVCollection BlendUV;
    #pragma warning disable 169
    public struct BlendAlphaUVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public BlendAlphaUVCollection BlendAlphaUV;
    #pragma warning disable 169
    public struct BlendDistortionUVCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private float _item0;
        private float _item1;
        private float _item2;
        private float _item3;
    }
    #pragma warning restore 169
    public BlendDistortionUVCollection BlendDistortionUV;
    public float FlipbookIndexAndNextRate;
    public float AlphaThreshold;
    public float ViewOffsetDistance;
    #pragma warning disable 169
    public struct ParticleTimeCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public ParticleTimeCollection ParticleTime;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerModelVertex
{
    #pragma warning disable 169
    public struct PositionCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private float _item0;
        private float _item1;
        private float _item2;
    }
    #pragma warning restore 169
    public PositionCollection Position;
    #pragma warning disable 169
    public struct NormalCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private float _item0;
        private float _item1;
        private float _item2;
    }
    #pragma warning restore 169
    public NormalCollection Normal;
    #pragma warning disable 169
    public struct BinormalCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private float _item0;
        private float _item1;
        private float _item2;
    }
    #pragma warning restore 169
    public BinormalCollection Binormal;
    #pragma warning disable 169
    public struct TangentCollection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private float _item0;
        private float _item1;
        private float _item2;
    }
    #pragma warning restore 169
    public TangentCollection Tangent;
    #pragma warning disable 169
    public struct UV1Collection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public UV1Collection UV1;
    #pragma warning disable 169
    public struct UV2Collection
    {
        public ref float this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 2)[index];
        private float _item0;
        private float _item1;
    }
    #pragma warning restore 169
    public UV2Collection UV2;
    #pragma warning disable 169
    public struct VColorCollection
    {
        public ref byte this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 4)[index];
        private byte _item0;
        private byte _item1;
        private byte _item2;
        private byte _item3;
    }
    #pragma warning restore 169
    public VColorCollection VColor;
}
[StructLayout(LayoutKind.Sequential)]
public struct EffekseerModelFace
{
    #pragma warning disable 169
    public struct IndexesCollection
    {
        public ref int this[int index] => ref MemoryMarshal.CreateSpan(ref _item0, 3)[index];
        private int _item0;
        private int _item1;
        private int _item2;
    }
    #pragma warning restore 169
    public IndexesCollection Indexes;
}
#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerInit", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerInit", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerInit(int maxInstances, int maxSquares, int reversedDepth, int maintainGammaColor, int isRightHandedCoordinate, int threadCount, int rendererType);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerTerm", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerTerm", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerTerm();

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerUpdateTime", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerUpdateTime", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerUpdateTime(float deltaFrame);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerResetTime", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerResetTime", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerResetTime();

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerUpdate", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerUpdate", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerUpdate(float deltaFrame);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerUpdateHandle", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerUpdateHandle", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerUpdateHandle(int handle, float deltaFrame);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerUpdateHandleToMoveToFrame", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerUpdateHandleToMoveToFrame", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerUpdateHandleToMoveToFrame(int handle, float frame);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetTimeScaleByGroup", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetTimeScaleByGroup", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetTimeScaleByGroup(long groupMask, float timeScale);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerLoadEffect", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerLoadEffect", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void* EffekseerLoadEffect(char* path, float magnification);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerLoadEffectOnMemory", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerLoadEffectOnMemory", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void* EffekseerLoadEffectOnMemory(void* data, int size, char* path, float magnification);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerReleaseEffect", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerReleaseEffect", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerReleaseEffect(void* effect);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerReloadResources", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerReloadResources", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerReloadResources(void* effect);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerUnloadResources", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerUnloadResources", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerUnloadResources(void* effect);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerGetEffectMagnification", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerGetEffectMagnification", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float EffekseerGetEffectMagnification(void* effect);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerPlayEffect", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerPlayEffect", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int EffekseerPlayEffect(void* effect, in EffekseerPlayEffectParameters param);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerStopEffect", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerStopEffect", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerStopEffect(int handle);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerStopRoot", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerStopRoot", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerStopRoot(int handle);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerStopAllEffects", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerStopAllEffects", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerStopAllEffects();

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetPausedToAllEffects", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetPausedToAllEffects", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetPausedToAllEffects(int paused);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerExists", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerExists", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int EffekseerExists(int handle);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerGetShown", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerGetShown", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int EffekseerGetShown(int handle);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetShown", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetShown", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetShown(int handle, int shown);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerGetPaused", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerGetPaused", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int EffekseerGetPaused(int handle);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetPaused", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetPaused", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetPaused(int handle, int paused);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerGetSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerGetSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float EffekseerGetSpeed(int handle);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetSpeed", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetSpeed", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetSpeed(int handle, float speed);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetLocation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetLocation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetLocation(int handle, float x, float y, float z);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetRotation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetRotation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetRotation(int handle, float x, float y, float z, float angle);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetScale", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetScale", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetScale(int handle, float x, float y, float z);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetAllColor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetAllColor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetAllColor(int handle, int r, int g, int b, int a);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetTargetLocation", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetTargetLocation", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetTargetLocation(int handle, float x, float y, float z);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerGetDynamicInput", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerGetDynamicInput", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern float EffekseerGetDynamicInput(int handle, int index);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetDynamicInput", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetDynamicInput", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetDynamicInput(int handle, int index, float value);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSendTrigger", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSendTrigger", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSendTrigger(int handle, int index);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetLayer", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetLayer", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetLayer(int handle, int layer);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetGroupMask", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetGroupMask", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetGroupMask(int handle, long groupMask);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerGetInstanceCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerGetInstanceCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int EffekseerGetInstanceCount(int handle);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerGetRestInstancesCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerGetRestInstancesCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int EffekseerGetRestInstancesCount();

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerGetCameraCullingMaskToShowAllEffects", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerGetCameraCullingMaskToShowAllEffects", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int EffekseerGetCameraCullingMaskToShowAllEffects();

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "Effekseer_Manager_GetName", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "Effekseer_Manager_GetName", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern char* Effekseer_Manager_GetName(int handle);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "Effekseer_Manager_GetEffectHandles", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "Effekseer_Manager_GetEffectHandles", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int Effekseer_Manager_GetEffectHandles(ref int dst, int count);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetLightDirection", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetLightDirection", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetLightDirection(float x, float y, float z);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetLightColor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetLightColor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetLightColor(int r, int g, int b);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetLightAmbientColor", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetLightAmbientColor", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetLightAmbientColor(int r, int g, int b);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetProjectionMatrix", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetProjectionMatrix", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetProjectionMatrix(int renderId, ref float matrixArray);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetCameraMatrix", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetCameraMatrix", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetCameraMatrix(int renderId, ref float matrixArray);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetRenderSettings", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetRenderSettings", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetRenderSettings(int renderId, byte renderIntoTexture);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetRenderingCameraCullingMask", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetRenderingCameraCullingMask", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetRenderingCameraCullingMask(int renderId, int cameraCullingMask);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetExternalTexture", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetExternalTexture", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetExternalTexture(int renderId, int type, void* texture);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetIsTextureFlipped", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetIsTextureFlipped", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetIsTextureFlipped(int isFlipped);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetIsBackgroundTextureFlipped", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetIsBackgroundTextureFlipped", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetIsBackgroundTextureFlipped(int isFlipped);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerAddRemovingRenderPath", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerAddRemovingRenderPath", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerAddRemovingRenderPath(int renderId);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerRenderBack", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerRenderBack", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerRenderBack(int renderId);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerRenderFront", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerRenderFront", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerRenderFront(int renderId);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerRender", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerRender", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerRender(int renderId);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "GetUnityRenderParameterCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "GetUnityRenderParameterCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int GetUnityRenderParameterCount();

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "GetUnityRenderParameter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "GetUnityRenderParameter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void GetUnityRenderParameter(EffekseerRenderParameter* dst, int index);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "GetUnityRenderInfoBuffer", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "GetUnityRenderInfoBuffer", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void* GetUnityRenderInfoBuffer();

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "GetUnityStrideBufferCount", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "GetUnityStrideBufferCount", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int GetUnityStrideBufferCount();

#if WEB
public static EffekseerStrideBufferParameter GetUnityStrideBufferParameter(int index)
{
    EffekseerStrideBufferParameter result = default;
    GetUnityStrideBufferParameter_internal(ref result, index);
    return result;
}
#else
#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "GetUnityStrideBufferParameter", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "GetUnityStrideBufferParameter", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern EffekseerStrideBufferParameter GetUnityStrideBufferParameter(int index);
#endif

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetTextureLoaderEvent", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetTextureLoaderEvent", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetTextureLoaderEvent(IntPtr load, IntPtr unload, IntPtr getId);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetModelLoaderEvent", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetModelLoaderEvent", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetModelLoaderEvent(IntPtr load, IntPtr unload, IntPtr getId);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetMaterialLoaderEvent", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetMaterialLoaderEvent", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetMaterialLoaderEvent(IntPtr load, IntPtr unload, IntPtr getId);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetCurveLoaderEvent", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetCurveLoaderEvent", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetCurveLoaderEvent(IntPtr load, IntPtr unload, IntPtr getId);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetProceduralModelGeneratorEvent", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetProceduralModelGeneratorEvent", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetProceduralModelGeneratorEvent(IntPtr generate, IntPtr ungenerate);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetSoundLoaderEvent", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetSoundLoaderEvent", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetSoundLoaderEvent(IntPtr load, IntPtr unload, IntPtr getId);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSetSoundPlayerEvent", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSetSoundPlayerEvent", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void EffekseerSetSoundPlayerEvent(IntPtr play, IntPtr stopTag, IntPtr pauseTag, IntPtr checkPlayingTag, IntPtr stopAll);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "StartNetwork", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "StartNetwork", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int StartNetwork(int port);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "StopNetwork", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "StopNetwork", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void StopNetwork();

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "UpdateNetwork", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "UpdateNetwork", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void UpdateNetwork();

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "EffekseerSokolLiveLinkSend", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "EffekseerSokolLiveLinkSend", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern int EffekseerSokolLiveLinkSend(byte* host, int port, char* key, void* data, int size);

#if __IOS__
[DllImport("@rpath/effekseer.framework/effekseer", EntryPoint = "GetUnityStrideBufferParameter_internal", CallingConvention = CallingConvention.Cdecl)]
#else
[DllImport("effekseer", EntryPoint = "GetUnityStrideBufferParameter_internal", CallingConvention = CallingConvention.Cdecl)]
#endif
public static extern void GetUnityStrideBufferParameter_internal(ref EffekseerStrideBufferParameter result, int index);

}
}
