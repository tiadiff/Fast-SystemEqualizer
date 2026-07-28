# SystemEqualizer

SystemEqualizer is a lightweight Windows Presentation Foundation (WPF) application that runs in the system tray and provides a convenient, real-time graphical interface for **Equalizer APO**. 

<img width="502" height="320" alt="Screenshot 2026-07-28 112831" src="https://github.com/user-attachments/assets/aff8ae88-355a-416d-8c7d-7f06f993e19f" />

## Features

- **10-Band Graphic Equalizer**: Precise control over 10 frequency bands (32Hz to 16kHz).
- **Seamless Integration with Equalizer APO**: Instantly writes configurations to `C:\Program Files\EqualizerAPO\config\eq_settings.txt`.
- **System Tray App**: Runs quietly in the background and is easily accessible from the Windows taskbar.
- **Built-in Presets**: Quickly switch between common audio profiles such as Bass Booster, Acoustic, Classical, Electronic, Rock, Pop, and more.
- **Clean UI**: Modern dark-themed interface with slider controls.

## Prerequisites

- Windows OS
- .NET 10.0 Desktop Runtime
- [Equalizer APO](https://sourceforge.net/projects/equalizerapo/) installed.

## Usage

1. Make sure Equalizer APO is installed and configured for your audio device.
2. Ensure Equalizer APO includes the `eq_settings.txt` file in its main `config.txt` (e.g., add the line `Include: eq_settings.txt`).
3. Run **SystemEqualizer**.
4. Double-click the tray icon to open the equalizer window and adjust sliders, or right-click the icon to quickly apply one of the built-in presets.

## Building from source

You can build the project using the .NET CLI:
```bash
dotnet build
```
Alternatively, use the provided npm script if you have Node.js configured in your environment:
```bash
npm run build
```
