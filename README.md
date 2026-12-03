# SensaDS5Control

Dual-mode **Raspberry Pi Pico 2 W** wireless bridge firmware (`SensaBridge`) and **Windows / Avalonia Desktop Suite** engineered for the **Cosmic Byte Sensa (`PS5_JG11`)** and compatible DualSense controllers (`054C:0CE6`).

Use your controller through a standalone **Pico 2 W Bridge** (**DualSense `054C:0CE6`** or **Xbox 360 XInput `1209:DB05`**), **Direct USB Wired**, or **Direct PC Bluetooth** — all from one unified app.

---

## Download & Installation

Grab the latest Windows build or standalone firmware from **[GitHub Releases](https://github.com/Yamerooo-hd/SensaDS5Control/releases/latest)**:

- **`SensaDS5Control-Setup-win-x64.exe`** *(Recommended)* — Native Windows installer (installs to `Program Files\SensaDS5Control` with optional Start Menu and Desktop shortcuts).
- **`SensaDS5Control-Portable-win-x64.zip`** — Standalone portable build (includes single-file `SensaDS5Control.exe`, `README.md`, `LICENSE`, `CREDITS.md`).
- **`SensaDS5Control.exe`** — Single-file self-contained Windows x64 executable (used for direct launch & in-app self-updates).
- **`SensaBridge.uf2` & `flash_nuke.uf2`** — Standalone Raspberry Pi Pico 2 W (`RP2350`) firmware & flash reset images (also embedded offline inside `SensaDS5Control.exe`).

Releases are published automatically from the `release` branch in incremental versions (`v1.0` → `v1.1` → … → `v1.9` → `v2.0`).

---

## Connection Modes

Switch modes anytime from the sidebar dropdown (plus the **BT** button to jump directly to Windows Bluetooth Settings):

| Mode | How It Connects | Best For |
| :--- | :--- | :--- |
| **`Auto (All Links)`** | Automatically uses **Pico 2 W** on USB serial if plugged in; otherwise connects directly via **USB Wired** or **PC Bluetooth** (`054C:0CE6`). | Everyday plug-and-play across wired, PC BT, and Pico setups |
| **`Pico 2 W Bridge Only`** | Connects exclusively to the `SensaBridge` Pico 2 W dongle over USB CDC serial. | Dedicated dongle play with `0x36` audio-haptics & Xbox 360 mode |
| **`Direct: USB Wired`** | Connects straight to the controller over USB-C without a Pico 2 W. | Lowest-latency wired play, direct triggers/LEDs/rumble/tester |
| **`Direct: PC Bluetooth`** | Connects over your PC's built-in Bluetooth (`BTHENUM` `054C:0CE6` HID, auto-unlocking full `0x31` mode). | Dongle-free wireless PC play with live telemetry, LEDs & triggers |

> **Direct Modes vs. Pico 2 W Bridge:** USB Wired and PC Bluetooth direct modes support live controller visualization & circularity testing, battery telemetry, RGB Lightbar & Mic LED control, adaptive trigger presets, rumble test pulses, Touchpad/Gyro Mouse, and per-game profiles. Hardware **Xbox 360 XInput (`1209:DB05`) emulation**, **standalone flash persistence**, and **hardware USB `0x36` audio-haptic DSP** run on the Pico 2 W Bridge.

---

## Quick Start (Pico 2 W Wireless Bridge)

1. Install **SensaDS5Control** and open the **Firmware & Pico** tab in the left sidebar.
2. Click **Install / Update Bundled Firmware**:
   - **Blank Pico 2 W:** Hold the white `BOOTSEL` button while plugging the Pico into USB (`RP2350` drive appears) — the app flashes the embedded `SensaBridge.uf2` offline.
   - **Pico Already Running SensaBridge:** The app reboots your Pico into `BOOTSEL` automatically and flashes the update while preserving your Bluetooth bonds and flash settings.
3. Pair your controller (first-time setup or after Reset/Nuke):
   - Hold **Share (Create) + PS** on your Cosmic Byte Sensa for ~3 seconds until the lightbar double-blinks.
   - Click **Start Pairing Scan (45s)** in the app (or tap the Pico's `BOOTSEL` button **3×**).
4. **Play completely standalone:** Once paired and configured, your USB identity, polling rate, DSP tuning, adaptive trigger preset, RGB LED, deadzones, and Bluetooth link key live in CRC32-protected Pico flash. The desktop app does not need to stay open while gaming unless you want Touchpad/Gyro Mouse, per-game profile auto-switching, or Windows mic-mute sync.

### Physical Pico `BOOTSEL` Button Controls

Even without opening the desktop app, the physical `BOOTSEL` button on the Pico 2 W works as a multi-function hardware control:

| Action | Function |
| :--- | :--- |
| **1× Tap** | Connect / Disconnect controller |
| **2× Tap** | Toggle **DualSense (`054C:0CE6`) ↔ Xbox 360 XInput (`1209:DB05`)**, save to flash & reboot |
| **3× Tap** | Start 45s Bluetooth Pairing Scan |
| **4× Tap** | Forget all paired controller bonds & start fresh pairing |
| **Hold 2s** | Reboot into USB `RP2350` `BOOTSEL` firmware flash mode |

> **Smart Idle LED:** When no controller is connected or actively pairing, the Pico onboard LED blinks for 12 seconds and turns off automatically. Press **PS** on a paired controller or tap `BOOTSEL` anytime to reconnect.

---

## Control Center Workspace

| Tab | What's Inside |
| :--- | :--- |
| **Overview** | Live interactive SVG DualSense / Xbox 360 controller telemetry, latest GitHub release badge, **USB Host Identity** switcher (`DualSense 054C:0CE6` ↔ `Xbox 360 XInput 1209:DB05`), **Universal USB Report Rate** (`250 Hz` / `500 Hz` / `1000 Hz`), active profile summary, and quick jumps. |
| **Sticks & Motion** | Stick response curves (**Linear (Standard 1:1)**, **Precision (Fine Center)**, **Aggressive (Fast Ramp)**), inner radial deadzone (`0–25%`), outer deadzone (`0–15%`), anti-deadzone (`0–20%`), **Touchpad Mouse** (with tap-to-click), and **Gyro Mouse** (`Hold L2 to Aim`, `Hold L1 to Aim`, `Always Active`, Invert Y). |
| **Profiles & System** | Save, load, and delete controller profiles (`Default` + custom profiles), **Auto-Switch by active game `.exe`**, idle auto-sleep timer (`Off`, `5`, `10`, `15`, `30 Minutes`), **Start with Windows**, and **Minimize to System Tray** (single-instance relaunch restores cleanly from tray or taskbar). |
| **Controller Tester** | Real-time stick XY dots, **16-sector Stick Circularity & Error % Test** for Left & Right sticks, L2/R2 analog travel bars, IMU gyro/accelerometer values, touchpad finger tracking, and active button readout. |
| **Haptics & Audio** | Wireless `0x36` audio-haptic waveform gain (`25–255%`), controller speaker volume (`0–100%`) + preamp boost (`1–7`), speaker chime test, Windows Sound Settings shortcut, and actuator function testers (`0x36` waveforms, `0x31` rumble, and Impulse Triggers). |
| **Adaptive Triggers** | Independent `L2` and `R2` DualSense trigger presets (**Follow Game (Auto)**, **Off**, **Continuous Resistance**, **Section / Gun Breakpoint**, **Weapon (Gun Snap)**, **Vibration (Rapid Fire)**, **Bow (Progressive Tension)**) plus Xbox-style `0x26` **Impulse Triggers** (`Off`, `Always`, `Only While Trigger Pulled`). |
| **Lighting, Theme & Mic** | RGB Lightbar color + auto/override mode, Player LEDs, 4 live UI themes (**Midnight Cobalt**, **Xbox Emerald**, **Cosmic Crimson**, **DualSense Frost**), bidirectional **Windows Mic Mute** sync, and Mic LED mode (`Off`, `Solid`, `Pulse`). |
| **Firmware & Pico** | Bundled offline `SensaBridge.uf2` flasher, Bluetooth pairing scan & bond reset, and offline 2-step **`flash_nuke.uf2` (Nuke Pico Flash)** factory reset. |
| **Dev Console** *(on `main` only)* | Hidden unless enabled via **Enable Developer Console & Diagnostics (`Ctrl+Shift+D`)** under **Firmware & Pico**. Provides raw Pico serial CLI (`status`, `dbg`, `getcfg`), live input diff monitor, and dev GitHub artifact updater. |

---

## Branches

| Branch | Purpose |
| :--- | :--- |
| **`main`** | Active development branch — includes everything in `release` plus the hidden **Dev Console** (`Ctrl+Shift+D`) for raw Pico CLI diagnostics and developer tooling. |
| **`release`** | Clean end-user branch — omits Developer Console & dev toggles, exposes an **Update from Latest Release** button directly in **Firmware & Pico**, and automatically publishes versioned Windows & firmware releases (`v1.0`, `v1.1`, …, `v2.0`) to [GitHub Releases](https://github.com/Yamerooo-hd/SensaDS5Control/releases). |

---

## Building from Source (CI & Local)

Automated builds run on GitHub Actions via [`.github/workflows/build-suite.yml`](.github/workflows/build-suite.yml):
1. **`build-firmware`** (`ubuntu-latest`): Fetches `pico-sdk 2.3.0`, `TinyUSB`, `Opus v1.5.2`, and `Arm GNU Toolchain 15.2.rel1`, and compiles `SensaBridge.uf2` + `flash_nuke.uf2` for `pico2_w`.
2. **`build-windows`** (`windows-latest`): Embeds the freshly built `.uf2` images into `app/SensaDS5Control.App/BundledFirmware/`, publishes a self-contained single-file `win-x64` binary with `.NET 8`, builds `SensaDS5Control-Portable-win-x64.zip`, and compiles `SensaDS5Control-Setup-win-x64.exe` with Inno Setup 6.
3. **`publish-release`** (`release` branch only): Increments `vX.Y` (`v1.0` → `v1.1` → … → `v1.9` → `v2.0`) and attaches all Windows & Pico 2 W assets to GitHub Releases.

To build the desktop app locally (requires **.NET 8 SDK** on Windows):
```powershell
dotnet build app/SensaDS5Control.sln -c Release
```
*(Note: `BundledFirmware/` expects `SensaBridge.uf2`, `flash_nuke.uf2`, and `fw_version.txt` from a firmware build or release download when packaging the embedded `.uf2` resources.)*

---

## Repository Layout

- `firmware/` — Raspberry Pi Pico 2 W (`RP2350`) C++20 firmware (`SensaBridge.uf2`) + SRAM flash eraser (`flash_nuke.uf2`)
- `app/` — Cross-platform **C# / .NET 8 + Avalonia UI 11** desktop suite (`SensaDS5Control.Core`, `SensaDS5Control.Platform.Windows`, `SensaDS5Control.App`)
- `packaging/windows/` — Inno Setup installer script (`SensaDS5Control.iss`) generating `SensaDS5Control-Setup-win-x64.exe`
- `.github/workflows/` — Automated firmware + Windows + Release CI workflow (`build-suite.yml`)
- `CREDITS.md` — Third-party attributions & licensing notes
- `LICENSE` — GNU Affero General Public License v3.0 (`AGPL-3.0`)
