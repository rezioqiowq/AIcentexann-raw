# Alfa Centauri CBT Client: Technical Analysis & Reconstruction

A reverse-engineering and structural breakdown of the **SMA Alfa Centauri Computer Based Test (CBT)** desktop application, compiled using **Avalonia UI (.NET 10)**. This repository documents the internal architecture, security restrictions, lockdown mechanisms, and custom installer pipeline extracted from the application binaries.

---

## 🔍 Architecture & Decompilation Overview

The application consists of two primary modules recovered from the binary distribution: a standalone C# installer (`CBT.Setup`) and the core Avalonia client (`CBT.Client`).

### 1. Client Lockdown & Anti-Cheat Mechanism (`MainWindow.xaml.cs`)

The core application enforces strict kiosk and anti-cheat behaviors by hooking directly into the window lifecycle and OS events:

* **Forced Fullscreen & Topmost:** Dynamically overrides window decorations (`WindowDecorations.None`), toggles `Topmost = true`, and locks window dimensions to prevent resizing or background minimization.
* **Platform-Specific Kiosk Integration:** Utilizes platform APIs (`OperatingSystem.IsMacOS()` and Windows-specific hooks) to handle edge cases like macOS spaces/kiosk entry (`MacKiosk`) and multi-monitor geometry enforcement (`Screens.ScreenFromWindow`).
* **Focus-Loss Interception (`OnDeactivated`):** Monitors application focus state. If the window loses focus (e.g., via `Alt+Tab` or shell shortcuts) while `IsLocked` is active, a background timer instantly forces `Activate()` back to the foreground unless an authorized modal (such as an exit dialog or Wi-Fi settings panel) is open.
* **Graceful Exit Control:** Intercepts close requests (`WindowClosingEventArgs`), canceling shutdowns (`e.Cancel = true`) during active exams until the `MainViewModel` signals authorization (`_allowClose = true`).

### 2. Application Bootstrapping & Theme Engine (`App.xaml.cs`)

* **Compiled XAML (`XamlIl`):** Leverages modern Avalonia compiled bindings and XAML-IL compilation trampolines for optimized UI rendering performance.
* **Global Exception Handling:** Wires into `DispatcherUIThread.UnhandledException` to safely catch unlogged faults, route them through `CrashLog`, and prevent abrupt crashes during exams.
* **Theme Enforcement:** Forces a static Light Theme variant with custom accent and region color palettes (`ColorPaletteResources`), overriding system-level dark mode preferences to maintain a consistent test environment UI.

### 3. Standalone Installer & Payload Extractor (`CBT.Setup`)

The installer is structured as a zero-dependency, single-file executable designed to deploy the client package silently or interactively:

* **Embedded Payload Extraction:** Reads an embedded `payload.zip` resource stream directly from the assembly manifest, safely extracting contents while validating path traversal defenses.
* **Process Termination Guard (`CloseRunningApp`):** Scans active processes matching the target executable name, resolves their paths via `ProcessModule`, and forcefully terminates running instances (`item.Kill(entireProcessTree: true)`) before file replacement.
* **Registry & Shortcut Integration:** Registers uninstallation keys under `HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\` with disabled repair/modify flags, and provisions shell links (`.lnk`) via `WScript.Shell`.
* **Self-Deleting Cleanup Routine:** Employs an asynchronous background command script (`cmd.exe` paired with `ping.exe` delay loops) to cleanly wipe its own installer binary and temporary directories post-execution.
* **Privilege Profile:** Configured via an `app.manifest` requesting `asInvoker`, allowing non-administrator user-space deployment (`C:\AlfaCentauri` + `HKCU`) to support unprivileged auto-updates.

---

## 🛠️ Technical Stack & Dependencies

* **Runtime:** .NET 10 (`net10.0-windows7.0`, x64)
* **UI Framework:** Avalonia UI (v12 architecture, Compiled Bindings)
* **Key Namespaces:** `Avalonia.Controls.ApplicationLifetimes`, `System.IO.Compression`, `Microsoft.Win32.Registry`, `System.Text.Json`

---

*This documentation is maintained for analytical, educational, and interoperability study purposes.*
<img width="735" height="706" alt="image" src="https://github.com/user-attachments/assets/1a8357a0-deb2-4890-828f-3e662e516a00" />
