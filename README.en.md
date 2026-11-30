# Ghost Control — Magic Ghost P4 Controller for Windows

[Русский](README.md) · [Download Windows installer](https://github.com/mapkee/ghost-control/releases/latest) · [Report a bug](https://github.com/mapkee/ghost-control/issues/new/choose)

Ghost Control is a small Windows companion for **Magic Ghost Model P4 Wireless Controller** and supported **DS4-compatible gamepads**. It translates controller input into a virtual **Xbox 360 / XInput** device through ViGEmBus.

![Ghost Control Windows gamepad utility with Xbox mode and independent stick deadzones](docs/app-window-cropped-cbdf8eac.png)

## My setup

<div align="center">

<img src="docs/ghost-control-in-use-ce207d5d.jpg" width="520" alt="Ghost Control running on a gaming PC beside a controller with a purple lightbar" />

<sub>My setup: Magic Ghost P4 and Ghost Control in action.</sub>

</div>

## Features

- Xbox 360 / XInput mapping for buttons, sticks and analog triggers.
- RGB lightbar presets and custom colors.
- Independent left/right stick deadzones and right-stick X/Y inversion.
- Master rumble strength, soft rumble, short motor test and continuous mode.
- Temporary rumble mute, battery status and low-battery notifications.
- Bluetooth / USB reconnection, startup and system tray.
- Light/dark themes and adjustable whole-window transparency. The application UI is in Russian.

## Install

Download **GhostControl-Setup.exe** from [Releases](https://github.com/mapkee/ghost-control/releases/latest). Setup creates shortcuts and startup registration. If ViGEmBus is missing, it verifies the bundled Nefarius driver signature and requests Windows UAC for installation.

Connect the controller, check inputs and enable Xbox mode. Stop other controller emulators such as DS4Windows or XOutput before using the bridge.

Requires Windows x64 and .NET Framework 4.x. The application and Setup are currently unsigned. ViGEmBus is an archived third-party dependency.

## Compatibility

Bluetooth input and virtual Xbox creation were verified on a Magic Ghost P4 presenting as `054C:09CC`. USB and `054C:05C4` are implemented but not tested across all hardware revisions. Lightbar and rumble support depend on the controller firmware.

The Fortnite R2 fallback is explicitly labeled: it produces trigger-based feedback when the active game does not send a motor command. It does not recreate native hit or environment effects. Continuous rumble overrides game feedback while enabled.

Gyroscope, mouse touchpad mapping, audio and firmware flashing are not supported. Ghost Control is not affiliated with Sony, Microsoft or Epic Games.

## Build and contribute

Run `build.ps1` to compile with the Windows .NET Framework compiler. Run `GhostControl.exe --self-test` for input, axis, motor-scaling and output CRC checks. Run `build-release.ps1` to build Setup.

[Open an issue](https://github.com/mapkee/ghost-control/issues/new/choose) with your controller model, connection type, expected behavior and reproduction steps. Review diagnostic files before posting: they contain a device path.

Third-party notices: [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
