# Fast System Equalizer

[![Latest release](https://img.shields.io/github/v/release/tiadiff/Fast-SystemEqualizer)](https://github.com/tiadiff/Fast-SystemEqualizer/releases/latest)
![Windows 10 and 11, x64](https://img.shields.io/badge/Windows-10%20%7C%2011%20x64-0078D6)
[![MIT license](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

Fast System Equalizer is a ten-band Windows interface for [Equalizer APO](https://sourceforge.net/projects/equalizerapo/). Adjust the sliders or switch presets from the system tray and hear the changes in real time.

**[Download v1.1.0 for Windows x64 (ZIP)](https://github.com/tiadiff/Fast-SystemEqualizer/releases/download/v1.1.0/Fast-SystemEqualizer-v1.1.0-win-x64.zip)** · [Release notes](https://github.com/tiadiff/Fast-SystemEqualizer/releases/tag/v1.1.0) · [Setup](#how-to-use-it) · [Presets](#presets-and-controls) · [Troubleshooting](#if-you-hear-no-difference) · [Build](#build-from-source)

<p align="center">
  <img src="docs/images/equalizer-apo-gui-windows.png" width="560" alt="Fast System Equalizer v1.1.0 with Bassi selected, ten frequency sliders, a −7.5 dB preamp and four quick controls">
</p>

## How to use it

1. Install [Equalizer APO](https://sourceforge.net/projects/equalizerapo/). In **Device Selector**, select the speakers or headphones you use, let the test finish and restart Windows if prompted.
2. Install the [.NET 10 Desktop Runtime for Windows x64](https://dotnet.microsoft.com/download/dotnet/10.0) if you don't have it.
3. Download the ZIP above, extract **all files** and run `SystemEqualizer.exe`. The executable is unsigned. The app starts in the system tray, near the clock.
4. **Double-click** the tray icon to open the sliders, or **right-click** it to switch presets without opening the window.

**Updating from v1.0.1?** Exit the old app from the tray before starting v1.1.0. The new version reads your saved curve without overwriting it. If it doesn't match a new preset, the window shows **Manuale** (custom).

## Presets and controls

Choose one of three presets or return to a flat response using the buttons below the sliders or the tray menu. The labels are in Italian.

| Button | Effect |
| --- | --- |
| **Neutro** · Flat | Resets all ten bands and the app's preamp to 0 dB. |
| **Bassi** · Bass | Emphasizes 64–125 Hz and softens the highs. |
| **Voce** · Speech | Brings dialogue forward by emphasizing 1–4 kHz and reducing low-frequency rumble. |
| **Alti** · Treble | Emphasizes 4–8 kHz and cuts the low end. |

To compare the presets, play the same passage at a moderate volume and switch between **Bassi** and **Alti**. Their curves differ by 14 dB at 125 Hz and 12 dB at 4 kHz, but match at 1 kHz.

- **Manual adjustment:** The ten bands span 32 Hz to 16 kHz. Each slider ranges from −15 to +15 dB. The app restores the last saved curve at startup.
- **Automatic preamp:** When you boost a band, the app reduces the preamp by the largest boost plus 0.5 dB to reduce clipping risk. The window shows the adjustment. Windows volume stays unchanged.
- **Closing the app** leaves the curve active in Equalizer APO. Choose **Neutro** to reset this app's settings without removing other APO filters.

## If you hear no difference

1. **Check the output in Windows.** A driver update can give your speakers a new name or make Windows treat them as a new device.
2. **Open Equalizer APO's Device Selector** (*Configurator* before version 1.4). Under *Playback devices*, select the output you just checked and let the installation test finish. Make sure audio enhancements are enabled for that output in Windows.
3. **Check the saved curve.** After you change a preset, `C:\Program Files\EqualizerAPO\config\eq_settings.txt` should contain `Preamp:` and `GraphicEQ:`. The app adds `Include: eq_settings.txt` to the existing `config.txt` in the same folder if needed. If the window shows **Errore Equalizer APO**, hover over the message for details and check write access to the configuration folder.

## Build from source

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://github.com/tiadiff/Fast-SystemEqualizer.git
cd Fast-SystemEqualizer
dotnet run -c Release
```

Written in C# with WPF and [Hardcodet NotifyIcon](https://github.com/hardcodet/wpf-notifyicon).

## Related projects

[NeurAmpli](https://github.com/tiadiff/Guitar-NeurAmpli) is a guitar amp simulator for Windows, with pedals, tuner and looper.

## License

[MIT](LICENSE)
