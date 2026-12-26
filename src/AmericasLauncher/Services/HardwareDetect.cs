using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace AmericasLauncher.Services;

/// <summary>
/// GPU, CPU and memory detection, ported from Tequila's tools/hw_detect.rs so that the lines and the
/// warning match what GameSetup shows: DXGI (adapter and VRAM budget), D3D12 (UMA, DXR 1.1, Enhanced
/// Barriers), GetLogicalProcessorInformationEx (CPU topology) and cpuid (CPU name).
/// </summary>
public static class HardwareDetect
{
    private static readonly Lazy<HardwareReport> Cached = new(Detect);

    /// <summary>The detected hardware. Detection runs once per launcher start.</summary>
    public static HardwareReport Current => Cached.Value;

    public static HardwareReport Detect()
    {
        long osRam = DetectOsRamMb();
        GpuInfo gpu = DetectGpu(osRam);
        CpuInfo cpu = DetectCpu();
        long totalUma = gpu.IsUma ? gpu.DedicatedMb + osRam : 0;
        MemoryTier tier = ClassifyMemoryTier(gpu.IsUma, gpu.DedicatedMb, osRam);
        CpuTuning tuning = RecommendCpuTuning(cpu);

        string memTag = gpu.IsUma ? "UMA Unified" : "Discrete";
        string dxrTag = gpu.Dxr11 ? "DXR 1.1" : "No DXR 1.1";
        string summary = $"GPU: {gpu.Name} [{gpu.ArchLabel} · {memTag} · {dxrTag}] | L1: {gpu.DedicatedMb} MB | L0: {gpu.SharedMb} MB | RAM: {osRam / 1024.0:0.0} GB";
        string cpuLine = $"CPU: {cpu.Brand} [{cpu.TopologyLabel}]  •  Workers: recording={tuning.RecordingThreads}, cores={tuning.CpuCores}, compile={tuning.CompileThreads}";
        string advice = $"Detected Tier: {TierLabel(tier)}  •  Preset: {TierPresetKey(tier)} (editable in GameSetup or F10)";
        string? warning = !gpu.Dxr11 || !gpu.EnhancedBarriers
            ? $"Warning: GPU reports DXR 1.1={Bool(gpu.Dxr11)} / Enhanced Barriers={Bool(gpu.EnhancedBarriers)}. Update drivers or use a DX12 Ultimate GPU."
            : null;

        return new HardwareReport(gpu, cpu, osRam, totalUma, tier, tuning, summary, cpuLine, advice, warning);
    }

    private static string Bool(bool b) => b ? "true" : "false";

    // ------------------------------------------------------------------ types

    public sealed record GpuInfo(
        string Name,
        uint VendorId,
        uint DeviceId,
        GpuFamily Family,
        string ArchLabel,
        long DedicatedMb,
        long WddmBudgetMb,
        long SharedMb,
        bool IsUma,
        bool CacheCoherentUma,
        bool Dxr11,
        bool EnhancedBarriers)
    {
        public bool IsRdna4 => ArchLabel.StartsWith("AMD RDNA 4", StringComparison.Ordinal);
    }

    public enum GpuFamily { Nvidia, Amd, Intel, Other }

    public sealed record CpuInfo(
        string Vendor,
        string Brand,
        int PhysicalCores,
        int LogicalThreads,
        int PCoreCount,
        bool IsHybridPe,
        int L3GroupCount,
        bool IsAsymmetricX3d)
    {
        public string TopologyLabel
        {
            get
            {
                if (IsHybridPe)
                    return $"{PhysicalCores}C/{LogicalThreads}T Hybrid ({PCoreCount}P+{Math.Max(0, PhysicalCores - PCoreCount)}E)";
                if (IsAsymmetricX3d)
                    return $"{PhysicalCores}C/{LogicalThreads}T Asymmetric X3D ({L3GroupCount} CCDs)";
                if (L3GroupCount > 1)
                    return $"{PhysicalCores}C/{LogicalThreads}T ({L3GroupCount} CCDs)";
                return $"{PhysicalCores}C/{LogicalThreads}T";
            }
        }
    }

