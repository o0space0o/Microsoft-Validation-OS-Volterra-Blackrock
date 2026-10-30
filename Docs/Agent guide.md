# Agent guide

This project is for the Microsoft Windows Dev Kit 2023 running Arm64 Validation OS. Begin with the [project map](Project%20map.md), [device guide](Device%20guide.md), [hardware validation](Hardware%20validation.md) and [work plan](Work%20plan.md). Work with the owner and preserve Windows, Linux, recovery, boot entries, active sign-in state and installed drivers.

## Terminal commands

The application launchers in the project's Commands directory are installed in the current Validation OS project. Their `--check` modes do not open apps or profiles. The prior installation reached startup and ChatGPT sign-in; the 30 October deployment and performance helpers still need physical tests. See [fresh image](Fresh%20image.md).

| Command | Action |
| --- | --- |
| [Chromium](../Commands/Chromium.cmd) | Opens Chromium at Discord with the recorded software-video-decoding option and a private user profile. |
| [Performance](../Commands/Performance.cmd) | Shows bounded CPU and memory samples; `Performance gpu` probes GPU counters and `Performance benchmark` checks and times equivalent CPU calculations. See the [performance guide](Performance%20guide.md). |

The installed terminal initializer sets PATH and CODEX_HOME before both the separate console and Codex start. These commands are available from any directory in those consoles and their child processes. The initializer belongs beside Run-agent.cmd under Volterra agent; it does not change the host Windows account's PATH.

Preserve BOM-free CRLF line endings, including the final line, whenever editing a .cmd file. LF-only startup caused the missing waitnetwork label on the first boot. No PowerShell runtime was found in this Validation OS installation. From Windows, the project provides Scripts/Check terminal commands.ps1 and simulated startup control-flow checks; the terminal checker can inspect the offline Volterra agent directory. In Validation OS, use the CMD path check and the application --check commands below. Offline checks do not establish a successful physical boot.

In an interactive CMD prompt, use `for %I in (Chromium.cmd) do @if not "%~$PATH:I"=="" echo %I resolved on PATH` to check command resolution. Chromium.cmd should appear in the output. This Validation OS installation does not include `where.exe`. Each command also accepts `--check` to check its local executable without opening an app or changing pairing. These checks do not test app startup, video or audio. In the Windows source project, use the explicit relative path, such as `.\Commands\Chromium.cmd --check`, because that project's Commands directory is not added to the host PATH.

The fresh installation uses new Codex and Chromium sign-ins. Keep account state private; never copy it into source, images for sharing or Bin. Physical behavior of the current installation still requires testing.

## Online agent

Codex CLI runs on the device and needs network access to work with OpenAI models. Its local execution can read and edit files available to that session, subject to its permissions and the owner’s instructions. Start from this project so the agent can read AGENTS.md and follow the linked map; research unfamiliar or changing information using available web tools and record confirmed findings and limits. The map is navigation, not a trained neural network.

`Chromium` opens Discord by default. Remote Codex cloud tasks use a separate environment and do not automatically write to this device; transferring changes requires a supported explicit workflow. The planned connection and current limitations are in [cloud workspace](Cloud%20workspace.md). Keep sign-in state and private data out of shared project files.

The desktop-shell attempt and PUvniverse and headset interfaces were retired at the owner’s request. The saved desktop goal is paused and must not be resumed automatically. Preserve PairTool and the audio and Bluetooth support.

## Project files and access errors

Create ordinary project outputs under the existing project and allow them to inherit their directory permissions. Avoid changing file owners, disabling inheritance or using TrustedInstaller for routine project work. Do not alter permissions on Windows system files to make cleanup easier.

If a file operation fails, keep the exact non-secret error and identify whether Windows denied access or Codex rejected the command before execution. Inspect the specific file's owner and permissions when relevant. Do not assume another operating system, Defender or a particular Windows setting caused the failure. A Codex policy rejection is separate from NTFS permissions; do not repeat a rejected action through another route. Ask the owner to help with an identified access issue when administrator rights are required. Do not include credentials, private recovery data or dumps in Bin.

The current installed project and sampled documents inherited normal permissions when checked from Windows; files created later may differ. The agent's full-access setting does not guarantee elevation, override Windows file permissions or prevent policy restrictions. See [cleanup](Cleanup.md).

## PairTool and headset

The Microsoft-signed PairTool is part of the installed OS: use `%SystemRoot%\System32\pairtool.exe`. From Windows, the offline installation is visible on A:; when booted into Validation OS its system drive letter can differ. The installed version is 10.0.26100.9549. Do not copy the executable from another build or redistribute it.

`pairtool /enum-protocols` and `pairtool /enum-endpoints /persisted` inspect supported protocols and existing associations. PairTool is a preview tool; see Microsoft's [examples](https://learn.microsoft.com/en-us/windows-hardware/drivers/devtest/pairtool-examples). Use association or removal only for the explicitly identified headset when the owner wants it, and do not publish device identifiers or pairing information. If pairing or audio fails, check the Bluetooth radio, Audio Sink/A2DP and actual active audio endpoints; a successful reconnect request alone does not prove playback.

In the successful headset test, an initial quoted endpoint argument was parsed incorrectly; a validated endpoint argument then allowed headset-only disassociation and Just Works association. Check the result of each step. PairTool's persisted presence and connection fields did not always match the active audio endpoints, so verify playback and capture separately.

The MAJOR IV headset and microphone worked in the previous installation, before the owner reformatted A:. Pairing should not be repeated automatically at startup or changed without a reason. A headset power cycle reconnected in one test; computer reboot and switching OS have separate, unverified behavior. After the owner reported pairing the headset with another Windows installation, it needed re-association there; the owner then heard a tone and the microphone endpoint became active. Audio on the current installation remains unverified.

## Media and compute

The TV output and the available USB microphones worked in the previous installation. Use the local audio helper to enumerate the current endpoint before playing a quiet tone or making a short in-memory capture; device numbers may change. Ask the owner to confirm what they hear. Do not save audio or a diagnostic log unless specifically requested.

The QNN runtime and local helpers are retained in the in-OS Scripts directory. A small QNN HTP model produced expected output, but the larger mixed QNN/CPU MobileNet path produced incorrect output. Verify model results and provider assignment before claiming a working NPU workload. See [compute guide](Compute%20guide.md).

Do not create raw evidence archives. Keep concise practical instructions, current capability and limitations in Markdown, without credentials, local pairing identifiers or test traces. The project map is a linked navigation graph, not a trained neural index.
