// SPDX-FileCopyrightText: 2025 Andrew Whewell
// SPDX-License-Identifier: BSD-3-Clause

using System;
using System.Collections.Generic;

namespace WwDevicesDotNet
{
    /// <summary>
    /// The common interface for all CDU devices that the library can display text on, and
    /// take keyboard input from.
    /// </summary>
    public interface ICdu : IDisposable
    {
        /// <summary>
        /// The USB and library identifiers for the device.
        /// </summary>
        DeviceIdentifier DeviceId { get; }

        /// <summary>
        /// The CDU screen buffer. Changes to the screen buffer are not sent to the device
        /// until <see cref="RefreshDisplay"/> is called.
        /// </summary>
        Screen Screen { get; }

        /// <summary>
        /// Rebuilds <see cref="Screen"/> and <see cref="Output"/> at a new grid size and
        /// re-declares that grid to the device. A panel connects before the host knows
        /// what it will be asked to show, so the size a device class declares is a
        /// default rather than a fixed property of the hardware.
        /// </summary>
        /// <remarks>
        /// The grid origin moves with the column count, and the font upload carries an
        /// origin of its own, so call this before <see cref="UseFont"/>. Whatever the
        /// screen held is lost.
        /// </remarks>
        /// <param name="lines"></param>
        /// <param name="columns"></param>
        void SetScreenSize(int lines, int columns);

        /// <summary>
        /// The grid this device runs unless it is asked for another one. A host that
        /// moved a panel off its default has this to put it back to.
        /// </summary>
        (int Lines, int Columns) DefaultScreenSize { get; }

        /// <summary>
        /// The CDU LED light buffer. Changes to the LED lights are not sent to the device
        /// until <see cref="RefreshLeds"/> is called.
        /// </summary>
        Leds Leds { get; }

        /// <summary>
        /// The CDU LED palette buffer. Changes to the palette buffer are not sent to the
        /// device until <see cref="RefreshPalette"/> is called.
        /// </summary>
        Palette Palette { get; }

        /// <summary>
        /// Returns a read-only collection of LEDs that the device supports. Reads and
        /// writes of unsupported LEDs are silently ignored.
        /// </summary>
        IReadOnlyList<Led> SupportedLeds { get; }

        /// <summary>
        /// Returns a read-only collection of keys that the device supports.
        /// </summary>
        IReadOnlyList<Key> SupportedKeys { get; }

        /// <summary>
        /// Gets and sets the display backlight as a percentage between 0 and 100. Changes to
        /// this value are immediately sent to the device, but see <see cref="RefreshBrightnesses"/>.
        /// </summary>
        int DisplayBrightnessPercent { get; set; }

        /// <summary>
        /// Gets and sets the keyboard backlight as a percentage between 0 and 100. Changes to
        /// this value are immediately sent to the device, but see <see cref="RefreshBrightnesses"/>.
        /// </summary>
        int BacklightBrightnessPercent { get; set; }

        /// <summary>
        /// Gets and sets the LED intensity as a percentage between 0 and 100. Changes to
        /// this value are immediately sent to the device, but see <see cref="RefreshBrightnesses"/>.
        /// </summary>
        int LedBrightnessPercent { get; set; }

        /// <summary>
        /// Gets and sets the offset of the left edge of the screen text.
        /// </summary>
        int XOffset { get; set; }

        /// <summary>
        /// Gets and sets the offset of the top edge of the screen text.
        /// </summary>
        int YOffset { get; set; }

        /// <summary>
        /// The pixel width of the glyphs in the font last passed to <see cref="UseFont"/>,
        /// or 0 if no font has been sent. This is <see cref="McduFontFile.GlyphFullWidth"/>
        /// or <see cref="McduFontFile.GlyphWidth"/> depending on the <c>useFullWidth</c>
        /// argument, and it is the step the device advances by between characters - so it
        /// is what a caller needs in order to work out how many columns will fit across
        /// <see cref="Metrics.DisplayWidthPixels"/>.
        /// </summary>
        int GlyphPixelWidth { get; }

        /// <summary>
        /// The pixel height of the glyphs in the font last passed to <see cref="UseFont"/>,
        /// or 0 if no font has been sent.
        /// </summary>
        int GlyphPixelHeight { get; }

