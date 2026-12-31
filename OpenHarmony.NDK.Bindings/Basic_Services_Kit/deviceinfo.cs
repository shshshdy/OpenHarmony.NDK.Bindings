using System.Runtime.InteropServices;

namespace OpenHarmony.NDK.Bindings.Native;

/// <summary>
/// 设备信息 NDK 绑定（deviceinfo.h，libdeviceinfo_ndk.z.so）。
/// 返回的 const char* 指向系统内部常量字符串，调用者无需释放。
/// </summary>
public static unsafe partial class DeviceInfo
{
    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetDeviceType();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetManufacture();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetBrand();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetMarketName();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetProductSeries();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetProductModel();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetSoftwareModel();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetHardwareModel();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetBootloaderVersion();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetAbiList();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetSecurityPatchTag();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetDisplayVersion();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetIncrementalVersion();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetOsReleaseType();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetOSFullName();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial int OH_GetSdkApiVersion();

    /// <summary>系统次版本号（API 26.0.1+）。</summary>
    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial int OH_GetSdkMinorApiVersion();

    /// <summary>系统修订版本号（API 26.0.1+）。</summary>
    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial int OH_GetSdkPatchApiVersion();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial int OH_GetFirstApiVersion();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetVersionId();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetBuildType();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetBuildUser();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetBuildHost();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetBuildTime();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetBuildRootHash();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetDistributionOSName();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetDistributionOSVersion();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial int OH_GetDistributionOSApiVersion();

    [LibraryImport("libdeviceinfo_ndk.z.so")]
    public static partial sbyte* OH_GetDistributionOSReleaseType();
}
