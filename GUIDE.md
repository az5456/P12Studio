# P12 Studio user guide

## Connect a printer

1. Load 12 mm tape, switch on the P12 and disconnect any mobile app using it.
2. Pair the P12 in Windows Bluetooth settings. A BLE-capable adapter and working Windows Bluetooth drivers are required.
3. Click **Find P12** and choose the matching device. Check the displayed Bluetooth address if there are multiple printers.
4. Enter a short test label. Check the preview and click **Print** once. Wait for the tape to stop before cutting it.

The application lists paired P12 entries registered in Windows. A listed device can be offline. The connection opens when printing starts. A successful transfer confirms that the software sent the data. Check the physical result before printing more copies.

## Design a label

Start with two lines such as “Audio” and “Input 1”. Click in the first line and choose a height of 40 dots. Set the second to 24 and choose center alignment. The line indicator shows which line you are editing. Press Enter to create a line. Each new line inherits the current style.

- **Font and height** apply to the active line. Height is measured in printer dots, not typographic points. Fonts come from the local Windows installation.
- **Alignment** positions shorter lines relative to the widest line. **Line spacing** adds space between rows. If the block exceeds the available height, text and line spacing shrink together.
- **Open image** accepts PNG, JPEG, BMP, GIF and TIFF. Select the side, image height and gap. The gap applies only when both text and an image are present.
- **Light / Dark** changes the image threshold. Double-click the slider to restore 145. Try **Dither photo** for photographs. For line art, start with dithering off.
- **Offset** moves the printed content up or down by up to 8 dots. Negative values move it up. At 8 dots per millimeter, a change of 4 dots moves it by 0.5 mm. The preview stays centered. The available height ranges from 80 to 88 dots within the 96-dot raster.
- **Label length** excludes extra tape feed. The editor supports up to 500 characters and an 8,000-dot raster length.

If you need an image of the label, **Save PNG** saves a copy of the preview.

## Portable settings and privacy

Use the language menu at the top right. Changing language saves preferences immediately. Closing the application also saves them. Keep the executable in a writable folder.

Copy the executable and **settings.xml** together to move preferences. The file stores language, last font and height, alignment, spacing, offset and image side. It does not store label text, images or the selected device. To reset preferences, close the app and rename the file to **settings.xml.bak**. The next launch uses English and the built-in defaults.

The application reads paired device information locally and sends print data to the selected device. It contains no analytics or cloud upload feature. Shared screenshots may reveal label contents and device addresses. Redact them before reporting a problem.

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| Build window closes immediately | Open Command Prompt in the extracted folder and run Build.cmd to read compiler diagnostics. Check the compiler path in the README and confirm all image resources are present. |
| No printer listed | Check pairing in Windows and click Find P12 again. The app searches for the FF00 service and a device name containing P12. |
| Print is disabled | Select a printer and create a valid preview containing black pixels. Wait for any previous transfer to finish. |
| Connection or FF02 error | Close competing apps, power-cycle the printer and verify pairing. The printer must expose a writable FF02 characteristic. |
| Output is too long or blank | Shorten the lines, reduce height or image gap, or adjust the image threshold. |
| Settings are lost | Check write access beside the executable and confirm you launched the intended copy. |

## Check a new build

Run from a fresh writable folder. Create a two-line label and switch languages. The preview should stay the same. Check both image positions and all three alignments. Close and reopen to verify preferences. For a hardware check, use one short label and inspect the margins before adjusting offset.
