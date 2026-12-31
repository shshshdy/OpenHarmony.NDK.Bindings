using System.Runtime.InteropServices;

namespace OpenHarmony.NDK.Bindings.Native;

/// <summary>电池电源插入类型（ohbattery_info.h）。</summary>
public enum BatteryInfo_BatteryPluggedType
{
    /// <summary>电源已拔下。</summary>
    PLUGGED_TYPE_NONE = 0,

    /// <summary>电源是交流充电。</summary>
    PLUGGED_TYPE_AC = 1,

    /// <summary>电源是 USB DC 充电。</summary>
    PLUGGED_TYPE_USB = 2,

    /// <summary>电源为无线充电。</summary>
    PLUGGED_TYPE_WIRELESS = 3,

    /// <summary>未知类型。</summary>
    PLUGGED_TYPE_BUTT = 4,
}

/// <summary>
/// 电池信息 NDK 绑定（ohbattery_info.h，libohbattery_info.so，API 13+）。
/// </summary>
public static unsafe partial class BatteryInfo
{
    public const string COMMON_EVENT_KEY_CAPACITY = "soc";

    public const string COMMON_EVENT_KEY_CHARGE_STATE = "chargeState";

    public const string COMMON_EVENT_KEY_PLUGGED_TYPE = "pluggedType";

    /// <summary>返回当前电池容量百分比（0~100），失败返回 -1。</summary>
    [LibraryImport("libohbattery_info.so")]
    public static partial int OH_BatteryInfo_GetCapacity();

    /// <summary>返回当前电源插入类型。</summary>
    [LibraryImport("libohbattery_info.so")]
    public static partial BatteryInfo_BatteryPluggedType OH_BatteryInfo_GetPluggedType();
}
