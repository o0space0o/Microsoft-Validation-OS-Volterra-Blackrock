# Microsoft Validation OS for Windows Dev Kit 2023

Windows source note: this guide describes the live Validation OS project and its current direction. The retained image and older Windows-side launchers and scripts predate the retirement and preview changes; the pinned candidate is not a minimal image. A future image and deployment require a separate review and verification.

An Arm64 Validation OS installation and device-validation project for Microsoft's Windows Dev Kit 2023, also known as Volterra or Blackrock. Existing Windows, Linux and recovery installations and their boot configuration are preserved.

## Current status

On 28 October 2026 the fresh image booted and the owner confirmed TV sound, Bluetooth headset playback and headset microphone replay. Ethernet and Wi-Fi passed basic connectivity checks. A tiny quantized model produced its expected output on the Qualcomm QNN HTP backend, but a larger mixed QNN/CPU MobileNet reference test failed. These are scoped tests, not a claim that every device feature or NPU model is correct. See the [hardware validation matrix](Docs/Hardware%20validation.md).

After the owner reformatted A:, the current disk-based image was deployed on 29 October 2026 with Chromium, PUvniverse, the headset app and Codex. Installed files, driver INFs and terminal commands passed offline checks; boot configuration and partition layout stayed unchanged. The owner confirmed startup and ChatGPT sign-in after the repair; app and device checks remain. See [fresh image](Docs/Fresh%20image.md).

The first physical boot reached the OS prompt but stopped in the startup batch loop. The exact error was reproduced with LF-only line endings and resolved by CRLF. The corrected image was rebuilt and the startup repair deployed on A:, with driver, registry and boot state preserved. The owner confirmed that Codex and a separate terminal opened automatically and ChatGPT sign-in succeeded after the repair.

## Terminal commands

The installed startup terminal and Codex child processes can use `Chromium` from any directory. It retains the documented software-video-decoding option and opens Discord by default. The owner retired the desktop-shell attempt and the PUvniverse and headset interfaces, while retaining PairTool and audio and Bluetooth support. See the [agent guide](Docs/Agent%20guide.md) for online research and limitations.

## Explore the project

- [Agent guide](Docs/Agent%20guide.md) and [device guide](Docs/Device%20guide.md): practical instructions and hardware.
- [Project map](Docs/Project%20map.md): connected documentation and device areas.
- [Hardware validation](Docs/Hardware%20validation.md): device capability and known limits.
- [Discord incoming video](Docs/Discord%20video.md): successful limited video workaround and remaining checks.
- [Compute guide](Docs/Compute%20guide.md): NPU test setup, results and limitations.
- [Fresh image](Docs/Fresh%20image.md): image composition and deployment history.
- [Work plan](Docs/Work%20plan.md): outstanding checks.
- [Scripts](Docs/Scripts.md): source, local tools and build limitations.
- [Cleanup](Docs/Cleanup.md): what was retained and retired.

The project map is a linked navigation graph; no trained neural network or embedding index has been implemented. Local account state and proprietary packages are not repository content. See [repository preparation](Docs/Repository%20preparation.md) before sharing.
