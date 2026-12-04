// Effekseer through the C# bindings, as Sokol.NET drives it: CPU renderer, loaders as [UnmanagedCallersOnly] callbacks,
// an effect loaded from memory, played, stepped, rendered (back + front) and its buffers read.
//   dotnet run --project sokol/checks/csprobe -- <effect.efkefc>     (the library next to the executable)
// Prints PASS when the draws and vertex buffers are there; exit code 1 otherwise.
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static Sokol.Effekseer;

static unsafe class Program
{
    static int s_textures;
    static bool s_nan;
    static string s_dir = "";

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    static void* LoadTexture(char* path, int* width, int* height, int* format, int* mips)
    {
        // a texture the probe never draws: any non-null handle, a 1x1 RGBA image
        s_textures++;
        *width = 1; *height = 1; *format = 0; *mips = 1;
        return (void*)(nint)s_textures;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    static void UnloadTexture(int id, void* ptr) { }

    static readonly System.Collections.Generic.Dictionary<string, int> s_ids = new();

    // the plugin caches loaded resources by this id: one id per path
    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    static int IdFromPath(char* path)
    {
        string p = new string(path);
        if (!s_ids.TryGetValue(p, out int id)) s_ids[p] = id = s_ids.Count + 1;
        return id;
    }

    static int Main(string[] args)
    {
        string file = args.Length > 0 ? args[0] : "Dev/Effekseer/Examples/Resources/Laser01.efkefc";
        s_dir = Path.GetDirectoryName(Path.GetFullPath(file)) ?? "";
        byte[] data = File.ReadAllBytes(file);

        EffekseerInit(2000, 8000, 0, 0, 1, 0, (int)EffekseerRendererType.EffekseerRendererType_CPU);
        // the live link (the Effekseer editor's Network panel): effects loaded while it runs are registered by name
        int linkPort = 60000 + Environment.ProcessId % 1000;
        bool link = StartNetwork(linkPort) != 0;
        EffekseerSetTextureLoaderEvent((IntPtr)(delegate* unmanaged[Cdecl]<char*, int*, int*, int*, int*, void*>)&LoadTexture,
                                       (IntPtr)(delegate* unmanaged[Cdecl]<int, void*, void>)&UnloadTexture,
                                       (IntPtr)(delegate* unmanaged[Cdecl]<char*, int>)&IdFromPath);
        void* effect;
        // named as the editor names it: the file name without extension
        string key = Path.GetFileNameWithoutExtension(file);
        fixed (byte* d = data)
        fixed (char* p = key)
            effect = EffekseerLoadEffectOnMemory(d, data.Length, p, 1.0f);
        if (effect == null) { Console.WriteLine("FAIL: the effect did not load"); return 1; }

        var play = new EffekseerPlayEffectParameters();
        play.Rotation[1] = 1; play.Scale[0] = play.Scale[1] = play.Scale[2] = 1; play.Visible = 1; play.Speed = 1;
        int handle = EffekseerPlayEffect(effect, in play);

        float* proj = stackalloc float[16], cam = stackalloc float[16];
        Perspective(proj, 1.0f, 1.0f, 1, 1000);
        LookAt(cam, 0, 10, 30);
        EffekseerSetProjectionMatrix(0, ref proj[0]);
        EffekseerSetCameraMatrix(0, ref cam[0]);

        for (int i = 0; i < 30; i++) { EffekseerUpdate(1); EffekseerUpdateTime(1); }
        int draws = 0, bytes = 0;
        EffekseerRenderBack(0); Read(ref draws, ref bytes);
        EffekseerRenderFront(0); Read(ref draws, ref bytes);
        int instances = EffekseerGetInstanceCount(handle);   // the plugin's commands are applied when it renders
        if (s_nan) { Console.WriteLine("FAIL: a vertex position is NaN"); return 1; }

        Console.WriteLine($"exists {EffekseerExists(handle)}, instances {instances}, textures loaded {s_textures}, draws {draws}, vertex bytes {bytes}");

        // the live link: square_g sent under this effect's name replaces it in place (a new play shows square_g's 2 instances)
        int linked = -1;
        string other = Path.Combine(s_dir, "square_g.efkefc");
        if (link && File.Exists(other))
        {
            byte[] sq = File.ReadAllBytes(other);
            fixed (byte* host = "127.0.0.1\0"u8)
            fixed (char* k = key)
            fixed (byte* sd = sq)
                if (EffekseerSokolLiveLinkSend(host, linkPort, k, sd, sq.Length) == 0) { Console.WriteLine("FAIL: the live link send failed"); return 1; }
            for (int i = 0; i < 100; i++) { UpdateNetwork(); System.Threading.Thread.Sleep(5); }
            EffekseerStopAllEffects();
            int h2 = EffekseerPlayEffect(effect, in play);
            for (int i = 0; i < 30; i++) { EffekseerUpdate(1); EffekseerUpdateTime(1); }
            int d2 = 0, b2 = 0;
            EffekseerRenderBack(0); Read(ref d2, ref b2);
            EffekseerRenderFront(0); Read(ref d2, ref b2);
            linked = EffekseerGetInstanceCount(h2);
            Console.WriteLine($"live link on port {linkPort}: after the edit, instances {linked} (were {instances})");
            StopNetwork();
        }
        else Console.WriteLine(link ? "live link: square_g.efkefc not found, not tested" : "live link: not built in (web) or the port is taken");
        EffekseerStopAllEffects();
        EffekseerReleaseEffect(effect);
        EffekseerTerm();
        if (instances <= 0 || draws <= 0 || bytes <= 0 || s_textures <= 0) { Console.WriteLine("FAIL"); return 1; }
        if (linked >= 0 && (linked == 0 || linked >= instances)) { Console.WriteLine("FAIL: the live link did not replace the effect"); return 1; }
        // EFK_EXPECT_LINK=1: the editor library (the link must work); 0: a game library (it must have none)
        string? expect = Environment.GetEnvironmentVariable("EFK_EXPECT_LINK");
        if (expect == "1" && linked < 0) { Console.WriteLine("FAIL: the editor library has no live link"); return 1; }
        if (expect == "0" && link) { Console.WriteLine("FAIL: a game library has a live link (network code)"); return 1; }
        Console.WriteLine("PASS");
        return 0;
    }

    static void Read(ref int draws, ref int bytes)
    {
        int n = GetUnityRenderParameterCount();
        var rp = new EffekseerRenderParameter();
        for (int i = 0; i < n; i++)
        {
            GetUnityRenderParameter(&rp, i);
            if (rp.ElementCount > 0) draws++;
        }
        for (int i = 0; i < GetUnityStrideBufferCount(); i++)
        {
            var sb = GetUnityStrideBufferParameter(i);
            bytes += sb.Size;
            // every vertex starts with its position: none may be NaN (a bad camera or play rotation gives NaN)
            if (sb.Stride >= 12)
                for (int o = 0; o + 12 <= sb.Size; o += sb.Stride)
                {
                    float* v = (float*)((byte*)sb.Ptr + o);
                    if (float.IsNaN(v[0]) || float.IsNaN(v[1]) || float.IsNaN(v[2])) s_nan = true;
                }
        }
    }

    // column-major (m00 m10 m20 m30 m01 ...), right-handed, depth 0..1
    static void Perspective(float* m, float fovY, float aspect, float zn, float zf)
    {
        for (int i = 0; i < 16; i++) m[i] = 0;
        float f = 1 / MathF.Tan(fovY / 2);
        m[0] = f / aspect; m[5] = f; m[10] = zf / (zn - zf); m[11] = -1; m[14] = zn * zf / (zn - zf);
    }

    static void LookAt(float* m, float x, float y, float z)
    {
        // eye (x, y, z) looking at the origin, up +Y
        float fx = -x, fy = -y, fz = -z, fl = MathF.Sqrt(fx * fx + fy * fy + fz * fz); fx /= fl; fy /= fl; fz /= fl;
        float sx = fy * 0 - fz * 1, sy = fz * 0 - fx * 0, sz = fx * 1 - fy * 0, sl = MathF.Sqrt(sx * sx + sy * sy + sz * sz); sx /= sl; sy /= sl; sz /= sl;
        float ux = sy * fz - sz * fy, uy = sz * fx - sx * fz, uz = sx * fy - sy * fx;
        m[0] = sx; m[4] = sy; m[8] = sz; m[12] = -(sx * x + sy * y + sz * z);
        m[1] = ux; m[5] = uy; m[9] = uz; m[13] = -(ux * x + uy * y + uz * z);
        m[2] = -fx; m[6] = -fy; m[10] = -fz; m[14] = fx * x + fy * y + fz * z;
        m[3] = 0; m[7] = 0; m[11] = 0; m[15] = 1;
    }
}
