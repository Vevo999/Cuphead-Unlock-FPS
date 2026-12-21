using System;
using System.Diagnostics;
using System.Linq;
using CupheadUnlockFPS;

/// Measures the frame limiter outside the game, with a simulated workload that varies from frame to frame.
static class Program
{
    private static int Main(string[] args)
    {
        double seconds = args.Length > 0 ? double.Parse(args[0]) : 10;
        int current = DisplayRate.Current();
        Console.WriteLine("Current monitor: " + current + " Hz, cap " + DisplayRate.CapFor(current) + " FPS");

        bool ok = true;
        foreach (int rate in new[] { 60, 144, 240, 360 })
            ok &= Measure(rate, seconds);
        return ok ? 0 : 1;
    }

    private static bool Measure(int refreshRate, double seconds)
    {
        int cap = DisplayRate.CapFor(refreshRate);
        double period = 1000.0 / cap;
        FrameLimiter limiter = new FrameLimiter();
        Random random = new Random(1);
        double[] times = new double[(int)(cap * seconds)];
        TimeSpan cpu = Process.GetCurrentProcess().TotalProcessorTime;
        limiter.Wait(cap);
        long start = Stopwatch.GetTimestamp(), last = start;
        for (int i = 0; i < times.Length; i++)
        {
            Work(period * (0.1 + 0.3 * random.NextDouble()));
            limiter.Wait(cap);
            long now = Stopwatch.GetTimestamp();
            times[i] = (now - last) * 1000.0 / Stopwatch.Frequency;
            last = now;
        }
        double total = (last - start) / (double)Stopwatch.Frequency;
        cpu = Process.GetCurrentProcess().TotalProcessorTime - cpu;

        double fps = times.Length / total;
        double deviation = Math.Sqrt(times.Average(t => (t - period) * (t - period)));
        double inside = times.Count(t => Math.Abs(t - period) < 0.1) * 100.0 / times.Length;
        double tooFast = times.Count(t => t < 1000.0 / refreshRate) * 100.0 / times.Length;
        Array.Sort(times);
        Console.WriteLine(string.Format("{0} Hz: cap {1}, average {2:F2} FPS, target {3:F3} ms, 1%-99% {4:F3}-{5:F3} ms, max {6:F2} ms, deviation {7:F3} ms, within 0.1 ms {8:F2}%, above refresh rate {9:F2}%, CPU {10:F0}% of a core (25% is the workload)",
            refreshRate, cap, fps, period, times[times.Length / 100], times[times.Length * 99 / 100], times[times.Length - 1], deviation, inside, tooFast, cpu.TotalSeconds / total * 100));
        return fps < cap * 1.005 && fps > cap * 0.98;
    }

    private static void Work(double milliseconds)
    {
        long end = Stopwatch.GetTimestamp() + (long)(milliseconds * Stopwatch.Frequency / 1000);
        while (Stopwatch.GetTimestamp() < end) { }
    }
}
