Ah, you want the GitHub repository description translated into English! Here is the English version of the `README.md` description for your project:

---

# Alfa Centauri CBT Client & Setup

A desktop-based Computer Based Test (CBT) application built using **Avalonia UI (.NET 10)** featuring strict exam security (**lockdown mode**), tailored specifically for the SMA Alfa Centauri school environment.

## 🚀 Key Features

* **🔒 Exam Lockdown Mode:** Prevents students from exiting the application, blocks window resizing, forces Fullscreen mode, and keeps the window always on top (`Topmost`).
* **🛡️ Focus-Loss Prevention (Anti-Cheat):** Automatically detects if the application loses focus (such as attempts to `Alt+Tab` or open other apps) and immediately forces the focus back to the exam window.
* **🍏 Cross-Platform Support:** Fully compatible with Windows and macOS (including dedicated Mac kiosk mode handling).
* **📦 Standalone Setup & Installer:** Includes a custom C# setup program that handles compressed payload extraction, Desktop/Start Menu shortcut creation, and Windows Registry registration.
* **🔄 Safe Management:** Runs without requiring Administrator privileges (`asInvoker`), facilitating seamless auto-updates directly within the user directory.

---

## 🛠️ Tech Stack

* **Framework:** .NET 10 (C# 14)
* **UI Framework:** Avalonia UI (XAML)
* **Target Platforms:** Windows (`x64`) & macOS

---

## 📁 Project Structure

* `CBT.Client/` — The main client application source code (Avalonia UI, ViewModels, Views, and anti-cheat logic).
* `CBT.Setup/` — The standalone installer/uninstaller program wrapping the application payload into a single executable.

---

*Developed for digital assessment and examination needs at SMA Alfa Centauri.*
<img width="735" height="706" alt="image" src="https://github.com/user-attachments/assets/1a8357a0-deb2-4890-828f-3e662e516a00" />
