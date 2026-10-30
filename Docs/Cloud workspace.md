# Cloud workspace

The owner wants Codex to develop online and bring reviewed changes to the Validation OS device. The owner's GitHub repository has been verified private and accessible. On 30 October the owner reported the Codex cloud environment published; a new cloud task and the device connection remain untested.

1. Review the source and Markdown intended for sharing. Keep credentials, sign-in state, private recovery data, device identifiers, dumps, vendor drivers and images out of Git.
2. Keep the private repository connected to the published Codex cloud environment and review repository contents before sharing further changes.
3. Run development tasks in the cloud environment and review their changes and tests. Cloud tasks use a separate workspace: they cannot directly inspect this device, its current drivers or its sign-in state.
4. Bring reviewed changes into a compatible local project on Validation OS, then have the in-OS agent apply and verify any device changes with the owner. Do not assume a cloud task has installed or tested drivers.

The installed Codex CLI lists experimental `cloud exec`, `cloud status`, `cloud diff` and `cloud apply` commands. Its separate `codex apply --help` describes applying cloud diffs using `git apply`. The live project is not currently a Git checkout, and Git was not found in the usual locations. A supported Git installation and cloud diff application have not been tested on Validation OS. Resolve those prerequisites before relying on this workflow or changing the operating system.

On 30 October an official Arm64 MinGit package passed a local, non-networked Git patch test on the Windows host. Its Git executables were signed Arm64 binaries, while its shell was x64. This does not establish that the shell, Git, authentication or cloud patch application work in Validation OS; do not add it to startup or the image without a reviewed device test.

For a later device test, the validated MinGit tree is retained in the Windows source project's `Artifacts/Git evaluation 20261030/MinGit` directory. If that volume is available in Validation OS, the agent can test `cmd/git.exe --version` and an isolated, non-networked `git apply --check` without changing PATH or creating a repository. A passing check alone does not validate the shell, GitHub authentication or Codex cloud application.

OpenAI also documents remote-control features and an Agents API self-hosted executor. Their availability on this device is untested; the API executor is a separate API service with separate billing. Do not assume that either is included in the owner's ChatGPT sign-in or start an unattended service.

Sources: [Codex cloud](https://learn.chatgpt.com/docs/cloud), [Codex CLI reference](https://learn.chatgpt.com/docs/cli/reference), and [self-hosted environments](https://developers.openai.com/api/docs/guides/agents-api/environments/self-hosted).