    public sealed record CpuTuning(string CpuCores, string RecordingThreads, string CompileThreads);

    public enum MemoryTier
    {
        Entry6Gb,
        Balanced8Gb,
        Quality8Gb,
        Performance12Gb,
        Quality16Gb,
        UmaAuto16Gb,
        UmaAuto24Gb,
        UmaAuto32GbPlus,
    }

    public sealed record HardwareReport(
        GpuInfo Gpu,
        CpuInfo Cpu,
        long OsRamMb,
        long TotalUmaMb,
        MemoryTier Tier,
        CpuTuning CpuTuning,
        string SummaryLine,
        string CpuLine,
        string AdviceLine,
        string? WarningLine);

    public static string TierLabel(MemoryTier tier) => tier switch
    {
        MemoryTier.Entry6Gb => "6 GB Entry Discrete GPU",
        MemoryTier.Balanced8Gb => "8 GB Discrete GPU (Balanced)",
        MemoryTier.Quality8Gb => "8 GB Discrete GPU (Quality)",
        MemoryTier.Performance12Gb => "12 GB Discrete GPU",
        MemoryTier.Quality16Gb => "16 GB+ Discrete GPU (Lossless Series X)",
        MemoryTier.UmaAuto16Gb => "16 GB UMA Unified Memory (Auto)",
        MemoryTier.UmaAuto24Gb => "24 GB UMA Unified Memory (Auto)",
        _ => "32 GB+ UMA Unified Memory (Full Potential)",
    };

    public static string TierPresetKey(MemoryTier tier) => tier switch
    {
        MemoryTier.Entry6Gb => "6gb",
        MemoryTier.Balanced8Gb => "8gb",
        MemoryTier.Quality8Gb => "8gb-quality",
        MemoryTier.Performance12Gb => "12gb",
        MemoryTier.Quality16Gb => "16gb",
        _ => "uma-auto",
    };

    // ------------------------------------------------------------ pure rules

    private static bool InRange(uint value, uint low, uint high) => value >= low && value <= high;

    public static GpuInfo ClassifyGpu(uint vendorId, uint deviceId, string name, long dedicatedMb, long wddmMb,
        long sharedMb, bool isUma, bool coherent, bool dxr11, bool enhancedBarriers)
    {
        string upper = name.ToUpperInvariant();
        GpuFamily family;
        string arch;
        switch (vendorId)
        {
            case 0x10DE:
                family = GpuFamily.Nvidia;
                if ((InRange(deviceId, 0x1E00, 0x1FFF)) || (InRange(deviceId, 0x2180, 0x21FF))
                    || upper.Contains("RTX 20") || upper.Contains("GTX 16"))
                    arch = "NVIDIA Turing (RTX 20)";
                else if ((InRange(deviceId, 0x2200, 0x25FF)) || upper.Contains("RTX 30"))
                    arch = "NVIDIA Ampere (RTX 30)";
                else if ((InRange(deviceId, 0x2680, 0x28FF)) || upper.Contains("RTX 40"))
                    arch = "NVIDIA Ada (RTX 40)";
                else if ((InRange(deviceId, 0x2B00, 0x2FFF)) || upper.Contains("RTX 50"))
                    arch = "NVIDIA Blackwell (RTX 50)";
                else
                    arch = "NVIDIA";
                break;
            case 0x1002:
                family = GpuFamily.Amd;
                if (InRange(deviceId, 0x7310, 0x737F))
                    arch = "AMD RDNA 1";
                else if ((InRange(deviceId, 0x73A0, 0x73FF)) || (InRange(deviceId, 0x7420, 0x743F)) || deviceId == 0x1681)
                    arch = "AMD RDNA 2";
                else if ((InRange(deviceId, 0x7440, 0x749F)) || deviceId == 0x15BF || deviceId == 0x1900)
                    arch = "AMD RDNA 3";
                else if (deviceId is 0x1586 or 0x150E or 0x1114 || upper.Contains("8060S") || upper.Contains("8050S")
                         || upper.Contains("8040S") || upper.Contains("890M") || upper.Contains("880M") || upper.Contains("860M"))
                    arch = "AMD RDNA 3.5";
                else if ((InRange(deviceId, 0x7500, 0x75FF)) || upper.Contains("RX 90"))
                    arch = "AMD RDNA 4 (RX 9000)";
                else
                    arch = "AMD";
                break;
            case 0x8086:
                family = GpuFamily.Intel;
                if (InRange(deviceId, 0x5690, 0x56CF))
                    arch = "Intel Arc Alchemist";
                else if (InRange(deviceId, 0xE200, 0xE2FF))
                    arch = "Intel Arc Battlemage";
                else if (InRange(deviceId, 0x64A0, 0x64BF))
                    arch = "Intel Arc Lunar Lake";
                else if (InRange(deviceId, 0x7D40, 0x7DFF))
                    arch = "Intel Arc Core Ultra";
                else
                    arch = "Intel";
                break;
            default:
                family = GpuFamily.Other;
                arch = "DirectX 12 GPU";
                break;
        }
        return new GpuInfo(name, vendorId, deviceId, family, arch, dedicatedMb, wddmMb, sharedMb,
            isUma, coherent, dxr11, enhancedBarriers);
    }

