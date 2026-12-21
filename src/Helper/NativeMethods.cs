using System;
using System.Runtime.InteropServices;

namespace CupheadUnlockFPS
{
    internal static class NativeMethods
    {
        public const uint MONITOR_DEFAULTTOPRIMARY = 1;
        public const uint MONITOR_DEFAULTTONEAREST = 2;
        public const int ENUM_CURRENT_SETTINGS = -1;
        public const uint CREATE_WAITABLE_TIMER_HIGH_RESOLUTION = 2;
        public const uint TIMER_MODIFY_STATE = 0x0002;
        public const uint SYNCHRONIZE = 0x00100000;

        [StructLayout(LayoutKind.Sequential)]
        public struct Rect
        {
            public int left, top, right, bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct MonitorInfo
        {
            public int size;
            public Rect monitor;
            public Rect work;
            public uint flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string device;
        }

        // DEVMODEW, with the display variant of its union.
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct DevMode
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string deviceName;
            public ushort specVersion;
            public ushort driverVersion;
            public ushort size;
            public ushort driverExtra;
            public uint fields;
            public int positionX;
            public int positionY;
            public uint displayOrientation;
            public uint displayFixedOutput;
            public short color;
            public short duplex;
            public short yResolution;
            public short ttOption;
            public short collate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string formName;
            public ushort logPixels;
            public uint bitsPerPel;
            public uint pelsWidth;
            public uint pelsHeight;
            public uint displayFlags;
            public uint displayFrequency;
            public uint icmMethod;
            public uint icmIntent;
            public uint mediaType;
            public uint ditherType;
            public uint reserved1;
            public uint reserved2;
            public uint panningWidth;
            public uint panningHeight;
        }

        [DllImport("user32.dll")]
        public static extern IntPtr GetActiveWindow();

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromWindow(IntPtr window, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetMonitorInfoW")]
        public static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "EnumDisplaySettingsW")]
        public static extern bool EnumDisplaySettings(string device, int mode, ref DevMode settings);

        [DllImport("kernel32.dll")]
        public static extern bool QueryPerformanceCounter(out long count);

        [DllImport("kernel32.dll")]
        public static extern bool QueryPerformanceFrequency(out long frequency);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr CreateWaitableTimerExW(IntPtr attributes, string name, uint flags, uint access);

        [DllImport("kernel32.dll")]
        public static extern bool SetWaitableTimer(IntPtr timer, ref long dueTime, int period, IntPtr routine, IntPtr argument, bool resume);

        [DllImport("kernel32.dll")]
        public static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);

        [DllImport("kernel32.dll")]
        public static extern void Sleep(uint milliseconds);

        [DllImport("winmm.dll")]
        public static extern uint timeBeginPeriod(uint milliseconds);
    }
}
