# WW-Devices-Dotnet

The NuGet package for the library will be available at:

https://www.nuget.org/packages/ww-devices-dotnet/

*(Package will be published upon first release)*

Note: In 2026, WinWing will be rebranding to Winctrl.

## Supported Devices

This library supports the following Winctrl devices:

### CDU Devices

- **Winctrl MCDU** (Airbus A320) - Captain, First Officer, and Observer positions
- **Winctrl PFP-3N** (Boeing 737 NG) - Captain, First Officer, and Observer positions
- **Winctrl PFP-7** (Boeing 777) - Captain, First Officer, and Observer positions
- **Winctrl PFP-4** (Boeing 747) - Captain, First Officer, and Observer positions

### Front Panel Devices

- **Winctrl FCU** (Airbus A320 Flight Control Unit) - Standalone or with EFIS panels (left, right, or both)
- **Winctrl PAP-3** (Boeing 737 Primary Autopilot Panel)
- **Winctrl PDC-3N** (Left and Right configurations) - *control panel only, no display or LEDs on this device; buttons and ambient light sensors are supported*
- **Winctrl AGP32** (Airbus A320) - *clock/chrono panel, not an EFIS/autopilot panel: no speed/heading/altitude/course displays, but has clock, chronometer and elapsed-time displays*
- **Winctrl RMP32** (Airbus A320 Radio Management Panel) - Left, Right and Centre configurations - *two 6-digit 7-segment displays (ACTIVE and STBY/CRS), 14 indicator LEDs, 21 buttons including a dual-ring knob*
- **Winctrl ViperAce ICP** (F-16C Integrated Control Panel) - *DED of five lines of 24 characters, no indicator LEDs, 33 buttons and switch positions*
- **Winctrl CarrierAce UFC 2 + HUD** (F/A-18C Up Front Controller) - *scratchpad, five option windows and two COMM channels, no indicator LEDs; not yet tested on hardware with this library*

Each device can be connected via USB and is automatically detected by the library. Use `CduFactory.FindLocalDevices()` to enumerate connected CDU devices or `FrontpanelFactory.FindLocalDevices()` to enumerate connected front panel devices.


## PRELIMINARY DOCUMENTATION

### Working with CDU Devices

To instantiate a CDU object call the `CduFactory` static:

```
using(var cdu = CduFactory.ConnectLocal())
```

You can pass an override to specify which CDU product to instantiate. There is
also a function that enumerates the CDU USB devices that are currently active.

The `ConnectLocal` function returns an instance of an `ICdu` interface. The latest
version of the interface is here:

https://github.com/landre-cerp/WwDevicesDotnet/blob/main/ICdu.cs


### Working with Front Panel Devices

To instantiate a front panel device (FCU, PAP-3, PDC-3N, AGP32, RMP32, ICP, UFC 2, etc.) call the `FrontpanelFactory` static:

```
using(var frontpanel = FrontpanelFactory.ConnectLocal())
```

Similar to CDU devices, you can specify which device to connect to or enumerate available devices.

The `ConnectLocal` function returns an instance of an `IFrontpanel` interface. The latest
version of the interface is here:

https://github.com/landre-cerp/WwDevicesDotnet/blob/main/IFrontpanel.cs

Front panel devices expose `ControlActivated` and `ControlDeactivated` events for button presses
and control changes, and provide an `UpdateDisplay` method to update the device's display(s).


### Checking Device Capabilities

Each front panel device exposes a `Capabilities` property that describes its high-level features.
This allows you to write adaptive code that works with different device models:

```csharp
using(var frontpanel = FrontpanelFactory.ConnectLocal())
{
    var caps = frontpanel.Capabilities;
    
    // Check if device supports barometric pressure display
    if(caps.CanDisplayBarometricPressure)
    {
        // Update QNH/QFE displays on EFIS panels
        var state = new FcuEfisState();
        state.LeftBaroPressure = 1013;
        state.LeftBaroQnh = true;
        frontpanel.UpdateDisplay(state);
    }
    
    // Check if device has pilot/copilot course displays (PAP-3 specific)
    if(caps.HasPilotCourseDisplay)
    {
        var state = new Pap3State();
        state.PltCourse = "045";
        state.CplCourse = "180";
        frontpanel.UpdateDisplay(state);
    }
    
    // Check if device supports flight level mode
    if(caps.HasFlightLevelMode)
    {
        // Can display "FL350" format (FCU and PAP-3)
        var state = new Pap3State();
        state.Altitude = 35000;
        state.AltitudeIsFlightLevel = true; // Will display as "FL350"
        frontpanel.UpdateDisplay(state);
    }
}
```

