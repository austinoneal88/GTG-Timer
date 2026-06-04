# GTG Timer

A lightweight, minimalist Windows desktop productivity and activity tracking timer. Built using C# and Windows Forms, GTG Timer features a clean, native macOS-inspired dark mode aesthetic designed to sit quietly in your workspace and ensure you stay on top of your scheduled routines.

## Features

* **Configurable Intervals:** Track your time with precision choosing between 15-minute, 30-minute, or 1-hour loops.
* **Active Tracking Window:** Define specific Start and End hours so the application only monitors and alerts you during your actual active block (e.g., 8 AM to 5 PM).
* **Unconditional Alerts:** Triggers a clean, modal desktop alert the exact minute your scheduled interval hits.
* **Dynamic Status Monitoring:** Real-time visual panel changes state and color (`Idle`, `Monitoring`, `Outside Active Hours`) depending on your tracking window.
* **System Tray Integration:** Runs with a persistent system tray notification icon and gracefully cleans up resources on exit.
* **Zero Dependencies:** Compiles directly into a standalone, single executable using native Windows utilities.

## Tech Stack

* **Language:** C#
* **Framework:** .NET Framework 4.0+ (Windows Forms)
* **Environment:** PowerShell / Command Line Compilation

## Getting Started

### Prerequisites

Because GTG Timer is built using standard standard Windows Forms libraries, you do not need Visual Studio, .NET Core, or heavy IDEs to build or run it. It leverages the built-in C# compiler (`csc.exe`) included with modern Windows installations.

### Compilation & Installation

1. Clone or download `GtgTimer.cs` into your local directory.
2. Place a custom icon file named `app.ico` in the same directory if you want a custom taskbar icon.
3. Open a **PowerShell** terminal in that directory and execute the following command to compile the source code directly into a standalone windowed application:

```powershell
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /win32icon:app.ico /out:GtgTimer.exe GtgTimer.cs
