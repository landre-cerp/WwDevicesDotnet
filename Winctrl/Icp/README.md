# Winctrl ViperAce ICP

F-16C Integrated Control Panel, with the DED on a monochrome pixel screen.

> [!NOTE]
> The display protocol comes from
> [DCS Signal Converter](https://github.com/cbass2404/dcs-signal-converter) (Cory Bass),
> which decoded it from SimAppPro captures. The display, backlights and every control below
> were then checked on an ICP with this library.

## USB Vendor and Product IDs

The Winctrl vendor ID is `0x4098`.

| Device | Product ID |
| --- | --- |
| ViperAce ICP | 0xBF06 |

## Command Prefix

The command prefix is `06 BF`.

## Input report (64 bytes, report ID 01)

34 buttons from byte 1: button N is bit N-1, LSB first.

| Button | Key | `Control` |
| --- | --- | --- |
| 1 | COM 1 | `Com1` |
| 2 | COM 2 | `Com2` |
| 3 | IFF | `Iff` |
| 4 | LIST | `List` |
| 5 | A-A | `AA` |
| 6 | A-G | `AG` |
| 7 | 1 | `Digit1` |
| 8 | 2 | `Digit2` |
| 9 | 3 | `Digit3` |
| 10 | RCL | `Rcl` |
| 11 | 4 | `Digit4` |
| 12 | 5 | `Digit5` |
| 13 | 6 | `Digit6` |
| 14 | ENTR | `Entr` |
| 15 | 7 | `Digit7` |
| 16 | 8 | `Digit8` |
| 17 | 9 | `Digit9` |
| 18 | 0 / M-SEL | `Digit0` |
| 19 | up arrow of the two-way rocker | `Increment` |
| 20 | down arrow of the two-way rocker | `Decrement` |
| 22 | DCS up | `DcsUp` |
| 23 | DCS right, SEQ | `DcsSeq` |
| 24 | DCS down | `DcsDown` |
| 25 | DCS left, RTN | `DcsRtn` |
| 26 | DRIFT C/O switch up | `DriftCutOut` |
| 27 | DRIFT C/O switch in the middle, NORM | `DriftNorm` |
| 28 | DRIFT C/O switch down, WARN RESET, springs back | `WarnReset` |
| 29 | WX | `Wx` |
| 30 | FLIR rocker up | `FlirUp` |
| 31 | FLIR rocker down | `FlirDown` |
| 32 | GAIN / LVL / AUTO switch up | `Gain` |
| 33 | GAIN / LVL / AUTO switch in the middle | `Lvl` |
| 34 | GAIN / LVL / AUTO switch down | `Auto` |

Button 21 never fires. The two three-position switches hold the button of their position,
except WARN RESET, which springs back to NORM.

The four thumbwheels are 12-bit axes, `0x000` to `0xFFF`, little-endian. The library has no
event for them, but their bytes are in the reports `InputReportReceived` gives:

| Bytes | Thumbwheel |
| --- | --- |
| 6-7 | DEPR RET |
| 8-9 | SYM |
| 10-11 | CONT |
| 12-13 | BRT |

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
