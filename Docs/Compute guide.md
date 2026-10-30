# Compute guide

The device uses Qualcomm compute DSP and FastRPC components. The previous installed project included a local ONNX Runtime QNN HTP test runtime under Scripts/Qnn and helper source in Scripts; A: was later reformatted. The candidate builder stages the retained test runtime and helpers into the new image. They do not replace system runtime files. The runtime depends on the matching Arm64 QNN libraries, Visual C++ runtime libraries and the device's existing FastRPC driver.

For a basic check, SyntheticModel.exe creates a small quantized ReLU model and known input/output data when its output folder does not already exist. QnnTest.exe synthetic runs the QNN reference check. The helper must be started from the project root and its required runtime and test files must be present. See the retained source before regenerating files.

A small QNN HTP inference has produced its expected output. The larger mixed QNN/CPU MobileNet model produced an incorrect reference result, so do not rely on that path without further investigation. A successful session, a started DSP device, or CPU fallback does not establish correct NPU inference. Check provider assignment and compare model output with independently known values. Follow the owner’s request and avoid saving test traces.

## Windows host check

On 30 October 2026, the synthetic test was run from the new A: project while booted into Windows. Its single optimized node was assigned to the QNN execution provider, QNN graph execution succeeded, and the test's expected output matched. The CPU provider was also registered; assignment of this node does not mean the entire application performed no CPU work. The QNN runtime folder's file hashes were unchanged after the test. This is a Windows host result, not a physical test of the new Validation OS installation or a measurement of NPU performance.

On the device, from the project root, `Scripts\QnnTest.exe synthetic` runs this bounded check if the system's Windows directory is on C:. The current helper hardcodes that system path and requires exactly one matching FastRPC library; verify these conditions before running it. Do not assume the larger model is correct because this test passed.

The small test assigned its optimized graph to QNN and matched its four expected values. The [MobileNet v2 QDQ reference](https://github.com/onnx/models/blob/main/validated/vision/classification/mobilenet/README.md) passed on CPU after fixing the input batch size to one, but the mixed QNN/CPU run failed 863 of 1,000 reference values. `QnnTest.exe reference` runs that comparison; the required fixed-batch model and reference tensors must be present. Unsupported operators prevented the tested model from running with CPU fallback disabled.

The project-local runtime was obtained from [Microsoft.ML.OnnxRuntime.QNN 1.18.0](https://www.nuget.org/packages/Microsoft.ML.OnnxRuntime.QNN/1.18.0). For provider options and limitations, see [ONNX Runtime's QNN documentation](https://onnxruntime.ai/docs/execution-providers/QNN-ExecutionProvider.html). Validate download integrity, licensing and compatibility before use or redistribution.

The retained test used app-local Arm64 QNN and Microsoft Visual C++ runtime files. The package archive matched NuGet's published SHA-512 metadata; individual QNN test executables and DLLs did not all show an embedded signature in the local check. App-local setup also required the device's existing FastRPC library on the child process path. Keep these dependencies separate from system files.
