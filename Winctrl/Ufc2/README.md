# Winctrl CarrierAce UFC 2 + HUD

F/A-18C Up Front Controller with the HUD control panel below it.

> [!NOTE]
> Not tested on hardware with this library. The protocol comes from
> [DCS Signal Converter](https://github.com/cbass2404/dcs-signal-converter) (Cory Bass),
> which decoded it on the first UFC; a UFC 2 owner confirmed its display, backlights and
> the six named keys. SimAppPro also uses the first UFC's segment map for the UFC 2.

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

## Input report (33 bytes, report ID 01)

128 buttons in bytes 1-16: button N is bit N-1, LSB first.

| Button | Control |
| --- | --- |
| 1 | I/P |
| 2-10 | 1-9 |
| 11, 12, 13 | CLR, 0, ENT |
| 14-18 | Option select 1-5 |
| 19 | EMCON |
| 20-26 | A/P, IFF, TCN, ILS, D/L, BCN, ON/OFF |
| 27-32 | The two channel knobs, order not known |
| 39-41 | ADF switch, order not known |
| 65-83 | HUD panel, not matched |

SimAppPro lists buttons 1-32 and 39-41 for the UFC and 65-83 for the HUD panel. Those not in
the table are reported as `Button<N>` until they are matched to a key. Buttons 39, 65, 68, 71,
73, 75, 79 and 82 were seen held with nothing pressed: they are switch positions. The axes
are not decoded, `InputReportReceived` gives the first 25 bytes of each report.

## Illumination

See the [shared Illumination notes](../README.md#illumination). There are no indicator LEDs.

| Prefix | Type | Light |
| --- | --- | --- |
| D0 BB | 00 | UFC panel backlight |
| D0 BB | 01 | Display backlight: at 0 the display cannot be read |
| 0E BE | 01 | HUD panel backlight (there is no type 00) |

## Display

A 96-byte segment buffer, written four bytes at a time:

```
02 D0 BB 00 00 06 4C <group> <b0> <b1> <b2> <b3> 00 00
```

`group` goes from `00` to `17` (hex) and covers bytes `group * 4` onwards. The panel does not
acknowledge these writes, and keeps its display when the host goes away. Only the groups that
changed are sent, all of them on the first update and on `Reset()`.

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
