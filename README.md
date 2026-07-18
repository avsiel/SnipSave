# SnipSave
SnipSave is a lightweight tray application that automatically saves screenshots captured with the Windows Snipping Tool (`Win + Shift + S`) on Windows 10.
Windows 11 includes automatic screenshot saving, but this feature is missing on Windows 10. SnipSave brings the same experience without replacing the built-in Snipping Tool.

## Features

- Automatically saves screenshots from Win + Shift + S
- Saves PNG files to `Pictures/Screenshots`
- Timestamp-based filenames
- Runs quietly in the system tray
- Optional startup with Windows
- No telemetry
- Lightweight and low CPU usage
- Designed for Windows 10

## Requirements
- Windows 10 (21H2 or later recommended)
- .NET 8 Runtime

## Installation
Download the latest release and run `SnippingToolAutoSave.exe`.
No administrator privileges required.

## How it works
SnipSave listens for clipboard image events using the Windows Clipboard API. Whenever a screenshot is copied to the clipboard by the Snipping Tool, it is automatically saved as a PNG file.

## License
MIT

<img width="533" height="419" alt="2026-07-18 15-40-50" src="https://github.com/user-attachments/assets/ef61eb1d-17ab-4e31-b74a-e5ba4991ca3d" />