        /// <summary>
        /// The tallest glyph height that still lets a full screen fit inside the
        /// panel's visible area. The bezels differ: the MCDU's aperture is 6mm
        /// shorter than the PFP family's, so a font that fits one overflows the
        /// other. Pick the font to upload with this rather than assuming a height,
        /// because the choice belongs to the panel and not to what is being drawn
        /// on it.
        /// </summary>
        int MaxGlyphHeight { get; }

        /// <summary>
        /// True if the device has ambient light sensors.
        /// </summary>
        bool HasAmbientLightSensor { get; }

        /// <summary>
        /// Gets the native value from the device's left ambient light sensor. The meaning
        /// of the value is device dependent.
        /// </summary>
        int LeftAmbientLightNative { get; }

        /// <summary>
        /// Gets the native value from the device's right ambient light sensor. The meaning
        /// of the value is device dependent.
        /// </summary>
        int RightAmbientLightNative { get; }

        /// <summary>
        /// Gets a normalised ambient light value calculated from <see
        /// cref="LeftAmbientLightNative"/> and <see cref="RightAmbientLightNative"/>,
        /// where 0 is completely dark and 100 is completely illuminated.
        /// </summary>
        int AmbientLightPercent { get; }

        /// <summary>
        /// Gets the auto-brightness settings.
        /// </summary>
        AutoBrightnessSettings AutoBrightness { get; }

        /// <summary>
        /// A fluent interface for drawing into the <see cref="Screen"/> buffer.
        /// </summary>
        Compositor Output { get; }

        /// <summary>
        /// Raised when a key is pressed.
        /// </summary>
        event EventHandler<KeyEventArgs> KeyDown;

        /// <summary>
        /// Raised when a key is released.
        /// </summary>
        event EventHandler<KeyEventArgs> KeyUp;

        /// <summary>
        /// Raised on a background thread when the display is changing.
        /// </summary>
        /// <remarks>
        /// This is passed a clone of an internal display buffer. It is called on a
        /// background thread so that the event handler cannot inadvertently slow down the
        /// updating of the display, or cause the program to deadlock on the USB device
        /// lock.
        /// </remarks>
        event EventHandler<DisplayChangingEventArgs> DisplayChanging;

        /// <summary>
        /// Raised on a background thread when the display palette is changing.
        /// </summary>
        /// <remarks>
        /// This is passed a clone of an internal display palette buffer. It is called on
        /// a background thread so that the event handler cannot inadvertently slow down
        /// the updating of the display, or cause the program to deadlock on the USB
        /// device lock.
        /// </remarks>
        event EventHandler<PaletteChangingEventArgs> PaletteChanging;

        /// <summary>
        /// Raised on a background thread when the font is changing.
        /// </summary>
        /// <remarks>
        /// This is passed a clone of an internal display font buffer. It is called on a
        /// background thread so that the event handler cannot inadvertently slow down the
        /// updating of the display, or cause the program to deadlock on the USB device
        /// lock.
        /// </remarks>
        event EventHandler<FontChangingEventArgs> FontChanging;

        /// <summary>
        /// Raised when <see cref="LeftAmbientLightNative"/> changes.
        /// </summary>
        event EventHandler LeftAmbientLightChanged;

        /// <summary>
        /// Raised when <see cref="RightAmbientLightNative"/> changes.
        /// </summary>
        event EventHandler RightAmbientLightChanged;

        /// <summary>
        /// Raised when <see cref="AmbientLightPercent"/> changes.
        /// </summary>
        event EventHandler AmbientLightChanged;

        /// <summary>
        /// Raised on the input thread when a handler of one of this device's input events
        /// (a key, an ambient light change) threw. The exception is caught so that the
        /// device keeps reporting input.
        /// </summary>
        event EventHandler<InputHandlerFailedEventArgs> InputHandlerFailed;

        /// <summary>
        /// Raised when the USB device has been disconnected.
        /// </summary>
        event EventHandler Disconnected;

