# Development guide

The owner wants this device to be a lean workspace for building and testing modern, futuristic visual applications, experimenting with the hardware and improving system performance. Work in bounded stages and use sentence case for project-facing text.

Use the private [cloud workspace](Cloud%20workspace.md) for repository work where appropriate. Cloud tasks run separately from the device and cannot establish how an Arm64 application, driver, browser or GPU behaves on Validation OS. Bring reviewed changes to the device through a tested workflow; the Git and cloud-apply path is not yet verified there.

Before selecting a framework or compiler, inspect which tools, runtimes and Windows components are actually available. Design and prototype locally or in the cloud as appropriate, then test the result on the device with the owner. Keep files in the project and do not replace the system shell or add startup services without a specific request.

For performance work, choose a concrete workload and measure a baseline and the effect of each change using available tools. Record the conditions, observations and limitations in concise Markdown, without raw logs, account details or device identifiers. Prefer reversible, targeted changes; keep working drivers, boot settings and sign-ins intact. Do not claim a speed improvement without a comparable measurement.

The [hardware validation](Hardware%20validation.md) matrix describes prior limited device tests. The [compute guide](Compute%20guide.md) records the passing small NPU test and the unresolved larger-model mismatch. Recheck the current installation before relying on either result.
