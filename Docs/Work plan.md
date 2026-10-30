# Work plan

Updated 30 October 2026. Work with the owner and use the [hardware validation](Hardware%20validation.md) matrix to distinguish previous results from the current installation.

The intended ongoing use is development and testing of modern visual applications on this device, with measured, reversible performance improvements. See the [development guide](Development%20guide.md).

The owner requested a new full image build from the retained Validation OS source, feature list and device-driver export. An earlier 30 October source build completed and passed its first offline inspection; its documentation-updated copy was not completely inspected or deployed. Confirm no interrupted image mount remains before building the new candidate separately. Verify its contents and deployment process before the owner formats A:. Do not use the older pinned deployment script for a new candidate without review.

Keep Windows, Linux, recovery, boot configuration, the live installation and its sign-in state intact until the owner chooses to format A:. A fresh image does not carry over browser profiles, saved Bluetooth pairing or Codex sign-in. Do not claim that an offline image inspection proves a physical boot or working devices.

The owner retired the desktop-shell attempt, PUvniverse and headset interfaces. The in-OS desktop goal remains paused. Preserve Chromium and its software-video-decoding option, PairTool, the audio and Bluetooth helpers, drivers and the [agent guide](Agent%20guide.md). The owner reports that the private Codex cloud environment is published; a new cloud task and the Validation OS connection remain untested. See [cloud workspace](Cloud%20workspace.md).

After a reviewed deployment, work with the owner to check Ethernet and Wi-Fi, Chromium group video, TV audio and headset playback and capture. Pair only the requested headset and only when needed. Previous tests establish limited results, not complete driver coverage; INF identity checks alone do not authenticate every driver binary.

The tiny QNN HTP test passed its expected output, while the larger mixed QNN/CPU MobileNet reference failed. Investigate that mismatch before relying on the path. Verify sensor readings and any other device functions the owner needs. Record results and limitations in concise Markdown; the [project map](Project%20map.md) is a navigation graph, not a trained neural network.

