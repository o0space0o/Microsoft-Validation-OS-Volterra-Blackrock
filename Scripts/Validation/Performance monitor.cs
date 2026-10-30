using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;

class PerformanceMonitor
{
    [StructLayout(LayoutKind.Sequential)]
    struct FileTime { public uint Low, High; public ulong Value { get { return ((ulong)High << 32) | Low; } } }

    [StructLayout(LayoutKind.Sequential)]
    struct MemoryStatus
    {
        public uint Length, Load;
        public ulong TotalPhysical, AvailablePhysical, TotalPageFile, AvailablePageFile;
        public ulong TotalVirtual, AvailableVirtual, AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool GetSystemTimes(out FileTime idle, out FileTime kernel, out FileTime user);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);

    static string Bar(double percent)
    {
        int filled = (int)Math.Round(Math.Max(0, Math.Min(100, percent)) / 5.0);
        return "[" + new string('#', filled) + new string('-', 20 - filled) + "]";
    }

    static bool Times(out ulong idle, out ulong kernel, out ulong user)
    {
        FileTime i, k, u;
        bool ok = GetSystemTimes(out i, out k, out u);
        idle = i.Value; kernel = k.Value; user = u.Value;
        return ok;
    }

    static void Sample(int count)
    {
        ulong idle, kernel, user;
        bool previous = Times(out idle, out kernel, out user);
        Console.WriteLine("System CPU and physical memory; one second per sample");
        Console.WriteLine("GPU activity: run Performance gpu to probe available counters");
        Console.WriteLine("NPU utilization: unavailable; no verified counter");
        for (int sample = 1; sample <= count; sample++)
        {
            Thread.Sleep(1000);
            ulong nextIdle, nextKernel, nextUser;
            bool current = Times(out nextIdle, out nextKernel, out nextUser);
            string cpu = "unavailable";
            if (previous && current && nextIdle >= idle && nextKernel >= kernel && nextUser >= user)
            {
                ulong elapsed = (nextKernel - kernel) + (nextUser - user);
                ulong idleElapsed = nextIdle - idle;
                if (elapsed > 0 && idleElapsed <= elapsed)
                {
                    double value = 100.0 * (elapsed - idleElapsed) / elapsed;
                    cpu = Bar(value) + " " + value.ToString("F1", CultureInfo.InvariantCulture) + "%";
                }
            }
            idle = nextIdle; kernel = nextKernel; user = nextUser; previous = current;
            MemoryStatus memory = new MemoryStatus();
            memory.Length = (uint)Marshal.SizeOf(typeof(MemoryStatus));
            string ram = "unavailable";
            if (GlobalMemoryStatusEx(ref memory) && memory.TotalPhysical > 0 && memory.AvailablePhysical <= memory.TotalPhysical)
            {
                double used = memory.TotalPhysical - memory.AvailablePhysical;
                double percentage = 100.0 * used / memory.TotalPhysical;
                const double gib = 1024.0 * 1024 * 1024;
                ram = Bar(percentage) + " " + (used / gib).ToString("F2", CultureInfo.InvariantCulture) + "/" +
                    (memory.TotalPhysical / gib).ToString("F2", CultureInfo.InvariantCulture) + " GiB";
            }
            Console.WriteLine("Sample " + sample + ": CPU " + cpu + " | RAM " + ram);
        }
    }

    static int Main(string[] args)
    {
        int count = 5;
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--samples" && i + 1 < args.Length && int.TryParse(args[++i], out count) && count >= 1 && count <= 60) { }
            else { Console.WriteLine("Usage: Performance monitor.exe [--samples 1-60]"); return 2; }
        }
        try { Sample(count); return 0; }
        catch (Exception ex) { Console.WriteLine("Performance monitor failed: " + ex.GetType().Name + ": " + ex.Message); return 1; }
    }
}