    /// <summary>Discrete beats UMA first, then DXR 1.1 + Enhanced Barriers, then the larger memory pool.</summary>
    public static bool BetterAdapter(GpuInfo cand, GpuInfo cur, long osRamMb)
    {
        bool candReady = cand.Dxr11 && cand.EnhancedBarriers;
        bool curReady = cur.Dxr11 && cur.EnhancedBarriers;
        if (candReady != curReady)
            return candReady;
        if (cand.IsUma != cur.IsUma)
            return !cand.IsUma;
        if (!cand.IsUma)
            return cand.DedicatedMb > cur.DedicatedMb;
        long ct = cand.DedicatedMb + osRamMb;
        long bt = cur.DedicatedMb + osRamMb;
        return ct != bt ? ct > bt : cand.DedicatedMb > cur.DedicatedMb;
    }

    public static MemoryTier ClassifyMemoryTier(bool isUma, long dedicatedMb, long osRamMb)
    {
        if (!isUma)
        {
            if (dedicatedMb < 7_000) return MemoryTier.Entry6Gb;
            if (dedicatedMb < 10_500) return osRamMb >= 14_000 ? MemoryTier.Quality8Gb : MemoryTier.Balanced8Gb;
            if (dedicatedMb < 14_500) return MemoryTier.Performance12Gb;
            return MemoryTier.Quality16Gb;
        }
        long total = dedicatedMb + osRamMb;
        if (total < 20_000) return MemoryTier.UmaAuto16Gb;
        if (total < 28_000) return MemoryTier.UmaAuto24Gb;
        return MemoryTier.UmaAuto32GbPlus;
    }

    public static CpuTuning RecommendCpuTuning(CpuInfo cpu)
    {
        string recording = cpu.PhysicalCores <= 4
            ? "5"
            : cpu.PhysicalCores <= 6 && (!cpu.IsHybridPe || cpu.PCoreCount <= 4)
                ? "6"
                : "default";
        string compile = cpu.LogicalThreads <= 8 ? "4" : "default";
        return new CpuTuning("fast", recording, compile);
    }

    // ------------------------------------------------------------ Win32 / DXGI / D3D12

