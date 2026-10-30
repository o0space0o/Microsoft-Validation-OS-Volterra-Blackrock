# Fresh image

On 30 October 2026, after the owner formatted A:, the rebuilt image was applied and checked offline. It still requires a physical boot, fresh sign-in and hardware tests. The console performance helpers were added afterward and are not part of the already-built WIM; the current project and later builds carry them. See the [performance guide](Performance%20guide.md).

## Previous installation

An Arm64 Validation OS 10.0.26100.9549 image was deployed to A: on 29 October 2026. Offline checks covered its startup, agent, application files, 177 OEM driver INFs and the three app commands then included: Chromium, PUvniverse and Headset. Boot inventories and partition layout remained unchanged. These checks did not establish physical driver or application behavior.

The first boot reached the command prompt but stopped at a missing waitnetwork label. LF-only batch-file line endings reproduced the error; the CRLF repair passed simulated startup checks. The owner then confirmed that Codex and a separate terminal opened and ChatGPT sign-in succeeded. Hardware and application behavior of the new installation remain to be checked with the owner.

The owner subsequently retired the desktop-shell attempt, PUvniverse and headset interfaces from that live project; Chromium, PairTool and audio and Bluetooth support were retained. The 29 October image predates that cleanup and still contains the retired interfaces.

## Fresh source build

The new image was built from the retained source and applied after offline inspection. It stages Chromium and its video-decoding option, Codex, current guides, PairTool, audio and Bluetooth helpers, QNN test inputs, selected official packages and retained driver inputs. Physical boot, apps, hardware and the cloud-device connection remain untested.

The source builder now also stages the Performance command and its three local helper executables for a future build. Any new candidate must be built, inspected and reviewed separately; the already-built WIM has not changed.

GenImage used the recorded 29 feature packages directly; Image Builder was not invoked. An earlier regeneration stopped with DISM initialization error 87, whose cause remains unknown. The applied image starts with empty Codex sign-in state and no copied browser profile or Bluetooth association. Fresh sign-ins and any requested headset association must be established with the owner.

The older deployment script is pinned to a specific historical candidate and partition. Do not use it for a revised image without a separate review of its safeguards and hashes. Preserve the new installation, sign-in state and other partitions. See [scripts](Scripts.md), [work plan](Work%20plan.md) and [hardware validation](Hardware%20validation.md) for procedures and limits.
