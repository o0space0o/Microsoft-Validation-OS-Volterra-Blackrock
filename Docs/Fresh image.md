# Fresh image

## Current installation

An Arm64 Validation OS 10.0.26100.9549 image was deployed to A: on 29 October 2026. Offline checks covered its startup, agent, application files, 177 OEM driver INFs and the three app commands then included: Chromium, PUvniverse and Headset. Boot inventories and partition layout remained unchanged. These checks did not establish physical driver or application behavior.

The first boot reached the command prompt but stopped at a missing waitnetwork label. LF-only batch-file line endings reproduced the error; the CRLF repair passed simulated startup checks. The owner then confirmed that Codex and a separate terminal opened and ChatGPT sign-in succeeded. Current-installation hardware and application behavior remain to be checked with the owner.

The owner subsequently retired the desktop-shell attempt, PUvniverse and headset interfaces from the live project. Chromium, its --disable-accelerated-video-decode option, PairTool, audio and Bluetooth helpers, installed drivers and sign-in state remain. The retained 29 October image predates this cleanup and still contains the retired interfaces; it is not the current minimal project state.

## Fresh source build

The Windows-side source builder stages Chromium as the application command, alongside Codex, current guides, PairTool validation, audio and Bluetooth helpers, QNN test inputs, selected official packages and retained driver inputs. A 30 October source build completed and its initial offline inspection passed. Its documentation-updated copy was not completely inspected or deployed. The owner subsequently requested another full rebuild, which must be checked independently before deployment.

GenImage uses the recorded 29 feature packages directly; Image Builder is not invoked. An earlier regeneration stopped with DISM initialization error 87, whose cause is unknown; the later successful build does not establish its cause. The legacy prepared-image completion option is disabled. A fresh image starts with empty Codex sign-in state and no copied browser profile or Bluetooth association. Confirm its composition, destination and boot configuration before deployment.

The older deployment script is pinned to a specific historical candidate and partition. Do not use it for a revised image without a separate review of its safeguards and hashes. Preserve the current installation, sign-in state and other partitions. See [scripts](Scripts.md), [work plan](Work%20plan.md) and [hardware validation](Hardware%20validation.md) for procedures and limits.