        /// <summary>
        /// Copies the content of <see cref="Screen"/> to the display.
        /// </summary>
        /// <param name="skipDuplicateCheck">
        /// The display is normally not refreshed if the library has not detected a change
        /// to the <see cref="Screen"/> buffer content since the last call. Setting this
        /// parameter to true skips that test.
        /// </param>
        void RefreshDisplay(bool skipDuplicateCheck = false);

        /// <summary>
        /// Copies the content of <see cref="Leds"/> to the unit.
        /// </summary>
        /// <param name="skipDuplicateCheck">
        /// The LEDs are normally not refreshed if the library has not detected a change
        /// to the <see cref="Leds"/> buffer content since the last call. Setting this
        /// parameter to true skips that test.
        /// </param>
        void RefreshLeds(bool skipDuplicateCheck = false);

        /// <summary>
        /// Copies the content of <see cref="Palette"/> to the device.
        /// </summary>
        /// <param name="skipDuplicateCheck">
        /// The palette is normally not refreshed if the library has not detected a change
        /// to the <see cref="Palette"/> buffer content since the last call. Setting this
        /// parameter to true skips that test.
        /// </param>
        /// <param name="forceDisplayRefresh">
        /// Refreshing the palette has no effect on text already on screen. Setting this
        /// flag to true calls <see cref="RefreshDisplay"/> with the duplicate check
        /// skipped after the palette has been changed.
        /// </param>
        void RefreshPalette(bool skipDuplicateCheck = false, bool forceDisplayRefresh = true);

        /// <summary>
        /// Resets the device's backlight and LED intensities to the <see
        /// cref="DisplayBrightnessPercent"/>, <see cref="BacklightBrightnessPercent"/>
        /// and <see cref="LedBrightnessPercent"/> values. Note that, unlike most other
        /// properties, changes to the backlight values are immediately sent to the device,
        /// you do not need to routintely call this function.
        /// </summary>
        void RefreshBrightnesses();

        /// <summary>
        /// Apply the auto-brightness settings. Changes to the auto-brightness settings
        /// are not automatically applied as they are made, you need to call this once the
        /// settings are completely configured.
        /// </summary>
        void ApplyAutoBrightness();

        /// <summary>
        /// Sends a font to the device.
        /// </summary>
        /// <param name="fontFileContent"></param>
        /// <param name="useFullWidth">
        /// True to use the full width of the CDU, false for tighter kerning that looks
        /// more accurate but leaves a gap between either side of the display.
        /// </param>
        /// <param name="skipDuplicateCheck">
        /// True to force the font to be uploaded even if it has previously been uploaded.
        /// For backwards compatability reasons this defaults to true, unlike most other
        /// "skip duplicate" checks.
        /// </param>
        void UseFont(McduFontFile fontFileContent, bool useFullWidth, bool skipDuplicateCheck = true);

        /// <summary>
        /// Paints the whole framebuffer black, including the margins outside the
        /// character grid. Screen refreshes only repaint the grid, so anything drawn
        /// beyond it - or left over from a session that declared a different grid -
        /// survives until this is called.
        /// </summary>
        void ClearFramebuffer();

        /// <summary>
        /// Resets the display and turns everything off.
        /// </summary>
        /// <param name="backlightBrightnessPercent">Defaults to 0.</param>
        /// <param name="displayBrightnessPercent">Defaults to 0.</param>
        /// <param name="ledBrightnessPercent">Defaults to 0.</param>
        void Cleanup(
            int backlightBrightnessPercent = 0,
            int displayBrightnessPercent = 0,
            int ledBrightnessPercent = 0
        );

        /// <summary>
        /// Puts the device into its known-good default state: full brightness,
        /// cleared screen, all LEDs off, with a forced (duplicate-check skipping)
        /// refresh. The device keeps its state across host restarts, so call this
        /// after connecting to recover from whatever a previous (possibly crashed)
        /// session left behind.
        /// </summary>
        void Reset();

        /// <summary>
        /// True if the device supports the key passed across.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        bool IsKeySupported(Key key);

        /// <summary>
        /// True if the device supports the LED passed across.
        /// </summary>
        /// <param name="led"></param>
        /// <returns></returns>
        bool IsLedSupported(Led led);
    }
}
