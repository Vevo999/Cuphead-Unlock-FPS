using System;
using System.Threading;

namespace CupheadUnlockFPS
{
    /// Releases frames at an even pace. Most of the wait sleeps on a high resolution timer;
    /// the last fraction of a millisecond spins on the performance counter.
    public class FrameLimiter
    {
        // How much shorter than the target a frame may be while catching up after a late one.
        // Smaller than the 5% kept free below the refresh rate, so the display stays in its VRR range.
        private const double CatchUp = 0.04;
        private const double MinMargin = 0.0002;
        private const double MaxMargin = 0.002;

        private readonly double frequency;
        private readonly IntPtr timer;
        private double margin = 0.001;
        private double due;
        private bool started;

        public FrameLimiter()
        {
            long ticksPerSecond;
            NativeMethods.QueryPerformanceFrequency(out ticksPerSecond);
            frequency = ticksPerSecond;
            uint access = NativeMethods.TIMER_MODIFY_STATE | NativeMethods.SYNCHRONIZE;
            timer = NativeMethods.CreateWaitableTimerExW(IntPtr.Zero, null, NativeMethods.CREATE_WAITABLE_TIMER_HIGH_RESOLUTION, access);
            if (timer == IntPtr.Zero)
            {
                // Before Windows 10 1803: a normal timer with 1 ms system resolution.
                NativeMethods.timeBeginPeriod(1);
                timer = NativeMethods.CreateWaitableTimerExW(IntPtr.Zero, null, 0, access);
            }
        }

        /// Blocks until the next frame is due.
        public void Wait(double framesPerSecond)
        {
            double period = 1.0 / framesPerSecond;
            double now = Now();
            due += period;
            if (!started || due - now > period)
            {
                started = true;
                due = now;
                return;
            }

            if (now < due)
            {
                Sleep(due - now - margin);
                while ((now = Now()) < due) Thread.SpinWait(16);
            }
            // The schedule hangs on the previous one, so small errors do not add up.
            due = Math.Max(due, now - period * CatchUp);
        }

        private void Sleep(double seconds)
        {
            if (seconds <= 0) return;
            double wake = Now() + seconds;
            long dueTime = -(long)(seconds * 1e7);
            if (dueTime == 0) return;
            if (timer != IntPtr.Zero && NativeMethods.SetWaitableTimer(timer, ref dueTime, 0, IntPtr.Zero, IntPtr.Zero, false))
                NativeMethods.WaitForSingleObject(timer, 100);
            else if (seconds > MaxMargin)
                NativeMethods.Sleep((uint)((seconds - MaxMargin) * 1000));
            else
                return;

            // Spin longer while the system wakes us late, and shorter as it gets punctual again.
            double late = (Now() - wake) * 1.5;
            margin = Math.Min(MaxMargin, Math.Max(MinMargin, Math.Max(late, margin * 0.995)));
        }

        private double Now()
        {
            long count;
            NativeMethods.QueryPerformanceCounter(out count);
            return count / frequency;
        }
    }
}
