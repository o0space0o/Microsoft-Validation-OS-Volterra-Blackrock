# Performance guide

The goal is a lean, console-led development workspace that makes this device's CPU, GPU and NPU useful in correct, measurable applications. The first toolkit is read-only: it does not change power plans, services, drivers, boot settings or the Windows registry. No background service or raw log is created.

In the Validation OS terminal, start from any directory:

| Command | Purpose |
| --- | --- |
| `Performance` | Sample system CPU and physical memory five times, once per second, with text bars. `Performance --samples 10` selects one to 60 samples. |
| `Performance gpu` | Probe Windows GPU engine counters. Samples describe individual counter instances, not total GPU utilization; if the provider or usable data is absent, the result says so. |
| `Performance benchmark` | Run two equivalent CPU integer dot-product implementations with correctness checks, warm-up and repeated timings. This does not exercise the NPU. |
| `Performance --check` | Check that the helper files exist without starting a workload. |

The monitor uses Windows system CPU counters and physical memory availability. Timing results depend on background work, temperature, power and runtime state; compare the same executable, workload and conditions, and repeat the measurement. A single run is not a device-wide speed rating. GPU counter support and the helpers' execution on this fresh Validation OS installation must be physically tested; their Windows host checks do not prove in-OS compatibility. GPU engine counters do not measure NPU use. Unavailable telemetry is not a measured zero.

On 30 October, one Windows host run returned 3.525 ms scalar and 6.740 ms unrolled median per sample for the same verified result; each method had 11 samples. For that run, the unrolled version was slower. This observation does not establish Validation OS performance or predict other workloads.

## Rebuild the helpers

In the Windows source project's CMD terminal, with the .NET Framework compiler installed, create the excluded local artifacts from the reviewed source:

```cmd
if not exist Artifacts mkdir Artifacts
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /platform:anycpu /target:exe /out:"Artifacts\Performance monitor.exe" "Scripts\Validation\Performance monitor.cs"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /platform:anycpu /target:exe /out:"Artifacts\Gpu activity.exe" "Scripts\Validation\Gpu activity.cs"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /platform:anycpu /target:exe /out:"Artifacts\Compute benchmark.exe" "Scripts\Validation\Compute benchmark.cs"
```

Check every compiler exit code and run the tools before using them. The GitHub repository includes source, not compiled executables. A fresh image build is a separate Windows-side process and must be reviewed and tested; these commands do not deploy an image.

For NPU work, begin with the [compute guide](Compute%20guide.md): recheck the small known-result model on the current installation, then investigate the larger model's incorrect output before timing it or optimizing a real application. Compare equivalent inputs and outputs, provider assignments and repeated inference latency; keep initialization separate. Do not claim a speedup, NPU utilization or model correctness from session startup alone. The retained QnnTest helper assumes the OS system path is on C: and must be run from the project root; if that assumption is false, stop and repair and validate the helper first.

The device has a Snapdragon 8cx Gen 3 and 32 GB RAM. Published processor specifications are not a measurement of this installation. For graphics, use available supported counters and the existing D3D11 correctness test before drawing conclusions about rendering performance. Confirm any thermal or power reading is credible before relying on it; previous sensors produced questionable values. See the [hardware matrix](Hardware%20validation.md) and [development guide](Development%20guide.md).

Record only concise measured summaries and test conditions in Markdown. Keep device identifiers, raw traces, profiles and sign-in information out of the repository and Bin. Do not modify the current installation's drivers, sign-in, boot or other partitions as part of a benchmark.
