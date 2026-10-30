# Device guide

The target is Microsoft Windows Dev Kit 2023, also known as Volterra or Blackrock. It uses an Arm64 Snapdragon 8cx Gen 3 platform with Qualcomm graphics, compute DSP and FastRPC, Qualcomm WCN685x Wi-Fi and Bluetooth, Kioxia NVMe storage and a Surface Ethernet adapter. Actual devices and driver versions should be inspected on the target before servicing.

The Validation OS composition includes USB, inbox drivers, apps, Wi-Fi, Bluetooth, audio, multimedia, graphics, camera, sensors, power and filesystems. The resolved package base names used for the fresh candidate are in [feature packages](../Config/Feature%20packages.txt). Image Builder resolves required package variants and supports including device drivers, software and a startup command. See Microsoft's [customization guide](https://learn.microsoft.com/en-us/windows-hardware/manufacture/desktop/validation-os-customize?view=windows-11) and [feature packages](https://learn.microsoft.com/en-us/windows-hardware/manufacture/desktop/validation-os-feature-packages?view=windows-11).

TV audio, Bluetooth headset audio and microphone, Ethernet and Wi-Fi are known to work within the scope described in [hardware validation](Hardware%20validation.md). Sensor readings and general NPU model correctness need further work. Use signed drivers appropriate to the device and image; do not infer that an enumerated device or a completed model execution proves correct operation.

PairTool is already installed in the OS. The [agent guide](Agent%20guide.md) describes its location and safe inspection commands.