    private const int S_OK = 0;
    private const uint D3D_FEATURE_LEVEL_12_0 = 0xc000;
    private const uint D3D_FEATURE_LEVEL_11_0 = 0xb000;
    private const uint D3D12_FEATURE_ARCHITECTURE1 = 16;
    private const uint D3D12_FEATURE_OPTIONS5 = 27;
    private const uint D3D12_FEATURE_OPTIONS12 = 41;
    private const uint DXGI_GPU_PREFERENCE_HIGH_PERFORMANCE = 2;
    private const uint DXGI_ADAPTER_FLAG_SOFTWARE = 2;
    private const int RELATION_PROCESSOR_CORE = 0;
    private const int RELATION_CACHE = 2;

    private static readonly Guid IidFactory1 = new(0x770aae78, 0xf26f, 0x4dba, 0xa8, 0x29, 0x25, 0x3c, 0x83, 0xd1, 0xb3, 0x87);
    private static readonly Guid IidFactory6 = new(0xc1b6694f, 0xff09, 0x44a9, 0xb0, 0x3c, 0x77, 0x90, 0x0a, 0x0a, 0x1d, 0x17);
    private static readonly Guid IidAdapter1 = new(0x29038f61, 0x3839, 0x4626, 0x91, 0xfd, 0x08, 0x68, 0x79, 0x01, 0x1a, 0x05);
    private static readonly Guid IidAdapter3 = new(0x645967a4, 0x1392, 0x4310, 0xa7, 0x98, 0x80, 0x53, 0xce, 0x3e, 0x93, 0xfd);
    private static readonly Guid IidD3D12Device = new(0x189819f1, 0x1db6, 0x4b57, 0xbe, 0x54, 0x18, 0x21, 0x33, 0x9b, 0x85, 0xf7);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct Dxgi1Desc
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string Description;
        public uint VendorId;
        public uint DeviceId;
        public uint SubSysId;
        public uint Revision;
        public nuint DedicatedVideoMemory;
        public nuint DedicatedSystemMemory;
        public nuint SharedSystemMemory;
        public uint LuidLow;
        public int LuidHigh;
        public uint Flags;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct VideoMemoryInfo
    {
        public ulong Budget;
        public ulong CurrentUsage;
        public ulong AvailableForReservation;
        public ulong CurrentReservation;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Architecture1
    {
        public uint NodeIndex;
        public int TileBasedRenderer;
        public int Uma;
        public int CacheCoherentUma;
        public int IsolatedMmu;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Options5
    {
        public int SrvOnlyTiledResourceTier3;
        public uint RenderPassesTier;
        public uint RaytracingTier;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Options12
    {
        public uint MsPrimitivesStatsIncludesCulled;
        public int EnhancedBarriersSupported;
        public int RelaxedFormatCastingSupported;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhys;
        public ulong AvailPhys;
        public ulong TotalPageFile;
        public ulong AvailPageFile;
        public ulong TotalVirtual;
        public ulong AvailVirtual;
        public ulong AvailExtendedVirtual;
    }

#if !AVALONIA
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr LoadLibraryW(string fileName);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool FreeLibrary(IntPtr module);

    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
    private static extern IntPtr GetProcAddress(IntPtr module, string procName);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetLogicalProcessorInformationEx(int relationship, IntPtr buffer, ref uint length);
#endif

    private delegate int CreateFactory1Fn(in Guid riid, out IntPtr factory);
    private delegate int QueryInterfaceFn(IntPtr self, in Guid riid, out IntPtr obj);
    private delegate uint ReleaseFn(IntPtr self);
    private delegate int EnumAdapters1Fn(IntPtr self, uint index, out IntPtr adapter);
    private delegate int EnumByPreferenceFn(IntPtr self, uint index, uint preference, in Guid riid, out IntPtr adapter);
    private delegate int GetDesc1Fn(IntPtr self, out Dxgi1Desc desc);
    private delegate int QueryVideoMemoryFn(IntPtr self, uint nodeIndex, uint segmentGroup, out VideoMemoryInfo info);
    private delegate int CreateDeviceFn(IntPtr adapter, uint featureLevel, in Guid riid, out IntPtr device);
    private delegate int CheckFeatureSupportFn(IntPtr device, uint feature, IntPtr data, uint size);

    private static IntPtr Vtbl(IntPtr obj, int index) =>
        Marshal.ReadIntPtr(Marshal.ReadIntPtr(obj), index * IntPtr.Size);

    private static T Method<T>(IntPtr obj, int index) where T : Delegate =>
        Marshal.GetDelegateForFunctionPointer<T>(Vtbl(obj, index));

    private static void Release(IntPtr obj)
    {
        if (obj != IntPtr.Zero)
            Method<ReleaseFn>(obj, 2)(obj);
    }

#if AVALONIA
    private static long DetectOsRamMb()
    {
        try
        {
            foreach (var line in File.ReadLines("/proc/meminfo"))
            {
                if (!line.StartsWith("MemTotal:", StringComparison.Ordinal)) continue;
                var parts = line["MemTotal:".Length..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0 && long.TryParse(parts[0], out var kb))
                    return kb / 1024;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return 0;
    }

    private static GpuInfo DetectGpu(long osRamMb)
    {
        GpuInfo? best = null;
        try
        {
            const string drmDir = "/sys/class/drm";
            if (Directory.Exists(drmDir))
            {
                foreach (var card in Directory.EnumerateDirectories(drmDir, "card*"))
                {
                    if (Path.GetFileName(card).Contains('-')) continue;
                    var devDir = Path.Combine(card, "device");
                    var vendorHex = ReadSysfs(Path.Combine(devDir, "vendor"));
                    var deviceHex = ReadSysfs(Path.Combine(devDir, "device"));
                    if (!TryParseHex(vendorHex, out var vendorId) || !TryParseHex(deviceHex, out var deviceId))
                        continue;

                    long vramMb = 0;
                    if (long.TryParse(ReadSysfs(Path.Combine(devDir, "mem_info_vram_total")), out var vramBytes) && vramBytes > 0)
                        vramMb = vramBytes / (1024L * 1024L);
                    if (vramMb == 0) vramMb = 8192;

                    string name = vendorId switch
                    {
                        0x10DE => ReadNvidiaModel() ?? $"NVIDIA GPU (0x{deviceId:X4})",
                        0x1002 => $"AMD Radeon GPU (0x{deviceId:X4})",
                        0x8086 => $"Intel GPU (0x{deviceId:X4})",
                        _ => $"GPU (0x{vendorId:X4}:0x{deviceId:X4})"
                    };
                    var cand = ClassifyGpu(vendorId, deviceId, name, vramMb, vramMb, osRamMb / 2, false, false, true, true);
                    if (best is null || BetterAdapter(cand, best, osRamMb))
                        best = cand;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }

        return best ?? new GpuInfo("Unknown Vulkan/DX12 GPU", 0, 0, GpuFamily.Other, "Vulkan GPU",
            8192, 8192, 8192, false, false, true, true);
    }

    private static string? ReadSysfs(string path)
    {
        try { return File.Exists(path) ? File.ReadAllText(path).Trim() : null; }
        catch { return null; }
    }

    private static bool TryParseHex(string? text, out uint value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var span = text.AsSpan().Trim();
        if (span.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) span = span[2..];
        return uint.TryParse(span, System.Globalization.NumberStyles.HexNumber, null, out value);
    }

    private static string? ReadNvidiaModel()
    {
        try
        {
            const string gpus = "/proc/driver/nvidia/gpus";
            if (!Directory.Exists(gpus)) return null;
            foreach (var dir in Directory.EnumerateDirectories(gpus))
            {
                var info = Path.Combine(dir, "information");
                if (!File.Exists(info)) continue;
                foreach (var line in File.ReadLines(info))
                    if (line.StartsWith("Model:", StringComparison.OrdinalIgnoreCase))
                        return line["Model:".Length..].Trim();
            }
        }
        catch { }
        return null;
    }

    private static CpuInfo DetectCpu()
    {
        var (vendor, brand) = ReadCpuId();
        int logical = Math.Max(1, Environment.ProcessorCount);
        int physical = Math.Max(1, logical / 2);
        return new CpuInfo(vendor, brand, physical, logical, physical, false, 1, false);
    }
#else
    private static (bool uma, bool coherent, bool dxr11, bool enhancedBarriers) ProbeAdapterCaps(IntPtr adapter, long dedicatedMb, long sharedMb)
    {
        bool fallbackUma = dedicatedMb <= 2048 && sharedMb >= 3000;
        IntPtr d3d12 = LoadLibraryW("d3d12.dll");
        if (d3d12 == IntPtr.Zero)
            return (fallbackUma, false, false, false);

        bool uma = fallbackUma, coherent = false, dxr11 = false, barriers = false;
        try
        {
            IntPtr sym = GetProcAddress(d3d12, "D3D12CreateDevice");
            if (sym == IntPtr.Zero)
                return (uma, coherent, dxr11, barriers);

            var createDevice = Marshal.GetDelegateForFunctionPointer<CreateDeviceFn>(sym);
            IntPtr dev;
            int hr = createDevice(adapter, D3D_FEATURE_LEVEL_12_0, IidD3D12Device, out dev);
            bool ok = (hr == S_OK && dev != IntPtr.Zero)
                || (createDevice(adapter, D3D_FEATURE_LEVEL_11_0, IidD3D12Device, out dev) == S_OK && dev != IntPtr.Zero);
            if (!ok)
                return (uma, coherent, dxr11, barriers);

            var check = Method<CheckFeatureSupportFn>(dev, 13);
            var arch = new Architecture1();
            var h = GCHandle.Alloc(arch, GCHandleType.Pinned);
            try
            {
                if (check(dev, D3D12_FEATURE_ARCHITECTURE1, h.AddrOfPinnedObject(), (uint)Marshal.SizeOf<Architecture1>()) == S_OK)
                {
                    arch = (Architecture1)Marshal.PtrToStructure(h.AddrOfPinnedObject(), typeof(Architecture1))!;
                    uma = arch.Uma != 0;
                    coherent = arch.CacheCoherentUma != 0;
                }
            }
            finally { h.Free(); }

            var opts5 = new Options5();
            h = GCHandle.Alloc(opts5, GCHandleType.Pinned);
            try
            {
                if (check(dev, D3D12_FEATURE_OPTIONS5, h.AddrOfPinnedObject(), (uint)Marshal.SizeOf<Options5>()) == S_OK)
                {
                    opts5 = (Options5)Marshal.PtrToStructure(h.AddrOfPinnedObject(), typeof(Options5))!;
                    dxr11 = opts5.RaytracingTier >= 11;
                }
            }
            finally { h.Free(); }

            var opts12 = new Options12();
            h = GCHandle.Alloc(opts12, GCHandleType.Pinned);
            try
            {
                if (check(dev, D3D12_FEATURE_OPTIONS12, h.AddrOfPinnedObject(), (uint)Marshal.SizeOf<Options12>()) == S_OK)
                {
                    opts12 = (Options12)Marshal.PtrToStructure(h.AddrOfPinnedObject(), typeof(Options12))!;
                    barriers = opts12.EnhancedBarriersSupported != 0;
                }
            }
            finally { h.Free(); }

            Release(dev);
        }
        finally
        {
            FreeLibrary(d3d12);
        }
        return (uma, coherent, dxr11, barriers);
    }

    private static long DetectOsRamMb()
    {
        var mem = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
        return GlobalMemoryStatusEx(ref mem) ? (long)(mem.TotalPhys / (1024UL * 1024UL)) : 0;
    }

    private static GpuInfo DetectGpu(long osRamMb)
    {
        GpuInfo? best = null;
        IntPtr dxgi = LoadLibraryW("dxgi.dll");
        if (dxgi != IntPtr.Zero)
        {
            try
            {
                IntPtr sym = GetProcAddress(dxgi, "CreateDXGIFactory1");
                if (sym != IntPtr.Zero)
                {
                    var createFactory = Marshal.GetDelegateForFunctionPointer<CreateFactory1Fn>(sym);
                    if (createFactory(IidFactory1, out IntPtr factory) == S_OK && factory != IntPtr.Zero)
                    {
                        IntPtr f6 = IntPtr.Zero;
                        bool hasF6 = Method<QueryInterfaceFn>(factory, 0)(factory, IidFactory6, out f6) == S_OK && f6 != IntPtr.Zero;
                        try
                        {
                            for (uint idx = 0; ; idx++)
                            {
                                IntPtr adapter;
                                int hr = hasF6
                                    ? Method<EnumByPreferenceFn>(f6, 29)(f6, idx, DXGI_GPU_PREFERENCE_HIGH_PERFORMANCE, IidAdapter1, out adapter)
                                    : Method<EnumAdapters1Fn>(factory, 12)(factory, idx, out adapter);
                                if (hr != S_OK || adapter == IntPtr.Zero)
                                    break;

                                try
                                {
                                    var desc = new Dxgi1Desc();
                                    var getDesc = Method<GetDesc1Fn>(adapter, 10);
                                    if (getDesc(adapter, out desc) == S_OK && (desc.Flags & DXGI_ADAPTER_FLAG_SOFTWARE) == 0)
                                    {
                                        string name = desc.Description.TrimEnd('\0');
                                        long l1 = (long)((ulong)desc.DedicatedVideoMemory / (1024UL * 1024UL));
                                        long l0 = (long)((ulong)desc.SharedSystemMemory / (1024UL * 1024UL));

                                        long wddm = l1;
                                        if (Method<QueryInterfaceFn>(adapter, 0)(adapter, IidAdapter3, out IntPtr a3) == S_OK && a3 != IntPtr.Zero)
                                        {
                                            try
                                            {
                                                if (Method<QueryVideoMemoryFn>(a3, 14)(a3, 0, 0, out VideoMemoryInfo info) == S_OK && info.Budget > 0)
                                                    wddm = (long)(info.Budget / (1024UL * 1024UL));
                                            }
                                            finally { Release(a3); }
                                        }

                                        var (uma, coherent, dxr11, barriers) = ProbeAdapterCaps(adapter, l1, l0);
                                        var cand = ClassifyGpu(desc.VendorId, desc.DeviceId, name, l1, wddm, l0, uma, coherent, dxr11, barriers);
                                        if (best is null || BetterAdapter(cand, best, osRamMb))
                                            best = cand;
                                    }
                                }
                                finally { Release(adapter); }
                            }
                        }
                        finally
                        {
                            if (hasF6) Release(f6);
                            Release(factory);
                        }
                    }
                }
            }
            finally { FreeLibrary(dxgi); }
        }

        return best ?? new GpuInfo("Unknown DirectX 12 GPU", 0, 0, GpuFamily.Other, "DirectX 12 GPU",
            8192, 8192, 8192, false, false, true, true);
    }
#endif

    private static (string vendor, string brand) ReadCpuId()
    {
        if (!X86Base.IsSupported)
            return (string.Empty, "Unknown CPU");

        var leaf0 = X86Base.CpuId(0, 0);
        var vb = new byte[12];
        BitConverter.GetBytes(leaf0.Ebx).CopyTo(vb, 0);
        BitConverter.GetBytes(leaf0.Edx).CopyTo(vb, 4);
        BitConverter.GetBytes(leaf0.Ecx).CopyTo(vb, 8);
        string vendor = Encoding.ASCII.GetString(vb).Trim();

        uint ext = unchecked((uint)X86Base.CpuId(unchecked((int)0x80000000), 0).Eax);
        if (ext < 0x80000004u)
            return (vendor, "x86-64 CPU");

        var bb = new byte[48];
        for (int i = 0; i < 3; i++)
        {
            var r = X86Base.CpuId(unchecked((int)(0x80000002 + i)), 0);
            int off = i * 16;
            BitConverter.GetBytes(r.Eax).CopyTo(bb, off);
            BitConverter.GetBytes(r.Ebx).CopyTo(bb, off + 4);
            BitConverter.GetBytes(r.Ecx).CopyTo(bb, off + 8);
            BitConverter.GetBytes(r.Edx).CopyTo(bb, off + 12);
        }
        int end = Array.IndexOf(bb, (byte)0);
        if (end < 0) end = bb.Length;
        string raw = Encoding.ASCII.GetString(bb, 0, end);
        return (vendor, string.Join(" ", raw.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)));
    }

#if !AVALONIA
    private static byte[] QueryProcInfo(int relation)
    {
        uint len = 0;
        GetLogicalProcessorInformationEx(relation, IntPtr.Zero, ref len);
        if (len == 0)
            return Array.Empty<byte>();
        IntPtr buf = Marshal.AllocHGlobal((int)len);
        try
        {
            if (!GetLogicalProcessorInformationEx(relation, buf, ref len))
                return Array.Empty<byte>();
            var data = new byte[len];
            Marshal.Copy(buf, data, 0, (int)len);
            return data;
        }
        finally { Marshal.FreeHGlobal(buf); }
    }

    private static CpuInfo DetectCpu()
    {
        var (vendor, brand) = ReadCpuId();
        int logicalFallback = Math.Max(1, Environment.ProcessorCount);

        var core = QueryProcInfo(RELATION_PROCESSOR_CORE);
        var classes = new List<byte>();
        int logicalCount = 0;
        int pos = 0;
        while (pos + 8 <= core.Length)
        {
            int rel = BitConverter.ToInt32(core, pos);
            int size = BitConverter.ToInt32(core, pos + 4);
            if (size < 8 || pos + size > core.Length)
                break;
            if (rel == RELATION_PROCESSOR_CORE && size >= 48)
            {
                byte eff = core[pos + 9];
                int groupCount = BitConverter.ToUInt16(core, pos + 30);
                classes.Add(eff);
                for (int g = 0; g < groupCount; g++)
                {
                    int gOff = pos + 32 + g * 16;
                    if (gOff + 8 <= pos + size)
                        logicalCount += System.Numerics.BitOperations.PopCount(BitConverter.ToUInt64(core, gOff));
                }
            }
            pos += size;
        }

        int physical = classes.Count == 0 ? Math.Max(1, logicalFallback / 2) : classes.Count;
        int logical = logicalCount == 0 ? logicalFallback : logicalCount;
        byte maxEff = classes.Count == 0 ? (byte)0 : classes.Max();
        byte minEff = classes.Count == 0 ? (byte)0 : classes.Min();
        bool hybrid = maxEff > minEff;
        int pCores = hybrid ? classes.Count(c => c == maxEff) : physical;

        var cache = QueryProcInfo(RELATION_CACHE);
        var l3 = new List<uint>();
        pos = 0;
        while (pos + 8 <= cache.Length)
        {
            int rel = BitConverter.ToInt32(cache, pos);
            int size = BitConverter.ToInt32(cache, pos + 4);
            if (size < 8 || pos + size > cache.Length)
                break;
            if (rel == RELATION_CACHE && size >= 40)
            {
                byte level = cache[pos + 8];
                uint bytes = BitConverter.ToUInt32(cache, pos + 12);
                if (level == 3 && bytes > 0)
                    l3.Add(bytes);
            }
            pos += size;
        }
        int l3Groups = Math.Max(1, l3.Count);
        bool asymX3d = l3.Count > 1 && l3.Min() != l3.Max();

        return new CpuInfo(vendor, brand, physical, logical, pCores, hybrid, l3Groups, asymX3d);
    }
#endif
}
