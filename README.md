# Fast System Equalizer: a simple GUI for Equalizer APO

[![Latest release](https://img.shields.io/github/v/release/tiadiff/Fast-SystemEqualizer)](https://github.com/tiadiff/Fast-SystemEqualizer/releases/latest)
![Windows 10 and 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6)
[![MIT license](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

An equalizer for all the sound of your PC, one double-click away in the system tray. [Equalizer APO](https://sourceforge.net/projects/equalizerapo/) does the audio work. This app gives you ten sliders, three presets and a flat setting.

![Fast System Equalizer, a 10-band graphic equalizer for Windows, from 32 Hz to 16 kHz](docs/images/equalizer-apo-gui-windows.png)

**[Download](https://github.com/tiadiff/Fast-SystemEqualizer/releases/latest)** · [How to use it](#how-to-use-it) · [If you hear no difference](#if-you-hear-no-difference) · [Build from source](#build-from-source)

## Features

- **Ten bands** from 32 Hz to 16 kHz, each from −15 to +15 dB.
- **Immediate.** You hear the change while you move the slider.
- **Quick presets in the window and tray menu:** *Bassi* (bass), *Voce* (speech) and *Alti* (treble).
- **Automatic headroom.** To reduce the risk of clipping, the preamp offsets the largest positive boost plus 0.5 dB. The window shows the adjustment. Windows volume stays unchanged.
- **Sets up Equalizer APO by itself.** The line that includes its curve is added to the configuration at the first change.

## How to use it

1. Install [Equalizer APO](https://sourceforge.net/projects/equalizerapo/). When its installer asks, select your speakers or headphones, then restart the PC.
2. Download the ZIP from the [latest release](https://github.com/tiadiff/Fast-SystemEqualizer/releases/latest), extract it and start `SystemEqualizer.exe`. It needs the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0).
3. The app starts in the system tray. **Double-click** the icon to open the sliders and compare presets, or **right-click** it to choose a preset from the tray menu.

*Neutro* resets all ten bands and the preamp to 0 dB.

## If you hear no difference

- Open the *Device Selector* of Equalizer APO (*Configurator* before version 1.4) and check that your output device is selected.
- The app looks for Equalizer APO in `C:\Program Files\EqualizerAPO`. In its `config` folder there should be `eq_settings.txt`, and `config.txt` should contain the line `Include: eq_settings.txt`. If they are missing, start the app once as administrator and move a slider.

## Good to know

- The curve belongs to Equalizer APO, so it stays active after the app is closed. Use *Neutro* to return to a flat response.
- The app restores the last saved ten-band curve at startup. Custom curves are marked *Manuale*.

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
