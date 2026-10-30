# Microsoft Validation OS for Windows Dev Kit 2023

An Arm64 Validation OS installation and device-validation project for Microsoft's Windows Dev Kit 2023, also known as Volterra or Blackrock. Existing Windows, Linux and recovery installations and their boot configuration are preserved.

## Current status

On 28 October 2026 the fresh image booted and the owner confirmed TV sound, Bluetooth headset playback and headset microphone replay. Ethernet and Wi-Fi passed basic connectivity checks. A tiny quantized model produced its expected output on the Qualcomm QNN HTP backend, but a larger mixed QNN/CPU MobileNet reference test failed. These are scoped tests, not a claim that every device feature or NPU model is correct. See the [hardware validation matrix](Docs/Hardware%20validation.md).

The disk-based installation deployed on 29 October 2026 reached the agent after a startup repair, and the owner confirmed ChatGPT sign-in. The owner subsequently retired the desktop-shell attempt, PUvniverse and headset interfaces. Current-installation app and hardware checks remain. See [fresh image](Docs/Fresh%20image.md).

On 30 October a fresh source build succeeded, but its documentation-updated copy was not completely inspected or deployed. The owner requested a new full rebuild. Keep the working installation until the next candidate and deployment process are verified.

## Terminal commands

The installed startup terminal and Codex child processes can use `Chromium` from any directory. It retains the documented software-video-decoding option and opens Discord by default. The owner retired the desktop-shell attempt and the PUvniverse and headset interfaces, while retaining PairTool and audio and Bluetooth support. See the [agent guide](Docs/Agent%20guide.md) for online research and limitations.

## Explore the project

- [Agent guide](Docs/Agent%20guide.md) and [device guide](Docs/Device%20guide.md): practical instructions and hardware.
- [Project map](Docs/Project%20map.md): connected documentation and device areas.
- [Cloud workspace](Docs/Cloud%20workspace.md): repository, online work and device-connection limits.
- [Hardware validation](Docs/Hardware%20validation.md): device capability and known limits.
- [Discord incoming video](Docs/Discord%20video.md): successful limited video workaround and remaining checks.
- [Compute guide](Docs/Compute%20guide.md): NPU test setup, results and limitations.
- [Fresh image](Docs/Fresh%20image.md): image composition and deployment history.
- [Work plan](Docs/Work%20plan.md): outstanding checks.
- [Scripts](Docs/Scripts.md): source, local tools and build limitations.
- [Cleanup](Docs/Cleanup.md): what was retained and retired.

The project map is a linked navigation graph; no trained neural network or embedding index has been implemented. Local account state and proprietary packages are not repository content. See [repository preparation](Docs/Repository%20preparation.md) before sharing.
