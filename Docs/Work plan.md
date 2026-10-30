# Work plan

Updated 30 October 2026. Work with the owner and use the [hardware validation](Hardware%20validation.md) matrix to distinguish previous results from the current installation.

The intended ongoing use is development and testing of modern visual applications on this device, with measured, reversible performance improvements. See the [development guide](Development%20guide.md).

On 30 October, the owner formatted A: and a separately rebuilt image was deployed there. Offline checks of its startup, selected files, driver INF inventory, partition layout and boot entries passed; it has not yet been physically booted and tested. Do not reuse a pinned deployment script for a different candidate without a separate review.

Keep Windows, Linux, recovery, boot configuration, the live installation and its sign-in state intact. The fresh image does not carry over browser profiles, saved Bluetooth pairing or Codex sign-in. Do not claim that an offline image inspection proves a physical boot or working devices.

The owner retired the desktop-shell attempt, PUvniverse and headset interfaces. The in-OS desktop goal remains paused. Preserve Chromium and its software-video-decoding option, PairTool, the audio and Bluetooth helpers, drivers and the [agent guide](Agent%20guide.md). The owner reports that the private Codex cloud environment is published; a new cloud task and the Validation OS connection remain untested. See [cloud workspace](Cloud%20workspace.md).

After a reviewed deployment, work with the owner to check Ethernet and Wi-Fi, Chromium group video, TV audio and headset playback and capture. Pair only the requested headset and only when needed. Previous tests establish limited results, not complete driver coverage; INF identity checks alone do not authenticate every driver binary.

The tiny QNN HTP test passed its expected output in the previous installation and again on the Windows host; it has not yet been retested in the current Validation OS. The larger mixed QNN/CPU MobileNet reference failed. Investigate that mismatch before relying on the path. Verify sensor readings and any other device functions the owner needs. Record results and limitations in concise Markdown; the [project map](Project%20map.md) is a navigation graph, not a trained neural network.

Use the [performance guide](Performance%20guide.md) to test the new bounded console helpers on the current installation. Establish CPU and memory baselines, check whether GPU counters are available, and verify a correct NPU workload before comparing compute performance. Build application experiments around measured needs; do not promise improvements before comparing results.

