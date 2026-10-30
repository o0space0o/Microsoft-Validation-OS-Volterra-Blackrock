using System;
using System.Diagnostics;
using System.Globalization;

class ComputeBenchmark {
    const int Length = 32768;
    const int Repetitions = 64;
    const int Samples = 11;
    const long Expected = 24893440;

    static long Scalar(short[] a, short[] b) {
        long sum = 0;
        for (int r = 0; r < Repetitions; r++)
            for (int i = 0; i < Length; i++)
                sum += (long)a[i] * b[i];
        return sum;
    }

    static long Unrolled(short[] a, short[] b) {
        long s0 = 0, s1 = 0, s2 = 0, s3 = 0;
        for (int r = 0; r < Repetitions; r++)
            for (int i = 0; i < Length; i += 4) {
                s0 += (long)a[i] * b[i];
                s1 += (long)a[i + 1] * b[i + 1];
                s2 += (long)a[i + 2] * b[i + 2];
                s3 += (long)a[i + 3] * b[i + 3];
            }
        return s0 + s1 + s2 + s3;
    }

    static double Measure(Func<short[], short[], long> operation, short[] a, short[] b, out long result) {
        long start = Stopwatch.GetTimestamp();
        result = operation(a, b);
        return (Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency;
    }

    static void Report(string label, double[] values) {
        Array.Sort(values);
        int p95 = (int)Math.Ceiling(values.Length * 0.95) - 1;
        Console.WriteLine(label + ": median " + values[values.Length / 2].ToString("F3", CultureInfo.InvariantCulture) +
            " ms; p95 " + values[p95].ToString("F3", CultureInfo.InvariantCulture) + " ms");
    }

    static int Main() {
        try {
            short[] a = new short[Length], b = new short[Length];
            for (int i = 0; i < Length; i++) {
                a[i] = (short)((i % 251) - 125);
                b[i] = (short)(((i * 37 + 11) % 241) - 120);
            }
            for (int i = 0; i < 2; i++)
                if (Scalar(a, b) != Expected || Unrolled(a, b) != Expected)
                    throw new InvalidOperationException("Warm-up output did not match the expected value.");

            double[] scalarTimes = new double[Samples], unrolledTimes = new double[Samples];
            for (int i = 0; i < Samples; i++) {
                long scalar, unrolled;
                if ((i & 1) == 0) {
                    scalarTimes[i] = Measure(Scalar, a, b, out scalar);
                    unrolledTimes[i] = Measure(Unrolled, a, b, out unrolled);
                } else {
                    unrolledTimes[i] = Measure(Unrolled, a, b, out unrolled);
                    scalarTimes[i] = Measure(Scalar, a, b, out scalar);
                }
                if (scalar != Expected || unrolled != Expected || scalar != unrolled)
                    throw new InvalidOperationException("Sample output did not match the expected value.");
            }
            Console.WriteLine("CPU integer dot product; exact results matched in every sample.");
            Console.WriteLine("Input length: " + Length + "; repetitions per sample: " + Repetitions +
                "; warm-ups per method: 2; samples per method: " + Samples + ".");
            Console.WriteLine("Expected result: " + Expected + ". Times are elapsed wall time per sample.");
            Report("Scalar", scalarTimes);
            Report("Four-way unrolled", unrolledTimes);
            Console.WriteLine("CPU only; no NPU measurement or system tuning was performed.");
            return 0;
        } catch (Exception ex) {
            Console.Error.WriteLine("Compute benchmark failed: " + ex.Message);
            return 1;
        }
    }
}
