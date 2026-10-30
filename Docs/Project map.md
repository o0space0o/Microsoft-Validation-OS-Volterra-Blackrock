# Project map

Windows source note: this guide describes the live Validation OS project and its current direction. The retained image and older Windows-side launchers and scripts predate the retirement and preview changes; the pinned candidate is not a minimal image. A future image and deployment require a separate review and verification.

This is a linked navigation graph, not a trained neural network or semantic index.

```mermaid
flowchart TD
    Device[Windows Dev Kit 2023] --> Boot[Boot and image]
    Device --> Network[Ethernet and Wi-Fi]
    Device --> Bluetooth[Bluetooth headset]
    Device --> Audio[TV and microphones]
    Device --> Platform[Graphics, USB, storage, camera and sensors]
    Device --> Compute[CPU and NPU]
    Device --> Video[Discord incoming video]
    Device --> Agent[Online agent]
    Agent --> Guide[Agent guide]
    Agent --> Video
    Boot --> Image[Current disk-based installation]
    Image --> Scripts[Startup and application commands]
    Scripts --> Plan
    Network --> Tests[Network and media]
    Bluetooth --> Pair[Agent guide]
    Audio --> Tests
    Platform --> Tests
    Compute --> Npu[Compute guide]
    Tests --> Matrix[Hardware validation]
    Pair --> Matrix
    Npu --> Matrix
    Video --> Plan
    Matrix --> Plan[Work plan]
```

- [Agent guide](Agent%20guide.md) and [device guide](Device%20guide.md) describe operation, PairTool, hardware and online research.
- [Cloud workspace](Cloud%20workspace.md) records the private repository, published cloud environment and untested device connection.
- [Hardware validation](Hardware%20validation.md) summarizes tests of the previous installation and their limitations; the owner subsequently reformatted A:.
- [Discord incoming video](Discord%20video.md) records the successful group-video check and remaining limitations.
- [Compute guide](Compute%20guide.md) explains the QNN path and its known accuracy limitation.
- [Fresh image](Fresh%20image.md) describes the current image's composition, completed deployment and offline checks; the [hardware validation](Hardware%20validation.md) and [work plan](Work%20plan.md) record the successful startup and remaining physical checks.
- [Scripts](Scripts.md) and the [agent guide](Agent%20guide.md) explain the installed [Chromium](../Commands/Chromium.cmd) command, their shared terminal environment and checks. Use [first boot](First%20boot.md) for the CRLF startup repair, CMD command-resolution check and sign-ins.
- [Cleanup](Cleanup.md), [repository preparation](Repository%20preparation.md) and [work plan](Work%20plan.md) describe maintenance and next physical checks.
