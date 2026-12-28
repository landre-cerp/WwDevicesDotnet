# Winctrl ViperAce ICP

F-16C Integrated Control Panel, with the DED on a monochrome pixel screen.

> [!NOTE]
> Not tested on hardware with this library. The protocol comes from
> [DCS Signal Converter](https://github.com/cbass2404/dcs-signal-converter) (Cory Bass),
> where it was decoded from SimAppPro captures and flown on a real panel.

## USB Vendor and Product IDs

The Winctrl vendor ID is `0x4098`.

| Device | Product ID |
| --- | --- |
| ViperAce ICP | 0xBF06 |

## Command Prefix

The command prefix is `06 BF`.

## Input report (64 bytes, report ID 01)

34 buttons from byte 1: button N is bit N-1, LSB first.

| Button | Key |
| --- | --- |
| 1 | COM 1 |
| 2 | COM 2 |
| 3 | IFF |
| 4 | LIST |
| 5 | A-A |
| 6 | A-G |

The others are reported as `Button<N>` until they are matched to a key. Buttons 27 and 34
were seen held with nothing pressed: they are switch positions.

## Illumination

See the [shared Illumination notes](../README.md#illumination). Type `00` is the panel
backlight and `01` the DED backlight: at 0 the DED cannot be read. There are no indicator LEDs.

## DED

200 x 65 pixels, one bit each: 25 bytes per row, rows from top to bottom, least significant
bit leftmost. A `1` is a dark pixel on the green ground.

It uses the same chunked `F0` stream as the [AGP32](../Agp32/README.md):

```
F0 00 [SQ] [chunkLen] [up to 60 bytes of the message]

[06 BF 00 00] [cmd u8] 01 00 00 [timestampMs u32 LE] [00] [dataLen u32 LE] [data]
  cmd 0x02 : framebuffer write, data = [address u32 LE] [bytes]
  cmd 0x03 : commit, data = 00
  cmd 0x04 : self-test, data = 01 to 06 (not used here)
```

- `SQ` is one byte and goes back to 0 after 255. No stream reset is needed at start.
- The address is in **pixels**, `y * 200 + x`, with `x` a multiple of 8.
- Nothing shows until the commit. The panel keeps its screen when the host goes away.
- Row 64 is below the text but on the glass. It has to be cleared once, or it can stay lit.
- A large update flashes, with SimAppPro too. Only the rows that changed are sent.

### Text

Five lines of 24 characters, in cells of 8 x 13 pixels. A glyph covers rows 2 to 10 of its cell.
Inverse is drawn by the host: rows 1 to 11 of the cell are filled, with the glyph cut out.

The font (`DedFont.cs`) is SimAppPro's: capitals, digits, `()<>[]+-*/=|.,!?:;&_'"%#@`, and four
symbols that DCS-BIOS spells as lower case letters:

| Letter | Symbol |
| --- | --- |
| a | up-and-down arrow |
| o | degree sign |
| u | up arrow |
| d | down arrow |

## Implementation

- `IcpDevice.cs` - Main device driver (inherits from `BaseFrontpanelDevice<Control>`)
- `IcpState.cs` - The five lines and their formats
- `DedRenderer.cs`, `DedFont.cs` - Text to pixels
- `Control.cs`, `ControlMap.cs` - Buttons
- `IcpCapabilities.cs` - `false` except `SupportsAlphanumericDisplay`
