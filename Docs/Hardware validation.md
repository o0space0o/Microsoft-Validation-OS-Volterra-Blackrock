# Hardware validation

Previous installation, physical session on 28 October 2026. On 29 October the owner reformatted A:, so these results describe the earlier installation and do not establish the behavior of a future image. Practical guidance is in the [agent guide](Agent%20guide.md) and [compute guide](Compute%20guide.md).

| Area | Verified result | Remaining limit |
| --- | --- | --- |
| Boot and agent | Validation OS reached its local agent; the Windows boot entry remained present. | One successful boot is not recovery testing. |
| Ethernet | Adapter started, received IPv4 and resolved and reached a Microsoft host. | No throughput or interface-bound application test. |
| Wi-Fi | Secured association, DHCP and Wi-Fi-bound TCP connection succeeded. | DNS may have used Ethernet; HTTPS, WPA3 and sustained throughput were not tested. |
| TV audio | The owner heard a short tone through the Philips TV. | Sustained playback was not tested. |
| USB microphones | Speech from both USB microphones was captured and clearly heard on TV replay. | Short in-memory samples only. |
| Bluetooth headset | The MAJOR IV was re-associated with PairTool; the owner heard the A2DP tone and headset microphone replay. It reconnected after a headset power cycle and a repeat tone was heard. | Computer reboot and switching OS were not tested. PairTool status fields did not always agree with active endpoints. |
| Graphics | D3D11 hardware device and offscreen pixel readback succeeded. | Presentation acceleration and performance were not measured. |
| USB and storage | Devices started; a 1 MiB file was written, flushed, read and compared; NVMe health was queried. | Not a full filesystem, disk or all-port test. |
| Camera | Media Foundation received one sample and discarded it. | Image quality and sustained capture were not tested. |
| Sensors and firmware | Devices enumerated; thermal queries returned some implausible values and the power-meter WMI namespace was unavailable. | Functional sensor accuracy and firmware behavior remain unverified. |
| Compute and NPU | A four-value quantized ReLU model matched expected output with all optimized nodes assigned to QNN HTP. | A larger MobileNet run used QNN and CPU but failed its reference comparison: 863 of 1,000 values exceeded tolerance. General correctness and performance are unproven. |

In a subsequent session, after the owner reported pairing the MAJOR IV with another Windows installation, it was re-associated here at the owner's request. Both headset audio endpoints became active and the owner heard a tone. Headset microphone capture was not retested in that session.

In a later session, the owner requested another headset-only re-pair. The playback and microphone endpoints became active and the owner confirmed hearing a tone; microphone capture was not retested.

An empty connected-device problem list is not proof that every capability works.

## Current installation

The owner formatted A: and a newly rebuilt image was deployed on 30 October. Its offline checks passed, but it has not yet been physically booted or device-tested. The startup and sign-in confirmation below refers to the earlier image.

On 29 October, the owner's photograph confirmed the new installation reached the Validation OS command prompt, but startup stopped at a missing waitnetwork batch label before launching the agent. LF-only line endings reproduced the failure in a controlled CMD check; CRLF passed with unchanged commands. After the repair, the owner confirmed that startup opened Codex and a separate terminal automatically and ChatGPT sign-in succeeded. The apps and hardware still require physical checks on this installation. The original startup error did not identify a driver or network failure.
