# Device and task

The owner retired the desktop-shell attempt, PUvniverse and headset interfaces. The in-OS desktop goal remains paused. Work with the owner through the terminal, online Codex and Chromium; preserve PairTool, audio and Bluetooth helpers, drivers and sign-in state. Use the project map and current hardware notes, research unfamiliar or changing details when useful, and distinguish verified results from assumptions. Keep work bounded and preview local HTML in Chromium when requested.

The owner intends to develop and test modern visual apps on this device and improve performance through measured changes. Follow Docs/Development guide.md; verify actual device behavior, record concise results and avoid unsupported performance claims.

Keep routine project files in the existing project with inherited permissions. Do not use TrustedInstaller or change ownership or system security to work around access failures. Distinguish Windows access errors from Codex policy rejections and report the exact non-secret error. Do not retry a rejected action through another route; see Docs/Agent guide.md.

This project documents Microsoft Validation OS on a Windows Dev Kit 2023 (Arm64). Read Docs/Agent guide.md, Docs/Project map.md, Docs/Hardware validation.md and Docs/Work plan.md before changes. The live project is on the Validation OS volume under Volterra agent/Project; drive letters differ between operating systems.

The fresh image was deployed on 28 October 2026 and physically tested. Ethernet, Wi-Fi, TV audio, USB microphone capture and Bluetooth headset playback and capture passed the limited tests in the hardware matrix. The tiny QNN HTP inference passed its expected output; the larger mixed QNN/CPU MobileNet reference failed. Do not claim that all device features or models are fully validated.

Work with the owner, record actual results and limitations in concise sentence-case Markdown and update the linked project map. The map is a navigation graph, not a trained neural network. Preserve Windows, Linux, recovery, boot configuration, installed drivers and active sign-in state. Treat Documents/Bin as effectively irreversible. Move only verified unnecessary, non-sensitive files there; never put credentials, sign-in state, memory dumps or private recovery information in Bin. Do not create raw evidence archives or new folders at the drive root. Keep practical know-how and current capability and limitations in Markdown without test traces.

Prefer supported signed Arm64 drivers and official Validation OS packages. Do not run Argon's combined Bluetooth fix or broadly modify pairings or registry permissions. Keep device identifiers, credentials and network information private. The agent uses the owner's ChatGPT sign-in; the separate Volterra agent registration has not been verified.
See Docs/Cleanup.md.
