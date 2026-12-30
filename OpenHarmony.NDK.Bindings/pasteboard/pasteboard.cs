using System.Runtime.InteropServices;

namespace OpenHarmony.NDK.Bindings.Native;

/// <summary>系统剪贴板（database/pasteboard/oh_pasteboard.h，libpasteboard.so）。</summary>
public struct OH_Pasteboard
{
}

/// <summary>UDMF 数据记录。</summary>
public struct OH_UdmfRecord
{
}

/// <summary>纯文本 UDS 结构（database/udmf/uds.h）。</summary>
public struct OH_UdsPlainText
{
}

/// <summary>
/// 系统剪贴板 NDK 绑定（libpasteboard.so）。
/// 读写纯文本时需配合 <see cref="Udmf"/> 的 UDMF 数据结构：SetData / GetData 传递 <see cref="OH_UdmfData"/>。
/// </summary>
public static unsafe partial class Pasteboard
{
    public const int ERR_OK = 0;

    [LibraryImport("libpasteboard.so")]
    public static partial OH_Pasteboard* OH_Pasteboard_Create();

    [LibraryImport("libpasteboard.so")]
    public static partial void OH_Pasteboard_Destroy(OH_Pasteboard* pasteboard);

    [LibraryImport("libpasteboard.so")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool OH_Pasteboard_HasData(OH_Pasteboard* pasteboard);

    [LibraryImport("libpasteboard.so")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool OH_Pasteboard_HasType(OH_Pasteboard* pasteboard, sbyte* type);

    [LibraryImport("libpasteboard.so")]
    public static partial OH_UdmfData* OH_Pasteboard_GetData(OH_Pasteboard* pasteboard, int* status);

    [LibraryImport("libpasteboard.so")]
    public static partial int OH_Pasteboard_SetData(OH_Pasteboard* pasteboard, OH_UdmfData* data);

    [LibraryImport("libpasteboard.so")]
    public static partial int OH_Pasteboard_ClearData(OH_Pasteboard* pasteboard);
}

/// <summary>统一数据管理框架（UDMF）NDK 绑定（libudmf.so）。</summary>
public static unsafe partial class Udmf
{
    public const int UDMF_E_OK = 0;

    [LibraryImport("libudmf.so")]
    public static partial OH_UdmfData* OH_UdmfData_Create();

    [LibraryImport("libudmf.so")]
    public static partial void OH_UdmfData_Destroy(OH_UdmfData* pThis);

    [LibraryImport("libudmf.so")]
    public static partial int OH_UdmfData_AddRecord(OH_UdmfData* pThis, OH_UdmfRecord* record);

    [LibraryImport("libudmf.so")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool OH_UdmfData_HasType(OH_UdmfData* pThis, sbyte* type);

    [LibraryImport("libudmf.so")]
    public static partial int OH_UdmfData_GetPrimaryPlainText(OH_UdmfData* data, OH_UdsPlainText* plainText);

    [LibraryImport("libudmf.so")]
    public static partial OH_UdmfRecord* OH_UdmfRecord_Create();

    [LibraryImport("libudmf.so")]
    public static partial void OH_UdmfRecord_Destroy(OH_UdmfRecord* pThis);

    [LibraryImport("libudmf.so")]
    public static partial int OH_UdmfRecord_AddPlainText(OH_UdmfRecord* pThis, OH_UdsPlainText* plainText);

    [LibraryImport("libudmf.so")]
    public static partial int OH_UdmfRecord_GetPlainText(OH_UdmfRecord* pThis, OH_UdsPlainText* plainText);

    [LibraryImport("libudmf.so")]
    public static partial OH_UdsPlainText* OH_UdsPlainText_Create();

    [LibraryImport("libudmf.so")]
    public static partial void OH_UdsPlainText_Destroy(OH_UdsPlainText* pThis);

    [LibraryImport("libudmf.so")]
    public static partial int OH_UdsPlainText_SetContent(OH_UdsPlainText* pThis, sbyte* content);

    [LibraryImport("libudmf.so")]
    public static partial sbyte* OH_UdsPlainText_GetContent(OH_UdsPlainText* pThis);
}

/// <summary>UDMF 元数据类型标识（database/udmf/udmf_meta.h）。</summary>
public static class UdmfMeta
{
    public const string PlainText = "general.plain-text";
}