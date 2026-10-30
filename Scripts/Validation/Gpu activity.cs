using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;

// Samples existing Windows performance counters. It changes no system settings.
internal static class GpuActivity
{
    private const uint FormatDouble = 0x00000200;
    private const uint NoCap100 = 0x00008000;
    private const uint MoreData = 0x800007D2;
    private const int MaximumItemsToDisplay = 16;
    private const int MaximumBufferBytes = 16 * 1024 * 1024;

    [StructLayout(LayoutKind.Sequential)]
    private struct CounterValue
    {
        public uint Status;
        public double Value;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct CounterItem
    {
        public IntPtr Name;
        public CounterValue FormattedValue;
    }

    [DllImport("pdh.dll", CharSet = CharSet.Unicode, EntryPoint = "PdhOpenQueryW")]
    private static extern uint OpenQuery(string source, IntPtr userData, out IntPtr query);
    [DllImport("pdh.dll", CharSet = CharSet.Unicode, EntryPoint = "PdhAddEnglishCounterW")]
    private static extern uint AddCounter(IntPtr query, string path, IntPtr userData, out IntPtr counter);
    [DllImport("pdh.dll", EntryPoint = "PdhCollectQueryData")]
    private static extern uint Collect(IntPtr query);
    [DllImport("pdh.dll", CharSet = CharSet.Unicode, EntryPoint = "PdhGetFormattedCounterArrayW")]
    private static extern uint GetArray(IntPtr counter, uint format, ref uint size, out uint count, IntPtr items);
    [DllImport("pdh.dll", EntryPoint = "PdhCloseQuery")]
    private static extern uint CloseQuery(IntPtr query);

    private static int Unavailable(string operation, uint status)
    {
        Console.WriteLine("GPU activity unavailable: {0} returned 0x{1:X8}.", operation, status);
        return 1;
    }

    private static int Main()
    {
        IntPtr query = IntPtr.Zero;
        try
        {
            uint status = OpenQuery(null, IntPtr.Zero, out query);
            if (status != 0) return Unavailable("opening the performance query", status);
            IntPtr counter;
            status = AddCounter(query, @"\GPU Engine(*)\Utilization Percentage", IntPtr.Zero, out counter);
            if (status != 0) return Unavailable("adding the GPU engine counter", status);
            status = Collect(query);
            if (status != 0) return Unavailable("collecting the first sample", status);
            Thread.Sleep(1000);
            status = Collect(query);
            if (status != 0) return Unavailable("collecting the second sample", status);

            // Instances may change between the size query and the read; retry once.
            for (int attempt = 0; attempt < 2; attempt++)
            {
                uint size = 0, count;
                status = GetArray(counter, FormatDouble | NoCap100, ref size, out count, IntPtr.Zero);
                if (status == 0 && size == 0)
                {
                    Console.WriteLine("GPU activity unavailable: no counter instances were returned.");
                    return 1;
                }
                if (status != MoreData) return Unavailable("sizing the counter results", status);
                if (size == 0 || size > MaximumBufferBytes)
                {
                    Console.WriteLine("GPU activity unavailable: counter result size is invalid or too large.");
                    return 1;
                }
                IntPtr buffer = Marshal.AllocHGlobal((int)size);
                try
                {
                    status = GetArray(counter, FormatDouble | NoCap100, ref size, out count, buffer);
                    if (status == MoreData) continue;
                    if (status != 0) return Unavailable("reading the counter results", status);
                    int stride = Marshal.SizeOf(typeof(CounterItem));
                    if (count > size / (uint)stride)
                    {
                        Console.WriteLine("GPU activity unavailable: invalid counter result count.");
                        return 1;
                    }
                    Console.WriteLine("GPU engine activity over approximately one second:");
                    Console.WriteLine("Anonymous counter instances; these values are not total GPU utilization.");
                    List<double> valid = new List<double>();
                    int invalid = 0;
                    for (uint i = 0; i < count; i++)
                    {
                        CounterItem item = (CounterItem)Marshal.PtrToStructure(
                            IntPtr.Add(buffer, checked((int)i * stride)), typeof(CounterItem));
                        double value = item.FormattedValue.Value;
                        if ((item.FormattedValue.Status != 0 && item.FormattedValue.Status != 1) ||
                            double.IsNaN(value) || double.IsInfinity(value) || value < 0)
                        {
                            invalid++;
                            continue;
                        }
                        valid.Add(value);
                    }
                    if (valid.Count == 0)
                    {
                        Console.WriteLine("GPU activity unavailable: no valid counter instances were returned.");
                        return 1;
                    }
                    valid.Sort();
                    valid.Reverse();
                    int shown = Math.Min(valid.Count, MaximumItemsToDisplay);
                    for (int i = 0; i < shown; i++)
                    {
                        // Cap the display only; preserve the measured value in the label.
                        double displayed = Math.Round(valid[i], 1);
                        int filled = (int)Math.Ceiling(Math.Min(displayed, 100.0) / 5.0);
                        string bar = new string('#', filled) + new string('-', 20 - filled);
                        Console.WriteLine("Instance {0}: [{1}] {2}%", i + 1, bar,
                            valid[i].ToString("0.0", CultureInfo.InvariantCulture));
                    }
                    Console.WriteLine("Bars show 0 to 100%; values above 100% remain visible in the labels.");
                    if (valid.Count > shown) Console.WriteLine("Only the {0} busiest valid instances are displayed.", shown);
                    if (invalid > 0) Console.WriteLine("Some counter instances were unavailable and were omitted.");
                    return 0;
                }
                finally { Marshal.FreeHGlobal(buffer); }
            }
            Console.WriteLine("GPU activity unavailable: counter instances changed during collection.");
            return 1;
        }
        catch (DllNotFoundException) { Console.WriteLine("GPU activity unavailable: the Windows performance library is missing."); return 1; }
        catch (EntryPointNotFoundException) { Console.WriteLine("GPU activity unavailable: a required performance API is missing."); return 1; }
        finally { if (query != IntPtr.Zero) CloseQuery(query); }
    }
}
