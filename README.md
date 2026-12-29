# P12 Studio

<img src="P12Studio.png" width="100" alt="Illustration of the label printer">

P12 Studio lets you print 12 mm labels directly from your Windows PC to the Phomemo P12 over Bluetooth Low Energy (BLE). Type your text, choose a font and size for each line, and add an image if you like. Check the preview and click **Print**.

This independent, experimental application has no affiliation with or endorsement from the printer manufacturer. Other printer models have not been verified.

## Download

[![Download P12 Studio for Windows](download.svg)](https://github.com/az5456/P12Studio/releases/latest)

**No installation or compilation required.** Built on Windows 10 x64 with .NET Framework 4.8.

1. Under **Assets**, download the ZIP ending in **-Windows.zip**. Right-click the downloaded file and select **Extract All**.
2. Open the extracted folder and double-click **P12Studio.exe**. The app is unsigned. Use a folder where you can save files.
3. [Pair your P12 in Windows](GUIDE.md#connect-a-printer), click **Find P12** and select your printer. Enter your label text and click **Print**.

The ZIP includes the matching source in the **source** folder. See [all releases](https://github.com/az5456/P12Studio/releases) for earlier versions.

## Build from source (optional)

1. On 64-bit Windows, download the repository as a ZIP and extract it to a writable folder. Alternatively, clone the repository.
2. Run **Build.cmd** from that folder. It uses the .NET Framework C# compiler at `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`. The development environment is Windows 10 with .NET Framework 4.8. No NuGet packages or Python installation are required.
3. Start **P12Studio.exe**. Both graphics and the icon are embedded. The executable is unsigned. Review the source and build locally before use.
4. Follow the [pairing instructions](GUIDE.md#connect-a-printer) and print a short test label.

## Features

- Select a font, height, bold and italic for each line. Align the block left, center or right.
- Position an image on either side of the text. Adjust the image threshold, dithering and spacing.
- Adjust the vertical position of the print on the tape.
- Switch between English, German and Hungarian. English is the first-run default.

## Project files

| File | Purpose |
| --- | --- |
| Editor.cs | Windows Forms UI, preferences, label rendering and print jobs |
| Radio.cs | Windows device discovery and BLE writes |
| Build.cmd | Local compilation and resource embedding |
| P12Studio.ico, P12Studio.png, Wordmark.png | Application icon and header artwork |

See the [user guide](GUIDE.md) for settings, troubleshooting and verification. See [notices](NOTICES.md) for credits and rights.

## License

P12 Studio is free software under the [GNU General Public License, version 3 only](LICENSE) (SPDX identifier **GPL-3.0-only**). You may use, study, modify and redistribute it under those terms. It comes without warranty to the extent allowed by law.

When sharing a build, include the license and notices. A straightforward way to provide the corresponding source is to package the matching C# files, build script and artwork with the executable. Mark modified versions with a prominent description and date of your changes. See [NOTICES.md](NOTICES.md) for the scope of the license and third-party credits.