The full set of capability properties, and which devices set them, is documented on
`IFrontpanelCapabilities` itself - see
https://github.com/landre-cerp/WwDevicesDotnet/blob/main/IFrontpanelCapabilities.cs.
Note that `Agp32Capabilities` reports `false` for every autopilot/EFIS-style property
(it's a clock/chrono panel, not an EFIS/autopilot panel) but `true` for
`HasClockDisplay`/`HasChronometerDisplay`/`HasElapsedTimeDisplay`, which describe
what it actually displays. `Rmp32Capabilities` likewise reports `false` for every
autopilot/EFIS/clock property; its displays are driven through `Rmp32State`.


### Radio Management Panel (RMP32)

The RMP32 shows text on its two 7-segment displays through `Rmp32State`. A `.` lights
the decimal point of the preceding digit; null or empty blanks the display. Digits,
`-`, `_` and the letters `A B C D E F H L N O P R T U` can be shown, anything else is blank.

```csharp
using WwDevicesDotNet;
using WwDevicesDotNet.Winctrl.Rmp32;

using(var rmp = FrontpanelFactory.ConnectLocal(device: Device.WinctrlRmp32))
{
    rmp.UpdateDisplay(new Rmp32State {
        ActiveDisplay  = "122.800",
        StandbyDisplay = "118.705",
    });

    var leds = new Rmp32Leds();
    leds.Set(Rmp32Led.Sel, true);
    leds.Set(Rmp32Led.Vhf1, true);
    rmp.UpdateLeds(leds);

    // e.g. Control.Swap, Control.UpperRingRight
    rmp.ControlActivated += (s, e) => Console.WriteLine(e.ControlId);

    Console.WriteLine("Turn the knob or press a key, Enter to exit.");
    Console.ReadLine();
}
```

Each detent of the knob's rings raises a pulse on the matching `LowerRingLeft`/`LowerRingRight`
or `UpperRingLeft`/`UpperRingRight` control. Protocol notes are in
[Winctrl/Rmp32/README.md](Winctrl/Rmp32/README.md).


### Integrated Control Panel (ICP)

`IcpState` holds the five lines of the F-16C's DED, and takes DCS-BIOS's `DED_L1` to `DED_L5`
and their `DED_L1_FORMAT` to `DED_L5_FORMAT` as they are. An `i` in a format draws the
character at the same position in inverse.

```csharp
using WwDevicesDotNet;
using WwDevicesDotNet.Winctrl.Icp;

using(var icp = FrontpanelFactory.ConnectLocal(device: Device.WinctrlIcp))
{
    icp.Reset();

    var ded = new IcpState();
    ded.Lines[0]   = " UHF  305.00  STPT a  1 ";
    ded.Formats[0] = "      iiiiii            ";
    ded.Lines[2]   = " VHF  123.35    3:01:10 ";
    icp.UpdateDisplay(ded);

    // e.g. Control.Com1, Control.DcsUp
    icp.ControlActivated += (s, e) => Console.WriteLine(e.ControlId);

    Console.ReadLine();
}
```

Protocol notes are in [Winctrl/Icp/README.md](Winctrl/Icp/README.md).


### Up Front Controller (UFC 2)

`Ufc2State` has one property per field of the F/A-18C's UFC, and takes the texts DCS-BIOS
sends as they are. The cues are booleans: true when DCS-BIOS sends `:`.

```csharp
using WwDevicesDotNet;
using WwDevicesDotNet.Winctrl.Ufc2;

using(var ufc = FrontpanelFactory.ConnectLocal(device: Device.WinctrlUfc2))
{
    ufc.Reset();
    ufc.UpdateDisplay(new Ufc2State {
        ScratchpadNumber = "305.000",
        Option1 = "GRCV", Option1Cued = true,
        Option2 = "SQCH",
        Comm1 = "12",
        Comm2 = "G",
    });

    // Control.Ap, Control.Iff... or Control.Button27 for a control not identified yet
    ufc.ControlActivated += (s, e) => Console.WriteLine(e.ControlId);

    Console.ReadLine();
}
```

Protocol notes are in [Winctrl/Ufc2/README.md](Winctrl/Ufc2/README.md).



## Reading from the CDU

The `ICdu` interface exposes two events, `KeyDown` and `KeyUp`. These are passed
an event args that tells you which key was pressed or released. There are extension
methods on the `Key` enum to convert keys into different formats.



## Writing to the CDU

This is a two-step process. The `ICdu` exposes a `Screen` property which lets you
set the content of the display. Setting the content of a screen does not update the
CDU's display.

The `ICdu` exposes a function called `RefreshDisplay`. This function sends the
current content of `Screen` to the device.

By default `RefreshDisplay` will not refresh the display if nothing has changed since
the last update.



### Screen Size

The panels run a 24 column by 14 line grid by default (`DefaultScreenSize`), but this is
not a hardware limit. `SetScreenSize(lines, columns)` moves a connected CDU to another
grid - for example 25 columns for the C-130J's CNI. It rebuilds `Screen` and the
compositor at the new size, clears the framebuffer and re-declares the grid to the device,
with the text centred in the visible area for the column count in use.

Resizing changes the grid, not the glyphs: they keep their advance (23 pixels by default),
so the text is only centred while the grid fits the 584-pixel aperture. A wider grid starts
at the left edge and clips on the right - 25 columns fit, 26 (598 pixels) do not unless a
narrower font is loaded.

Call it before `UseFont`, since the font upload carries a text origin of its own. Whatever
the screen held is lost. `Screen` and `Row` can also be constructed with explicit
dimensions; `Screen` exposes them as `LineCount` and `ColumnCount`.



### Composing Output

The `Screen` class can be cumbersome to work with. There is a higher-level compositing
class called `Compositor` that is exposed on the `ICdu` via the `Output` property. It
offers a fluent interface for setting the content of a screen.



### Screen Buffers

Screens are not tied to an CDU, and they can be instantiated just like any other
object. There are a pair of functions, `CopyFrom` and `CopyTo`, that can be used to
copy the content of a screen buffer into the CDU's screen buffer.



### LEDs

Same process as per screen buffers - there is an `Led` class that carries the state and
brightness of the LED lights. The class is copyable.

There is a `RefreshLeds` function on the CDU object to copy the current state of the
`Led` buffer to the device. If nothing has changed since the last refresh then, by
default, nothing is sent.



### Display, LED and Backlight Brightness

There are properties for each of these on the `ICdu` interface that let you specify the
brightness levels as a percentage from 0 to 100. Note that if you set the display or LED
brightness to 0% then you can't see anything.

The brightness properties will not send commands to the device if it detects no change
from what was last sent. If you want to force the library to send brightness levels then
you can call `RefreshBrightnesses`.



### Colours

The display supports a palette of ten colours. The names and default values of the
colours follow Winctrl's defaults, but you are free to reassign the colours to anything
you like via the `Palette` property. After changing the palette you need to call
`RefreshPalette` to send your changes to the device.



### Cleanup

The CDU device will retain its state after your program stops driving it - I.E. it will
continue to show whatever you last wrote to the screen.

There is a function called `Cleanup` that will clear the screen, turn off all of the LEDs
and set the brightness levels to 0 (overridable). `Cleanup` and `Reset` clear the whole
640x480 framebuffer, not just the character grid, and `Reset` re-declares the grid so the
device matches `Screen` again.


### Fonts

The CDU device supports 1BPP bitmap fonts at varying widths and heights. However
this library only supports fonts of either 29 or 31 pixels high and between 17 and 23
pixels wide.

Fonts are described by an `McduFontFile` object:

https://github.com/landre-cerp/WwDevicesDotnet/blob/main/McduFontFile.cs

Examples of font files can be found in the resources folder:

https://github.com/landre-cerp/WwDevicesDotnet/tree/main/Resources

After a font has been sent, `GlyphPixelWidth` and `GlyphPixelHeight` report its glyph
size (0 before any font is sent). The width is the step the device advances by between
characters, so it tells you how many columns fit across the display.

`MaxGlyphHeight` reports the tallest glyph that fits the panel's visible area with
the default 14-row grid. It does not change after `SetScreenSize`, so custom row
counts need a separate height check. The MCDU's aperture is shorter than the PFP
family's, so 14 rows of 32px glyphs overflow the MCDU (max 31) while the PFPs have
room to spare.



### Events

Besides the `KeyDown` and `KeyUp` events referenced elsewhere there is also the
`Disconnected` event, which is raised when the library detects that the device has been
disconnected.

Input events are raised on the device's read thread. If one of your handlers throws, the
library catches the exception so the device keeps reporting input, and raises
`InputHandlerFailed` with the exception so you can log it. This event exists on both
`ICdu` and `IFrontpanel`. Input-handler exceptions are not treated as HID read failures;
`Disconnected` is raised when HidSharp's device-list notification shows the device is absent.



## License

[BSD-3-Clause](LICENSE) — Copyright © 2025 Andrew Whewell, Laurent André.