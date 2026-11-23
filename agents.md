# AGENTS.md — MIRRIVO Architecture & Development Guide

Welcome to the **MIRRIVO** repository. This document serves as the primary system blueprint and development handbook for AI agents and human contributors working on this codebase.

---

## 📌 Project Overview

**MIRRIVO** is an ultra-modern, low-latency (<30ms) Android screen control, mirroring, and multi-display desktop application for **Windows 10 and 11 (x64)**.

* **Framework:** .NET 10.0 (WPF, C# 13)
* **Architecture:** MVVM using `CommunityToolkit.Mvvm`
* **Core Engines:** `scrcpy` (v5.0+) and Android Debug Bridge (`adb`)
* **Design System:** Apple Liquid Glass Light Theme & Vercel Geist Typography
* **Target Platforms:** Windows 10 (1809+) & Windows 11 (x64)

---

## 🗂️ Solution & Repository Structure

```
MIRRIVO/
├── Mirrivo.slnx                  # Modern Visual Studio solution file
├── README.md                     # Public documentation and feature showcase
├── agents.md                     # AI Agent blueprint & architecture reference
├── LICENSE                       # MIT License
│
├── src/
│   ├── Mirrivo/                  # Main Desktop Application Project
│   │   ├── Assets/               # Icons, logos, and visual assets (app.ico, app_icon.png)
│   │   ├── Converters/           # WPF Value Converters (BoolToVisibility, HexToBrush, etc.)
│   │   ├── Engine/               # Bundled binaries (adb.exe, scrcpy.exe, DLLs, scrcpy-server)
│   │   ├── Models/               # Data models (DeviceItem, AppItem, StreamConfig, LogEntry)
│   │   ├── Services/             # Core backend and OS integration services:
│   │   │   ├── AdbService.cs     # ADB process wrapper, telemetry, hardware toggles, keyguard
│   │   │   ├── MirrorService.cs  # Scrcpy process lifecycle, Dual Display, live FPS, TopMost
│   │   │   ├── AppIconService.cs # Parallel APK icon streamer & PNG disk cache
│   │   │   ├── EngineService.cs  # Local and embedded Scrcpy/ADB runtime locator
│   │   │   ├── StorageService.cs # WebDAV virtual drive mounter & MTP fallback
│   │   │   └── UpdateService.cs  # In-app GitHub Release OTA updater
│   │   ├── Styles/               # XAML themes (GeistTheme.xaml, Apple Liquid Glass components)
│   │   ├── ViewModels/           # MainViewModel.cs (Commands, reactive state, polling)
│   │   ├── Views/                # MainWindow.xaml, FloatingMiniBar.xaml
│   │   ├── app.manifest          # PerMonitorV2 DPI awareness & Windows compatibility
│   │   └── Mirrivo.csproj
│   │
│   └── Mirrivo.Installer/        # Standalone Setup Installer Project
│       ├── Assets/               # App icons and graphics
│       ├── InstallManager.cs     # Extraction engine, shortcut creation, taskbar pin, registry
│       ├── MainWindow.xaml       # Apple-style interactive setup wizard (Desktop, Taskbar, Start)
│       ├── MainWindow.xaml.cs    # Multi-step installation & uninstallation logic
│       ├── app.manifest          # asInvoker execution level for zero-UAC installation
│       └── Mirrivo.Installer.csproj
│
└── release/                      # Distributable release builds (ignored in git)
    ├── Mirrivo.exe               # Standalone self-contained portable executable (~177 MB)
    ├── MirrivoSetup.exe          # Official Windows setup installer (~232 MB)
    └── Mirrivo-v1.0.3-win-x64.zip# Standalone distribution zip archive (~81 MB)
```

---

## ⚙️ Core Subsystems & Technical Details

### 1. Dual / Ghost Independent Virtual Display (`MirrorService.cs`)
* **Capability:** Launches any Android application into an independent, secondary virtual display window directly on PC without touching or interrupting the phone's physical screen.
* **Scrcpy Flags Used:**
  * `--new-display=1080x2160/400`: Creates a virtual display with specified resolution and density.
  * `--no-vd-system-decorations`: Removes default Android navigation bars for a clean window.
  * `--display-ime-policy=hide`: Hides the on-screen soft keyboard on the phone when typing from PC.
  * `--no-mouse-hover`: Fixes left-click touch registration quirks on Samsung One UI and Android 14+.
  * `--legacy-paste`: Injects PC clipboard text as a sequence of key events on `Ctrl+V`, bypassing Android's sandboxed `ClipboardManager`.
  * `--stay-awake`: Keeps the Android device awake while the session is active.

### 2. Lockscreen & Wakefulness Management (`AdbService.cs`)
* **Android Security Trap:** When a phone is sleeping (`mWakefulness=Dozing/Asleep`) or locked (`showing=true`), Android's `InputDispatcher` drops all input events targeting secondary displays (`FocusedWindows: <none>`).
* **Auto-Wake Sequence:**
  * Before launching any app in Dual Display, Mirrivo runs:
    ```bash
    adb shell "input keyevent KEYCODE_WAKEUP && wm dismiss-keyguard && input keyevent 82"
    ```
  * If the device uses a non-secure swipe lock, it is bypassed within 200ms.
  * If the device uses a secure PIN/fingerprint lock, Mirrivo displays a prominent warning banner:
    > *Phone Screen is Locked: Tap fingerprint or enter PIN on phone to enable PC control.*
  * A background poller watches `dumpsys window policy | grep showing=`; as soon as the user touches the fingerprint sensor, input focus is granted instantly.

### 3. Apple Liquid Glass UI & Vector Paths (`MainWindow.xaml`)
* **Vector Icons:** Standard Windows emojis (`🖥️`, `📱`) look distorted and pixelated under Segoe UI Emoji. All UI elements use resolution-independent vector SVG `<Path>` geometry.
* **Apple Segmented Pill:** Symmetrical 50/50 dual button container (`[ 🖥️ PC │ 📱 Phone ]`) with a 1px hairline divider (`#00000018`), high-contrast Apple Blue (`#0071E3`), and smooth pressed transitions.
* **Per-Monitor V2 DPI Awareness:** Handled in `app.manifest` so Windows DWM never blurs windows on 125%, 150%, or 175% high-DPI laptop displays.

### 4. Setup Installer (`Mirrivo.Installer`)
* **Zero-UAC User Install:** Installs to `%LocalAppData%\Programs\Mirrivo` by default (standard for VS Code, Discord, Telegram).
* **Options Supported:**
  * Desktop shortcut (`WScript.Shell` COM script).
  * Windows Taskbar pinning (`Shell.Application` pin verb and Quick Launch user pinned directory).
  * Start Menu program group.
  * Windows Registry Uninstaller registration (`HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\Mirrivo`).
  * Built-in uninstaller mode (`MirrivoSetup.exe --uninstall`).

---

## 🛠️ Build & Release Workflows

### Prerequisites
* Windows 10/11 x64
* .NET 10.0 SDK (`dotnet --version`)
* GitHub CLI (`gh`) for release uploads

### 1. Build Main Application (Debug)
```powershell
dotnet build src/Mirrivo/Mirrivo.csproj -c Debug
```

### 2. Publish Standalone Portable Executable (Release)
```powershell
dotnet publish src/Mirrivo/Mirrivo.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o release/publish

# Copy single executable
Copy-Item "release/publish/Mirrivo.exe" "release/Mirrivo.exe" -Force

# Create portable distribution zip
Compress-Archive -Path "release/publish/*" -DestinationPath "release/Mirrivo-v1.0.3-win-x64.zip" -Force
```

### 3. Build & Publish Standalone Installer (Release)
```powershell
# Stage payload zip
Compress-Archive -Path "release/publish/*" -DestinationPath "release/payload.zip" -Force

# Publish installer
dotnet publish src/Mirrivo.Installer/Mirrivo.Installer.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o release/setup_publish

# Copy installer executable
Copy-Item "release/setup_publish/Mirrivo.Installer.exe" "release/MirrivoSetup.exe" -Force

# Clean temporary build folders
Remove-Item -Path "release/setup_publish", "release/payload.zip" -Recurse -Force -ErrorAction SilentlyContinue
```

### 4. GitHub Release Update
```powershell
gh release upload v1.0.3 "release/Mirrivo.exe" "release/MirrivoSetup.exe" "release/Mirrivo-v1.0.3-win-x64.zip" --clobber
```

---

## 📋 Rules for AI Agents

1. **Never Block the UI Thread:** Every ADB command, scrcpy launch, file operation, and icon fetch must execute asynchronously (`async Task`, `Task.Run`).
2. **Process Cleanup is Mandatory:** Always handle process termination in `OnExit` and when stopping sessions. Avoid orphaned `scrcpy.exe` or `adb.exe` processes.
3. **Preserve Apple Liquid Glass Aesthetics:**
   - Use `#FFFFFF` for primary cards, `#FAFAFC` for page backgrounds, `#0071E3` for primary accents, `#E5E5EA` for hairline borders.
   - Standard corner radii: `CornerRadius="16"` for dialogs/cards, `10` or `12` for inner containers, `8` for buttons.
   - Use vector paths over font emojis for consistent rendering across Windows versions.
4. **Clean Release Artifacts:** Never commit compiled binaries (`.exe`, `.dll`, `.zip`, `.pdb`) to Git. Keep `release/` local and publish assets via GitHub Releases.
