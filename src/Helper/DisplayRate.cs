using System;
using System.Runtime.InteropServices;

namespace CupheadUnlockFPS
{
    /// Refresh rate of the monitor the game window is on.
    public static class DisplayRate
    {
        private static IntPtr window;

        /// Must run on the thread that owns the window. Returns 0 when Windows does not report a rate.
        public static int Current()
        {
            // Null while the game is in the background, so the last window is kept.
            IntPtr active = NativeMethods.GetActiveWindow();
            if (active != IntPtr.Zero) window = active;
            return OfMonitor(NativeMethods.MonitorFromWindow(window,
                window == IntPtr.Zero ? NativeMethods.MONITOR_DEFAULTTOPRIMARY : NativeMethods.MONITOR_DEFAULTTONEAREST));
        }

        private static int OfMonitor(IntPtr monitor)
        {
            NativeMethods.MonitorInfo info = new NativeMethods.MonitorInfo();
            info.size = Marshal.SizeOf(typeof(NativeMethods.MonitorInfo));
            if (!NativeMethods.GetMonitorInfo(monitor, ref info)) return 0;

            NativeMethods.DevMode mode = new NativeMethods.DevMode();
            mode.size = (ushort)Marshal.SizeOf(typeof(NativeMethods.DevMode));
            if (!NativeMethods.EnumDisplaySettings(info.device, NativeMethods.ENUM_CURRENT_SETTINGS, ref mode)) return 0;
            // 0 and 1 mean "hardware default", not a real rate.
            return mode.displayFrequency > 1 ? (int)mode.displayFrequency : 0;
        }

        /// 5% below the refresh rate, rounded down.
        public static int CapFor(int refreshRate)
        {
            return refreshRate * 95 / 100;
        }
    }
}
