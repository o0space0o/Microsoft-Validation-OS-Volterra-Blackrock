# Boot and agent

Windows source note: this guide describes the live Validation OS project and its current direction. The retained image and older Windows-side launchers and scripts predate the retirement and preview changes; the pinned candidate is not a minimal image. A future image and deployment require a separate review and verification.

The current disk-based image was deployed to A: and checked offline on 29 October 2026. The owner's first-boot photograph shows that Validation OS reached its command prompt, but startup stopped at the backward jump to `waitnetwork`. The batch file used LF-only line endings. A controlled CMD reproduction failed with the same message; changing only its line endings to CRLF passed. After the repair, the owner confirmed that Codex and a separate terminal opened automatically and ChatGPT sign-in succeeded. The previous installation's hardware results are in [hardware validation](Hardware%20validation.md). See [fresh image](Fresh%20image.md).

The CRLF repair has now been deployed to A: and included in the rebuilt candidate. Command resolution and simulated startup paths passed with the installed Validation OS command processor. No QEMU guest boot was performed. These checks do not start the real agent or applications.

For the physical retest:

1. Save work, connect the display and keyboard, and restart normally.
2. Select Microsoft Validation OS in Windows Boot Manager. The recorded Windows 11 entry was the default. Do not change other boot entries.
3. The log-free startup wrapper checks readiness, initializes the command path and opens a separate terminal alongside Codex. If sign-in is requested, do not share the one-time code.
4. In the separate terminal, run `for %I in (Chromium.cmd) do @if not "%~$PATH:I"=="" echo %I resolved on PATH`. Chromium.cmd should appear. Run `Chromium --check` to verify its executable is present without opening the app. These checks do not prove the app or hardware works.
5. Use `Chromium` to open Discord. Chromium retains the software-video-decoding option and uses a private profile. Coordinate playback, capture and any headset-only pairing with the owner; use the installed PairTool as described in the [agent guide](Agent%20guide.md). Pairing is not repeated automatically at startup.
6. The agent reads the current project status and works with the owner. Record physical results and limitations in Markdown. To return to Windows, exit the agent and run `shutdown /r /t 0`. The launcher leaves the terminal open.

The agent has full access without per-command approval and can access other volumes. Preserve the existing installations, recovery and boot configuration. If startup or sign-in fails, record the error without sharing secrets.

The shared terminal initializer is installed beside Run-agent.cmd under Volterra agent. It sets PATH and CODEX_HOME for the current process and its children before either console starts; it is also called when the agent is restarted directly. Drive letters are determined by the running installation. No persistent host Windows PATH change is required. See [agent guide](Agent%20guide.md) and [scripts](Scripts.md) for source and installed locations.
