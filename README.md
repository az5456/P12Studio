# P12 Studio

<img src="P12Studio.png" width="100" alt="Illustration of the label printer">

P12 Studio 0.12 is a portable Windows label editor for the Phomemo P12. Design a 12 mm label with multiple lines of text and an optional image. Export a monochrome PNG or send the label directly over Bluetooth Low Energy (BLE).

This independent, experimental application has no affiliation with or endorsement from the printer manufacturer. Other printer models have not been verified.

## [Download P12 Studio 0.12 for Windows](https://github.com/az5456/P12Studio/raw/main/downloads/P12Studio-0.12-Windows.zip)

**No installation or compilation required.** Built on Windows 10 x64 with .NET Framework 4.8.

1. Download the ZIP above, right-click it and select **Extract All**.
2. Open the extracted folder and double-click **P12Studio.exe**. The app is unsigned. Use a folder where you can save files.
3. Type a label and select **Save PNG**, or [pair your printer and print](GUIDE.md#connect-a-printer).

The ZIP includes the matching source in the **source** folder. You can also [browse the exact source revision](https://github.com/az5456/P12Studio/tree/4ac1aec2dd03ed3e2288b72f8573dfb1ec0a3746).

<details>
<summary>Verify the ZIP (SHA-256)</summary>

    7c1c96898059a6d3a1fc4160f5deb9ccccfff1c4f98c9356c33fc5c8ab731d2a

</details>

## Build from source (optional)

1. On 64-bit Windows, download the repository as a ZIP and extract it to a writable folder. Alternatively, clone the repository.
2. Run **Build.cmd** from that folder. It uses the .NET Framework C# compiler at `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`. The development environment is Windows 10 with .NET Framework 4.8. No NuGet packages or Python installation are required.
3. Start **P12Studio.exe**. Both graphics and the icon are embedded. The executable is unsigned. Review the source and build locally before use.
4. Type a short label and select **Save PNG** to check the output without a printer. For physical printing, follow the [pairing and printing instructions](GUIDE.md).

## Features

- Select a font, height, bold and italic for each line. Align the block left, center or right.
- Position an image on either side of the text. Adjust the image threshold, dithering and spacing.
- Compensate for vertical print offset without shifting the exported PNG.
- Switch between English, German and Hungarian. English is the first-run default.

## Project files

| File | Purpose |
| --- | --- |
| Editor.cs | Windows Forms UI, preferences, rasterization, PNG export and print jobs |
| Radio.cs | Windows device discovery and BLE writes |
| Build.cmd | Local compilation and resource embedding |
| P12Studio.ico, P12Studio.png, Wordmark.png | Application icon and header artwork |

See the [user guide](GUIDE.md) for settings, troubleshooting and verification. See [notices](NOTICES.md) for credits and rights.

## License

P12 Studio is free software under the [GNU General Public License, version 3 only](LICENSE) (SPDX identifier **GPL-3.0-only**). You may use, study, modify and redistribute it under those terms. It comes without warranty to the extent allowed by law.

When sharing a build, include the license and notices. A straightforward way to provide the corresponding source is to package the matching C# files, build script and artwork with the executable. Mark modified versions with a prominent description and date of your changes. See [NOTICES.md](NOTICES.md) for the scope of the license and third-party credits.
