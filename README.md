<div align="center">

  <img src="src/Mirrivo/Assets/logo.png" alt="MIRRO Logo" width="180" />

  # MIRRO

  **Aesthetic, Single-File Portable Android Screen Mirroring & PC Control**  
  *Ultra-low latency (sub-30ms), dual USB &amp; Wireless Wi-Fi modes, zero-dependency standalone executable.*

  [![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011%20(x64)-black?style=for-the-badge&logo=windows)](https://github.com)
  [![Framework](https://img.shields.io/badge/.NET-10.0%20WPF-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com)
  [![Engine](https://img.shields.io/badge/Engine-Scrcpy%205.0%20%2B%20ADB-0070F3?style=for-the-badge)](https://github.com/Genymobile/scrcpy)
  [![Design](https://img.shields.io/badge/Design-Apple%20Liquid%20Glass-0071E3?style=for-the-badge)](https://github.com/anmoldev06/MIRRIVO)
  [![License](https://img.shields.io/badge/License-MIT-10B981?style=for-the-badge)](LICENSE)

  <br />

  [**Download Latest Release**](https://github.com/anmoldev06/MIRRIVO/releases) • [**Features**](#-features) • [**Quick Start**](#-quick-start) • [**Controls**](#-controls--shortcuts) • [**Architecture**](#-architecture--tech-stack)

</div>

---

## ⚡ Overview

**MIRRO** is an ultra-modern, zero-installation desktop application built for developers, power users, and gamers who need seamless Android phone screen mirroring, independent Dual Ghost Display app launching, and full PC mouse/keyboard control over both **USB Cable** and **Wireless Wi-Fi (ADB)**.

Designed with **Apple Liquid Glass Light** aesthetics: crisp pearl surfaces (`#FFFFFF` / `#F0F0F5`), subtle 1px hairline borders (`#D8D8DF`), resolution-independent vector SVG icons, and Per-Monitor V2 DPI sharpness.

---

## ✨ Features

* **📦 Truly Single Portable Executable (`.exe`)**:
  * Self-contained single binary. No need to install .NET runtimes, Scrcpy, or ADB separately — everything is embedded and ready to run on any clean Windows machine.
* **🔄 In-App OTA Auto-Updates**:
  * One-click over-the-air updates directly from GitHub Releases.
  * Automatically checks for new versions, downloads progress in real time, and seamlessly restarts into the latest binary without losing configuration.
* **📶 Dual Connection Modes**:
  * **USB Cable Mode**: Instant plug-and-play auto-detection with real-time battery and hardware telemetry.
  * **One-Click Switch to Wireless Wi-Fi**: Start on cable, click *"Switch to Wi-Fi"*, and unplug the cable. MIRRO configures ADB TCP/IP and connects automatically.
  * **Android 11+ Wireless Pairing**: Pair and connect purely over Wi-Fi using the 6-digit pairing code without ever touching a USB cable.
* **⚡ Sub-30ms Low Latency Wi-Fi Mode**:
  * Special bufferbloat mitigation (`--video-buffer 0`, optimal 8 Mbps bitrate, hardware H.264 acceleration) ensures butter-smooth wireless response.
* **📊 Live Stream FPS & On-Screen Refresh Rate**:
  * Real-time stream FPS meter on the dashboard.
  * Live toggle to enable on-device screen refresh rate / FPS overlay directly on your phone's display.
* **📌 Live Real-Time "Always on Top" Toggle**:
  * Pin or unpin the active mirror window on-the-fly without restarting the stream using native Win32 window management.
* **🎯 Show Physical Touches**:
  * Instant Android OS-level white circular touch dot visualization.
* **🌙 Never Sleep / Battery Saver**:
  * **Never Sleep Mode**: Sets Android display timeout to ~68 years (`2,147,483,647 ms`) so the screen never sleeps during work.
  * **Screen-Off Mirroring**: Stream on PC while turning off the physical phone screen to prevent heating and save battery.
* **📥 Drag-and-Drop Installation & Transfer**:
  * Drag any `.apk` onto the MIRRO window to auto-install.
  * Drag any file to auto-transfer to `/sdcard/Download/`.
* **🎮 Quick Hardware Remote**:
  * One-click buttons for Back (⮌), Home (○), Recent Apps (□), Power (⏻), Volume Up/Down (+/-), and Screenshot (📷).

---

## 🚀 Quick Start

### 1. Download
Grab the latest portable executable or Windows installer from the [Releases](https://github.com/anmoldev06/MIRRIVO/releases) page:
* **`Mirro.exe`** (Self-Contained Portable — runs on any Windows 10/11 PC).
* **`MirroSetup.exe`** (Windows Installer with Desktop shortcut & Taskbar pin options).

### 2. Enable USB Debugging on Your Android Phone
1. Open **Settings > About Phone** and tap **Build Number** 7 times to enable Developer Options.
2. Open **Settings > Developer Options** and enable **USB Debugging**.
3. Plug your phone into your PC via USB cable and tap **"Always allow from this computer"** when prompted.

### 3. Run MIRRO
Double-click `Mirro.exe` (or install with `MirroSetup.exe`). Your phone will appear on the dashboard. Click **`▶ Start Mirroring`**!

---

## 📶 Wireless Connection Guide

### Option A: One-Click Wireless Switch (Easiest)
1. Connect your phone via USB cable once.
2. In MIRRO, click **`Switch to Wi-Fi`**.
3. MIRRO will fetch your phone's Wi-Fi IP, configure TCP mode on port 5555, and connect wirelessly.
4. **Unplug the USB cable** — your phone remains connected wirelessly!

### Option B: Direct Wireless Pairing (Android 11+)
1. Ensure both your PC and Phone are on the same Wi-Fi network.
2. On your phone: **Settings > Developer Options > Wireless Debugging (ON)**.
3. Tap **"Pair device with pairing code"**.
4. In MIRRO, open the **Wireless** tab, choose **"Pair with Code (Android 11+)"**, enter the IP, Port, and 6-digit Code, then click **Pair & Connect**.

---

## 🎮 Controls & Shortcuts

| Action | Mouse / Keyboard Shortcut |
| :--- | :--- |
| **Tap / Touch** | Left Click |
| **Back Button** | Right Click |
| **Home Button** | Middle Mouse Click / Home Key |
| **App Switcher** | Alt + Tab / Switch Button |
| **Scroll / Swipe** | Mouse Wheel / Click & Drag |
| **Text Input** | Type directly on PC Keyboard |
| **Screen Off** | Toggle in MIRRO UI / Hardware button |
| **Volume Up / Down** | Hardware Remote `＋` / `－` buttons |
| **Screenshot** | Hardware Remote `Screenshot` button |

---

## 🛠️ Architecture & Tech Stack

```
MIRRO/
├── src/
│   ├── Mirrivo/               # Main Desktop App (outputs Mirro.exe)
│   │   ├── Assets/            # Brand Logo, Icons, Images
│   │   ├── Converters/        # WPF XAML Data Converters
│   │   ├── Engine/            # Embedded Scrcpy v5.0.1 + ADB Binaries
│   │   ├── Models/            # DeviceItem, AppItem, StreamConfig, LogEntry
│   │   ├── Services/          # AdbService, MirrorService, AppIconService, UpdateService
│   │   ├── Styles/            # Apple Liquid Glass & Geist Theme Tokens
│   │   ├── ViewModels/        # MainViewModel (MVVM CommunityToolkit)
│   │   └── Views/             # MainWindow, FloatingMiniBar, UpdateDialog, WirelessConnectDialog
│   └── Mirrivo.Installer/     # Windows Setup Installer (outputs MirroSetup.exe)
├── agents.md                  # AI Agent Architecture Blueprint
└── README.md                  # Documentation
```

* **Frontend**: WPF (Windows Presentation Foundation) with custom Vercel Geist styling dictionary.
* **Runtime**: .NET 10.0 (C# 14).
* **Architecture Pattern**: MVVM with `CommunityToolkit.Mvvm`.
* **Streaming Engine**: Scrcpy 5.0 Core Protocol (H.264/H.265 hardware accelerated).
* **Bridge**: Android Debug Bridge (ADB) 1.0.41.
* **Single-File Bundling**: Self-contained single-file publish with native binary extraction.

---

## 💻 Building From Source

### Prerequisites
* [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
* Windows 10 (version 1809+) or Windows 11

### Build Steps
```bash
# Clone the repository
git clone https://github.com/anmoldev06/MIRRIVO.git
cd MIRRIVO

# Build the project
dotnet build src/Mirrivo/Mirrivo.csproj -c Release

# Publish single standalone portable executable
dotnet publish src/Mirrivo/Mirrivo.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o release
```

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
Embedded Scrcpy is licensed under the Apache License 2.0 by Genymobile.

---

<div align="center">
  <sub>Crafted with precision &amp; care. Powered by Scrcpy 5.0 and .NET 10.</sub>
</div>
