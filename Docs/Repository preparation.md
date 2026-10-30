# Repository preparation

The repository includes project-authored documentation and selected source files. Large operating-system images, exported vendor drivers, compiled binaries, local model and runtime packages, build outputs, account state, dumps, raw logs, attachments and machine-specific deployment scripts are excluded by .gitignore. Obtain Microsoft, Qualcomm, ONNX Runtime and other dependencies from their official sources and review their licenses before redistribution.

The local build and deployment scripts document the actual device-specific procedure, but contain fixed local paths and partition/boot identifiers and are not a general-purpose installer. The retained original candidate is a deployment-time snapshot; it does not contain all later in-OS testing or changes.

Before publishing, review the exact Git changes for private paths, device identifiers, credentials and copyright or license restrictions. The owner's repository is private and accessible. The project has not chosen a source-code license; decide one before inviting reuse.

On 30 October, targeted scans of the selected text files found no obvious credential literals, private user paths or unique device identifiers. These checks are not proof that every item is suitable for sharing. The allowlist names the selected validation sources individually; future source files remain excluded until reviewed. Because the device-specific build and deployment scripts are excluded, the repository alone cannot rebuild or deploy the OS.
