using System.Runtime.InteropServices;

namespace OpenHarmony.NDK.Bindings.Native;

/// <summary>OHNativeWindow 缓冲区描述（对应 native_window/buffer_handle.h 的 BufferHandle）。</summary>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct BufferHandle
{
    public int fd;
    public int width;
    public int stride;
    public int height;
    public int size;
    public int format;
    public ulong usage;
    public void* virAddr;
    public int key;
    public ulong phyAddr;
    public uint reserveFds;
    public uint reserveInts;
}

/// <summary>poll 文件描述符结构（对应 sys/poll.h 的 struct pollfd）。</summary>
[StructLayout(LayoutKind.Sequential)]
public struct PollFd
{
    public int fd;
    public short events;
    public short revents;
}

/// <summary>提交区域（对应 native_window/external_window.h 的 Region；rectNumber = 0 表示整帧）。</summary>
[StructLayout(LayoutKind.Sequential)]
public struct NativeRegion
{
    public IntPtr rects;
    public int rectNumber;
}

/// <summary>
/// OHNativeWindow 绑定（native_window/external_window.h，libnative_window.so）。
/// 用于在无 Vulkan 驱动的设备/模拟器上，从 XComponent 的 OHNativeWindow* 申请图形缓冲区并以 CPU 写入像素后 Flush 上屏。
/// </summary>
public static unsafe partial class ExternalWindow
{
    /// <summary>NativeWindowOperation 枚举（external_window.h）：SET_BUFFER_GEOMETRY = 0，SET_FORMAT = 3。</summary>
    public const int SET_BUFFER_GEOMETRY = 0;
    public const int SET_FORMAT = 3;

    /// <summary>NATIVEBUFFER_PIXEL_FMT_RGBA_8888 = 12，RGBX_8888 = 11，BGRX_8888 = 20，BGRA_8888 = 21。</summary>
    public const int PIXEL_FMT_RGBX_8888 = 11;
    public const int PIXEL_FMT_RGBA_8888 = 12;
    public const int PIXEL_FMT_BGRX_8888 = 20;
    public const int PIXEL_FMT_BGRA_8888 = 21;

    /// <summary>可变参数函数：这里只声明 SET_BUFFER_GEOMETRY 用到的 (int width, int height) 版本。</summary>
    [DllImport("libnative_window.so", EntryPoint = "OH_NativeWindow_NativeWindowHandleOpt", CallingConvention = CallingConvention.Cdecl)]
    public static extern int OH_NativeWindow_NativeWindowHandleOpt(IntPtr window, int code, int width, int height);

    [LibraryImport("libnative_window.so", EntryPoint = "OH_NativeWindow_NativeWindowRequestBuffer")]
    public static partial int OH_NativeWindow_NativeWindowRequestBuffer(IntPtr window, IntPtr* buffer, int* fenceFd);

    [LibraryImport("libnative_window.so", EntryPoint = "OH_NativeWindow_GetBufferHandleFromNative")]
    public static partial BufferHandle* OH_NativeWindow_GetBufferHandleFromNative(IntPtr buffer);

    [LibraryImport("libnative_window.so", EntryPoint = "OH_NativeWindow_NativeWindowFlushBuffer")]
    public static partial int OH_NativeWindow_NativeWindowFlushBuffer(IntPtr window, IntPtr buffer, int fenceFd, NativeRegion region);

    [LibraryImport("libnative_window.so", EntryPoint = "OH_NativeWindow_NativeObjectUnreference")]
    public static partial int OH_NativeWindow_NativeObjectUnreference(IntPtr obj);

    [LibraryImport("libnative_window.so", EntryPoint = "OH_NativeWindow_NativeWindowAbortBuffer")]
    public static partial int OH_NativeWindow_NativeWindowAbortBuffer(IntPtr window, IntPtr buffer);

    [LibraryImport("libc", EntryPoint = "poll")]
    public static partial int poll(PollFd* fds, nuint nfds, int timeout);

    [LibraryImport("libc", EntryPoint = "mmap")]
    public static partial IntPtr mmap(IntPtr addr, nuint length, int prot, int flags, int fd, long offset);

    [LibraryImport("libc", EntryPoint = "munmap")]
    public static partial int munmap(IntPtr addr, nuint length);

    [LibraryImport("libc", EntryPoint = "close")]
    public static partial int close(int fd);
}