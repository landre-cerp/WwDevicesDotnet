# Winctrl CarrierAce UFC 2 + HUD

F/A-18C Up Front Controller with the HUD control panel below it.

> [!NOTE]
> The UFC 2 alone was tested with this library: display, backlights and every key. The version
> with the HUD panel was not, and its HUD controls are not matched yet. The protocol comes from
> [DCS Signal Converter](https://github.com/cbass2404/dcs-signal-converter) (Cory Bass),
> which decoded it on the first UFC.

## USB Vendor and Product IDs

The Winctrl vendor ID is `0x4098`.

| Device | Product ID |
| --- | --- |
| UFC 2 + HUD | 0xBBDE |
| UFC 2 alone | 0xBBD0 |

The first UFC + HUD (`0xBEDE`) differs only by its UFC prefix, `D0 BE`, and is not
registered in this library.

## Command Prefixes

One USB device, two parts:

| Part | Prefix |
| --- | --- |
| UFC 2 | D0 BB |
| HUD panel | 0E BE |

## Input report (report ID 01)

| Device | Length | Buttons | Axes |
| --- | --- | --- | --- |
| UFC 2 + HUD | 33 bytes | 128, bytes 1-16 | the rest |
| UFC 2 alone | 17 bytes | 48, bytes 1-6 | bytes 7-16, five 16-bit little-endian values |

Button N is bit N-1, LSB first.

| Button | Control |
| --- | --- |
| 1 | I/P |
| 2-10 | 1-9 |
| 11, 12, 13 | CLR, 0, ENT |
| 14-18 | Option select 1-5 |
| 19 | EMCON |
| 20-26 | A/P, IFF, TCN, ILS, D/L, BCN, ON/OFF |
| 27, 28, 29 | COMM 1 knob: left, right, pull |
| 30, 31, 32 | COMM 2 knob: left, right, pull |
| 39, 40, 41 | ADF switch: 1, OFF, 2 |
| 65-83 | HUD panel, not matched |

The HUD panel's buttons are reported as `Button<N>` until they are matched to a control. Buttons
65, 68, 71, 73, 75, 79 and 82 were seen held with nothing pressed: they are switch positions.
The axes are not decoded, `InputReportReceived` gives the first 25 bytes of each report.

## Illumination

See the [shared Illumination notes](../README.md#illumination). There are no indicator LEDs.

| Prefix | Type | Light |
| --- | --- | --- |
| D0 BB | 00 | UFC panel backlight |
| D0 BB | 01 | Display backlight: at 0 the display cannot be read |
| 0E BE | 01 | HUD panel backlight (there is no type 00) |

Types 02 to 0F do nothing visible on a UFC 2 alone. SimAppPro 1 has hidden sliders named LCD0 to
LCD7 for types 08 to 0F, which it also saves in the panel's flash. That write was not tried.

## Display

A 96-byte segment buffer, written four bytes at a time:

```
02 D0 BB 00 00 06 4C <group> <b0> <b1> <b2> <b3> 00 00
```

`group` goes from `00` to `17` (hex) and covers bytes `group * 4` onwards. The panel does not
acknowledge these writes, and keeps its display when the host goes away. Only the groups that
changed are sent, all of them on the first update and on `Reset()`.

On a UFC 2 alone, 1717 updates in 8 seconds, as fast as the library sends them, neither froze the
display nor lost the last one. Its limit is higher and was not looked for.

The buffer holds segments, not characters:

| Field | Cells | First bit |
| --- | --- | --- |
| Scratchpad string 1, 2 | 1 x 16 segments each | 0, 16 |
| Scratchpad number | 7 x 7 segments | 32, then every 8 |
| Option 1-5 cue | 1 segment | 131, then every 128 |
| Option 1-5 | 4 x 16 segments | cue + 1, then every 16 |
| COMM 1, 2 | 1 x 16 segments each | 708, 724 |

A COMM cell shows one or two digits, 1 to 20. The order of the bits in a cell and the glyphs
are in `SegmentMap.cs`.

## Implementation

- `Ufc2Device.cs` - Main device driver (inherits from `BaseFrontpanelDevice<Control>`)
- `Ufc2State.cs` - Display fields
- `SegmentMap.cs` - Cells and glyphs
- `Control.cs`, `ControlMap.cs` - Buttons
- `Ufc2Capabilities.cs` - `false` except `SupportsAlphanumericDisplay`
