#### Alfa Centauri CBT Client: Technical Analysis & Reconstruction

A reverse-engineering and structural breakdown of the **SMA Alfa Centauri Computer Based Test (CBT)** desktop application (v1.0.8), compiled using **Avalonia UI (.NET 10)**. This repository documents the internal architecture, security restrictions, process enforcement mechanisms, and custom single-file installer pipeline recovered from the application binaries. 

#### 🔍 Architecture & Decompilation Overview

Static analysis and IL decompilation reveal three primary modules within the distribution: a standalone single-file C# installer (CBT.Setup), the core Avalonia desktop client (CBT.Client), and a shared contracts/security library (CBT.Shared). 

#### 1. Client Lockdown & Anti-Cheat Mechanism (MainWindow.cs & LockdownService.cs)

The core application enforces strict kiosk and anti-cheat behaviors by hooking directly into the window lifecycle and OS events: 

* **Forced Fullscreen & Topmost:** Dynamically overrides window decorations (WindowDecorations.None), toggles Topmost = true, and locks window dimensions to prevent resizing or background minimization.
* **Platform-Specific Kiosk Integration:** Utilizes platform APIs (OperatingSystem.IsMacOS() and Windows-specific hooks) to handle edge cases like macOS spaces/kiosk entry (MacKiosk) and multi-monitor geometry enforcement (Screens.ScreenFromWindow).
* **Focus-Loss Interception (OnDeactivated):** Monitors application focus state. If the window loses focus (e.g., via Alt+Tab or shell shortcuts) while IsLocked is active, a background timer instantly forces Activate() back to the foreground unless an authorized modal (such as an exit dialog or in-app WifiPanel) is open.
* **Graceful Exit Control:** Intercepts close requests (WindowClosingEventArgs), canceling shutdowns (e.Cancel = true) during active exams until the MainViewModel signals authorization (_allowClose = true).

#### 2. Process Enforcement & Clipboard Guard (ProcessCleaner.cs & ClipboardGuard.cs)

* **Session Process Enumeration (FindUserApps):** Queries active OS processes within the current user's SessionId, resolving parent-child relationships via native Win32/NT APIs (NtQueryInformationProcess, OpenProcess) to exclude its own process tree (Ancestors) and critical Windows shell components (explorer, dwm, csrss, msedgewebview2, and accessibility utilities).
* **Graceful-to-Forceful Termination (CloseAllAsync):** Sends standard close signals (CloseMainWindow()) to unauthorized foreground windows and configured background targets (remote desktop and screen-recording tools), escalating to Kill(entireProcessTree: true) if processes remain active past the grace period.
* **Clipboard Isolation:** Continuously sanitizes clipboard buffers during locked sessions to prevent external data transfer.

#### 3. Application Bootstrapping & Theme Engine (App.cs)

* **Compiled XAML (XamlIl):** Leverages modern Avalonia compiled bindings and XAML-IL compilation trampolines for optimized UI rendering performance.
* **Global Exception Handling:** Wires into DispatcherUIThread.UnhandledException to safely catch unlogged faults, route them through CrashLog, and prevent abrupt crashes during exams.
* **Theme Enforcement:** Forces a static Light Theme variant with custom accent and region color palettes (ColorPaletteResources), overriding system-level dark mode preferences to maintain a consistent test environment UI.

#### 4. Telemetry, Shared Contracts & Offline Exit (CBT.Shared)

* **Heartbeat & Violation Reporting:** Polls the backend API on a configurable interval (HeartbeatSeconds) via ApiClient, transmitting session status and violation events (ClientEventRequest, ViolationLogDto) while listening for remote termination commands (ForcedExitRequest).
* **Offline Proctor Verification (OfflineExitVerifier):** Validates cryptographic/offline exit credentials when a proctor closes the client without an active server connection.

#### 5. Standalone Installer & Payload Extractor (CBT.Setup)

The installer is packaged as a .NET single-file self-extracting bundle designed to deploy the client package silently or interactively: 

* **Embedded Payload Extraction:** Reads an embedded payload archive stream directly from the assembly bundle, extracting the client binaries (CBT.Client.dll, CBT.Shared.dll, and Avalonia dependencies) while validating path traversal defenses.
* **Process Termination Guard (CloseRunningApp):** Scans active processes matching the target executable name, resolves their paths via ProcessModule, and forcefully terminates running instances (item.Kill(entireProcessTree: true)) before file replacement.
* **Registry & Shortcut Integration:** Registers uninstallation keys under HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ with disabled repair/modify flags, and provisions shell links (.lnk) via WScript.Shell.
* **Self-Deleting Cleanup Routine:** Employs an asynchronous background command script (cmd.exe paired with ping.exe delay loops) to cleanly wipe its own installer binary and temporary directories post-execution.
* **Privilege Profile:** Configured via an app.manifest requesting asInvoker, allowing non-administrator user-space deployment and unprivileged auto-updates (AppUpdater).

#### ⚙️ Configuration Schema (appsettings.json)

Runtime behavior is governed by a local JSON configuration file bundled with the client: 

json

{
  "ServerUrl": "http://<REDACTED_HOST>:5242",
  "LockdownEnabled": true,
  "HeartbeatSeconds": 5,
  "BlockedProcesses": [
    "AnyDesk",
    "TeamViewer",
    "rustdesk",
    "obs64",
    "obs32"
  ]
}

Use code with caution.

Copy code text to clipboard.

#### 🛠️ Technical Stack & Dependencies

* **Runtime:** .NET 10 (net10.0-windows7.0, x64)
* **UI Framework:** Avalonia UI (Compiled Bindings, Avalonia.Controls.WebView / Edge WebView2)
* **Architecture:** MVVM (CommunityToolkit.Mvvm)
* **Key Namespaces:** Avalonia.Controls.ApplicationLifetimes, System.IO.Compression, Microsoft.Win32.Registry, System.Text.Json, System.Runtime.InteropServices
* **Analysis Tooling:** Detect It Easy (DIE), ILSpy, Visual Studio Code

*This documentation is maintained strictly for analytical, educational, and interoperability study purposes. No proprietary binaries or copyrighted source files are distributed in this repository.*
<img width="735" height="706" alt="image" src="https://github.com/user-attachments/assets/1a8357a0-deb2-4890-828f-3e662e516a00" />
